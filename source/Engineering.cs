using System;

sealed partial class Battle {
    readonly int[] barrier=new int[49];
    bool Buildable(int i){
        return i>=0&&i<49&&!Blocked[i]&&i!=P&&!Occupied(i)&&!Traps.Contains(i)&&Ground[i]!=Hill&&Ground[i]!=Mirror;
    }
    bool Direct(int from,int to){return to>=0&&to<49&&Ground[to]!=Metal&&ClearShot(from,to);}
    bool BehindWall(int a,int b){
        int d=Distance(a,b);
        for(int j=1;j<d;j++){
            int x=(int)Math.Round(a%7+(b%7-a%7)*j/(double)d);
            int y=(int)Math.Round(a/7+(b/7-a/7)*j/(double)d);
            if(barrier[y*7+x]>0)return true;
        }
        return false;
    }
    void ApplyCover(){
        if(Archer>0&&Lock>=0&&BehindWall(V,Lock))Lock=-1;
        foreach(var e in Enemies)e.Danger.RemoveAll(i=>barrier[i]>0||e.Damage>0&&BehindWall(e.Cell,i));
    }
    void Construct(bool wall){
        int count=0;
        for(int i=0;i<49;i++)if(Blast(i)){
            if(wall){
                barrier[i]=Round+2;Blocked[i]=true;Ground[i]=Metal;expires[i]=0;
            }else Traps.Add(i);
            count++;
        }
        ApplyCover();RefreshWarnings();
        botMessage+=(wall?"   /   Cover × ":"   /   Snares × ")+count;
        Sound.Play("guard");
    }
    void Pull(Enemy e,int anchor){
        if(e.Cell==anchor)return;
        int next=Cell(e.Cell%7+Math.Sign(anchor%7-e.Cell%7),e.Cell/7+Math.Sign(anchor/7-e.Cell/7));
        if(next<0||Blocked[next]||next==P||Occupied(next))return;
        pushed[next]=e.Cell;e.Cell=next;
        if(Traps.Remove(next))e.Hp=Math.Max(0,e.Hp-5);
        if(Ground[next]==Fire)e.Hp=Math.Max(0,e.Hp-1);
    }
}