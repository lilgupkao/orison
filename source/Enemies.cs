using System;
using System.Collections.Generic;

sealed partial class Battle {
    public sealed class Enemy {
        public Enemy Duplicate(){var e=(Enemy)MemberwiseClone();e.Danger=new List<int>(Danger);e.Splash=new HashSet<int>(Splash);return e;}
        public readonly string Kind,Name;
        public readonly int Max;
        public int Legs=3,Gun=4,Plates=3,LastHit;
        public int Cell,Hp,Burn,Strikes,Damage,DrawX,DrawY;
        public bool Stun,Hit,Second;
        public bool Captain {get{return Kind=="bellow"||Kind=="sirocco"||Kind=="prism"||Kind=="tesla";}}
        public int PushFrom=-1,VisualTarget=-1;
        public HashSet<int> Splash=new HashSet<int>();
        public string Intent="",Effect="";
        public List<int> Danger=new List<int>();
        public bool Ranged {get{return Kind=="vesper";}}
        public Enemy(string kind,int cell){
            Kind=kind;Cell=cell;
            Name=kind=="atlasBot"?"Atlas":kind=="mother"?"Mother Zero":kind=="orb"?"Oriel":kind=="tusk"?"Briar":char.ToUpperInvariant(kind[0])+kind.Substring(1);
            Hp=Max=kind=="carrier"?9:kind=="goliath"?22:Captain?12:kind=="atlasBot"?26:kind=="mother"?21:kind=="choir"?17:kind=="shepherd"?14:kind=="brine"?5:kind=="pitch"?6:kind=="rime"?7:Ranged?4:kind=="mantle"?10:kind=="tusk"?5:kind=="orb"||kind=="reaver"?6:kind=="rook"?7:8;
            DrawX=X(cell);DrawY=Y(cell)-(Ranged?13:0);
        }
    }
    public readonly List<Enemy> Enemies=new List<Enemy>();
    Enemy ranged;
    int actingIndex=-1;
    Enemy Acting {get{return actingIndex>=0&&actingIndex<Enemies.Count?Enemies[actingIndex]:null;}}
    Enemy FocusEnemy {get{
        if(Acting!=null)return Acting;
        if(Menu==Aim)foreach(var e in Enemies)if(e.Hp>0&&e.Cell==Target)return e;
        foreach(var e in Enemies)if(e.Hp>0&&!e.Stun&&e.Danger.Contains(Origin))return e;
        foreach(var e in Enemies)if(e.Hp>0)return e;
        return Enemies[0];
    }}
    public int EnemyMaxHp {get;private set;}
    public int EnemyHp {get{int total=0;foreach(var e in Enemies)total+=e.Hp;return total;}}
    public int Damage {get{return FocusEnemy.Damage;}}
    public string Intent {get{return FocusEnemy.Intent;}}
    public List<int> Danger {get{return FocusEnemy.Danger;}}
    public string Effect {get{return FocusEnemy.Effect;}}
    public string Name {get{return FocusEnemy.Name;}}
    public string Kind {get{return Enemies[0].Kind;}}
    // The original tutorial and its checks address the first melee and Vesper directly.
    public int E {get{return Enemies[0].Cell;}set{Enemies[0].Cell=value;}}
    public int Foe {get{return Enemies[0].Ranged?0:Enemies[0].Hp;}set{Enemies[0].Hp=value;}}
    public int V {get{return ranged==null?10:ranged.Cell;}}
    public int Archer {get{return ranged==null?0:ranged.Hp;}set{if(ranged!=null)ranged.Hp=value;}}
    public int Lock;
    public bool Fired {get{return Round%2==0;}}
    void AddEnemy(string kind,int cell){
        var e=new Enemy(kind,cell);
        if(e.Ranged)ranged=e;
        Enemies.Add(e);EnemyMaxHp+=e.Max;
    }
    public Battle(bool spear,bool armor,World.Group group){
        Spear=spear;Armor=armor;Blocked=(bool[])group.blocked.Clone();
        foreach(var m in group.members)if(m.unit!=group.archer)AddEnemy(m.unit.Art.Name,m.cell);
        if(group.archer!=null)AddEnemy("vesper",group.v);
        TerrainSetup(group);
        Plan();
    }
    public Battle(bool spear,bool armor,int melee=Nest,int shooter=-1,bool[] blocked=null,string kind="fotia"){
        if(blocked!=null)Blocked=(bool[])blocked.Clone();
        if(melee>=0)AddEnemy(kind,melee);
        if(shooter>=0)AddEnemy("vesper",shooter);
        Spear=spear;Armor=armor;Plan();
    }
    bool EnemyAt(int i){foreach(var e in Enemies)if(e.Hp>0&&Touches(e,k=>k==i))return true;return false;}
    bool Occupied(int i){return EnemyAt(i)||Ally(i);}
    bool InPattern {get{foreach(var e in Enemies)if(e.Hp>0&&Touches(e,Pattern))return true;return false;}}
    bool InSpecial {get{foreach(var e in Enemies)if(e.Hp>0&&Touches(e,SpecialReach))return true;return false;}}
    int Primary {get{
        int best=P,score=int.MaxValue;
        foreach(var e in Enemies)if(e.Hp>0){
            int i=e.Cell,d=Distance(P,i);
            if(LineAttack&&(i%7==P%7||i/7==P/7)&&d<=Range)return i;
            if(d<score){score=d;best=i;}
        }
        return best;
    }}
    void Plan(){
        actingIndex=-1;
        if(Archer>0){Lock=Threat(V);if(!ClearShot(V,Lock))Lock=-1;}
        foreach(var e in Enemies)e.Danger.Clear();
        foreach(var e in Enemies){
            e.Effect="";e.Damage=0;
            if(e.Hp<=0)continue;
            if(e.Hp*2<=e.Max&&(e.Captain||Fixed(e)||e.Kind=="shepherd"))e.Second=true;
            if(e.Ranged){e.Intent=Fired?"Laser":"Charge";continue;}
            PlanFor(e);
        }
        ApplyCover();Coordinate();foreach(var e in Enemies)LimitIntent(e);RefreshWarnings();
    }
    string MoveHint(string fallback){
        if(Target<0||Target==Origin)return fallback;
        int count=0,damage=0;
        foreach(var e in Enemies)if(e.Hp>0&&!e.Stun){
            if(e.Ranged){
                if(!Fired||Lock!=Target)continue;
                damage+=Unit==null&&Armor?1:2;
            }else{
                if(e.Splash.Contains(Target))return "Chain reaction   /   Move clear";
                if(e.Damage==0||!e.Danger.Contains(Target))continue;
                damage+=Math.Max(0,e.Damage-(Unit==null&&Armor?2:0));
            }
            count++;
        }
        return count==0?(Ground[Target]==0?fallback:SurfaceHint(Target)):count+(count==1?" attack":" attacks")+"   /   Up to "+damage+" direct damage";
    }
    int ThreatTile(int i){
        int f=0;if(Archer>0&&Fired&&Lock==i&&!ranged.Stun)return 2;
        foreach(var e in Enemies){
            if(e.Hp==0||e.Stun||(!e.Danger.Contains(i)&&!e.Splash.Contains(i)))continue;
            if(e.Damage>0)return Phase==2&&Acting==e?5:2;
            f=6;
        }
        return f;
    }
}