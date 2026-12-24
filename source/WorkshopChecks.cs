using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

static partial class WorkshopChecks {
    static void Check(bool ok,string message){if(!ok)throw new Exception("Workshop: "+message);}
    static void Tick(World w,int count){for(int i=0;i<count;i++)w.Tick(.01,0,0,false);}
    static void KeysIn(World w,params Keys[] keys){foreach(Keys k in keys)w.FieldKey(k);}
    static void Image(World w,string file){
        using(var canvas=new Canvas(322,182))
        using(var image=new Bitmap(1280,720))
        using(var g=Graphics.FromImage(image)){
            w.Draw(canvas);
            if(w.Fight!=null)w.Fight.Present(canvas,g,4,1280,720,w.Art["commands"],w.Art["kit"]);
            else {canvas.Present(g,4,1280,720,true);w.Overlay(g,1280,720,canvas,4);}
            image.Save("checks/"+file+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static void Drag(World w,int id,int slot){
        int x=136-World.BuildShift+slot%3*19,y=72+slot/3*19;
        w.FieldMouse(60-World.BuildShift+(id-13)%3*19,72+(id-13)/3*19,true);
        w.FieldMouse(x,y,false);w.GridRelease(x,y);
    }
    static void Visit(World w){
        var c=w.scenery.Find(o=>o.Art.Name=="camp");
        Check(c!=null&&Math.Abs(c.X-576)<155,"starter campsite");
        w.PlaceHero(c.X-12,c.Y+8);Tick(w,90);w.FieldKey(Keys.E);
        Check(w.Panel==5,"camp interaction");
    }
    static void CheckThumbnails(World w){
        int count=0;
        foreach(float scale in new[]{2f,3f,4f,4.5f,6f}){
            int side=(int)(18*scale),padding=(int)(2*scale);
            using(var image=new Bitmap(side,side))
            using(var g=Graphics.FromImage(image))
            using(var p=new Battle.PenSet(g,scale)){
                for(int i=0;i<54;i++)for(int pose=0;pose<4;pose++){
                    g.Clear(Color.Transparent);
                    var unit=new Companion{Body=i%6/3,Drive=i%3,Tool=i/6};
                    w.Thumbnail(p,unit,pose,2,2);
                    int pixels=0;
                    for(int x=0;x<side;x++)for(int y=0;y<side;y++){
                        if(image.GetPixel(x,y).A==0)continue;
                        Check(x>=padding&&x<side-padding&&y>=padding&&y<side-padding,"thumbnail overflow "+i);
                        pixels++;
                    }
                    Check(pixels>12,"empty thumbnail");count++;
                }
            }
        }
        File.WriteAllText("checks/thumbnail-bounds.txt","PASS "+count+" rendered thumbnails. 54 recipes, four poses, five UI scales. All pixels within their own slot.");
    }
    public static void Run(){
        Patrols();
        var w=new World(42);CheckThumbnails(w);
        w.PlaceHero(576,460);Tick(w,120);
        var b=w.Fight;Check(b!=null&&b.Kind=="fotia"&&b.Archer==4,"first pair");
        for(int turn=0;turn<2;turn++){b.Choose(1);b.Choose(0);b.Choose(b.E);Tick(w,230);}
        Check(b.Foe==4&&b.Archer==0,"double thrust");
        b.Choose(4);Tick(w,341);
        Check(w.Fight==null&&w.Bag[18]+w.Bag[14]+w.Bag[17]==1&&w.Bag[19]+w.Bag[13]+w.Bag[15]+w.Bag[16]==1,"one part per enemy");
        Image(w,"parts-drop");Tick(w,500);
        // Stock the remaining components for the independent crafting tests.
        for(int id=13;id<=19;id++)w.Bag[id]=1;for(int id=24;id<33;id++)w.Bag[id]=30;
        foreach(var g in w.missions.GetRange(0,4))g.cleared=true;
        var pad=new Controller();
        Action<PadKey> tap=k=>{
            pad.Update(PadState.Read(PadType.Xbox,0,0,0,-1,k),null,.017,true,w);
            pad.Update(PadState.Read(PadType.Xbox,0,0,0,-1,0),null,.017,true,w);
        };
        tap(0);tap(PadKey.Next);w.FieldKey(Keys.C);Check(w.Panel==0,"no remote camp");
        Visit(w);tap(PadKey.Back);tap(PadKey.Confirm);Check(w.Panel==5,"A at fire");
        w.Input=PadType.Xbox;Image(w,"camp-fire");tap(PadKey.Next);Image(w,"blueprints");
        tap(PadKey.Drop);
        Check(w.AimFor(new Companion())==new Point(5,-5),"controller rotates laser preview");
        tap(PadKey.Pack);Image(w,"craft-start");
        Action<int> move=hat=>{
            pad.Update(PadState.Read(PadType.Xbox,0,0,0,hat,0),null,.017,true,w);
            tap(0);
        };
        Action place=()=>{tap(PadKey.Confirm);tap(PadKey.Confirm);};
        tap(PadKey.Confirm);tap(PadKey.Back);
        place();move(2);place();move(4);place();move(2);place();
        move(4);move(6);move(6);place();
        Check(w.Bag[13]==1&&w.Crew.Count==0,"only reserved");
        Check(w.Wins==5,"first five");
        tap(PadKey.Confirm);
        Check(w.Crew.Count==0&&w.Bag[13]==1,"five patrols insufficient even with parts");
        w.missions[4].cleared=true;
        Image(w,"workshop");tap(PadKey.Confirm);Check(w.Crew.Count==1&&w.Wins==6,"blueprint threshold");
        foreach(var g in w.missions.GetRange(0,18))g.cleared=true;
        Check(w.Crew.Count==1&&w.Crew[0].Active&&w.Bag[18]==0&&w.Bag[19]==0,"first build");
        Tick(w,32);Check(w.AssemblyVisible,"show success");Image(w,"assembled");
        Tick(w,230);Check(!w.AssemblyVisible,"dismiss on timeout");Image(w,"crew");tap(PadKey.Previous);Drag(w,19,1);w.FieldMouse(235-World.BuildShift,125,true);
        Check(w.Crew.Count==1&&!w.AssemblyVisible,"missing parts rejected");
        tap(PadKey.Back);w.Input=PadType.None;
        Check(w.Panel==0,"close");
        KeysIn(w,Keys.E,Keys.Enter);Check(w.Health==12,"rest");
        w.Bag[12]=2;
        w.FieldMouse(212,40,true);w.FieldMouse(103,72,true);
        Check(w.Bag[14]==1&&w.Bag[12]==1,"trade");
        w.FieldMouse(99,39,true);w.FieldMouse(220+World.BuildShift,24,true);
        w.Bag[17]=3;w.Bag[20]=2;w.Bag[14]=3;w.Bag[13]=2;
        Drag(w,17,3);Drag(w,17,4);Drag(w,14,7);Drag(w,20,1);
        w.FieldMouse(60-World.BuildShift,72,true);w.FieldMouse(174-World.BuildShift,91,false);Image(w,"drag-part");w.GridRelease(174-World.BuildShift,91);
        Image(w,"heavy-bot");w.FieldMouse(235-World.BuildShift,125,true);
        Check(w.Crew.Count==2&&w.Crew[1].Body==1&&w.Crew[1].Drive==1&&w.Crew[1].Tool==1,"mouse assembly");
        w.Crew[0].Hp=1;KeysIn(w,Keys.Left,Keys.Down,Keys.Down,Keys.Enter);
        Check(w.Crew[0].Hp==4&&w.Bag[15]==0,"cell repair");
        w.Bag[0]=7;
        KeysIn(w,Keys.Escape,Keys.E,Keys.Down,Keys.Enter,Keys.Down,Keys.Enter);
        Check(w.Bag[0]==0&&w.Bag[6]==3,"stew and medicine");
        KeysIn(w,Keys.Escape);Tick(w,150);Image(w,"camp-site");
        KeysIn(w,Keys.E,Keys.E,Keys.E,Keys.E,Keys.Down,Keys.Enter);
        Check(w.Bag[23]==1&&w.Equipped(23),"forge");
        KeysIn(w,Keys.Escape);
        Check(w.SaveTrip("checks/trip-test.sav"),"write save");
        var restored=World.ContinueTrip("checks/trip-test.sav");
        Check(restored.Crew.Count==2&&restored.Crew[1].Drive==1&&restored.Groups[0].cleared&&restored.Equipped(23)&&restored.Bag[12]==1,"restore save");
        Check(restored.hero.X==w.hero.X&&restored.hero.Y==w.hero.Y,"restore position");
        var pair=restored.Groups.Find(q=>q.members.Count==2&&q.walker!=null&&q.archer!=null&&!q.cleared);
        restored.PlaceHero(pair.walker.X,pair.walker.Y);Tick(restored,125);
        b=restored.Fight;
        Check(b!=null&&b.Party.Count==2&&b.Power==4&&b.Focus==1,"deploy crew, weapon and meal");
        Check(!b.Step(b.Party[0].Cell)&&b.Party[1].Cell!=b.Party[0].Cell,"occupied cells");
        b.Choose(2);Tick(restored,105);
        Check(b.Phase==0&&b.Unit==b.Party[0],"manual turn");Image(restored,"party-battle");
        b.Mouse(291,65,true);
        Check(b.Menu==Battle.Aim,"mouse aim");
        b.Mouse(125+Battle.X(b.V)-Battle.CX,95+Battle.Y(b.V)-Battle.CY,true);
        Tick(restored,90);Check(b.Archer==2&&b.Unit==b.Party[1],"mouse target and manual second turn");
        b.Choose(2);Tick(restored,300);Check(b.Round==2&&b.Unit==null,"enemy turns finish");
        b.Party[0].Hp=2;b.Party[1].Hp=6;Image(restored,"party-health");
        var demo=new World(42);
        demo.PlaceHero(576,460);Tick(demo,120);
        var duel=demo.Fight;
        duel.Deploy(new List<Companion>{new Companion{Active=true,Hp=4,Tool=2,Serial=1},new Companion{Active=true,Hp=4,Tool=4,Serial=2}});
        duel.Party[0].Cell=39;
        duel.Choose(2);Tick(demo,80);
        duel.Choose(3);Image(demo,"ring-aim");duel.Choose(duel.E);Tick(demo,80);
        Check(duel.Unit==duel.Party[1],"second unit after stun");
        duel.Choose(3);Image(demo,"special-aim");duel.Choose(duel.E);Tick(demo,48);
        Image(demo,"stun-burn");
        TacticsChecks.Run();
        var fires=w.scenery.FindAll(o=>o.Art.Name=="camp");
        var savedFires=restored.scenery.FindAll(o=>o.Art.Name=="camp");
        Check(fires.Count==savedFires.Count&&fires.Count>10,"camp count");
        for(int j=0;j<fires.Count;j++){
            var t=fires[j];Check(t.X==savedFires[j].X&&t.Y==savedFires[j].Y,"fixed site");
            Check(w.Open(t.X-12,t.Y+8)&&!w.Groups.Exists(g=>g.Nearby(t.X-12,t.Y+8)),"camp approach");
        }
        File.WriteAllText("checks/sites.txt","Seed 42 camps "+fires.Count);
        foreach(var g in w.Groups)g.cleared=true;
        w.PlaceHero(576,396);Tick(w,90);
        for(int i=0;i<100;i++)w.Tick(.01,0,1,false);
        Image(w,"trail");
        var trace=new World(42);
        foreach(var g in trace.Groups)g.cleared=true;
        var teacher=trace.scenery.Find(o=>o.Art.Name=="teacher");
        Check(!trace.Open(teacher.X,teacher.Y),"teacher has grounded feet");
        trace.PlaceHero(teacher.X+16,teacher.Y+12);Tick(trace,100);
        Image(trace,"instructor");
        KeysIn(trace,Keys.E);Check(trace.Panel==6,"approach teacher from the right");
        KeysIn(trace,Keys.Enter,Keys.Enter);
        foreach(var o in trace.scenery.FindAll(t=>t.Art.Name=="echo"&&t.Row<5)){
            Check(o.X!=0||o.Y!=0,"trace ground");
            trace.PlaceHero(o.X,o.Y+6);Tick(trace,100);
            trace.FieldKey(Keys.E);Check(trace.Panel==6,"inspect "+o.Row+" at "+o.X+","+o.Y);
            if(o.Row==0)Image(trace,"school");
            KeysIn(trace,Keys.Enter,Keys.Enter);
            Check(trace.Panel==0,"record");
        }
        Visit(trace);KeysIn(trace,Keys.Q);Image(trace,"journal");
        KeysIn(trace,Keys.Escape);
        var parts=new World(42);foreach(var g in parts.missions.GetRange(0,18))g.cleared=true;
        for(int id=12;id<=21;id++)parts.Bag[id]=15;for(int id=24;id<33;id++)parts.Bag[id]=800;
        Visit(parts);KeysIn(parts,Keys.E,Keys.I);
        parts.FieldMouse(60-World.BuildShift,72,true);parts.GridRelease(60-World.BuildShift,72);
        parts.FieldMouse(174-World.BuildShift,91,true);parts.GridRelease(174-World.BuildShift,91);
        for(int i=0;i<5;i++)Drag(parts,13,i);
        parts.FieldMouse(235-World.BuildShift,125,true);
        Check(parts.Crew.Count==0&&parts.Bag[13]==15,"invalid no charge");
        KeysIn(parts,Keys.X,Keys.Enter,Keys.Enter,Keys.Right,Keys.Enter,Keys.Enter,
            Keys.Down,Keys.Enter,Keys.Enter,Keys.Right,Keys.Enter,Keys.Enter,Keys.Down,
            Keys.Left,Keys.Left,Keys.Enter,Keys.Enter,Keys.Enter);
        Check(parts.Crew.Count==1,"assemble at spawn");
        KeysIn(parts,Keys.Up,Keys.Enter,Keys.Enter);
        Check(parts.Crew.Count==0&&parts.Bag[19]==15,"recover parts");
        KeysIn(parts,Keys.Escape,Keys.I,Keys.Q);parts.FieldMouse(138,61,false);
        Image(parts,"materials");
        KeysIn(parts,Keys.I);
        KeysIn(parts,Keys.E,Keys.E);
        parts.FieldMouse(64-World.BuildShift,154,true);Image(parts,"engineering");
        parts.FieldMouse(64-World.BuildShift,154,true);
        for(int tool=0;tool<6;tool++){
            parts.FieldMouse(58-World.BuildShift,66+tool*15,true);
            Image(parts,"pattern-"+tool);
        }
        parts.FieldMouse(58-World.BuildShift,81,true);
        parts.FieldKey(Keys.X);Image(parts,"pattern-rotated");
        var pike=new Companion{Tool=1};
        Check(parts.AimFor(pike)==new Point(3,-3),"keyboard rotates both diagrams");
        parts.FieldMouse(277,74+29.0*2/7,false);
        Check(parts.AimFor(pike)==new Point(2,2),"hover normal");
        parts.FieldMouse(277-29.0*3/7,129-29.0*1.5/7,false);
        Check(parts.AimFor(pike)==new Point(-3,0),"hover special");
        parts.FieldMouse(134-World.BuildShift,142,true);
        Image(parts,"ram-recipe");
        parts.FieldMouse(235-World.BuildShift,149,true);
        Check(parts.AssemblyVisible,"blueprint popup");
        parts.FieldMouse(160,90,true);Check(!parts.AssemblyVisible&&parts.Panel==5,"dismiss on click");
        Check(parts.Crew.Count==1&&parts.Crew[0].Body==1&&parts.Crew[0].Drive==2&&parts.Crew[0].Tool==5,"direct recipe");
        KeysIn(parts,Keys.Up,Keys.Enter,Keys.Enter,Keys.Escape);
        int n=0;
        for(int i=0;i<2;i++)for(int j=0;j<3;j++)for(int t=0;t<9;t++){
            var bot=new Companion{Body=i,Drive=j,Tool=t,Active=true};
            KeysIn(parts,Keys.E,Keys.E,Keys.I);
            int[] recipe=bot.Cost();
            for(int r=0;r<5;r++)Drag(parts,recipe[r],r*2);
            parts.FieldMouse(136-World.BuildShift,72,true);parts.GridRelease(155-World.BuildShift,91);
            parts.FieldMouse(235-World.BuildShift,125,true);
            Check(parts.Crew.Count==1&&parts.Crew[0].Body==i&&parts.Crew[0].Drive==j&&parts.Crew[0].Tool==t,"table recipe "+n);
            KeysIn(parts,Keys.Up,Keys.Enter,Keys.Enter,Keys.Escape);
            foreach(int id in recipe)Check(parts.Bag[id]==15,"salvage "+n);
            bot.Hp=bot.Max;
            var battle=new Battle(true,false,25,10);battle.Hp=7;
            battle.Deploy(new List<Companion>{bot});
            battle.Choose(2);battle.Tick(.65);
            battle.Choose(t==3?3:1);if(t!=3)battle.Choose(t==6||t==7?24:25);
            for(int k=0;k<400;k++)battle.Tick(.01);
            Check(battle.Round==2&&(t==6?battle.Blocked[24]:t==7?battle.Traps.Contains(24):t==3?battle.Hp==(i==1?12:11):battle.EnemyHp<12),"loadout "+n);
            n++;
        }
        for(int i=0;i<3;i++){
            KeysIn(parts,Keys.E,Keys.E,Keys.Enter);
            Check(parts.AssemblyVisible&&parts.Crew[i].Active==(i<2),"popup deployment "+i);
            if(i==2){Tick(parts,38);Image(parts,"assembled-reserve");}
            KeysIn(parts,Keys.Enter,Keys.Escape);
            Check(!parts.AssemblyVisible&&parts.Panel==0,"dismiss popup");
        }
        File.WriteAllText("checks/workshop.txt","PASS assembly popups, reserve, teacher interaction, first pair, part costs, 54 builds, movement, healing, party turns, mouse and controller assembly, rest, cooking, medicine, trade, repairs, forging, saves and five stories.");
    }
}