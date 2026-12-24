using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

sealed partial class World {
    internal readonly List<Thing> lines=new List<Thing>();
    internal int links,site,cell,switches;
    void LoadSites(){
        Add("expedition/sites",64,64,4,4,32,52);
        for(int z=1;z<=2;z++)foreach(string entry in File.ReadLines("art/expedition/"+regionsNew[z]+".txt")){
            string[] s=entry.Split(' ');
            if(s[0]!="hub"||s[3]!="7"&&s[3]!="22")continue;
            int x=int.Parse(s[1])+5000*z+80,y=int.Parse(s[2])+64;
            if(!Open(x,y)||!Open(x,y+12)){x-=125;y-=6;}
            var terminal=Place("sites",x,y,lines.Count);
            terminal.Radius=15;solid.Add(terminal);lines.Add(terminal);
        }
    }
    void WriteSites(BinaryWriter a){a.Write(links);a.Write(forged[0]);a.Write(forged[1]);WriteMods(a);}
    void ReadSites(BinaryReader r){links=ReadBound(r,15);if(r.BaseStream.Position==r.BaseStream.Length)return;forged[0]=r.ReadBoolean();forged[1]=r.ReadBoolean();ReadMods(r);}
    bool Linked(int i){return (links&(1<<i))!=0;}
    void LinkStation(Thing o){
        site=lines.IndexOf(o);
        if(Linked(site)){
            int dest=site^1;
            if(!Linked(dest)){Notice("Repair the other terminal   /   "+(dest%2==1?"Southeast":"Northwest"));return;}
            Arrive(lines[dest].X,lines[dest].Y+12,"Freight line   /   "+(dest%2==1?"South spur":"North spur"));return;
        }
        switches=511;cell=4;
        foreach(int j in new[]{0,4,site%2==0?5:2,site%2==0?8:7})Flip(j);
        Panel=8;Sound.Play("open");
    }
    void Flip(int key){
        for(int j=0;j<9;j++){
            int dx=Math.Abs(j%3-key%3),dy=Math.Abs(j/3-key/3);
            if(site<2?dx==0||dy==0:dx+dy<=1)switches^=1<<j;
        }
    }
    void SwitchKey(Keys k){
        if(k==Keys.Back||k==Keys.Escape){Panel=0;return;}
        if(k==Keys.Left||k==Keys.A)cell=cell/3*3+(cell+2)%3;
        if(k==Keys.Right||k==Keys.D)cell=cell/3*3+(cell+1)%3;
        if(k==Keys.Up||k==Keys.W)cell=(cell+6)%9;
        if(k==Keys.Down||k==Keys.S)cell=(cell+3)%9;
        if(k!=Keys.Enter&&k!=Keys.Space&&k!=Keys.E)return;
        Flip(cell);
        if(switches==511){
            links|=1<<site;Panel=0;
            int id=new[]{27,25,28,16}[site];Bag[id]+=3;Acquired(id,lines[site],3);Sound.Play("pickup");
            Notice(Linked(site^1)?"Freight online   ·   Interact again to ride":site%2==0?"Next terminal southeast":"Next terminal northwest");
        }
    }
    void SwitchMouse(double x,double y,bool click){
        if(x>=130&&x<190&&y>=53&&y<113){cell=(int)(x-130)/20+3*((int)(y-53)/20);if(click)SwitchKey(Keys.Enter);}
        else if(click)Panel=0;
    }
    void SwitchPanel(Battle.PenSet p,string ok,string leave){
        var ink=Color.FromArgb(245,15,16,20);var fg=Color.FloralWhite;
        p.Badge(80,26,160,128,ink,3);
        p.Text(site<2?"WIND ARRAY":"PRESSURE LOCK",160,39,6,fg,1);
        for(int j=0;j<9;j++){
            int x=130+20*(j%3),y=53+20*(j/3);
            if(j==cell)p.Badge(x,y,20,20,fg,2);
            p.Badge(x+1,y+1,18,18,Color.FromArgb(42,43,49),2);
            p.Badge(x+5,y+5,10,10,(switches&(1<<j))==0?Color.FromArgb(77,78,86):site<2?Color.Wheat:Color.PaleTurquoise,2);
        }
        p.Text("Light all nine   /   Flip "+(site<2?"row and column":"centre and neighbours"),160,125,4.65f,fg,1);
        p.Text(ok+"   Flip      "+leave+"   Reset & exit",160,142,4.5f,Color.Silver,1);
    }
}