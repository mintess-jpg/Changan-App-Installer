using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace ChanganApp
{
    /// <summary>
    /// Reads the human readable application label out of an APK file.
    /// Pure C#: no aapt, no Java. Falls back to null when the label cannot be resolved.
    /// </summary>
    public static partial class ApkLabel
    {
        public static string TryRead(string apkPath)
        {
            try
            {
                using (var fs = new FileStream(apkPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    long directory;
                    var entries = ReadCentralDirectory(fs,out directory);
                    if (entries == null) return null;

                    ZipEntry manifestEntry;
                    if (!entries.TryGetValue("AndroidManifest.xml", out manifestEntry)) return null;

                    byte[] manifest = ReadEntry(fs, manifestEntry);
                    if (manifest == null) return null;

                    return ResolveLabel(fs,entries,manifest);
                }
            }
            catch
            {
                return null;
            }
        }

        // ------------------------------------------------------------ ZIP

        private sealed class ZipEntry
        {
            public int Method;
            public long CompressedSize;
            public long UncompressedSize;
            public long LocalOffset;
        }

        private static string ResolveLabel(FileStream fs,Dictionary<string,ZipEntry> entries,byte[] manifest)
        {
            try
            {
            uint refId;
            string literal;
            if (!ReadManifestLabel(manifest, out literal, out refId)) return null;
            if (!string.IsNullOrEmpty(literal)) return literal;
            if (refId == 0) return null;

            ZipEntry arscEntry;
            if (!entries.TryGetValue("resources.arsc", out arscEntry)) return null;

            byte[] arsc = ReadEntry(fs, arscEntry);
            if (arsc == null) return null;
            return LookupString(arsc, refId);

            }
            catch (InvalidDataException) { return null; }
            catch (IndexOutOfRangeException) { return null; }
            catch (ArgumentException) { return null; }
        }

        private static Dictionary<string, ZipEntry> ReadCentralDirectory(FileStream fs, out long directory)
        {
            directory = 0;
            long length = fs.Length;
            int tailLen = (int)Math.Min(length, 0xFFFF + 22);
            byte[] tail = new byte[tailLen];
            fs.Seek(length - tailLen, SeekOrigin.Begin);
            ReadFully(fs, tail, tailLen);

            int eocd = -1;
            for (int i = tailLen - 22; i >= 0; i--)
            {
                if (tail[i] == 0x50 && tail[i + 1] == 0x4B && tail[i + 2] == 0x05 && tail[i + 3] == 0x06)
                {
                    ushort commentLen = ReadU16(tail, i + 20);
                    if (i + 22 + commentLen <= tailLen) { eocd = i; break; }
                }
            }
            if (eocd < 0) return null;

            long cdSize = ReadU32(tail, eocd + 12);
            long cdOffset = ReadU32(tail, eocd + 16);
            int count = ReadU16(tail, eocd + 10);

            directory = cdOffset;
            if (cdSize > 32*1024*1024 || cdOffset <= 0 || cdOffset + cdSize > length) return null;

            byte[] cd = new byte[cdSize];
            fs.Seek(cdOffset, SeekOrigin.Begin);
            ReadFully(fs, cd, cd.Length);

            var result = new Dictionary<string, ZipEntry>(StringComparer.Ordinal);
            int p = 0;
            for (int n = 0; n < count && p + 46 <= cd.Length; n++)
            {
                if (!(cd[p] == 0x50 && cd[p + 1] == 0x4B && cd[p + 2] == 0x01 && cd[p + 3] == 0x02)) break;
                int nameLen = ReadU16(cd, p + 28);
                int extraLen = ReadU16(cd, p + 30);
                int commentLen = ReadU16(cd, p + 32);
                if (p + 46 + nameLen > cd.Length) break;

                string name = Encoding.UTF8.GetString(cd, p + 46, nameLen);
                var e = new ZipEntry
                {
                    Method = ReadU16(cd, p + 10),
                    CompressedSize = ReadU32(cd, p + 20),
                    UncompressedSize = ReadU32(cd, p + 24),
                    LocalOffset = ReadU32(cd, p + 42)
                };
                result[name] = e;
                p += 46 + nameLen + extraLen + commentLen;
            }
            return result;
        }

        private static byte[] ReadEntry(FileStream fs, ZipEntry entry)
        {
            byte[] local = new byte[30];
            fs.Seek(entry.LocalOffset, SeekOrigin.Begin);
            if (ReadFully(fs, local, 30) != 30) return null;
            if (!(local[0] == 0x50 && local[1] == 0x4B && local[2] == 0x03 && local[3] == 0x04)) return null;

            int nameLen = ReadU16(local, 26);
            int extraLen = ReadU16(local, 28);
            long dataOffset = entry.LocalOffset + 30 + nameLen + extraLen;

            if (entry.CompressedSize <= 0 || entry.CompressedSize > 256L * 1024 * 1024) return null;

            if (entry.UncompressedSize > 128*1024*1024 || dataOffset+entry.CompressedSize>fs.Length) return null;
            if (entry.Method!=0 && entry.Method!=8) return null;
            if (entry.Method==0 && entry.CompressedSize!=entry.UncompressedSize) return null;
            fs.Seek(dataOffset, SeekOrigin.Begin);
            var bytes = new byte[entry.UncompressedSize];
            if(entry.Method==0)return ReadFully(fs,bytes,bytes.Length)==bytes.Length?bytes:null;
            using (var inflater = new DeflateStream(fs, CompressionMode.Decompress,true))
            {
                if(ReadFully(inflater,bytes,bytes.Length)!=bytes.Length || inflater.ReadByte()!=-1)return null;
                return bytes;
            }
        }

        // ------------------------------------------------------------ AXML

        private const int ResXmlType = 0x0003;
        private const int ResStringPoolType = 0x0001;
        private const int ResXmlStartElement = 0x0102;

        private static bool ReadManifestLabel(byte[] data, out string literal, out uint refId)
        {
            literal = null;
            refId = 0;
            if (data.Length < 8) return false;

            int type = ReadU16(data, 0);
            if (type != ResXmlType) return false;

            int pos = ReadU16(data, 2); // header size
            StringPool pool = null;
            bool inApplication = false;

            while (pos + 8 <= data.Length)
            {
                int chunkType = ReadU16(data, pos);
                int headerSize = ReadU16(data, pos + 2);
                int chunkSize = (int)ReadU32(data, pos + 4);
                if (chunkSize < 8 || pos + chunkSize > data.Length) break;

                if (chunkType == ResStringPoolType)
                {
                    pool = StringPool.Parse(data, pos);
                }
                else if (chunkType == ResXmlStartElement && pool != null)
                {
                    int ext = pos + headerSize;
                    if (ext + 20 <= data.Length)
                    {
                        int nameIdx = (int)ReadU32(data, ext + 4);
                        int attrStart = ReadU16(data, ext + 8);
                        int attrSize = ReadU16(data, ext + 10);
                        int attrCount = ReadU16(data, ext + 12);
                        string element = pool.Get(nameIdx);

                        if (element == "application")
                        {
                            inApplication = true;
                            for (int a = 0; a < attrCount; a++)
                            {
                                int ap = ext + attrStart + a * attrSize;
                                if (ap + 20 > data.Length) break;
                                int attrNameIdx = (int)ReadU32(data, ap + 4);
                                if (pool.Get(attrNameIdx) != "label") continue;

                                int rawValue = (int)ReadU32(data, ap + 8);
                                byte dataType = data[ap + 15];
                                uint valueData = ReadU32(data, ap + 16);

                                if (rawValue >= 0)
                                {
                                    string s = pool.Get(rawValue);
                                    if (!string.IsNullOrEmpty(s)) { literal = s; return true; }
                                }
                                if (dataType == 0x03)
                                {
                                    string s = pool.Get((int)valueData);
                                    if (!string.IsNullOrEmpty(s)) { literal = s; return true; }
                                }
                                if (dataType == 0x01)
                                {
                                    refId = valueData;
                                    return true;
                                }
                            }
                        }
                        else if (element != null && inApplication && element == "activity")
                        {
                            // nothing: label only taken from <application>
                        }
                    }
                }
                else if (chunkType == 0x0103 && pool != null)
                {
                    int ext = pos + headerSize;
                    if (ext + 8 <= data.Length)
                    {
                        string element = pool.Get((int)ReadU32(data, ext + 4));
                        if (element == "application") inApplication = false;
                    }
                }

                pos += chunkSize;
            }
            return false;
        }

        // ------------------------------------------------------------ resources.arsc

        private static string LookupString(byte[] arsc, uint resId)
        {
            if (arsc.Length < 12 || ReadU16(arsc, 0) != 0x0002) return null;

            uint targetPackage = resId >> 24;
            int targetType = (int)((resId >> 16) & 0xFF);
            int targetEntry = (int)(resId & 0xFFFF);

            int pos = ReadU16(arsc, 2);
            StringPool globalPool = null;

            while (pos + 8 <= arsc.Length)
            {
                int chunkType = ReadU16(arsc, pos);
                int headerSize = ReadU16(arsc, pos + 2);
                int chunkSize = (int)ReadU32(arsc, pos + 4);
                if (chunkSize < 8 || pos + chunkSize > arsc.Length) break;

                if (chunkType == ResStringPoolType)
                {
                    globalPool = StringPool.Parse(arsc, pos);
                }
                else if (chunkType == 0x0200 && globalPool != null)
                {
                    uint packageId = ReadU32(arsc, pos + 8);
                    if (packageId == targetPackage)
                    {
                        string found = LookupInPackage(arsc, pos, chunkSize, headerSize, globalPool, targetType, targetEntry);
                        if (!string.IsNullOrEmpty(found)) return found;
                    }
                }
                pos += chunkSize;
            }
            return null;
        }

        private static string LookupInPackage(byte[] arsc, int pkgStart, int pkgSize, int pkgHeaderSize,
            StringPool globalPool, int targetType, int targetEntry)
        {
            int pos = pkgStart + pkgHeaderSize;
            int end = pkgStart + pkgSize;
            string foundNonDefault = null;

            while (pos + 8 <= end)
            {
                int chunkType = ReadU16(arsc, pos);
                int headerSize = ReadU16(arsc, pos + 2);
                int chunkSize = (int)ReadU32(arsc, pos + 4);
                if (chunkSize < 8 || pos + chunkSize > end) break;

                if (chunkType == 0x0201)
                {
                    int typeId = arsc[pos + 8];
                    if (typeId == targetType)
                    {
                        bool isDefault;
                        string value = ReadTypeChunk(arsc, pos, headerSize, chunkSize, globalPool, targetEntry, out isDefault);
                        if (value != null)
                        {
                            if (isDefault) return value;
                            if (foundNonDefault == null) foundNonDefault = value;
                        }
                    }
                }
                pos += chunkSize;
            }
            return foundNonDefault;
        }

        private static string ReadTypeChunk(byte[] arsc, int start, int headerSize, int chunkSize,
            StringPool globalPool, int targetEntry, out bool isDefault)
        {
            isDefault = false;
            int entryCount = (int)ReadU32(arsc, start + 12);
            int entriesStart = (int)ReadU32(arsc, start + 16);
            int flags = arsc[start + 9];
            int configStart = start + 20;
            int configSize = (int)ReadU32(arsc, configStart);

            bool defaultConfig = true;
            for (int i = 4; i < configSize && configStart + i < arsc.Length; i++)
            {
                if (arsc[configStart + i] != 0) { defaultConfig = false; break; }
            }

            long offset = -1;
            bool sparse = (flags & 0x01) != 0;

            if (sparse)
            {
                int count = entryCount;
                for (int i = 0; i < count; i++)
                {
                    int p = start + headerSize + i * 4;
                    if (p + 4 > arsc.Length) break;
                    int idx = ReadU16(arsc, p);
                    int off = ReadU16(arsc, p + 2) * 4;
                    if (idx == targetEntry) { offset = off; break; }
                }
            }
            else
            {
                if (targetEntry >= entryCount) return null;
                int p = start + headerSize + targetEntry * 4;
                if (p + 4 > arsc.Length) return null;
                uint raw = ReadU32(arsc, p);
                if (raw == 0xFFFFFFFF) return null;
                offset = raw;
            }

            if (offset < 0 || entriesStart + offset + 8 > chunkSize) return null;

            int entryPos = start + entriesStart + (int)offset;
            int entrySize = ReadU16(arsc, entryPos);
            int entryFlags = ReadU16(arsc, entryPos + 2);
            if ((entryFlags & 0x0001) != 0) return null; // complex (bag) entry

            int valuePos = entryPos + entrySize;
            if (valuePos + 8 > arsc.Length) return null;
            byte valueType = arsc[valuePos + 3];
            uint valueData = ReadU32(arsc, valuePos + 4);
            if (valueType != 0x03) return null;

            string text = globalPool.Get((int)valueData);
            if (string.IsNullOrEmpty(text)) return null;
            isDefault = defaultConfig;
            return text;
        }

        // ------------------------------------------------------------ String pool

        private sealed class StringPool
        {
            private byte[] _data;
            private int _chunkStart;
            private int _stringsStart;
            private int _count;
            private bool _utf8;

            public static StringPool Parse(byte[] data, int chunkStart)
            {
                var pool = new StringPool();
                pool._data = data;
                pool._chunkStart = chunkStart;
                byte[] d = data;
                int p = chunkStart;
                pool._count = (int)ReadU32(d, p + 8);
                uint flags = ReadU32(d, p + 16);
                pool._stringsStart = (int)ReadU32(d, p + 20);
                pool._utf8 = (flags & 0x100) != 0;
                return pool;
            }

            public string Get(int index)
            {
                try
                {
                    if (index < 0 || index >= _count) return null;
                    int offsetPos = _chunkStart + 28 + index * 4;
                    if (offsetPos + 4 > _data.Length) return null;
                    int strOffset = _chunkStart + _stringsStart + (int)ReadU32(_data, offsetPos);
                    if (strOffset < 0 || strOffset >= _data.Length) return null;

                    if (_utf8)
                    {
                        int p = strOffset;
                        byte b0 = _data[p];
                        p += (b0 & 0x80) != 0 ? 2 : 1;
                        int l0 = _data[p];
                        int byteLen;
                        if ((l0 & 0x80) != 0)
                        {
                            byteLen = ((l0 & 0x7F) << 8) | _data[p + 1];
                            p += 2;
                        }
                        else
                        {
                            byteLen = l0;
                            p += 1;
                        }
                        if (byteLen < 0 || p + byteLen > _data.Length) return null;
                        return Encoding.UTF8.GetString(_data, p, byteLen);
                    }
                    else
                    {
                        int p = strOffset;
                        int v = ReadU16(_data, p);
                        int len;
                        if ((v & 0x8000) != 0)
                        {
                            len = ((v & 0x7FFF) << 16) | ReadU16(_data, p + 2);
                            p += 4;
                        }
                        else
                        {
                            len = v;
                            p += 2;
                        }
                        if (len < 0 || p + len * 2 > _data.Length) return null;
                        return Encoding.Unicode.GetString(_data, p, len * 2);
                    }
                }
                catch
                {
                    return null;
                }
            }

        }

        // ------------------------------------------------------------ helpers

        private static int ReadFully(Stream s, byte[] buffer, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = s.Read(buffer, total, count - total);
                if (read <= 0) break;
                total += read;
            }
            return total;
        }

        private static ushort ReadU16(byte[] b, int o) { return (ushort)(b[o] | (b[o + 1] << 8)); }

        private static uint ReadU32(byte[] b, int o)
        {
            return (uint)(b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24));
        }
    }
}
