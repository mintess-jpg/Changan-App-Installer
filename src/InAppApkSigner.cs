using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ChanganApp
{
    public static class InAppApkSigner
    {
        private const uint V2BlockId = 0x7109871a;
        private const uint SigAlgRsaPkcs1Sha256 = 0x0103;
        private const int ChunkSize = 1 << 20;
        private static readonly byte[] SigningBlockMagic = Encoding.ASCII.GetBytes("APK Sig Block 42");

        /// <summary>A window into an existing buffer, so signing never copies the APK body.</summary>
        private struct Section
        {
            public byte[] Buffer;
            public int Offset;
            public int Length;
        }

        public static void SignWithJks(string inputApk, string outputApk, string jksPath, string password)
        {
            if (!File.Exists(inputApk)) throw new FileNotFoundException("APK not found", inputApk);
            if (!File.Exists(jksPath)) throw new FileNotFoundException("Keystore not found", jksPath);

            using (var cert = new X509Certificate2(jksPath, password, X509KeyStorageFlags.DefaultKeySet))
            using (RSA rsa = cert.GetRSAPrivateKey())
            {
                if (rsa == null)
                    throw new InvalidOperationException("Certificate does not contain an RSA private key.");
                SignApk(inputApk, outputApk, rsa, cert);
            }
        }

        private static void SignApk(string inputPath, string outputPath, RSA key, X509Certificate2 cert)
        {
            byte[] data = File.ReadAllBytes(inputPath);
            int eocdOffset, eocdSize, cdOffset, cdSize;
            LocateZip(data, out eocdOffset, out eocdSize, out cdOffset, out cdSize);

            int contentEnd = cdOffset;
            int existingStart;
            if (FindSigningBlock(data, cdOffset, out existingStart))
            {
                contentEnd = existingStart;
            }

            byte[] eocd = Slice(data, eocdOffset, eocdSize);

            byte[] eocdForDigest = (byte[])eocd.Clone();
            WriteInt32LE(eocdForDigest, 16, contentEnd);

            // Reference the loaded buffer instead of copying the APK body and the central
            // directory: signing a 44 MB APK used to grow the working set by ~135 MB.
            var sections = new[]
            {
                new Section { Buffer = data, Offset = 0, Length = contentEnd },
                new Section { Buffer = data, Offset = cdOffset, Length = cdSize },
                new Section { Buffer = eocdForDigest, Offset = 0, Length = eocdForDigest.Length }
            };
            byte[] digest = ComputeChunkedDigest(sections);
            byte[] signedData = BuildSignedData(digest, cert.RawData);
            byte[] signature = key.SignData(signedData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            byte[] signatures = BuildSignatures(signature);
            byte[] spki = ExportSpki(cert);

            byte[] signer = Concat(Lp(signedData), Lp(signatures), Lp(spki));
            byte[] v2Value = Lp(Lp(signer));
            byte[] signingBlock = BuildSigningBlock(V2BlockId, v2Value);

            byte[] finalEocd = (byte[])eocd.Clone();
            WriteInt32LE(finalEocd, 16, contentEnd + signingBlock.Length);

            string outDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
            if (!string.IsNullOrEmpty(outDir)) Directory.CreateDirectory(outDir);

            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(data, 0, contentEnd);
                fs.Write(signingBlock, 0, signingBlock.Length);
                fs.Write(data, cdOffset, cdSize);
                fs.Write(finalEocd, 0, finalEocd.Length);
            }
        }

        private static byte[] ExportSpki(X509Certificate2 cert)
        {
            byte[] oid = cert.PublicKey.EncodedKeyValue.Oid.Value == "1.2.840.113549.1.1.1"
                ? new byte[] { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 }
                : cert.PublicKey.EncodedParameters.RawData;
            byte[] keyBytes = cert.PublicKey.EncodedKeyValue.RawData;

            byte[] bitStringBody = new byte[1 + keyBytes.Length];
            bitStringBody[0] = 0x00;
            Buffer.BlockCopy(keyBytes, 0, bitStringBody, 1, keyBytes.Length);
            byte[] bitString = DerWrap(0x03, bitStringBody);

            byte[] seqBody = Concat(oid, bitString);
            return DerWrap(0x30, seqBody);
        }

        private static byte[] DerWrap(byte tag, byte[] content)
        {
            byte[] lenBytes;
            int len = content.Length;
            if (len < 0x80)
                lenBytes = new[] { (byte)len };
            else if (len <= 0xFF)
                lenBytes = new[] { (byte)0x81, (byte)len };
            else
                lenBytes = new[] { (byte)0x82, (byte)(len >> 8), (byte)(len & 0xFF) };

            byte[] res = new byte[1 + lenBytes.Length + content.Length];
            res[0] = tag;
            Buffer.BlockCopy(lenBytes, 0, res, 1, lenBytes.Length);
            Buffer.BlockCopy(content, 0, res, 1 + lenBytes.Length, content.Length);
            return res;
        }

        private static byte[] BuildSignedData(byte[] digest, byte[] certDer)
        {
            byte[] digestPair = Concat(U32(SigAlgRsaPkcs1Sha256), Lp(digest));
            byte[] digests = Lp(Lp(digestPair));
            byte[] certs = Lp(Lp(certDer));
            byte[] attrs = U32(0);
            return Concat(digests, certs, attrs);
        }

        private static byte[] BuildSignatures(byte[] signature)
        {
            byte[] sigPair = Concat(U32(SigAlgRsaPkcs1Sha256), Lp(signature));
            return Lp(sigPair);
        }

        private static byte[] BuildSigningBlock(uint id, byte[] value)
        {
            long pairPayloadLen = 4L + value.Length;
            long pairTotalLen = 8L + pairPayloadLen;
            long blockSizeValue = pairTotalLen + 8L + SigningBlockMagic.Length;
            int totalBytes = (int)(8L + blockSizeValue);

            byte[] block = new byte[totalBytes];
            int pos = 0;
            WriteInt64LE(block, pos, blockSizeValue); pos += 8;
            WriteInt64LE(block, pos, pairPayloadLen); pos += 8;
            WriteUInt32LE(block, pos, id); pos += 4;
            Buffer.BlockCopy(value, 0, block, pos, value.Length); pos += value.Length;
            WriteInt64LE(block, pos, blockSizeValue); pos += 8;
            Buffer.BlockCopy(SigningBlockMagic, 0, block, pos, SigningBlockMagic.Length);
            return block;
        }

        private static byte[] ComputeChunkedDigest(Section[] sections)
        {
            int totalChunks = 0;
            foreach (var s in sections)
                totalChunks += (s.Length == 0) ? 0 : (s.Length + ChunkSize - 1) / ChunkSize;

            byte[] perChunk = new byte[5 + totalChunks * 32];
            perChunk[0] = 0x5a;
            WriteInt32LE(perChunk, 1, totalChunks);

            int idx = 0;
            foreach (var section in sections)
            {
                int offset = 0;
                while (offset < section.Length)
                {
                    int len = Math.Min(ChunkSize, section.Length - offset);
                    byte[] header = new byte[5];
                    header[0] = 0xa5;
                    WriteInt32LE(header, 1, len);

                    using (var chunkSha = SHA256.Create())
                    {
                        chunkSha.TransformBlock(header, 0, header.Length, null, 0);
                        chunkSha.TransformFinalBlock(section.Buffer, section.Offset + offset, len);
                        Buffer.BlockCopy(chunkSha.Hash, 0, perChunk, 5 + idx * 32, 32);
                    }

                    idx++;
                    offset += len;
                }
            }
            using (var topSha = SHA256.Create())
            {
                return topSha.ComputeHash(perChunk);
            }
        }

        private static void LocateZip(byte[] data, out int eocdOffset, out int eocdSize, out int cdOffset, out int cdSize)
        {
            int minOffset = Math.Max(0, data.Length - 0xFFFF - 22);
            eocdOffset = -1;
            for (int i = data.Length - 22; i >= minOffset; i--)
            {
                if (ReadUInt32LE(data, i) == 0x06054b50)
                {
                    ushort commentLen = ReadUInt16LE(data, i + 20);
                    if (i + 22 + commentLen == data.Length)
                    {
                        eocdOffset = i;
                        break;
                    }
                }
            }
            if (eocdOffset < 0)
                throw new InvalidDataException("Not a valid APK (End of Central Directory not found).");

            eocdSize = data.Length - eocdOffset;
            cdSize = ReadInt32LE(data, eocdOffset + 12);
            cdOffset = ReadInt32LE(data, eocdOffset + 16);
            if (cdOffset < 0 || cdOffset + cdSize > eocdOffset)
                throw new InvalidDataException("Invalid or unsupported APK structure.");
        }

        private static bool FindSigningBlock(byte[] data, int cdOffset, out int start)
        {
            start = 0;
            if (cdOffset < 32) return false;
            for (int i = 0; i < SigningBlockMagic.Length; i++)
            {
                if (data[cdOffset - 16 + i] != SigningBlockMagic[i]) return false;
            }
            long blockSize = ReadInt64LE(data, cdOffset - 24);
            long s = cdOffset - blockSize - 8;
            if (s < 0 || s >= cdOffset) return false;
            long topSize = ReadInt64LE(data, (int)s);
            if (topSize != blockSize) return false;
            start = (int)s;
            return true;
        }

        private static byte[] Lp(byte[] payload)
        {
            return Concat(U32((uint)payload.Length), payload);
        }

        private static byte[] U32(uint v)
        {
            var b = new byte[4];
            WriteUInt32LE(b, 0, v);
            return b;
        }

        private static byte[] Concat(params byte[][] arrays)
        {
            int total = 0;
            foreach (var a in arrays) total += a.Length;
            byte[] res = new byte[total];
            int pos = 0;
            foreach (var a in arrays)
            {
                Buffer.BlockCopy(a, 0, res, pos, a.Length);
                pos += a.Length;
            }
            return res;
        }

        private static byte[] Slice(byte[] src, int offset, int len)
        {
            byte[] dst = new byte[len];
            Buffer.BlockCopy(src, offset, dst, 0, len);
            return dst;
        }

        private static ushort ReadUInt16LE(byte[] b, int o) { return (ushort)(b[o] | (b[o + 1] << 8)); }
        private static uint ReadUInt32LE(byte[] b, int o) { return (uint)(b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24)); }
        private static int ReadInt32LE(byte[] b, int o) { return (int)ReadUInt32LE(b, o); }
        private static long ReadInt64LE(byte[] b, int o)
        {
            uint lo = ReadUInt32LE(b, o);
            uint hi = ReadUInt32LE(b, o + 4);
            return (long)(((ulong)hi << 32) | lo);
        }

        private static void WriteUInt32LE(byte[] b, int o, uint v)
        {
            b[o] = (byte)(v & 0xFF);
            b[o + 1] = (byte)((v >> 8) & 0xFF);
            b[o + 2] = (byte)((v >> 16) & 0xFF);
            b[o + 3] = (byte)((v >> 24) & 0xFF);
        }

        private static void WriteInt32LE(byte[] b, int o, int v) { WriteUInt32LE(b, o, (uint)v); }

        private static void WriteInt64LE(byte[] b, int o, long v)
        {
            ulong uv = (ulong)v;
            WriteUInt32LE(b, o, (uint)(uv & 0xFFFFFFFF));
            WriteUInt32LE(b, o + 4, (uint)(uv >> 32));
        }
    }
}
