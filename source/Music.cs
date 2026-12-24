using System;
using System.IO;
using System.Runtime.InteropServices;

// Background music. Put .mp3 or .wav files in the music folder.
static class Music {
    [DllImport("winmm.dll",EntryPoint="mciSendStringW",CharSet=CharSet.Unicode)]
    static extern int Send(string command,IntPtr result,int length,IntPtr window);
    public static int Volume=50;
    static string playing="";
    static double level;
    static int sent=-1;

    static int Run(string command){
        try{return Send(command,IntPtr.Zero,0,IntPtr.Zero);}
        catch(DllNotFoundException){return 1;}
        catch(EntryPointNotFoundException){return 1;}
    }
    // The first name that has a file wins.
    static string Find(string[] names){
        foreach(var name in names)foreach(var type in new[]{".mp3",".wav"}){
            var file="music/"+name+type;
            if(File.Exists(file))return Path.GetFullPath(file);
        }
        return "";
    }
    static void Start(string file){
        Run("close bgm");playing=file;level=0;sent=-1;
        if(file=="")return;
        int error=Run("open \""+file+"\" type mpegvideo alias bgm");
        if(error==0){Run("setaudio bgm volume to 0");error=Run("play bgm repeat");}
        if(error!=0)try{File.WriteAllText("music-error.txt","Could not play "+file+" (error "+error+")");}
            catch(IOException){}catch(UnauthorizedAccessException){}
    }
    // Called every frame: fade the old track out, then fade the new one in.
    public static void Update(string[] names,double dt){
        var file=Find(names);
        if(file!=playing){
            level-=dt/.4;
            if(level<=0||playing=="")Start(file);
        }else level=Math.Min(1,level+dt/.8);
        int now=(int)(Math.Max(0,level)*Volume*10);
        if(playing!=""&&now!=sent){Run("setaudio bgm volume to "+now);sent=now;}
    }
}
sealed partial class World {
    // Which music fits right now, best choice first.
    public string[] MusicCue(){
        if(Fight!=null&&!(Switching&&Leaving)){
            bool boss=Fight.Enemies.Exists(e=>e.Captain||e.Kind=="shepherd"||e.Kind=="atlasBot"
                ||e.Kind=="choir"||e.Kind=="mother"||e.Kind=="goliath");
            return boss?new[]{"boss","combat","explore"}:new[]{"combat","explore"};
        }
        if(Zone==1)return new[]{"ochre","explore"};
        if(Zone==2)return new[]{"underworks","explore"};
        return new[]{"explore"};
    }
}
