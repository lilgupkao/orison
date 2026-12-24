using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

sealed partial class World {
    sealed class Receipt {
        public string label;
        public int count;
        public double age;
    }
    readonly List<Receipt> receipts=new List<Receipt>();
    double reachTime;
    bool reachLeft;
    internal int PickupPose {get{return reachTime>0&&!Cutting?Math.Min(7,(int)((.44-reachTime)*8/.44)):-1;}}
    void ReachFor(Thing item){
        reachTime=.44;reachLeft=item==null?hero.Left:item.x<hero.x;
    }
    void Acquired(int id,Thing o=null,int amount=1){FloatGain(names[id],amount);ReachFor(o);}
    void FloatGain(string label,int amount){
        var prev=receipts.Find(t=>t.label==label&&t.age<.7);
        if(prev!=null){prev.count+=amount;prev.age=0;return;}
        if(receipts.Count>=6)receipts.RemoveAt(0);
        receipts.Add(new Receipt{label=label,count=amount});
    }
    void AdvancePickups(double dt){
        if(Panel==0&&Fight==null&&!Switching)reachTime=Math.Max(0,reachTime-dt);
        if(Panel!=0||Fight!=null||Switching)return;
        for(int i=receipts.Count-1;i>=0;i--){
            var item=receipts[i];item.age+=dt;
            if(item.age>=1.58)receipts.RemoveAt(i);
        }
    }
    void DrawGains(Battle.PenSet p,Canvas view,int zoom,int w,int h){
        if(receipts.Count==0)return;
        var at=view.ScreenPoint(hero.X,hero.Y-20,zoom,w,h);
        float rise=0;
        using(var font=new FontFamily("Segoe UI"))
        using(var format=(StringFormat)StringFormat.GenericTypographic.Clone()){
            format.Alignment=StringAlignment.Center;
            format.LineAlignment=StringAlignment.Center;
            var smooth=p.G.SmoothingMode;p.G.SmoothingMode=SmoothingMode.AntiAlias;
            for(int i=receipts.Count-1;i>=0;i--){
                var t=receipts[i];
                float alpha=(float)Math.Min(1,Math.Min(t.age/.09,(1.58-t.age)/.44));
                float y=at.Y-(float)(7+10*(1-Math.Exp(-t.age*1.8))+rise)*p.S;
                float x=at.X+4*p.S;
                string str="+"+t.count+" "+t.label;
                using(var path=new GraphicsPath()){
                    path.AddString(str,font,(int)FontStyle.Bold,4.7f*p.S,new PointF(x,Math.Max(y,6*p.S)),format);
                    using(var stroke=new Pen(Color.FromArgb((int)(218*alpha),23,21,27),Math.Max(1,.85f*p.S))){
                        stroke.LineJoin=LineJoin.Round;p.G.DrawPath(stroke,path);
                    }
                    using(var brush=new SolidBrush(Color.FromArgb((int)(255*alpha),Color.White)))p.G.FillPath(brush,path);
                }
                rise+=6.5f;
            }
            p.G.SmoothingMode=smooth;
        }
    }
}