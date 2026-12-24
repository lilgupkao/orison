using System;

sealed partial class Battle {
    static int ConvoyRow(string kind){
        switch(kind){
            case "carrier":return 0;
            case "hunter":return 1;
            case "reflector":return 2;
            case "leech":return 3;
            case "jammer":return 4;
            default:return -1;
        }
    }
    // Attack timing follows the deployed weapon frames, with marks kept inside
    // the existing intent footprint. Effects never select targets or apply damage.
    void ConvoyStrike(Canvas c,Sheet fx,int row){
        if(Timer<.30||Timer>.76)return;
        int dir=Acting.DrawX<X(Acting.VisualTarget)&&row!=2?1:-1;
        int ax=Acting.DrawX+dir*(row==0?11:row==1?13:row==3?16:0);
        int ay=Acting.DrawY-(row==0?30:row==1?15:row==3?6:10);
        double t=(Timer-.30)/.32;
        foreach(int tile in Acting.Danger){
            int tx=X(tile),ty=Y(tile)-4;
            if(row==4){
                if(t>.28)c.Draw(fx,tx,ty,(int)(t*5)%4,row,false,(int)(180*Math.Max(0,1.5-t)));
                continue;
            }
            int total=row==0?4:row==1?9:row==2?5:6;
            for(int j=0;j<total;j++){
                double v=t*(row==1?1.8:1)-j*(row==1?.025:.055);
                if(v<0||v>1)continue;
                if(row==3)v=1-v;
                double bow=(row==0?8:row==3?6:0)*4*v*(1-v);
                int x=ax+(int)Math.Round((tx-ax)*v);
                int y=ay+(int)Math.Round((ty-ay)*v-bow);
                c.Draw(fx,x,y,j%4,row,false,245-j*21);
            }
        }
    }
}
