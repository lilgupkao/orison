using System;
using System.IO;
using System.Collections.Generic;

static partial class WorkshopChecks {
    static void Patrols(){
        const int seed=42;
        var w=new World(seed);
        var counts=new int[5];
        var kinds=new HashSet<string>();
        foreach(var g in w.Groups){
            counts[g.members.Count]++;
            var cells=new HashSet<int>();
            var types=new HashSet<string>();
            foreach(var m in g.members){
                Check(cells.Add(m.cell)&&m.cell!=Battle.Start&&!g.blocked[m.cell],"enemy cell");
                Check(types.Add(m.unit.Art.Name)&&World.SalvagePool.ContainsKey(m.unit.Art.Name),"unique roster");
                if(g.members.Count>=3)kinds.Add(m.unit.Art.Name);
            }
        }
        Check(counts[1]>0&&counts[2]>0&&counts[3]>0&&counts[4]>0&&kinds.Count==9,"party distribution");
        // Put four opponents at the ends of two crossing lanes.
        var squad=w.Groups.Find(g=>g.members.Count==4);
        var trial=new Battle(true,false,squad);
        trial.Blocked=new bool[49];
        var pike=new Companion{Tool=1,Hp=4,Active=true};
        int[] lanes={17,21,26,38};
        for(int j=0;j<4;j++)trial.Enemies[j].Cell=lanes[j];
        trial.Deploy(new List<Companion>{pike});pike.Cell=24;
        trial.Choose(2);trial.Tick(.7);
        trial.Choose(3);Check(trial.Hint().Contains("4 targets"),"pike target count");
        trial.Choose(trial.Target);trial.Tick(.42);
        foreach(var e in trial.Enemies)Check(e.Hp==e.Max-3&&e.Stun,"four-way pike hit");
        for(int step=0;step<450;step++)trial.Tick(.01);
        Check(trial.Round==2&&trial.Strikes==0&&trial.Enemies.TrueForAll(e=>!e.Stun),"independent stun expiry");
        trial=new Battle(true,false,squad);
        int[] line={24,17,10,30};
        for(int j=0;j<4;j++)trial.Enemies[j].Cell=line[j];
        trial.Choose(1);trial.Choose(0);trial.Choose(24);
        for(int j=0;j<4;j++)Check(trial.Enemies[j].Hp==trial.Enemies[j].Max-(j==3?0:2),"three-tile spear");
        foreach(int size in new[]{4,3}){
            var g=w.Groups.Find(a=>a.members.Count==size&&(size==3||a.archer!=null));
            Check(g!=null,"mixed patrol");
            foreach(var q in w.Groups)q.cleared=q!=g;
            var scout=g.members[size-1].unit;
            w.PlaceHero(scout.x,scout.y);Tick(w,120);
            var b=w.Fight;
            Check(b!=null&&b.Enemies.Count==size,"last member starts battle");
            var team=new List<Companion>{new Companion{Tool=4,Serial=1,Active=true,Hp=4},new Companion{Tool=1,Serial=2,Active=true,Hp=4}};
            b.Deploy(team);
            Check(b.Party.Count==2,"crew deploys with large group");
            int max=0;
            foreach(var e in b.Enemies)max+=e.Max;
            Check(!b.CanEscape&&max==b.EnemyHp&&b.EscapeHp==max/2,"group escape threshold");
            Image(w,"patrol-"+size);
            for(int n=0;n<3;n++){b.Choose(2);Tick(w,75);}
            Tick(w,350);
            Check(b.Hp==12&&b.Round==2&&b.Phase==0,"entire enemy round");
            var before=(int[])w.Bag.Clone();
            int[] cross={24,30,32,38};
            for(int j=0;j<size;j++){var e=b.Enemies[j];e.Cell=cross[j];e.Hp=1;}
            Check(b.CanEscape,"combined escape threshold");
            b.Choose(1);b.Choose(1);b.Choose(24);
            Check(b.EnemyHp==0,"sweep hits every unit");
            Tick(w,343);
            Check(w.Fight==null&&g.cleared,"cleared patrol");
            var rewards=w.scenery.FindAll(o=>o.Wait>0&&(o.Art.Name=="parts"||o.Art.Name=="items"));
            Check(rewards.Count==size,"no bonus drops");
            for(int i=0;i<size;i++){
                var item=rewards[i];
                int id=item.Frame+(item.Art.Name=="parts"?13:0);
                Check(Array.IndexOf(World.SalvagePool[g.members[i].unit.Art.Name],id)>=0,"type-specific loot");
                before[id]++;
            }
            Image(w,"loot-"+size);
            Tick(w,300);
            for(int i=0;i<before.Length;i++)Check(w.Bag[i]==before[i],"exact reward count");
        }
        var pack=w.Groups.Find(q=>q.members.Count==4);
        pack.cleared=false;
        w.PlaceHero(pack.walker.x,pack.walker.y);Tick(w,120);
        var battle=w.Fight;
        var bag=(int[])w.Bag.Clone();
        foreach(var e in battle.Enemies)e.Hp=1;
        battle.Enemies[0].Hp=0;
        battle.Choose(5);battle.Choose(0);Tick(w,100);
        Check(pack.respawnAt>0&&!pack.members.Exists(m=>w.scenery.Contains(m.unit)),"remove all after escape");
        Check(w.SaveTrip("checks/patrols.sav"),"patrol save");
        var loaded=World.ContinueTrip("checks/patrols.sav");
        var saved=loaded.Groups[w.Groups.IndexOf(pack)];
        Check(saved.members.Count==4&&saved.respawnAt>0,"restore group timer");
        for(int n=0;n<4;n++)Check(pack.members[n].unit.Art.Name==saved.members[n].unit.Art.Name&&pack.members[n].cell==saved.members[n].cell,"restore formation");
        for(int i=0;i<bag.Length;i++)Check(bag[i]==loaded.Bag[i],"no escape loot");
        loaded.Tick(601,0,0,false);
        Check(saved.members.TrueForAll(m=>loaded.scenery.Contains(m.unit))&&!loaded.Switching,"safe group respawn");
        File.WriteAllText("checks/squads.txt","PASS seed 42 groups of 1/2/3/4 = "+string.Join("/",counts[1],counts[2],counts[3],counts[4])+
            ", 9 kinds, guard, sweep, three-target thrust, four-target stun, exact loot by type, escape, save and respawn.");
    }
}