using System;
using System.IO;

enum SlotState { Empty, Ready, Damaged }

sealed class SlotInfo {
    public int Index;
    public SlotState State;
    public DateTime Saved;
    public int PlaySeconds;
    public int Progress;
    public string Label(){
        if(State==SlotState.Empty)return "EMPTY";
        if(State==SlotState.Damaged)return "DAMAGED";
        int m=PlaySeconds/60,s=PlaySeconds%60;
        return Saved.ToLocalTime().ToString("MM-dd HH:mm")+"  "+m.ToString()+"M"+s.ToString("D2");
    }
}

// Four story slots. These files never share a name with the demo save.
static class Slots {
    public const int Count=4;
    const int Magic=0x53544C31;
    const int Version=1;
    public static string PathFor(int slot){
        return "slot"+(slot+1)+".sav";
    }
    public static SlotInfo Read(int slot){
        var info=new SlotInfo{Index=slot,State=SlotState.Empty};
        string path=PathFor(slot);
        if(!File.Exists(path))return info;
        try{
            using(var r=new BinaryReader(File.OpenRead(path))){
                if(r.ReadInt32()!=Magic||r.ReadInt32()!=Version)throw new InvalidDataException();
                int stored=r.ReadInt32();
                if(stored!=slot+1)throw new InvalidDataException();
                info.Saved=DateTime.FromBinary(r.ReadInt64());
                info.PlaySeconds=r.ReadInt32();
                info.Progress=r.ReadInt32();
                if(info.PlaySeconds<0||info.Progress<0)throw new InvalidDataException();
                if(r.ReadInt32()!=Magic)throw new InvalidDataException();
                info.State=SlotState.Ready;
            }
        }catch(Exception e){
            if(!(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException||e is FormatException||e is ArgumentException))throw;
            info.State=SlotState.Damaged;
        }
        return info;
    }
    public static bool AnyReady(){
        for(int i=0;i<Count;i++)if(Read(i).State==SlotState.Ready)return true;
        return false;
    }
    public static bool Write(int slot,int playSeconds,int progress){
        string path=PathFor(slot);
        try{
            using(var a=new BinaryWriter(File.Create(path+".tmp"))){
                a.Write(Magic);a.Write(Version);a.Write(slot+1);
                a.Write(DateTime.UtcNow.ToBinary());
                a.Write(Math.Max(0,playSeconds));
                a.Write(Math.Max(0,progress));
                a.Write(Magic);
            }
            if(File.Exists(path))File.Replace(path+".tmp",path,null);
            else File.Move(path+".tmp",path);
            return true;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        try{if(File.Exists(path+".tmp"))File.Delete(path+".tmp");}catch(IOException){}catch(UnauthorizedAccessException){}
        return false;
    }
    public static SlotInfo Load(int slot){
        var info=Read(slot);
        if(info.State!=SlotState.Ready)throw new InvalidDataException("Slot "+(slot+1)+" cannot be loaded.");
        return info;
    }
}
