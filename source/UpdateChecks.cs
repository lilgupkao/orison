using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

sealed partial class World {
    internal int Gains {get{return receipts.Count;}}
    internal void TestStorm(){stormTime=10;stormClock=6;}
    internal string TestNote {get{return notice;}}
    internal bool TestLab {get{return labPlan;}}
    internal void TestCrew(Companion bot){bot.Serial=++serial;Crew.Add(bot);licensed.Add(serial);}
    internal void TestPrism(){Bag[22]=1;edge[0]=12;forged[0]=true;}
    internal void TestStart(Battle b){Fight=b;StartParty();}
    internal void TestReturn(Battle b){Fight=b;encounter=Groups.Find(g=>g.Kind=="fotia"&&g.members.Count==1);}
}
static partial class WorkshopChecks {
    static Companion Rig(int t){return new Companion{Tool=t,Active=true,Hp=4,Serial=1};}
    static void Pause(Battle b){
        for(int i=0;i<1000&&b.Phase!=0&&b.Phase!=3;i++)b.Tick(.02);
    }
    static Battle Command(int cell,int tool,string kind="fotia"){
        var b=new Battle(true,false,cell,-1,null,kind);
        b.Deploy(new List<Companion>{Rig(tool)});b.Choose(2);Pause(b);return b;
    }
    public static void UpdatePass(){
        Directory.CreateDirectory("checks");
        string path="checks/update.txt";
        File.WriteAllText(path,"");
        Action<string> pass=msg=>File.AppendAllText(path,"PASS "+msg+Environment.NewLine);
        if(File.Exists("stillmere.sav")){
            var old=World.ContinueTrip("stillmere.sav");
            Check(old.TestNote=="Camp save restored","legacy trip");pass("existing save loaded");
        }
        var w=new World(42);
        w.TestPrism();KeysIn(w,Keys.I,Keys.E,Keys.Right,Keys.Enter,Keys.Left,Keys.Enter,Keys.I);
        Check(w.Equipped(8),"reed selected");var b=new Battle(true,false,17);w.TestStart(b);
        b.Choose(1);b.Choose(0);b.Choose(17);
        Check(b.Edge[0]==12&&b.Foe==6,"no prism spend");w.Fight=null;
        Check(w.SaveTrip("checks/reed.sav")&&World.ContinueTrip("checks/reed.sav").Equipped(8),"gear save");pass("Reed selected, charges kept, save round trip");
        b=new Battle(true,false,24){Hp=3};b.Deploy(new List<Companion>{Rig(4)});b.Ground[24]=Battle.Oil;b.Foe=5;
        b.Choose(1);b.Choose(0);b.Choose(24);Pause(b);
        for(int i=0;i<3000;i++)b.Tick(.025);
        Check(b.Unit!=null&&b.Round==1&&b.Phase==0,"manual turn hold");
        b.Choose(1);b.Mouse(125,95,false);
        var preview=b.Prediction();Check(preview.Hp==0&&preview.EnemyHp==0&&b.Hp==3&&b.Foe==3,"friendly fire preview");
        w.Fight=b;Image(w,"prediction");
        b.Mouse(276,144,true);Check(b.GuideOpen,"click elements");Image(w,"elements");
        b.Choose(24);b.Tick(10);Check(b.Hp==3&&b.Foe==3&&b.Menu==Battle.Aim,"paused while reading");
        b.Key(Keys.H);Check(!b.GuideOpen,"guide hotkey");
        var pad=new Controller();var state=new PadState{Type=PadType.Xbox};pad.Update(state,b,.01,true);
        state.Buttons=PadKey.Drop;pad.Update(state,b,.01,true);Check(b.GuideOpen,"guide X");
        state.Buttons=PadKey.Back;pad.Update(state,b,.01,true);Check(!b.GuideOpen&&b.Menu==Battle.Aim,"guide B");
        pass("guide opens and pauses, mouse, keyboard and simulated pad. Aim retained");
        b.Choose(24);Pause(b);
        Check(!b.Win&&b.Hp==0&&b.EnemyHp==0,"double ko");
        int cash=w.credits;w.TestReturn(b);Tick(w,360);Check(w.credits==cash&&w.Fight==null,"no loot");pass("manual wait 75s, predicted friendly fire, simultaneous KO is defeat, no credits");
        b=Command(17,6);b.Choose(1);b.Choose(24);Pause(b);
        Check(b.Blocked[24]&&b.Round==2,"wall");
        b.Choose(1);b.Choose(0);b.Choose(17);Check(b.Phase==0&&b.Foe==8,"spear cover");
        b=Command(17,0);b.Choose(1);b.Ground[b.Target]=Battle.Water;
        Check(b.Hint().Contains("Empty shot"),"water warning");pass("Bastion cover and empty shot over water");
        b=Command(18,0,"reflector");b.Choose(1);b.Mouse(157,79,false);
        b.Choose(18);b.Tick(.4);Check(b.Unit.Hp==2&&b.Foe==8,"reflect");
        b=Command(18,0,"jammer");b.Choose(1);b.Choose(18);Pause(b);Check(b.Party[0].Stunned,"jam");
        b=Command(18,0,"leech");b.Choose(1);b.Choose(18);Pause(b);Check(b.Party[0].Spent&&b.Foe==8,"drain");
        b=new Battle(true,false,18,-1,null,"hunter");var u=Rig(1);u.Hp=1;
        b.Deploy(new List<Companion>{Rig(2),u});Check(b.Danger.Contains(u.Cell),"hunter");pass("jam, reflection, drain, lowest HP");
        b=Command(17,1,"atlasBot");b.Choose(1);b.Key(Keys.Tab);b.Mouse(157,79,false);
        w.Fight=b;Image(w,"hardpoints");w.Fight=null;
        b.Choose(18);b.Tick(.4);Check(b.Guardian.Legs==0,"destroy leg");
        b=Command(18,1,"atlasBot");b.Choose(1);b.Mouse(306,42,true);b.Choose(18);b.Tick(.4);Check(b.Guardian.Plates==0,"core open");pass("boss targeting via keyboard and mouse");
        w=new World(42);w.TestCrew(Rig(0));for(int j=12;j<29;j++)w.Bag[j]=20;
        Visit(w);KeysIn(w,Keys.E,Keys.E,Keys.Down,Keys.Down,Keys.Down,Keys.Enter,Keys.Right,Keys.Enter);
        Check(w.Crew[0].Steps==3,"stride");
        KeysIn(w,Keys.Down,Keys.Right,Keys.Enter,Keys.Down,Keys.Right,Keys.Enter);
        Check(w.Crew[0].Capacity==2&&w.Crew[0].Plating==1,"mods");
        for(int i=0;i<9;i++)w.Groups[i].cleared=true;
        KeysIn(w,Keys.Down,Keys.Right);Image(w,"refit");w.FieldMouse(225,129,true);
        Check(w.Crew[0].Tool==1,"swap");
        KeysIn(w,Keys.Escape,Keys.Escape);pass("refit CPU, dual cell, ceramic, pike");
        w.PlaceHero(w.courier.X,w.courier.Y+7);Tick(w,140);KeysIn(w,Keys.E,Keys.E);Check(w.rescued&&w.Bag[26]==19,"courier");
        w.TestStorm();Image(w,"dust-front");
        w.PlaceHero(w.annex.x-26,w.annex.y+23);Tick(w,120);Image(w,"annex");
        for(int k=0;k<63;k++)w.Tick(.01,1,-1,false);
        Tick(w,100);Image(w,"lab-room");w.FieldKey(Keys.E);
        Check(w.TestLab,"walk into lab "+w.hero.X+" "+w.hero.Y);pass("courier, sandstorm, walk into hidden lab and claim Echo");
        Check(w.roaming.Count>=4,"roaming lanes");
        foreach(var patrol in w.roaming){
            var g=patrol.team;
            if(!patrol.Freight)continue;
            w.PlaceHero(g.x,g.y+5);Tick(w,20);w.FieldKey(Keys.E);Tick(w,115);
            Check(w.Fight!=null&&w.Fight.Kind=="carrier","ambush");Image(w,"convoy");
            w.Fight=null;g.cleared=true;break;
        }
        var big=w.roaming.Find(t=>!t.Freight);
        w.PlaceHero(big.team.x,big.team.y+13);Tick(w,130);
        Check(w.Fight!=null&&w.Fight.Kind=="goliath","patrol trigger");Image(w,"goliath");w.Fight=null;
        pass("convoy ambush, Goliath contact, roaming groups "+w.roaming.Count);
        w.SaveTrip("checks/mods.sav");var saved=World.ContinueTrip("checks/mods.sav");
        Check(saved.TestNote=="Camp save restored",saved.TestNote);Check(saved.TestLab&&saved.rescued&&saved.Crew[0].Plating==1&&saved.Crew[0].Battery==1&&saved.Crew[0].CPU==1&&saved.Crew[0].Tool==1,"save mods");
        pass("new save restored, quest and equipment retained");
        var play=new World(42);
        var copper=play.scenery.Find(o=>o.Art.Name=="mine"&&o.Row==0);
        play.PlaceHero(copper.X-10,copper.Y+6);Tick(play,180);int held=play.Bag[24];play.FieldKey(Keys.E);Tick(play,21);
        Check(play.PickupPose>=2&&play.Bag[24]==held+1,"picked copper");
        Image(play,"pickup");Tick(play,36);Image(play,"receipt");
        Tick(play,145);Check(play.PickupPose<0&&play.Gains==0,"receipt faded");
        pass("pickup pose, copper gain and fade out");
        int trials=0;
        foreach(var group in System.Linq.Enumerable.Concat(play.missions,play.scouts))foreach(int tool in new[]{0,1,2,4,5}){
            var trial=new Battle(true,false,group);
            trial.Deploy(new List<Companion>{Rig(tool),Rig(0)});
            trial.Choose(2);Pause(trial);
            for(int k=0;k<2;k++){
                Check(trial.Unit==trial.Party[k]&&trial.Phase==0,"ordered control "+k);
                trial.Tick(45);Check(trial.Phase==0&&trial.Unit==trial.Party[k],"idle never auto commits");
                trial.Key(Keys.D2);var prior=trial.EnemyHp;
                trial.Prediction();Check(prior==trial.EnemyHp,"preview read only");
                trial.Cancel();trial.Choose(2);Pause(trial);
            }
            Check(trial.Round==2&&trial.Hp==12,"guarded round "+group.Kind);
            trials++;
        }
        pass(trials+" command tests across "+(play.missions.Count+play.scouts.Count)+" encounters, 2 manual bots each, preview cancel and defend");
    }
}