using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class Battle {
    static readonly Color paper=Color.FromArgb(255,252,241),ink=Color.FromArgb(26,25,25);
    const int L=254,T=53,Pitch=27;
    int IconTop {get{return T+(Menu==Pack?10:Menu==Techniques||Menu==ConfirmEscape||Targeting?20:0);}}
    public void Mouse(double x,double y,bool click) {
        if(GuideMouse(x,y,click))return;
        if(Phase!=0)return;
        if(PartMode&&x>=243&&x<315&&y>=39&&y<=50){
            int choice=(int)((x-243)/18);
            if(click&&(choice==3||Integrity(Guardian,choice)>0))part=choice;
            return;
        }
        int top=IconTop;
        if(Menu!=Main&&x>=L&&x<=L+51&&y>=top+Pitch*(Menu==Pack?2:1)&&y<=top+Pitch*(Menu==Pack?2:1)+11){
            if(click)Cancel();return;
        }
        if(Targeting){
            if(Menu==Aim&&Unit==null){
                Enemy hovered=null;
                foreach(var e in Enemies){
                    if(e.Hp<=0||!Selectable(e.Cell))continue;
                    double sx=125+X(e.Cell)-CX,sy=95+Y(e.Cell)-CY-(e.Ranged?13:0);
                    if(Math.Abs(x-sx)<=12&&y>=sy-23&&y<=sy&&(hovered==null||sy>95+hovered.DrawY-CY))hovered=e;
                }
                if(hovered!=null){PointAt(hovered.Cell);if(click)Choose(hovered.Cell);return;}
            }
            for(int i=0;i<49;i++)if(Selectable(i)&&Math.Abs(x-(125+X(i)-CX))+2*Math.Abs(y-(95+Y(i)-CY))<=16){
                PointAt(i);if(click)Choose(i);return;
            }
            if(Menu==Aim&&click&&x>=L&&x<=L+51&&y>=top&&y<=top+24)Choose(Target);
            return;
        }
        if(x<L||x>=L+51||y<top||(x-L)%Pitch>=24||(y-top)%Pitch>=24)return;
        int index=(int)((x-L)/Pitch)+2*(int)((y-top)/Pitch);
        if(index>=Labels.Length)return;
        Hover(index);if(click)Choose(index);
    }
    public sealed class PenSet:IDisposable {
        public Graphics G;
        public float S;
        public PenSet(Graphics g,float s){
            G=g;S=s;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.CompositingMode=CompositingMode.SourceOver;
        }
        public void Box(float x,float y,float w,float h,Color color){
            using(var b=new SolidBrush(color))G.FillRectangle(b,x*S,y*S,w*S,h*S);
        }
        public void Badge(float x,float y,float w,float h,Color color,float cut){
            float a=x*S,b=y*S,c=(x+w)*S,d=(y+h)*S,t=cut*S;
            using(var brush=new SolidBrush(color))G.FillPolygon(brush,new[]{new PointF(a+t,b),new PointF(c-t,b),new PointF(c,b+t),new PointF(c,d-t),new PointF(c-t,d),new PointF(a+t,d),new PointF(a,d-t),new PointF(a,b+t)});
        }
        Dictionary<float,Font> fonts=new Dictionary<float,Font>();
        public void Text(string str,float x,float y,float size,Color color,int align=0,bool strong=true){
            float key=strong?size:-size;
            Font font;
            if(!fonts.TryGetValue(key,out font)){
                font=new Font(strong?"Segoe UI":"Segoe UI Semibold",size*S,strong?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
                fonts.Add(key,font);
            }
            using(var b=new SolidBrush(color))
            using(var sf=(StringFormat)StringFormat.GenericTypographic.Clone()){
                sf.Alignment=(StringAlignment)align;sf.LineAlignment=StringAlignment.Center;
                G.DrawString(str,font,b,new PointF(x*S,y*S),sf);
            }
        }
        public void Icon(Sheet s,int f,int row,float x,float y,float size){
            using(var b=new Bitmap(16,16)){
                for(int j=0;j<16;j++)for(int i=0;i<16;i++)
                    b.SetPixel(i,j,Color.FromArgb(s.Pixels[(16*row+j)*s.Width*s.Cols+16*f+i]));
                G.DrawImage(b,new RectangleF(x*S,y*S,size*S,size*S),new RectangleF(0,0,16,16),GraphicsUnit.Pixel);
            }
        }
        public void Point(float x,float y,bool down){
            using(var b=new SolidBrush(paper))G.FillPolygon(b,down?
                new[]{new PointF((x-2.4f)*S,y*S),new PointF((x+2.4f)*S,y*S),new PointF(x*S,(y+2.5f)*S)}:
                new[]{new PointF(x*S,(y-2.7f)*S),new PointF(x*S,(y+2.7f)*S),new PointF((x-3)*S,y*S)});
        }
        public void Dispose(){foreach(var f in fonts.Values)f.Dispose();}
    }
    public void Present(Canvas c,Graphics g,float s,int w,int h,Sheet icons,Sheet kit){
        var saved=g.Save();
        g.Clear(Color.Black);
        g.TranslateTransform((w-320*s)/2,(h-180*s)/2);
        g.SetClip(new RectangleF(0,0,320*s,180*s));
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(c.Background,new RectangleF(-s,-s,322*s,182*s),new RectangleF(0,0,322,182),GraphicsUnit.Pixel);
        Hud(g,s,icons,kit);
        g.Restore(saved);
    }
    static void HealthBar(PenSet p,float y,string name,int hp,int max,Color background,bool compact=false){
        float scale=compact?.5f:1;
        p.Box(8,y,83*scale,15*scale,background);
        p.Text(name.ToUpperInvariant(),8+4*scale,y+5.75f*scale,compact?3.5f:5.2f,paper);
        p.Text(hp+" / "+max,8+79*scale,y+5.75f*scale,compact?3.25f:4.8f,paper,2);
        float stride=75.6f/max;
        for(int i=0;i<max;i++)
            p.Box(8+(4+i*stride)*scale,y+10*scale,(stride-.6f)*scale,2*scale,i<hp?paper:Color.FromArgb(83,78,72));
    }
    readonly List<RectangleF> priorBars=new List<RectangleF>();
    void HeadBar(PenSet p,int x,int y,string name,int hp,int max){
        float anchor=125+x-CX,top=95+y-CY-34,cx=anchor,cy=top;
        float best=float.MaxValue;
        var actors=new List<RectangleF>{new RectangleF(125+X(P)-CX-12,95+Y(P)-CY-27,25,30)};
        foreach(var e in Enemies)if(e.Hp>0)actors.Add(e.Kind=="goliath"?new RectangleF(125+e.DrawX-CX-28,95+e.DrawY-CY-53,56,56):e.Kind=="carrier"?new RectangleF(125+e.DrawX-CX-23,95+e.DrawY-CY-29,46,32):new RectangleF(125+e.DrawX-CX-15,95+e.DrawY-CY-24,30,27));
        foreach(var b in Party)if(b.Hp>0)actors.Add(new RectangleF(125+X(b.Cell)-13-CX,95+Y(b.Cell)-24-CY,26,29));
        for(int j=-6;j<=9;j++)for(int k=-13;k<=13;k++){
            float a=anchor+k*6,b=top+j*7;
            if(a<20||a>222||b<24||b>147)continue;
            if(Party.Count==0?a<128&&b<39:b<37||a<70&&b<30+8.5f*Party.Count)continue;
            var rect=new RectangleF(a-20,b-7,40,14);
            float score=Math.Abs(k)*6+Math.Abs(j)*10+(j>0?6:0);
            foreach(var bar in priorBars)if(rect.IntersectsWith(bar))score+=1000;
            foreach(var actor in actors)if(actor.IntersectsWith(rect))score+=300;
            if(score<best){best=score;cx=a;cy=b;}
        }
        priorBars.Add(new RectangleF(cx-20,cy-7,40,14));
        if(Math.Abs(cx-anchor)>12||Math.Abs(cy-top)>8){
            using(var line=new Pen(Color.FromArgb(166,paper),Math.Max(1,p.S*.35f)))
                p.G.DrawLine(line,cx*p.S,cy*p.S,anchor*p.S,(top+15)*p.S);
        }
        p.Badge(cx-19,cy-6,38,12,Color.FromArgb(235,ink),1.6f);
        p.Text(name=="MOTHER ZERO"?"ZERO":name,cx-16,cy-2,name.Length>6?3.5f:4.2f,paper);
        p.Text(hp+" / "+max,cx+16,cy-2,3.9f,paper,2);
        for(int i=0;i<max;i++)p.Box(cx-16+i*32f/max,cy+1.5f,32f/max-.55f,2.25f,i<hp?paper:Color.FromArgb(89,82,76));
    }
    void Commands(PenSet p,Sheet icons,Sheet kit){
        int top=IconTop;
        string title=Menu==Techniques?Weapon:Menu==Pack?"Item":Menu==ConfirmEscape?"Escape?":Menu==Aim?(Unit==null?StrikeName:Cursor==3?Companion.Skills[Unit.Tool]:Companion.Tools[Unit.Tool]):Menu==Walk?"Move":Menu==PlaceTrap?"Trap":Labels[Cursor];
        p.Badge(L-3,top-14,57,10,ink,1.7f);
        p.Text(title.ToUpperInvariant(),L+25.5f,top-9,4.8f,paper,1);
        if(Targeting){
            p.Badge(L,top,51,24,paper,3);
            if(Menu==Aim&&Unit!=null){
                p.Icon(icons,Cursor==3?4:1,0,L+3,top+6,12);
                p.Text(HitCount(Target,command==3)>0?"Strike":CanReact(Target,command==3)?"Cast":"Fire",L+32,top+12,5.4f,ink,1);
            }else if(Menu==Aim){
                p.Icon(kit,(Spear?0:2)+Technique,0,L+3,top+6,12);
                p.Text(Staff&&Technique==0?"Cast":InPattern?"Strike":"Aim",L+32,top+12,5.6f,ink,1);
            }else{
                p.Icon(Menu==Walk?icons:kit,Menu==Walk?0:5,0,L+3,top+6,12);
                p.Text("Pick tile",L+32,top+12,5,ink,1);
            }
        }else{
            int count=Labels.Length;
            for(int i=0;i<count;i++){
                float x=L+i%2*Pitch,y=top+i/2*Pitch;
                bool selected=Cursor==i;
                var sheet=icons;int id=i;
                if(Menu==Main&&i==3){if(Unit!=null)id=4;else{sheet=kit;id=9;}}
                if(Menu==Techniques){sheet=kit;id=(Spear?0:2)+i;}
                if(Menu==Pack){sheet=kit;id=new[]{4,5,Spear?2:0,6}[i];}
                if(Menu==ConfirmEscape){sheet=kit;id=i==0?7:8;}
                p.Badge(x,y+1,24,24,Color.FromArgb(96,ink),3);
                if(selected)p.Badge(x-.7f,y-.7f,25.4f,25.4f,paper,4);
                p.Badge(x,y,24,24,selected?ink:paper,selected?4:3);
                p.Icon(sheet,id,selected?1:0,x+5,y+5,14);
                if(Menu==Pack&&i<2)p.Text((i==0?Potions:Snares).ToString(),x+22,y+20,4.5f,selected?paper:ink,2);
                if(!Enabled(i))p.Badge(x,y,24,24,Color.FromArgb(115,selected?ink:paper),3);
            }
        }
        if(Menu!=Main){
            int by=top+Pitch*(Menu==Pack?2:1);
            p.Badge(L,by,51,11,Color.FromArgb(222,ink),1);
            p.Icon(kit,8,1,L+12,by+2.5f,6);
            p.Text("BACK",L+29,by+5.5f,4.35f,paper,1);
        }
    }
    public void Hud(Graphics g,float scale,Sheet icons,Sheet kit) {
        using(var p=new PenSet(g,scale)){
            string accept=Prompts==PadType.Sony?"Cross":Prompts==PadType.Usb?"1":"A";
            string back=Prompts==PadType.Sony?"Circle":Prompts==PadType.Usb?"2":"B";
            var dark=Color.FromArgb(227,ink);
            var grey=Color.FromArgb(169,167,156);
            var ember=Color.FromArgb(255,144,94);
            using(var fade=new LinearGradientBrush(new RectangleF(0,0,320*scale,181*scale),Color.Black,Color.Transparent,90f)){
                fade.InterpolationColors=new ColorBlend{Positions=new[]{0f,.25f,.65f,1f},Colors=new[]{Color.FromArgb(123,14,14,19),Color.FromArgb(21,14,14,19),Color.FromArgb(15,14,14,19),Color.FromArgb(144,14,14,19)}};
                g.FillRectangle(fade,0,0,320*scale,180*scale);
            }
            if(Phase==3){
                float fadeIn=(float)Math.Min(1,Timer/.16);
                p.Box(0,0,320,180,Color.FromArgb((int)(138*fadeIn),8,8,10));
                var text=Color.FromArgb((int)(255*fadeIn),paper);
                p.Text(Win?"W I N":"L O S E",160,90,12,text,1);
                float length=(float)(32*Math.Max(0,1-Timer/ResultSeconds));
                p.Box(132-length,90,length,.55f,text);
                p.Box(188,90,length,.55f,text);
                return;
            }
            HealthBar(p,7,"Wanderer",Hp,12,dark);
            for(int i=0;i<Party.Count;i++){
                var member=Party[i];
                HealthBar(p,23+8.5f*i,member.Name,member.Hp,member.Max,dark,true);
            }
            priorBars.Clear();
            foreach(var e in Enemies)if(e.Hp>0)HeadBar(p,e.DrawX,e.DrawY-(e.Kind=="goliath"?26:e.Kind=="carrier"?10:e.Kind=="atlasBot"?8:0),e.Name.ToUpperInvariant()+(e.Second?" II":""),e.Hp,e.Max);
            float gearX=Party.Count==0?8:111,gearY=Party.Count==0?23:19;
            p.Box(gearX,gearY,69,8,dark);
            p.Text(Weapon+"   /   "+Coat,gearX+3,gearY+4,4.35f,paper,0,false);
            p.Box(gearX+70,gearY,30,8,dark);
            p.Text("FOCUS",gearX+72,gearY+4,3.75f,paper);
            for(int i=0;i<2;i++)p.Box(gearX+89+i*5,gearY+2,4,4,i<Focus?paper:Color.FromArgb(101,98,92));
            if(Unit!=null&&Phase==0){
                p.Badge(226,19,86,10,dark,1);
                p.Text(Unit.Name+"   /   "+Companion.Tools[Unit.Tool],269,24,4.5f,paper,1);
            }
            var queue=new List<string>();
            queue.Add("YOU  "+Round.ToString("00"));
            int active=0;
            foreach(var b in Party)if(b.Hp>0){
                if(b==Unit)active=queue.Count;
                queue.Add(b.Name.ToUpperInvariant());
            }
            foreach(var e in Enemies)if(e.Hp>0){
                if(Acting==e)active=queue.Count;
                queue.Add(e.Name.ToUpperInvariant());
            }
            float pitch=Math.Min(33,(Archer>0?128f:205f)/queue.Count);
            for(int q=0;q<queue.Count;q++){
                float pos=97+q*pitch;
                p.Badge(pos,7,pitch-1,10,q==active?paper:dark,1);
                p.Text(queue[q]=="MOTHER ZERO"&&pitch<32?"ZERO":queue[q],pos+(pitch-1)/2,12,pitch<20?3.45f:pitch<26?3.7f:4.5f,q==active?ink:paper,1);
            }
            if(Archer>0){
                p.Badge(226,7,86,10,dark,1);
                p.Text(Lock<0?"LASER   /   COVER":ranged.Stun?"VESPER   /   STUNNED":Fired?"LASER   /   DODGE CYAN TILE":"VESPER   /   CHARGING",269,12,4.2f,Fired?Color.PaleTurquoise:paper,1);
            }
            if(Phase==1&&(Action==1||Action==4)&&Timer>.18){
                foreach(var e in Enemies)if(e.Hit){
                    float bx=125+e.DrawX-CX+13,by=95+e.DrawY-CY-11-(float)Timer*8;
                    p.Box(bx-6,by-4,12,8,dark);p.Text("−"+e.LastHit,bx,by,5.4f,paper,1);
                }
            }
            if((Phase==2||Phase==4)&&(Hit>0||TrapDamage>0)&&Timer>.18){
                int target=TrapDamage>0?Acting.Cell:P;
                float dx=125+X(target)-CX+14,dy=95+Y(target)-CY-13-(float)Timer*8;
                p.Box(dx-6,dy-4,12,8,dark);
                p.Text("−"+(TrapDamage>0?TrapDamage:Hit),dx,dy,5.4f,paper,1);
            }
            float tx=125+X(Origin)-CX,ty=95+Y(Origin)-CY-(Unit==null?26:21);
            bool overlap=false;
            foreach(var e in Enemies)if(e.Hp>0&&Math.Abs(X(P)-e.DrawX)<19&&Y(P)-26>=e.DrawY-32&&Y(P)-26<=e.DrawY+3)overlap=true;
            if(Unit!=null?Phase==0:!overlap&&!(Phase==1&&Action==0))p.Point(tx,ty,true);
            if(Phase==0){Commands(p,icons,kit);PartsPanel(p);PredictionPanel(p);}
            p.Box(8,156,82,16,dark);
            p.Box(8,156,1.2f,16,ember);
            p.Text(!FocusEnemy.Ranged?(Name=="Mother Zero"?"ZERO":Name.ToUpperInvariant())+"    /    "+(FocusEnemy.Stun?"STUNNED":Intent.ToUpperInvariant()):"VESPER    /    "+(Fired?"LASER":"CHARGE"),13,161,4.5f,ember);
            p.Text(FocusEnemy.Stun?"Skips this turn":FocusEnemy.Ranged?(Fired?"Dodge the marked tile":"Charging for next turn"):Damage==0?(Effect!=""?Effect:Name+" steps one tile"):(Unit!=null?Damage:Incoming)+" damage   ·   "+(Effect.Length>0?Effect:Danger.Count+" threatened tiles"),13,168,4.3f,paper,0,false);
            p.Box(93,156,219,16,dark);
            p.Text(Hint(),98,164,5.15f,paper,0,false);
            string prompt=Targeting?"Click tile   /   Esc back":Menu==Main?(Unit==null?"1 – 6    /    Enter":"1 – 4    /    Enter"):"Enter   /   Esc";
            if(Prompts!=PadType.None)prompt=accept+" select   /   "+back+" back";
            p.Text(Phase!=0?"":prompt,307,164,4.25f,grey,2);
            GuidePanel(p);
        }
    }
}