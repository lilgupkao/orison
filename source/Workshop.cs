using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;

sealed partial class World {
    static readonly string[] sections={"Fire","Build","Crew","Forge","Trade","Journal"};
    static readonly int[][] forgeCosts={new[]{19,15},new[]{20,17},new[]{17},new[]{14},new[]{14,17,16}};
    static readonly int[] goods={14,17,15,13,16,18,19,20,21};
    static readonly string[] sources={"Vesper / Oriel","Fotia / Rook","Vesper / Oriel","Vesper / Oriel","Fotia / Mantle","Fotia","Vesper","Rook","Oriel"};
    int offer;
    bool recycle;
    const double AssemblySeconds=2.5;
    double assembledUntil;
    internal bool AssemblyVisible {get{return clock<assembledUntil&&Panel==Camp&&section==2;}}
    Companion Selected {get{return Crew.Count==0?null:Crew[selected];}}
    int Deployment {get{return Crew.FindAll(b=>b.Active).Count;}}
    int[] Bill(){
        if(section==2&&row==2)return bench?new int[0]:new[]{15};
        if(section==3)return forgeCosts[row];
        if(section==4)return offer<5?new[]{12}:new[]{12,12};
        return new int[0];
    }
    int Missing(int[] cost){
        int[] check=(int[])Bag.Clone();
        foreach(int id in cost)if(--check[id]<0)return id;
        return -1;
    }
    bool Spend(int[] cost){
        int miss=Missing(cost);
        if(miss>=0){note="Need "+names[miss]+"   /   "+(miss==12?"Cores from Mantle, Briar or Reaver":miss>=24?supplies[miss-24]:sources[miss-13]);return false;}
        foreach(int id in cost)Bag[id]--;
        return true;
    }
    string[] Rows(){
        var b=Selected;
        switch(section){
            case 0:return new[]{"Rest by the fire","Cook field stew","Brew medicine","Canvas     "+new[]{"Ochre","Slate","Moss"}[cloth],"Save game"};
            case 1:return new string[0];
            case 2:return b==null?new[]{"Build a companion"}:new[]{"Unit     "+b.Name,b.Active?"Stand down":"Deploy","Repair","Refit",recycle?"Confirm salvage":"Dismantle"};
            case 3:return new[]{"Forge prism spear","Forge breaker axe","Repair prism spear","Repair breaker axe","Fit repair bench"};
            case 4:return new[]{"Part     "+names[goods[offer]],"Buy part"};
            default:
                var list=new string[chapters.Length];
                for(int i=0;i<list.Length;i++)list[i]=(finds&(1<<i))!=0?chapters[i]:"Trace   /   0"+(i+1);
                return list;
        }
    }
    bool CycleRow {get{return section==0&&row==3||section==2&&row==0&&Crew.Count>0||section==4&&row==0;}}
    void SelectSection(int index){
        fitting=false;assembledUntil=0;
        custom=locked=false;sample=Point.Empty;ClearTable();
        section=(index+sections.Length)%sections.Length;row=0;note="";recycle=false;
    }
    void RotateChoice(int k){
        note="";recycle=false;
        if(section==0){
            cloth=(cloth+k+3)%3;
            RefreshCamps();
        }else if(section==2)selected=(selected+k+Crew.Count)%Crew.Count;
        else offer=(offer+k+goods.Length)%goods.Length;
    }
    void CampKey(Keys k){
        if(fitting){FitKey(k);return;}
        if(AssemblyVisible){
            assembledUntil=0;
            if(k==Keys.Enter||k==Keys.Space||k==Keys.Back||k==Keys.Escape)return;
        }
        if(k==Keys.Escape||k==Keys.Back){
            if(section==1&&carry>=0){CancelDrag();return;}
            if(recycle){recycle=false;return;}
            Panel=0;return;
        }
        if(k==Keys.Q||k==Keys.E){SelectSection(section+(k==Keys.Q?-1:1));return;}
        if(section==1){
            if(k==Keys.I)SwitchBuild();
            else if(custom)TableKey(k);else RecipeKey(k);
            return;
        }
        int dy=k==Keys.W||k==Keys.Up?-1:k==Keys.S||k==Keys.Down?1:0;
        int dx=k==Keys.A||k==Keys.Left?-1:k==Keys.D||k==Keys.Right?1:0;
        if(dy!=0){row=(row+dy+Rows().Length)%Rows().Length;recycle=false;note="";return;}
        if(dx!=0){if(CycleRow)RotateChoice(dx);else SelectSection(section+dx);return;}
        if(k==Keys.Enter||k==Keys.Space)CampAction();
    }
    void CampMouse(double x,double y,bool click){
        if(fitting){FitMouse(x,y,click);return;}
        if(AssemblyVisible){
            if(click)assembledUntil=0;
            return;
        }
        int extra=section==1?BuildShift:0;
        if(click&&(x<41-extra||x>279+extra||y<15||y>165||x>260+extra&&y<31)){Panel=0;return;}
        if(y>=32&&y<48&&x>=50&&x<270&&click){SelectSection(Math.Min(5,(int)((x-50)/36.7)));return;}
        if(section==1){
            if(click&&y<32&&x>=188+extra&&x<257+extra)SwitchBuild();
            else if(!dragging&&x>=240&&y>=48)PointPattern(x,y);
            else if(custom)TableMouse(x+extra,y,click);else RecipeMouse(x+extra,y,click);
            return;
        }
        int i=(int)Math.Floor((y-53)/14);
        if(x<51||x>156||i<0||i>=Rows().Length)return;
        if(i!=row){row=i;recycle=false;note="";}
        if(click){if(CycleRow)RotateChoice(x<65?-1:1);else CampAction();}
    }
    int Herbs {get{int n=0;for(int i=0;i<6;i++)n+=Bag[i];return n;}}
    void CampAction(){
        note="";Sound.Play("open");
        if(CycleRow){RotateChoice(1);return;}
        if(section==5){
            if((finds&(1<<row))!=0)Inspect(row);
            else note="Search the area in the clue.";
            return;
        }
        if(section==0&&row==4){SaveTrip("stillmere.sav");return;}
        if(!AtFire){note="Stand by the fire.";return;}
        switch(section){
            case 0:
                if(row==0){
                    Health=12;day++;RefreshMines();
                    merchantStock=day%3==1?2:0;
                    foreach(var unit in Crew)unit.Hp=Math.Min(unit.Max,unit.Hp+1);
                    note=merchantStock>0?"A trader has arrived. Open Trade.":"Rested   /   Crew recovered 1 HP.";
                }else{
                    if(row==2){if(!Brew()){note="Need 5 flowers and 2 pure water.";return;}note="Brewed a potion.";break;}
                    if(Herbs<2){note="Gather two flowers first.";return;}
                    if(row==1&&meal>0){note="Already fed for the next fight.";return;}
                    for(int i=0,n=2;i<6&&n>0;i++)while(Bag[i]>0&&n>0){Bag[i]--;n--;}
                    if(row==1){meal=1;Health=Math.Min(12,Health+4);note="Stew   /   +4 HP and 1 starting focus.";}
                    
                }
                break;
            case 1:
                if(!custom)draft=Blueprint(recipe);
                if(custom&&!Complete){note="Match five parts to build a companion.";return;}
                if(Crew.Count>=6){note="All six racks are full.";return;}
                if(Wins<draft.WinsNeeded){note="Patrols won   "+Wins+" / "+draft.WinsNeeded;return;}
                if(!Spend(draft.FullCost()))return;
                var b=new Companion{Body=draft.Body,Drive=draft.Drive,Tool=draft.Tool,Serial=++serial,Active=Deployment<2};
                licensed.Add(b.Serial);b.Hp=b.Max;Crew.Add(b);selected=Crew.Count-1;
                SelectSection(2);assembledUntil=clock+AssemblySeconds;
                Sound.Play("pickup");break;
            case 2:
                var u=Selected;
                if(u==null){SelectSection(1);return;}
                if(row==1){
                    if(!u.Active&&Deployment>=2){note="Stand down a deployed unit first.";return;}
                    if(!u.Active&&u.Hp==0){note="Repair this unit first.";return;}
                    u.Active=!u.Active;note=u.Active?"Deployed.":"Standing by.";
                }
                if(row==2){
                    if(u.Hp==u.Max){note="Already at full health.";return;}
                    if(!Spend(Bill()))return;
                    u.Hp=u.Max;note="Repairs complete.";
                }
                if(row==3){OpenFit();return;}
                if(row==4){
                    if(!recycle){recycle=true;note="Dismantle? Recover parts and half the wire.";return;}
                    foreach(int id in u.Cost())Bag[id]++;if(licensed.Remove(u.Serial)){
                    int wire=0;
                    foreach(int id in u.Materials())if(id!=24||++wire%2==0)Bag[id]++;
                }
                    RefundMods(u);Crew.Remove(u);selected=0;row=0;recycle=false;note="Parts recovered. Half the wire was spent.";
                }
                break;
            case 3:
                int w=row%2;
                if(row==4){
                    if(bench){note="Repair bench installed.";return;}
                    if(!Spend(Bill()))return;
                    bench=true;RefreshCamps();note="Free crew repairs unlocked.";return;
                }
                if(row<2&&Bag[22+w]>0){note="Already forged. Use repair.";return;}
                if(row>=2&&Bag[22+w]==0){note="Forge this weapon first.";return;}
                if(edge[w]==12){note="Already fully charged.";return;}
                if(!Spend(Bill()))return;
                Bag[22+w]=1;forged[w]=true;edge[w]=12;staff=false;spear=w==0;note=names[22+w]+" equipped.";break;
            case 4:
                if(merchantStock<=0){note="Rest at the fire to meet a trader.";return;}
                if(!Spend(Bill()))return;
                merchantStock--;Bag[goods[offer]]++;Acquired(goods[offer]);note="Bought "+names[goods[offer]]+".";break;
        }
    }
}