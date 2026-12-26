using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace ChanganApp
{
    public sealed class ApkInfo
    {
        public string Package, Label, Version, Code, Minimum, Target, Split, FileName;
        public long Bytes;
        public bool NeedsSplits;
        public readonly SortedSet<string> Abis = new SortedSet<string>(StringComparer.Ordinal);
        public readonly SortedSet<string> Permissions = new SortedSet<string>(StringComparer.Ordinal);
        public readonly SortedSet<string> Schemes = new SortedSet<string>();
        public readonly SortedSet<string> Certificates = new SortedSet<string>();

        public string Report(Func<string,string> t)
        {
            string missing = t("ProfileUnknown");
            var s = new StringBuilder();
            s.AppendLine(FileName).AppendLine(Package).AppendLine();
            s.AppendLine(t("ApkVersion")+"   "+(Version ?? missing)+"  ("+(Code ?? missing)+")");
            s.AppendLine("minSdk   "+(Minimum ?? missing)+"     targetSdk   "+(Target ?? missing));
            s.AppendLine(t("ApkSize")+"   "+(Bytes/1048576.0).ToString("0.##")+" MiB");
            s.AppendLine("ABI   "+(Abis.Count==0?t("ApkNoLib"):string.Join(", ",Abis)));
            s.AppendLine("Split APK   "+(Split!=null?t("ApkPart")+" "+Split:NeedsSplits?t("ApkNeeds"):t("ApkNoSplit")));
            s.AppendLine().AppendLine(t("ApkSign")+"   "+(Schemes.Count==0?missing:string.Join(", ",Schemes)));
            foreach(string hash in Certificates) s.AppendLine("SHA-256   "+hash);
            s.AppendLine(t("ApkNotice")).AppendLine();
            s.AppendLine(t("ApkPerm")+"  ("+Permissions.Count+")");
            foreach(string permission in Permissions) s.AppendLine(permission);
            return s.ToString();
        }
    }

    public static partial class ApkLabel
    {
        public static ApkInfo Inspect(string path,bool readLabel=true)
        {
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                long directory;
                var entries=ReadCentralDirectory(file,out directory);
                ZipEntry manifest;
                if(entries==null || !entries.TryGetValue("AndroidManifest.xml",out manifest)
                   || manifest.UncompressedSize>8388608 || manifest.CompressedSize>8388608) throw new InvalidDataException();
                var info=new ApkInfo{FileName=Path.GetFileName(path),Bytes=file.Length};
                var xml=ReadEntry(file,manifest);
                InspectManifest(xml,info);
                foreach(string name in entries.Keys)
                {
                    if(name.StartsWith("lib/",StringComparison.Ordinal) && name.EndsWith(".so",StringComparison.Ordinal))
                    {
                        var parts=name.Split('/');
                        if(parts.Length==3 && parts[1].Length>0 && parts[1].Length<64)info.Abis.Add(parts[1]);
                    }
                    if(name.StartsWith("META-INF/",StringComparison.OrdinalIgnoreCase) &&
                       (name.EndsWith(".RSA",StringComparison.OrdinalIgnoreCase)||name.EndsWith(".DSA",StringComparison.OrdinalIgnoreCase)||name.EndsWith(".EC",StringComparison.OrdinalIgnoreCase)))
                        info.Schemes.Add("v1");
                }
                InspectSigningBlock(file,directory,info);
                info.Label=(readLabel?ResolveLabel(file,entries,xml):null)??info.Package;
                return info;
            }
        }

        static void InspectManifest(byte[] d,ApkInfo info)
        {
            if(d==null || d.Length<8 || ReadU16(d,0)!=ResXmlType || ReadU32(d,4)!=d.Length)throw new InvalidDataException();
            StringPool pool=null;
            int depth=0;
            for(int p=ReadU16(d,2);p<d.Length;)
            {
                if(d.Length-p<8)throw new InvalidDataException();
                int len=(int)ReadU32(d,p+4), header=ReadU16(d,p+2),kind=ReadU16(d,p);
                if(header<8 || len<header || len>d.Length-p)throw new InvalidDataException();
                if(kind==ResStringPoolType)pool=StringPool.Parse(d,p);
                if(kind==0x0103 && --depth<0)throw new InvalidDataException();
                if(kind==ResXmlStartElement)
                {
                    if(pool==null || len-header<20)throw new InvalidDataException();
                    int e=p+header,offset=ReadU16(d,e+8),stride=ReadU16(d,e+10),count=ReadU16(d,e+12);
                    if(offset<20 || stride<20 || offset+(long)stride*count>len-header)throw new InvalidDataException();
                    string tag=pool.Get((int)ReadU32(d,e+4));
                    if(depth==0 && (tag!="manifest" || info.Package!=null))throw new InvalidDataException();
                    depth++;
                    var attrs=new Dictionary<string,string>();
                    for(int i=0;i<count;i++)
                    {
                        int a=e+offset+i*stride;
                        string key=pool.Get((int)ReadU32(d,a+4));
                        uint value=ReadU32(d,a+16);
                        int type=d[a+15];
                        string v=type==3?pool.Get((int)value):type==18?(value==0?"false":"true"):
                            type==16||type==17?value.ToString():null;
                        if(key!=null && !string.IsNullOrEmpty(v))attrs[key]=v;
                    }
                    if(depth==1)
                    {
                        attrs.TryGetValue("package",out info.Package);
                        attrs.TryGetValue("versionCode",out info.Code);
                        attrs.TryGetValue("versionName",out info.Version);
                        string major;
                        uint high,low;
                        if(attrs.TryGetValue("versionCodeMajor",out major) && uint.TryParse(major,out high) && uint.TryParse(info.Code,out low))
                            info.Code=(((ulong)high<<32)|low).ToString();
                        attrs.TryGetValue("split",out info.Split);
                    }
                    if(depth==2 && tag=="uses-sdk")
                    {
                        attrs.TryGetValue("minSdkVersion",out info.Minimum);
                        attrs.TryGetValue("targetSdkVersion",out info.Target);
                    }
                    string name;
                    attrs.TryGetValue("name",out name);
                    if(depth==2 && name!=null && (tag=="uses-permission"||tag=="uses-permission-sdk-23"||tag=="uses-permission-sdk-m"))info.Permissions.Add(name);
                    string flag;
                    if((tag=="application" && attrs.TryGetValue("isSplitRequired",out flag) && flag=="true")
                       || (tag=="meta-data" && name=="com.android.vending.splits.required" && attrs.TryGetValue("value",out flag) && flag=="true")
                       || tag=="uses-split" || attrs.ContainsKey("requiredSplitTypes"))info.NeedsSplits=true;
                }
                p+=len;
            }
            if(depth!=0 || string.IsNullOrWhiteSpace(info.Package))throw new InvalidDataException();
        }

        // Read declared signer certificates only. This does not verify an APK.
        static long FieldEnd(BinaryReader reader,long limit)
        {
            if(limit-reader.BaseStream.Position<4)throw new InvalidDataException();
            uint size=reader.ReadUInt32();
            long end=reader.BaseStream.Position+size;
            if(end>limit)throw new InvalidDataException();
            return end;
        }

        static void InspectSigningBlock(FileStream fs,long directory,ApkInfo info)
        {
            if(directory<32)return;
            var r=new BinaryReader(fs,Encoding.UTF8,true);
            fs.Position=directory-24;
            long size=r.ReadInt64();
            if(Encoding.ASCII.GetString(r.ReadBytes(16))!="APK Sig Block 42")return;
            if(size<24 || size>directory-8)throw new InvalidDataException();
            fs.Position=directory-size-8;
            if(r.ReadInt64()!=size)throw new InvalidDataException();
            long end=directory-24;
            while(fs.Position<end)
            {
                long length=r.ReadInt64();
                if(length<4 || length>end-fs.Position)throw new InvalidDataException();
                long next=fs.Position+length;
                uint id=r.ReadUInt32();
                string scheme=id==0x7109871a?"v2":id==0xf05368c0?"v3":id==0x1b93ad61?"v3.1":null;
                if(scheme!=null)
                {
                    long signers=FieldEnd(r,next);
                    while(fs.Position<signers)
                    {
                        long signer=FieldEnd(r,signers),data=FieldEnd(r,signer);
                        fs.Position=FieldEnd(r,data);
                        long chain=FieldEnd(r,data),cert=FieldEnd(r,chain);
                        long n=cert-fs.Position;
                        if(n<1 || n>1048576)throw new InvalidDataException();
                        using(var hash=SHA256.Create())
                            info.Certificates.Add(BitConverter.ToString(hash.ComputeHash(r.ReadBytes((int)n))).Replace("-",""));
                        info.Schemes.Add(scheme);
                        fs.Position=signer;
                    }
                }
                fs.Position=next;
            }
        }
    }
}