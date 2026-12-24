using System;
using System.Collections.Generic;

sealed partial class Battle {
    static void StatusGlyph(Canvas c,Sheet sheet,int f,int x,int y,bool stun,int burn,bool guard){
        if(stun)c.Draw(sheet,x-9,y,f,1);
        if(burn>0)c.Draw(sheet,x+9,y,f,0);
        if(guard)c.Draw(sheet,x-9,y,f,2);
    }
    int playerBurn;
    bool playerStun;
    readonly Dictionary<int,int> pushed=new Dictionary<int,int>();
    int Push(int cell,int source,Enemy enemy=null){
        int dx=Math.Sign(cell%7-source%7),dy=Math.Sign(cell/7-source/7);
        int start=cell;if(enemy!=null&&Fixed(enemy))return cell;
        for(int n=0;n<2;n++){
            int next=Cell(cell%7+dx,cell/7+dy);
            if(next>=0&&Ground[next]==DropOff){Harm(start,2,false);reaction="Ledge impact   /   2 extra damage";break;}
            if(next<0||Blocked[next]||next==P||Occupied(next))break;
            if(Ground[next]==Fire){Harm(start,1,false);cell=next;break;}
            cell=next;
            if(enemy!=null&&Traps.Remove(cell)){
                enemy.Hp=Math.Max(0,enemy.Hp-5);
                break;
            }
        }
        if(start!=cell)pushed[cell]=start;
        return cell;
    }
    void Slide(int cell,ref int x,ref int y){
        int start;
        if(!pushed.TryGetValue(cell,out start))return;
        double t=Math.Max(0,1-(Timer-(Phase==5?.32:0))/.26);
        x+=(int)Math.Round((X(start)-X(cell))*t*t);
        y+=(int)Math.Round((Y(start)-Y(cell))*t*t);
    }
    bool SpecialPattern(Enemy enemy,int prey,int range){
        if(ExpeditionIntent(enemy,prey,range))return true;
        if(enemy.Kind=="kiln"&&range<=3){
            enemy.Intent="Firebomb";enemy.Effect="Burn 2";enemy.Damage=2;
            for(int i=0;i<49;i++)if(Distance(i,prey)<=1)enemy.Danger.Add(i);
            return true;
        }
        if(enemy.Kind=="warden"&&range<=3){
            bool overload=Round%2==1;
            enemy.Intent=overload?"Overload":"Repel";enemy.Effect=overload?"Stun":"Push 2";enemy.Damage=overload?1:3;
            for(int i=0;i<49;i++)if(overload?
                (i%7==prey%7||i/7==prey/7)&&Distance(i,prey)<=2:Distance(enemy.Cell,i)==range)enemy.Danger.Add(i);
            return true;
        }
        if(enemy.Kind=="mantle"&&range==1||enemy.Kind=="tusk"&&range==1)enemy.Effect="Push 2";
        if(enemy.Kind=="orb"&&range<=3&&Round%3==0)enemy.Effect="Stun";
        if(enemy.Kind=="rook"&&range<=3&&Round%2==0)enemy.Effect="Burn 1";
        return false;
    }
    void EnemyTurn(){
        pushed.Clear();reaction="";
        if(Ended())return;
        while(++actingIndex<Enemies.Count){
            var e=Acting;
            if(e.Hp<=0)continue;
            Timer=0;Hit=TrapDamage=0;
            if(e.Burn>0||e.Stun){
                Phase=7;e.Hp=Math.Max(0,e.Hp-e.Burn);
                botMessage=e.Name+(e.Burn>0?"   /   Burn   −"+e.Burn+" HP":"")+(e.Stun?"   /   Stunned":"");
                e.Burn=0;return;
            }
            ResolveEnemy();return;
        }
        NextRound();
    }
    void ResolveEnemy(){
        if(GuardianAction())return;
        if(Acting.Ranged){Phase=4;Timer=0;return;}
        Phase=2;Timer=0;previous=Acting.Cell;
        if(Damage==0){
            if(Danger.Count>0&&Distance(Acting.Cell,Danger[0])==1&&P!=Danger[0]&&!Occupied(Danger[0]))Acting.Cell=Danger[0];
            return;
        }
        Strikes++;Acting.Strikes++;
        React(EnemyElement(Acting),Danger.Contains);
        int push=Acting.PushFrom;
        if(!Guard&&Danger.Contains(P)){
            Hit=Incoming+EnemyShatter(P);Hp=Math.Max(0,Hp-Hit);
            if(Effect=="Push 2")P=Push(P,push<0||push==P?Acting.Cell:push);
            if(Effect=="Stun")playerStun=true;
            if(Acting.Kind=="leech"&&Focus>0){Focus--;Acting.Hp=Math.Min(Acting.Max,Acting.Hp+2);}
            if(Effect.StartsWith("Burn"))playerBurn=Acting.Kind=="kiln"?2:1;
        }
        foreach(var b in Party)if(b.Hp>0&&!b.Guard&&Danger.Contains(b.Cell)){
            bool resist=b.Plating==1&&EnemyElement(Acting)==Fire||b.Plating==2&&EnemyElement(Acting)==Spark;
            b.Hp=Math.Max(0,b.Hp-Math.Max(0,Damage-(resist?1:0))-EnemyShatter(b.Cell));
            if(Effect=="Push 2")b.Cell=Push(b.Cell,push<0||push==b.Cell?Acting.Cell:push);
            if(Effect=="Stun"&&!resist||Effect=="Jam bots 1 turn"&&b.CPU<2)b.Stunned=true;
            Drain(b);
            if(b.Plating!=1&&Effect.StartsWith("Burn"))b.Burn=Acting.Kind=="kiln"?2:1;
        }
    }
    void NextRound(){
        AgeTiles();if(Ended())return;reaction="";currentBot=-1;Moved=Guard=false;Round++;Plan();Cursor=0;Phase=0;Timer=0;
        if(playerBurn>0||playerStun){
            Hp=Math.Max(0,Hp-playerBurn);
            botMessage="Wanderer"+(playerBurn>0?"   /   Burn   −"+playerBurn+" HP":"")+(playerStun?"   /   Stunned":"");
            playerBurn=0;Phase=6;
        }
    }
    void StatusTick(){
        if(Timer<.68)return;
        Timer=0;
        if(Ended())return;
        if(Phase==6){
            if(Unit!=null){
                if(Unit.Stunned||Unit.Hp==0){Unit.Stunned=false;NextBot();}else Phase=0;
            }else if(playerStun){playerStun=false;NextBot();}else Phase=0;
        }else{
            if(Acting.Stun||Acting.Hp==0){Acting.Stun=false;EnemyTurn();}
            else ResolveEnemy();
        }
    }
}