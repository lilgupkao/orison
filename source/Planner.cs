using System;
using System.Collections.Generic;

sealed partial class Battle {
    // Project earlier enemies' spells in initiative order. Commit only the warning,
    // never the simulated damage, status or terrain.
    sealed class Cast {
        public readonly HashSet<int> spread=new HashSet<int>(), hits=new HashSet<int>();
        public bool boom;
    }
    Cast Forecast(int[] board,int el,Predicate<int> area,bool commit){
        var cast=new Cast();
        if(el==0)return cast;
        var spread=cast.spread;
        Action<int,int> put=(i,v)=>{board[i]=v;if(commit)expires[i]=Round+3;};
        for(int i=0;i<49;i++){
            if(!area(i)||Blocked[i])continue;
            int old=board[i];
            if(old==Mirror||old==Hill)continue;
            if(el==Water||el==Oil||el==Ice){
                if(el==Oil&&old==Fire)spread.Add(i);
                put(i,el);
            }else if(el==Fire&&old==Ice)put(i,Water);
            else if(el==Fire&&(old==Grass||old==Oil)||el==Spark&&old==Water)spread.Add(i);
        }
        var queue=new Queue<int>(spread);
        while(queue.Count>0){
            int i=queue.Dequeue();cast.hits.Add(i);
            bool oil=board[i]==Oil;cast.boom|=oil;
            foreach(int d in adjacent){
                int j=i+d;if(j<0||j>=49||Distance(i,j)!=1)continue;
                if(oil&&!Blocked[j])cast.hits.Add(j);
                if((el==Spark?board[j]==Water:board[j]==Oil||board[j]==Grass)&&spread.Add(j))queue.Enqueue(j);
            }
        }
        foreach(int i in spread)put(i,el==Spark?Spark:Fire);
        return cast;
    }
    static readonly int[] adjacent={-7,1,7,-1};
    int HeroScore(int cell,Enemy actor,int[] board,Cast cast,int source){
        int value=cast.hits.Contains(cell)?(cast.boom?32:26):0;
        if(!actor.Danger.Contains(cell))return value;
        value+=12+actor.Damage*3;
        if(actor.Effect=="Push 2"){
            int dx=Math.Sign(cell%7-source%7),dy=Math.Sign(cell/7-source/7);
            for(int d=1;d<=2;d++){
                int j=Cell(cell%7+dx*d,cell/7+dy*d);
                if(j<0)break;
                if(board[j]==DropOff){value+=18;break;}
                if(Blocked[j]||Occupied(j)||P==j)break;
                if(board[j]==Fire){value+=24;break;}
            }
        }
        return value;
    }
    void Coordinate(){
        int[] projected=(int[])Ground.Clone();
        foreach(var e in Enemies){
            e.Splash.Clear();e.PushFrom=-1;
            if(e.Hp<=0||e.Stun||e.Damage==0)continue;
            int el=EnemyElement(e);
            if(e.Captain||e.Kind=="pitch"||e.Kind=="flare"||e.Kind=="brine"||e.Kind=="arcjet"||e.Kind=="rime"||
               e.Kind=="shepherd"||e.Kind=="mother"||e.Kind=="choir"){
                int prey=Threat(e.Cell),best=int.MinValue,target=prey;
                bool chain=Enemies.Exists(other=>other.Hp>0&&!other.Stun&&Enemies.IndexOf(other)>Enemies.IndexOf(e)&&
                    (el==Oil&&EnemyElement(other)==Fire||el==Water&&EnemyElement(other)==Spark));
                for(int i=0;i<49;i++){
                    if(Blocked[i])continue;
                    e.Danger.Clear();ExpeditionIntent(e,i,Distance(e.Cell,i));
                    int source=e.Effect=="Push 2"&&i!=prey?i:e.Cell;
                    var scratch=(int[])projected.Clone();
                    var cast=Forecast(scratch,el,e.Danger.Contains,false);
                    int score=HeroScore(P,e,projected,cast,source);
                    foreach(var bot in Party)if(bot.Hp>0)score+=HeroScore(bot.Cell,e,projected,cast,source);
                    foreach(var bot in Enemies)if(bot.Hp>0&&Touches(bot,cast.hits.Contains))score-=19;
                    if(chain){
                        foreach(int j in e.Danger)if(scratch[j]==el){
                            if(j==P||Ally(j))score+=15;
                            if(el==Oil&&EnemyAt(j))score-=6;
                            foreach(int d in adjacent)if(j+d>=0&&j+d<49&&Distance(j,j+d)==1){
                                if(el==Oil&&(j+d==P||Ally(j+d)))score+=3;
                                if(projected[j+d]==el)score+=2;
                            }
                        }
                    }
                    score=score*10-Distance(i,prey);
                    if(score>best){best=score;target=i;}
                }
                e.Danger.Clear();ExpeditionIntent(e,target,Distance(e.Cell,target));
                if(e.Effect=="Push 2"&&target!=prey)e.PushFrom=target;
            }
            var forecast=Forecast(projected,el,e.Danger.Contains,false);
            e.Splash.UnionWith(forecast.hits);
        }
    }
    void RefreshWarnings(){
        int[] projected=(int[])Ground.Clone();
        foreach(var e in Enemies){
            e.Splash.Clear();
            if(e.Hp>0&&!e.Stun&&e.Damage>0)
                e.Splash.UnionWith(Forecast(projected,EnemyElement(e),e.Danger.Contains,false).hits);
        }
    }
}