using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class World {
    bool fitting,labPlan;
    int slotFit;
    readonly int[] picks=new int[4];
    readonly string[] sockets={"CPU","Battery","Armor","Weapon"};
    readonly string[][] upgrades={new[]{"Stock","Stride","Firewall","Echo"},new[]{"Stock","Dual cell"},new[]{"Stock","Ceramic","Insulator"},Companion.Tools};
    readonly string[][] help={new[]{"Standard routing","+1 movement","Immune to jamming","Jam resist and +1 step"},new[]{"1 special per battle","2 specials per battle"},new[]{"Bare plating","Fire resist and no burn","Shock resist and no conduct stun"}};
    int Installed(int i){var u=Selected;return i==0?u.CPU:i==1?u.Battery:i==2?u.Plating:u.Tool;}
    void OpenFit(){
        fitting=true;slotFit=0;note="";
        for(int i=0;i<4;i++)picks[i]=Installed(i);
    }
    void FitStep(int by){
        int n=upgrades[slotFit].Length;
        picks[slotFit]=(picks[slotFit]+by+n)%n;note="";
    }
    Companion Prototype(){
        var b=Selected.Duplicate();
        b.CPU=picks[0];b.Battery=picks[1];b.Plating=picks[2];b.Tool=picks[3];return b;
    }
    int[] Components(int i,int v){
        if(v==0)return new int[0];
        if(i==0)return v==1?new[]{16,14,24,24}:v==2?new[]{16,21,28}:new[]{16,16,21,28,25};
        if(i==1)return new[]{15,15,16,24,24,24,25,25};
        return v==1?new[]{17,27,27}:new[]{17,28,28};
    }
    void RefundMods(Companion u){
        int slot=0;
        foreach(int v in new[]{u.CPU,u.Battery,u.Plating})foreach(int id in Components(slot++,v))Bag[id]++;
    }
    // Pay only the difference, returning surplus parts including rare boss pieces.
    void Exchange(out List<int> need,out List<int> back){
        int i=slotFit;
        need=new List<int>(i==3?Prototype().FullCost():Components(i,picks[i]));
        back=new List<int>(i==3?licensed.Contains(Selected.Serial)?Selected.FullCost():Selected.Cost():Components(i,Installed(i)));
        for(int j=need.Count-1;j>=0;j--)if(back.Remove(need[j]))need.RemoveAt(j);
    }
    void ApplyFit(){
        var b=Selected;int i=slotFit,v=picks[i];
        if(v==Installed(i)){note="Already installed.";return;}
        if(i==0&&v==3&&!labPlan){note="Echo schematic   /   Find the hidden lab in the Underworks.";return;}
        if(i==3&&Wins<Prototype().WinsNeeded){note="Patrols   "+Wins+" / "+Prototype().WinsNeeded;return;}
        List<int> need,back;Exchange(out need,out back);
        if(!Spend(need.ToArray()))return;
        foreach(int id in back)Bag[id]++;
        if(i==0)b.CPU=v;
        if(i==1)b.Battery=v;
        if(i==2)b.Plating=v;
        if(i==3){b.Tool=v;b.Hp=Math.Min(b.Hp,b.Max);licensed.Add(b.Serial);}
        note=sockets[i]+" fitted.   "+back.Count+" components returned.";Sound.Play("pickup");
    }
    void FitKey(Keys k){
        if(k==Keys.Escape||k==Keys.Back){fitting=false;note="";return;}
        if(k==Keys.Left||k==Keys.A)FitStep(-1);
        if(k==Keys.Right||k==Keys.D)FitStep(1);
        if(k==Keys.Up||k==Keys.W||k==Keys.Down||k==Keys.S){slotFit=(slotFit+(k==Keys.Up||k==Keys.W?3:1))%4;note="";}
        if(k==Keys.Enter||k==Keys.Space)ApplyFit();
    }
    void FitMouse(double x,double y,bool click){
        if(!click)return;
        if(x<45||x>275||y<17||y>162||y<48||y>149){FitKey(Keys.Escape);return;}
        if(x>=178&&x<=267&&y>=124&&y<=138){ApplyFit();return;}
        int i=(int)((y-53)/18);
        if(x<51||x>166||y<53||i>3)return;
        slotFit=i;note="";if(x<67||x>149)FitStep(x<67?-1:1);
    }
    void DrawFit(Battle.PenSet p,string ok,string backKey){
        var white=Color.FloralWhite;var muted=Color.Silver;var teal=Color.PaleTurquoise;
        var candidate=Prototype();int i=slotFit;
        for(int j=0;j<4;j++){
            int y=53+18*j;var col=j==i?Color.Black:white;
            p.Badge(51,y,115,16,j==i?white:Color.FromArgb(39,41,42),1);
            p.Text("‹",58,y+8,7,col,1);p.Text("›",159,y+8,7,col,1);
            p.Text(sockets[j].ToUpperInvariant(),68,y+8,4,col);
            p.Text(upgrades[j][picks[j]]+(Installed(j)==picks[j]?"  •":""),150,y+8,4.45f,col,2);
        }
        p.Text(i==3?candidate.AttackInfo:help[i][picks[i]],52,130,4.5f,teal);
        PreviewUnit(p,candidate,(int)(clock*5)%4,223,49,1.3f);
        p.Text(candidate.Max+" HP     "+candidate.Steps+" MOVE     "+candidate.Capacity+" SPECIAL",223,91,4.25f,white,1);
        List<int> need,back;Exchange(out need,out back);
        var unique=new List<int>();foreach(int id in need)if(!unique.Contains(id))unique.Add(id);
        bool locked=i==0&&picks[0]==3&&!labPlan;
        if(locked)p.Text("Hidden lab blueprint required",223,109,4.3f,Color.Wheat,1);
        else if(need.Count==0)p.Text(i==3?candidate.SkillInfo:"No additional parts",223,109,4.1f,muted,1);
        else for(int j=0;j<unique.Count;j++){
            int id=unique[j],n=need.FindAll(k=>k==id).Count;float x=181+23*(j%4),y=103+13*(j/4);
            ItemIcon(p.G,p.S,id,x-5,y,9,255);p.Text(Bag[id]+"/"+n,x+1,y,4, Bag[id]>=n?white:Color.LightSalmon);
        }
        p.Badge(178,124,89,13,white,1);p.Text(ok+"   Fit "+sockets[i],222,130,4.8f,Color.Black,1);
        p.Text(note!=""?note:"Fit one slot at a time. Replaced components return to your pack.",51,145,4.55f,white);
        p.Text("‹  ›    Change       •    Installed        "+backKey+"    Crew",51,156,4.4f,muted);
    }
    void WriteMods(BinaryWriter w){
        w.Write(0x4D4F4431);w.Write(labPlan);
        foreach(var b in Crew){w.Write(b.CPU);w.Write(b.Battery);w.Write(b.Plating);}WriteEvents(w);
    }
    void ReadMods(BinaryReader r){
        if(r.BaseStream.Position==r.BaseStream.Length)return;
        if(r.ReadInt32()!=0x4D4F4431)throw new InvalidDataException();
        labPlan=r.ReadBoolean();
        foreach(var b in Crew){b.CPU=ReadBound(r,3);b.Battery=ReadBound(r,1);b.Plating=ReadBound(r,2);}ReadEvents(r);
    }
}