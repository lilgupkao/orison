using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;

sealed partial class World {
    readonly Dictionary<Sheet,Bitmap> previews=new Dictionary<Sheet,Bitmap>();
    readonly Dictionary<Sheet,int[]> versions=new Dictionary<Sheet,int[]>();
    void PrintSprite(Battle.PenSet p,string name,int f,int r,float x,float y,float scale){
        var s=Art[name];Bitmap img;
        if(!previews.TryGetValue(s,out img)||versions[s]!=s.Pixels){
            if(img!=null)img.Dispose();
            img=new Bitmap(s.Width*s.Cols,s.Height*s.Rows,PixelFormat.Format32bppArgb);
            var data=img.LockBits(new Rectangle(0,0,img.Width,img.Height),ImageLockMode.WriteOnly,img.PixelFormat);
            Marshal.Copy(s.Pixels,0,data.Scan0,s.Pixels.Length);img.UnlockBits(data);
            versions[s]=s.Pixels;previews[s]=img;
        }
        p.G.DrawImage(img,new RectangleF((x-s.Width*scale*.5f)*p.S,y*p.S,s.Width*scale*p.S,s.Height*scale*p.S),
            new RectangleF(s.Width*f,s.Height*r,s.Width,s.Height),GraphicsUnit.Pixel);
    }
    void AssemblyPopup(Battle.PenSet p,Companion bot){
        float left=(float)(assembledUntil-clock);
        float y=60+6*(float)Math.Pow(Math.Max(0,1-(AssemblySeconds-left)/.18),3);
        var white=Color.FromArgb(249,247,236);
        var ink=Color.FromArgb(22,23,23);
        var accent=Color.FromArgb(163,225,206);
        p.Box(0,0,320,180,Color.FromArgb(186,8,9,10));
        p.Badge(94,y,132,60,white,2);
        p.Badge(94.4f,y+.4f,131.2f,59.2f,ink,1.8f);
        p.Text("ASSEMBLY COMPLETE",160,y+8,4.85f,white,1);
        p.Box(100,y+15,120,.3f,Color.FromArgb(72,76,74));
        PreviewUnit(p,bot,(int)(clock*6)%4,121,y+17,1.3f);
        p.Text(bot.Name.ToUpperInvariant(),146,y+25,6.7f,white);
        p.Text(Companion.Tools[bot.Tool]+"   /   "+bot.Max+" HP",146,y+35,4.55f,white);
        p.Text(bot.Active?"Joined your party":"Sent to reserve",146,y+46,4.7f,accent);
        p.Box(100,y+56,120,.45f,Color.FromArgb(72,76,74));
        p.Box(100,y+56,120*left/(float)AssemblySeconds,.45f,accent);
    }
    void CampPanel(Battle.PenSet p,string ok,string back){
        var paper=Color.FromArgb(248,247,241);var gray=Color.FromArgb(178,180,176);
        var black=Color.FromArgb(20,21,21);var seam=Color.FromArgb(75,78,75);
        p.Box(0,0,320,180,Color.FromArgb(90,9,10,10));
        int extra=section==1?BuildShift:0;
        p.Badge(41-extra,15,238+2*extra,150,Color.FromArgb(240,16,17,17),1.4f);
        p.Text(section==1?(custom?"ASSEMBLY":"BLUEPRINTS"):"CAMP   /   "+(day+1).ToString("00"),51-extra,24,5.25f,paper);
        if(section==1){
            string toggle=Input==PadType.None?"I":Input==PadType.Sony?"△":Input==PadType.Usb?"4":"Y";
            p.Text(toggle+"     "+(custom?"Blueprints":"Crafting table")+"    ›",253+extra,24,4.55f,paper,2);
            PatternLegend(p);
        }else p.Text(Health+" / 12 HP      ·      "+Deployment+" / 2 Crew",252,24,4.4f,gray,2);
        p.Text("×",268+extra,24,6,paper,1);
        p.Box(51-extra,32,218+2*extra,.35f,seam);
        for(int i=0;i<6;i++){
            float x=68.4f+i*36.7f;
            p.Text(sections[i].ToUpperInvariant(),x,40,4.6f,i==section?paper:gray,1);
            if(i==section)p.Box(x-12,46,24,.8f,paper);
        }
        p.Box(51-extra,47,218+2*extra,.35f,seam);
        if(section==1){
            DrawPatterns(p,custom?draft:Blueprint(recipe));
            var state=p.G.Save();
            p.G.TranslateTransform(-BuildShift*p.S,0);
            if(custom)CraftPanel(p,ok,back);else Catalog(p,ok);
            p.G.Restore(state);return;
        }
        if(fitting){DrawFit(p,ok,back);return;}
        var rows=Rows();
        for(int i=0;i<rows.Length;i++){
            float y=53+14*i;bool highlight=i==row;var col=highlight?black:paper;
            if(highlight)p.Box(51,y,105,13,paper);
            if(highlight&&CycleRow){p.Text("‹",57,y+6.25f,7,col,1);p.Text("›",150,y+6.25f,7,col,1);}
            p.Text(rows[i],65,y+6.35f,5.1f,col,0,highlight);
        }
        p.Box(162,53,.35f,84,seam);
        string headline="",sub="",explain="";
        var u=Selected;
        int f=(int)(clock*5)%8;
        if(section==0){
            PrintSprite(p,"camp",f,cloth+(bench?3:0),216,51,.76f);
            headline=AtFire?"Hearth   /   "+(bench?"Workshop":"Field station"):"Camp is out of reach";
            sub="Flowers   "+Herbs+"       Potions   "+Bag[6]+"       Cores   "+Bag[12];
            explain=new[]{"Restore HP and mend each bot by 1.","2 flowers   /   +4 HP and 1 starting focus.","5 flowers + 2 pure water   /   Potion.","Choose a new color for your shelter.","Resume from here on the next launch."}[row];
        }else if(section==2&&u!=null){
            PreviewUnit(p,u,f%4,216,49,1.65f);
            headline=u.Name+"   /   "+(u.Hp==0?"Offline":u.Active?"Deployed":"Reserve");
            sub=u.Hp+" / "+u.Max+" HP      "+u.Steps+" step"+(u.Steps==1?"":"s")+"      Range "+u.Reach;
            explain=u.AttackInfo;
            if(row==0)explain=Companion.Drives[u.Drive]+"   ·   "+Companion.Tools[u.Tool];
            if(row==2)explain=bench?"Bench installed   /   Free repairs.":"One cell restores all HP.";
            if(row==3)explain="Change CPU, battery, armor or weapon.";
            if(row==4)explain="Recover parts and half the wire.";
        }else if(section==2){
            PrintSprite(p,"camp",f,3+cloth,216,51,.76f);
            headline="Your crew is empty";sub="Build up to six companions.";explain="Hunt Fotia and Vesper south of the gate.";
        }else if(section==3){
            if(row<4){
                PrintSprite(p,"parts",9+row%2,0,216,58,2.35f);
                headline=names[22+row%2];sub=edge[row%2]+" / 12 strikes   ·   +1 power";
            }else{
                PrintSprite(p,"camp",f,3+cloth,216,50,.69f);
                headline="Repair bench";sub=bench?"Installed":"Unlock free repairs for the crew.";
            }
            explain=row<2?"Permanently upgrades this weapon.":row==4?"Applies at every camp.":"Restore 12 powered strikes.";
        }else if(section==4){
            PrintSprite(p,"echo",f,5,216,50,.95f);
            headline=merchantStock>0?"Sella   /   "+merchantStock+" trades left":"Merchant away";
            sub="Cores   "+Bag[12]+"       Owned   "+Bag[goods[offer]];
            explain=merchantStock>0?"Spare parts for robot cores.":"Visits after rests 1, 4, 7 and so on.";
        }else{
            bool found=(finds&(1<<row))!=0;
            if(found)PrintSprite(p,"echo",f,row,216,49,1);
            else p.Text("?",216,75,14,gray,1);
            if(found&&row==0)PrintSprite(p,"teacher",f,0,228,66,1);
            headline=found?chapters[row]:"Unrecorded";
            sub=found?"Read this memory again.":"Look for a thing left behind.";
            explain=found?"Recovered   /   "+names[souvenirs[row]]:
                new[]{"West of Pax, near the old school.","Below the east gate, near Mara.","Westbound road before Brinehook.","West of the Relay Nine cistern.","Beneath the eye in Orison."}[row];
        }
        p.Text(headline,216,107,5.5f,paper,1);
        p.Text(sub,216,116,4.6f,gray,1,false);
        int[] bill=Bill();
        if(bill.Length>0){
            var costs=new List<int>();
            foreach(int id in bill)if(!costs.Contains(id))costs.Add(id);
            float pitch=Math.Min(31,102f/costs.Count);
            for(int i=0;i<costs.Count;i++){
                int id=costs[i],n=Array.FindAll(bill,j=>j==id).Length;
                float x=216+pitch*(i-(costs.Count-1)*.5f);
                ItemIcon(p.G,p.S,id,x-4,129,10,Bag[id]<n?119:255);
                p.Text(Bag[id]+"/"+n,x+1,129,3.9f,Bag[id]<n?gray:paper);
            }
        }else if(section==2)p.Text("Rack   "+(Crew.Count==0?0:selected+1)+" / "+Crew.Count,216,129,4.5f,gray,1);
        p.Box(51,140,218,.35f,seam);
        p.Text(note.Length>0?note:explain,51,147,4.75f,paper,0,false);
        string switcher=Input==PadType.None?"Q / E":Input==PadType.Sony?"L1 / R1":Input==PadType.Usb?"5 / 6":"LB / RB";
        p.Text(switcher+"   Tabs       "+(CycleRow?"‹  ›   Change":"")+"     "+ok+"   Select      "+back+"   Close",51,157,4.3f,gray);
        if(AssemblyVisible)AssemblyPopup(p,u);

    }
}