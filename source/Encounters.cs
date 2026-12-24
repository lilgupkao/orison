using System;
using System.Collections.Generic;

sealed partial class World {
    public sealed class Group {
        public int x,y,f,v;
        public Thing walker,archer;
        public string Kind="fotia";
        public bool cleared,waitForExit;
        public double respawnAt;
        public bool[] blocked=new bool[49];
        public int X(int cell){return x+Battle.X(cell)-Battle.CX;}
        public int Y(int cell){return y+Battle.Y(cell)-Battle.CY;}
        public sealed class Member {public Thing unit;public int cell;}
        public readonly List<Member> members=new List<Member>();
        public bool Nearby(double px,double py){
            foreach(var m in members)if(Near(m.unit.x,m.unit.y,m.unit.Art.Name,px,py,0))return true;
            return false;
        }
        public static bool Near(double x,double y,string kind,double px,double py,int margin){
            int radius=kind=="vesper"?6:kind=="tusk"?2:kind=="mantle"||kind=="orb"?4:3;
            return Length(x-px,(y-py)*2)<=radius*Math.Sqrt(512)*Battle.AlertScale+margin;
        }
    }
    public readonly List<Group> Groups=new List<Group>();
    Group encounter;
    public double Curtain;
    public bool Leaving;
    public bool Switching {get{return Curtain>0;}}
    public bool Entering {get{return Switching&&!Leaving;}}
    public void Spawn(int seed){
        var dice=new Random(seed);
        Register(new Group{x=Battle.CX,y=Battle.CY,f=17,v=10});
        int[,] regions={{190,191},{400,159},{598,179},{844,242},{888,409},{172,349},{483,648},{947,614}};
        int[] roles={1,2,3,3,1,2,3,3};
        for(int j=roles.Length-1;j>0;j--){int k=dice.Next(j+1),a=roles[j];roles[j]=roles[k];roles[k]=a;}
        for(int n=0;n<roles.Length;n++){
            Group best=null;int high=0;
            for(int t=0;t<45;t++){
                var g=new Group{x=regions[n,0]+dice.Next(-70,71),y=regions[n,1]+dice.Next(-49,50),f=-1,v=-1};
                if(g.x<127||g.x>955||g.y<100||g.y>686||!Open(g.x,g.y))continue;
                // Keep the narrow bridge, gate and the approach to the first clearing free.
                if(Length(g.x-292,(g.y-469)*2)<204||Length(g.x-412,(g.y-409)*2)<204)continue;
                if(Length(g.x-677,(g.y-346)*2)<193||Length(g.x-838,(g.y-361)*1.65)<170)continue;
                if(Length(g.x-576,(g.y-396)*1.55)<222||Groups.Exists(u=>Length(g.x-u.x,(g.y-u.y)*1.5)<179))continue;
                int score=0;
                for(int i=0;i<49;i++){
                    g.blocked[i]=!Open(g.X(i),g.Y(i));
                    if(!g.blocked[i])score++;
                }
                if(score<28||score<=high||g.blocked[Battle.Start]||g.blocked[24])continue;
                // Only spawn on the connected part of the board reached from the player's cell.
                bool[] seen=new bool[49];
                var queue=new Queue<int>();
                queue.Enqueue(Battle.Start);seen[Battle.Start]=true;score=0;
                while(queue.Count>0){
                    int tile=queue.Dequeue();score++;
                    for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++){
                        int cell=Battle.Cell(tile%7+dx,tile/7+dy);
                        if(cell>=0&&!seen[cell]&&!g.blocked[cell]){seen[cell]=true;queue.Enqueue(cell);}
                    }
                }
                if(score<28||score<=high)continue;
                for(int i=0;i<49;i++)g.blocked[i]=!seen[i];
                var cells=new List<int>();
                foreach(int i in new[]{9,10,11,15,16,17,18,19,23,25,26,29,33})
                    if(!g.blocked[i])cells.Add(i);
                if(cells.Count<3)continue;
                if((roles[n]&1)!=0){
                    g.f=cells[dice.Next(cells.Count)];cells.Remove(g.f);
                }
                if((roles[n]&2)!=0)g.v=cells[dice.Next(cells.Count)];
                high=score;best=g;
            }
            if(best!=null)Register(best);
        }
    }
    static readonly string[] units={"rook","orb","tusk","mantle","reaver"};
    void AddPatrol(int[] mark,int index,Random patrolDice){
        var g=new Group{x=mark[0],y=mark[1],f=-1,v=-1};
        int[] homes={3,4,1,0,1,2,3,0};
        int type=index<units.Length?index:patrolDice.Next(3)==0?patrolDice.Next(units.Length):homes[mark[2]];
        g.Kind=units[type];
        for(int i=0;i<49;i++)g.blocked[i]=!Open(g.X(i),g.Y(i));
        if(g.blocked[Battle.Start])return;
        var choices=new List<int>();
        foreach(int i in new[]{10,16,17,18,23,24,25,29,33}){
            if(g.blocked[i])continue;
            // A clear route from the entry square for every patrol.
            int x=i%7,y=i/7;
            while((x!=3||y!=4)&&!g.blocked[y*7+x]){x+=Math.Sign(3-x);y+=Math.Sign(4-y);}
            if(x==3&&y==4)choices.Add(i);
        }
        if(choices.Count==0)return;
        g.f=choices[patrolDice.Next(choices.Count)];
        if(type!=2&&index%3==1){
            var far=new List<int>();
            foreach(int i in new[]{8,9,10,11,12,15,19,22,26})
                if(!g.blocked[i]&&i!=g.f)far.Add(i);
            if(far.Count>0)g.v=far[patrolDice.Next(far.Count)];
        }
        // Keep the original patrol RNG sequence and positions for existing saves.
        if(index%8==5)g.Kind="kiln";
        if(index%8==6)g.Kind="warden";
        Register(g);
    }
    static readonly string[] enemyTypes={"fotia","vesper","rook","orb","tusk","mantle","reaver","kiln","warden"};
    void AddMember(Group g,string kind,int cell){
        var unit=Place(kind,g.X(cell),g.Y(cell),0);
        unit.Hostile=true;
        g.members.Add(new Group.Member{cell=cell,unit=unit});
        if(kind=="vesper"){g.v=cell;g.archer=unit;}
        else if(g.walker==null){g.Kind=kind;g.f=cell;g.walker=unit;}
    }
    void Register(Group g){
        if(g.f>=0)AddMember(g,g.Kind,g.f);
        if(g.v>=0)AddMember(g,"vesper",g.v);
        Groups.Add(g);
    }
    // Roll after camp placement with a separate random stream. Existing save
    // coordinates, patrol indices and camp sites stay stable on reload.
    void Reinforce(){
        var dice=new Random(tripSeed^0x54a31b);
        var patrols=Groups.GetRange(1,Groups.Count-1);
        int large=patrols.Count*2/5;
        // Leave a lone archer and a lone walker available on every map.
        patrols.Remove(patrols.Find(g=>g.walker==null));
        patrols.Remove(patrols.Find(g=>g.archer==null));
        large=Math.Min(large,patrols.Count);
        for(int j=0;j<large;j++){
            int index=dice.Next(patrols.Count);
            var g=patrols[index];patrols.RemoveAt(index);
            int size=j%2==0?3:4;
            var pool=new List<string>(enemyTypes);
            foreach(var m in g.members)pool.Remove(m.unit.Art.Name);
            var open=new List<int>{Battle.Start};
            for(int n=0;n<open.Count;n++){
                int a=open[n];
                for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++){
                    int b=Battle.Cell(a%7+dx,a/7+dy);
                    if(b>=0&&!g.blocked[b]&&!open.Contains(b))open.Add(b);
                }
            }
            open.RemoveAll(i=>i/7>3||g.members.Exists(m=>m.cell==i)||
                !Open(g.X(i),g.Y(i))||Homes.Exists(h=>Math.Abs(h.x-g.X(i))<88&&Math.Abs(h.y-g.Y(i))<48));
            while(g.members.Count<size&&pool.Count>0){
                int k=dice.Next(pool.Count);
                string kind=pool[k];pool.RemoveAt(k);
                int best=-1,score=-1;
                foreach(int i in open){
                    int x=g.X(i),y=g.Y(i);
                    if(camps.Exists(c=>Group.Near(x,y,kind,c.X,c.Y,64))||
                       Group.Near(x,y,kind,576,396,65)||
                       Groups.Exists(u=>u!=g&&u.members.Exists(m=>Group.Near(x,y,kind,m.unit.X,m.unit.Y,5)||Group.Near(m.unit.X,m.unit.Y,m.unit.Art.Name,x,y,5))))continue;
                    int spacing=70;
                    foreach(var m in g.members)
                        spacing=Math.Min(spacing,Math.Abs(x-m.unit.X)+Math.Abs(y-m.unit.Y));
                    int rank=spacing+dice.Next(40);
                    if(rank>score){best=i;score=rank;}
                }
                if(best<0)continue;
                AddMember(g,kind,best);open.Remove(best);
            }
        }
    }
    void WatchGroups(){
        foreach(Group group in System.Linq.Enumerable.Concat(Groups,System.Linq.Enumerable.Concat(missions,scouts))){
            if(group.Kind=="mother"&&sequence<3){if(group.Nearby(hero.x,hero.y))Notice("Core locked   /   Reset all three relays by the lift");continue;}
            if(group.cleared)continue;
            if(group.respawnAt>0){
                if(clock<group.respawnAt)continue;
                group.respawnAt=0;
                foreach(var m in group.members)scenery.Add(m.unit);
                // A player still in the clearing should not be pulled into a fight on respawn.
                group.waitForExit=group.Nearby(hero.x,hero.y);
            }
            foreach(var m in group.members)m.unit.Frame=(int)(clock*(m.unit==group.archer?6:5))%8;
            if(!group.Nearby(hero.x,hero.y)){group.waitForExit=false;continue;}
            if(Indoors==null&&!Switching&&!Cutting&&!group.waitForExit){
                encounter=group;Leaving=false;Curtain=.001;Sound.Play("alert");break;
            }
        }
    }
    bool EncounterTick(double dt){
        if(Switching){
            double old=Curtain;Curtain+=dt/(Leaving?.72:1.06);
            if(old<.5&&Curtain>=.5){
                if(!Leaving){
                    Fight=new Battle(spear,armor,encounter);
                    Fight.Potions=Bag[6];Fight.Snares=Bag[7];StartParty();
                }else{
                    staff=Fight.Staff;spear=Fight.Spear;armor=Fight.Armor;
                    Bag[6]=Fight.Potions;Bag[7]=Fight.Snares;
                    encounter.cleared=Fight.Win;
                    if(Fight.Win||Fight.Escaped)PlaceHero(encounter.X(Fight.P),encounter.Y(Fight.P));
                    else PlaceHero(576,396);
                    if(Fight.Escaped){
                        foreach(var m in encounter.members)scenery.Remove(m.unit);
                        encounter.respawnAt=clock+rng.Next(300,601);
                    }else if(Fight.Win){
                        foreach(var m in encounter.members){
                            var enemy=m.unit;
                            enemy.Row=3;enemy.Frame=7;
                        }
                    }
                    ReturnParty();Fight=null;encounter=null;
                    camX=hero.x;camY=hero.y-7;vx=vy=0;
                }
            }
            if(Curtain>=1)Curtain=0;
            return true;
        }
        if(Fight==null)return false;
        int phase=Fight.Phase;
        Fight.Tick(dt);
        if(Fight.Phase!=phase||Fight.Phase==2&&Fight.Timer==0){
            if(Fight.Phase==2)Sound.Play(Fight.Damage==0?"open":"strike");
            if(Fight.Phase==4)Sound.Play(Fight.Fired?"laser":"guard");
            if(Fight.Phase==3)Sound.Play(Fight.Win?"win":"alert");
        }
        if(Fight.Done){Leaving=true;Curtain=.001;}
        return true;
    }
}