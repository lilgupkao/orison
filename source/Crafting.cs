using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

sealed partial class World {
    // Slots 0-8 are inventory, 9-17 the table, 18 the output.
    const int RackX=51,TableX=127,SlotY=63,CellPitch=19,Output=18;
    readonly int[] table=new int[9],hints=new int[9];
    static readonly int[] planOrder={3,4,7,1,5,0,2,6,8};
    int focusSlot,carry=-1,placed;
    float pointerX,pointerY;
    bool dragging;
    Companion draft;
    bool Complete {get{return placed==5&&draft!=null;}}
    int FreeParts(int id){
        int available=Bag[id];
        foreach(int part in table)if(part==id)available--;
        return available;
    }
    public void CancelDrag(){if(carry>=0)focusSlot=carry;carry=-1;dragging=false;}
    void ClearTable(){
        CancelDrag();focusSlot=0;note="";
        Array.Clear(table,0,9);Plan();
    }
    // Layout is free. Each bill must account for every part, including
    // repeated plates or cells. Prefer suggestions the player can afford.
    void Plan(){
        draft=null;placed=0;note="";sample=Point.Empty;
        Array.Clear(hints,0,9);
        foreach(int id in table)if(id!=0)placed++;
        int best=int.MaxValue;
        for(int body=0;body<2;body++)for(int drive=0;drive<3;drive++)for(int tool=0;tool<Companion.Tools.Length;tool++){
            var bot=new Companion{Body=body,Drive=drive,Tool=tool};
            var need=new List<int>(bot.Cost());
            bool matches=true;
            foreach(int id in table)if(id!=0&&!need.Remove(id)){matches=false;break;}
            if(!matches)continue;
            int missing=0;
            int[] bag=(int[])Bag.Clone();
            foreach(int id in bot.Cost())if(--bag[id]<0)missing+=30;
            foreach(int id in bot.Materials())if(--bag[id]<0)missing++;
            if(missing>=best)continue;
            best=missing;draft=bot;
            int n=0;
            foreach(int slot in planOrder)if(table[slot]==0)hints[slot]=n<need.Count?need[n++]:0;
            if(best==0)return;
        }
    }
    int Part(int slot){
        if(slot<0||slot>=Output)return 0;
        return slot<9?13+slot:table[slot-9];
    }
    int Suggest(int id){
        int hint=Array.IndexOf(hints,id);
        if(hint>=0)return hint+9;
        foreach(int i in planOrder)if(table[i]==0)return i+9;
        return 9;
    }
    bool TakePart(int source){
        int id=Part(source);
        note="";
        if(id==0)return false;
        if(source<9&&FreeParts(id)<=0){
            note=Bag[id]==0?"Find "+names[id]+"   /   "+sources[id-13]:"Already placed   /   "+names[id];
            return false;
        }
        carry=source;return true;
    }
    void PlacePart(int to){
        int from=carry,id=Part(carry);
        CancelDrag();
        if(id==0)return;
        if(to>=9&&to<Output){
            if(from<9&&table[to-9]==0&&placed>=5){
                note="Five parts only. Replace a part or clear the table.";return;
            }
            if(from>=9)table[from-9]=table[to-9];
            table[to-9]=id;
        }else if(from>=9)table[from-9]=0;
        Plan();
        focusSlot=Complete?Output:from;
    }
    static int TableHit(double x,double y){
        if(x>=202&&x<269&&y>=119&&y<134)return Output;
        if(x>=TableX&&x<TableX+57&&y>=123&&y<135)return 19;
        if(y<SlotY||y>=SlotY+3*CellPitch)return -1;
        int offset=3*(int)((y-SlotY)/CellPitch);
        if(x>=RackX&&x<RackX+57)return offset+(int)((x-RackX)/CellPitch);
        if(x>=TableX&&x<TableX+57)return 9+offset+(int)((x-TableX)/CellPitch);
        return -1;
    }
    void TableMouse(double x,double y,bool down){
        pointerX=(float)x;pointerY=(float)y;
        int hit=TableHit(x,y);
        if(!down&&!dragging&&carry>=0)return;
        if(hit>=0)focusSlot=hit;
        if(!down)return;
        CancelDrag();
        if(hit==19){ClearTable();return;}
        if(hit==Output){CampAction();return;}
        dragging=TakePart(hit);
    }
    public void GridRelease(double x,double y){
        if(!dragging)return;
        if(Panel!=Camp||section!=1){CancelDrag();return;}
        int hit=TableHit(x+BuildShift,y);
        if(hit==carry)hit=carry>=9?-1:Suggest(Part(carry));
        if(hit<9||hit>=Output){
            if(carry<9){CancelDrag();return;}
        }
        PlacePart(hit);
    }
    void TableKey(Keys k){
        if(dragging)return;
        if(k==Keys.X){ClearTable();return;}
        if(focusSlot>Output)focusSlot=0;
        int dx=k==Keys.Left||k==Keys.A?-1:k==Keys.Right||k==Keys.D?1:0;
        int dy=k==Keys.Up||k==Keys.W?-1:k==Keys.Down||k==Keys.S?1:0;
        if(dx!=0||dy!=0){
            note="";
            if(focusSlot==Output){focusSlot=dx<0?14:3;return;}
            int start=focusSlot<9?0:9;
            int col=focusSlot%3+dx,line=(focusSlot%9/3+dy+3)%3;
            if(carry>=0)col=(col+3)%3;
            else if(col<0||col>2){
                if((start==9&&dx>0)||(start==0&&dx<0)){focusSlot=Output;return;}
                start=9-start;col=dx>0?0:2;
            }
            focusSlot=start+3*line+col;return;
        }
        if(k!=Keys.Space&&k!=Keys.Enter)return;
        if(carry>=0){PlacePart(focusSlot);return;}
        if(focusSlot==Output){CampAction();return;}
        if(focusSlot>=9){
            table[focusSlot-9]=0;Plan();return;
        }
        if(TakePart(focusSlot))focusSlot=Suggest(Part(carry));
    }
}