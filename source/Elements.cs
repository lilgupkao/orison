using System;
using System.Collections.Generic;

sealed partial class Battle {
    public const int Water=1,Oil=2,Grass=3,Hill=4,DropOff=5,Metal=6,Mirror=7,Fire=8,Ice=9,Spark=10;
    public readonly int[] Ground=new int[49];
    readonly int[] expires=new int[49];
    string reaction="";
    bool Fixed(Enemy e){return e.Kind=="atlasBot"||e.Kind=="choir"||e.Kind=="mother";}
    IEnumerable<int> Foot(Enemy e){
        yield return e.Cell;
        if(e.Kind=="atlasBot"){yield return e.Cell+1;yield return e.Cell+7;yield return e.Cell+8;}
        if(e.Kind=="choir"){yield return e.Cell-2;yield return e.Cell+2;}
    }
    bool Touches(Enemy e,Predicate<int> test){foreach(int i in Foot(e))if(test(i))return true;return false;}
    void TerrainSetup(World.Group group){
        if(group.x<5000)return;
        Blocked=(bool[])Blocked.Clone();
        bool cave=group.x>=10000;
        var rng=new Random(group.x*317+group.y);
        bool flip=rng.Next(2)==1;
        int[] sites={0,1,7,8,13,20,27,34,41,37,44,23,35,28,21,26};
        int[] kinds={Water,Water,Water,Water,Oil,Oil,Oil,Grass,Grass,Hill,Hill,Metal,DropOff,DropOff,Mirror,cave?Ice:Grass};
        for(int n=0;n<sites.Length;n++){
            int i=sites[n];if(flip)i=i/7*7+6-i%7;
            if(Blocked[i]||EnemyAt(i)||i==P)continue;
            Ground[i]=kinds[n];
            if(kinds[n]==Metal||kinds[n]==DropOff)Blocked[i]=true;
        }
    }
    bool ClearShot(int a,int b){
        int d=Distance(a,b);
        for(int t=1;t<d;t++){
            int i=Cell((int)Math.Round(a%7+(b%7-a%7)*t/(double)d),(int)Math.Round(a/7+(b/7-a/7)*t/(double)d));
            if(Ground[i]==Metal)return false;
        }
        return true;
    }
    int ModuleElement(bool special){
        return Unit.Tool>=6?0:Unit.Tool==0?(special?Fire:0):Unit.Tool==1?Ice:Unit.Tool==2?Spark:Unit.Tool==3?Water:Unit.Tool==4?Fire:Oil;
    }
    bool CanReact(int aim,bool special){
        int el=ModuleElement(special);
        if(el==Water||el==Oil||el==Ice)return true;
        for(int i=0;i<49;i++)if(BotHit(i,aim,special)&&(el==Spark&&Ground[i]==Water||el==Fire&&(Ground[i]==Oil||Ground[i]==Grass||Ground[i]==Ice)))return true;
        return false;
    }
    int Shatter(Enemy e,bool heavy){
        if(!heavy||!Touches(e,k=>Ground[k]==Ice))return 0;
        foreach(int k in Foot(e))if(Ground[k]==Ice)Ground[k]=0;
        reaction="Shatter   /   3 extra damage";return 3;
    }
    void Harm(int i,int amount,bool stun){
        if(i==P&&!Guard){Hp=Math.Max(0,Hp-amount);playerStun|=stun;}
        foreach(var b in Party)if(b.Cell==i&&!b.Guard&&b.Hp>0){bool resist=b.Plating==(stun?2:1);b.Hp=Math.Max(0,b.Hp-Math.Max(0,amount-(resist?1:0)));b.Stunned|=stun&&!resist;}
        foreach(var e in Enemies)if(e.Hp>0&&Touches(e,k=>k==i)){e.Hp=Math.Max(0,e.Hp-amount);e.Stun|=stun;}
    }
    public void React(int el,Predicate<int> area){
        if(el==0)return;
        var cast=Forecast(Ground,el,area,true);
        var affected=cast.hits;if(preview)previewArea.UnionWith(affected);
        bool boom=cast.boom;
        if(affected.Count==0)return;
        int hit=boom?3:2;
        var seen=new HashSet<Enemy>();
        foreach(int i in affected){
            Enemy unit=Enemies.Find(e=>e.Hp>0&&Touches(e,k=>k==i));
            if(unit!=null&&!seen.Add(unit))continue;
            Harm(i,hit,el==Spark);
        }
        reaction=boom?"Oil blast   /   3 splash damage":el==Spark?"Conduct   /   2 damage + stun":"Wildfire   /   2 damage";
        if(!preview)Sound.Play("strike");
    }
    int EnemyShatter(int i){
        if(Ground[i]!=Ice||!(Acting.Kind=="atlasBot"||Acting.Kind=="rook"||Acting.Kind=="mantle"||Acting.Kind=="tusk"))return 0;
        Ground[i]=0;reaction="Shatter   /   3 extra damage";return 3;
    }
    string SurfaceHint(int i){
        if(i<0||i>=49)return "";
        return new[]{"","Water   ·   Conducts shock","Oil   ·   Ignites on contact","Grass   ·   Carries fire","High ground   ·   +1 reach","Cliff   ·   Push for 2","Scrap   ·   Laser cover","Mirror   ·   Redirects laser","Fire   ·   1 damage","Ice   ·   Heavy hit +3","Live current"}[Ground[i]];
    }
    void AgeTiles(){
        for(int i=0;i<49;i++){
            if(barrier[i]!=0&&barrier[i]<=Round+1){barrier[i]=0;Blocked[i]=false;Ground[i]=0;}
            if(Ground[i]==Spark){Ground[i]=0;expires[i]=0;}
            if(expires[i]>0&&expires[i]<=Round+1){Ground[i]=0;expires[i]=0;}
            if(Ground[i]==Fire)Harm(i,1,false);
        }
    }
    int EnemyElement(Enemy e){
        switch(e.Kind){
            case "carrier":return Oil;
            case "goliath":return Round%2==0?Fire:0;
            case "bellow":return Fire;
            case "sirocco":return e.Second?Oil:0;
            case "prism":return Ice;
            case "tesla":return e.Second?Spark:Water;
            case "pitch":return Oil;
            case "brine":return Round%2==1?Water:0;
            case "rime":return Ice;
            case "orb":case "choir":case "arcjet":return Spark;
            case "kiln":case "flare":return Fire;
            case "mother":return Round%2==0?Fire:Oil;
            default:return e.Intent=="Heat ring"?Fire:0;
        }
    }
    bool ExpeditionIntent(Enemy e,int target,int distance){
        int x=target%7,y=target/7;
        switch(e.Kind){
            case "bellow":e.Intent=e.Second?"Firebreak":"Stoke";e.Damage=2;e.Effect=e.Second?"Burn 1":"Ignite";break;
            case "sirocco":e.Intent=e.Second?"Dust devil":"Downdraft";e.Damage=2;e.Effect="Push 2";break;
            case "prism":e.Intent=e.Second?"Ice cage":"Shard";e.Damage=2;e.Effect=e.Second&&Round%2==0?"Stun":"Freeze";break;
            case "tesla":e.Intent=e.Second?"Discharge":"Mist";e.Damage=e.Second?3:1;e.Effect=e.Second?"Conduct":"Water";break;
            case "shepherd":
                if(!e.Second&&Round%2==0&&Enemies.Exists(u=>u!=e&&u.Hp>0&&u.Hp<u.Max)){e.Intent="Rally";e.Effect="Repairs allies +2";return true;}
                e.Intent=e.Second?"Stampede":"Recall";e.Damage=e.Second?3:2;e.Effect="Push 2";break;
            case "atlasBot":
                if(Round%3==0&&AtlasStep(e,target))return true;
                e.Intent=e.Second?"Aftershock":Round%2==1?"Pile driver":"Fault line";e.Damage=e.Second?5:4;e.Effect="Push 2";break;
            case "mother":
                if(Enemies.Exists(u=>u.Hp==0)&&!rebuilt){e.Intent="Rebuild";e.Effect="Reboots a wreck";return true;}
                e.Intent=Round%2==0?"Incinerate":"Black tide";e.Damage=e.Second?3:2;e.Effect=Round%2==0?"Ignite":"Oil";break;
            case "choir":e.Intent=e.Second?"Dissonance":"Harmonics";e.Damage=3;e.Effect=e.Second&&Round%2==0?"Stun":"Conduct";break;
            case "pitch":e.Intent="Tar spray";e.Effect="Oil";e.Damage=1;break;
            case "brine":e.Intent=Round%2==1?"Flood":"Backwash";e.Effect=Round%2==1?"Water":"Push 2";e.Damage=1;break;
            case "arcjet":e.Intent="Fork";e.Effect="Conduct";e.Damage=2;break;
            case "flare":e.Intent="Fuse";e.Effect="Ignite";e.Damage=2;break;
            case "rime":e.Intent="Ice bloom";e.Effect=Round%3==0?"Stun":"Freeze";e.Damage=2;break;
            default:return false;
        }
        for(int i=0;i<49;i++){
            int a=Math.Abs(i%7-x),b=Math.Abs(i/7-y);
            bool hit;
            switch(e.Kind){
                case "bellow":hit=e.Second?a==b&&a<=2:b==0&&a<=1;break;
                case "sirocco":hit=e.Second?a+b<=2:a==0&&b<=2;break;
                case "prism":hit=e.Second?a==0&&b<=2||a==2&&b==0:a==b&&a<=1;break;
                case "tesla":hit=e.Second?a*b==0:a+b<=1;break;
                case "shepherd":hit=a+b==0||Distance(i,e.Cell)==1||e.Second&&a+b==1;break;
                case "atlasBot":hit=e.Second?(Round%2==1?a<=1&&b<=1:a*b==0||a==b&&a==1):Round%2==1?a+b<=1:a*b==0;break;
                case "choir":hit=a==b||i%7==x&&(Round%2==1)||e.Second&&b==0;break;
                case "mother":hit=Round%2==0?a*b==0||e.Second&&a==b&&a<=2:a+b<=2||e.Second&&a==2&&b==1;break;
                case "pitch":hit=a+b<=1;break;
                case "brine":hit=a==0||b==0&&a<=1;break;
                case "arcjet":hit=a==b&&a<=2;break;
                case "flare":hit=b==0&&a<=2;break;
                case "rime":hit=a==0&&b<=1;break;
                default:hit=a+b==0||Distance(i,e.Cell)==1;break;
            }
            if(hit&&!Blocked[i]&&!BehindWall(e.Cell,i))e.Danger.Add(i);
        }
        return true;
    }
    bool AtlasFree(Enemy e,int pos){
        if(pos<0||pos%7==6||pos/7==6)return false;
        foreach(int i in new[]{pos,pos+1,pos+7,pos+8})if(Blocked[i]||P==i||Ally(i)||Enemies.Exists(u=>e!=u&&u.Hp>0&&u.Cell==i))return false;
        return true;
    }
    bool AtlasStep(Enemy e,int target){
        int best=-1,score=100;
        foreach(int d in new[]{1,-1,7,-7}){
            int n=e.Cell+d;
            if(!AtlasFree(e,n))continue;
            int cost=Math.Abs(n%7-target%7)+Math.Abs(n/7-target/7);
            if(cost<score){score=cost;best=n;}
        }
        if(best<0)return false;
        e.Intent="Advance";e.Effect="Fortress moves";e.Danger.Add(best);return true;
    }
    bool rebuilt;
    bool GuardianAction(){
        if(Acting.Kind=="atlasBot"&&Acting.Intent=="Advance"){
            Phase=2;previous=Acting.Cell;Timer=0;
            if(Acting.Danger.Count>0&&AtlasFree(Acting,Acting.Danger[0]))Acting.Cell=Acting.Danger[0];
            return true;
        }
        if(Acting.Intent!="Rebuild"&&Acting.Intent!="Rally")return false;
        Phase=2;Timer=0;previous=Acting.Cell;
        if(Acting.Intent=="Rally"){
            foreach(var e in Enemies)if(e!=Acting&&e.Hp>0)e.Hp=Math.Min(e.Max,e.Hp+2);
            reaction="Shepherd   /   Allies repaired +2";
        }else{
            var fallen=Enemies.Find(e=>e.Hp<=0);
            if(fallen!=null)for(int i=0;i<49;i++)if(!Blocked[i]&&!Occupied(i)&&i!=P){
                fallen.Cell=i;fallen.Hp=3;fallen.Burn=0;fallen.Stun=false;fallen.Danger.Clear();fallen.Damage=0;
                reaction="Mother Zero   /   "+fallen.Name+" rebuilt";rebuilt=true;break;
            }
        }
        return true;
    }
    void DrawGround(Canvas c,Dictionary<string,Sheet> art){
        if(Phase==3)return;
        for(int i=0;i<49;i++){
            if(barrier[i]>Round)c.Draw(art["barrier"],X(i),Y(i),barrier[i]-Round==1?1:0);
            else if(Ground[i]!=0)c.Draw(art["surface"],X(i),Y(i),Ground[i]-1,0,false,ThreatTile(i)==2?135:235);
        }
    }
    void DrawWarnings(Canvas c,Dictionary<string,Sheet> art){
        if(Phase==3)return;
        for(int i=0;i<49;i++){
            int risk=ThreatTile(i);
            if((risk==2||risk==5)&&(i==P||Ally(i)))c.Draw(art["surface"],X(i),Y(i),10);
            else if(risk==2||risk==5)c.Draw(art["surface"],X(i),Y(i),12);
            if(Phase==0&&Menu==Aim&&Unit!=null&&i==Target)c.Draw(art["surface"],X(i),Y(i),11);
        }
    }
}