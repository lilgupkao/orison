using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

static class TacticsChecks {
    static void Test(bool ok,string what){if(!ok)throw new Exception("Tactics: "+what);}
    static void Advance(Battle b,int n=450){for(int i=0;i<n;i++)b.Tick(.01);}
    static Battle Trial(int type,int cell=25){
        var b=new Battle(true,false,cell);
        b.Deploy(new List<Companion>{new Companion{Hp=4,Active=true,Tool=type}});
        b.Choose(2);Advance(b);return b;
    }
    static void Patterns(){
        int[] baseRange={4,2,1,3,2,1};
        for(int i=0;i<36;i++){
            var bot=new Companion{Body=i%6/3,Drive=i%3,Tool=i/6};
            int t=bot.Tool,r=baseRange[t]+(bot.Body==0?1:0);
            Test(bot.Reach==r&&!bot.PartyWide(false)&&bot.PartyWide(true)==(t==3),"pattern "+i);
            int targets=0;
            for(int x=-6;x<=6;x++)for(int y=-6;y<=6;y++)
                if(bot.CanAim(x,y))targets++;
            Test(!bot.CanAim(0,0)&&targets==(t==1?8*r:4*r*(r+1)),"target count "+i);
            for(int a=-r;a<=r;a+=r)for(int b=-r;b<=r;b+=r){
                if(a==0&&b==0)continue;
                Test(bot.CanAim(a,b),"direction "+i);
                int hit=0;
                for(int x=-6;x<=6;x++)for(int y=-6;y<=6;y++)
                    if(bot.HitsOffset(x,y,a,b))hit++;
                Test(bot.HitsOffset(a,b,a,b)&&hit==(t==1?r:t==2?targets:t==4?9:1),"footprint "+i);
            }
        }
    }
    static void SpecialMoves(){
        for(int i=0;i<36;i++){
            var bot=new Companion{Body=i%6/3,Drive=i%3,Tool=i/6};
            int t=bot.Tool,r=bot.RangeFor(true);
            if(t==3){Test(r==0&&bot.PartyWide(true),"reboot ignores range");continue;}
            int expected=t==0?5:t==1?4*r:t==2?8*r:t==4?r*(r+2):8;
            for(int a=-r;a<=r;a+=r)for(int b=-r;b<=r;b+=r){
                if(a==0&&b==0)continue;
                Test(bot.CanAim(a,b,true),"special aim "+i);
                int hit=0;bool different=false;
                for(int x=-6;x<=6;x++)for(int y=-6;y<=6;y++){
                    bool inside=bot.HitsOffset(x,y,a,b,true);
                    if(inside)hit++;
                    if(inside!=bot.HitsOffset(x,y,Math.Sign(a)*bot.Reach,Math.Sign(b)*bot.Reach))different=true;
                }
                Test(different&&hit==expected&&bot.HitsOffset(a,b,a,b,true),"special area "+i);
            }
        }
        for(int t=0;t<6;t++){
            var b=new Battle(true,false,t==2?3:17,new[]{19,26,27,26,12,25}[t]);
            var bot=new Companion{Tool=t,Hp=3,Active=true};
            b.Deploy(new List<Companion>{bot});bot.Cell=24;b.Hp=7;
            b.Choose(2);Advance(b);Test(b.Enabled(3),"special enabled "+t);
            b.Choose(3);
            if(t!=3){
                Test(b.Menu==Battle.Aim,"preview "+t);
                if(t==0){
                    Test(b.Target==17,"neutral forward cursor");
                    b.Cycle(1);Test(b.Target!=17,"cycle ground aim");
                    b.Cancel();Test(!bot.Spent,"no charge on cancel");b.Choose(3);
                    b.Choose(24);Test(b.Menu==Battle.Aim&&!bot.Spent,"no charge on illegal aim");
                }
                b.Choose(new[]{18,17,3,0,18,17}[t]);
            }
            Advance(b,40);
            Test(bot.Spent,"charge "+t);
            if(t==3)Test(b.Hp==11&&bot.Hp==4&&b.EnemyHp==12,"party reboot");
            else Test(b.Foe==8-bot.Damage&&b.Archer==4-bot.Damage,"two targets "+t);
            if(t==5)Test(b.E==3&&b.V==27,"radial push");
        }
        var ring=Trial(2);
        Test(ring.Enabled(1)&&ring.Enabled(3),"inside ring is safe");
        var wave=Trial(5,18);
        Test(wave.Enabled(1)&&wave.Enabled(3),"oil wave can coat empty tiles");
    }
    public static void Run(){
        Patterns();SpecialMoves();
        var b=Trial(0);
        Test(b.Unit!=null&&b.Round==1&&b.Phase==0,"wait for manual input");
        var pad=new Controller();
        Action<PadKey> press=key=>{
            pad.Update(PadState.Read(PadType.Xbox,0,0,0,-1,key),b,.017,true);
            pad.Update(PadState.Read(PadType.Xbox,0,0,0,-1,0),b,.017,true);
        };
        press(0);press(PadKey.Confirm);
        b.Navigate(1,0);press(PadKey.Confirm);Advance(b);
        Test(b.Unit!=null&&b.Unit.Cell==26&&b.Moved&&!b.Enabled(0)&&b.Phase==0,"pod move then action");
        press(PadKey.Confirm);b.Navigate(-1,0);press(PadKey.Confirm);Advance(b);
        Test(b.Round==2&&b.Foe==6&&b.Unit==null&&!b.Moved,"pad attack");
        b=Trial(0);b.Choose(3);b.Choose(b.E);Advance(b,40);
        Test(b.Foe==6&&b.Unit.Spent,"delayed fire");Advance(b);
        Test(b.Foe==4&&b.Round==2,"burn ticks on target turn");
        b.Choose(2);Advance(b);Test(!b.Enabled(3),"special once");
        b=Trial(1);b.Choose(3);b.Choose(b.E);Advance(b);
        Test(b.Strikes==0&&b.Round==2&&b.Foe==5,"skip exactly one attack");
        b.Choose(2);Advance(b);b.Choose(2);Advance(b);
        Test(b.Strikes==1,"stun expires");
        b=Trial(5);b.Choose(1);b.Choose(25);Advance(b);
        Test(b.E==11,"ram knockback");
        b=new Battle(true,false,24,-1,null,"mantle");
        b.Choose(1);b.Choose(0);b.Choose(24);Advance(b);
        Test(b.P==45&&b.Hp==8,"enemy knockback");
        b=new Battle(true,false,24,-1,null,"mantle");b.Blocked[38]=true;
        b.Choose(1);b.Choose(0);b.Choose(24);Advance(b);Test(b.P==31,"blocked knockback");
        b=new Battle(true,false,24,-1,null,"warden");
        b.Choose(1);b.Choose(0);b.Choose(24);Advance(b);
        Test(b.Round==3&&b.Strikes==2,"warden skips player turn");
        b=new Battle(true,false,24,-1,null,"kiln");
        b.Choose(1);b.Choose(0);b.Choose(24);Advance(b);Test(b.Hp==8&&b.Round==2,"enemy fire");
        b.Choose(2);Advance(b);Test(b.Hp==8,"guard blocks burn");
        b=Trial(5);
        b.Blocked[11]=true;b.Choose(3);b.Choose(b.E);Advance(b);
        Test(b.E==18&&b.Strikes==0,"ram stops short and stuns");
        b=new Battle(true,false,17,10);
        b.Deploy(new List<Companion>{new Companion{Hp=4,Active=true,Tool=1}});
        b.Party[0].Cell=24;
        b.Choose(2);Advance(b);b.Choose(1);b.Choose(17);Advance(b);
        Test(b.Foe==5&&b.Archer==1,"pike pierces line");
        b=new Battle(true,false,24,-1,null,"kiln");
        b.Deploy(new List<Companion>{new Companion{Hp=4,Active=true,Tool=1}});
        b.Choose(2);Advance(b);b.Choose(2);Advance(b);
        Test(b.Party[0].Hp==4&&b.Party[0].Burn==0,"bot defense blocks effects");
        for(int seed=0;seed<5;seed++){
            var w=new World(seed);
            var sites=w.scenery.FindAll(o=>o.Art.Name=="camp");
            Test(sites.Count>10&&Math.Abs(sites[0].X-576)<=145,"starter seed "+seed+" camps "+sites.Count+" @"+sites[0].X+","+sites[0].Y);
            foreach(var site in sites){
                w.PlaceHero(site.X-12,site.Y+8);w.Tick(.01,0,0,false);w.FieldKey(Keys.E);
                Test(w.Panel==5,"camp usable "+seed+" @ "+site.X+","+site.Y);w.FieldKey(Keys.Escape);
            }
        }
        File.WriteAllText("checks/tactics.txt","PASS 36 normal and special patterns in 8 directions, two-target hits, ground aim, ring dead zone, manual input, move plus action, pad attack, special limits, stun expiry, burn, pushes and walls");
    }
}