using System;
using System.Collections.Generic;
using System.Windows.Forms;

sealed partial class Battle {
    public const int CX=580,CY=532;
    public static int X(int i){return CX+(i%7-i/7)*16;}
    public static int Y(int i){return CY+(i%7+i/7-6)*8;}
    public static int Cell(int x,int y){return x>=0&&x<7&&y>=0&&y<7?7*y+x:-1;}
    public const int Nest=17,Start=31;
    public const double AlertScale=1.2;
    public static int Radius(string kind){return kind=="archer"?6:3;}
    public static bool InRange(double x,double y,string kind){
        double a=x-X(Nest),b=2*(y-Y(Nest)),r=Radius(kind)*AlertScale;
        return a*a+b*b<=512*r*r;
    }
    public const double ResultSeconds=2;
    public int EscapeHp {get{return EnemyMaxHp/2;}}
    public bool CanEscape {get{return EnemyHp>0&&EnemyHp<=EscapeHp;}}
    public bool Escaped {get;private set;}
    public bool Done {get{return Escaped||Phase==3&&Timer>=ResultSeconds;}}
    public int P=Start,Hp=12,Round=1,Focus=0,Potions=2;
    public int Menu,Cursor,Target=-1,Phase,Action=-1,Strikes,Hit;
    public double Timer;
    public bool Staff,OwnStaff;
    public bool[] Forged={true,true};
    bool Boost(int index){return Forged[index]&&Edge[index]>0;}
    string SwapName {get{return StaffNext?"Storm staff":Staff||!Spear?(Boost(0)?"Prism spear":"Reed spear"):(Boost(1)?"Breaker axe":"Iron axe");}}
    bool StaffNext {get{return !Spear&&OwnStaff;}}
    public bool Moved,Spear,Armor,Guard,Win;
    public int Power {get{if(Staff)return Armor?1:2;return (Spear?2:3)-(Armor?1:0)+(Boost(Spear?0:1)?1:0);}}
    public int Incoming {get{return Math.Max(0,Damage-(Armor?2:0));}}
    public string Weapon {get{return Staff?"Storm staff":Spear?(Boost(0)?"Prism spear":"Reed spear"):(Boost(1)?"Breaker axe":"Iron axe");}}
    public string Coat {get{return Armor?"Iron vest":"Field coat";}}
    public string Skill {get{return Staff?"Tempest":Spear?"Sun lance":"Cleave";}}
    public bool[] Blocked=new bool[49];
    static int Distance(int a,int b){return Math.Max(Math.Abs(a%7-b%7),Math.Abs(a/7-b/7));}
    public bool Step(int i){return Phase==0&&!Moved&&i>=0&&i<49&&!Blocked[i]&&!Occupied(i)&&(Unit!=null?pathFrom[i]>=0:Distance(P,i)==1);}
    public const int Main=0,Walk=1,Pack=2,ConfirmEscape=3,Techniques=4,Aim=5,PlaceTrap=6;
    public int Snares=2,Technique,TrapDamage;
    public readonly HashSet<int> Traps=new HashSet<int>();
    int dirX,dirY;
    bool Targeting {get{return Menu==Walk||Menu==Aim||Menu==PlaceTrap;}}
    bool CanPlace(int i){return i>=0&&i<49&&Distance(P,i)<=2&&i!=P&&!Blocked[i]&&!Occupied(i)&&!Traps.Contains(i);}
    bool LineAttack {get{return Spear?Technique==0:Technique==1;}}
    int Range {get{return (Spear?3:2)+(Ground[P]==Hill?1:0);}}
    int StrikeDamage {get{return Math.Max(1,Power-Technique);}}
    string StrikeName {get{return Staff?(Technique==0?"Tide ray":"Shock ring"):Spear?(Technique==0?"Thrust":"Sweep"):(Technique==0?"Chop":"Throw");}}
    void Face(int i){
        int dx=i%7-P%7,dy=i/7-P/7;
        dirX=Math.Abs(dx)>Math.Abs(dy)?Math.Sign(dx):0;
        dirY=dirX==0?Math.Sign(dy):0;
    }
    bool Pattern(int i){
        if(!Direct(P,i))return false;
        if(!LineAttack)return Distance(P,i)==1;
        for(int t=1;t<=Range;t++)
            if(i==Cell(P%7+t*dirX,P/7+t*dirY))return true;
        return false;
    }
    bool Selectable(int i){
        if(Menu==Walk)return Step(i);
        if(Unit!=null)return BotTarget(i,command==3);
        if(Menu==PlaceTrap)return CanPlace(i);
        if(i==P||!Direct(P,i))return false;
        return LineAttack?(i%7==P%7||i/7==P/7)&&Distance(i,P)<=Range:Distance(P,i)==1;
    }
    void PointAt(int i){
        Target=i;
        if(Unit==null&&Menu==Aim&&LineAttack)Face(i);
    }
    bool SpecialReach(int i){if(!Direct(P,i))return false;return Distance(P,i)==1||Spear&&Distance(P,i)<=3+(Ground[P]==Hill?1:0)&&(i%7==P%7||i/7==P/7);}
    void Mark(Enemy enemy,int x,int y){int c=Cell(x,y);if(c>=0&&!enemy.Danger.Contains(c))enemy.Danger.Add(c);}
    void PlanFor(Enemy enemy){
        int prey=Threat(enemy.Cell);
        int x=enemy.Cell%7,y=enemy.Cell/7,dx=prey%7-x,dy=prey/7-y;
        int u=Math.Sign(dx),v=Math.Sign(dy);
        int reach=Distance(prey,enemy.Cell);
        if(CounterPlan(enemy)||SpecialPattern(enemy,prey,reach))return;
        if(enemy.Kind=="mantle"&&reach<=2){
            enemy.Intent="Stomp";enemy.Damage=reach==1?4:3;
            for(int i=0;i<49;i++)if(Distance(i,enemy.Cell)==reach)enemy.Danger.Add(i);
            return;
        }
        if(enemy.Kind=="orb"&&reach<=3){
            enemy.Intent="Pulse";enemy.Damage=3;
            Mark(enemy,prey%7,prey/7);Mark(enemy,prey%7+1,prey/7);Mark(enemy,prey%7-1,prey/7);
            Mark(enemy,prey%7,prey/7+1);Mark(enemy,prey%7,prey/7-1);return;
        }
        if((enemy.Kind=="rook"||enemy.Kind=="tusk")&&(u==0||v==0||Math.Abs(dx)==Math.Abs(dy))&&reach<=3){
            enemy.Intent=enemy.Kind=="rook"?"Pike":"Gore";enemy.Damage=enemy.Kind=="rook"?4:3;
            for(int i=1;i<=3;i++)Mark(enemy,x+i*u,y+i*v);
            return;
        }
        if(enemy.Kind=="reaver"&&reach<=2){
            enemy.Intent="Hook";enemy.Damage=3;
            for(int i=1;i<=2;i++){Mark(enemy,x+i*u,y+i*v);Mark(enemy,x+i*u+v,y+i*v-u);}
            Mark(enemy,prey%7,prey/7);return;
        }
        if(reach>1){
            if((u==0||v==0)&&Distance(prey,enemy.Cell)==2){
                enemy.Intent="Pierce";enemy.Damage=4;
                Mark(enemy,x+u,y+v);Mark(enemy,x+2*u,y+2*v);
            } else {
                enemy.Intent="Advance";enemy.Effect="";enemy.Damage=0;
                int best=enemy.Cell,min=999;
                for(int i=0;i<49;i++){
                    if(Distance(i,enemy.Cell)!=1||Blocked[i]||Occupied(i)||i==P)continue;
                    if(Enemies.Exists(other=>other!=enemy&&other.Hp>0&&other.Intent=="Advance"&&other.Danger.Contains(i)))continue;
                    int cost=Distance(i,prey)*10+Math.Abs(i%7-x-u)+Math.Abs(i/7-y-v);
                    if(cost<min){best=i;min=cost;}
                }
                Mark(enemy,best%7,best/7);
            }
        }else if(enemy.Strikes%2==1){
            enemy.Intent="Heat ring";enemy.Damage=5;
            for(int i=0;i<49;i++)if(Distance(i,enemy.Cell)==1)enemy.Danger.Add(i);
        }else{
            enemy.Intent="Sweep";enemy.Damage=3;
            if(u*v==0){
                for(int j=-1;j<=1;j++)Mark(enemy,x+u+j*v,y+v+j*u);
            }else{
                Mark(enemy,x+u,y);Mark(enemy,x+u,y+v);Mark(enemy,x,y+v);
            }
        }
    }
    public string[] Labels {get{
        if(Unit!=null)return new[]{"Move","Attack","Defense","Special"};
        if(Menu==Pack)return new[]{"Potion","Trap",SwapName,Armor?"Field coat":"Iron vest"};
        if(Menu==ConfirmEscape)return new[]{"Escape","Stay"};
        if(Menu==Techniques)return Staff?new[]{"Tide ray","Shock ring"}:Spear?new[]{"Thrust","Sweep"}:new[]{"Chop","Throw"};
        return new[]{"Move","Attack","Defense","Item","Special","Escape"};
    }}
    public bool Enabled(int i){
        if(Unit!=null)return CanCommand(i);
        if(Menu==Main&&i==0)return !Moved;
        if(Menu==Main&&i==5||Menu==ConfirmEscape&&i==0)return CanEscape;
        if(Menu==Pack)return i==0?Potions>0&&Hp<12:i!=1||Snares>0;
        if(Menu!=Main)return true;
        return i!=4||Focus>=2&&InSpecial;
    }
    string TechniqueHint(){
        if(Staff)return Technique==0?"Tide ray   /   Wet "+Range+" in a line":"Shock ring   /   Conduct through water";
        return StrikeName+"   /   "+StrikeDamage+" damage   ·   "+(LineAttack?Range+" in a line":Spear?"All adjacent tiles":"One adjacent tile");
    }
    public string Hint(){
        if(Phase==0&&Targeting&&Target>=0&&Ground[Target]!=0&&Menu!=Walk){
            if(Menu==Aim&&Unit!=null&&BotHint().StartsWith("Empty shot"))return "Empty shot   /   Uses this turn   /   "+SurfaceHint(Target).Split(' ')[0];
            return SurfaceHint(Target);
        }
        if(reaction!=""&&Phase!=0&&Phase!=3)return reaction;
        if(Phase>=5)return botMessage;
        if(Unit!=null&&Phase==0)return BotHint();
        if(Phase==3)return Win?"WIN":"LOSE";
        if(Phase==4)return !Fired?"Vesper charges its laser":Guard?"Laser blocked":Hit==0?"Laser dodged":"Laser   /   −"+Hit+" HP";
        if(Phase==2)return TrapDamage>0?"Trap triggered   /   −"+TrapDamage+" HP":Intent+"   /   "+(Damage==0?"Closing in":Guard?"Blocked":Hit==0?"Evaded":"−"+Hit+" HP");
        if(Phase==1)return Action==0?"Moving":Action==2?"Guard raised":Action==3?"Potion   +"+Hit+" HP":Action==8?"Trap set":Action==6?"Equipped "+Weapon:Action==7?"Equipped "+Coat:(Action==4?Skill:StrikeName)+"   −"+Hit+" HP";
        if(Menu==Pack)return new[]{Hp==12?"Potion   /   Already at full health":"Potion   /   Restore 6 HP","Trap   /   3 damage when stepped on",SwapName+(StaffNext?"   /   Tide and shock":Spear&&!Staff?"   /   Chop and throw":"   /   Thrust and sweep"),Armor?"Field coat   /   Full power":"Iron vest   /   −2 incoming, −1 power"}[Cursor];
        if(Menu==ConfirmEscape)return Cursor==0?"Escape without loot?":"Stay and keep fighting";
        if(Menu==Techniques||Menu==Aim)return TechniqueHint()+(Menu==Aim&&!InPattern&&!(Staff&&Technique==0)?"   ·   No target":"");
        if(Menu==PlaceTrap)return "Trap   /   Pick an empty tile within 2 steps";
        if(Menu==Walk)return MoveHint("Choose one adjacent tile");
        switch(Cursor){
            case 0:return Moved?"Already moved this turn":"Step one tile, then take an action";
            case 1:return Weapon+"   /   Choose an attack";
            case 2:return "Block this turn and gain 1 focus";
            case 3:return "Use a potion, set a trap or change gear";
            case 4:return Skill+"   /   "+Power*2+" damage"+(Focus<2?"   /   Needs 2 focus":InSpecial?"":"   /   Out of reach");
            default:return "Enemy HP   "+EnemyHp+" / "+EnemyMaxHp+"     ·     "+(CanEscape?"Escape ready":"Escape at "+EscapeHp+" or less");
        }
    }
    void Hover(int i){
        Cursor=i;
        if(Menu==Techniques){Technique=i;Face(Primary);}
    }
    public PadType Prompts;
    public void Cycle(int delta){
        if(Phase!=0)return;
        if(!Targeting){Hover((Cursor+delta+Labels.Length)%Labels.Length);return;}
        if(Menu==Aim&&Unit==null){Key(delta>0?Keys.Right:Keys.Left);return;}
        for(int k=1;k<=49;k++){
            int i=(Target+delta*k+49)%49;
            if(Selectable(i)){PointAt(i);return;}
        }
    }
    public void Navigate(int x,int y){
        if(Phase!=0)return;
        if(Unit!=null&&Menu==Walk){
            int next=Cell(Target%7+Math.Sign(y+x),Target/7+Math.Sign(y-x));
            if(next==Origin||Step(next))Target=next;
            return;
        }
        if(Menu==Walk){
            int i=Cell(P%7+Math.Sign(y+x),P/7+Math.Sign(y-x));
            if(Step(i))PointAt(i);
            return;
        }
        if(Menu==Aim&&Unit!=null&&x*y!=0){int n=Cell(Target%7+Math.Sign(y+x),Target/7+Math.Sign(y-x));if(Selectable(n))PointAt(n);return;}
        if(Menu==PlaceTrap&&x*y!=0){
            int i=Cell(Target%7+Math.Sign(y+x),Target/7+Math.Sign(y-x));
            if(CanPlace(i))PointAt(i);
            return;
        }
        Key(x<0?Keys.Left:x>0?Keys.Right:y<0?Keys.Up:Keys.Down);
    }
    public void Cancel(){
        if(GuideOpen){ToggleGuide();return;}
        if(Phase!=0)return;
        if(Unit!=null){Menu=Main;return;}
        if(Menu==Aim){Menu=Techniques;Hover(Technique);return;}
        if(Menu==PlaceTrap){Menu=Pack;Cursor=1;return;}
        Cursor=Menu==Pack?3:Menu==ConfirmEscape?5:Menu==Techniques?1:0;Menu=Main;
    }
    public void Key(Keys key){
        if(key==Keys.H){ToggleGuide();return;}
        if(GuideOpen){if(key==Keys.Escape||key==Keys.Back||key==Keys.Enter)ToggleGuide();return;}
        if(Phase!=0)return;
        if(key==Keys.Tab){CyclePart();return;}
        if(key==Keys.Escape||key==Keys.Back){Cancel();return;}
        if(key==Keys.Enter||key==Keys.Space){Choose(Targeting?Target:Cursor);return;}
        int n=(int)key-(int)Keys.D1;
        if(n>=0&&n<Labels.Length&&!Targeting){Choose(n);return;}
        int x=key==Keys.Left||key==Keys.A?-1:key==Keys.Right||key==Keys.D?1:0;
        int y=key==Keys.Up||key==Keys.W?-1:key==Keys.Down||key==Keys.S?1:0;
        if(x==0&&y==0)return;
        if(!Targeting){
            int count=Labels.Length;
            Hover(x!=0?Cursor^1:(Cursor+y*(count==2?1:2)+count)%count);return;
        }
        if(Menu==Aim&&Unit==null){
            if(!LineAttack&&Spear)return;
            if(!LineAttack){int at0=Array.IndexOf(aimDx,0);for(int d=0;d<8;d++)if(Cell(P%7+aimDx[d],P/7+aimDy[d])==Target)at0=d;for(int k=1;k<=8;k++){int d=(at0+8+k*(x+y))%8;int n2=Cell(P%7+aimDx[d],P/7+aimDy[d]);if(n2>=0&&Selectable(n2)){PointAt(n2);return;}}return;}
            int[] offsets={-7,1,7,-1};
            int at=Array.IndexOf(offsets,dirY*7+dirX);
            for(int k=1;k<=4;k++){
                int i=P+offsets[(at+(x+y)*k+8)%4];
                if(i>=0&&i<49&&Distance(i,P)==1){PointAt(i);return;}
            }
            return;
        }
        int best=0,score=-99999;
        for(int i=0;i<49;i++)if(Selectable(i)){
            int dx=X(i)-X(Target),dy=2*(Y(i)-Y(Target));
            int forward=x*dx+y*dy;
            if(forward<=0)continue;
            int value=-forward-2*Math.Abs(y*dx-x*dy);
            if(value>score){best=i;score=value;}
        }
        if(score>-99999)PointAt(best);
    }
    int previous;
    void Strike(bool special){
        Hit=special?Power*2:StrikeDamage;
        bool single=!Spear&&!special;
        Enemy victim=null;
        foreach(var e in Enemies){
            e.Hit=e.Hp>0&&Touches(e,i=>special?SpecialReach(i):Pattern(i));
            if(e.Hit&&(victim==null||e.Cell==Target))victim=e;
        }
        foreach(var e in Enemies){
            if(single&&e!=victim)e.Hit=false;
            if(e.Hit)Impact(e,Hit+Shatter(e,!Spear));
        }
        if(special&&Spear)React(Spark,SpecialReach);
        else if(Staff)React(Technique==0?Water:Spark,Pattern);
        int slot=Spear?0:1;
        if(!Staff&&Boost(slot))Edge[slot]--;
        Focus=special?0:Math.Min(2,Focus+1);Begin(special?4:1);
    }
    public void Choose(int i){
        if(GuideOpen||Phase!=0||Done)return;
        reaction="";if(Unit!=null){BotChoose(i);return;}
        if(Menu==Aim){
            if(i>=0&&i<49&&Selectable(i))PointAt(i);
            if(InPattern||Staff&&Technique==0)Strike(false);return;
        }
        if(Menu==PlaceTrap){
            if(CanPlace(i)&&Snares>0){Snares--;Traps.Add(i);Begin(8);}
            return;
        }
        if(Menu==Walk){
            if(!Step(i))return;
            previous=P;P=i;Moved=true;Begin(0);return;
        }
        if(i<0||i>=Labels.Length)return;
        Hover(i);
        if(!Enabled(i))return;
        if(Menu==ConfirmEscape){if(i==0)Escaped=true;else Cancel();return;}
        if(Menu==Techniques){part=0;Menu=Aim;Target=Primary;return;}
        if(Menu==Pack){
            if(i==0){Potions--;Hit=Math.Min(6,12-Hp);Hp+=Hit;Begin(3);}
            if(i==1){Menu=PlaceTrap;Target=Danger.Count>0&&Damage==0&&CanPlace(Danger[0])?Danger[0]:P;}
            if(i==2){bool toStaff=StaffNext;Spear=Staff||!Spear;Staff=toStaff;Begin(6);}
            if(i==3){Armor=!Armor;Begin(7);}
            return;
        }
        switch(i){
            case 0:Menu=Walk;Target=P;break;
            case 1:Menu=Techniques;Hover(0);break;
            case 4:part=0;Strike(true);break;
            case 2:Guard=true;Focus=Math.Min(2,Focus+1);Begin(2);break;
            case 3:Menu=Pack;Cursor=0;break;
            case 5:Menu=ConfirmEscape;Cursor=1;break;
        }
    }
    void Begin(int i){if(!preview)Sound.Play(i==1||i==4?"strike":i==2?"guard":"open");if(i!=1&&i!=4)foreach(var e in Enemies)e.Hit=false;Action=i;Timer=0;Phase=1;Menu=0;}
    bool Ended(){
        if(EnemyHp>0&&Hp>0)return false;
        Win=Hp>0&&EnemyHp==0;
        Phase=3;Timer=0;
        return true;
    }
    public void Tick(double dt){
        if(GuideOpen||Phase==0||Done)return;
        Timer+=dt;
        if(Phase==3)return;
        if(Phase>=6){StatusTick();return;}
        if(Phase==5){
            if(command==0){
                if(Timer>=MoveDuration){Timer=0;Phase=0;Cursor=1;}
                return;
            }
            if(Timer>=.32&&Timer-dt<.32)ResolveBot();
            if(Timer>=.72){pushed.Clear();NextBot();}
            return;
        }
        if(Phase==4){
            if(Lock<0){if(Timer>.46)EnemyTurn();return;}
            if(Fired&&Timer>=.32&&Timer-dt<.32)
                foreach(var b in Party)if(b.Cell==Lock&&!b.Guard)b.Hp=Math.Max(0,b.Hp-2);
            if(Fired&&Timer>=.32&&Timer-dt<.32&&P==Lock&&!Guard){
                Hit=Armor?1:2;Hp=Math.Max(0,Hp-Hit);
            }
            if(Timer>=(Fired?.82:.46))EnemyTurn();
            return;
        }
        if(Phase==2&&Damage==0&&Timer>=.48&&previous!=Acting.Cell&&TrapDamage==0&&Touches(Acting,Traps.Remove)){
            TrapDamage=3;Acting.Hp=Math.Max(0,Acting.Hp-TrapDamage);
        }
        if(Phase==1&&Timer>=(Action==0?.30:.64)){
            Timer=0;
            if(Action==0){Phase=0;Cursor=1;return;}
            currentBot=-1;NextBot();
        }else if(Phase==2&&Timer>=.83){
            EnemyTurn();
        }
    }
    public void Tiles(Canvas c,Sheet tile){
        if(Phase==3)return;
        for(int i=0;i<49;i++){
            int f=0;
            if(Blocked[i])continue;
            if((Menu==1||Menu==0&&Cursor==0)&&Step(i))f=1;
            if(Menu==Main&&Cursor==4&&SpecialReach(i)||Menu==PlaceTrap&&CanPlace(i))f=1;
            int risk=ThreatTile(i);
            if(risk!=0)f=risk;
            if((i==P||Occupied(i))&&risk==0)f=4;
            if(Unit!=null&&Phase==0){
                if(Menu==Aim&&BotReach(i,command==3))f=1;
                if(Menu==Aim&&Blast(i)&&i!=Origin)f=3;
                if(i==Origin||Menu==Aim&&Target==i)f=5;
            }else if(Phase==5&&command==3&&!Unit.PartyWide(true)&&Timer<.5){
                if(Blast(i))f=3;
            }else if((Menu==Techniques||Menu==Aim)&&Pattern(i))f=3;
            if((Menu==Walk||Menu==PlaceTrap)&&Target==i&&i!=Origin)f=risk==2?5:3;
            if((risk==2||risk==5)&&(i==P||Ally(i)))f=5;
            c.Draw(tile,X(i),Y(i),f);
        }
    }
    public void Actors(Canvas c,Dictionary<string,Sheet> art,double time) {

        int px=X(P),py=Y(P);
        int idle=(int)(time*6)%8;

        int pf=idle,pr=Spear?2:0;
        if(Phase==1 && Action==0){
            double t=Timer/.30;
            px+=(int)Math.Round((X(previous)-px)*(1-t));py+=(int)Math.Round((Y(previous)-py)*(1-t));
            pr=4;pf=(int)(t*8);
        }else if(Phase==1&&(Action==1||Action==4)){
            pr++;pf=Math.Min(7,(int)(Timer*14));
        }
        if(Phase==2)Slide(P,ref px,ref py);
        foreach(int cell in Traps)c.Draw(art["snare"],X(cell),Y(cell),0);
        if(Menu==PlaceTrap&&CanPlace(Target))c.Draw(art["snare"],X(Target),Y(Target),0,0,false,175);
        int facing=X(Primary);
        c.Draw(art["feet"],px,py);
        foreach(var e in Enemies){
            e.DrawX=X(e.Cell);e.DrawY=Y(e.Cell)-(e.Ranged?13:0);
            if(Phase==2&&Acting==e&&Damage==0){
                double t=Math.Max(0,1-Timer/.48);
                e.DrawX+=(int)Math.Round((X(previous)-e.DrawX)*t);
                e.DrawY+=(int)Math.Round((Y(previous)-e.DrawY)*t);
                if(TrapDamage>0){
                    c.Draw(art["snare"],e.DrawX,e.DrawY,Math.Min(3,(int)((Timer-.48)*16)));
                    c.Draw(art["impact"],e.DrawX,e.DrawY-6,Math.Min(5,(int)((Timer-.48)*18)),1);
                }
            }
            if(Phase==5)Slide(e.Cell,ref e.DrawX,ref e.DrawY);
            if(Phase==1&&e.Hit)facing=e.DrawX;
            if(e.Kind=="carrier"&&e.Hp>0){
                c.Draw(art["bird"],e.DrawX-8,e.DrawY);
                c.Draw(art["bird"],e.DrawX+8,e.DrawY);
            }else if(e.Hp>0)c.Draw(art[e.Ranged?"feet":"bird"],e.DrawX,e.DrawY+(e.Ranged?13:0));
        }
        foreach(var b in Party)if(b.Hp>0){int bx,by;BotPosition(b,out bx,out by);c.Draw(art["feet"],bx,by);}
        for(int y=CY-64;y<=CY+49;y++){
            foreach(var b in Party)if(b.Hp>0){
                int bx,by;BotPosition(b,out bx,out by);
                if(y==by){
                    bool acting=Phase==5&&command!=0&&Unit==b;
                    int f=acting?4+Math.Min(3,(int)(Timer*6)):idle%4;
                    b.Draw(c,art,bx,by,f,bx<X(acting?aimCell:Primary));
                }
            }
            foreach(var e in Enemies)if(y==e.DrawY){
                bool convoy=ConvoyRow(e.Kind)>=0;
                int er=0,ef=convoy?(int)(time*(e.Kind=="jammer"?9:6)+e.Cell)%8:idle;
                if(e.Hp==0){
                    if(convoy&&e.Hit&&(Phase==1||Phase==5&&Timer>=.32)){
                        double progress=(Timer-(Phase==1?.24:.32))/.38;
                        if(progress>=0){er=3;ef=Math.Min(7,(int)(progress*8));}
                    }else if(Phase==1&&e.Hit){if(pf>=4){er=3;ef=(pf-4)*2;}}
                    else if(Phase==2&&Acting==e&&TrapDamage>0){er=3;ef=7;}
                    else continue;
                }else if(e.Ranged)er=Phase==4&&Fired?2:Fired||Phase==4?1:0;
                else if(Phase==2&&Acting==e){
                    er=Damage==0?1:2;
                    ef=Math.Min(7,(int)(Timer*(Damage==0?8/.48:12)));
                    if(convoy&&Damage>0)ef=Math.Min(7,(int)(Timer*8/.83));
                }
                if(e.Kind=="choir")foreach(int i in Foot(e))c.Draw(art[e.Kind],X(i),Y(i),(ef+i)%8,er,X(i)<px);
                else{
                    int toward=convoy&&e.VisualTarget>=0?X(e.VisualTarget):px;
                    bool right=e.Kind!="reflector"&&e.DrawX<toward;
                    c.Draw(art[e.Kind],e.DrawX,e.DrawY+(e.Kind=="atlasBot"?8:0),ef,er,right);
                }
            }
            if(y==py)c.Draw(art["duel"],px,py,pf,pr,px>facing);
        }
        BotEffects(c,art);
        if(Phase!=3){
            var effect=art["status"];
            foreach(var e in Enemies)if(e.Hp>0)StatusGlyph(c,effect,idle,e.DrawX,e.DrawY-16,e.Stun,e.Burn,false);
            StatusGlyph(c,effect,idle,px,py-17,playerStun,playerBurn,Guard);
            foreach(var bot in Party)if(bot.Hp>0){
                int x,y;BotPosition(bot,out x,out y);
                StatusGlyph(c,effect,idle,x,y-13,bot.Stunned,bot.Burn,bot.Guard);
            }
        }
        if(Phase==4&&Fired&&Lock>=0){
            int ax=X(V),ay=Y(V)-13,tx=X(Lock),ty=Y(Lock)-7;
            double progress=Math.Min(1,Timer/.32);
            for(int k=0;k<42;k++){
                double amount=progress-k*.012+Math.Max(0,Timer-.44)*1.7;
                if(amount<0||amount>1)continue;
                c.Draw(art["bolt"],ax+(int)((tx-ax)*amount),ay-9+(int)((ty-ay+9)*amount),k%6);
            }
            if(Timer>.3)c.Draw(art["impact"],tx,ty,Math.Min(5,(int)((Timer-.3)*12)),Guard?3:1);
        }
        if(Phase==1){
            int f=Math.Min(5,(int)(Timer*10));
            if((Action==1||Action==4)&&Staff){for(int i=0;i<49;i++)if(Action==4?SpecialReach(i):Pattern(i))c.Draw(art["spark"],X(i),Y(i)-4,f%4,0);}
            else if(Action==1&&Spear){
                int slope=Technique==1?2:dirX+dirY<0?0:1;
                c.Draw(art["spear_fx"],px,py-8,Math.Min(7,(int)(Timer*13)),slope,px>facing);
            }
            if(Action==1||Action==4){
                foreach(var e in Enemies)if(e.Hit)c.Draw(art["impact"],e.DrawX,e.DrawY-10,f,Action==4?4:0);
            }
            if(Action==2||Action==3)c.Draw(art["impact"],px,py-8,f,Action==2?3:2);
        }
        if(Phase==2&&Damage>0){
            int row=ConvoyRow(Acting.Kind);
            if(row>=0)ConvoyStrike(c,art["convoyFx"],row);
            else foreach(int i in Danger)c.Draw(art["impact"],X(i),Y(i)-5,Math.Min(5,(int)(Timer*8)),4);
            if(Hit>0||Guard)c.Draw(art["impact"],px,py-9,Math.Min(5,(int)(Timer*8)),Guard?3:1);
        }
    }
}