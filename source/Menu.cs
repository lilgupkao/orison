using System;
using System.IO;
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
    TitleArt scene,logo,marks,motes,fire;
    double time,fade;
    PadState lastPad;
    int held;
    double repeat;
    string notice="";
    double noticeTime;
    static readonly string[] RootItems={"NEW GAME","CONTINUE","DEMO","SETTINGS","QUIT"};
    static readonly int Cream=unchecked((int)0xFFE8D8B0);
    static readonly int Dim=unchecked((int)0xFF8A8474);
    static readonly int Gold=unchecked((int)0xFFD4B05C);
    static readonly int Ink=unchecked((int)0xFF101214);
    public TitleMenu(){
        scene=new TitleArt("art/title/scene.png");
        logo=new TitleArt("art/title/logo.png");
        marks=new TitleArt("art/title/marks.png");
        motes=new TitleArt("art/title/motes.png");
        fire=new TitleArt("art/title/fire.png");
        fade=0;
    }
    public TitleArt Scene {get{return scene;}}
    public TitleArt Fire {get{return fire;}}
    public bool ContinueOpen {get{return Slots.AnyReady();}}
    public void Reset(){
        Page=MenuPage.Root;Cursor=0;SlotCursor=0;Setting=0;
        LaunchDemo=LaunchStoryNew=LaunchStoryLoad=Quit=false;
        fade=0;noticeTime=0;
    }
    public void Tick(double dt){
        time+=dt;
        fade=Math.Min(1,fade+dt*1.4);
        if(noticeTime>0)noticeTime-=dt;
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
            if(!RootEnabled(Cursor)){Note("NO STORY SAVE YET");Sound.Play("alert");return;}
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
            if(info.State!=SlotState.Ready){Note(info.State==SlotState.Damaged?"SLOT DAMAGED":"SLOT EMPTY");Sound.Play("alert");return;}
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
        if(Page==MenuPage.Root){
            for(int i=0;i<RootCount;i++){
                int iy=RootY(i);
                if(y>=iy-5&&y<=iy+6&&x>=90&&x<=230){
                    if(RootEnabled(i))Cursor=i;
                    if(click)Confirm();
                    return;
                }
            }
        }else if(Page==MenuPage.NewSlots||Page==MenuPage.ContinueSlots){
            for(int i=0;i<5;i++){
                int iy=SlotY(i);
                if(y>=iy-6&&y<=iy+8&&x>=48&&x<=272){
                    SlotCursor=i;if(click)Confirm();return;
                }
            }
        }else if(Page==MenuPage.Confirm){
            if(y>=108&&y<=122){
                if(x>=100&&x<=150){Cursor=0;if(click)Confirm();}
                else if(x>=170&&x<=220){Cursor=1;if(click)Confirm();}
            }
        }else if(Page==MenuPage.Settings){
            for(int i=0;i<5;i++){
                int iy=70+i*16;
                if(y>=iy-6&&y<=iy+8&&x>=70&&x<=250){
                    Setting=i;
                    if(click){
                        if(i<3){
                            int value=(int)Math.Round(Math.Max(0,Math.Min(1,(x-150)/80.0))*(i==2?5:10));
                            if(i==0)Sound.Volume=value*10;
                            else if(i==1)Music.Volume=value*10;
                            else Options.Zoom=60+value*20;
                            Options.Save();Sound.Play("open");
                        }else Confirm();
                    }
                    return;
                }
            }
        }
    }
    static int RootY(int i){return 86+i*14;}
    static int SlotY(int i){return 58+i*18;}
    public void Draw(Pixels p){
        p.Blit(scene,0,0);
        int frame=((int)(time*8))%4;
        p.Blit(fire.Pixels,fire.W,fire.H,42,146,frame*12,0,12,14);
        DrawMotes(p);
        for(int y=78;y<166;y++)for(int x=100;x<220;x++){
            int edge=Math.Min(Math.Min(x-100,219-x),Math.Min(y-78,165-y));
            int keep=edge<4?90+edge*20:150;
            int q=p.Data[y*p.W+x];
            p.Data[y*p.W+x]=unchecked((int)0xFF000000)|((((q&0xff00ff)*keep)>>8)&0xff00ff)|((((q&0xff00)*keep)>>8)&0xff00);
        }
        int logoX=(320-logo.W)/2;
        int bob=(int)Math.Round(Math.Sin(time*1.3));
        p.Blit(logo,logoX,16+bob);
        if(Page==MenuPage.Root)DrawRoot(p);
        else if(Page==MenuPage.NewSlots||Page==MenuPage.ContinueSlots)DrawSlots(p);
        else if(Page==MenuPage.Confirm)DrawConfirm(p);
        else DrawSettings(p);
        if(noticeTime>0)PixelFont.DrawShadow(p,notice,160,168,Cream,1,1);
        if(fade<1){
            int a=(int)((1-fade)*255);
            for(int i=0;i<p.Data.Length;i++){
                int q=p.Data[i];
                p.Data[i]=unchecked((int)0xFF000000)|((((q&0xff00ff)*(255-a))/255)&0xff00ff)|
                    (((((q&0xff00)*(255-a))/255)&0xff00));
            }
        }
    }
    void DrawMotes(Pixels p){
        for(int i=0;i<18;i++){
            double t=time* (8+i%5) + i*17;
            int x=((int)(t*3+i*29)%340)-10;
            int y=20+((int)(Math.Sin(time*0.7+i)*18)+i*11)%140;
            int f=i%4;
            int opacity=140+((int)(Math.Sin(time*2+i)*80));
            p.Blit(motes.Pixels,motes.W,motes.H,x,y,f*8,0,8,8,Math.Max(40,Math.Min(256,opacity)));
        }
        // Water glints.
        for(int i=0;i<7;i++){
            int y=118+i*8;
            int x=160+(int)(Math.Sin(time*1.6+i)*10)+i;
            if(((int)(time*6)+i)%3==0)p.Plot(x,y,unchecked((int)0xFFD0D8C8));
        }
    }
    void DrawRoot(Pixels p){
        for(int i=0;i<RootCount;i++){
            int y=RootY(i);
            bool on=Cursor==i;
            bool enabled=RootEnabled(i);
            int col=!enabled?Dim:(on?Cream:Dim);
            if(on&&enabled){
                int markBob=(int)Math.Round(Math.Sin(time*4));
                p.Blit(marks.Pixels,marks.W,marks.H,108,y-4+markBob,9,0,9,9);
                p.Blit(marks.Pixels,marks.W,marks.H,203,y-4+markBob,9,0,9,9);
            }
            PixelFont.DrawShadow(p,RootItems[i],160,y,col,1,1);
        }
        string hint=File.Exists("stillmere.sav")?"DEMO RESUMES CAMP SAVE":"DEMO STARTS FRESH";
        PixelFont.DrawShadow(p,hint,8,170,Dim,1,0);
        if(!ContinueOpen)PixelFont.DrawShadow(p,"CONTINUE NEEDS A SLOT",312,170,Dim,1,2);
    }
    void DrawSlots(Pixels p){
        p.Fill(28,42,264,124,Ink);
        p.Fill(28,42,264,1,Gold);
        p.Fill(28,165,264,1,Gold);
        PixelFont.DrawShadow(p,Page==MenuPage.NewSlots?"NEW GAME":"CONTINUE",160,48,Cream,1,1);
        for(int i=0;i<4;i++){
            var info=Slots.Read(i);
            int y=SlotY(i);
            bool on=SlotCursor==i;
            bool usable=Page==MenuPage.NewSlots||info.State==SlotState.Ready;
            int col=!usable?Dim:(on?Cream:Dim);
            if(on)p.Blit(marks.Pixels,marks.W,marks.H,36,y-4,9,0,9,9);
            PixelFont.DrawShadow(p,"SLOT "+(i+1),50,y,col,1,0);
            PixelFont.DrawShadow(p,info.Label(),108,y,col,1,0);
        }
        int by=SlotY(4);
        if(SlotCursor==4)p.Blit(marks.Pixels,marks.W,marks.H,36,by-4,9,0,9,9);
        PixelFont.DrawShadow(p,"BACK",50,by,SlotCursor==4?Cream:Dim,1,0);
    }
    void DrawConfirm(Pixels p){
        p.Fill(70,70,180,64,Ink);
        p.Fill(70,70,180,1,Gold);
        p.Fill(70,133,180,1,Gold);
        PixelFont.DrawShadow(p,"OVERWRITE SLOT "+(PendingSlot+1)+"?",160,84,Cream,1,1);
        PixelFont.DrawShadow(p,"YES",118,112,Cursor==0?Cream:Dim,1,1);
        PixelFont.DrawShadow(p,"NO",202,112,Cursor==1?Cream:Dim,1,1);
        if(Cursor==0)p.Blit(marks.Pixels,marks.W,marks.H,96,108,9,0,9,9);
        else p.Blit(marks.Pixels,marks.W,marks.H,180,108,9,0,9,9);
    }
    void DrawSettings(Pixels p){
        p.Fill(56,42,208,124,Ink);
        p.Fill(56,42,208,1,Gold);
        p.Fill(56,165,208,1,Gold);
        PixelFont.DrawShadow(p,"SETTINGS",160,50,Cream,1,1);
        string[] labels={"GAME VOLUME","MUSIC VOLUME","WORLD ZOOM","FULLSCREEN","BACK"};
        int[] values={Sound.Volume,Music.Volume,Options.Zoom,Options.Fullscreen?1:0,0};
        for(int i=0;i<5;i++){
            int y=70+i*16;
            bool on=Setting==i;
            if(on)p.Blit(marks.Pixels,marks.W,marks.H,62,y-4,9,0,9,9);
            PixelFont.DrawShadow(p,labels[i],76,y,on?Cream:Dim,1,0);
            if(i<3){
                PixelFont.DrawShadow(p,values[i]+"%",246,y,on?Cream:Dim,1,2);
                p.Fill(150,y+8,80,1,Dim);
                int fill=i==2?(Options.Zoom-60)*80/100:values[i]*80/100;
                p.Fill(150,y+8,fill,1,on?Gold:Dim);
            }else if(i==3){
                PixelFont.DrawShadow(p,Options.Fullscreen?"ON":"OFF",246,y,on?Cream:Dim,1,2);
            }
        }
    }
}
