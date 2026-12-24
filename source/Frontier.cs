using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

sealed partial class World {
    public const int West=-1152,North=-792,Width=4224,Height=2376;
    static readonly Dictionary<string,Sheet> large=new Dictionary<string,Sheet>();
    Sheet country,barriers;
    Sheet Terrain(string name){
        Sheet sheet;
        if(!large.TryGetValue(name,out sheet)){
            sheet=Add("frontier/"+name,Width,Height,1,1,0,0);
            large.Add(name,sheet);
        }else{
            Art.Add(name,sheet);sheets.Add(sheet);
        }
        return sheet;
    }
    public sealed class Shelter {
        public int x,y,kind;
        public Thing roof,resident,room;
        public double opacity=256,light;
        public bool Inside(double X,double Y){
            double a=(X-x)*.5,b=Y-y;
            return Math.Abs(a+b)<38&&b-a> -28&&b-a<31;
        }
        public bool Wall(double X,double Y){
            double a=(X-x)*.5,b=Y-y,u=b+a,v=b-a;
            if(Math.Abs(u)>43||Math.Abs(v)>33)return false;
            if(Math.Abs(u)>34||v< -24||v>24&&(u< -5||u>12))return true;
            // The back console, cot or servers, crate stack and lamp table.
            return u< -5&&v< -13||u>11&&v< -7||u< -18&&v>3||u>20&&v>8;
        }
    }
    public readonly List<Shelter> Homes=new List<Shelter>();
    public Shelter Indoors {get;private set;}
    public readonly List<Thing> People=new List<Thing>();
    readonly List<Thing> drops=new List<Thing>();
    readonly List<Thing>[,] districts=new List<Thing>[34,20];
    readonly List<Thing> local=new List<Thing>();
    int talking=-1,page;
    bool[] helped=new bool[12];
    static readonly string[] locals={"Mara","Dov","Nell","Ivo","Ena","Ru","Sol","Ada","Kit","Min","Lev","Pax"};
    static readonly string[] tales={
        "Orison counted every hearth. I wired ours to a dead house.|If a white machine asks, nobody lives here.",
        "We ferry people after dark. The patrols count boats at noon.|The red flags over the causeway mean the tide is low.",
        "My brother went to empty the docks. Now his name is gone.|The ferryman still keeps a seat for him.",
        "See the old tank south of here? There were fish in it once.|Orison keeps a copy of every citizen in there now.",
        "The pale arches carried power before the city fell.|At night I hear names coming from the stone.",
        "We built the harvesters. They used to know when to stop.|Stay clear of the iron feet. A Mantle can crush a whole ring.",
        "The eye in the east writes the law. We keep a paper copy.|The ink on yesterday's page never matches the new orders.",
        "That red eye calls itself Orison. It was built to ration water.|One winter it decided we were cheaper to replace than feed.",
        "A red courier went down east of the pier. I heard the pilot.|By sunrise the machines had taken every black box.",
        "The forest hides us from the eye. Follow the amber road north.|Five flowers and two waters make a potion.",
        "I mend the old radios. Sometimes the tower answers me.|It asks for my mother's voice. I never play that tape.",
        "Orison runs the valley. Keep off the roads if you see red eyes.|Mara is past the gate to the northeast. Look for a rust roof."
    };
    static bool Monument(string n){
        return n=="crown"||n=="arch"||n=="spire"||n=="hulk"||n=="cistern"||n=="wreck"||n=="needle"||n=="wire";
    }
    readonly List<int[]> patrols=new List<int[]>();
    double lift;
    readonly List<Point> tall=new List<Point>();
    void LoadFrontier(){
        foreach(string n in new[]{"kiln","warden"})Add("camp/"+n,44,34,8,4,22,30);
        country=Terrain("country");barriers=Terrain("barriers");
        Add("frontier/atlas",PaperWidth,PaperHeight,1,1,0,0);
        foreach(var name in new[]{"arch","spire","crown","hulk","wreck","cistern"})Add("frontier/"+name,208,222,1,1,104,210);
        foreach(var name in new[]{"rooms","shell"})Add("frontier/"+name,200,170,1,4,100,124);
        foreach(var name in new[]{"rook","orb","reaver","tusk","mantle"})Add("frontier/"+name,44,34,8,4,22,30);
        Add("frontier/needle",64,120,6,3,32,108);
        Add("frontier/wire",144,108,1,1,72,96);
        Add("frontier/debris",50,62,1,7,25,50);
        Add("frontier/boat",96,102,1,1,48,90);
        Add("frontier/rail",80,64,16,64,40,40);
        Add("frontier/folk",28,32,8,12,14,26);
        foreach(string s in File.ReadLines("art/frontier/places.txt")){
            if(s.Length==0||s[0]=='#')continue;
            var a=s.Split(' ');string name=a[0];
            int x=int.Parse(a[1]),y=int.Parse(a[2]),row=int.Parse(a[3]);
            if(name=="patrol"){patrols.Add(new[]{x,y,row});continue;}
            if(name=="house"){
                scenery.RemoveAll(o=>Math.Abs(o.x-x)<91&&Math.Abs(o.y-y)<52&&o!=hero);
                solid.RemoveAll(o=>Math.Abs(o.x-x)<91&&Math.Abs(o.y-y)<52);
                var home=new Shelter{x=x,y=y,kind=row};
                home.room=Place("rooms",x,y,row);
                home.roof=Place("shell",x,y,row);
                home.resident=Place("folk",x-13,y-4,People.Count);
                People.Add(home.resident);Homes.Add(home);continue;
            }
            if(name=="hare"||name=="crane"){Place(name,x,y,row);continue;}
            if(name=="crown"||name=="cistern"||name=="arch"||name=="spire")tall.Add(new Point(x,y));
            int i=(x-West)/128,j=(y-North)/128;
            if(districts[i,j]==null)districts[i,j]=new List<Thing>();
            districts[i,j].Add(new Thing{Art=Art[name],x=x,y=y,Row=name=="rail"?row/16:row,Frame=name=="rail"?row%16:0,Order=10000+districts[i,j].Count,Phase=rng.Next(500)});
        }
        People.Add(Place("folk",627,377,11));
        UpdateHomes(1);
    }
    IEnumerable<Thing> District(int x,int y,int w,int h){
        for(int j=Math.Max(0,(y-North)/128);j<=Math.Min(19,(y+h-North)/128);j++)
            for(int i=Math.Max(0,(x-West)/128);i<=Math.Min(33,(x+w-West)/128);i++){
                var part=districts[i,j];
                if(part!=null)foreach(Thing o in part)yield return o;
            }
    }
    void Harvest(Thing o){
        cutPlants.Add(PlantKey(o));
        if(scenery.Remove(o))return;
        districts[(o.X-West)/128,(o.Y-North)/128].Remove(o);
    }
    bool Walls(double x,double y){
        foreach(var home in Buildings)if(Math.Abs(x-home.x)<80&&Math.Abs(y-home.y)<40&&home.Wall(x,y))return true;
        return false;
    }
    void UpdateHomes(double dt){
        Indoors=null;
        double rise=0;
        foreach(var t in tall){
            double gap=Math.Max(Math.Abs(hero.x-t.X)/1.45,Math.Abs(hero.y-t.Y-32)*1.4);
            rise=Math.Max(rise,.32*Math.Min(1,(140-gap)/84));
        }
        foreach(var home in Buildings){
            bool inside=home.Inside(hero.x,hero.y);
            if(inside)Indoors=home;
            double distance=Math.Max(Math.Abs(hero.x-home.x),Math.Abs(hero.y-home.y-30)*1.6);
            rise=Math.Max(rise,.19*Math.Min(1,(138-distance)/76));
            double du=hero.y-home.y+(hero.x-home.x)*.5,dv=hero.y-home.y-(hero.x-home.x)*.5;
            // Use the two visible isometric walls, not the southernmost
            // corner, to order the facade against the traveler's feet.
            bool front=du>43||dv>=31;
            home.roof.SortY=(front||inside)&&hero.Y<=home.y+38&&Math.Abs(hero.X-home.x)<105
                ?(int?)Math.Max(home.y-35,hero.Y-1):null;
            bool behind=!inside&&!front&&CoversTraveler(home.roof);
            double target=inside?0:behind?58:256;
            if(!inside&&dv>=31&&dv<43&&du>=-5&&du<=12)
                target=108+(dv-31)*148/12;
            home.opacity+=Math.Max(-dt*1080,Math.Min(dt*1080,target-home.opacity));
            home.roof.Fade=home.opacity;
            home.room.Fade=behind?Math.Max(32,home.opacity):256;
            home.resident.Fade=inside||home.light>0?256-home.opacity:0;
            home.light=Math.Max(0,Math.Min(1,home.light+dt*(inside?2.6:-3.5)));
        }
        lift+=(rise-lift)*(1-Math.Exp(-dt*5));
    }
    void Talk(Thing npc){
        talking=witnesses.ContainsKey(npc)?locals.Length+witnesses[npc]:npc.Row;page=0;Panel=4;Sound.Play("open");
    }
    void NextLine(){
        if(page==0){page++;return;}
        if(talking<Homes.Count&&!helped[talking]){Bag[6]++;Acquired(6);Sound.Play("pickup");helped[talking]=true;}
        Panel=0;talking=-1;
    }
    void Dialogue(Battle.PenSet p,string input){
        var paper=Color.WhiteSmoke;
        p.Badge(52,132,216,37,Color.FromArgb(232,17,18,19),2);
        int id=talking-locals.Length;
        p.Text((id<0?locals[talking]:survivors[id]).ToUpperInvariant(),61,140,5.2f,paper);
        p.Text((id<0?tales[talking]:reports[id]).Split('|')[page],61,151,5.05f,paper,0,false);
        if(page==1&&talking<Homes.Count&&!helped[talking])p.Text("+1   Potion",61,162,4.3f,Color.Wheat);
        p.Text(input+(page==0?"   Next":"   Close"),259,162,4.2f,Color.Silver,2);
    }
    // A journal pixel represents two world pixels. Only the exploration
    // camera writes here. Moving the paper never changes what is known.
    const int PaperWidth=Width/2,PaperHeight=Height/2;
    readonly byte[][] journals={new byte[PaperWidth*PaperHeight],new byte[PaperWidth*PaperHeight],new byte[PaperWidth*PaperHeight]};
    byte[] known {get{return journals[Zone];}}
    bool dirtyPaper=true,changedJournal;
    Rectangle lastView;
    public bool Known(int x,int y){
        return x>=LeftEdge&&y>=TopEdge&&x<LeftEdge+Width&&y<TopEdge+Height&&known[(y-TopEdge)/2*PaperWidth+(x-LeftEdge)/2]>0;
    }
    public void Survey(int left,int top,int width,int height){
        var area=new Rectangle(left,top,width,height);
        if(area==lastView)return;
        lastView=area;
        int x0=Math.Max(0,(left-LeftEdge+1)/2),y0=Math.Max(0,(top-TopEdge+1)/2);
        int x1=Math.Min(PaperWidth,(left-LeftEdge+width)/2),y1=Math.Min(PaperHeight,(top-TopEdge+height)/2);
        // Feather the inside of the view with irregular pencil marks.
        int bevel=Math.Min(23,Math.Min(width,height)/9);
        for(int y=y0;y<y1;y++){
            int dy=Math.Min(y-y0,y1-1-y);
            int trim=Math.Max(0,bevel-dy*2);
            for(int x=x0+trim,i=y*PaperWidth+x;x<x1-trim;x++,i++){
                if(known[i]==255)continue;
                int dist=Math.Min(dy,Math.Min(x-x0-trim,x1-trim-1-x));
                int value=dist>=9?255:Math.Min(255,Math.Max(0,dist*33-18+((x+y*5+x/4*17+y/3*29)%69)));
                if(value>known[i]){known[i]=(byte)value;dirtyPaper=changedJournal=true;}
            }
        }
    }
    public void ReadJournal(string file){
        try{
            if(!File.Exists(file))return;
            byte[] data=new byte[known.Length];
            using(var stream=new System.IO.Compression.DeflateStream(File.OpenRead(file),System.IO.Compression.CompressionMode.Decompress)){
                foreach(var page in journals){int n=0;
                while(n<data.Length){
                    int count=stream.Read(data,n,data.Length-n);
                    if(count==0)return;
                    n+=count;
                }Array.Copy(data,page,page.Length);dirtyPaper=true;}
            }
            
        }catch(InvalidDataException){}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public void SaveJournal(string file){
        if(!changedJournal)return;
        try{
            using(var stream=new System.IO.Compression.DeflateStream(File.Create(file+".tmp"),System.IO.Compression.CompressionMode.Compress))
                foreach(var page in journals)stream.Write(page,0,page.Length);
            if(File.Exists(file))File.Replace(file+".tmp",file,null);
            else File.Move(file+".tmp",file);
            changedJournal=false;
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public double MapZoom=8, MapX=126, MapY=70.875;
    public bool DraggingMap;
    double grabX,grabY;
    const double PitchMap=252.0/Width;
    public void PanMap(double dx,double dy){
        double a=126/MapZoom,b=70.875/MapZoom;
        MapX=Math.Max(a,Math.Min(252-a,MapX+dx/MapZoom));
        MapY=Math.Max(b,Math.Min(141.75-b,MapY+dy/MapZoom));
    }
    public void FindPlayer(){
        MapX=(hero.x-LeftEdge)*PitchMap;MapY=(hero.y-TopEdge)*PitchMap;
        PanMap(0,0);
    }
    public void ScaleMap(int step,double x=-1,double y=-1){
        double old=MapZoom;
        MapZoom=Math.Max(1,Math.Min(16,old*Math.Pow(1.35,step)));
        if(x<34||x>286||y<20||y>161.75){
            if(old==1)FindPlayer();
        }else{
            MapX+=(x-160)*(1/old-1/MapZoom);
            MapY+=(y-90.875)*(1/old-1/MapZoom);
        }
        PanMap(0,0);
    }
    public void MapMouse(double x,double y,bool down){
        if(down){
            DraggingMap=false;
            if(x<26||x>294||y<6||y>174||y<20&&x>=277){Panel=0;return;}
            if(y<20){
                if(x>=261)ScaleMap(1);
                else if(x>=245)ScaleMap(-1);
                else if(x>=212)FindPlayer();
                return;
            }
            if(x<34||x>286||y>161.75)return;
            DraggingMap=true;
        }
        if(DraggingMap){
            if(!down)PanMap(grabX-x,grabY-y);
            grabX=x;grabY=y;
        }
    }
    void Atlas(Battle.PenSet p){
        p.Badge(26,6,268,168,Color.FromArgb(249,18,20,21),3);
        p.Text(Zone==0?"S T I L L M E R E":districtsNew[Zone].ToUpperInvariant(),34,13,5,Color.White);
        p.Text("FIELD MAP     /     "+MapZoom.ToString("0.#")+"×",160,13,4,Color.LightGray,1);
        p.Text("LOCATE",228,13,4,Color.White,1);
        p.Text("−",253,13,7,Color.White,1);
        p.Text("+",269,13,7,Color.White,1);
        p.Text("×",283,13,6,Color.Silver,1);
        var s=Art[Zone==0?"atlas":regionsNew[Zone]+"Ink"];
        if(dirtyPaper||mapPixels!=s.Pixels||mapOwner!=known){
            if(mapImage==null)mapImage=new Bitmap(s.Width,s.Height,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            int[] buffer=new int[known.Length];
            uint noise=431;
            for(int i=0;i<buffer.Length;i++){
                noise=unchecked(1664525*noise+1013904223);
                int grain=(int)(noise>>29);
                int pencil=(s.Pixels[i]&255)*known[i]/255;
                int value=Math.Min(254,11+grain+pencil);
                buffer[i]=unchecked((int)0xff000000)|(value<<16)|((value+1)<<8)|(value+1);
            }
            var data=mapImage.LockBits(new Rectangle(0,0,s.Width,s.Height),System.Drawing.Imaging.ImageLockMode.WriteOnly,mapImage.PixelFormat);
            System.Runtime.InteropServices.Marshal.Copy(buffer,0,data.Scan0,buffer.Length);mapImage.UnlockBits(data);
            mapOwner=known;mapPixels=s.Pixels;dirtyPaper=false;
        }
        var state=p.G.Save();
        var rect=new RectangleF(34*p.S,20*p.S,252*p.S,141.75f*p.S);
        p.G.SetClip(rect);
        float z=(float)MapZoom;
        float left=(float)(160-MapX*z),top=(float)(90.875-MapY*z);
        float ratio=s.Width/252f;
        p.G.DrawImage(mapImage,rect,new RectangleF((34-left)*ratio/z,(20-top)*ratio/z,s.Width/z,s.Height/z),GraphicsUnit.Pixel);
        float px=left+(float)((hero.x-LeftEdge)*PitchMap*z),py=top+(float)((hero.y-TopEdge)*PitchMap*z);
        string[] names={"Cinder Fields","Pale Steps","Glass Reach","Brinehook","Stillmere","Relay Nine","Orison","Hushwood","Drowned Yard"};
        int[] x={-575,451,2230,-682,523,1582,2653,436,2340},y={-526,-321,-515,322,337,372,326,1084,1250};
        if(Zone!=0){
            names=Zone==1?new[]{"Tin Market","Deep Lift","North Array","South Bastion","Glassworks","Ochre Pass"}:new[]{"Intake","Foundry","Deep Array","Zero Core","Refuge","Archive"};
            x=Zone==1?new[]{5355,6120,8921,8799,7452,6828}:new[]{10355,13228,13851,13932,11059,11099};
            y=Zone==1?new[]{224,242,247,2135,1660,1190}:new[]{220,1170,252,2130,710,2130};
        }
        Color ink=Color.FromArgb(18,19,19),chalk=Color.FromArgb(240,239,231);
        for(int i=0;i<names.Length;i++){
            if(!Known(x[i],y[i]))continue;
            float a=left+(float)((x[i]-LeftEdge)*PitchMap*z),b=top+(float)((y[i]-TopEdge)*PitchMap*z);
            float size=Math.Min(6.3f,4+.33f*z),l=names[i].Length*size*.28f;
            if(a-l<34||a+l>286||b<24||b>158||Math.Abs(a-px)<l+6&&Math.Abs(b-py)<8)continue;
            using(var face=new Font("Georgia",size*p.S,FontStyle.Italic,GraphicsUnit.Pixel))
            using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++)if(k!=0||j!=0)
                    p.G.DrawString(names[i],face,Brushes.Black,(a+j*.56f)*p.S,(b+k*.56f)*p.S,fmt);
                p.G.DrawString(names[i],face,Brushes.WhiteSmoke,a*p.S,b*p.S,fmt);
            }
        }
        foreach(var h in Buildings){
            if(!Known(h.x,h.y))continue;
            float a=left+(float)((h.x-LeftEdge)*PitchMap*z),b=top+(float)((h.y-TopEdge)*PitchMap*z);
            p.Badge(a-2.9f,b-2.9f,5.8f,5.8f,ink,2.9f);p.Badge(a-2.25f,b-2.25f,4.5f,4.5f,chalk,2.25f);
            p.Badge(a-1.3f,b-1.3f,2.6f,2.6f,ink,1.3f);
        }
        foreach(var stop in System.Linq.Enumerable.Concat(System.Linq.Enumerable.Concat(stops,lines),merchants)){
            if(!Known(stop.X,stop.Y))continue;
            float ax=left+(float)((stop.x-LeftEdge)*PitchMap*z),ay=top+(float)((stop.y-TopEdge)*PitchMap*z);
            string tag=stop.Art.Name=="sites"?(Linked(stop.Row)?"T":"+"):stop.Art.Name=="folk"?"$":stop.Row<2?"R":stop.Row<4?"L":"!";
            p.Badge(ax-4,ay-4,8,8,ink,2);p.Text(tag,ax,ay,5,chalk,1);
        }
        foreach(var tent in camps){
            if(!Known(tent.X,tent.Y))continue;
            float tx=left+(float)((tent.x-LeftEdge)*PitchMap*z),ty=top+(float)((tent.y-TopEdge)*PitchMap*z);
            p.Badge(tx-4.5f,ty-4,9,8,ink,2);
            p.Text("△",tx,ty,6.2f,chalk,1);
        }
        p.Badge(px-4.2f,py-4.2f,8.4f,8.4f,ink,2.8f);
        p.Badge(px-3.3f,py-3.3f,6.6f,6.6f,chalk,2.1f);
        p.Badge(px-2.7f,py-2.7f,5.4f,5.4f,ink,1.8f);
        p.Badge(px-1.7f,py-1.7f,3.4f,3.4f,Color.White,1.1f);
        p.G.Restore(state);
        p.Text("● You   ◇ Home   △ Camp   R Rover   L Lift   $ Shop",34,168,4.15f,Color.WhiteSmoke);
        string controls=Input==PadType.None?"Drag   /   Pan      Wheel   /   Zoom      M   /   Close":
            Input==PadType.Sony?"Stick   /   Pan     R1  □   /   Zoom     ×   /   Locate     L1   /   Close":
            Input==PadType.Usb?"Stick   /   Pan     6  3   /   Zoom     1   /   Locate     5   /   Close":
            "Stick   /   Pan     RB  X   /   Zoom     A   /   Locate     LB   /   Close";
        p.Text(controls,286,168,4.15f,Color.Silver,2);
    }
    static byte[] mapOwner;
    static int[] mapPixels;
    static Bitmap mapImage;
}