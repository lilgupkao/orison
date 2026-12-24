using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

// Footsteps and animal sounds. Replace the .wav files in audio to use your own.
static class Voices {
    [DllImport("winmm.dll",EntryPoint="mciSendStringW",CharSet=CharSet.Unicode)]
    static extern int Send(string command,IntPtr result,int length,IntPtr window);
    static readonly Dictionary<string,bool> loaded=new Dictionary<string,bool>();
    internal static int Run(string command){
        try{return Send(command,IntPtr.Zero,0,IntPtr.Zero);}
        catch(DllNotFoundException){return 1;}
        catch(EntryPointNotFoundException){return 1;}
    }
    public static void Play(string name,double loudness){
        bool ok;
        if(!loaded.TryGetValue(name,out ok)){
            var file=Path.GetFullPath("audio/"+name+".wav");
            ok=File.Exists(file)&&Run("open \""+file+"\" type mpegvideo alias fx_"+name)==0;
            loaded[name]=ok;
        }
        if(!ok)return;
        int volume=(int)(Sound.Volume*10*Math.Max(0,Math.Min(1,loudness)));
        Run("setaudio fx_"+name+" volume to "+volume);
        Run("play fx_"+name+" from 0");
    }
}
// A quiet looping sound for each area; it fades when you move to another.
static class Ambience {
    static string playing="";
    static double level;
    static int sent=-1;
    public static void Update(string name,double loudness,double dt){
        if(name!=playing){
            level-=dt/.6;
            if(level<=0||playing==""){
                Voices.Run("close amb");playing=name;level=0;sent=-1;
                if(Voices.Run("open \""+Path.GetFullPath("audio/"+name+".wav")+"\" type mpegvideo alias amb")==0){
                    Voices.Run("setaudio amb volume to 0");Voices.Run("play amb repeat");
                }
            }
        }else level=Math.Min(1,level+dt/1.5);
        int now=(int)(Math.Max(0,level)*Sound.Volume*10*loudness);
        if(now!=sent){Voices.Run("setaudio amb volume to "+now);sent=now;}
    }
}
sealed partial class World {
    readonly Random voiceDice=new Random();
    readonly Dictionary<Thing,bool> fleeing=new Dictionary<Thing,bool>();
    double lastX,lastY,walked=12,still,nextCall=1;
    int foot;
    public void Noises(double dt){
        double mx=hero.x-lastX,my=(hero.y-lastY)/.75,moved=Math.Sqrt(mx*mx+my*my);
        lastX=hero.x;lastY=hero.y;
        Ambience.Update(Zone==1?"area_ochre":Zone==2?"area_underworks":"area_meadow",Fight!=null?.2:.5,dt);
        if(Fight!=null||Switching||Panel!=0)return;
        // One footstep for every half of the walk animation.
        if(moved>0&&moved<20){
            still=0;walked+=moved;
            if(walked>=16.3){
                walked-=16.3;foot=1-foot;
                Voices.Play((Zone==2?"stone":"step")+(foot+1),.45);
            }
        }else if((still+=dt)>.15)walked=12;

        Thing near=null;double best=150;
        foreach(var o in wildlife){
            double dx=o.x-hero.x,dy=(o.y-hero.y)*1.4,d=Math.Sqrt(dx*dx+dy*dy);
            bool flee=o.Flight>0&&o.Steps>0,was;
            fleeing.TryGetValue(o,out was);fleeing[o]=flee;
            if(flee&&!was&&d<150)Voices.Play(o.Art.Name=="crane"?"wings":"rustle",1-d/200);
            if(d<best){best=d;near=o;}
        }
        nextCall-=dt;
        if(near==null){nextCall=Math.Min(nextCall,.6);return;}
        if(nextCall>0)return;
        nextCall=3+voiceDice.NextDouble()*4;
        Voices.Play(near.Art.Name=="crane"?"bird"+(1+voiceDice.Next(2)):"hare",1-best/200);
    }
}
