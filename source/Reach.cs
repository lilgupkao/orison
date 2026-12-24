using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Linq;

sealed partial class World {
    readonly Dictionary<Thing,int> witnesses=new Dictionary<Thing,int>();
    readonly string[] survivors={"Lin   /   Surveyor","Teo   /   Medic","Yun   /   Welder","Hale   /   Lookout","Fenn   /   Pilot","Iris   /   Gardener",
        "Sera   /   Diver","Ash   /   Technician","Ren   /   Sentry","Jun   /   Rigger","Em   /   Archivist","Tal   /   Operator"};
    readonly string[] reports={
        "Orison trained its drones on our old trail maps.|My son drew a road into the lake. They still patrol it.",
        "The AI sealed our ward after a single fever alert.|We got six children out through the laundry chute.",
        "I welded the first legs onto a Fotia. See that scar?|It tried to pin me down for missing a shift.",
        "They cut the lights before the Hunters arrive.|Shield your weakest bot. That is who they pick first.",
        "Orison uses my voice to call pilots home.|If you hear me at the tower, keep flying.",
        "The machines drain every spring they can find.|We plant palms to hide the water from the sky.",
        "Orison flooded the lower dorms to cool its core.|I still hear rescue beacons through these pipes.",
        "We stopped the fan once. A drone woke in the shaft.|Now we turn it slowly and sleep in shifts.",
        "A Jammer silenced our escort on the east bridge.|A Firewall CPU keeps your crew in the fight.",
        "The AI knows our weight from the lift sensors.|We swap a bag of bolts for every child we smuggle up.",
        "Mother Zero keeps a copy of every dead patrol.|Break her relay before she can call them back.",
        "The gate asks for a name. Never give it your own.|Orison sends a machine to the address on file."
    };
    internal readonly List<Group> scouts=new List<Group>();
    internal readonly List<Thing> landforms=new List<Thing>();
    internal readonly List<Shelter> refuges=new List<Shelter>();
    internal readonly List<Thing> industrial=new List<Thing>();
    readonly List<Thing>[] sectors=new List<Thing>[3*34*20];
    readonly List<Thing> patches=new List<Thing>();
    // Physical footprints, sorted separately from the elevated artwork.
    readonly byte[][] relief=new byte[3][];
    bool ClearFooting(int x,int y){
        int z=x/5000;var field=relief[z];
        if(field==null)return true;
        int n=y*Width+x-z*5000;
        for(int j=-1;j<=1;j++)for(int k=-3;k<=3;k+=2)if(field[n+j*Width+k]==255)return false;
        return true;
    }
    void Stamp(int x,int y,int rx,int ry){
        int z=x/5000;
        for(int i=-rx;i<=rx;i++)for(int j=-ry;j<=ry;j++)
            if(i*i*ry*ry+j*j*rx*rx<=rx*rx*ry*ry)relief[z][(y+j)*Width+x-z*5000+i]=255;
    }
    void IndexPiece(Thing o){
        int z=o.X/5000,k=z*680+o.Y/128*34+(o.X-z*5000)/128;
        if(sectors[k]==null)sectors[k]=new List<Thing>();
        sectors[k].Add(o);
    }
    Thing Feature(string name,int x,int y,int row){
        var o=new Thing{Art=Art[name],x=x,y=y,Row=row,Phase=(x*19+y*7)%997,Order=x+y*Width};
        IndexPiece(o);return o;
    }
    void AddVicinity(Canvas c){
        int z=Zone;
        patches.Clear();
        for(int j=Math.Max(0,(c.Y-110)/128);j<=Math.Min(19,(c.Y+c.H+165)/128);j++)
        for(int i=Math.Max(0,(c.X-LeftEdge-150)/128);i<=Math.Min(33,(c.X+c.W-LeftEdge+150)/128);i++){
            var s=sectors[z*680+j*34+i];if(s==null)continue;
            foreach(var o in s)if(o.Art.Name=="shelves"||o.Art.Name=="scrub")patches.Add(o);else local.Add(o);
        }
    }
    void DrawTerrain(Canvas c){
        foreach(var o in patches){
            int x=o.X,y=o.Y;
            if(o.Art.Name=="scrub"){c.Draw(o.Art,x,y,0,o.Row,false,Fight==null?180:62);continue;}
            c.Draw(o.Art,x,y,0,o.Row);
            if(o.Row%4>=2)c.Draw(Art["spill"],x+(o.Row%4==2?16:-28),y+21,((int)(Time*10)+o.Phase)%8,Zone-1);
        }
    }
    void DrawFacility(Canvas c,Thing o){
        bool rotor=o.Art.Name=="turbine";
        int target=Fight!=null?38:CoversTraveler(o)?65:256;
        double step=(clock-o.LastDraw)*1250;o.LastDraw=clock;
        o.Fade+=Math.Max(-step,Math.Min(step,target-o.Fade));
        int f=rotor?(int)(Time*12+o.Phase)%16:o.Art.Cols==6?Wind(o):0;
        c.Draw(o.Art,o.X,o.Y,f,o.Row,false,(int)o.Fade);
    }
    bool Flat(int x,int y,int a,int b){
        for(int j=-b;j<=b;j+=8)for(int i=-a;i<=a;i+=12)if(!OnMesa(x+i,y+j))return false;
        return true;
    }
    readonly List<Rectangle> reserved=new List<Rectangle>();
    bool Fits(int x,int y,int a,int b){
        Rectangle test=new Rectangle(x-a,y-b,a*2,b*2);
        foreach(var area in reserved)if(area.IntersectsWith(test))return false;
        return Flat(x,y,a,b);
    }
    void Reserve(int x,int y,int a,int b){reserved.Add(new Rectangle(x-a,y-b,a*2,b*2));}
    void Refuge(int x,int y,int id){
        var h=new Shelter{x=x,y=y,kind=id%4};
        h.room=Place("rooms",x,y,h.kind);h.roof=Place("refuge",x,y,id%2+id/6*2);
        h.resident=Place("folk",x-9,y-4,(id+2)%12);h.resident.Fade=0;
        witnesses.Add(h.resident,id);People.Add(h.resident);
        safehouses.Add(h);refuges.Add(h);Reserve(x,y,93,67);
    }
    void Ridge(int x,int y,int row){
        int z=x/5000;
        landforms.Add(Feature("shelves",x,y,row));Reserve(x,y,124,79);
        var data=Art["grades"].Pixels;
        for(int j=-90;j<=70;j++)for(int i=-120;i<=120;i++){
            int val=data[(j+94+row*176)*288+i+144]&255;
            if(val>0)relief[z][(y+j)*Width+x-z*5000+i]=(byte)val;
        }

        if(row%4>=2){
            int u=x+(row%4==2?-76:72);
            Feature("grove",u,y+22,z==1?0:5);Stamp(u,y+22,5,3);
            Feature("grove",u+12,y+29,z==1?3:5);
        }
    }
    void Structure(int x,int y,int kind){
        int z=x/5000;bool turbine=kind==4;
        var o=Feature(turbine?"turbine":"works",x,y,turbine?0:kind+4*(z-1));
        industrial.Add(o);Reserve(x,y,73,56);
        if(kind==1){for(int i=-57;i<=46;i+=4)Stamp(x+i,y+i/2-5,11,7);}
        else if(kind==0){Stamp(x-22,y,10,6);Stamp(x+22,y,10,6);}
        else Stamp(x,y-7,turbine?63:kind==2?48:38,turbine?20:22);
        if(kind!=1)tall.Add(new Point(x,y));
    }
    // Hand-placed districts. Search locally for clearance around old save-compatible
    // travel lanes and shops, never substitute a different type of landmark.
    enum Site {Survey,Wall,Pump,Tanks,Intake,Stairs,Rock,Spring,Drain,Bunk}
    void SiteAt(int x,int y,Site role,int resident=0){
        int z=x/5000;
        bool bank=role>=Site.Stairs&&role<=Site.Drain;
        int w=bank?104:role==Site.Bunk?80:role==Site.Intake?72:63;
        int h=bank?53:role==Site.Bunk?54:40;
        int radius=role==Site.Bunk?310:125;
        for(int d=0;d<=radius;d+=9){
            int steps=d==0?1:d/2;
            for(int j=0;j<steps;j++){
                double a=2*Math.PI*j/steps;
                int u=x+(int)(Math.Cos(a)*d),v=y+(int)(Math.Sin(a)*d*.77);
                if(!Fits(u,v,w,h)||bank&&(!OnMesa(u,v-60)||!OnMesa(u+110,v-28)||!OnMesa(u-110,v-28)))continue;
                if(bank)Ridge(u,v,(z-1)*4+(int)role-(int)Site.Stairs);
                else if(role==Site.Bunk)Refuge(u,v,resident);
                else Structure(u,v,(int)role);
                return;
            }
        }
    }
    void Furnish(int z){
        int left=z*5000;
        relief[z]=new byte[Width*Height];
        reserved.Clear();
        Reserve(left+355,265,275,174);
        foreach(var p in roaming)Reserve((p.east+p.west)/2,p.team.y,(p.east-p.west)/2+72,34);
        foreach(var h in safehouses)Reserve(h.x,h.y,82,62);
        foreach(var g in missions)Reserve(g.x,g.y,86,44);
        foreach(var o in scenery){
            if(o.X/5000!=z)continue;
            if(o.Art.Name=="mine"&&o.X%5000<650&&o.Y<458)Reserve(o.X,o.Y,20,16);
            if(o.Art.Name=="camp"||o.Art.Name=="sites"||o.Art.Name=="station"||o.Art.Name=="market"||o.Art.Name=="tower")Reserve(o.X,o.Y-8,64,42);
        }
        if(z==2){
            // Receiving hall, intake locks and the flood line that feeds the city.
            Structure(10302,144,4);Structure(10156,149,2);
            foreach(var gate in new[]{new Point(10314,449),new Point(10310,1453)}){
                int x=gate.X,y=gate.Y;
                industrial.Add(Feature("checkpoint",x,y,0));Reserve(x,y,68,56);
                Stamp(x-38,y-1,15,9);Stamp(x+38,y-1,15,9);
            }
            SiteAt(10990,486,Site.Bunk,6);SiteAt(11688,390,Site.Bunk,7);
            SiteAt(12442,443,Site.Bunk,8);SiteAt(13080,473,Site.Bunk,9);
            SiteAt(11105,1970,Site.Bunk,10);SiteAt(13855,1962,Site.Bunk,11);
            SiteAt(10851,192,Site.Drain);SiteAt(11039,190,Site.Pump);
            SiteAt(11642,124,Site.Intake);SiteAt(11809,128,Site.Pump);
            SiteAt(12412,148,Site.Wall);SiteAt(12622,164,Site.Survey);
            SiteAt(13030,152,Site.Tanks);SiteAt(13199,151,Site.Pump);
            SiteAt(13696,192,Site.Wall);SiteAt(13874,466,Site.Intake);
            // Sumps run below the west branch. Keep the freight lane clear at 07.
            SiteAt(10234,907,Site.Spring);SiteAt(10398,817,Site.Tanks);
            SiteAt(11040,563,Site.Rock);SiteAt(11798,901,Site.Drain);SiteAt(11628,826,Site.Pump);
            SiteAt(12344,578,Site.Stairs);SiteAt(12531,660,Site.Survey);
            SiteAt(13080,893,Site.Intake);SiteAt(13226,818,Site.Tanks);
            SiteAt(13970,535,Site.Rock);SiteAt(13786,634,Site.Wall);
            // Lower gallery, service bridges, archive and generator hall.
            SiteAt(10263,1340,Site.Stairs);SiteAt(10428,1063,Site.Survey);
            SiteAt(10980,1025,Site.Drain);SiteAt(11121,1116,Site.Pump);
            SiteAt(11838,1397,Site.Rock);SiteAt(11638,1137,Site.Intake);
            SiteAt(12428,1045,Site.Tanks);SiteAt(12576,1053,Site.Pump);
            SiteAt(13210,1394,Site.Stairs);SiteAt(13361,1127,Site.Wall);
            SiteAt(13961,976,Site.Intake);SiteAt(13793,1041,Site.Pump);
            SiteAt(10255,1834,Site.Drain);SiteAt(10426,1740,Site.Tanks);
            SiteAt(11024,1495,Site.Rock);SiteAt(10855,1570,Site.Wall);
            SiteAt(11746,1884,Site.Spring);SiteAt(11533,1794,Site.Pump);
            SiteAt(12350,1422,Site.Intake);SiteAt(12532,1506,Site.Pump);
            SiteAt(13240,1817,Site.Rock);SiteAt(13949,1483,Site.Stairs);
            SiteAt(13793,1582,Site.Survey);SiteAt(10330,1952,Site.Rock);
            SiteAt(11186,2077,Site.Wall);SiteAt(11726,1986,Site.Stairs);
            SiteAt(12338,1890,Site.Drain);SiteAt(12494,1982,Site.Pump);
            SiteAt(13141,1890,Site.Intake);SiteAt(13298,1983,Site.Tanks);
            SiteAt(13775,2097,Site.Wall);SiteAt(14047,2060,Site.Survey);
        }else{
            SiteAt(5720,280,Site.Bunk,0);SiteAt(6028,775,Site.Bunk,1);
            SiteAt(6803,1317,Site.Bunk,2);SiteAt(7443,581,Site.Bunk,3);
            SiteAt(8116,1497,Site.Bunk,4);SiteAt(8691,1247,Site.Bunk,5);
            // Water processing at the oasis, lookouts at passes, storm walls at the front.
            foreach(string line in File.ReadLines("art/expedition/ochre.txt")){
                var t=line.Split(' ');if(t[0]!="hub")continue;
                int i=int.Parse(t[3]),x=left+int.Parse(t[1]),y=int.Parse(t[2]);
                if(i==0)continue;
                if(new[]{2,7,9,14,18,23,26}.Contains(i)){
                    SiteAt(x-97,y-100,Site.Spring);SiteAt(x+112,y-84,Site.Tanks);
                }else if(new[]{4,6,12,16,20,27}.Contains(i)){
                    SiteAt(x+60,y+107,Site.Drain);SiteAt(x-140,y+64,Site.Pump);
                }else if(new[]{1,3,8,13,17,22,24,28}.Contains(i)){
                    SiteAt(x-61,y-101,Site.Stairs);SiteAt(x+135,y-81,Site.Survey);
                }else{
                    SiteAt(x+47,y-97,Site.Rock);SiteAt(x-146,y+56,Site.Wall);
                }
            }
        }
    }

