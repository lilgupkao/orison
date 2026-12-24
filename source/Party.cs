using System;
using System.Collections.Generic;
using System.Drawing;

sealed class Companion {
    public Companion Duplicate(){return (Companion)MemberwiseClone();}
    public int Body,Drive,Tool,Hp,Cell=-1,Serial;
    public bool Active,Guard,Stunned;
    public int Used,CPU,Battery,Plating;
    public int Capacity {get{return Battery==1?2:1;}}
    public bool Spent {get{return Used>=Capacity;}set{Used=value?Capacity:0;}}
    public int Burn;
    public static readonly string[] Bodies={"Scout","Bulwark"};
    public static readonly string[] Drives={"Fotia legs","Treads","Lift fan"};
    public static readonly string[] Tools={"Vesper laser","Rook pike","Oriel pulse","Mender","Kiln torch","Impact ram","Bastion","Wire spider","Magnetar"};
    public static readonly string[] Calls={"Lux","Pip","Arc","Moss","Ash","Bolt","Fort","Silk","Flux"};
    public static readonly string[] Skills={"Solar flare","Pin down","Blackout","Reboot","Firestorm","Shockwave","Rampart","Spiderweb","Gravity well"};
    static readonly string[] patterns={"Laser","Ice line","Shock field","Water jet","Fire splash","Oil ram","Cover","Snare","Tractor"};
    static readonly string[] effects={"Fire + burn 2","Freeze + stun","Stun 1 turn","Heal 4, cleanse all","Burn 2","Push 2, stun 1 turn","Wall, 2 rounds","Five snares","Pull to centre"};
    public string Name {get{return Calls[Tool]+"-"+Serial.ToString("00");}}
    public int Signature {get{
        if(Body==1&&Drive==2||Tool==4&&Drive!=0||Tool==3&&Body==1)
            return new[]{31,30,31,29,32,30,30,30,31}[Tool];
        return 0;
    }}
    public string Trait {get{return Signature==29?"Reboot heals 6":Signature==30?"Plating +3 HP":Signature==31?"Amplifier +1 damage":Signature==32?"Scorch +1 burn":"";}}
    public int Max {get{return 4+3*Body+(Drive==1?2:0)+(Signature==30?3:0);}}
    static readonly int[] reach={4,2,1,3,2,1,2,3,3};
    public int Reach {get{return reach[Tool]+(1-Body);}}
    public bool PartyWide(bool special){return special&&Tool==3;}
    public int RangeFor(bool special){
        if(!special)return Reach;
        switch(Tool){
            case 2:case 4:return Reach+1;
            case 3:return 0; // Reboot ignores distance.
            case 5:return 1;
            default:return Reach;
        }
    }
    public string SpecialShape {
        get{
            switch(Tool){
                case 0:return "Cross";
                case 1:return "4 rays";
                case 2:return "Ring at "+RangeFor(true);
                case 3:return "Whole team";
                case 4:return "90° fan";
                case 6:return "3 across";case 7:return "X";case 8:return "Radius 2";default:return "8 adjacent";
            }
        }
    }
    // Both the workshop and combat use board offsets from the acting robot.
    public bool CanAim(int dx,int dy,bool special=false){
        int distance=Math.Max(Math.Abs(dx),Math.Abs(dy));
        int r=RangeFor(special);
        if(distance==0||distance>r)return false;
        if(special&&Tool==2)return distance==r;
        return Tool!=1||dx==0||dy==0||Math.Abs(dx)==Math.Abs(dy);
    }
    public bool HitsOffset(int dx,int dy,int aimX,int aimY,bool special=false){
        if(dx==0&&dy==0)return false;
        if(special){
            switch(Tool){
                case 6:return Math.Abs(aimX)>=Math.Abs(aimY)?dx==aimX&&Math.Abs(dy-aimY)<=1:dy==aimY&&Math.Abs(dx-aimX)<=1;
                case 7:return Math.Abs(dx-aimX)==Math.Abs(dy-aimY)&&Math.Abs(dx-aimX)<=1;
                case 8:return Math.Abs(dx-aimX)+Math.Abs(dy-aimY)<=2;
                case 0: // Solar flare can be centered between two enemies.
                    return Math.Abs(dx-aimX)+Math.Abs(dy-aimY)<=1;
                case 1: // One axis through the aim point plus its perpendicular.
                    return CanAim(dx,dy,true)&&(dx*aimX+dy*aimY==0||dx*aimY==dy*aimX);
                case 2:case 5:return CanAim(dx,dy,true);
                case 3:return false;
                case 4:
                    // Snap the fan to the closest of eight directions.
                    int x=Math.Abs(aimX),y=Math.Abs(aimY);
                    int u=x*2<y?0:Math.Sign(aimX),v=y*2<x?0:Math.Sign(aimY);
                    return CanAim(dx,dy,true)&&dx*u+dy*v>=Math.Abs(dx*v-dy*u);
            }
        }
        if(Tool==2)return CanAim(dx,dy);
        if(Tool==4)return Math.Abs(dx-aimX)<=1&&Math.Abs(dy-aimY)<=1;
        if(Tool!=1)return dx==aimX&&dy==aimY;
        return CanAim(dx,dy)&&Math.Sign(dx)==Math.Sign(aimX)&&Math.Sign(dy)==Math.Sign(aimY);
    }
    public int Steps {get{return (Drive==0?2:Drive==1?1:3)+(CPU==1||CPU==3?1:0);}}
    public int Damage {get{return new[]{2,3,1,1,1,2,0,0,2}[Tool]+(Signature==31?1:0);}}
    public string AttackInfo {get{return Tool==6?"Cover   /   2 rounds":Tool==7?"Trap   /   3 dmg, pushed 5":Tool==8?"Pull 1   /   "+Damage+" dmg":patterns[Tool]+"   /   "+Damage+" dmg"+(Tool==5?" + push 2":Tool==4?" + burn "+(Signature==32?2:1):"");}}
    public string SkillEffect {get{return Signature==29?"Heal 6, cleanse all":Signature==32?"Burn 3":effects[Tool];}}
    public string SkillInfo {get{return Skills[Tool]+"   /   "+SkillEffect;}}
    public int[] Cost(){
        return new[]{Body==0?14:17,17,Drive==0?18:Drive==1?14:15,
            new[]{19,20,21,16,19,20,21,20,19}[Tool],new[]{13,13,13,15,15,16,21,20,21}[Tool]};
    }
    public int WinsNeeded {get{return 6+(Tool>=6?Tool-4:0)+Body*2+(Drive==2?2:0)+(Tool==4||Tool==3?1:0)+(Signature!=0?4:0);}}
    public int[] Materials(){
        var list=new List<int>();
        int wire=5+(Tool>=6?Tool-3:0)+Body*3+(Drive==2?3:Drive)+(Tool==4||Tool==3?2:0);
        for(int i=0;i<wire;i++)list.Add(24);
        int mineral=new[]{25,28,25,26,27,27,28,25,28}[Tool];
        for(int i=0;i<2+Body+(Tool==2||Tool==4?2:0);i++)list.Add(mineral);
        if(Tool==8){list.Add(27);list.Add(27);}
        if(Signature!=0)list.Add(Signature);
        return list.ToArray();
    }
    public int[] FullCost(){var list=new List<int>(Cost());list.AddRange(Materials());return list.ToArray();}
    public void Draw(Canvas c,Dictionary<string,Sheet> art,int x,int y,int frame,bool flip){
        var sheet=art["pods"];
        c.Draw(sheet,x,y,frame,Drive,flip);
        c.Draw(sheet,x,y,frame,3+Body,flip);
        if(Tool<6)c.Draw(sheet,x,y,frame,5+Tool,flip);else c.Draw(art["rigs"],x,y,frame,Tool-6,flip);
    }
}
sealed partial class Battle {
    public readonly List<Companion> Party=new List<Companion>();
    public int[] Edge=new int[2];
    int currentBot=-1,aimCell,command;
    string botMessage;
    public Companion Unit {get{return currentBot>=0&&currentBot<Party.Count?Party[currentBot]:null;}}
    int Origin {get{return Unit==null?P:Unit.Cell;}}
    bool Ally(int cell){foreach(var b in Party)if(b.Hp>0&&b.Cell==cell)return true;return false;}
    public void Deploy(List<Companion> bots){
        foreach(var b in bots){
            if(!b.Active||b.Hp<=0||Party.Count==2)continue;
            b.Cell=-1;b.Guard=b.Stunned=b.Spent=false;b.Burn=0;
            foreach(int i in new[]{32,38,30,39,37,25,23,24,33,36,40,44,46,45}){
                if(!Blocked[i]&&!Occupied(i)){b.Cell=i;break;}
            }
            if(b.Cell>=0)Party.Add(b);
        }
        Plan();
    }
    int Threat(int origin){
        int dest=P;
        foreach(var b in Party)if(b.Hp>0&&Distance(origin,b.Cell)<Distance(origin,dest))dest=b.Cell;
        return dest;
    }
    void NextBot(){
        RefreshWarnings();
        if(Ended())return;
        while(++currentBot<Party.Count){
            var b=Unit;
            if(b.Hp==0)continue;
            b.Guard=false;
            int burn=b.Burn;
            if(b.Burn>0){b.Hp=Math.Max(0,b.Hp-b.Burn);b.Burn=0;}
            Moved=false;Menu=Main;Cursor=0;Timer=0;Target=-1;Hit=0;foreach(var e in Enemies)e.Hit=false;
            RouteMap();
            if(b.Stunned||burn>0){
                Phase=6;botMessage=b.Name+(burn>0?"   /   Burn   −"+burn+" HP":"")+(b.Stunned?"   /   Stunned":"");return;
            }
            Phase=0;return;
        }
        EnemyTurn();
    }
    readonly List<int> botRoute=new List<int>();
    readonly int[] pathFrom=new int[49];
    void RouteMap(){
        for(int i=0;i<49;i++)pathFrom[i]=-1;
        var open=new Queue<int>();var dist=new int[49];
        open.Enqueue(Origin);
        while(open.Count>0){
            int i=open.Dequeue();
            if(dist[i]>=Unit.Steps)continue;
            for(int j=0;j<49;j++){
                if(Distance(i,j)!=1||pathFrom[j]!=-1||Blocked[j]||j==P||Occupied(j))continue;
                pathFrom[j]=i;dist[j]=dist[i]+1;open.Enqueue(j);
            }
        }
    }
    bool BotReach(int i,bool special){
        if(i<0||i>=49||Blocked[i])return false;
        if((Unit.Tool==6||Unit.Tool==7)&&!Buildable(i))return false;
        if(Unit.Tool!=6&&Unit.Tool!=7&&!Direct(Origin,i))return false;
        return Unit.CanAim(i%7-Origin%7,i/7-Origin/7,special)||Ground[Origin]==Hill&&(Unit.Tool==0||Unit.Tool==3)&&!special&&Distance(i,Origin)==Unit.Reach+1;
    }
    bool BotHit(int i,int aim,bool special){
        if((Unit.Tool==6||Unit.Tool==7)&&!Buildable(i))return false;
        if(!special&&Unit.Tool==0&&Ground[aim]==Mirror&&i!=aim&&Distance(aim,i)<=3&&(i%7==aim%7||i/7==aim/7)&&ClearShot(aim,i))return true;
        if(Unit.Tool!=6&&Unit.Tool!=7&&!Direct(Origin,i))return false;
        return Unit.HitsOffset(i%7-Origin%7,i/7-Origin/7,aim%7-Origin%7,aim/7-Origin/7,special);
    }
    bool Blast(int i){return BotHit(i,Target,command==3);}
    int HitCount(int aim,bool special){
        int count=0;
        foreach(var e in Enemies)if(e.Hp>0&&Touches(e,k=>BotHit(k,aim,special)))count++;
        return count;
    }
    bool BotTarget(int i,bool special){
        return BotReach(i,special);
    }
    int FirstTile(bool special){
        // Start on the nearest legal tile, clockwise from the forward lane.
        for(int r=1;r<=6;r++){
            for(int d=0;d<8;d++){
                int i=Cell(Origin%7+r*aimDx[d],Origin/7+r*aimDy[d]);
                if(BotTarget(i,special))return i;
            }
            for(int i=0;i<49;i++)if(Distance(Origin,i)==r&&BotTarget(i,special))return i;
        }
        return -1;
    }
    static readonly int[] aimDx={0,1,1,1,0,-1,-1,-1},aimDy={-1,-1,0,1,1,1,0,-1};
    bool CanCommand(int i){
        if(i==0)return !Moved&&Array.Exists(pathFrom,j=>j>=0);
        if(i==2)return true;
        if(i==3&&Unit.Spent)return false;
        if(Unit.PartyWide(i==3))return true;
        return FirstTile(i==3)>=0;
    }
    string BotHint(){
        if(Menu==Aim&&(Unit.Tool==6||Unit.Tool==7))return Unit.Tool==6?"Place cover   /   Blocks shots for 2 rounds":"Lay snares   /   3 damage on entry";
        if(Menu==Aim&&HitCount(Target,command==3)==0&&!CanReact(Target,command==3))return "Empty shot   /   Uses this turn";
        if(Menu==Walk)return MoveHint("Choose a tile   /   "+Unit.Steps+" steps");
        if(Cursor==0)return Moved?"Already moved":"Move up to "+Unit.Steps+" tiles, then act";
        if(Cursor==2)return "Block damage and effects this round";
        if(Cursor==3&&Unit.Spent)return "Special already used this fight";
        if(Cursor==3){
            if(Unit.PartyWide(true))return Unit.SkillInfo;
            string shape=Unit.SpecialShape;
            if(!CanCommand(3))return shape+"   /   No target";
            int hits=Menu==Aim?HitCount(Target,true):0;
            string count=hits==0?"":"   ·   "+hits+(hits==1?" target":" targets");
            return shape+"   /   "+Unit.SkillEffect+count+"   ×"+(Unit.Capacity-Unit.Used);
        }
        if(!CanCommand(Cursor))return "Out of range   /   "+Unit.Reach+" tiles";
        return Unit.AttackInfo+"   ·   R"+(Unit.Reach+(Ground[Origin]==Hill&&(Unit.Tool==0||Unit.Tool==3)?1:0));
    }
    void BotChoose(int i){
        var b=Unit;
        if(Menu==Walk){
            if(!Step(i))return;
            botRoute.Clear();
            for(int k=i;k!=b.Cell;k=pathFrom[k])botRoute.Insert(0,k);
            botRoute.Insert(0,b.Cell);b.Cell=i;Moved=true;command=0;
        }else if(Menu==Aim){
            if(!BotTarget(i,command==3))return;
            Target=aimCell=i;
        }else{
            if(i<0||i>=4)return;
            Cursor=i;
            if(!CanCommand(i))return;
            command=i;
            if(i==0){Menu=Walk;Target=b.Cell;return;}
            if(i==1||i==3&&!b.PartyWide(true)){
                part=0;Menu=Aim;Target=FirstTile(i==3);return;
            }
            aimCell=b.Cell;
        }
        if(command==3)b.Used++;
        botMessage=b.Name+"   /   "+(command==0?"Moving":command==2?"Guard":command==3?Companion.Skills[b.Tool]:Companion.Tools[b.Tool]);
        Phase=5;Timer=0;Menu=Main;Sound.Play(command==2?"guard":"open");
    }
    void ResolveBot(){
        var b=Unit;
        if(command==2){b.Guard=true;return;}
        if(b.PartyWide(command==3)){
            int heal=b.Signature==29?6:4;Hp=Math.Min(12,Hp+heal);playerBurn=0;playerStun=false;
            foreach(var u in Party)if(u.Hp>0){u.Hp=Math.Min(u.Max,u.Hp+heal);u.Stunned=false;u.Burn=0;}
            if(!preview)Sound.Play("pickup");return;
        }
        Hit=b.Damage;bool special=command==3;
        if(b.Tool==6||b.Tool==7){Construct(b.Tool==6);return;}
        int fire=b.Tool==4?(special?2:1)+(b.Signature==32?1:0):special&&b.Tool==0?2:0;
        bool stun=special&&(b.Tool==1||b.Tool==2||b.Tool==5);
        foreach(var e in Enemies){
            e.Hit=e.Hp>0&&Touches(e,Blast);
            if(!e.Hit)continue;
            if(Reflects(e,special)){
                b.Hp=Math.Max(0,b.Hp-Hit);reaction="Reflected   /   Flank the shield";e.Hit=false;continue;
            }
            Impact(e,Hit+Shatter(e,b.Tool==5));e.Burn=Math.Max(e.Burn,fire);e.Stun|=stun;
            if(e.Hp>0&&b.Tool==8&&!Fixed(e))Pull(e,special?aimCell:b.Cell);
            if(e.Hp>0&&b.Tool==5&&!Fixed(e))e.Cell=Push(e.Cell,b.Cell,e);
        }
        React(ModuleElement(special),Blast);
        botMessage+="   /   −"+Hit+" HP"+(stun?"   ·   Stun":fire>0?"   ·   Burn "+fire:b.Tool==5?"   ·   Push":"");
        if(!preview)Sound.Play("strike");
    }
    void BotPosition(Companion b,out int x,out int y){
        x=X(b.Cell);y=Y(b.Cell);
        if(Phase==2)Slide(b.Cell,ref x,ref y);
        if(Phase!=5||command!=0||Unit!=b||botRoute.Count<2)return;
        double t=Math.Min(1,Timer/MoveDuration);
        double pos=t*t*(3-2*t)*(botRoute.Count-1);
        int k=(int)pos;
        if(k>=botRoute.Count-1)return;
        int u=botRoute[k],v=botRoute[k+1];
        x=X(u)+(int)Math.Round((X(v)-X(u))*(pos-k));
        y=Y(u)+(int)Math.Round((Y(v)-Y(u))*(pos-k));
    }
    double MoveDuration {get{return .16+.13*(botRoute.Count-1);}}
    void BotEffects(Canvas c,Dictionary<string,Sheet> art){
        if(Phase!=5||command==0)return;
        var b=Unit;
        if(command==2||b.PartyWide(command==3)){
            c.Draw(art["impact"],X(b.Cell),Y(b.Cell)-8,Math.Min(5,(int)(Timer*9)),command==2?3:2);return;
        }
        if(command==3&&b.Tool!=0){
            // Travel out from the caster along the actual rays, ring or fan.
            for(int i=0;i<49;i++){
                if(Blocked[i]||!Blast(i))continue;
                double t=Timer/.32*b.RangeFor(true)-Distance(b.Cell,i)+1;
                if(t<0||t>=1.6)continue;
                c.Draw(art["spark"],X(i),Y(i)-3,(int)(t*2.45),b.Tool==4?1:0);
            }
        }else{
            double progress=Timer/.32;
            for(int k=0;k<12;k++){
                double t=progress-k*.03;
                if(t<0||t>1)continue;
                c.Draw(art["spark"],(int)(X(b.Cell)*(1-t)+X(aimCell)*t),(int)(Y(b.Cell)*(1-t)+Y(aimCell)*t)-9,k%4,b.Tool==0?0:1);
            }
        }
        if(Timer<.32)return;
        if(command==3&&b.Tool==0&&Timer<.56){
            for(int i=0;i<49;i++)if(!Blocked[i]&&Blast(i))
                c.Draw(art["spark"],X(i),Y(i)-4,(int)((Timer-.32)*16),1);
        }
        int f=Math.Min(5,(int)((Timer-.32)*16));
        foreach(var e in Enemies)if(e.Hit)c.Draw(art["impact"],e.DrawX,e.DrawY-9,f,4);
    }
}