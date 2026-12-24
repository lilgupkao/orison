using System;
using System.Drawing;
using System.Drawing.Drawing2D;

sealed partial class World {
    public const int BuildShift=35;
    const float DiagramX=277,NormalY=74,SpecialY=129,HalfSpan=29;
    static readonly Color GridEmpty=Color.FromArgb(52,55,55);
    static readonly Color GridRange=Color.FromArgb(123,134,138);
    static readonly Color GridHit=Color.FromArgb(255,250,229);
    static readonly Color GridAid=Color.FromArgb(156,230,214);
    static readonly Color GridBot=Color.FromArgb(247,180,80);
    static readonly Color GridText=Color.FromArgb(201,204,199);
    Point sample;
    static readonly Point[] aimDirections={
        new Point(0,-1),new Point(1,-1),new Point(1,0),new Point(1,1),
        new Point(0,1),new Point(-1,1),new Point(-1,0),new Point(-1,-1)};
    internal Point AimFor(Companion bot,bool special=false){
        if(bot.CanAim(sample.X,sample.Y,special))return sample;
        int r=bot.RangeFor(special);
        if(sample.IsEmpty)return new Point(0,-r);
        double scale=(double)r/Math.Max(Math.Abs(sample.X),Math.Abs(sample.Y));
        return new Point((int)Math.Round(sample.X*scale),(int)Math.Round(sample.Y*scale));
    }
    void RotatePattern(){
        var bot=Blueprint(recipe);
        Point aim=AimFor(bot);
        int n=Array.IndexOf(aimDirections,new Point(Math.Sign(aim.X),Math.Sign(aim.Y)));
        var next=aimDirections[(n+1)%8];
        sample=new Point(next.X*bot.Reach,next.Y*bot.Reach);
        locked=true;
    }
    static int Extent(Companion bot,bool special){
        if(bot.PartyWide(special))return 3;
        int extra=bot.Tool==8&&special?2:bot.Tool>=6&&special?1:bot.Tool==5?2:(special?bot.Tool==0:bot.Tool==4)?1:0;
        return Math.Max(2,bot.RangeFor(special)+extra);
    }
    void PointPattern(double x,double y){
        var bot=custom?draft:Blueprint(recipe);
        if(bot==null||carry>=0)return;
        bool special=y>101;
        if(bot.PartyWide(special))return;
        double step=HalfSpan/(2*Extent(bot,special)+1);
        double u=(x-DiagramX)/step,v=2*(y-(special?SpecialY:NormalY))/step;
        int dx=(int)Math.Round((v+u)/2),dy=(int)Math.Round((v-u)/2);
        if(bot.CanAim(dx,dy,special))sample=new Point(dx,dy);
    }
    static void Diamond(Battle.PenSet p,float x,float y,float r,Color color){
        float s=p.S;
        using(var brush=new SolidBrush(color))
            p.G.FillPolygon(brush,new[]{new PointF((x-r)*s,y*s),new PointF(x*s,(y-r*.5f)*s),
                new PointF((x+r)*s,y*s),new PointF(x*s,(y+r*.5f)*s)});
    }
    static void PatternLegend(Battle.PenSet p){
        Diamond(p,108,24,3.3f,GridBot);p.Text("Unit",114,24,4.2f,GridText);
        Diamond(p,132,24,3.3f,GridRange);p.Text("Range",138,24,4.2f,GridText);
        Diamond(p,162,24,3.3f,GridHit);p.Text("Hit",168,24,4.2f,GridText);
        Diamond(p,183,24,3.3f,GridAid);p.Text("Heal",189,24,4.2f,GridText);
    }
    void DrawPatterns(Battle.PenSet p,Companion bot){
        var line=Color.FromArgb(75,78,75);
        p.Box(241,53,.35f,103,line);
        if(bot==null){p.Text("No pattern",DiagramX,103,4.8f,GridText,1);return;}
        var state=p.G.Save();
        p.G.SmoothingMode=SmoothingMode.AntiAlias;
        DrawPattern(p,bot,false);
        p.Box(248,101,57,.3f,line);
        DrawPattern(p,bot,true);
        p.G.Restore(state);
        if(!custom){
            string key=Input==PadType.Sony?"□":Input==PadType.Usb?"3":"X";
            p.Text(Input==PadType.None?"Hover or X to aim":key+"   Rotate aim",DiagramX,158,3.9f,GridText,1);
        }
    }
    void DrawPattern(Battle.PenSet p,Companion bot,bool special){
        bool heal=bot.PartyWide(special);
        float cy=special?SpecialY:NormalY;
        int r=Extent(bot,special);
        float step=HalfSpan/(2*r+1);
        var aim=AimFor(bot,special);
        string heading=(special?"SPECIAL":"NORMAL")+"   /   "+(heal?"Team":special&&bot.Tool==2?bot.SpecialShape:"Range "+bot.RangeFor(special));
        p.Text(heading,DiagramX,cy-20,4.45f,GridHit,1);
        for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){
            float x=DiagramX+(dx-dy)*step,y=cy+(dx+dy)*step*.5f;
            bool center=dx==0&&dy==0;
            var color=GridEmpty;
            if(heal){
                // Example party positions. Reboot affects every live ally.
                if(center||dx==-2&&dy==1||dx==2&&dy==-2)color=GridAid;
            }else{
                if(bot.CanAim(dx,dy,special))color=GridRange;
                if(bot.HitsOffset(dx,dy,aim.X,aim.Y,special))color=GridHit;
            }
            Diamond(p,x,y,step*.91f,center&&!heal?GridBot:color);
            if(color==GridAid){
                float w=step*.19f;
                p.Box(x-w*1.55f,y-w/2,w*3.1f,w,Color.FromArgb(23,46,43));
                p.Box(x-w/2,y-w*1.55f,w,w*3.1f,Color.FromArgb(23,46,43));
            }
            if(!heal&&bot.Tool==5){
                for(int n=1;n<=2;n++)if(special?Math.Max(Math.Abs(dx),Math.Abs(dy))==n+1&&(dx==0||dy==0||Math.Abs(dx)==Math.Abs(dy)):
                    dx==aim.X+n*Math.Sign(aim.X)&&dy==aim.Y+n*Math.Sign(aim.Y))
                    Diamond(p,x,y,step*.42f,GridHit);
            }
        }
        // Keep the origin visible even when every tile around it takes damage.
        if(!heal){
            Diamond(p,DiagramX,cy,step*1.08f,Color.FromArgb(28,26,21));
            Diamond(p,DiagramX,cy,step*.83f,GridBot);
        }
        int around=4*bot.Reach*(bot.Reach+1);
        string caption;
        if(heal)caption="Heal all allies   ·   Cleanse";
        else if(special){
            string area=bot.Tool==2?(8*bot.RangeFor(true))+" tiles":bot.SpecialShape;
            caption=bot.Tool==5?"8 tiles   ·   Push 2 + stun":area+"   ·   "+bot.SkillEffect;
        }else caption=bot.Tool==1?"8 ways   ·   "+bot.Reach+" in line":
            bot.Tool==2?around+" surrounding tiles":
            bot.Tool==6?"1 tile   ·   Cover":bot.Tool==7?"1 tile   ·   Trap":bot.Tool==8?"1 target   ·   Pull 1":bot.Tool==4?"3 × 3 at target":bot.Tool==5?"1 target   ·   Push 2":"1 target   ·   Any direction";
        p.Text(caption,DiagramX,cy+20,4.15f,GridText,1);
    }
}