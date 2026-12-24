using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class World {
    public int Zone {get{return hero.X>=10000?2:hero.X>=5000?1:0;}}
    int LeftEdge {get{return Zone==0?West:5000*Zone;}}
    int TopEdge {get{return Zone==0?North:0;}}
    readonly string[] districtsNew={"Stillmere","Ochre Divide","The Underworks"};
    readonly string[] regionsNew={"","ochre","vault"};
    internal readonly List<Group> missions=new List<Group>();
    readonly List<Shelter> safehouses=new List<Shelter>();
    IEnumerable<Shelter> Buildings {get{return System.Linq.Enumerable.Concat(Homes,safehouses);}}
    readonly List<Thing> stops=new List<Thing>(),merchants=new List<Thing>(),mines=new List<Thing>();
    readonly Dictionary<Thing,int> mined=new Dictionary<Thing,int>();
    readonly HashSet<int> licensed=new HashSet<int>();
    internal int credits=12,shop,purchase,sequence;
    string response="";
    readonly string[] supplies={"Coils in either district","Ochre sun beds","Cisterns and apothecary","Ochre furnace sites","Underworks seams","Shepherd at North Array","Atlas at South Bastion","Choir at Deep Array","Mother Zero in the core"};
    readonly string[] traders={"Asha   /   Outfitters","Ivo   /   Apothecary","Neri   /   Salvage","Kest   /   Circuits"};
    readonly int[][] stock={new[]{22,23,7,17,20,33},new[]{6,26,0,1,7},new[]{14,17,18,19,15,25},new[]{13,15,16,20,21,28}};
    readonly int[][] prices={new[]{32,36,8,12,18,48},new[]{28,7,4,4,8},new[]{16,16,28,34,20,9},new[]{16,20,26,28,34,12}};
    readonly string[] logbook={
        "Intake 04   /   We taught the city to save fuel. It shut off the hospital first.",
        "Foundry 16   /   Our last order was to build a machine that could refuse.",
        "Archive 25   /   Mother erased the word human. Her children still remember us."
    };
    internal int Wins {get{return scouts.FindAll(g=>g.cleared).Count+roaming.FindAll(p=>p.team.cleared).Count+Groups.FindAll(g=>g.cleared).Count+missions.FindAll(g=>g.cleared).Count;}}
    bool CanBrew {get{return Herbs>=5&&Bag[26]>=2;}}
    public bool Brew(){
        if(!CanBrew)return false;
        for(int i=0,n=5;i<6&&n>0;i++)while(n>0&&Bag[i]>0){n--;Bag[i]--;}
        Bag[26]-=2;Bag[6]++;Acquired(6);Sound.Play("pickup");return true;
    }
    bool OnMesa(int x,int y){
        int z=x/5000;if(z<1||z>2)return false;x-=z*5000;
        if(x<7||x>=Width-7||y<4||y>=Height-4)return false;
        var a=Art[regionsNew[z]+"Walk"].Pixels;
        for(int j=-3;j<=3;j+=3)for(int i=-6;i<=6;i+=3)if((a[(y+j)*Width+x+i]&255)==0)return false;
        return true;
    }
    void LoadExpedition(){
        Add("expedition/convoyFx",16,16,4,5,8,8);
        Add("expedition/carrier",80,64,8,4,40,58);Add("expedition/goliath",80,64,8,4,40,58);
        Add("expedition/barrier",32,24,2,1,16,16);
        Add("expedition/surface",33,17,13,1,16,8);
        Add("expedition/tower",180,196,8,7,90,168);
        Add("expedition/scrap",48,48,1,5,24,39);
        Add("expedition/market",140,140,1,4,70,112);
        Add("expedition/mine",28,24,4,5,14,19);
        Add("expedition/station",64,52,4,7,32,41);
        Add("expedition/ores",16,16,10,1,8,14);
        foreach(string name in new[]{"jammer","reflector","leech","hunter","pitch","flare","brine","rime","arcjet","choir","mother","shepherd","bellow","sirocco","prism","tesla"})Add("expedition/"+name,44,34,8,4,22,30);
        Add("expedition/atlasBot",64,48,8,4,32,44);
        stops.Add(Place("station",685,427,0));
        var rand=new Random(tripSeed^37454);
        for(int z=1;z<=2;z++){
            string key=regionsNew[z];
            Terrain(key);Terrain(key+"Walk");
            Add("frontier/"+key+"Ink",PaperWidth,PaperHeight,1,1,0,0);
            foreach(string entry in File.ReadLines("art/expedition/"+key+".txt")){
                var s=entry.Split(' ');int x=int.Parse(s[1])+5000*z,y=int.Parse(s[2]),i=int.Parse(s[3]);
                if(s[0]!="hub"){
                    if(s[0]=="tower"){if(z==2&&safehouses.Exists(t=>Math.Abs(t.x-x)<180&&Math.Abs(t.y-y)<100))continue;var obj=Place(s[0],x,y,i);obj.Radius=i==0||i==4?18:40;solid.Add(obj);}
                    else if(!safehouses.Exists(h=>Math.Abs(h.x-x)<100&&Math.Abs(h.y-y)<78)&&!missions.Exists(g=>Math.Abs(g.x-x)<120&&Math.Abs(g.y-y)<72))Place(s[0],x,y,i);
                    continue;
                }
                if(i==0){
                    stops.Add(Place("station",x,y+54,z==1?1:3));
                    if(z==1){
                        Vendor(x-83,y-25,0);Vendor(x+80,y-30,1);
                        Vendor(x+211,y+53,2);
                        Place("tower",x-180,y-35,0);
                    }else{
                        Vendor(x-72,y-19,3);
                        Place("tower",x+103,y-23,6);
                        for(int j=0;j<3;j++)stops.Add(Place("station",x+54+j*32,y+76-j*16,4));
                    }
                }
                if(z==1&&i==1)stops.Add(Place("station",x,y,2));
                if(z==2&&(i==4||i==16||i==25))stops.Add(Place("station",x+93,y+43,5));
                if(z==2&&(i==7||i==15||i==22||i==26)){
                    int cx=x-85,cy=y-54;
                    var lab=new Shelter{x=cx,y=cy,kind=(i==22?3:i==15?2:1)};
                    lab.room=Place("rooms",cx,cy,lab.kind);lab.roof=Place("shell",cx,cy,lab.kind);
                    lab.resident=Place("folk",cx-10,cy-6,i==22?5:6);merchants.Add(lab.resident);
                    safehouses.Add(lab);
                }
                if(i==0||i==7||i==15||i==22||i==26){
                    camps.Add(Place("camp",x-105,y+76,cloth));
                    if(i!=0)Vendor(x+36,y,i==7?1:i==15?2:i==22?3:0);
                }else if(i!=1||z==2){
                    var g=new Group{x=x,y=y,f=-1,v=-1};
                    for(int j=0;j<49;j++)g.blocked[j]=!OnMesa(g.X(j),g.Y(j));
                    if(z==1&&i==5){AddMember(g,"shepherd",17);AddMember(g,"fotia",12);AddMember(g,"brine",8);}
                    else if(z==1&&i==29)AddMember(g,"atlasBot",16);
                    else if(z==2&&i==5)AddMember(g,"choir",17);
                    else if(z==2&&i==29){AddMember(g,"mother",10);AddMember(g,"rime",18);AddMember(g,"pitch",15);}
                    else{
                        int roll=i==2?0:i==3?1:rand.Next(5);
                        string[][] packs={new[]{"pitch","flare"},new[]{"brine","arcjet"},new[]{"rime","rook"},new[]{"pitch","kiln"},new[]{"arcjet","rime"}};
                        string captain=i==10?(z==1?"bellow":"prism"):i==18?(z==1?"sirocco":"tesla"):null;
                        int variant=Array.IndexOf(new[]{6,8,9,11,13,17,19,20,23,24,27,28},i);
                        string counter=variant<0?null:new[]{"jammer","reflector","leech","hunter"}[(variant+z-1)%4];
                        AddMember(g,captain??counter??packs[roll][0],16);
                        AddMember(g,captain==null?packs[roll][1]:i==10?(z==1?"pitch":"rook"):(z==1?"brine":"arcjet"),19);
                        if(i>6&&rand.Next(3)!=0)AddMember(g,z==1?"fotia":"warden",11);
                        if(i>18&&g.members.Count==3&&rand.Next(2)==0)AddMember(g,"vesper",8);
                    }
                    missions.Add(g);
                }
                for(int j=0;j<4;j++){
                    int u=x+(j<2?-1:1)*rand.Next(119,183),v=y+rand.Next(-35,100);
                    int mineral=j==0?0:j==1?2:z==1?j==2?1:3:4;
                    if(i==0){
                        u=x+(z==1?new[]{-46,45,140,-167}:new[]{-47,-163,147,87})[j];
                        v=y+(z==1?new[]{112,89,108,92}:new[]{121,24,79,128})[j];
                    }
                    if(i!=0&&Math.Abs(u-x)<152&&Math.Abs(v-y)<38||!Open(u,v)||safehouses.Exists(t=>Math.Abs(t.x-u)<82&&Math.Abs(t.y-v)<54)){
                        u=x-90+60*j;v=y+114;
                    }
                    if(Open(u,v))mines.Add(Place("mine",u,v,mineral));
                }
                if(z==1)for(int j=0;j<5;j++)Place("bloom",x-80+j*11,y+rand.Next(87,101),rand.Next(5));
            }
        }
        DressLandscape();LoadSites();
    }
    void Vendor(int x,int y,int type){
        var stall=Place("market",x,y,type);stall.Radius=42;solid.Add(stall);
        var npc=Place("folk",x-17,y+31,type+3);npc.Fade=256;merchants.Add(npc);
    }
    readonly Dictionary<Thing,int> harvestAt=new Dictionary<Thing,int>();
    void RefreshMines(){
        foreach(var o in mines)if(mined.ContainsKey(o)&&day>=mined[o]&&(!harvestAt.ContainsKey(o)||Wins>harvestAt[o]||Wins>=Groups.Count+missions.Count+scouts.Count+roaming.Count)){
            harvestAt.Remove(o);mined.Remove(o);scenery.Add(o);
        }
    }
    Thing NearStation(){
        foreach(var o in lines)if(Length(o.x-hero.x,(o.y-hero.y)*1.25)<23)return o;
        foreach(var o in stops)if(Length(o.x-hero.x,(o.y-hero.y)*1.25)<23)return o;
        if(Zone!=0){
            foreach(var o in merchants)if(o.Fade>0&&Length(o.x-hero.x,(o.y-hero.y)*1.25)<25)return o;
            foreach(var o in mines)if(!mined.ContainsKey(o)&&Length(o.x-hero.x,(o.y-hero.y)*1.25)<16)return o;
        }
        return null;
    }
    void Arrive(int x,int y,string message){
        PlaceHero(x,y);trail.Clear();camX=hero.x;camY=hero.y-7;vx=vy=0;UpdateHomes(1);
        Notice(message);Sound.Play("open");
    }
    bool Interact(Thing o){
        if(o.Art.Name=="sites"){LinkStation(o);return true;}
        if(o.Art.Name=="mine"){
            mined[o]=day+2;harvestAt[o]=Wins;scenery.Remove(o);Bag[24+o.Row]++;
            Acquired(24+o.Row,o);Sound.Play("pickup");return true;
        }
        if(merchants.Contains(o)){seller=o;shopAway=false;shop=o.Row-3;purchase=0;response="";Panel=7;Sound.Play("open");return true;}
        if(o.Art.Name!="station")return false;
        switch(o.Row){
            case 0:Arrive(5315,281,"Ochre Divide   /   Lift east   ·   Shepherd far east   ·   Atlas southeast");break;
            case 1:Arrive(685,411,"Stillmere   /   Northbound rover");break;
            case 2:Arrive(10296,285,"Underworks   /   Start the three relays   ·   Centre, west, east");break;
            case 3:var lift=stops.Find(t=>t.Row==2);Arrive(lift.X,lift.Y+25,"Ochre Divide   /   Market west");break;
            case 4:
                if(sequence==3){Notice("Core online   /   Mother Zero is in the southeast");break;}
                int slot=stops.FindAll(t=>t.Row==4||t.Row==6).IndexOf(o);
                if(slot==new[]{1,0,2}[sequence]){o.Row=6;sequence++;Notice(sequence==3?"Core online   /   Mother Zero is in the southeast":"Circuit "+sequence+" / 3");}
                else{foreach(var relay in stops)if(relay.Row==6)relay.Row=4;sequence=0;Notice("Reset   /   Centre, west, east");}
                break;
            case 6:Notice(sequence==3?"Core online   /   Mother Zero is in the southeast":"Relay linked   /   "+sequence+" of 3");break;
            default:Notice(logbook[stops.FindAll(t=>t.Row==5).IndexOf(o)]);break;
        }
        return true;
    }
    Thing seller;
    double shopPan;
    bool shopAway;
    const int TradePitch=17,TradeWidth=3*TradePitch;
    internal int tradeLeft,tradeTop;
    void ShopKey(Keys k){
        if(k==Keys.Escape||k==Keys.Back){Panel=0;return;}
        int count=stock[shop].Length;
        int dx=k==Keys.Left||k==Keys.A?-1:k==Keys.Right||k==Keys.D?1:0;
        int dy=k==Keys.Up||k==Keys.W?-1:k==Keys.Down||k==Keys.S?1:0;
        if(dx!=0||dy!=0){
            int col=purchase%3;
            if(dx!=0)purchase=(purchase+dx+count)%count;
            else purchase=purchase<3?Math.Min(col+3,count-1):col;
            response="";shopAway=false;return;
        }
        if(k!=Keys.Enter&&k!=Keys.Space&&k!=Keys.E)return;
        if(shopAway){shopAway=false;return;}
        int id=stock[shop][purchase],cost=prices[shop][purchase];
        if(credits<cost){response="Not enough credits";return;}
        if(id==22||id==23){
            if(edge[id-22]>=12){response="Already at full power";return;}
            forged[id-22]=true;edge[id-22]=12;staff=false;spear=id==22;Bag[id]=1;
        }else if(id==33){if(Bag[33]>0){response="Already owned";return;}Bag[id]=1;staff=spear=true;}else Bag[id]++;
        credits-=cost;Acquired(id,seller);Sound.Play("pickup");response="Purchased";
    }
    void ShopMouse(double x,double y,bool click){
        x-=tradeLeft;y-=tradeTop;
        if(x>=0&&x<TradeWidth&&y>=0&&y<2*TradePitch){
            int n=(int)x/TradePitch+3*((int)y/TradePitch);
            if(n<stock[shop].Length){
                if(n!=purchase)response="";
                purchase=n;shopAway=false;
                if(click)ShopKey(Keys.Enter);
                return;
            }
            shopAway=true;return;
        }
        shopAway=true;response="";
        if(click)Panel=0;
    }
    string TradeDescription(int id){
        switch(id){
            case 22:case 23:return "+1 power for 12 strikes.";
            case 33:return "Wet a lane or shock a ring.";
            case 26:return "2 water + 5 stems per dose.";
            case 25:return "Crystal for advanced builds.";
            case 28:return "Salt from the Underworks.";
            case 0:case 1:return "Potion herb. Collect 5 stems.";
            default:return Description(id);
        }
    }
    void ShopPanel(Battle.PenSet p,string ok,string back,Canvas view,int zoom,int w,int h){
        if(seller==null)return;
        Point pt=view.ScreenPoint(seller.X,seller.Y,zoom,w,h);
        int cx=(int)Math.Round(160+(pt.X-w*.5)/p.S);
        int foot=(int)Math.Round(90+(pt.Y-h*.5)/p.S);
        tradeLeft=Math.Max(4,Math.Min(316-TradeWidth,cx-TradeWidth/2));
        tradeTop=Math.Max(25,Math.Min(109,foot-(int)Math.Ceiling(24*zoom/p.S)-53));
        int x=tradeLeft,y=tradeTop,mid=x+TradeWidth/2;
        var white=Color.WhiteSmoke;var grey=Color.FromArgb(198,198,198);
        string[] title=traders[shop].Split('/');
        p.Text(title[0].Trim().ToUpperInvariant(),mid,y-16,5.9f,white,1);
        p.Text(title[1].Trim(),mid,y-7.4f,4.5f,grey,1);
        p.Box(x,y-16,12,.45f,grey);p.Box(x+TradeWidth-12,y-16,12,.45f,grey);
        InventoryGrid(p,x,y,3,2,TradePitch);
        for(int n=0;n<stock[shop].Length;n++){
            int a=x+n%3*TradePitch,b=y+n/3*TradePitch;
            if(n==purchase&&!shopAway)InventoryCursor(p,a,b,TradePitch);
            ItemIcon(p.G,p.S,stock[shop][n],a+8.5f,b+7,10.5f);
            p.Text(prices[shop][n].ToString(),a+15.8f,b+13.7f,3.9f,white,2);
        }
        p.Badge(x,y+37,TradeWidth,9,Color.FromArgb(215,12,12,14),1.4f);
        p.Text(credits+" CR",x+3,y+41.5f,4.35f,white);
        p.Text(back+"  ×",x+TradeWidth-3,y+41.5f,4.2f,grey,2);
        for(int a=y+49;a<foot-22*zoom/p.S;a+=4)p.Badge(mid-1,a,2,2,white,1);
        if(shopAway)return;
        int id=stock[shop][purchase],price=prices[shop][purchase];
        bool right=x+TradeWidth+94<320;
        int left=right?x+TradeWidth+6:x-94,cy=y+purchase/3*TradePitch+8;
        var panel=Color.FromArgb(244,14,14,14);
        p.Badge(right?left-2:left+86,cy-2,4,4,panel,2);
        p.Badge(left,cy-19,88,38,panel,1.5f);
        p.Text(names[id].ToUpperInvariant(),left+5,cy-11.5f,5.05f,white);
        p.Text("× "+Bag[id],left+83,cy-11.5f,4.25f,grey,2);
        p.Text(TradeDescription(id),left+5,cy-2.6f,4.45f,grey,0,false);
        p.Box(left+5,cy+3.5f,78,.3f,Color.FromArgb(110,110,110));
        p.Text(response!=""?response:ok+"   Buy",left+5,cy+11,4.4f,white);
        p.Text(price+" CR",left+83,cy+11,4.4f,white,2);
    }
    void WriteExpedition(BinaryWriter a){
        a.Write(0x45585031);a.Write(credits);a.Write(sequence);a.Write(staff);
        for(int i=24;i<Bag.Length;i++)a.Write(Bag[i]);
        foreach(var b in Crew)a.Write(licensed.Contains(b.Serial));
        foreach(var g in missions){a.Write(g.cleared);a.Write(Math.Max(0,g.respawnAt-clock));a.Write(g.waitForExit);}
        foreach(var o in mines)a.Write(mined.ContainsKey(o)?mined[o]:0);
        a.Write(0x53495445);
        foreach(var o in mines)a.Write(harvestAt.ContainsKey(o)?harvestAt[o]:-1);
        WriteSites(a);
    }
    void ReadExpedition(BinaryReader r){
        if(r.BaseStream.Position==r.BaseStream.Length)return;
        if(r.ReadInt32()!=0x45585031)throw new InvalidDataException();
        credits=ReadBound(r,999999);sequence=ReadBound(r,3);staff=r.ReadBoolean();
        var relays=stops.FindAll(t=>t.Row==4);for(int j=0;j<sequence;j++)relays[new[]{1,0,2}[j]].Row=6;
        for(int i=24;i<Bag.Length;i++)Bag[i]=ReadBound(r,999999);
        foreach(var b in Crew)if(r.ReadBoolean())licensed.Add(b.Serial);
        foreach(var g in missions){
            g.cleared=r.ReadBoolean();g.respawnAt=r.ReadDouble();g.waitForExit=r.ReadBoolean();
            foreach(var m in g.members){
                if(g.cleared){m.unit.Row=3;m.unit.Frame=7;}
                if(g.respawnAt>0)scenery.Remove(m.unit);
            }
        }
        foreach(var o in mines){int due=ReadBound(r,10000002);if(due>0){mined[o]=due;scenery.Remove(o);}}
        if(r.BaseStream.Position<r.BaseStream.Length){
            if(r.ReadInt32()!=0x53495445)throw new InvalidDataException();
            foreach(var o in mines){int v=r.ReadInt32();if(v>=0)harvestAt[o]=v;}
            ReadSites(r);
        }
    }
}