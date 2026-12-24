using System;
using System.Collections.Generic;

sealed partial class World {
    sealed class Plume {public int x,y,zone;public double age;}
    readonly Queue<Plume> steps=new Queue<Plume>();
    double nextPrint;
    void KickDust(){
        if(Zone==0||Indoors!=null||clock<nextPrint)return;
        nextPrint=clock+.115;
        steps.Enqueue(new Plume{x=hero.X,y=hero.Y,zone=Zone,age=clock});
    }
    void Sky(Canvas g){
        while(steps.Count>0&&clock-steps.Peek().age>.56)steps.Dequeue();
        if(Indoors!=null)return;
        bool cave=Zone==2;
        int w=g.W,h=g.H;
        var veil=Art["weather"];var sand=Art["grains"];
        if(Fight==null)foreach(var p in steps)if(p.zone==Zone){
            int f=(int)((clock-p.age)*14);
            g.Draw(sand,p.x+f,p.y,f,cave?1:0,false,185);
        }
        double air=.68+.25*Math.Sin(clock*.63)+.14*Math.Cos(clock*1.4);
        if(!cave&&Fight==null){
            foreach(Thing o in visible)if(o.Prop==9||o.Art.Name=="trees"||o.Prop==0||o.Prop==1){
                for(int j=0;j<3;j++){
                    double t=(clock*.19+j*.333+o.Phase*.071)%1;
                    double sway=Math.Sin(8*t+j+o.Phase);
                    int x=o.X+(int)(t*78+9*sway)-37;
                    int y=o.Y+(int)((t-1)*63+4*Math.Cos(14*t+j));
                    int f=(int)(t*14+o.Phase+j)%8;
                    g.Draw(Art["leaves"],x,y,f,0,false,(int)(185*Math.Sin(Math.PI*t)));
                }
            }
        }
        int layerCount=1+w*h/12400;
        for(int n=0;n<layerCount;n++){
            double life=clock*(cave?.049:.13)+n*.783;
            double pos=life-Math.Floor(life);
            int x=g.X-124+(int)(pos*(w+248));
            int y=g.Y+(n*137+45+(int)(Math.Sin(life*5+n)*22))%h;
            int power=(int)((Fight==null?1:.26)*air*(cave?35:132)*Math.Sin(pos*Math.PI));
            g.Draw(veil,x,y,n%4,cave?1:0,false,power);
        }
        for(int i=0;i<w*h/1300;i++){
            int speed=cave?7+i%5:34+i%37;
            int x=g.X+(int)(i*79+clock*speed+8*Math.Sin(clock+i))%(w+12)-6;
            int y=g.Y+(int)(600+i*103+clock*(cave?1:5)+Math.Sin(clock*2.5+i)*5)%(h+20)-10;
            int alpha=(int)(air*(110+Math.Sin(clock*2+i)*78));
            g.Draw(sand,x,y,(i+(int)(clock*5))%8,cave?3:2,false,Fight==null?alpha:alpha/3);
        }
    }
    // A building's front vertex and its two edge lengths in projected pixels.
    // The same footprint controls the collision and the depth change at its facade.
    sealed class Footprint {
        public readonly int x,y,a,d;
        public Footprint(int x,int y,int a,int d){this.x=x;this.y=y;this.a=a;this.d=d;}
        public double Front(double dx){return y-Math.Abs(dx-x)*.5;}
        public bool Contains(double dx,double dy){
            double u=y-dy-(dx-x)*.5,v=y-dy+(dx-x)*.5;
            return u>=-4&&u<a+4&&v>=-4&&v<d+4;
        }
    }
    static readonly Footprint[] foundations={
        new Footprint(8,11,54,38),new Footprint(3,10,42,36),new Footprint(8,11,54,38),
        new Footprint(8,11,52,34),new Footprint(-9,5,24,49),new Footprint(9,10,36,22),
        new Footprint(0,14,51,48),new Footprint(23,14,84,42),new Footprint(0,8,33,33)
    };
    int FrontEdge(Thing o){
        if(o.Prop<0||o.Prop>=foundations.Length)return o.Y;
        return o.Y+(int)Math.Ceiling(foundations[o.Prop].Front(hero.x-o.x));
    }
    void Dress(Thing o,int variant){
        if(variant<foundations.Length&&!solid.Contains(o))solid.Add(o);
        o.Prop=variant;
        if(variant==14||variant==6||variant==7||variant==8)tall.Add(new System.Drawing.Point(o.X,o.Y));
    }
    void DressLandscape(){
        Add("expedition/outcrops",80,56,1,8,40,44);
        Add("expedition/deposits",44,32,4,11,22,23);
        Add("expedition/leaves",8,8,8,1,3,4);
        Add("expedition/flags",448,224,1,1,224,112);
        Add("expedition/pavers",448,224,1,2,224,112);
        Add("expedition/cast",196,96,1,3,88,32);
        Add("expedition/signal",12,8,4,3,6,4);
        Add("expedition/divide",192,196,1,18,96,166);
        Add("expedition/weather",256,96,4,9,128,48);
        Add("expedition/grains",32,20,8,4,16,14);
        var dice=new Random(725);
        foreach(var o in scenery){
            string key=o.Art.Name;bool cave=o.X>=10000;
            if(key=="market")Dress(o,o.Row);
            if(key=="station")Dress(o,o.Row<2?4:o.Row<4?5:17);
            if(key=="tower")Dress(o,new[]{14,6,7,6,16,8,7}[o.Row]);
            if(key=="scrap")Dress(o,cave?new[]{13,12,16,15,15}[o.Row]:new[]{13,12,10,11,9}[o.Row]);
        }
        for(int z=1;z<3;z++){
            int x=5000*z+355;
            scenery.RemoveAll(o=>o.Art.Name=="scrap"&&Math.Abs(o.X-x)<285&&o.Y<436);
            if(z==1){
                Place("trees",x-227,392,4);Place("trees",x+183,185,4);
                Place("trees",x+107,415,2);
                for(int j=0;j<78;j++){
                    int u=x+dice.Next(-232,222),v=dice.Next(140,408);
                    if(!OnMesa(u,v)||Math.Abs(x-u)<111&&v<344||v>332&&Math.Abs(x-u)<88)continue;
                    Place("sedge",u,v,dice.Next(6));
                }
            }
            foreach(int[] a in new[]{new[]{-232,12,9,15},new[]{-172,117,11,15},new[]{183,117,11,16},new[]{163,12,12,16},new[]{-7,-43,13,13},new[]{172,-48,10,16},new[]{-139,-5,12,16},new[]{235,93,11,15}}){
                int u=x+a[0],v=261+a[1];
                if(!OnMesa(u,v))continue;
                Dress(Place("scrap",u,v,0),a[z+1]);
            }
            for(int j=0;j<350;j++){
                int u=z*5000+dice.Next(60,Width-60),v=dice.Next(65,Height-70);
                if(Math.Abs(u-z*5000-355)<290&&v<445||!OnMesa(u,v)||OnMesa(u+24,v+36)||missions.Exists(g=>Math.Abs(g.x-u)<135&&Math.Abs(g.y-v)<92))continue;
                int id=z==1?(j%3==0?15:dice.Next(9,12)):15;
                Dress(Place("scrap",u,v,0),id);
            }
        }
    }
    int VeinRow(Thing o){
        if(Zone==1)return o.Row;
        if(o.Row==4&&(o.X/10+o.Y)%2==1)return 10;
        return o.Row+5;
    }
    void DrawBase(Canvas g,Thing o){
        if(Zone==2&&Fight==null&&(o.Art.Name=="turbine"||o.Art.Name=="works"&&o.Row>=6))
            g.Draw(Art["trays"],o.X,o.Y,0,0,false,198);
        if(o.Art.Name=="refuge"){g.Draw(Art["weather"],o.X,o.Y,1,2,false,205);return;}
        if(o.Art.Name=="works"||o.Art.Name=="grove"||o.Art.Name=="turbine"){
            g.Draw(Art["weather"],o.X,o.Y,o.Phase%4,o.Art.Name=="grove"?4:2,false,166);return;
        }
        int id=o.Prop;if(id<0)return;
        int row=id==4||id==15||id==16?3:id==11||id==12||id==13||id==17?4:2;
        if(Zone==1&&(id<4||id==6||id==7||id==9||id==14))g.Draw(Art["cast"],o.X,o.Y,0,o.Phase%3);
        g.Draw(Art["weather"],o.X,o.Y,o.Phase%4,row,false,Zone==2?125:150);
    }
    bool CoversTravelerProp(Thing o){
        if(o.Prop==15){
            var sheet=Art["outcrops"];int row=Math.Abs(o.X/7+o.Y/11)%4+(Zone==1?4:0);
            int u=hero.X-o.X+40,v=hero.Y-o.Y+44;
            for(int j=v-18;j<v;j++)if(u>=0&&u<80&&j>=0&&j<56&&sheet.Pixels[(row*56+j)*80+u]<0)return true;
            return false;
        }
        int x=hero.X-o.X+96,y=hero.Y-o.Y+166;
        for(int j=y-18;j<y-1;j++)if(j>=0&&j<196&&x>=0&&x<192&&Art["divide"].Pixels[(o.Prop*196+j)*192+x]<0)return true;
        return false;
    }
    void DrawPiece(Canvas g,Thing o){
        int id=o.Prop,dx=o.X,dy=o.Y;
        double rise=clock-o.LastDraw;o.LastDraw=clock;
        int target=Fight!=null?42:hero.Y<=FrontEdge(o)+4&&hero.Y>=dy-166&&Math.Abs(hero.X-dx)<96&&CoversTravelerProp(o)?76:256;
        o.Fade+=Math.Max(-rise*1200,Math.Min(rise*1200,target-o.Fade));
        int alpha=(int)o.Fade;
        if(id==15){
            int type=Math.Abs(dx/7+dy/11)%4+(Zone==1?4:0);
            g.Draw(Art["outcrops"],dx,dy,0,type,false,alpha);
            return;
        }
        g.Draw(Art["divide"],dx,dy,0,id,false,alpha);
        int frame=(int)(clock*4+o.Phase)%4;
        if(id==17){
            var tint=o.Row==6?1:o.Row==5?2:0;
            g.Draw(Art["signal"],dx,dy-16,frame,tint,false,alpha);
        }
        if(id==7&&Fight==null){
            for(int j=0;j<2;j++){
                int x=dx+(j==0?-35:1),y=dy-(j==0?44:14);
                g.Draw(Art["halo"],x,y-4,0,0,false,alpha*2/3);
                g.Draw(Art["flame"],x,y,(frame+j)%4,0,false,alpha);
            }
            for(int i=0;i<8;i++){
                double age=(clock*15+i*9)%66;
                g.Draw(Art["grains"],dx-51+i*4+(int)(4*Math.Sin(age*.1)),dy-(int)age,i,2,false,alpha*3/4);
            }
        }
    }
}