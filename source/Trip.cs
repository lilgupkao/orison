using System;
using System.IO;
using System.Collections.Generic;

sealed partial class World {
    readonly int tripSeed;
    readonly HashSet<string> cutPlants=new HashSet<string>();
    static string PlantKey(Thing o){return o.Art.Name+" "+o.X+" "+o.Y+" "+o.Row;}
    const int TripVersion=0x534D5001;
    static int ReadBound(BinaryReader reader,int max){
        int n=reader.ReadInt32();
        if(n<0||n>max)throw new InvalidDataException("Camp record out of range.");
        return n;
    }
    public bool SaveTrip(string path){
        try{
            using(var a=new BinaryWriter(File.Create(path+".tmp"))){
                a.Write(TripVersion);a.Write(tripSeed);
                a.Write(hero.X);a.Write(hero.Y);
                a.Write(Health);a.Write(spear);a.Write(armor);
                for(int i=0;i<24;i++)a.Write(Bag[i]);
                a.Write(edge[0]);a.Write(edge[1]);
                a.Write(day);a.Write(meal);a.Write(merchantStock);a.Write(bench);a.Write(cloth);a.Write(finds);
                a.Write(false); // Legacy mobile tent slot. Sites come from the trip seed.
                foreach(bool visited in helped)a.Write(visited);
                a.Write(serial);a.Write(Crew.Count);
                foreach(var b in Crew){
                    a.Write(b.Serial);a.Write(b.Body);a.Write(b.Drive);a.Write(b.Tool);a.Write(b.Hp);a.Write(b.Active);
                }
                a.Write(Groups.Count);
                foreach(var g in Groups){
                    a.Write(g.x);a.Write(g.y);a.Write(g.cleared);a.Write(Math.Max(0,g.respawnAt-clock));a.Write(g.waitForExit);
                }
                a.Write(cutPlants.Count);foreach(var key in cutPlants)a.Write(key);
                a.Write(drops.Count);
                foreach(var o in drops){
                    a.Write(o.Frame+(o.Art.Name=="parts"?13:0));a.Write(o.X);a.Write(o.Y);
                }
                a.Write(TripVersion);WriteExpedition(a);
            }
            if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
            note="Game saved. Resume on your next launch.";return true;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        note="Could not save. Check folder permissions.";return false;
    }
    public static World ContinueTrip(string path){
        if(File.Exists(path))try{
            using(var r=new BinaryReader(File.OpenRead(path))){
                if(r.ReadInt32()!=TripVersion)throw new InvalidDataException();
                var w=new World(r.ReadInt32());w.Restore(r);
                if(r.ReadInt32()!=TripVersion)throw new InvalidDataException();
                w.ReadExpedition(r);w.Notice("Camp save restored");return w;
            }
        }catch(Exception e){
            if(!(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException||e is FormatException))throw;
            var clean=new World();clean.Notice("Could not read camp save. Started fresh.");return clean;
        }
        var game=new World();game.Notice("Rover east of camp    ·    E / A   Interact    ·    M / LB   Map");
        return game;
    }
    void Restore(BinaryReader r){
        int x=r.ReadInt32(),y=r.ReadInt32();
        if(x>=5000?(!OnMesa(x,y)&&!(x>=10000&&x<10000+Width&&y>=0&&y<Height&&(Art["vaultWalk"].Pixels[y*Width+x-10000]&255)!=0)):x<West||x>=West+Width||y<North||y>=North+Height)throw new InvalidDataException();
        Health=ReadBound(r,12);spear=r.ReadBoolean();armor=r.ReadBoolean();
        for(int i=0;i<24;i++)Bag[i]=ReadBound(r,999999);
        edge[0]=ReadBound(r,12);edge[1]=ReadBound(r,12);
        day=ReadBound(r,10000000);meal=ReadBound(r,1);merchantStock=ReadBound(r,2);
        bench=r.ReadBoolean();cloth=ReadBound(r,2);finds=ReadBound(r,31);
        if(r.ReadBoolean()){r.ReadInt32();r.ReadInt32();}
        RefreshCamps();
        for(int i=0;i<helped.Length;i++)helped[i]=r.ReadBoolean();
        serial=ReadBound(r,999999);
        int count=ReadBound(r,6);
        for(int i=0;i<count;i++){
            var u=new Companion{Serial=ReadBound(r,serial),Body=ReadBound(r,1),Drive=ReadBound(r,2),Tool=ReadBound(r,Companion.Tools.Length-1)};
            u.Hp=ReadBound(r,u.Max);u.Active=r.ReadBoolean();Crew.Add(u);
        }
        if(Deployment>2||r.ReadInt32()!=Groups.Count)throw new InvalidDataException();
        foreach(var g in Groups){
            if(r.ReadInt32()!=g.x||r.ReadInt32()!=g.y)throw new InvalidDataException();
            g.cleared=r.ReadBoolean();g.respawnAt=r.ReadDouble();g.waitForExit=r.ReadBoolean();
            foreach(var m in g.members){
                var enemy=m.unit;
                if(g.cleared){enemy.Row=3;enemy.Frame=7;}
                if(g.respawnAt>0)scenery.Remove(enemy);
            }
        }
        count=ReadBound(r,100000);
        for(int i=0;i<count;i++)cutPlants.Add(r.ReadString());
        Predicate<Thing> cut=o=>(o.Art.Name=="bloom"||o.Art.Name=="water")&&cutPlants.Contains(PlantKey(o));
        scenery.RemoveAll(cut);foreach(var bin in districts)if(bin!=null)bin.RemoveAll(cut);
        count=ReadBound(r,100000);
        for(int i=0;i<count;i++)Drop(ReadBound(r,21),r.ReadInt32(),r.ReadInt32(),false);
        try{PlaceHero(x,y);}catch(InvalidDataException){if(x<10000)throw;PlaceHero(10296,285);}
        UpdateHomes(1);camX=hero.x;camY=hero.y-7;
    }
}