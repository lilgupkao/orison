using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

static class Sound {
    [DllImport("winmm.dll",EntryPoint="PlaySoundW")]static extern bool PlaySound(IntPtr sound,IntPtr mod,uint flags);
    static GCHandle pinned;
    public static bool Active;
    public static int Volume=60;
    public static byte[] Samples(string name){
        var bytes=File.ReadAllBytes("audio/"+name+".wav");
        for(int i=44;i<bytes.Length-1;i+=2){
            short value=(short)(BitConverter.ToInt16(bytes,i)*Volume/100);
            bytes[i]=(byte)value;bytes[i+1]=(byte)(value>>8);
        }
        return bytes;
    }
    public static void Play(string name){
        if(!Active)return;
        PlaySound(IntPtr.Zero,IntPtr.Zero,0);
        if(pinned.IsAllocated)pinned.Free();
        if(Volume==0||!File.Exists("audio/"+name+".wav"))return;
        try{
            pinned=GCHandle.Alloc(Samples(name),GCHandleType.Pinned);
            PlaySound(pinned.AddrOfPinnedObject(),IntPtr.Zero,7);
        }catch(IOException){}
    }
}
sealed partial class World {
    public readonly int[] Bag={0,0,0,0,0,0,2,2,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};
    readonly string[] names={"Goldbell","Starwort","Fire poppy","Wild clover","Rush","Water lily","Potion","Jaw trap","Reed spear","Iron axe","Field coat","Iron vest","Robot core","Optical sensor","Hydraulic joint","Power cell","Memory chip","Armor plate","Fotia legs","Vesper laser","Rook pike","Oriel coil","Prism spear","Breaker axe","Copper wire","Sun quartz","Pure water","Kiln clay","Frost salt","Herd chip","Atlas gear","Choir lens","Zero heart","Storm staff"};
    public int Panel,Slot,Setting,Zoom=100;
    public PadType Input;
    Thing cutting;
    public bool Cutting {get{return cutting!=null;}}
    double cutTime,petals;
    int flowerX,flowerY,flowerType;
    public void ReadOptions(){
        try{
            if(!File.Exists("settings.txt"))return;
            var lines=File.ReadAllLines("settings.txt");
            int v;
            if(lines.Length>1&&int.TryParse(lines[0],out v))Sound.Volume=Math.Max(0,Math.Min(100,v));
            if(lines.Length>1&&int.TryParse(lines[1],out v))Zoom=Math.Max(60,Math.Min(160,v));
            if(lines.Length>2&&int.TryParse(lines[2],out v))Music.Volume=Math.Max(0,Math.Min(100,v));
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public void Adjust(int amount){
        if(Setting==0)Sound.Volume=Math.Max(0,Math.Min(100,Sound.Volume+amount*10));
        else if(Setting==2)Music.Volume=Math.Max(0,Math.Min(100,Music.Volume+amount*10));
        else Zoom=Math.Max(60,Math.Min(160,Zoom+amount*20));
        if(Sound.Active)try{File.WriteAllLines("settings.txt",new[]{Sound.Volume.ToString(),Zoom.ToString(),Music.Volume.ToString()});}catch(IOException){}catch(UnauthorizedAccessException){}
        Sound.Play("open");
    }
    Thing Nearby(){
        Thing interaction=Opportunity()??NearStation();if(interaction!=null)return interaction;
        Thing nearest=null;double best=23;
        foreach(var npc in People)if(npc.Fade>0&&Length(hero.x-npc.x,(hero.y-npc.y)*1.25)<24)return npc;
        foreach(var o in System.Linq.Enumerable.Concat(scenery,District(hero.X-24,hero.Y-24,48,48))){
            string n=o.Art.Name;
            if(n=="teacher"){
                double reach=Length(hero.x-o.x,hero.y-o.y);
                if(reach<=22&&reach-26<best){nearest=o;best=reach-26;}
                continue;
            }
            if(n=="camp"||n=="echo"){
                if(n=="echo"&&o.Row==5&&merchantStock<=0)continue;
                if(n=="camp"){
                    double reach=Length(hero.x-o.x+12,(hero.y-o.y-7)*1.4);
                    if(reach<35&&reach-31<best){nearest=o;best=reach-31;}
                    continue;
                }
                double d=Length(hero.x-o.x,hero.y-o.y);
                if(d<=22){
                    d-=n=="echo"?14:4;
                    if(d<best){nearest=o;best=d;}
                }
                continue;
            }
            if(n!="items"&&n!="parts"&&n!="bloom"&&!(n=="water"&&o.Row==1))continue;
            double distance=Length(hero.x-o.x,(hero.y-o.y)*1.25);
            if(distance>23||bursts.Contains(o))continue;
            if(n=="items"||n=="parts")distance-=24;
            if(distance<best){nearest=o;best=distance;}
        }
        return nearest;
    }
    void Pick(Thing o){
        int id=o.Frame+(o.Art.Name=="parts"?13:0);Bag[id]++;Acquired(id,o);scenery.Remove(o);drops.Remove(o);
        Sound.Play("pickup");
    }
    void Drop(int item,int x,int y,bool auto){
        Thing o=Place(item>=13?"parts":"items",x,y,0);o.Frame=item>=13?item-13:item;o.Wait=auto?.82:0;
        o.Duration=.53;drops.Add(o);
    }
    public void Gather(){
        if(Cutting||Fight!=null||Switching||Panel!=0)return;
        Thing o=Nearby();
        if(o==null)return;
        ReachFor(o);
        if(EventAction(o)||Interact(o))return;
        if(o.Art.Name=="teacher"){Inspect(0);return;}
        if(o.Art.Name=="folk"){Talk(o);return;}
        if(o.Art.Name=="items"||o.Art.Name=="parts"){Pick(o);return;}
        if(o.Art.Name=="camp"){OpenCamp(o);return;}
        if(o.Art.Name=="echo"){if(o.Row==5){OpenCamp(camps.Find(t=>t.X==o.X-36&&t.Y==o.Y-10));section=4;}else Inspect(o.Row);return;}
        cutting=o;cutTime=0;hero.Left=o.x<hero.x;
        hero.Art=Art["cut"];hero.Row=hero.Frame=0;
        flowerType=o.Art.Name=="water"?5:o.Row%5;flowerX=o.X;flowerY=o.Y;
    }
    bool GatherTick(double dt){
        petals=Math.Max(0,petals-dt);
        for(int i=drops.Count-1;i>=0;i--){
            var o=drops[i];
            o.Duration=Math.Max(0,o.Duration-dt);
            o.Height=(int)(Math.Sin(o.Duration/.53*Math.PI)*10);
            if(o.Wait>0&&(o.Wait-=dt)<=0&&Length(hero.x-o.x,hero.y-o.y)<36)Pick(o);
        }
        if(!Cutting)return false;
        cutTime+=dt;hero.Frame=Math.Min(7,(int)(cutTime*13));
        if(cutTime>=.29&&cutTime-dt<.29){
            Harvest(cutting);petals=.6;Sound.Play("cut");
            Drop(flowerType,(hero.X+flowerX)/2,(hero.Y+flowerY)/2,true);
        }
        if(cutTime>=.64){
            cutting=null;hero.Art=Art["wanderer"];hero.Frame=0;hero.Row=2;
        }
        return true;
    }
    readonly bool[] forged={true,true};
    public bool Equipped(int i){int w=spear?0:1;return (staff?i==33:i==(forged[w]&&edge[w]>0?22:8)+w)||i==(armor?11:10);}
    const int GridLeft=130,GridTop=32,CellSize=15,TabTop=4;
    static readonly string[] tabNames={"ITEMS","WEAPONS","ARMOR","MATERIALS"};
    static readonly int[] tabIcons={6,9,11,1};
    static readonly int[][] contents={
        new[]{6,7},new[]{8,9,22,23,33},new[]{10,11},new[]{0,1,2,3,4,5,12,13,14,15,16,17,18,19,20,21,24,25,26,27,28,29,30,31,32}
    };
    readonly int[] lastSlots=new int[tabNames.Length];
    int tab,hoverTab=-1;
    bool pointerAway;
    int ItemAt(int index){
        foreach(int id in contents[tab])if(Bag[id]>0&&index--==0)return id;
        return -1;
    }
    void SelectTab(int next,bool mouse){
        if(ItemAt(Slot)>=0)lastSlots[tab]=Slot;
        tab=(next+tabNames.Length)%tabNames.Length;
        Slot=ItemAt(lastSlots[tab])<0?0:lastSlots[tab];
        pointerAway=mouse;
        if(!mouse)hoverTab=-1;
        Sound.Play("open");
    }
    void MoveSlot(int dx,int dy){
        int count=0;
        foreach(int id in contents[tab])if(Bag[id]>0)count++;
        if(count==0||ItemAt(Slot)<0)Slot=0;
        else if(dx!=0)Slot=(Slot+dx+count)%count;
        else{
            int rows=(count+3)/4;
            Slot=Math.Min(count-1,((Slot/4+dy+rows)%rows)*4+Slot%4);
        }
        pointerAway=false;hoverTab=-1;
    }
    public int SelectedItem {get{return pointerAway?-1:ItemAt(Slot);}}
    string Description(int id){
        if(id==33)return "Tide ray or shock ring.";if(id>=24)return supplies[id-24];if(id<6)return "5 stems + 2 pure water.";
        switch(id){
            case 6:return "Restores 6 HP in battle.";
            case 7:return "Deals 3 damage on contact.";
            case 8:return "Thrust 3 tiles or sweep 1.";
            case 9:return "Chop or throw up to 2 tiles.";
            case 10:return "Keeps full weapon power.";
            case 11:return "Reduces damage and power.";
            case 12:return "Trade at the campfire.";
            default:return id>=22?"Power +1   /   "+edge[id-22]+" strikes left":new[]{"Aim and tracking module.","Drives legs and treads.","Powers fans and repairs.","Mender control circuit.","Damaged shell material.","Two steps per turn.","Long-range beam.","Close strike for 3 HP.","Hits both nearby foes."}[id-13];
        }
    }
    bool CanDrop(int id){return id>=0&&(id<8||id>=12&&id<22);}
    void Use(int id){
        if(id<0)return;
        if(id<6){if(Brew()&&ItemAt(Slot)<0)Slot=0;}
        else if(id==33){staff=spear=true;Sound.Play("open");}
        else if(id==22||id==23){if(edge[id-22]==0){Sound.Play("alert");return;}forged[id-22]=true;staff=false;spear=id==22;Sound.Play("open");}
        else if(id>=8&&id<10){forged[id-8]=false;staff=false;spear=id==8;Sound.Play("open");}
        else if(id>=10&&id<12){armor=id==11;Sound.Play("open");}
    }
    public void FieldKey(Keys k){
        if(Switching||Cutting||Fight!=null)return;
        if(Panel==8){SwitchKey(k);return;}
        if(Panel==7){ShopKey(k);return;}
        if(Panel==Camp){CampKey(k);return;}
        if(Panel==Story){
            if(k==Keys.Enter||k==Keys.Space||k==Keys.E)ReadNext();
            else if(k==Keys.Escape||k==Keys.Back)Panel=0;
            return;
        }
        if(Panel==4){
            if(k==Keys.Enter||k==Keys.E||k==Keys.Space)NextLine();
            if(k==Keys.Escape||k==Keys.Back)Panel=0;
            return;
        }
        if(k==Keys.M){DraggingMap=false;Panel=Panel==3?0:3;if(Panel==3)FindPlayer();Sound.Play("open");return;}
        if(Panel==3){
            if(k==Keys.Escape||k==Keys.Back)Panel=0;
            if(k==Keys.Home||k==Keys.Enter)FindPlayer();
            if(k==Keys.Add||k==Keys.Oemplus)ScaleMap(1);
            if(k==Keys.Subtract||k==Keys.OemMinus)ScaleMap(-1);
            return;
        }
        if(k==Keys.I||k==Keys.Tab){Panel=Panel==1?0:1;hoverTab=-1;pointerAway=false;if(ItemAt(Slot)<0)Slot=0;Sound.Play("open");return;}
        if(k==Keys.O||k==Keys.F2){Panel=Panel==2?0:2;Sound.Play("open");return;}
        if(k==Keys.Escape||k==Keys.Back){Panel=Panel==0?2:0;return;}
        if(Panel==0){
            if(k==Keys.E)Gather();
            if(k==Keys.Enter){
                Thing o=Nearby();
                if(o!=null&&o.Art.Name!="camp"&&!(o.Art.Name=="echo"&&o.Row==5))Gather();
            }
            if(k==Keys.Oemplus||k==Keys.Add||k==Keys.OemMinus||k==Keys.Subtract){Setting=1;Adjust(k==Keys.Oemplus||k==Keys.Add?1:-1);}
            return;
        }
        int dx=k==Keys.A||k==Keys.Left?-1:k==Keys.D||k==Keys.Right?1:0;
        int dy=k==Keys.W||k==Keys.Up?-1:k==Keys.S||k==Keys.Down?1:0;
        if(Panel==2){
            if(dy!=0)Setting=(Setting+(dy>0?1:2))%3;
            if(dx!=0)Adjust(dx);
            if(k==Keys.Enter||k==Keys.Space)Panel=0;
        }else{
            if(k==Keys.Q||k==Keys.E){SelectTab(tab+(k==Keys.Q?-1:1),false);return;}
            if(dx!=0||dy!=0)MoveSlot(dx,dy);
            int id=SelectedItem;
            if(k==Keys.Enter||k==Keys.Space)Use(id);
            if(k==Keys.X&&CanDrop(id)){
                Bag[id]--;Drop(id,hero.X+6,hero.Y,false);Panel=0;Sound.Play("cut");
            }
        }
    }
    public void FieldMouse(double x,double y,bool click){
        if(Panel==8){SwitchMouse(x,y,click);return;}
        if(Panel==7){ShopMouse(x,y,click);return;}
        if(Panel==Camp){CampMouse(x,y,click);return;}
        if(Panel==Story&&click){ReadNext();return;}
        if(Panel==4&&click){NextLine();return;}
        if(Panel==3){MapMouse(x,y,click);return;}
        if(Panel==1){
            x-=GridLeft;
            hoverTab=-1;
            if(y>=TabTop&&y<GridTop&&x>=-CellSize&&x<5*CellSize){
                pointerAway=true;
                if(y<TabTop+CellSize){
                    hoverTab=(int)Math.Floor(x/CellSize);
                    if(click)SelectTab(hoverTab<0?tab-1:hoverTab>=4?tab+1:hoverTab,true);
                }
                return;
            }
            y-=GridTop;
            pointerAway=x<0||x>=4*CellSize||y<0||y>=PackRows*CellSize;
            if(!pointerAway){
                Slot=(int)(x/CellSize)+4*(int)(y/CellSize);
                if(click)Use(SelectedItem);
            }else if(click)Panel=0;
        }else if(Panel==2&&click){
            if(x>=99&&x<=222&&y>=47&&y<134){
                Setting=y<78?0:y<107?1:2;
                int value=(int)Math.Round(Math.Max(0,Math.Min(1,(x-106)/108))* (Setting==1?5:10));
                Adjust(value-(Setting==0?Sound.Volume/10:Setting==2?Music.Volume/10:(Zoom-60)/20));
            }else if(y>=140||x<90||x>230||x>190&&y<50)Panel=0;
        }
    }
    void ItemIcon(Graphics g,float s,int id,float cx,float cy,float size,int opacity=255){
        var sheet=Art[id>=24?"ores":id>=13?"parts":"items"];
        if(id>=24)id-=24;else if(id>=13)id-=13;
        using(var im=new Bitmap(16,16)){
            for(int j=0;j<16;j++)for(int i=0;i<16;i++){
                var c=Color.FromArgb(sheet.Pixels[j*16*sheet.Cols+id*16+i]);
                int v=(int)(75+c.R*.26+c.G*.35+c.B*.09);
                im.SetPixel(i,j,Color.FromArgb(c.A*opacity/255,v,v,v));
            }
            g.DrawImage(im,new RectangleF((cx-size*.5f)*s,(cy-size*.5f)*s,size*s,size*s),new RectangleF(0,0,16,16),GraphicsUnit.Pixel);
        }
    }
    int PackRows {get{return tab==3&&ItemAt(16)>=0?(ItemAt(24)>=0?7:ItemAt(20)>=0?6:5):4;}}
    static void InventoryGrid(Battle.PenSet p,int x,int y,int cols,int rows,int pitch){
        var line=Color.FromArgb(140,158,158,158);
        p.Box(x,y,cols*pitch,rows*pitch,Color.FromArgb(190,9,9,9));
        for(int n=0;n<=cols;n++)p.Box(x+n*pitch-.25f,y,.5f,rows*pitch,line);
        for(int k=0;k<=rows;k++){
            int b=y+k*pitch;
            p.Box(x,b-.25f,cols*pitch,.5f,line);
            for(int n=0;n<=cols;n++){
                int a=x+n*pitch;
                p.Badge(a-1,b-1,2,2,Color.FromArgb(153,153,153),1);
                p.Badge(a-.5f,b-.5f,1,1,Color.Black,.5f);
            }
        }
    }
    static void InventoryCursor(Battle.PenSet p,int x,int y,int pitch){
        p.Badge(x-.5f,y-.5f,pitch+1,pitch+1,Color.WhiteSmoke,1.6f);
        p.Badge(x+.35f,y+.35f,pitch-.7f,pitch-.7f,Color.FromArgb(58,58,58),1);
    }
    void DrawPack(Battle.PenSet p,string confirm,string drop){
        var white=Color.WhiteSmoke;
        var gray=Color.FromArgb(193,193,193);
        const int side=4*CellSize;
        string prev=Input==PadType.Sony?"L1":Input==PadType.Xbox?"LB":Input==PadType.Usb?"5":"Q";
        string next=Input==PadType.Sony?"R1":Input==PadType.Xbox?"RB":Input==PadType.Usb?"6":"E";
        for(int i=0;i<4;i++){
            int x=GridLeft+i*CellSize;
            ItemIcon(p.G,p.S,tabIcons[i],x+7.5f,TabTop+6.5f,11*.90f,i==tab?255:i==hoverTab?214:110);
            if(i==tab)p.Box(x+3,TabTop+13,9,.75f,white);
        }
        for(int i=0;i<2;i++){
            float cx=GridLeft+(i==0?-.5f:4.5f)*CellSize;
            p.Badge(cx-5.5f,TabTop+3,11,7,gray,1.5f);
            p.Text(i==0?prev:next,cx,TabTop+6.5f,4,Color.Black,1);
        }
        p.Text(tabNames[tab],160,24.5f,4.9f,white,1);
        p.Box(GridLeft,24.5f,12,.45f,gray);p.Box(GridLeft+side-12,24.5f,12,.45f,gray);
        InventoryGrid(p,GridLeft,GridTop,4,PackRows,CellSize);
        for(int n=0;n<4*PackRows;n++){
            int x=GridLeft+n%4*CellSize,y=GridTop+n/4*CellSize;
            if(n==Slot&&!pointerAway&&ItemAt(n)>=0){
                InventoryCursor(p,x,y,CellSize);
            }
            int id=ItemAt(n);
            if(id<0)continue;
            ItemIcon(p.G,p.S,id,x+7.5f,y+7,12*.80f);
            if(Equipped(id))p.Box(x+5,y+13,5,.75f,white);
            if(Bag[id]>1){
                p.Box(x+9,y+9,5,5,Color.FromArgb(211,10,10,10));
                p.Text(Bag[id].ToString(),x+13.5f,y+11.4f,4.15f,white,2);
            }
        }
        int item=SelectedItem;
        if(item<0)return;
        int left=GridLeft+side+6,cy=GridTop+Slot/4*CellSize+7;
        var panel=Color.FromArgb(244,14,14,14);
        p.Badge(left-2,cy-2,4,4,panel,2);
        p.Badge(left,cy-15,74,30,panel,1.5f);
        p.Text(names[item].ToUpperInvariant(),left+5,cy-8,5.2f,white);
        if(CanDrop(item))p.Text("× "+Bag[item],left+69,cy-8,4.4f,gray,2);
        p.Text(Description(item),left+5,cy,4.35f,gray,0,false);
        string action=item>=24&&item!=33?"Workshop":item<6?(CanBrew?confirm+"   Brew":"Cannot brew"):
            item<8?"Combat only":item>=12&&item<22?"Camp part":Equipped(item)?"Equipped":(item==22||item==23)&&edge[item-22]==0?"Repair at camp":confirm+"   Equip";
        p.Text(action,left+5,cy+8.5f,4.3f,white);
        if(CanDrop(item))p.Text(drop+"   Drop",left+69,cy+8.5f,4.3f,white,2);
    }
    void InteractionPrompt(Battle.PenSet p,Canvas view,int zoom,int w,int h,string key){
        Thing target=Nearby();
        if(target==null||target.Wait>0)return;
        bool deposit=target.Art.Name=="mine";
        Sheet art=deposit?Art["deposits"]:target.Prop>=0?Art["divide"]:target.Art;
        // Ignore transparent padding above the sprite. Use the first wind pose for a steady label.
        int stride=art.Width*art.Cols;
        int start=(deposit?VeinRow(target):target.Prop>=0?target.Prop:target.Row)*art.Height*stride+(art.Name=="items"||art.Name=="parts"?target.Frame*art.Width:0);
        int top=0;
        for(;top<art.Height;top++){
            int i=0;
            while(i<art.Width&&(art.Pixels[start+top*stride+i]>>24)==0)i++;
            if(i<art.Width)break;
        }
        if(top==art.Height)return;
        Point anchor=view.ScreenPoint(target.X,target.Y-target.Height-art.Ay+top,zoom,w,h);
        anchor.Y=Math.Max((int)(12*p.S),anchor.Y);
        using(var font=new Font("Segoe UI Black",6.45f*p.S,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var format=(StringFormat)StringFormat.GenericTypographic.Clone()){
            format.Alignment=StringAlignment.Center;
            format.LineAlignment=StringAlignment.Center;
            p.G.DrawString(key,font,Brushes.White,new PointF(anchor.X,anchor.Y-4.5f*p.S),format);
        }
    }
    public void Overlay(Graphics g,int w,int h,Canvas view,int zoom){
        var state=g.Save();
        float s=Math.Min(w/320f,h/180f);
        var white=Color.WhiteSmoke;var grey=Color.FromArgb(180,180,180);var dark=Color.FromArgb(237,19,19,20);
        bool pad=Input!=PadType.None;
        string use=Input==PadType.Sony?"Cross":Input==PadType.Xbox?"A":Input==PadType.Usb?"1":"E";
        string leave=Input==PadType.Sony?"Circle":Input==PadType.Xbox?"B":Input==PadType.Usb?"2":"Esc";
        using(var p=new Battle.PenSet(g,s)){
            if(Switching){
                float t=(float)Math.Min(1,Math.Min(Curtain,1-Curtain)*2.55);
                t=t*t*(3-2*t);
                p.Box(0,0,w/s,h/s,Color.FromArgb((int)(170*t),0,0,0));
                p.Box(0,0,w/s,h/s*.51f*t,Color.FromArgb(18,18,19));
                p.Box(0,h/s*(1-.51f*t),w/s,h/s*.52f*t,Color.FromArgb(18,18,19));
                if(t>.48f){
                    var a=Color.FromArgb((int)(255*(t-.48f)/.52f),white);
                    p.Text(Leaving?"S T I L L M E R E":"E N C O U N T E R",w/s/2,h/s/2,7,a,1);
                    p.Box(w/s/2-73,h/s/2,32,.35f,a);p.Box(w/s/2+41,h/s/2,32,.35f,a);
                }
            }else if(Fight==null){
                if(Panel==1||Panel==7){
                    using(var fade=new LinearGradientBrush(new Rectangle(0,-1,w,h+2),Color.FromArgb(223,0,0,0),Color.FromArgb(38,0,0,0),90f))
                        g.FillRectangle(fade,0,0,w,h);
                }else if(Panel==2)p.Box(0,0,w/s,h/s,Color.FromArgb(93,0,0,0));
                OutlandHUD(p,w,h,s,use);
                if(Panel==0)DrawGains(p,view,zoom,w,h);
                if(Panel==0&&!Cutting&&PickupPose<0)InteractionPrompt(p,view,zoom,w,h,Input==PadType.Sony?"×":use);
                g.TranslateTransform((w-320*s)/2,(h-180*s)/2);
                if(Panel==0&&noticeTime>0){
                    float width=notice.Length>65?296:212;
                    p.Badge(160-width/2,153,width,14,dark,2);p.Text(notice,160,160,4.9f,white,1);
                }
                if(Panel==8)SwitchPanel(p,pad?use:"Enter",leave);
                else if(Panel==7)ShopPanel(p,pad?use:"Enter",leave,view,zoom,w,h);
            else if(Panel==Camp)CampPanel(p,pad?use:"Enter",leave);
                else if(Panel==Story)StoryPanel(p,use);
                else if(Panel==1){
                    DrawPack(p,pad?use:"Enter",Input==PadType.Sony?"□":Input==PadType.Usb?"3":"X");
                }else if(Panel==3)Atlas(p);
                else if(Panel==4)Dialogue(p,use);
                else if(Panel==2){
                    p.Badge(91,30,138,130,dark,4);p.Text("SETTINGS",104,42,7,white);
                    p.Text(leave+"  ×",215,42,5,grey,2);
                    for(int i=0;i<3;i++){
                        int y=58+i*29;
                        float v=i==1?(Zoom-60)/100f:(i==0?Sound.Volume:Music.Volume)/100f;
                        var col=Setting==i?white:grey;
                        if(i==Setting)p.Box(98,y-2,1.3f,6,white);
                        p.Text(i==0?"Game volume":i==1?"World zoom":"Music volume",105,y,5.6f,col);
                        p.Text((i==0?Sound.Volume:i==1?Zoom:Music.Volume)+"%",215,y,5.6f,col,2);
                        p.Box(106,y+10,108,1.5f,Color.Gray);p.Box(106,y+10,v*108,1.5f,col);
                        p.Box(104+108*v,y+8,4,5.5f,col);
                    }
                    p.Badge(105,144,110,12,white,1);
                    p.Text((pad?use:"Enter")+"    /    Resume",160,150,5,Color.Black,1);
                }
            }
        }
        g.Restore(state);
    }
}