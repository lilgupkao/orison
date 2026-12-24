using System;
using System.IO;

// The window title, error boxes and menu all read this name.
static class Title {
    public const string Name="Stillmere";
}

// Shared options. settings.txt keeps the original three lines so old files still load.
static class Options {
    public static int Zoom=100;
    public static bool Fullscreen;
    public static void Load(){
        try{
            if(!File.Exists("settings.txt"))return;
            var lines=File.ReadAllLines("settings.txt");
            int v;
            if(lines.Length>1&&int.TryParse(lines[0],out v))Sound.Volume=Math.Max(0,Math.Min(100,v));
            if(lines.Length>1&&int.TryParse(lines[1],out v))Zoom=Math.Max(60,Math.Min(160,v));
            if(lines.Length>2&&int.TryParse(lines[2],out v))Music.Volume=Math.Max(0,Math.Min(100,v));
            if(lines.Length>3&&int.TryParse(lines[3],out v))Fullscreen=v!=0;
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public static void Save(){
        if(!Sound.Active)return;
        try{
            File.WriteAllLines("settings.txt",new[]{
                Sound.Volume.ToString(),Zoom.ToString(),Music.Volume.ToString(),Fullscreen?"1":"0"
            });
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
}
