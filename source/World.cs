using System;
using System.IO;
using System.Collections.Generic;


sealed class Thing {
    public Sheet Art;
    public double x,y;
    public int Prop=-1;
    public int Row,Frame,Phase,Radius,Height,Order;
    public double Fade=256,LastDraw;
    public bool Left,Hostile;
    public int? SortY;
    public int X {get{return (int)Math.Round(x);}}
    public int Y {get{return (int)Math.Round(y);}}
    public int Depth {get{return Height>1?3000:SortY??(Y+(Art.Name=="rooms"?-36:Art.Name=="shell"||Art.Name=="refuge"?38:0)+(Art.Name=="lintel"?16:Art.Name=="votive"?81:0));}}
    public double TargetX,TargetY,HomeX,HomeY,Wait,Flight,Duration,Elapsed,Steps;
}
sealed partial class World {
    public Dictionary<string,Sheet> Art=new Dictionary<string,Sheet>();
    public List<Thing> scenery=new List<Thing>(),wildlife=new List<Thing>(),solid=new List<Thing>();
    List<Thing> visible=new List<Thing>();
    public Thing hero;
    Random rng=new Random(1923);
    int nextSheet;
    readonly List<Sheet> sheets=new List<Sheet>();
    double clock,nextCheck,step,packPan,camX=576,camY=389;
    Sheet ground,mask,elevation;
    public Battle Fight;
    bool spear=true,armor,staff;
    public double Time {get{return clock;}}
    Sheet Add(string n,int w,int h,int frames,int rows,int ax,int ay) {
        var s=new Sheet(n,w,h,frames,rows,ax,ay); Art.Add(s.Name,s);sheets.Add(s);return s;
    }
    Thing Place(string name,int x,int y,int row) {
        var o=new Thing{Art=Art[name],x=x,y=y,Row=row,Order=scenery.Count,Phase=rng.Next(500)};
        scenery.Add(o);
        if(name=="hare"||name=="crane") {
            o.Wait=2+rng.NextDouble()*5;
            o.HomeX=o.TargetX=x;o.HomeY=o.TargetY=y;
            o.Left=rng.Next(2)==1;wildlife.Add(o);
        }
        o.Radius=name=="trees"?7:name=="columns"?11:name=="schist"?8:0;
        if(o.Radius>0)solid.Add(o);
        return o;
    }
    public World(int? seed=null) {
        ground=Add("world/meadow",1152,792,1,1,0,0);
        mask=Add("world/walkable",1152,792,1,1,0,0);
        elevation=Add("terrain/elevation",1152,792,1,1,0,0);
        Add("terrain/bluffs",1152,792,1,1,0,0);
        Add("terrain/falls",32,58,6,1,16,0);
        Add("field/pickup",24,24,8,1,12,22);
        Add("combat/elementGuide",16,16,8,1,8,8);
        Add("combat/forecast",33,17,2,1,16,8);
        Add("field/cut",24,24,8,1,12,22);
        Add("field/petals",40,40,8,6,20,20);
        Add("field/items",16,16,13,1,8,14);
        Add("combat/vesper",30,28,8,4,15,25);
        Add("combat/bolt",9,9,6,2,4,4);
        Add("combat/lock",33,17,1,1,16,8);
        Add("combat/fotia",44,34,8,4,22,30);
        Add("combat/duel",48,34,8,5,21,30);
        Add("combat/impact",36,36,6,5,18,18);
        Add("combat/tile",33,17,7,1,16,8);
        Add("combat/commands",16,16,6,2,0,0);
        Add("combat/kit",16,16,10,2,0,0);
        Add("combat/snare",20,14,4,1,10,10);
        Add("combat/spear_fx",112,64,8,3,56,32);
        Add("traveler/wanderer",24,24,12,5,12,22);
        Add("plants/sedge",32,14,6,12,16,12);
        Add("plants/bloom",28,22,6,10,14,19);
        Add("plants/trees",144,144,6,5,68,137);
        Add("plants/shade",112,40,1,3,4,4);
        Add("wildlife/hare",28,20,8,2,14,18);
        Add("wildlife/crane",48,40,8,2,24,34);
        Add("effects/feet",18,5,1,1,9,3);
        Add("effects/bird",22,5,1,1,11,3);
        Add("effects/bunny",13,4,1,1,6,2);
        Add("effects/drift",8,8,4,3,4,4);
        Add("effects/halo",58,50,1,1,29,25);
        Add("world/crossing",184,120,1,1,92,60);
        Add("world/water",26,8,8,2,13,4);
        Add("world/schist",40,28,1,6,20,22);
        Add("ruins/columns",44,80,1,4,22,66);
        Add("ruins/lintel",120,96,1,1,60,106);
        Add("ruins/votive",24,30,6,1,3,0);
        Add("ruins/flame",16,14,4,1,8,11);
        foreach(string line in File.ReadLines("art/layout.txt")) {
            if(String.IsNullOrWhiteSpace(line)||line.StartsWith("#"))continue;
            string[] a=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            Place(a[0],int.Parse(a[1]),int.Parse(a[2]),int.Parse(a[3]));
        }
        hero=Place("wanderer",576,396,3);hero.Left=true;
        LoadFrontier();
        tripSeed=seed??Guid.NewGuid().GetHashCode();
        Spawn(tripSeed);
        Random patrolDice=new Random(tripSeed);
        for(int i=0;i<patrols.Count;i++)AddPatrol(patrols[i],i,patrolDice);
        LoadCamp();
        Reinforce();LoadExpedition();LoadOutlands();LoadReach();LoadPlants();
        foreach(var o in wildlife) {
            for(int r=2;r<120 && !Open(o.x,o.y);r+=2) {
                double a=r*2.4;
                o.x=o.HomeX+Math.Cos(a)*r;o.y=o.HomeY+Math.Sin(a)*r;
            }
            o.TargetX=o.HomeX=o.x;o.TargetY=o.HomeY=o.y;
        }
    }
    static void ReloadSheet(Sheet sheet){
        try{sheet.Load();}catch(Exception){/* Keep the last readable cel during editor saves. */}
    }
    public void Reload(){
        foreach(var s in sheets)ReloadSheet(s);
    }
    public bool Supported(int x,int y){
        if(x>=5000)return OnMesa(x,y)&&ClearFooting(x,y);
        if(x<West+6||y<North+2||x>=West+Width-6||y>=North+Height-2)return false;
        bool meadow=x>=79&&x<1074&&y>=58&&y<735;
        for(int row=-2;row<=2;row++){
            int width=6-Math.Abs(row);
            if(meadow){
                int center=(y+row)*mask.Width+x;
                for(int p=center-width;p<=center+width;p++)
                    if((elevation.Pixels[p]&255)==255||(mask.Pixels[p]&255)<128)return false;
            }else{
                int center=(y+row-North)*Width+x-West;
                for(int p=center-width;p<=center+width;p++)if((barriers.Pixels[p]&255)>127)return false;
            }
        }
        return true;
    }
    public bool Open(double x,double y) {
        if(!Supported((int)Math.Round(x),(int)Math.Round(y))||Walls(x,y))return false;
        foreach(Thing b in solid) {
            if(b.Prop>=0&&b.Prop<foundations.Length){
                if(Math.Abs(x-b.x)<96&&Math.Abs(y-b.y)<85&&foundations[b.Prop].Contains(x-b.x,y-b.y))return false;
                continue;
            }
            double u=x-b.x,v=(y-b.y)*1.65;
            if(u*u+v*v<b.Radius*b.Radius)return false;
        }
        return true;
    }
    public void PlaceHero(double x,double y) {
        if(Open(x,y)){hero.x=x;hero.y=y;return;}
        for(int r=1;r<=128;r++){
            for(int d=-r;d<=r;d++){
                if(Open(x+d,y-r)){hero.x=x+d;hero.y=y-r;return;}
                if(Open(x+d,y+r)){hero.x=x+d;hero.y=y+r;return;}
                if(Open(x-r,y+d)){hero.x=x-r;hero.y=y+d;return;}
                if(Open(x+r,y+d)){hero.x=x+r;hero.y=y+d;return;}
            }
        }
        throw new InvalidDataException("No safe ground near the traveler. Check the elevation and walkable PNGs.");
    }
    static double Length(double x,double y){return Math.Sqrt(x*x+y*y);}
    void Animal(Thing o,double dt) {
        bool bird=o.Art.Name=="crane";
        double dx=o.x-hero.x,dy=(o.y-hero.y)*1.4,dist=Length(dx,dy);
        bool afraid=dist<(bird?53:43);
        o.Wait-=dt;
        if(o.Flight<=0 && (afraid || o.Wait<=0)) {
            double away=Math.Atan2(dy,dx);
            double angle=afraid?away:(Length(o.HomeX-o.x,o.HomeY-o.y)>48?
                Math.Atan2((o.HomeY-o.y)*1.4,o.HomeX-o.x):rng.NextDouble()*6.28);
            double best=-1000,tx=o.x,ty=o.y;
            for(int i=0;i<24;i++) {
                double a=angle+((i%2==0)?-1:1)*i*.141;
                double len=afraid?(bird?115:64)+rng.Next(20):10+rng.Next(17);
                double ux=Math.Cos(a),uy=Math.Sin(a)/1.4;
                for(double t=len;t>=6;t-=4) {
                    if(!Open(o.x+ux*t,o.y+uy*t)) {if(!bird)len=t-5;continue;}
                    if(bird){len=t;break;}
                }
                if(len<6||!Open(o.x+ux*len,o.y+uy*len))continue;
                double value=len*(.55+.45*Math.Cos(a-angle))-i;
                if(value>best){tx=o.x+ux*len;ty=o.y+uy*len;best=value;}
                if(i>4 && best>40)break;
            }
            o.TargetX=tx;o.TargetY=ty;
            o.Duration=o.Flight=Length(tx-o.x,(ty-o.y)*1.4)/(afraid?(bird?95:84):(bird?9:31));
            o.Elapsed=0;o.Left=tx<o.x;
            o.Wait=o.Duration+2+rng.NextDouble()*6;
            o.Steps=afraid?1:0;
        }
        if(o.Flight>0) {
            if(afraid && o.Steps==0){o.Flight=0;return;}
            double p=Math.Min(1,dt/o.Flight);
            double x=o.x+(o.TargetX-o.x)*p,y=o.y+(o.TargetY-o.y)*p;
            if((!bird||o.Steps==0)&&!Open(x,y)){o.Flight=0;return;}
            o.x=x;o.y=y;o.Elapsed+=dt;o.Flight-=dt;
            o.Height=bird && o.Steps>0?(int)(Math.Sin(Math.PI*Math.Min(1,o.Elapsed/o.Duration))*31):0;
            o.Row=bird&&o.Steps==0?0:1;
            o.Frame=(int)(o.Elapsed*(bird?10:13))%(o.Row==1?8:4);
        } else {
            o.Height=0;o.Row=0;
            int pose=(int)(clock*3+o.Phase)%23;
            o.Frame=bird?(pose<15?pose%4:new int[]{4,5,6,6,7,5,4,3}[pose-15]):pose%4;
        }
    }
    double vx,vy;
    static void Follow(ref double pos,ref double speed,double target,double dt) {
        const double frequency=16;
        double decay=Math.Exp(-frequency*dt);
        double error=pos-target;
        double impulse=(speed+frequency*error)*dt;
        pos=target+(error+impulse)*decay;
        speed=(speed-frequency*impulse)*decay;
    }
    public void Tick(double dt,int dx,int dy,bool fast) {
        double length=dx*dy==0?1:Math.Sqrt(1+4.0/9);
        TickMotion(dt,dx/length,dy*(dx==0?1:2.0/3)/length,fast);
    }
    public void TickMotion(double dt,double dx,double dy,bool fast) {
        clock+=dt;AdvancePickups(dt);
        // Spread the 600 ms sprite scan over frames instead of touching every file together.
        for(int check=0;check<2&&clock>=nextCheck;check++){
            ReloadSheet(sheets[nextSheet]);
            nextSheet=(nextSheet+1)%sheets.Count;
            nextCheck+=.6/sheets.Count;
        }
        if(!Open(hero.x,hero.y))PlaceHero(hero.x,hero.y);
        shopPan=Math.Max(0,Math.Min(1,shopPan+(Panel==7?dt:-dt)*4.5));
        packPan=Math.Max(0,Math.Min(1,packPan+(Panel==1?dt:-dt)*4.5));
        if(Panel!=0||EncounterTick(dt))return;
        FieldEffects(dt);
        if(GatherTick(dt))return;
        double pace=fast?78:48,m=dt*pace;
        double ox=hero.x,oy=hero.y;
        if(dx!=0||dy!=0) {
            double x=ox+dx*m,y=oy+dy*m*.75;
            if(Open(x,y)){hero.x=x;hero.y=y;}
            else if(dx!=0&&Open(x,oy))hero.x=x;
            else if(dy!=0&&Open(ox,y))hero.y=y;
            else {
                foreach(int side in new[]{-1,1}) {
                    double a=ox+m*(dx*.44+side*dy*.75),b=oy+m*(dy*.36-side*dx*.55);
                    if(Open(a,b)){hero.x=a;hero.y=b;break;}
                }
            }
            bool vertical=Math.Abs(dx)<Math.Abs(dy)*.55;
            hero.Row=Math.Abs(dy)<Math.Abs(dx)*.33?2:dy<0?(vertical?4:3):(vertical?0:1);
            if(!vertical)hero.Left=dx<0;
        }
        if(hero.x!=ox||hero.y!=oy){
            KickDust();step+=Length(hero.x-ox,(hero.y-oy)/.75)*.245;
            hero.Frame=4+(int)step%8;
        } else {hero.Frame=(int)(clock*2.6)%4;step=0;}
        Follow(ref camX,ref vx,hero.x,dt);
        Follow(ref camY,ref vy,hero.y-7,dt);
        UpdateHomes(dt);UpdateFollowers(dt);
        foreach(Thing o in wildlife)if(Math.Abs(o.x-hero.x)<680&&Math.Abs(o.y-hero.y)<460)Animal(o,dt);
        WatchGroups();Roam(dt);
    }
    int Wind(Thing o){
        double t=clock*.57-o.x*.0035-o.y*.0017+o.Phase%7*.038;
        return (int)(6000+6*t+Math.Sin(t*2.2)*.95)%6;
    }
    bool CoversTraveler(Thing o) {
        if(o.Depth<hero.Y)return false;
        var s=o.Art;
        int x=hero.X-o.X+s.Ax,y=hero.Y-o.Y+s.Ay;
        if(x<0||x>=s.Width||y<0||y>=s.Height+19)return false;
        int count=0;
        for(int i=Math.Max(0,y-18);i<Math.Min(s.Height,y-2);i+=2)
            for(int j=Math.Max(0,x-4);j<=Math.Min(s.Width-1,x+4);j+=2)
                if(s.Pixels[(i+o.Row*s.Height)*s.Cols*s.Width+j]<0 && ++count>=3)return true;
        return false;
    }
    static int Compare(Thing a,Thing b) {
        int d=a.Depth-b.Depth;return d==0?a.Order-b.Order:d;
    }
    public void Draw(Canvas g) {
        int offsetX=Fight==null||encounter==null?0:encounter.x-Battle.CX;
        int offsetY=Fight==null||encounter==null?0:encounter.y-Battle.CY;
        double focusY=camY-g.H*(lift+(.125-lift)*packPan*packPan*(3-2*packPan));
        if(seller!=null&&shopPan>0)focusY+=(seller.y-g.H*.222-focusY)*shopPan*shopPan*(3-2*shopPan);
        g.Ground(Zone==0?country:Art[regionsNew[Zone]],Fight==null?camX:Battle.CX+35+offsetX,Fight==null?focusY:Battle.CY-5+offsetY,LeftEdge,TopEdge);
        g.Draw(ground,0,0);
        g.Draw(Art["bluffs"],0,0);
        visible.Clear();
        local.Clear();local.AddRange(scenery);
        if(Zone>0)AddVicinity(g);
        local.AddRange(District(g.X-114,g.Y-60,g.W+228,g.H+276));
        Followers();
        foreach(Thing o in local) {
            if(o.Art.Name=="echo"&&o.Row==5&&merchantStock<=0)continue;
            if(o.Art.Name=="sedge"&&Math.Abs(o.X-echoes[0].X)<29&&Math.Abs(o.Y-echoes[0].Y)<13)continue;
            if(Fight!=null&&(o==hero||o.Art.Name=="teacher"||o.Art.Name=="echo"||o.Art.Name=="camp"||o.Art.Name=="parts"||o.Hostile||o.Art.Name=="folk"||o.Art.Name=="items"||o.Art.Name=="hare"||o.Art.Name=="crane"))continue;
            int x=o.X,y=o.Y;
            if(o.Prop>=0){o.SortY=FrontEdge(o);if(x+96>=g.X&&x-96<g.X+g.W&&y+30>=g.Y&&y-166<g.Y+g.H)visible.Add(o);continue;}
            if(x+o.Art.Width-o.Art.Ax<g.X||x-o.Art.Ax>=g.X+g.W||y+o.Art.Height-o.Art.Ay<g.Y||y-o.Art.Ay-o.Height-14>g.Y+g.H)continue;
            if(o.Art.Name=="water"||o.Art.Name=="crossing") {
                g.Draw(o.Art,x,y,o.Art.Name=="water"?((int)(clock*6)+o.Phase)%8:0,o.Row);
                continue;
            }
            visible.Add(o);
        }
        visible.Sort(Compare);
        if(Zone==1)g.Draw(Art["pavers"],LeftEdge+355,270);
        if(Zone==2)g.Draw(Art["flags"],LeftEdge+355,270);
        Underlight(g);
        bool graphite=Zone==2&&Fight==null;
        if(graphite)g.StartFoundry();
        if(Zone>0)DrawTerrain(g);
        if(Fight!=null){
            g.X-=offsetX;g.Y-=offsetY;
            Fight.Floor(g,Art);
            g.X+=offsetX;g.Y+=offsetY;
        }
        foreach(Thing o in visible) {
            DrawBase(g,o);
            if(o.Art.Name=="trees")g.Draw(Art["shade"],o.X,o.Y,0,o.Row%3);
            if(o.Art.Name=="folk"&&o.Fade>128)g.Draw(Art["feet"],o.X,o.Y);
            if(o.Art.Name=="carrier"){
                g.Draw(Art["bird"],o.X-8,o.Y);
                g.Draw(Art["bird"],o.X+8,o.Y);
            }else if(o.Hostile)g.Draw(Art["bird"],o.X,o.Y);
            if(o.Radius>0)g.Draw(Art["bird"],o.X,o.Y);
            if(o.Art.Name=="crane")g.Draw(Art["bird"],o.X,o.Y,0,0,false,256-o.Height*5);
            if(o.Art.Name=="hare")g.Draw(Art["bunny"],o.X,o.Y);
        }
        foreach(Thing o in visible) {
            int x=o.X,y=o.Y,opacity=256;
            string n=o.Art.Name;
            g.Foundry=graphite&&!o.Hostile&&n!="folk"&&n!="items"&&n!="ores";
            if(o.Prop>=0){DrawPiece(g,o);continue;}
            if(n=="checkpoint"||n=="works"||n=="grove"||n=="turbine"||n=="cactus"){DrawFacility(g,o);continue;}
            if(n=="chassis"){FieldBot(g,o);continue;}
            if(n=="ores"||n=="parts"||n=="items"&&bursts.Contains(o)){g.Draw(o.Art,x,y-o.Height,o.Frame,0,false,o.Wait>0?(int)o.Fade:256);continue;}
            if(n=="camp"||n=="echo"||n=="teacher"){
                o.Frame=(int)(clock*6)%8;
                opacity=CoversTraveler(o)?78:256;
            }
            if(n=="vesper"&&o.Row!=3)y-=13;
            if(n=="tower"||n=="market"){opacity=Fight!=null?34:CoversTraveler(o)?65:256;if(n=="tower")o.Frame=(int)(clock*8)%8;}
            if(n=="mine"){
                int glint=((int)(clock*6)+o.Phase)%24;
                g.Draw(Art["deposits"],x,y,glint<4?glint:0,VeinRow(o),false,Fight==null?256:52);continue;
            }
            if(n=="station"||n=="sites")o.Frame=(int)(clock*4)%4;
            if((n=="station"||n=="sites")&&CoversTraveler(o))opacity=92;
            if(n=="shell"||n=="folk"||n=="rooms"||n=="refuge"){
                opacity=(int)o.Fade;
                if(n=="folk")o.Frame=(int)(clock*4+o.Phase)%8;
                if(opacity==0)continue;
            }
            if(o.Art.Cols==6)o.Frame=n=="falls"?(int)(clock*9)%6:Wind(o);
            if(o==hero){g.Player(o,Art["feet"],Art["pickup"],PickupPose,reachLeft);continue;}
            if(n=="items"){g.Draw(Art["bunny"],x,y);y-=o.Height;g.Draw(o.Art,x,y,o.Frame);continue;}
            if(Monument(n)||n=="trees"||n=="columns"||n=="lintel"||n=="votive"){
                int goal=Fight!=null&&(n=="trees"||Monument(n))?24:CoversTraveler(o)?(n=="trees"||Monument(n)?45:84):256;
                if(Fight==null&&(n=="trees"||n=="needle")&&camps.Exists(t=>o.Y>t.Y&&o.Y-t.Y<115&&Math.Abs(o.X-t.X)<82))goal=Math.Min(goal,58);
                double change=(clock-o.LastDraw)*1750;
                o.Fade+=Math.Max(-change,Math.Min(change,goal-o.Fade));
                o.LastDraw=clock;
                opacity=(int)o.Fade;
            }
            g.Draw(o.Art,x,y-o.Height,o.Frame,o.Row,o.Left,opacity,Zone==2&&n=="camp");
            if(n=="columns"&&o.Row==2) {
                g.Draw(Art["flame"],x,y-20,((int)(clock*9)+o.Phase)%4,0,false,opacity);
                g.Draw(Art["halo"],x,y-24,0,0,false,opacity);
            }
        }
        if(Fight!=null){
            g.X-=offsetX;g.Y-=offsetY;
            Fight.Actors(g,Art,clock);
            g.X+=offsetX;g.Y+=offsetY;
        }else if(petals>0)g.Draw(Art["petals"],flowerX,flowerY-8,Math.Min(7,(int)((.6-petals)*13)),flowerType);
        int driftX=(int)Math.Floor(g.X/1152.0)*1152,driftY=(int)Math.Floor(g.Y/792.0)*792;
        if(Zone!=0){
            g.Foundry=graphite;
            Sky(g);
            if(Storm>0&&Fight==null)for(int i=0;i<(int)(160*Storm);i++){
                int x=(int)((i*247+clock*(112+i%57))%g.W);
                int y=(int)((i*53+clock*12)%g.H);
                g.Draw(Art["grains"],g.X+x,g.Y+y,i%8,0,false,131);
            }
        }
        else for(int i=0;i<175;i++){
            int kind=i%5==0?0:i%4==0?1:2;
            int x=(int)((i*379+clock*(10+i%9)+Math.Sin(clock*1.6+i)*4)%1152);
            int y=(int)((i*2431+clock*(kind==1?8:1)+Math.Sin(clock*2+i)*4+10)%792);
            x+=driftX;y+=driftY;
            if(x<g.X-4)x+=1152;if(y<g.Y-4)y+=792;
            g.Draw(Art["drift"],x,y,(i+(int)(clock*(kind==0?10:5)))%4,kind,false,kind==2?155:230);
        }
        g.Foundry=false;
        if(Fight==null)foreach(var home in Buildings)
            if(home.light>0)g.ShelterLight(home.x,home.y-14,home.light);
    }
}