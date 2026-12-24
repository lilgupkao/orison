using System;
using System.Drawing;

sealed partial class World {
    void CraftPanel(Battle.PenSet p,string ok,string back){
        var paper=Color.FromArgb(248,247,241);
        var gray=Color.FromArgb(182,183,179);
        var line=Color.FromArgb(75,78,78);
        var black=Color.FromArgb(23,24,24);
        var slot=Color.FromArgb(32,33,33);
        p.Text("SALVAGE",51,55,4.6f,paper);
        p.Text("TABLE",127,55,4.6f,paper);
        p.Text(placed+" / 5",184,55,4.5f,gray,2);
        p.Text(Complete&&Wins>=draft.WinsNeeded&&Missing(draft.Materials())<0?"READY":"PREVIEW",235,55,4.6f,paper,1);
        for(int i=0;i<18;i++){
            int x=(i<9?RackX:TableX)+i%3*CellPitch,y=SlotY+i%9/3*CellPitch;
            int id=Part(i),count=i<9?FreeParts(id):0;
            bool focus=i==focusSlot||carry==i;
            float edge=focus?.75f:.33f;
            p.Badge(x,y,18.5f,18.5f,focus?paper:line,1.6f);
            p.Badge(x+edge,y+edge,18.5f-edge*2,18.5f-edge*2,focus?Color.FromArgb(57,58,58):slot,1.45f);
            if(i<9){
                ItemIcon(p.G,p.S,id,x+8.4f,y+8.25f,13,count>0?255:75);
                p.Text(count.ToString(),x+16.7f,y+15,4.05f,count>0?paper:gray,2);
            }else if(id>0){
                PrintSprite(p,"parts",id-13,0,x+9.25f,y+1.25f,1);
            }else if(hints[i-9]>0)ItemIcon(p.G,p.S,hints[i-9],x+9.25f,y+9.25f,13,63);
            else p.Box(x+8.8f,y+8.8f,1,1,line);
        }
        p.Text("›",117,91,10,gray,1);
        p.Text("›",193,91,10,gray,1);
        p.Text("In pack",79,128,4.45f,gray,1,false);
        p.Badge(127,123,56.5f,10,focusSlot==19?line:slot,1.4f);
        p.Text("Clear table",155,128,4.45f,paper,1);
        if(draft!=null){
            int frame=(int)(clock*5)%4;
            p.Badge(218,61,34,30,Color.FromArgb(62,64,63),2);
            PreviewUnit(p,draft,frame,235,63.3f,.92f);
            p.Text(Companion.Tools[draft.Tool],235,96,5.4f,paper,1);
            p.Text(Companion.Bodies[draft.Body]+"  /  "+Companion.Drives[draft.Drive],235,104,4.25f,gray,1,false);
            p.Text(draft.Max+" HP     "+draft.Steps+(draft.Steps==1?" step":" steps")+"     Range "+draft.Reach,235,112,4.15f,gray,1);
        }else{
            p.Text("?",235,80,13,gray,1);
            p.Text("No match",235,96,5.3f,paper,1);
            p.Text("Swap or remove a part",235,106,4.3f,gray,1,false);
        }
        bool ready=Complete&&Wins>=draft.WinsNeeded&&Missing(draft.Materials())<0&&AtFire&&Crew.Count<6;
        if(focusSlot==Output)p.Badge(201,118,69,16,paper,2.5f);
        p.Badge(202,119,67,14,ready?paper:slot,1.9f);
        p.Text("ASSEMBLE",235,126,4.7f,ready?black:gray,1);
        p.Box(51,139,218,.35f,line);
        int hover=Part(carry<0?focusSlot:carry);
        if(hover==0&&focusSlot>=9&&focusSlot<18)hover=hints[focusSlot-9];
        string help="Combine five parts. Faint icons suggest one recipe.";
        if(hover>0)help=names[hover]+"     /     "+sources[hover-13];
        if(Complete){
            var need=new System.Collections.Generic.List<int>(draft.Materials());help="Patrols "+Wins+"/"+draft.WinsNeeded;
            while(need.Count>0){int id=need[0];int n=need.RemoveAll(v=>v==id);help+="    "+names[id]+" "+Bag[id]+"/"+n;}
        }
        if(!AtFire)help="Stand by the fire to assemble a robot.";
        else if(Crew.Count>=6)help="All six racks are full. Dismantle a unit first.";
        p.Text(note.Length>0?note:help,51,146.5f,4.7f,paper,0,false);
        bool keyboard=Input==PadType.None;
        string reset=Input==PadType.Sony?"□":Input==PadType.Usb?"3":"X";
        string tabs=keyboard?"Q / E":Input==PadType.Sony?"L1 / R1":Input==PadType.Usb?"5 / 6":"LB / RB";
        p.Text((keyboard?"Drag or click      ":"")+ok+"   Pick / Place      "+reset+"   Clear      "+tabs+"   Tabs      "+back+(carry<0?"   Close":"   Cancel"),51,157,4.15f,gray);
        if(carry>=0){
            float x=dragging?pointerX:TableX+focusSlot%3*CellPitch+9;
            float y=dragging?pointerY:SlotY+focusSlot%9/3*CellPitch+9;
            p.Badge(x-9,y-9,18,18,Color.FromArgb(221,13,13,13),2);
            PrintSprite(p,"parts",Part(carry)-13,0,x,y-8,1);
        }
    }
}