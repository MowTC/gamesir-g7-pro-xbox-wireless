// SPDX-License-Identifier: MIT
// Read-only JLFS/SFC and UFW metadata interpretation based on kagaimiq/jl-misctools (MIT).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace G7ProXboxWireless
{
    // No device connection, firmware preparation, payload decoding, or key export.
    // Only compare a uniquely CRC-validated application header encoding parameter.
    // A missing, corrupt, ambiguous, or unsupported result is never "no match".
    internal static class EncodingDiagnostic
    {
        private const int Capacity=0x80000, MaxHeaders=128;
        private const string Unavailable="unavailable (format, integrity, or uniqueness not verified)";
        private static byte[] Decode(byte[] bytes,int at,int length,ushort seed)
        {
            byte[] h=Bytes.Part(bytes,at,length);
            for(int i=0;i<h.Length;i++)
            {
                h[i]^=(byte)seed;
                seed=(ushort)((seed<<1)^((seed&0x8000)!=0?0x1021:0));
            }
            return h;
        }
        private static bool Valid(byte[] h)
        {
            ushort crc=Bytes.U16(h,0);
            return crc!=0 && crc==Bytes.Crc16(Bytes.Part(h,2,h.Length-2));
        }
        private static string Name(byte[] h,int at,int length)
        {
            int n=0;
            while(n<length && h[at+n]!=0 && h[at+n]!=255)
            {
                if(h[at+n]<32 || h[at+n]>126)return "";
                n++;
            }
            return System.Text.Encoding.ASCII.GetString(h,at,n);
        }

        // Serialized flash base is relative to the segment, not necessarily the
        // device's physical address. Only the published fixed header positions
        // and a unique CRC-valid, terminated root directory are considered.
        private static bool FindApplication(byte[] image,int root,string product,string version,out int app,out int end)
        {
            app=end=0;
            if(root<0 || root>image.Length-32)return false;
            byte[] flash=Decode(image,root,32,65535);
            if(!Valid(flash) || Bytes.U32(flash,8)!=0x7ff00 || flash[12]!=2 || flash[13]!=1 ||
                Name(image,root+16,16)!=product || Name(image,root+4,4)!=version)return false;
            int count=0, tableEnd=0;
            for(int i=0;i<MaxHeaders;i++)
            {
                int at=root+32+i*32;
                if(at>image.Length-32)return false;
                byte[] h=Decode(image,at,32,65535);
                if(!Valid(h))return false;
                if(Name(h,16,16)=="app_dir_head")
                {
                    if(++count!=1 || (h[12]&0x10)!=0)return false;
                    ulong start=(ulong)root+Bytes.U32(h,4), size=Bytes.U32(h,8);
                    if(size<96 || start>=(ulong)image.Length || start+size>(ulong)image.Length ||
                        start+size>(ulong)root+Capacity)return false;
                    app=(int)start;end=(int)(start+size);
                }
                if(Bytes.U16(h,14)!=0) { tableEnd=at+32;break; }
            }
            return count==1 && tableEnd>0 && app>=tableEnd;
        }

        // SFC header scrambling uses the application's start as its origin;
        // each aligned 32-byte block restarts with seed XOR (relative byte offset / 4).
        private static byte[] Header(byte[] image,int app,int index,ushort seed)
        {
            return Decode(image,app+32*index,32,(ushort)(seed^(index*8)));
        }
        private static bool Table(byte[] image,int app,int end,int first,ushort seed)
        {
            var reserved=new HashSet<string>(StringComparer.Ordinal);
            var known=new HashSet<string>(StringComparer.Ordinal);
            int limit=Math.Min(MaxHeaders,(end-app)/32);
            for(int i=first;i<limit;i++)
            {
                byte[] h=Header(image,app,i,seed);
                if(!Valid(h))return false;
                string name=Name(h,16,16);
                if(name.Length==0 || !known.Add(name))return false;
                if(name=="VM" || name=="BTIF" || name=="PRCT")
                {
                    // These are reserved range descriptions, not payloads.
                    // Only geometry consistent with a 512 KiB receiver is accepted;
                    // this does not assert that the updater preserves these ranges.
                    uint offset=Bytes.U32(h,4), size=Bytes.U32(h,8);
                    if((h[12]&0x10)==0 || size==0 || (ulong)offset+size>Capacity)return false;
                    reserved.Add(name);
                }
                if(Bytes.U16(h,14)!=0)
                    return i-first+1>=3 && reserved.Count==3;
            }
            return false;
        }
        private static ushort? DirectorySeed(byte[] image,int app,int end)
        {
            ushort? found=null;
            // Bound this public 16-bit header-format comparison to exactly one
            // verified directory. No search of arbitrary flash or provisioning areas.
            for(int k=0;k<=UInt16.MaxValue;k++)
            {
                ushort seed=(ushort)k;
                byte[] first=Header(image,app,0,seed);
                if(!Valid(first))continue;
                // Some images wrap the application table in an outer application
                // area header; the documented inner table starts exactly one block later.
                bool flat=Table(image,app,end,0,seed);
                bool nested=Name(first,16,16)=="app_area_head" && Table(image,app,end,1,seed);
                if(!flat && !nested)continue;
                if(found.HasValue)return null;
                found=seed;
            }
            return found;
        }
        internal static ushort? ImageSeed(byte[] image,string product,string version)
        {
            if(image==null || image.Length<128 || image.Length>Capacity+0x10000)return null;
            ushort? result=null; int count=0;
            foreach(int root in new[]{0,0x1000,0x10000})
            {
                int app,end;
                if(!FindApplication(image,root,product,version,out app,out end))continue;
                if(++count!=1)return null;
                result=DirectorySeed(image,app,end);
            }
            return result;
        }
        // UFW files: 0x40-byte ENC header, CRC over the encoded 0x50-byte
        // entry list, then independently encoded descriptors. No extraction to disk.
        internal static List<byte[]> FlashSegments(byte[] ufw)
        {
            if(ufw==null || ufw.Length<0x40 || ufw.Length>4*1024*1024)return null;
            byte[] h=Decode(ufw,0,0x40,65535);
            if(!Valid(h))return null;
            int count=Bytes.U16(h,8), tableEnd=0x40+count*0x50;
            if(count<1 || count>128 || tableEnd>ufw.Length ||
                Bytes.U16(h,2)!=Bytes.Crc16(Bytes.Part(ufw,0x40,count*0x50)))return null;
            var result=new List<byte[]>();var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ranges=new List<Tuple<uint,uint>>();
            for(int i=0;i<count;i++)
            {
                byte[] e=Decode(ufw,0x40+i*0x50,0x50,65535);
                string name=Name(e,64,16);
                if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^flash[0-9]*\.bin$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))continue;
                uint offset=Bytes.U32(e,8), size=Bytes.U32(e,12);
                if(!names.Add(name) || offset<tableEnd || size==0 || (ulong)offset+size>(ulong)ufw.Length)return null;
                if(ranges.Any(r=>offset<r.Item2 && (ulong)offset+size>r.Item1))return null;
                ranges.Add(Tuple.Create(offset,offset+size));
                byte[] data=Bytes.Part(ufw,(int)offset,(int)size);
                if(Bytes.Crc16(data)!=Bytes.U16(e,4))return null;
                result.Add(data);
            }
            return result.Count==4?result:null;
        }
        internal static ushort? VariantSeed(byte[] ufw)
        {
            var segments=FlashSegments(ufw);
            if(segments==null)return null;
            ushort? result=null;
            foreach(byte[] segment in segments)
            {
                ushort? current=ImageSeed(segment,"JS_3103_U_DG","5.12");
                if(!current.HasValue || (result.HasValue && current.Value!=result.Value))return null;
                result=current;
            }
            return result;
        }
        internal static string Outcome(ushort? receiver,ushort? variant)
        {
            return !receiver.HasValue || !variant.HasValue?Unavailable:
                receiver.Value==variant.Value?"match":"no match";
        }
        internal static string Compare(byte[] receiver,FirmwareIdentity id,byte[] official)
        {
            if(official==null)return "Application encoding comparison: not run (select the exact original official 5.12 updater).";
            if(id==null || id.Base!=0x1000 || id.Product!="JS_3103_DG")
                return "Application encoding comparison: unavailable (unsupported receiver).";
            try
            {
                var variants=FirmwarePackage.ReadDiagnosticVariants(official);
                ushort? stock=ImageSeed(receiver,id.Product,id.Version);
                ushort? key=VariantSeed(variants[0]), noKey=VariantSeed(variants[1]);
                return "Application encoding comparison (read-only, experimental):"+Environment.NewLine+
                    "Stock application header encoding: "+(stock.HasValue?"verified candidate":Unavailable)+Environment.NewLine+
                    "Official 5.12 Key variant: "+Outcome(stock,key)+Environment.NewLine+
                    "Official 5.12 No-Key variant: "+Outcome(stock,noKey)+Environment.NewLine+
                    "Results are not proof of safe flashing, pairing, or recovery. No key values or payload contents are included.";
            }
            catch(InvalidDataException)
            {
                return "Application encoding comparison: unavailable (official package or format validation failed).";
            }
            catch(OverflowException)
            {
                return "Application encoding comparison: unavailable (official package or format validation failed).";
            }
        }
    }
}
