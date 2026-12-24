using System;
using System.Collections.Generic;

sealed partial class Battle {
    bool CounterPlan(Enemy e){
        int target=Threat(e.Cell);
        var bots=Party.FindAll(b=>b.Hp>0);
        bots.Sort((a,b)=>a.Hp.CompareTo(b.Hp));
        e.VisualTarget=target;
        switch(e.Kind){
            case "carrier":
                e.Intent="Oil vent";e.Effect="Oil";e.Damage=1;
                for(int j=0;j<49;j++)if(Distance(j,target)==1)e.Danger.Add(j);
                return true;
            case "goliath":
                if(Round%3==0&&e.Legs>0)return false;
                bool blast=Round%2==0;
                e.Intent=blast?"Furnace":"Seismic";e.Effect=blast?"Burn 1":"Push 2";e.Damage=blast?3:4;
                for(int j=0;j<49;j++)if(blast?Distance(j,target)<=1:j%7==target%7||j/7==target/7)e.Danger.Add(j);
                return true;
            case "jammer":
                if(bots.Count>0)target=bots[(Round/2)%bots.Count].Cell;
                e.VisualTarget=target;
                bool pulse=Round%2==1&&bots.Count>0;
                e.Intent=pulse?"Mute field":"Burst";e.Effect=pulse?"Jam bots 1 turn":"Cross";e.Damage=pulse?1:2;
                for(int i=0;i<49;i++)if(Math.Abs(i/7-target/7)+Math.Abs(i%7-target%7)<=1)e.Danger.Add(i);
                return true;
            case "reflector":
                e.Intent="Mirror";e.Effect="Front reflects laser";e.Damage=2;
                for(int j=0;j<49;j++)if(j%7==target%7&&Math.Abs(j/7-target/7)<=1)e.Danger.Add(j);
                return true;
            case "leech":
                foreach(var b in bots)if(!b.Spent){target=b.Cell;break;}
                e.VisualTarget=target;
                e.Intent="Siphon";e.Effect="Steal 1 charge";e.Damage=2;e.Danger.Add(target);return true;
            case "hunter":
                if(bots.Count>0)target=bots[0].Cell;
                e.VisualTarget=target;
                e.Intent="Deadeye";e.Effect="Lowest HP bot";e.Damage=4;e.Danger.Add(target);return true;
            default:return false;
        }
    }
    bool Reflects(Enemy e,bool special){
        // Shield faces board +Y. A shot bounced from a mirror uses its final approach.
        int from=Ground[Target]==Mirror?Target:Origin;
        return Unit.Tool==0&&!special&&e.Kind=="reflector"&&!e.Stun&&from/7>e.Cell/7;
    }
    void Drain(Companion b){
        if(Acting.Kind!="leech"||b.Spent||Acting.Hp==0)return;
        b.Used++;Acting.Hp=Math.Min(Acting.Max,Acting.Hp+2);reaction="Siphon   /   Charge lost, Leech repairs 2";
    }
}
