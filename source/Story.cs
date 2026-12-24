using System;
using System.Drawing;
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
    public void Draw(Graphics g,TitleScene scene,double time,int winW,int winH){
        scene.SetQuiet(0,0,-1,-1);
        scene.Present(g,winW,winH);
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
        float scale=Math.Max(0.7f,Math.Min(winW/1280f,winH/720f));
        float left=Math.Max(28,winW*0.07f);
        float top=Math.Max(36,winH*0.16f);
        Color cream=Color.FromArgb(232,228,220);
        Color dim=Color.FromArgb(150,148,142);
        using(var title=TitleType.Title(42*scale))
        using(var body=TitleType.Body(22*scale))
        using(var small=TitleType.Body(16*scale)){
            TitleType.Draw(g,Title.Name,title,cream,left,top);
            if(Cutscene){
                // Silent plug-in point. No invented story text.
                int fade=0;
                if(cutTime<0.6)fade=(int)((1-cutTime/0.6)*180);
                else if(cutTime>2.1)fade=(int)((cutTime-2.1)/0.5*180);
                if(fade>0){
                    using(var veil=new SolidBrush(Color.FromArgb(Math.Min(255,fade),0,0,0)))
                        g.FillRectangle(veil,0,0,winW,winH);
                }
                return;
            }
            float y=top+64*scale;
            TitleType.Draw(g,"Slot "+(Slot+1),body,cream,left,y);
            TitleType.Draw(g,"Story game",body,cream,left,y+34*scale);
            TitleType.Draw(g,"No story written yet",small,dim,left,y+72*scale);
            TitleType.Draw(g,"Time  "+(PlaySeconds/60)+"m "+(PlaySeconds%60).ToString("D2")+"s",small,dim,left,y+98*scale);
            TitleType.Draw(g,"Steps  "+Progress,small,dim,left,y+122*scale);
            if(noteTime>0)TitleType.Draw(g,note,small,cream,left,y+160*scale);
        }
    }
}
