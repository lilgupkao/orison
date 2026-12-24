using System;
sealed partial class Canvas {
    // Colour only the stone below the actors. Pools run in the axes of the floor.
    int[] amber,cyan;
    // Scoped to exploration scenery. HUD, actors and all combat passes keep their palette.
    internal bool Foundry;
    static int Graphite(int p){
        int r=p>>16&255,g=p>>8&255,b=p&255;
        int l=(r*5+g*9+b*2)>>4;
        int steel=Math.Min(4,l>>4);
        int a=l-steel,c=l,d=l+steel;
        if(r>g+27&&r>b+20){
            int heat=(r-g)*(r>190?6:3)/8;
            a=l+heat;c=l+heat/6;d=l-heat/2;
        }else if(g>135&&g>r+20){
            c+=3;d=l+7;
        }
        return (p&unchecked((int)0xff000000))|(Math.Min(255,a)<<16)|(Math.Min(255,c)<<8)|Math.Max(0,Math.Min(255,d));
    }
    public void StartFoundry(){
        Foundry=true;
        var frame=back.Pixels;
        for(int i=0;i<frame.Length;i++)frame[i]=Graphite(frame[i]);
    }
    static int TentColor(int p,int x,int y){
        // Keep the lamp and campfire. The door catches firelight, the roof faces the cavern.
        int r=(p>>16)&255,g=(p>>8)&255,b=p&255;
        if(r>=225&&g>=144&&x<48&&y>28)return p;
        int v=(r+g+b)/3;
        int color=slate[Math.Min(8,v/29)];
        int d=(x-24)*(x-24)+(y-58)*(y-58);
        if(d<1024){
            int f=(1024-d)*3/16;
            int lit=kiln[Math.Min(10,1+v/22)];
            color=((((color&0xff00ff)*(256-f)+(lit&0xff00ff)*f)>>8)&0xff00ff)|
                ((((color&0xff00)*(256-f)+(lit&0xff00)*f)>>8)&0xff00);
        }
        return (p&unchecked((int)0xff000000))|color;
    }
    public void ClearLight(){
        if(amber==null){amber=new int[W*H];cyan=new int[W*H];}
        else{Array.Clear(amber,0,amber.Length);Array.Clear(cyan,0,cyan.Length);}
    }
    public void Lamp(int x,int y,int rx,int ry,int amount,bool warm){
        int[] map=warm?amber:cyan;
        x-=X;y-=Y;
        int left=Math.Max(0,x-rx-ry),right=Math.Min(W,x+rx+ry);
        for(int j=Math.Max(0,y-rx-ry);j<Math.Min(H,y+rx+ry);j++){
            int v=2*(j-y);
            for(int i=left,k=j*W+left;i<right;i++,k++){
                int u=i-x,depth=Math.Abs(v-u)*64/rx,side=Math.Abs(u+v)*64/ry;
                int fall=128-(int)Math.Sqrt(depth*depth+side*side);
                if(fall>0)map[k]=Math.Max(map[k],fall*amount*(256-fall)/16384);
            }
        }
    }
    static readonly int[] slate={0x100f23,0x16142d,0x1c1b36,0x222340,0x292d4e,0x2d3857,0x304762,0x32556b,0x37667b,0x407689,0x56938c,0x7cb3a4};
    static readonly int[] kiln={0x18122e,0x241631,0x391c3a,0x522141,0x722841,0x973447,0xbc4447,0xe36348,0xf59353,0xffbe70,0xffdc85,0xffefaa};
    public void LightFloor(Sheet cliff){
        int[] pixels=back.Pixels;
        for(int k=0;k<pixels.Length;k++){
            int orig=pixels[k],r=orig>>16&255,g=orig>>8&255,b=orig&255;
            int n=(r+2*g+b)/4;
            int hot=amber[k],cold=cyan[k];
            int at=(Y+k/W)*World.Width+X-10000+k%W;
            if((cliff.Pixels[at]&255)==0||orig==unchecked((int)0xff819085))continue;
            n+=28;
            if(r>g+46)hot=Math.Max(hot,r-45);
            bool fire=hot>=21;
            int shade=slate[Math.Max(0,Math.Min(11,(n+cold-32)/27))];
            if(fire){
                int lit=kiln[Math.Max(0,Math.Min(11,(n*3/4+hot-46)/24))];
                int f=Math.Min(256,(hot-20)*4);
                shade=((((shade&0xff00ff)*(256-f)+(lit&0xff00ff)*f)>>8)&0xff00ff)|
                    ((((shade&0xff00)*(256-f)+(lit&0xff00)*f)>>8)&0xff00);
            }
            pixels[k]=unchecked((int)0xff000000)|shade;
        }
    }
}
sealed partial class World {
    void Underlight(Canvas g){
        if(Zone!=2)return;
        g.ClearLight();
        if(Fight==null)g.Lamp(hero.X,hero.Y-5,106,94,63,false);
        else g.Lamp(encounter.x,encounter.y,155,147,84,false);
        foreach(Thing obj in visible){
            int x=obj.X,y=obj.Y,t=obj.Prop;
            int flicker=(int)(4*Math.Sin(clock*4+obj.Phase));
            if(obj.Art.Name=="turbine")g.Lamp(x,y+10,106,73,142+flicker,false);
            if(obj.Art.Name=="refuge"&&Fight==null)g.Lamp(x-26,y+22,37,27,118+flicker,true);
            if(obj.Art.Name=="checkpoint")g.Lamp(x,y,39,39,157+flicker,true);
            if(obj.Art.Name=="works")g.Lamp(x,y+8,68,47,112+flicker,obj.Row==4);
            if(t==7)g.Lamp(x-35,y+1,77,46,179+flicker,true);
            if(t==13)g.Lamp(x-14,y+3,33,31,119+flicker,true);
            if(t==8||t==15||t==3||t==16)g.Lamp(x-(t==3?24:0),y+2,53,44,102,false);
            if(t==17)g.Lamp(x,y,16,16,123,obj.Row==6);
            if(obj.Art.Name=="camp")g.Lamp(x-24,y+5,44,36,174+flicker,true);
            if(obj.Art.Name=="mine")g.Lamp(x,y-4,19,14,81,false);
        }
        g.LightFloor(Art["conduitWalk"]);
    }
}