// SPDX-License-Identifier: MIT
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using G7ProXboxWireless;

internal static class CoreTests
{
    private static int checks;
    private static void Check(bool value,string name) { if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name); }
    private static void Reject(Action action,string name) { bool rejected=false;try {action();}catch(Exception e) { if(e is InvalidDataException || e is InvalidOperationException || e is ArgumentException)rejected=true;else throw; }Check(rejected,name); }
    private static byte[] Cdb(int op,uint address,int size)
    {
        var c=Enumerable.Repeat((byte)255,16).ToArray();c[0]=(byte)(op>>8);c[1]=(byte)op;Buffer.BlockCopy(Bytes.Big(address),0,c,2,4);c[6]=(byte)(size>>8);c[7]=(byte)size;return c;
    }
    private static byte[] Enc(byte[] input)
    {
        byte[] result=(byte[])input.Clone();ushort key=65535;
        for(int i=0;i<result.Length;i++) {result[i]^=(byte)key;key=(ushort)((key<<1)^((key&0x8000)!=0?0x1021:0));}return result;
    }
    private static byte[] Image(string product,string version)
    {
        var image=Enumerable.Repeat((byte)255,0x80000).ToArray();var h=new byte[32];Bytes.Put32(h,8,0x7ff00);h[12]=2;h[13]=1;
        var raw=Enc(h);Buffer.BlockCopy(Encoding.ASCII.GetBytes(version),0,raw,4,4);
        for(int i=16;i<32;i++)raw[i]=255;Buffer.BlockCopy(Encoding.ASCII.GetBytes(product),0,raw,16,product.Length);
        h=Enc(raw);Bytes.Put16(h,0,Bytes.Crc16(Bytes.Part(h,2,30)));raw=Enc(h);Buffer.BlockCopy(raw,0,image,0x1000,32);return image;
    }
    private static void RootEntry(byte[] image,int index,string name,uint absolute,uint size,bool last,byte flags=0)
    {
        var h=new byte[32];Bytes.Put32(h,4,absolute-0x1000);Bytes.Put32(h,8,size);
        h[12]=flags;if(last)Bytes.Put16(h,14,1);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(name),0,h,16,name.Length);
        Bytes.Put16(h,0,Bytes.Crc16(Bytes.Part(h,2,30)));
        Buffer.BlockCopy(Enc(h),0,image,0x1020+32*index,32);
    }
    // Synthetic headers only; no vendor or device data is used.
    private static byte[] EncodeFixture(byte[] raw,ushort seed)
    {
        var copy=(byte[])raw.Clone();
        for(int i=0;i<copy.Length;i++) {copy[i]^=(byte)seed;seed=(ushort)((seed<<1)^((seed&0x8000)!=0?0x1021:0));}
        return copy;
    }
    private static void AppEntry(byte[] image,int app,int index,string name,uint offset,uint size,byte flags,bool terminal,ushort seed)
    {
        var h=new byte[32];Bytes.Put32(h,4,offset);Bytes.Put32(h,8,size);h[12]=flags;
        if(terminal)Bytes.Put16(h,14,1);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(name),0,h,16,name.Length);
        Bytes.Put16(h,0,Bytes.Crc16(Bytes.Part(h,2,30)));
        Buffer.BlockCopy(EncodeFixture(h,(ushort)(seed^(index*8))),0,image,app+32*index,32);
    }
    private static byte[] EncodingImage(string product,string version,ushort seed,bool nested)
    {
        var image=Image(product,version);int app=0x2b20;
        RootEntry(image,0,"uboot.boot",0x10c0,0x1954,false);
        RootEntry(image,1,"app_dir_head",(uint)app,0x1b00,false,0x81);
        RootEntry(image,2,"SYNTH_TAIL",0x80f00,0x100,true,0x10);
        int index=0;
        if(nested)AppEntry(image,app,index++,"app_area_head",0x1000,0x1b00,0x83,true,seed);
        AppEntry(image,app,index++,"SYNTH_CODE",0x5000,0x1000,0x82,false,seed);
        AppEntry(image,app,index++,"VM",0x7df00,0x1000,0x10,false,seed);
        AppEntry(image,app,index++,"BTIF",0x7ef00,0x1000,0x10,false,seed);
        AppEntry(image,app,index++,"PRCT",0x1000,0x7cf00,0x10,true,seed);
        return image;
    }
    private static byte[] UfwFixture(byte[][] segments)
    {
        int count=segments.Length,offset=0x40+count*0x50;
        var ufw=new byte[offset+segments.Sum(b=>b.Length)];
        for(int i=0;i<count;i++)
        {
            byte[] entry=new byte[0x50],data=segments[i];
            Bytes.Put16(entry,4,Bytes.Crc16(data));Bytes.Put32(entry,8,(uint)offset);Bytes.Put32(entry,12,(uint)data.Length);
            byte[] name=Encoding.ASCII.GetBytes("flash"+i+".bin");Buffer.BlockCopy(name,0,entry,64,name.Length);
            Buffer.BlockCopy(EncodeFixture(entry,65535),0,ufw,0x40+i*0x50,0x50);
            Buffer.BlockCopy(data,0,ufw,offset,data.Length);offset+=data.Length;
        }
        var header=new byte[0x40];Bytes.Put16(header,2,Bytes.Crc16(Bytes.Part(ufw,0x40,count*0x50)));
        Bytes.Put32(header,4,(uint)ufw.Length);Bytes.Put16(header,8,(ushort)count);
        Bytes.Put16(header,0,Bytes.Crc16(Bytes.Part(header,2,62)));
        Buffer.BlockCopy(EncodeFixture(header,65535),0,ufw,0,0x40);return ufw;
    }
    private static int Main(string[] args)
    {
        string temp=Path.Combine(Path.GetTempPath(),"G7ProXboxWireless-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
        try
        {
            byte[] known=Encoding.ASCII.GetBytes("123456789");Check(Bytes.Crc16(known)==0x31c3,"CRC16 known vector");Check((Bytes.Crc32(known,0xffffffff)^0xffffffff)==0xcbf43926,"CRC32 known vector");Check(Bytes.Adler(known)==0x091e01de,"Adler32 known vector");
            Check(Marshal.SizeOf(typeof(ScsiPacket))==56,"Windows x64 SCSI packet layout");Check(Marshal.OffsetOf(typeof(ScsiPacket),"DataBuffer").ToInt32()==24,"SCSI pointer offset");
            Reject(()=>Bytes.Part(new byte[4],Int32.MaxValue,10),"Reject overflowing file range");
            byte[] data=Enumerable.Range(0,8192).Select(i=>(byte)i).ToArray();byte[] packed=FirmwarePackage.Deflate(data);Check(FirmwarePackage.Inflate(packed).SequenceEqual(data),"Zlib package round trip");
            byte[] corrupt=(byte[])packed.Clone();corrupt[corrupt.Length-1]^=1;Reject(()=>FirmwarePackage.Inflate(corrupt),"Reject bad zlib checksum");
            corrupt=(byte[])packed.Clone();Buffer.BlockCopy(Bytes.Big(0x1000000),0,corrupt,0,4);Reject(()=>FirmwarePackage.Inflate(corrupt),"Reject oversized expanded package");
            var plain=new byte[32];Bytes.Put16(plain,0,32);Bytes.Put16(plain,4,2);Bytes.Put16(plain,16,0x1b19);Bytes.Put16(plain,18,11);Bytes.Put32(plain,20,0xffffffff);
            byte[] record=FirmwarePackage.EncodeRecord(plain,data);Check(FirmwarePackage.CheckRecord(record,data,2).Length==32,"Integrity record round trip");
            corrupt=(byte[])data.Clone();corrupt[5]^=1;Reject(()=>FirmwarePackage.CheckRecord(record,corrupt,2),"Reject payload corruption");Reject(()=>FirmwarePackage.CheckRecord(record,data,1),"Reject wrong record type");
            corrupt=(byte[])record.Clone();corrupt[3]^=1;Reject(()=>FirmwarePackage.DecodeRecord(corrupt),"Reject integrity header corruption");
            Reject(()=>FirmwarePackage.Build(new byte[12]),"Reject unapproved firmware source");Reject(()=>FirmwarePackage.ModifyContainer(new byte[4096]),"Reject malformed embedded file table");
            BackupLink.Guard(new byte[]{0x12,0,0,0,36,0},36,null,false,false);Check(true,"Allow standard INQUIRY before identity");
            foreach(int opcode in new[]{0xfb00,0xfb01,0xfb02,0xfb04,0xfc12})Reject(()=>BackupLink.Guard(Cdb(opcode,0,256),16,null,true,true),"Block flash erase/program/key command "+opcode.ToString("x4"));
            Reject(()=>BackupLink.Guard(Cdb(0xfd05,0,256),256,null,false,true),"Block reads before identity");Reject(()=>BackupLink.Guard(Cdb(0xfd05,0,256),256,null,true,false),"Block flash reads before RAM reader");
            Reject(()=>BackupLink.Guard(Cdb(0xfd05,0x7ff80,256),256,null,true,true),"Block reads beyond physical flash");Reject(()=>BackupLink.Guard(Cdb(0xfd05,0xffffffff,256),256,null,true,true),"Block overflowing flash address");
            BackupLink.Guard(Cdb(0xfd05,0x7ff00,256),256,null,true,true);Check(true,"Include final reserved 256 bytes");
            byte[] block=new byte[512];var write=Cdb(0xfb06,0x12000,512);write[8]=0;Bytes.Put16(write,9,Bytes.Crc16(block));BackupLink.Guard(write,0,block,true,false);Check(true,"Allow bounded RAM reader upload");
            Reject(()=>BackupLink.Guard(write,0,block,true,true),"Block loader overwrite when reader already running");
            write=Cdb(0xfb06,0x11fff,512);write[8]=0;Bytes.Put16(write,9,Bytes.Crc16(block));Reject(()=>BackupLink.Guard(write,0,block,true,false),"Block RAM writes below reader region");
            write=Cdb(0xfb06,0x14b00,512);write[8]=0;Bytes.Put16(write,9,Bytes.Crc16(block));Reject(()=>BackupLink.Guard(write,0,block,true,false),"Block RAM writes beyond reader region");
            Reject(()=>BackupLink.Guard(Cdb(0xfb08,0x12000,0),16,null,true,false),"Block wrong RAM entry argument");
            byte[] image=Image("JS_3103_DG","1.46");var id=FirmwareIdentity.Parse(image);Check(id.Product=="JS_3103_DG" && id.Version=="1.46" && id.Base==0x1000,"Parse stock firmware metadata and CRC");id.RequireStock();Check(true,"Accept tested stock configuration");
            byte[] image147=Image("JS_3103_DG","1.47");FirmwareIdentity.Parse(image147).RequireStock();Check(true,"Accept community-tested stock firmware 1.47");
            Reject(()=>FirmwareIdentity.Parse(Image("JS_3103_DG","1.53")).RequireStock(),"Block untested stock firmware 1.53");
            Reject(()=>FirmwareIdentity.Parse(Image("JS_3103_DV","1.47")).RequireStock(),"Firmware 1.47 does not bypass the receiver product check");
            Reject(()=>FirmwareIdentity.Parse(Image("JS_3103_U_DG","5.12")).RequireStock(),"Block already-converted receiver");Reject(()=>FirmwareIdentity.Parse(Image("JS_3103_DG","1.35")).RequireStock(),"Block untested stock version");Reject(()=>FirmwareIdentity.Parse(new byte[0x80000]),"Reject blank flash");
            corrupt=(byte[])image.Clone();corrupt[0x1008]^=1;Reject(()=>FirmwareIdentity.Parse(corrupt),"Reject corrupt firmware header");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),image);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),image);
            var backup=new BackupRecord { CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic-disk",UsbId="synthetic-usb",Sha256=Bytes.Hash(image),Product=id.Product,Version=id.Version,TwoPassMatch=true};
            string manifest=Path.Combine(temp,"manifest.json");backup.Save(manifest);Check(BackupRecord.Load(manifest).Sha256==backup.Sha256,"Reload and verify durable backup pair");
            corrupt=(byte[])image.Clone();corrupt[0x5000]^=1;File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),corrupt);Reject(()=>BackupRecord.Load(manifest),"Reject mismatching backup copies");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),new byte[10]);Reject(()=>BackupRecord.Load(manifest),"Reject truncated backup");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),image147);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),image147);
            var backup147=new BackupRecord { CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic-disk",UsbId="synthetic-usb",Sha256=Bytes.Hash(image147),Product="JS_3103_DG",Version="1.47",TwoPassMatch=true };
            string manifest147=Path.Combine(temp,"manifest-147.json");backup147.Save(manifest147);Check(BackupRecord.Load(manifest147).Version=="1.47","Resume a verified two-pass firmware 1.47 backup");
            BackupRecord.Load(manifest147).RequireConversion();Check(true,"Allow conversion for verified 1.47 backup");
            foreach(string version in new[]{"1.52","1.53"})
            {
                var newer=Image("JS_3103_DG",version);
                File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),newer);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),newer);
                var recordNew=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="PRIVATE-DISK",UsbId="PRIVATE-USB",Sha256=Bytes.Hash(newer),Product="JS_3103_DG",Version=version,TwoPassMatch=true};
                string pathNew=Path.Combine(temp,"manifest-"+version+".json");recordNew.Save(pathNew);
                var verified=BackupRecord.Load(pathNew);
                Check(verified.Version==version && !verified.CanConvert,"Verify and resume unsupported "+version+" backup without enabling conversion");
                Reject(()=>verified.RequireConversion(),"Final conversion guard rejects "+version);
                string report=verified.CompatibilityReport();
                Check(report.Contains("Firmware: "+version) && report.Contains("Conversion: blocked") && report.Contains("Header offset: 0x1000"),"Report shows verified "+version+" identity and blocked status");
                Check(!report.Contains("PRIVATE-DISK") && !report.Contains("PRIVATE-USB") && !report.Contains(recordNew.Sha256) && !report.Contains(temp) && !report.Contains(recordNew.CreatedUtc),"Report excludes per-device IDs, dump hash, local path and timestamp");
                byte[] changed=(byte[])newer.Clone();changed[0x5000]^=1;
                File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),changed);
                Reject(()=>BackupRecord.Load(pathNew),"Reject corrupted "+version+" backup even in diagnostics mode");
                File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),changed);
                Reject(()=>BackupRecord.Load(pathNew),"Reject matching but hash-altered "+version+" backup");
            }
            var mislabeled=Image("JS_3103_DG","1.53");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),mislabeled);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),mislabeled);
            var tampered=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic",UsbId="synthetic",Sha256=Bytes.Hash(mislabeled),Product="JS_3103_DG",Version="1.47",TwoPassMatch=true};
            string tamperedPath=Path.Combine(temp,"manifest-tampered.json");tampered.Save(tamperedPath);
            Reject(()=>BackupRecord.Load(tamperedPath),"Manifest cannot relabel 1.53 as 1.47");
            var strange=Image("JS_3103_DG","ABCD");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),strange);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),strange);
            var strangeRecord=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic",UsbId="synthetic",Sha256=Bytes.Hash(strange),Product="JS_3103_DG",Version="ABCD",TwoPassMatch=true};
            string strangePath=Path.Combine(temp,"manifest-strange.json");strangeRecord.Save(strangePath);
            var verifiedStrange=BackupRecord.Load(strangePath);
            Check(!verifiedStrange.CompatibilityReport().Contains("ABCD") && !verifiedStrange.CanConvert,"Unrecognized version text is redacted and blocked");
            var wrongProduct=Image("PRIVATE-PRODUCT","1.47");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),wrongProduct);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),wrongProduct);
            var other=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic",UsbId="synthetic",Sha256=Bytes.Hash(wrongProduct),Product="PRIVATE-PRODUCT",Version="1.47",TwoPassMatch=true};
            string otherPath=Path.Combine(temp,"manifest-other.json");other.Save(otherPath);
            var verifiedOther=BackupRecord.Load(otherPath);
            Reject(()=>verifiedOther.RequireConversion(),"Valid backup cannot bypass product check");
            Check(!verifiedOther.CompatibilityReport().Contains("PRIVATE-PRODUCT"),"Unrecognized product metadata is redacted");
            var misplaced=Image("JS_3103_DG","1.47");Buffer.BlockCopy(misplaced,0x1000,misplaced,0,32);for(int i=0x1000;i<0x1020;i++)misplaced[i]=255;
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),misplaced);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),misplaced);
            var offsetRecord=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic",UsbId="synthetic",Sha256=Bytes.Hash(misplaced),Product="JS_3103_DG",Version="1.47",TwoPassMatch=true};
            string offsetPath=Path.Combine(temp,"manifest-offset.json");offsetRecord.Save(offsetPath);
            var verifiedOffset=BackupRecord.Load(offsetPath);
            Reject(()=>verifiedOffset.RequireConversion(),"Valid backup cannot bypass required header offset");
            Check(verifiedOffset.CompatibilityReport().Contains("Header offset: 0x0"),"Report reflects actual verified header offset");
            Reject(()=>new BackupRecord().RequireConversion(),"Unverified record cannot authorize conversion");
            Reject(()=>new BackupRecord().CompatibilityReport(),"Unverified record cannot produce a report");
            // Synthetic fixtures describe root headers only; these are not hardware dumps.
            var layout=Image("JS_3103_DG","1.53");
            RootEntry(layout,0,"uboot.boot",0x2000,0x2000,false);
            RootEntry(layout,1,"app_dir_head",0x4000,0x70000,false);
            RootEntry(layout,2,"VM",0x7cf00,0x2000,false);
            RootEntry(layout,3,"BTIF",0x7ef00,0x100,false);
            RootEntry(layout,4,"PRIVATE_NAME",0x7f000,0x100,true);
            string summary=FlashLayoutDiagnostic.Summarize(layout,FirmwareIdentity.Parse(layout));
            Check(summary.Contains("CRC-checked") && summary.Contains("VM: offset 0x7CF00, length 0x2000") && summary.Contains("BTIF: offset 0x7EF00, length 0x100"),"Report conditional VM/BTIF ranges from verified synthetic root");
            Check(summary.Contains("uboot.boot: offset 0x2000") && summary.Contains("app_dir_head: offset 0x4000") && !summary.Contains("PRIVATE_NAME"),"Report only allowlisted structural names");
            File.WriteAllBytes(Path.Combine(temp,"flash-pass-1.bin"),layout);File.WriteAllBytes(Path.Combine(temp,"flash-pass-2.bin"),layout);
            var layoutRecord=new BackupRecord {CreatedUtc=DateTime.UtcNow.ToString("O"),DiskPnpId="synthetic",UsbId="synthetic",Sha256=Bytes.Hash(layout),Product="JS_3103_DG",Version="1.53",TwoPassMatch=true};
            string layoutPath=Path.Combine(temp,"manifest-layout.json");layoutRecord.Save(layoutPath);
            var layoutVerified=BackupRecord.Load(layoutPath);
            Check(layoutVerified.CompatibilityReport().Contains("VM: offset 0x7CF00") && !layoutVerified.CanConvert,"Layout report is integrated without enabling unsupported conversion");
            var badTable=(byte[])layout.Clone();badTable[0x1020+4*32]^=1;
            Check(FlashLayoutDiagnostic.Summarize(badTable,FirmwareIdentity.Parse(badTable)).Contains("unavailable"),"Invalid trailing entry CRC withholds partial layout");
            var badRange=(byte[])layout.Clone();RootEntry(badRange,4,"OTHER",0x7f000,0xffffffff,true);
            Check(FlashLayoutDiagnostic.Summarize(badRange,FirmwareIdentity.Parse(badRange)).Contains("unavailable"),"Reject overflowing root range");
            var duplicate=(byte[])layout.Clone();RootEntry(duplicate,4,"VM",0x7df00,0x1000,true);
            Check(FlashLayoutDiagnostic.Summarize(duplicate,FirmwareIdentity.Parse(duplicate)).Contains("VM: ambiguous"),"Duplicate named regions are not asserted");
            var overlap=(byte[])layout.Clone();RootEntry(overlap,2,"VM",0x1020,0x100,false);
            Check(FlashLayoutDiagnostic.Summarize(overlap,FirmwareIdentity.Parse(overlap)).Contains("VM: ambiguous"),"A region overlapping the table is not asserted");
            var noRegions=Image("JS_3103_DG","1.53");RootEntry(noRegions,0,"UNKNOWN",0x2000,0x100,true);
            Check(FlashLayoutDiagnostic.Summarize(noRegions,FirmwareIdentity.Parse(noRegions)).Contains("VM: not found at root"),"Absent root entry is not treated as absence from flash");
            var unterminated=Image("JS_3103_DG","1.53");for(int i=0;i<128;i++)RootEntry(unterminated,i,"OTHER",0x4000,0x100,false);
            Check(FlashLayoutDiagnostic.Summarize(unterminated,FirmwareIdentity.Parse(unterminated)).Contains("unavailable"),"Bounded reader rejects unterminated root table");
            Check(FlashLayoutDiagnostic.Summarize(Image("JS_3103_DG","1.53"),FirmwareIdentity.Parse(Image("JS_3103_DG","1.53"))).Contains("unavailable"),"Missing root table remains a diagnostic limitation");
            // Follow-up diagnostics distinguish parser failure stages without revealing bytes.
            string failedCrc=FlashLayoutDiagnostic.Summarize(badTable,FirmwareIdentity.Parse(badTable));
            Check(failedCrc.Contains("4 valid header(s); entry 5 at 0x10A0 failed header CRC") && !failedCrc.Contains("VM: offset"),"Identify first CRC failure and withhold partial region metadata");
            string failedBounds=FlashLayoutDiagnostic.Summarize(badRange,FirmwareIdentity.Parse(badRange));
            Check(failedBounds.Contains("5 CRC-valid header(s); terminated") && failedBounds.Contains("first relative range outside flash: entry 5") && failedBounds.Contains("first absolute range outside flash: entry 5"),"Distinguish range failure from CRC failure");
            var absoluteCandidate=(byte[])layout.Clone();RootEntry(absoluteCandidate,4,"OTHER",0x80f00,0x100,true);
            string hypothesis=FlashLayoutDiagnostic.Summarize(absoluteCandidate,FirmwareIdentity.Parse(absoluteCandidate));
            Check(hypothesis.Contains("first relative range outside flash: entry 5") && hypothesis.Contains("absolute-offset hypothesis also fits") && !hypothesis.Contains("VM: offset"),"Report an unconfirmed absolute-offset hypothesis without asserting regions");
            string absent=FlashLayoutDiagnostic.Summarize(Image("JS_3103_DG","1.53"),FirmwareIdentity.Parse(Image("JS_3103_DG","1.53")));
            Check(absent.Contains("entry 1 at 0x1020 is a uniform blank block"),"Distinguish a blank first entry from CRC corruption");
            string noEnd=FlashLayoutDiagnostic.Summarize(unterminated,FirmwareIdentity.Parse(unterminated));
            Check(noEnd.Contains("128 valid header(s); no terminating entry"),"Identify reached table limit without exposing headers");
            var plainRoot=(byte[])layout.Clone();for(int i=0;i<5;i++)Buffer.BlockCopy(Enc(Bytes.Part(plainRoot,0x1020+i*32,32)),0,plainRoot,0x1020+i*32,32);
            string plainReport=FlashLayoutDiagnostic.Summarize(plainRoot,FirmwareIdentity.Parse(plainRoot));
            Check(plainReport.Contains("Root file table: unavailable under documented format") && plainReport.Contains("Plaintext candidate metadata (unconfirmed format)") && plainReport.Contains("VM: offset 0x7CF00") && !plainReport.Contains("PRIVATE_NAME"),"Fully verified alternate plaintext headers are explicitly labeled unconfirmed");
            var lonePlain=Image("JS_3103_DG","1.53");RootEntry(lonePlain,0,"VM",0x7cf00,0x2000,true);
            Buffer.BlockCopy(Enc(Bytes.Part(lonePlain,0x1020,32)),0,lonePlain,0x1020,32);
            Check(!FlashLayoutDiagnostic.Summarize(lonePlain,FirmwareIdentity.Parse(lonePlain)).Contains("candidate metadata"),"Lone plaintext CRC match cannot assert metadata");
            var plainDamaged=(byte[])plainRoot.Clone();plainDamaged[0x10a0]^=1;
            Check(!FlashLayoutDiagnostic.Summarize(plainDamaged,FirmwareIdentity.Parse(plainDamaged)).Contains("candidate metadata"),"Partial plaintext table cannot assert metadata");
            // Jared's actual test.2 result is a complete table with one failing
            // relative range; the geometry below is synthetic, not his dump.
            var terminalTail=(byte[])layout.Clone();RootEntry(terminalTail,4,"PRIVATE_TAIL",0x80f00,0x100,true,0x10);
            string tail=FlashLayoutDiagnostic.Summarize(terminalTail,FirmwareIdentity.Parse(terminalTail));
            Check(tail.Contains("Entry 5 (name redacted; reserved marker set; terminal): length 0x100; relative: outside flash; absolute: 0x7FF00..0x80000 [extends into reserved tail]") && !tail.Contains("PRIVATE_TAIL"),"Bounded terminal range is compared without exposing unknown name or claiming addressing mode");
            Check(tail.Contains("Entry 3 (VM; reserved marker clear): length 0x2000; relative: 0x7CF00..0x7EF00; absolute: 0x7BF00..0x7DF00"),"Recognized regions include both candidate interpretations");
            Check(tail.Contains("Root address comparison (candidates only") && tail.Contains("A fitting range does not establish the addressing mode"),"Candidate ranges remain explicitly unconfirmed");
            Check(!failedCrc.Contains("Root address comparison"),"Incomplete invalid table withholds candidate geometry");
            Check(!noEnd.Contains("Root address comparison"),"Unterminated table withholds candidate geometry");
            Check(failedBounds.Contains("both candidates outside flash; range withheld") && !failedBounds.Contains("FFFFFFFF"),"Unbounded geometry is withheld rather than exporting arbitrary fields");
            var hidden=(byte[])layout.Clone();RootEntry(hidden,1,"PRIVATE_MIDDLE",0x4000,0x100,false);
            string hiddenReport=FlashLayoutDiagnostic.Summarize(hidden,FirmwareIdentity.Parse(hidden));
            Check(!hiddenReport.Contains("PRIVATE_MIDDLE") && !hiddenReport.Contains("Entry 2 ("),"Unrecognized nonterminal fitting entry is not exported");
            string tableOverlap=FlashLayoutDiagnostic.Summarize(overlap,FirmwareIdentity.Parse(overlap));
            Check(tableOverlap.Contains("relative: 0x1020..0x1120 [intersects root header/table]"),"Candidate intersection with the header/table is labeled");
            var baseline=(byte[])terminalTail.Clone();byte[] stock147=Image("JS_3103_DG","1.47");Buffer.BlockCopy(stock147,0x1000,baseline,0x1000,32);
            var stockId=FirmwareIdentity.Parse(baseline);
            Check(stockId.CanConvert && FlashLayoutDiagnostic.Summarize(baseline,stockId).Contains("Entry 5 (name redacted; reserved marker set; terminal)"),"Same comparison is available for known-version baseline without altering allowlist");
            // Header encoding comparison is separate from conversion eligibility.
            // These are deliberately synthetic, non-device encoding parameters.
            var synthetic=EncodingImage("JS_3103_DG","1.53",0x1234,false);
            var stockSeed=EncodingDiagnostic.ImageSeed(synthetic,"JS_3103_DG","1.53");
            Check(stockSeed.HasValue && stockSeed.Value==0x1234,"Unique SFC encoding candidate from CRC-checked terminated application table");
            Check(!FirmwareIdentity.Parse(synthetic).CanConvert,"Encoding candidate cannot unlock unsupported stock version");
            var nested=EncodingImage("JS_3103_DG","1.47",0x4321,true);
            Check(EncodingDiagnostic.ImageSeed(nested,"JS_3103_DG","1.47")==0x4321,"Nested application area header with CRC-checked inner table");
            var damaged=(byte[])synthetic.Clone();damaged[0x2b20+3*32]^=1;
            Check(!EncodingDiagnostic.ImageSeed(damaged,"JS_3103_DG","1.53").HasValue,"Damaged application header yields unavailable, not mismatch");
            var wrongRoot=(byte[])synthetic.Clone();wrongRoot[0x1060]^=1;
            Check(!EncodingDiagnostic.ImageSeed(wrongRoot,"JS_3103_DG","1.53").HasValue,"Damaged root table cannot supply app directory");
            var missing=(byte[])synthetic.Clone();AppEntry(missing,0x2b20,3,"OTHER",0x1000,0x7cf00,0x10,true,0x1234);
            Check(!EncodingDiagnostic.ImageSeed(missing,"JS_3103_DG","1.53").HasValue,"Missing reserved PRCT entry makes encoding result unavailable");
            var segment=Bytes.Part(EncodingImage("JS_3103_U_DG","5.12",0x1234,false),0,0x5000);
            var otherSegment=Bytes.Part(EncodingImage("JS_3103_U_DG","5.12",0x4321,true),0,0x5000);
            var four=UfwFixture(new[]{segment,segment,segment,segment});
            var alternate=UfwFixture(new[]{otherSegment,otherSegment,otherSegment,otherSegment});
            Check(EncodingDiagnostic.FlashSegments(four).Count==4,"CRC-checked UFW table and four flash segments");
            Check(EncodingDiagnostic.Outcome(stockSeed,EncodingDiagnostic.VariantSeed(four))=="match","Matching official-format synthetic variant reports only match");
            Check(EncodingDiagnostic.Outcome(stockSeed,EncodingDiagnostic.VariantSeed(alternate))=="no match","Different verified variant reports only no match");
            var inconsistent=UfwFixture(new[]{segment,segment,segment,otherSegment});
            Check(EncodingDiagnostic.Outcome(stockSeed,EncodingDiagnostic.VariantSeed(inconsistent)).StartsWith("unavailable"),"Inconsistent segment encoding is unavailable, not no match");
            var corruptUfw=(byte[])four.Clone();corruptUfw[corruptUfw.Length-1]^=1;
            Check(EncodingDiagnostic.FlashSegments(corruptUfw)==null,"Corrupt UFW flash payload rejected");
            var corruptTable=(byte[])four.Clone();corruptTable[0x40]^=1;
            Check(EncodingDiagnostic.FlashSegments(corruptTable)==null,"Corrupt UFW table rejected");
            Check(EncodingDiagnostic.FlashSegments(UfwFixture(new[]{segment}))==null,"Incomplete variant segment set stays unavailable");
            Check(EncodingDiagnostic.Outcome(null,stockSeed).StartsWith("unavailable"),"Invalid receiver evidence is unavailable, not no match");
            Check(EncodingDiagnostic.Compare(synthetic,FirmwareIdentity.Parse(synthetic),null).Contains("not run"),"No package selected is explicit");
            Check(EncodingDiagnostic.Compare(synthetic,FirmwareIdentity.Parse(synthetic),new byte[64]).Contains("validation failed"),"Unverified vendor input yields no match claim");
            Reject(()=>FirmwarePackage.ReadDiagnosticVariants(new byte[64]),"Diagnostic variant reader rejects non-allowlisted updater");
            if(args.Length==2)
            {
                byte[] original=FirmwarePackage.ReadOfficial(args[0]);byte[] built=FirmwarePackage.Build(original);string output=Path.GetFullPath(args[1]);File.WriteAllBytes(output,built);
                var r=FirmwarePackage.DecodeRecord(Bytes.Part(built,built.Length-64,32));int n=(int)Bytes.U32(r,12);byte[] q=Bytes.Part(built,built.Length-64-n,n);FirmwarePackage.CheckRecord(Bytes.Part(built,built.Length-64,32),q,2);FirmwarePackage.CheckRecord(Bytes.Part(built,built.Length-32,32),Bytes.Part(built,0,built.Length-32),1);
                Check(Bytes.Hash(original)==FirmwarePackage.OfficialHash,"Real official package fingerprint");Check(FirmwarePackage.Inflate(q).Length==2586624,"Real repacked package expands correctly");Check(true,"Both real output integrity records match");Console.WriteLine("Prepared offline fixture: "+output);
            }
            Console.WriteLine(checks+" checks passed. No hardware commands sent.");return 0;
        }
        catch(Exception e) {Console.Error.WriteLine(e);return 1;}
        finally {if(Directory.Exists(temp))Directory.Delete(temp,true);}
    }
}
