using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
static partial class WorkshopChecks {
    static void Panorama(World w,string name){
        using(var c=new Canvas(592,332)){w.Draw(c);c.Save("checks/"+name+".png",2);}
    }
    static void Mechanics(World w){
        var caster=new Battle(true,false,17){Staff=true,OwnStaff=true};
        caster.Choose(1);caster.Choose(0);caster.Choose(17);
        Check(caster.Ground[17]==Battle.Water&&caster.Foe==6,"staff tide");
        var ram=new Companion{Tool=5,Active=true,Hp=4};
        var b=new Battle(true,false,25);
        b.Deploy(new List<Companion>{ram});b.Traps.Add(18);b.Choose(2);b.Tick(.65);b.Choose(1);b.Choose(25);b.Tick(.4);
        Check(b.Foe==1&&b.E==18&&b.Traps.Count==0,"push trap combo");
        b=new Battle(true,false,25);
        b.Deploy(new List<Companion>{ram});b.Ground[18]=Battle.DropOff;b.Blocked[18]=true;
        b.Choose(2);b.Tick(.65);b.Choose(1);b.Choose(25);b.Tick(.4);
        Check(b.Foe==4&&b.E==25,"cliff impact");
        b=new Battle(true,false,17);b.Ground[24]=Battle.Mirror;
        b.Deploy(new List<Companion>{new Companion{Tool=0,Active=true,Hp=4}});
        b.Choose(2);b.Tick(.65);b.Choose(1);b.Choose(24);b.Tick(.4);Check(b.Foe==6,"reflected beam");
        b=new Battle(true,false,17);b.Ground[24]=Battle.Metal;b.Blocked[24]=true;
        b.Deploy(new List<Companion>{new Companion{Tool=0,Active=true,Hp=4}});
        b.Party[0].Cell=38;b.Choose(2);b.Tick(.65);b.Choose(1);b.Choose(17);Check(b.Phase==0,"laser blocked");
        b=new Battle(true,false,3);b.Ground[31]=Battle.Hill;b.Choose(1);b.Choose(0);b.Choose(3);Check(b.Foe==6,"raised reach");
        b=new Battle(true,false,17);b.Ground[16]=b.Ground[17]=Battle.Grass;b.React(Battle.Fire,i=>i==16);
        Check(b.Foe==6&&b.Ground[17]==Battle.Fire,"burning grass");
        b=new Battle(true,false,17);
        b.Deploy(new List<Companion>{new Companion{Tool=3,Active=true,Hp=4},new Companion{Tool=2,Active=true,Hp=4}});
        b.Party[1].Cell=24;b.Choose(2);b.Tick(.65);b.Choose(1);b.Choose(17);b.Tick(.38);b.Tick(.39);b.Choose(1);b.Choose(17);b.Tick(.4);
        Check(b.Foe==4&&b.Enemies[0].Stun,"paired water shock");
        var group=w.missions.Find(g=>g.Kind=="atlasBot");
        b=new Battle(true,false,group);
        b.Deploy(new List<Companion>{new Companion{Tool=0,Active=true,Hp=4},new Companion{Tool=1,Active=true,Hp=4}});
        for(int n=0;n<2000&&b.Phase!=3;n++){
            if(b.Phase==0){
                if(!b.Moved&&b.Danger.Contains(b.Unit==null?b.P:b.Unit.Cell)){
                    int option=-1;
                    for(int k=48;k>=0;k--)if(b.Step(k)&&!b.Danger.Contains(k)&&(k%7==b.E%7||k%7==b.E%7+1))option=k;
                    if(option>=0){b.Choose(0);b.Choose(option);continue;}
                }
                if(b.Unit==null){
                    if(!b.Danger.Contains(b.P)){b.Choose(1);b.Choose(0);b.Choose(b.Target);}
                    if(b.Phase==0){b.Cancel();b.Cancel();b.Choose(2);}
                }else{
                    if(b.Danger.Contains(b.Unit.Cell))b.Choose(2);else{b.Choose(1);int aim=b.E;
                    if(b.Unit.Tool==1&&aim%7!=b.Unit.Cell%7)aim++;b.Choose(aim);}
                    if(b.Phase==0){b.Cancel();b.Choose(2);}
                }
            }
            b.Tick(.025);
        }
        Check(b.Win,"complete Atlas fight "+b.Round+" "+b.Hp+" "+b.Foe+" "+b.E+" "+b.P);
        File.WriteAllText("checks/atlas-victory.txt","Atlas cleared by manual command simulation in "+b.Round+" rounds.");
        foreach(var g in w.missions){
            if(g.Kind=="shepherd"){
                b=new Battle(true,false,g);b.Enemies[1].Hp=1;b.Choose(2);for(int t=0;t<400;t++)b.Tick(.01);
                b.Choose(2);b.Tick(.65);Check(b.Enemies[1].Hp==3,"rally heals");
            }
            if(g.Kind=="mother"){
                b=new Battle(true,false,g);b.Enemies[1].Hp=0;b.Choose(2);for(int t=0;t<400;t++)b.Tick(.01);
                b.Choose(2);b.Tick(.65);Check(b.Enemies[1].Hp==3,"mother reboot");
            }
        }
    }
    static void Travel(World w,int r,int z){
        var t=w.scenery.Find(u=>u.Art.Name=="station"&&u.Row==r);
        w.PlaceHero(t.X,t.Y+10);w.FieldKey(Keys.E);
        Check(w.Zone==z,"transport "+r+" "+w.hero.X+" "+w.hero.Y);
        Tick(w,250);
    }
    static void Routes(World w,int z){
        int h=World.Height/6,width=World.Width/6;
        bool[] seen=new bool[h*width];var q=new Queue<int>();
        int start=44*width+59;q.Enqueue(start);seen[start]=true;
        while(q.Count>0){
            int n=q.Dequeue();
            foreach(int delta in new[]{-1,1,-width,width}){
                int i=n+delta;
                if(i<0||i>=seen.Length||seen[i])continue;
                int x=i%width*6+z*5000,y=i/width*6;
                if(!w.Open(x,y))continue;
                seen[i]=true;q.Enqueue(i);
            }
        }
        var missed=new List<string>();
        foreach(var o in w.scenery){
            string n=o.Art.Name;
            if(o.X/5000!=z||!(o.Hostile||n=="sites"||n=="camp"||n=="folk"||n=="mine"||n=="station"))continue;
            bool ok=false;
            for(int u=-2;u<=2;u++)for(int v=-2;v<=2;v++){
                int i=((o.Y+3)/6+v)*width+(o.X-z*5000+3)/6+u;
                if(i>=0&&i<seen.Length&&seen[i])ok=true;
            }
            if(!ok)missed.Add(n+" "+o.X+","+o.Y);
        }
        Check(missed.Count==0,"unreachable "+string.Join(" | ",missed));
    }
    public static void Expedition(){
        var w=new World(42);
        Systems(new World(42));Mechanics(w);Image(w,"rover");Travel(w,0,1);
        Image(w,"ochre");Panorama(w,"tin-market");Tick(w,220);Image(w,"market-close");w.PlaceHero(5200,229);Tick(w,240);Image(w,"windmill");
        var npc=w.scenery.Find(o=>o.X>5000&&o.Art.Name=="folk");
        w.PlaceHero(npc.X+19,npc.Y+8);Tick(w,110);w.FieldKey(Keys.E);
        Check(w.Panel==7,"outfitter opens");Tick(w,50);Image(w,"outfitter");w.FieldKey(Keys.Enter);
        Check(w.Bag[22]==0,"no overspending");w.credits=35;w.FieldKey(Keys.Enter);
        Check(w.Equipped(22)&&w.credits==3,"weapon equipped");
        w.credits=51;w.FieldKey(Keys.Down);w.FieldKey(Keys.Right);Check(w.purchase==4,"shop grid");
        w.FieldMouse(w.tradeLeft+42,w.tradeTop+25,false);Check(w.purchase==5&&w.Bag[33]==0,"shop hover");
        Image(w,"shop-hover");
        using(var view=new Canvas(216,122))
        using(var picture=new Bitmap(1280,720))
        using(var pen=Graphics.FromImage(picture)){
            w.Draw(view);view.Present(pen,6,1280,720,true);w.Overlay(pen,1280,720,view,6);
            Check(w.tradeTop>=24&&w.tradeTop+53<129,"zoomed shop bounds");
            picture.Save("checks/shop-zoom.png",System.Drawing.Imaging.ImageFormat.Png);
        }
        w.FieldMouse(w.tradeLeft+42,w.tradeTop+25,true);
        Check(w.Equipped(33)&&w.credits==3,"storm staff equipped");w.FieldKey(Keys.Escape);
        w.FieldKey(Keys.E);
        var pad=new Controller();
        Action<int,PadKey> tap=(hat,key)=>pad.Update(PadState.Read(PadType.Xbox,0,0,0,hat,key),null,.017,true,w);
        tap(-1,0);tap(4,0);tap(-1,0);tap(2,0);tap(-1,0);Check(w.purchase==4,"gamepad shop navigation");
        tap(-1,PadKey.Back);Check(w.Panel==0,"exit shop");
        var ore=w.scenery.Find(o=>o.Art.Name=="mine");
        w.PlaceHero(ore.X,ore.Y);w.FieldKey(Keys.E);Check(w.Bag[24]==1&&!w.scenery.Contains(ore),"copper");
        w.Survey(5230,185,280,170);w.FieldKey(Keys.M);Image(w,"ochre-map");w.FieldKey(Keys.M);
        Travel(w,2,2);Image(w,"underworks");Panorama(w,"relay-hall");w.PlaceHero(10394,273);Tick(w,270);Image(w,"vault-door");w.PlaceHero(10266,359);Tick(w,210);Image(w,"night-camp");w.PlaceHero(10974,701);Tick(w,240);Image(w,"safehouse");Check(w.Indoors!=null,"hidden shelter");
        foreach(var node in w.scenery.FindAll(a=>a.Art.Name=="mine"&&a.X>10000&&a.X<10550&&a.Y<450)){
            w.PlaceHero(node.X+8,node.Y+4);Tick(w,120);
            if(node.Row==4)Image(w,"salt-seam");
            int qty=w.Bag[24+node.Row];w.FieldKey(Keys.E);
            Check(w.Bag[24+node.Row]==qty+1,"mine picked "+node.Row);
        }
        var relays=w.scenery.FindAll(o=>o.Art.Name=="station"&&o.Row==4);
        foreach(int k in new[]{2,1,0,2}){w.PlaceHero(relays[k].X,relays[k].Y+6);w.FieldKey(Keys.E);}
        Check(w.sequence==3,"circuit");
        w.Survey(10230,185,280,170);w.SaveJournal("checks/field-exp.dat");
        Check(w.SaveTrip("checks/expeditions.sav"),"new save");
        var loaded=World.ContinueTrip("checks/expeditions.sav");loaded.ReadJournal("checks/field-exp.dat");
        Check(loaded.Equipped(33)&&loaded.Zone==2&&loaded.credits==3&&loaded.Bag[24]==2&&loaded.Bag[28]==2&&loaded.sequence==3&&loaded.Known(10355,260),"underground restore");
        Travel(loaded,3,1);Check(loaded.Known(5355,260),"map persists");
        Travel(loaded,1,0);
        if(File.Exists("stillmere.sav")){
            var old=World.ContinueTrip("stillmere.sav");
            using(var r=new BinaryReader(File.OpenRead("stillmere.sav"))){
                r.ReadInt32();r.ReadInt32();int x=r.ReadInt32(),y=r.ReadInt32();Check(old.hero.X==x&&old.hero.Y==y,"original save");
            }
        }
        foreach(var g in w.missions){
            var trial=new Battle(true,false,g);Check(!trial.Blocked[31],"valid entry");
            foreach(var e in trial.Enemies)Check(!trial.Blocked[e.Cell],"safe spawn");
            trial.Choose(2);for(int i=0;i<650;i++)trial.Tick(.01);
            Check(trial.Hp==12&&trial.Phase==0&&trial.Round==2,"guard in "+g.Kind);
        }
        var pack=w.missions.Find(g=>g.Kind=="pitch"&&g.x<10000);
        w.PlaceHero(pack.walker.X,pack.walker.Y);Tick(w,125);
        var game=w.Fight;Check(game!=null,"approach");
        game.Deploy(new List<Companion>{new Companion{Tool=3,Serial=1,Hp=4,Active=true},new Companion{Tool=2,Serial=2,Hp=4,Active=true}});
        game.Choose(2);Tick(w,80);game.Choose(1);Image(w,"element-aim");
        int cell=game.Unit.Cell-7;
        game.Mouse(125+Battle.X(cell)-Battle.CX,95+Battle.Y(cell)-Battle.CY,true);
        Tick(w,80);Check(game.Ground[cell]==Battle.Water,"water on empty tile");
        game.Choose(2);Tick(w,100);Image(w,"oil");
        var b=new Battle(true,false,17);
        b.React(Battle.Oil,i=>i==17||i==18);b.React(Battle.Fire,i=>i==18);
        Check(b.Foe==5&&b.Ground[17]==Battle.Fire,"connected explosion");
        b.React(Battle.Water,i=>i==17||i==18);b.React(Battle.Spark,i=>i==18);
        Check(b.Enemies[0].Stun&&b.Foe==3,"conduction");
        b=new Battle(false,false,24);b.React(Battle.Ice,i=>i==24);
        b.Choose(1);b.Choose(0);b.Choose(24);Check(b.Foe==2,"shatter");
        foreach(string kind in new[]{"bellow","sirocco","prism","tesla","atlasBot","mother","choir","shepherd"}){
            var g=loaded.missions.Find(a=>a.Kind==kind);
            loaded.PlaceHero(g.walker.X,g.walker.Y);Tick(loaded,122);Check(loaded.Fight!=null,"boss entry "+kind);
            Image(loaded,kind+"-battle");
            var fight=loaded.Fight;
            Duel(fight);Tick(loaded,390);
            Check(g.cleared&&loaded.Fight==null,"boss win "+kind);
        }
        for(int i=29;i<=32;i++)Check(loaded.Bag[i]==1,"signature part");
        Routes(w,1);Routes(w,2);
        File.WriteAllText("checks/expeditions.txt","PASS "+w.missions.Count+" encounters, 4 guardians, two-way transit, market, relays, path reachability, materials, camp save, survey, ground aim, oil, conduct and shatter.");
    }
}