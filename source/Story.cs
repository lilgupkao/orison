using System;
using System.Windows.Forms;

// Opening sequence for a new story slot. Replace the body of Play when the
// cutscene is written. New Game always comes through here before the story game.
static class StoryCutscene {
    public static void Play(StoryGame game){
        game.BeginCutscene();
    }
}

sealed class StoryGame {
    public int Slot;
    public int PlaySeconds;
    public int Progress;
    public bool Cutscene;
    public bool Done;
    public bool ReturnToTitle;
    public double Clock {get{return clock;}}
    double clock,saveClock,cutTime,playClock;
    string note="";
    double noteTime;
    public void StartNew(int slot){
        Slot=slot;PlaySeconds=0;Progress=0;Done=false;ReturnToTitle=false;
        playClock=0;clock=0;saveClock=0;
        Slots.Write(Slot,PlaySeconds,Progress);
        StoryCutscene.Play(this);
    }
    public void Continue(int slot){
        var info=Slots.Load(slot);
        Slot=slot;PlaySeconds=info.PlaySeconds;Progress=info.Progress;
        Cutscene=false;Done=false;ReturnToTitle=false;clock=0;saveClock=0;playClock=info.PlaySeconds;
        note="Slot "+(slot+1)+" restored.";noteTime=2.4;
    }
    public void BeginCutscene(){
        Cutscene=true;cutTime=0;
    }
    public void Tick(double dt){
        clock+=dt;
        if(noteTime>0)noteTime-=dt;
        if(Cutscene){
            cutTime+=dt;
            if(cutTime>=2.6)FinishCutscene();
            return;
        }
        playClock+=dt;
        PlaySeconds=(int)playClock;
        saveClock+=dt;
        if(saveClock>=8){Save();saveClock=0;}
    }
    public void FinishCutscene(){
        if(!Cutscene)return;
        Cutscene=false;
        Save();
    }
    public void Save(){
        if(Slots.Write(Slot,PlaySeconds,Progress)){note="Saved to slot "+(Slot+1)+".";noteTime=2;}
        else{note="Could not save. Check folder permissions.";noteTime=2.4;}
    }
    public void Key(Keys k){
        if(Cutscene){
            if(k==Keys.Enter||k==Keys.Space||k==Keys.E||k==Keys.Escape||k==Keys.Back)FinishCutscene();
            return;
        }
        if(k==Keys.Left||k==Keys.A||k==Keys.Right||k==Keys.D||k==Keys.Up||k==Keys.W||k==Keys.Down||k==Keys.S){
            Progress++;return;
        }
        if(k==Keys.Enter||k==Keys.E||k==Keys.Space){Save();return;}
        if(k==Keys.Escape||k==Keys.Back||k==Keys.F10){Save();ReturnToTitle=true;}
    }
    public void Draw(Pixels p,TitleArt scene,TitleArt fire,double time){
        p.Blit(scene,0,0);
        int frame=((int)(time*8))%4;
        p.Blit(fire.Pixels,fire.W,fire.H,42,146,frame*12,0,12,14);
        PixelFont.DrawShadow(p,Title.Name.ToUpperInvariant(),160,18,unchecked((int)0xFFE8D8B0),2,1);
        if(Cutscene){
            float t=(float)Math.Min(1,cutTime/0.6);
            int fade=(int)((1-t)*180);
            if(cutTime>2.1)fade=(int)((cutTime-2.1)/0.5*180);
            if(fade>0){
                int a=Math.Min(255,fade);
                for(int i=0;i<p.Data.Length;i++){
                    int q=p.Data[i];
                    p.Data[i]=unchecked((int)0xFF000000)|((((q&0xff00ff)*(255-a))/255)&0xff00ff)|
                        (((((q&0xff00)*(255-a))/255)&0xff00));
                }
            }
            // Keep the plug-in point silent: no invented story text.
            PixelFont.DrawShadow(p,"ENTER",160,160,unchecked((int)0xFFC8C0A8),1,1);
            return;
        }
        p.Fill(70,48,180,96,unchecked((int)0xFF121414));
        p.Fill(70,48,180,1,unchecked((int)0xFFC4A45C));
        p.Fill(70,143,180,1,unchecked((int)0xFFC4A45C));
        PixelFont.DrawShadow(p,"SLOT "+(Slot+1),160,60,unchecked((int)0xFFE8D8B0),1,1);
        PixelFont.DrawShadow(p,"STORY GAME",160,74,unchecked((int)0xFFE8D8B0),1,1);
        PixelFont.DrawShadow(p,"NO STORY WRITTEN YET",160,90,unchecked((int)0xFFC8C0A8),1,1);
        PixelFont.DrawShadow(p,"TIME  "+(PlaySeconds/60)+"M "+(PlaySeconds%60).ToString("D2")+"S",160,104,unchecked((int)0xFFC8C0A8),1,1);
        PixelFont.DrawShadow(p,"STEPS  "+Progress,160,116,unchecked((int)0xFFC8C0A8),1,1);
        PixelFont.DrawShadow(p,"ENTER SAVE    ESC TITLE",160,132,unchecked((int)0xFFE8D8B0),1,1);
        if(noteTime>0)PixelFont.DrawShadow(p,note,160,160,unchecked((int)0xFFE8D8B0),1,1);
    }
}
