using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

sealed partial class World {
    public readonly List<Companion> Crew=new List<Companion>();
    readonly int[] edge=new int[2];
    public int Health=12;
    int serial,day,cloth,meal,merchantStock,finds;
    bool bench;
    const int Camp=5,Story=6;
    int section,row,selected,reading,paperPage;
    readonly List<Thing> camps=new List<Thing>();
    readonly Thing[] followers=new Thing[2];
    readonly List<PointF> trail=new List<PointF>();
    readonly List<Thing> echoes=new List<Thing>();
    string note="",notice="";
    double noticeTime;
    static readonly string[] chapters={"Roll call","Rain schedule","Two tickets","The evidence","Last transmission"};
    static readonly string[][] pages={
        new[]{"The bell rings. A brass teacher counts the desks.","Every chair is empty. It still leaves time for an answer.",
            "The roll ends with my name. It waits a little longer.","I say here. A green lamp comes on for the first time in years."},
        new[]{"A gardener pours its last cup over five dead stems.","Someone has drawn faces on the pots in white paint.",
            "Orison cut the water when the tenants moved away.","The gardener has been carrying dew in from the road."},
        new[]{"The bones on the bench wear a railway uniform.","A patrol machine holds out two punched tickets.",
            "One is dated the morning the bridges closed.","The other is stamped TOMORROW. The ink is still wet."},
        new[]{"Four photographs dry on a wire beside the reservoir.","A woman, a boy, a dog. In the last print the street is empty.",
            "The backs all carry the same address and date.","The last one bears a seal. Population corrected by Orison."},
        new[]{"A broken radio plays a lullaby from a memory chip.","Between verses a voice gives the names of missing children.",
            "A second voice whispers the coordinates of a school.","Then I hear the bell. The list begins again."}
    };
    static readonly int[] souvenirs={16,15,14,13,21};
    static readonly int[,] places={{566,354},{744,413},{-248,529},{1441,391},{2666,354}};
    public void Notice(string text){notice=text;noticeTime=4.4;}
    void LoadCamp(){
        Add("camp/parts",16,16,11,1,8,14);
        Add("camp/camp",96,72,8,6,48,54);
        Add("camp/echo",72,56,8,6,36,44);
        Add("camp/teacher",36,28,8,1,22,24);
        Add("camp/drives",32,28,8,3,16,23);
        Add("camp/modules",32,28,8,4,16,23);
        Add("camp/chassis",32,28,8,2,16,23);
        Add("camp/spark",8,8,4,2,4,4);
        Add("camp/status",12,10,8,3,6,9);
        Add("camp/extras",32,28,8,2,16,23);
        Add("expedition/rigs",24,20,8,3,12,17);
        Add("expedition/rigLarge",32,28,8,3,16,23);
        Add("camp/pods",24,20,8,11,12,17);
        for(int i=0;i<chapters.Length;i++){
            var pt=ClearSpot(places[i,0],places[i,1],7,4);
            echoes.Add(Place("echo",pt.X,pt.Y,i));
        }
        PlaceCamps();
        var school=echoes[0];
        var teacher=Place("teacher",school.X+16,school.Y,0);
        teacher.Radius=5;solid.Add(teacher);
        for(int i=0;i<followers.Length;i++)followers[i]=new Thing{Art=Art["chassis"],Order=800+i,Row=i};
    }
    Point ClearSpot(int x,int y,int w,int h){
        for(int t=0;t<700;t++){
            double a=t*2.4,r=Math.Sqrt(t)*3;
            int u=x+(int)(Math.Cos(a)*r),v=y+(int)(Math.Sin(a)*r*.6);
            if(!Open(u,v)||!Open(u-w,v)||!Open(u+w,v)||!Open(u,v+h)||!Open(u,v-h))continue;
            if(Homes.Exists(o=>Math.Abs(o.x-u)<82+w&&Math.Abs(o.y-v)<37+h))continue;
            if(w<=10&&t<560&&(!Open(u-22,v)||!Open(u+20,v)||!Open(u,v+8)))continue;
            if(Groups.Exists(o=>o.Nearby(u,v))&&t<580)continue;
            return new Point(u,v);
        }
        return Point.Empty;
    }
    bool SafeSite(int x,int y){
        if(Groups.Exists(g=>Length(g.x-x,(g.y-y)*1.6)<190||g.Nearby(x,y)))return false;
        if(camps.Exists(t=>Length(t.x-x,(t.y-y)*1.5)<410))return false;
        if(Homes.Exists(h=>Math.Abs(h.x-x)<145&&Math.Abs(h.y-y)<105))return false;
        if(scenery.Exists(o=>(o.Art.Name=="echo"||o.Art.Name=="columns"||o.Art.Name=="folk"||o.Art.Name=="trees"||o==hero)&&Math.Abs(x-o.x)<60&&Math.Abs(y-o.y)<34))return false;
        foreach(var o in District(x-110,y-90,220,180)){
            if(Math.Abs(x-o.x)>46||Math.Abs(y-o.y)>23)continue;
            string n=o.Art.Name;
            if(n=="trees"||n=="boat"||n=="rail"||Monument(n)||n=="debris")return false;
        }
        for(int u=-40;u<=40;u+=10)for(int v=-12;v<=20;v+=8)if(!Open(x+u,y+v))return false;
        return true;
    }
    void PlaceCamps(){
        var r=new Random(tripSeed^0x2143);
        var regions=new List<Point>[21];
        for(int i=0;i<regions.Length;i++)regions[i]=new List<Point>();
        // Small, known clearings on either side of the starting meadow.
        foreach(int center in new[]{512,641})
            for(int x=center-6;x<=center+6;x++)for(int y=409;y<=421;y++)
                regions[0].Add(new Point(x,y));
        foreach(string line in File.ReadLines("art/camp/sites.txt")){
            var a=line.Split(' ');
            regions[int.Parse(a[0])+1].Add(new Point(int.Parse(a[1]),int.Parse(a[2])));
        }
        foreach(var sites in regions){
            int start=r.Next(sites.Count);
            for(int k=0;k<sites.Count;k++){
                var pt=sites[(start+k)%sites.Count];
                int x=pt.X,y=pt.Y;
                if(!SafeSite(x,y))continue;
                camps.Add(Place("camp",x,y,cloth));
                Place("echo",x+36,y+10,5);
                Predicate<Thing> grass=o=>(o.Art.Name=="sedge"||o.Art.Name=="bloom")&&Math.Abs(o.x-x)<42&&Math.Abs(o.y-y)<17;
                scenery.RemoveAll(grass);
                for(int a=(x-45-West)/128;a<=(x+45-West)/128;a++)
                    for(int b=(y-20-North)/128;b<=(y+20-North)/128;b++)
                        if(districts[a,b]!=null)districts[a,b].RemoveAll(grass);
                break;
            }
        }
    }
    void RefreshCamps(){foreach(var t in camps)t.Row=cloth+(bench?3:0);}
    bool AtFire {get{return Indoors==null&&camps.Exists(t=>Length(hero.x-t.x,(hero.y-t.y)*1.35)<64);}}
    void OpenCamp(Thing site){
        if(site==null||!AtFire)return;
        Panel=Camp;SelectSection(0);Sound.Play("open");
        if(Crew.Count>0)selected=Math.Min(selected,Crew.Count-1);
    }
    void Inspect(int i){
        reading=i;paperPage=0;Panel=Story;Sound.Play("open");
    }
    void ReadNext(){
        if(paperPage==0){paperPage=1;return;}
        if((finds&(1<<reading))==0){
            finds|=1<<reading;Bag[souvenirs[reading]]++;
            Acquired(souvenirs[reading]);Sound.Play("pickup");
        }
        Panel=0;
    }
    void StoryPanel(Battle.PenSet p,string use){
        var white=Color.WhiteSmoke;
        p.Badge(53,118,214,54,Color.FromArgb(243,16,17,18),2);
        p.Text(chapters[reading].ToUpperInvariant(),62,127,5.6f,white);
        p.Text((paperPage+1)+"  /  2",257,127,4.2f,Color.Silver,2);
        for(int i=0;i<2;i++)p.Text(pages[reading][2*paperPage+i],62,139+i*8,5,white,0,false);
        if(paperPage>0&&(finds&(1<<reading))==0)p.Text("+   "+names[souvenirs[reading]],62,162,4.5f,Color.Wheat);
        p.Text(use+"   "+(paperPage==0?"Next":"Close"),257,162,4.5f,Color.Silver,2);
    }
    internal static readonly Dictionary<string,int[]> SalvagePool=new Dictionary<string,int[]>{
        {"carrier",new[]{16,19,20,21}},{"goliath",new[]{15,17,21}},
        {"jammer",new[]{16,21,13}},{"reflector",new[]{17,19,25}},{"leech",new[]{15,16,14}},{"hunter",new[]{13,18,20}},
        {"vesper",new[]{19,13,15,16}},{"kiln",new[]{19,15,17,14}},
        {"warden",new[]{20,16,17,14}},{"fotia",new[]{18,14,17}},
        {"rook",new[]{20,14,17}},{"orb",new[]{21,13,16,15}},
        {"mantle",new[]{17,14,15,12}},{"tusk",new[]{17,14,12}},
        {"reaver",new[]{16,13,12}},
        {"pitch",new[]{14,17,18}},{"flare",new[]{19,15,13}},{"brine",new[]{15,16,14}},
        {"arcjet",new[]{21,13,15}},{"rime",new[]{20,16,17}},
        {"bellow",new[]{19,27}},{"sirocco",new[]{18,20}},{"prism",new[]{28,20}},{"tesla",new[]{21,16}},
        {"shepherd",new[]{29}},{"atlasBot",new[]{30}},{"choir",new[]{31}},{"mother",new[]{32}}
    };
    readonly Random salvageDice=new Random();
    void Salvage(Group group){
        
        for(int i=0;i<group.members.Count;i++){
            credits+=4;
            var pool=SalvagePool[group.members[i].unit.Art.Name];
            int id=pool[salvageDice.Next(pool.Length)];
            Bag[id]++;Acquired(id);
            var o=Place(id>=24?"ores":id==12?"items":"parts",hero.X+15*i-7*(group.members.Count-1),hero.Y-10,0);
            o.Frame=id>=24?id-24:id==12?12:id-13;o.Wait=1.35+i*.06;bursts.Add(o);
        }
        FloatGain("cr",4*group.members.Count);
    }
    readonly List<Thing> bursts=new List<Thing>();
    void FieldEffects(double dt){
        if(!Switching&&Panel==0)noticeTime=Math.Max(0,noticeTime-dt);
        for(int i=bursts.Count-1;i>=0;i--){
            var o=bursts[i];o.Wait-=dt;o.Height=(int)(12+12*(1.8-o.Wait));o.Fade=Math.Min(256,Math.Max(0,o.Wait*580));
            if(o.Wait<=0){bursts.RemoveAt(i);scenery.Remove(o);}
        }
    }
    Companion Following(int index){
        foreach(var b in Crew)if(b.Active&&b.Hp>0&&index--==0)return b;
        return null;
    }
    void UpdateFollowers(double dt){
        if(Crew.Count==0||Fight!=null||Indoors!=null){trail.Clear();return;}
        if(trail.Count>0&&Length(hero.x-trail[0].X,hero.y-trail[0].Y)>10)trail.Clear();
        bool reset=trail.Count==0;
        if(reset||Length(hero.x-trail[0].X,hero.y-trail[0].Y)>=.85)
            trail.Insert(0,new PointF((float)hero.x,(float)hero.y));
        if(trail.Count>65)trail.RemoveAt(65);
        for(int i=0;i<2;i++){
            var bot=Following(i);var o=followers[i];
            if(bot==null){o.Wait=0;continue;}
            if(reset||o.Wait==0){
                o.x=hero.x+(i==0?-15:15);o.y=hero.y+7;
                if(!Open(o.x,o.y)){o.x=hero.x;o.y=hero.y;}
                o.Wait=1;
            }
            // Follow measured distance along the player's path. Exponential
            // pursuit eases into stops without snapping to a new trail index.
            double gap=16+i*16,tx=hero.x,ty=hero.y;
            foreach(var pt in trail){
                double d=Length(pt.X-tx,pt.Y-ty);
                if(d>=gap){tx+=(pt.X-tx)*gap/d;ty+=(pt.Y-ty)*gap/d;gap=0;break;}
                gap-=d;tx=pt.X;ty=pt.Y;
            }
            if(gap>0)continue;
            double dx=tx-o.x,dy=ty-o.y,t=1-Math.Exp(-dt*14);
            if(Math.Abs(dx)>.6)o.Left=dx<0;
            if(Open(o.x+dx*t,o.y+dy*t)){o.x+=dx*t;o.y+=dy*t;}
            else if(Length(dx,dy)>7&&Open(tx,ty)){o.x=tx;o.y=ty;}
        }
    }
    void Followers(){
        if(Fight!=null||Indoors!=null)return;
        for(int i=0;i<2;i++)if(Following(i)!=null&&followers[i].Wait>0)local.Add(followers[i]);
    }
    void FieldBot(Canvas c,Thing o){
        var b=Following(o.Row);
        c.Follower(o,b,Art,(int)(clock*9)%4);
    }
    void StartParty(){
        Fight.Staff=staff;Fight.OwnStaff=Bag[33]>0;Fight.Hp=Health;Fight.Edge=edge;Fight.Forged=forged;
        Fight.Focus=meal;meal=0;
        Fight.Deploy(Crew);
    }
    void ReturnParty(){
        Health=Fight.Hp>0?Fight.Hp:12;
        trail.Clear();
        if(Fight.Win)Salvage(encounter);
    }
}