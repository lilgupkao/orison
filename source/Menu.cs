using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

enum MenuPage { Root, NewSlots, ContinueSlots, Confirm, Settings }

sealed class TitleMenu {
    public MenuPage Page;
    public int Cursor;
    public int SlotCursor;
    public int Setting;
    public int PendingSlot;
    public bool ConfirmOverwrite;
    public bool LaunchDemo;
    public bool LaunchStoryNew;
    public bool LaunchStoryLoad;
    public bool Quit;
    public bool ToggleFullscreen;
    public PadType Prompts;
    public readonly TitleScene Scene=new TitleScene();
    double time,fade;
    PadState lastPad;
    int held;
    double repeat;
    string notice="";
    double noticeTime;
    MenuPage shown=MenuPage.Root;
    readonly RectangleF[] hits=new RectangleF[8];
    int hitCount;
    static readonly string[] RootItems={"New Game","Continue","Demo","Settings","Quit"};
    static readonly Color Cream=Color.FromArgb(232,228,220);
    static readonly Color Dim=Color.FromArgb(150,148,142);
    static readonly Color Faint=Color.FromArgb(96,94,90);
    static readonly Color Lit=Color.FromArgb(246,242,234);
    public bool ContinueOpen {get{return Slots.AnyReady();}}
    public void Reset(){
        Page=MenuPage.Root;Cursor=0;SlotCursor=0;Setting=0;
        LaunchDemo=LaunchStoryNew=LaunchStoryLoad=Quit=false;
        fade=0;noticeTime=0;shown=MenuPage.Root;
    }
    public void Tick(double dt){
        time+=dt;
        Scene.Tick(dt);
        fade=Math.Min(1,fade+dt*3.2);
        if(noticeTime>0)noticeTime-=dt;
        if(shown!=Page){shown=Page;fade=0;}
    }
    public void Note(string text){notice=text;noticeTime=2.4;}
    int RootCount {get{return RootItems.Length;}}
    bool RootEnabled(int i){
        if(i==1)return ContinueOpen;
        return true;
    }
    void Move(int dir){
        if(Page==MenuPage.Root){
            for(int n=0;n<RootCount;n++){
                Cursor=(Cursor+dir+RootCount)%RootCount;
                if(RootEnabled(Cursor))break;
            }
            Sound.Play("open");
        }else if(Page==MenuPage.NewSlots||Page==MenuPage.ContinueSlots){
            SlotCursor=(SlotCursor+dir+5)%5;
            Sound.Play("open");
        }else if(Page==MenuPage.Confirm){
            Cursor=1-Cursor;Sound.Play("open");
        }else if(Page==MenuPage.Settings){
            Setting=(Setting+dir+5)%5;Sound.Play("open");
        }
    }
    void Adjust(int dir){
        if(Page!=MenuPage.Settings)return;
        if(Setting==0)Sound.Volume=Math.Max(0,Math.Min(100,Sound.Volume+dir*10));
        else if(Setting==1)Music.Volume=Math.Max(0,Math.Min(100,Music.Volume+dir*10));
        else if(Setting==2)Options.Zoom=Math.Max(60,Math.Min(160,Options.Zoom+dir*20));
        else if(Setting==3){Options.Fullscreen=!Options.Fullscreen;ToggleFullscreen=true;}
        Options.Save();
        Sound.Play("open");
    }
    public void Back(){
        if(Page==MenuPage.Root)return;
        if(Page==MenuPage.Confirm){Page=MenuPage.NewSlots;Cursor=0;Sound.Play("open");return;}
        Cursor=Page==MenuPage.ContinueSlots?1:Page==MenuPage.Settings?3:0;
        Page=MenuPage.Root;
        Sound.Play("open");
    }
    public void Confirm(){
        if(Page==MenuPage.Root){
            if(!RootEnabled(Cursor)){Note("No story save yet");Sound.Play("alert");return;}
            if(Cursor==0){Page=MenuPage.NewSlots;SlotCursor=0;Sound.Play("open");}
            else if(Cursor==1){Page=MenuPage.ContinueSlots;SlotCursor=FirstReady();Sound.Play("open");}
            else if(Cursor==2){LaunchDemo=true;Sound.Play("open");}
            else if(Cursor==3){Page=MenuPage.Settings;Setting=0;Sound.Play("open");}
            else Quit=true;
            return;
        }
        if(Page==MenuPage.NewSlots){
            if(SlotCursor==4){Back();return;}
            var info=Slots.Read(SlotCursor);
            PendingSlot=SlotCursor;
            if(info.State==SlotState.Empty){LaunchStoryNew=true;Sound.Play("open");}
            else{Page=MenuPage.Confirm;ConfirmOverwrite=true;Cursor=1;Sound.Play("alert");}
            return;
        }
        if(Page==MenuPage.ContinueSlots){
            if(SlotCursor==4){Back();return;}
            var info=Slots.Read(SlotCursor);
            if(info.State!=SlotState.Ready){Note(info.State==SlotState.Damaged?"Slot damaged":"Slot empty");Sound.Play("alert");return;}
            PendingSlot=SlotCursor;LaunchStoryLoad=true;Sound.Play("open");
            return;
        }
        if(Page==MenuPage.Confirm){
            if(Cursor==0){LaunchStoryNew=true;Sound.Play("open");}
            else{Page=MenuPage.NewSlots;Cursor=0;Sound.Play("open");}
            return;
        }
        if(Page==MenuPage.Settings){
            if(Setting==3)Adjust(1);
            else if(Setting==4)Back();
        }
    }
    int FirstReady(){
        for(int i=0;i<Slots.Count;i++)if(Slots.Read(i).State==SlotState.Ready)return i;
        return 0;
    }
    public void Key(Keys k){
        if(k==Keys.Up||k==Keys.W)Move(-1);
        else if(k==Keys.Down||k==Keys.S)Move(1);
        else if(k==Keys.Left||k==Keys.A)Adjust(-1);
        else if(k==Keys.Right||k==Keys.D)Adjust(1);
        else if(k==Keys.Enter||k==Keys.Space||k==Keys.E)Confirm();
        else if(k==Keys.Escape||k==Keys.Back)Back();
    }
    public void Pad(PadState pad,double dt){
        PadKey pressed=pad.Buttons&~lastPad.Buttons;
        lastPad=pad;
        if(pad.Type==PadType.None){held=0;return;}
        Prompts=pad.Type;
        if((pressed&PadKey.Fullscreen)!=0)ToggleFullscreen=true;
        if((pressed&PadKey.Confirm)!=0){Confirm();held=0;return;}
        if((pressed&PadKey.Back)!=0){Back();held=0;return;}
        int dir=0;
        if(pad.Y<-.4)dir=-1;else if(pad.Y>.4)dir=1;
        int side=0;
        if(pad.X<-.4)side=-1;else if(pad.X>.4)side=1;
        if(dir==0&&side==0){held=0;return;}
        int code=dir!=0?dir:side*3;
        if(held==code){repeat-=dt;if(repeat>0)return;repeat=.16;}
        else{held=code;repeat=.32;}
        if(dir!=0)Move(dir);
        else Adjust(side);
    }
    public void Mouse(int x,int y,bool click,bool move){
        for(int i=0;i<hitCount;i++){
            if(!hits[i].Contains(x,y))continue;
            if(Page==MenuPage.Root){
                if(RootEnabled(i))Cursor=i;
                if(click)Confirm();
            }else if(Page==MenuPage.NewSlots||Page==MenuPage.ContinueSlots){
                SlotCursor=i;if(click)Confirm();
            }else if(Page==MenuPage.Confirm){
                Cursor=i;if(click)Confirm();
            }else if(Page==MenuPage.Settings){
                Setting=i;
                if(click){
                    if(i<3){
                        float left=hits[i].Left+hits[i].Width*0.42f;
                        float span=Math.Max(1,hits[i].Width*0.38f);
                        int value=(int)Math.Round(Math.Max(0,Math.Min(1,(x-left)/span))*(i==2?5:10));
                        if(i==0)Sound.Volume=value*10;
                        else if(i==1)Music.Volume=value*10;
                        else Options.Zoom=60+value*20;
                        Options.Save();Sound.Play("open");
                    }else Confirm();
                }
            }
            return;
        }
    }
    public void Draw(Graphics g,int winW,int winH){
        LayoutQuiet(winW,winH);
        Scene.Present(g,winW,winH);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        hitCount=0;
        float left,top,scale;
        Place(winW,winH,out left,out top,out scale);
        using(var title=TitleType.Title(42*scale))
        using(var body=TitleType.Body(22*scale))
        using(var small=TitleType.Body(16*scale)){
            TitleType.Draw(g,Title.Name,title,Cream,left,top);
            float y=top+58*scale;
            if(Page==MenuPage.Root)DrawRoot(g,body,left,y,scale);
            else if(Page==MenuPage.NewSlots||Page==MenuPage.ContinueSlots)DrawSlots(g,body,small,left,y,scale);
            else if(Page==MenuPage.Confirm)DrawConfirm(g,body,left,y,scale);
            else DrawSettings(g,body,small,left,y,scale);
            if(noticeTime>0)TitleType.Draw(g,notice,small,Dim,left,winH-36*scale);
        }
        if(fade<1){
            int a=(int)((1-fade)*180);
            using(var veil=new SolidBrush(Color.FromArgb(a,0,0,0)))
                g.FillRectangle(veil,0,0,winW,winH);
        }
    }
    void Place(int winW,int winH,out float left,out float top,out float scale){
        scale=Math.Max(0.7f,Math.Min(winW/1280f,winH/720f));
        left=Math.Max(28,winW*0.07f);
        top=Math.Max(36,winH*0.16f);
    }
    void LayoutQuiet(int winW,int winH){
        float left,top,scale;
        Place(winW,winH,out left,out top,out scale);
        int cover=TitleScene.CoverScale(winW,winH);
        int ox=(winW-TitleScene.W*cover)/2,oy=(winH-TitleScene.H*cover)/2;
        int x0=(int)((left-ox)/cover)-2;
        int y0=(int)((top-oy)/cover)-2;
        int x1=(int)((left+280*scale-ox)/cover)+2;
        int y1=(int)((top+340*scale-oy)/cover)+2;
        Scene.SetQuiet(x0,y0,x1,y1);
    }
    void AddHit(float x,float y,float w,float h){
        if(hitCount<hits.Length)hits[hitCount++]=new RectangleF(x,y,w,h);
    }
    void DrawRoot(Graphics g,Font body,float left,float y,float scale){
        float row=34*scale;
        for(int i=0;i<RootCount;i++){
            bool on=Cursor==i;
            bool enabled=RootEnabled(i);
            Color col=!enabled?Faint:(on?Lit:Dim);
            if(on&&enabled){
                using(var pen=new Pen(Color.FromArgb(180,220,214,200),Math.Max(1,scale)))
                    g.DrawLine(pen,left,y+26*scale,left+18*scale,y+26*scale);
            }
            TitleType.Draw(g,RootItems[i],body,col,left+(on&&enabled?26*scale:0),y);
            AddHit(left,y,220*scale,row);
            y+=row;
        }
    }
    void DrawSlots(Graphics g,Font body,Font small,float left,float y,float scale){
        TitleType.Draw(g,Page==MenuPage.NewSlots?"New Game":"Continue",body,Cream,left,y);
        y+=42*scale;
        float row=36*scale;
        for(int i=0;i<4;i++){
            var info=Slots.Read(i);
            bool on=SlotCursor==i;
            bool usable=Page==MenuPage.NewSlots||info.State==SlotState.Ready;
            Color col=!usable?Faint:(on?Lit:Dim);
            TitleType.Draw(g,"Slot "+(i+1),body,col,left,y);
            TitleType.Draw(g,SlotText(info),small,col,left+110*scale,y+4*scale);
            AddHit(left,y,360*scale,row);
            y+=row;
        }
        Color back=SlotCursor==4?Lit:Dim;
        TitleType.Draw(g,"Back",body,back,left,y);
        AddHit(left,y,160*scale,row);
    }
    static string SlotText(SlotInfo info){
        if(info.State==SlotState.Empty)return "Empty";
        if(info.State==SlotState.Damaged)return "Damaged";
        int m=info.PlaySeconds/60,s=info.PlaySeconds%60;
        return info.Saved.ToLocalTime().ToString("dd MMM  HH:mm")+"    "+m+"m "+s.ToString("D2")+"s";
    }
    void DrawConfirm(Graphics g,Font body,float left,float y,float scale){
        TitleType.Draw(g,"Overwrite slot "+(PendingSlot+1)+"?",body,Cream,left,y);
        y+=48*scale;
        TitleType.Draw(g,"Yes",body,Cursor==0?Lit:Dim,left,y);
        AddHit(left,y,80*scale,32*scale);
        TitleType.Draw(g,"No",body,Cursor==1?Lit:Dim,left+90*scale,y);
        AddHit(left+90*scale,y,80*scale,32*scale);
    }
    void DrawSettings(Graphics g,Font body,Font small,float left,float y,float scale){
        TitleType.Draw(g,"Settings",body,Cream,left,y);
        y+=42*scale;
        string[] labels={"Game volume","Music volume","World zoom","Fullscreen","Back"};
        int[] values={Sound.Volume,Music.Volume,Options.Zoom,Options.Fullscreen?1:0,0};
        float row=40*scale;
        for(int i=0;i<5;i++){
            bool on=Setting==i;
            Color col=on?Lit:Dim;
            TitleType.Draw(g,labels[i],body,col,left,y);
            if(i<3){
                float barX=left+190*scale;
                float barW=120*scale;
                float barY=y+16*scale;
                using(var track=new Pen(Color.FromArgb(120,170,168,160),Math.Max(1,scale)))
                    g.DrawLine(track,barX,barY,barX+barW,barY);
                int fill=i==2?(Options.Zoom-60)*100/100:values[i];
                float filled=barW*fill/100f;
                using(var pen=new Pen(on?Lit:Dim,Math.Max(1.5f,1.6f*scale)))
                    g.DrawLine(pen,barX,barY,barX+filled,barY);
                string pct=values[i]+"%";
                TitleType.Draw(g,pct,small,col,barX+barW+16*scale,y+2*scale);
            }else if(i==3){
                TitleType.Draw(g,Options.Fullscreen?"On":"Off",small,col,left+190*scale,y+2*scale);
            }
            AddHit(left,y,420*scale,row);
            y+=row;
        }
    }
    public void DisposeScene(){Scene.Dispose();}
}