    bool Protected(int x,int y,int rx,int ry){
        if(x%5000<671&&y<485)return true;
        foreach(var p in roaming)if(x>p.west-rx-64&&x<p.east+rx+64&&Math.Abs(y-p.team.y)<ry+36)return true;
        foreach(var h in safehouses)if(Math.Abs(h.x-x)<rx+85&&Math.Abs(h.y-y)<ry+56)return true;
        foreach(var c in camps)if(Math.Abs(c.X-x)<rx+68&&Math.Abs(c.Y-y)<ry+46)return true;
        foreach(var n in stops.Concat(lines).Concat(merchants))if(Math.Abs(n.X-x)<rx+44&&Math.Abs(n.Y-y)<ry+30)return true;
        return false;
    }
    bool Arena(Group team,int x,int y){
        if(!Open(x,y)||Protected(x,y,117,67))return false;
        if(missions.Any(q=>q!=team&&Math.Abs(q.x-x)<212&&Math.Abs(q.y-y)<128)||
           scouts.Any(q=>Math.Abs(q.x-x)<264&&Math.Abs(q.y-y)<158))return false;
        bool[] unavailable=new bool[49];int free=0;
        for(int k=0;k<49;k++){
            int px=x+Battle.X(k)-Battle.CX,py=y+Battle.Y(k)-Battle.CY;
            if(Open(px,py))free++;else unavailable[k]=true;
        }
        if(free<42||unavailable[31]||unavailable[24]||unavailable[16]||unavailable[18]||unavailable[10]||unavailable[26]||team.members.Any(m=>unavailable[m.cell]))return false;
        team.x=x;team.y=y;team.blocked=unavailable;
        foreach(var m in team.members){m.unit.x=team.X(m.cell);m.unit.y=team.Y(m.cell);}
        return true;
    }
    void Spread(Random rand){
        foreach(var g in missions){
            if(g.Kind=="atlasBot"||g.Kind=="mother"||g.Kind=="shepherd"||g.Kind=="choir")continue;
            for(int i=0;i<85;i++){
                int dx=rand.Next(-219,220),dy=rand.Next(-108,109);
                if(Math.Abs(dx)+2*Math.Abs(dy)<68&&i<60)continue;
                if(Arena(g,g.x+dx,g.y+dy))break;
            }
        }
        string[][] teams={new[]{"brine","arcjet"},new[]{"pitch","flare"},new[]{"rook","hunter"},new[]{"leech","rime"},new[]{"warden","jammer"},new[]{"reflector","kiln"}};
        for(int z=1;z<=2;z++)for(int i=0;i<(z==1?12:18);i++){
            var g=new Group{v=-1,f=-1};
            for(int n=0;n<900;n++){
                int x=z*5000+rand.Next(120,Width-120),y=rand.Next(90,Height-90);
                if(n<100&&Math.Abs(x%5000%704-352)<205&&Math.Abs(y%470-235)<124)continue;
                if(!Arena(g,x,y))continue;
                var duo=teams[rand.Next(teams.Length)];
                AddMember(g,duo[0],rand.Next(2)==0?16:18);
                if(rand.Next(4)!=0)AddMember(g,duo[1],26);
                if(g.members.Count>1&&rand.Next(3)==0)AddMember(g,z==1?"fotia":"orb",10);
                scouts.Add(g);break;
            }
        }
    }
    void Overgrow(){
        // Moss and reeds follow the waterline. Dry scrub collects at the foot of
        // escarpments, never in the middle of a sealed industrial floor.
        foreach(var o in landforms){
            bool wet=o.Row%4>=2,cave=o.Row>=4;
            for(int side=-1;side<=1;side+=2){
                int x=o.X+side*(wet?81:92),y=o.Y+(wet?24:-5);
                Feature("scrub",x,y,cave?(wet?7:6):(wet?1:0));
                if(wet||!cave)Feature("grove",x-7*side,y+6,cave?6:3);
            }
        }
    }
    // Keep the deposit IDs for old saves. Only relocate a find within its own
    // district and avoid merging two pickups or hiding either behind machinery.
    Point DepositSite(Thing node){
        int x=node.X,y=node.Y;
        if(x%5000<650&&y<458)return new Point(x,y);
        bool water=node.Row==2,metal=node.Row==0;
        IEnumerable<Thing> anchors=metal?industrial.Where(t=>t.Art.Name!="checkpoint"):
            landforms.Where(t=>!water||t.Row%4>=2);
        var nearest=anchors.Where(t=>t.X/5000==x/5000)
            .OrderBy(t=>Length(t.X-x,(t.Y-y)*1.45)).FirstOrDefault();
        if(nearest==null||Length(nearest.X-x,(nearest.Y-y)*1.45)>435)return new Point(x,y);
        int side=x<nearest.X?-1:1;
        if(metal)return new Point(nearest.X+side*54,nearest.Y+35);
        if(water)return new Point(nearest.X+(nearest.Row%4==2?16:-28)+side*33,nearest.Y+55);
        return new Point(nearest.X+side*95,nearest.Y+14);
    }
    void LoadReach(){
        Add("expedition/shelves",288,176,1,8,144,94);
        Add("expedition/grades",288,176,1,8,144,94);
        Add("expedition/checkpoint",160,180,1,1,80,143);
        Add("expedition/trays",160,96,1,1,80,48);
        Add("expedition/works",160,180,1,8,80,143);
        Add("expedition/turbine",160,180,16,1,80,143);
        Add("expedition/grove",112,104,6,7,56,91);
        Add("expedition/scrub",116,64,1,12,58,32);
        Add("expedition/spill",28,56,8,2,14,43);
        Add("expedition/refuge",200,170,1,4,100,124);
        // Old data is used until existing save slots (deposits and freight lanes)
        // have been assigned. Only then switch the floor and navigation together.
        regionsNew[2]="conduit";Terrain("conduit");Terrain("conduitWalk");
        Add("frontier/conduitInk",PaperWidth,PaperHeight,1,1,0,0);
        // Replace legacy random props only after assigning legacy save indices.
        scenery.RemoveAll(o=>o.X>=5000&&(o.Art.Name=="scrap"&&
            (o.Prop!=15||OnMesa(o.X,o.Y+23)||!Flat(o.X,o.Y,23,8))||
            o.Art.Name=="tower"&&(o.X%5000>640||o.Y>440)));
        tall.RemoveAll(t=>t.X>=5000&&(t.X%5000>640||t.Y>440));
        for(int z=1;z<=2;z++)Furnish(z);
        Feature("grove",5335,179,0);Stamp(5335,179,4,3);
        Feature("scrub",5330,184,5);
        // An outcrop occupies its foot, not the air above its profile.
        foreach(var o in scenery.FindAll(t=>t.X>=5000&&t.Art.Name=="scrap")){
            int x=o.X,y=o.Y;
            if(landforms.Any(t=>Math.Abs(t.X-x)<118&&Math.Abs(t.Y-y)<76)||
               industrial.Any(t=>Math.Abs(t.X-x)<89&&Math.Abs(t.Y-y)<53)||
               safehouses.Any(h=>Math.Abs(h.x-x)<90&&Math.Abs(h.y-y)<58)||
               mines.Any(m=>Math.Abs(x-m.X)<34&&Math.Abs(y-m.Y)<21)||
               missions.Any(q=>Math.Abs(q.x-x)<108&&Math.Abs(q.y-y)<60)||
               roaming.Any(p=>x>p.west-80&&x<p.east+80&&Math.Abs(y-p.team.y)<46)){
                scenery.Remove(o);continue;
            }
            if(o.Prop==15)Stamp(x,y-5,27,10);
            if(o.Prop==9||o.Prop==10||o.Prop==16)Stamp(x,y,7,4);
            if(o.Prop==11||o.Prop==12)Stamp(x,y-4,13,7);
        }
        solid.RemoveAll(o=>o.X>=5000&&!scenery.Contains(o));
        foreach(var m in mines){
            Point site=DepositSite(m);
            int x=site.X,y=site.Y;
            for(int i=0;i<1800;i++){
                if(Open(x,y)&&Open(x-7,y+2)&&Open(x+7,y-2)&&
                    !stops.Concat(lines).Concat(merchants).Any(t=>Math.Abs(t.X-x)<25&&Math.Abs(t.Y-y)<17)&&
                    !camps.Any(t=>Math.Abs(t.X-x)<43&&Math.Abs(t.Y-y)<29)&&
                    !safehouses.Any(h=>Math.Abs(x-h.x)<73&&Math.Abs(y-h.y)<46)&&
                    !industrial.Any(o=>Math.Abs(x-o.X)<69&&y-o.Y<30&&y-o.Y>-110)&&
                    !mines.Any(o=>m!=o&&Math.Abs(x-o.X)<27&&Math.Abs(y-o.Y)<15)){
                    m.x=x;m.y=y;break;
                }
                if(i==199)site=new Point(m.X,m.Y);
                int n=i<199?i:i-199;
                x=site.X+(int)(Math.Cos(n*2.4)*Math.Sqrt(n)*3);
                y=site.Y+(int)(Math.Sin(n*2.4)*Math.Sqrt(n)*2);
            }
        }
        Spread(new Random(tripSeed^491187));
        Overgrow();
        FitFreightLanes();
        UpdateHomes(1);
    }
}
