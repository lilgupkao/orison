using System;
using System.Drawing;

sealed partial class Battle {
    // Aimed strikes can trade immediate hull damage for permanent subsystem damage.
    int part;
    internal Enemy Guardian {get{return Enemies.Find(e=>e.Hp>0&&(Fixed(e)||e.Kind=="shepherd"||e.Kind=="goliath"));}}
    bool PartMode {get{return Phase==0&&Menu==Aim&&Guardian!=null&&(Unit==null||Unit.Damage>0);}}
    string PartName(Enemy e,int i){
        if(i==0)return "Hull";
        if(i==1)return e.Kind=="choir"?"Tuner":e.Kind=="mother"?"Relay":"Legs";
        if(i==2)return "Gun";
        return e.Plates>0?"Armor":"Core";
    }
    int Integrity(Enemy e,int i){return i==1?e.Legs:i==2?e.Gun:i==3?e.Plates:e.Hp;}
    public void CyclePart(){
        if(!PartMode)return;
        do{part=(part+1)%4;}while(part!=3&&Integrity(Guardian,part)==0);
    }
    void Impact(Enemy e,int power){
        int dealt=power;
        if(e==Guardian&&part>0){
            if(part==3&&e.Plates==0)dealt+=3;
            else if(Integrity(e,part)>0){
                dealt=(power+1)/2;
                int left=Math.Max(0,Integrity(e,part)-power);
                if(part==3)e.Plates=left;
                else if(part==2)e.Gun=left;
                else e.Legs=left;
                if(left==0){
                    reaction=PartName(e,part).ToUpperInvariant()+(part==3?" EXPOSED":" DISABLED");
                    LimitIntent(e);
                }
            }
        }
        e.LastHit=Math.Min(dealt,e.Hp);e.Hp-=e.LastHit;
    }
    void LimitIntent(Enemy e){
        if(e.Legs==0){
            if(e.Intent=="Advance"||e.Intent=="Rebuild"||e.Intent=="Rally"){
                e.Intent="Offline";e.Effect="System destroyed";e.Danger.Clear();e.Damage=0;return;
            }
            if(e.Effect=="Push 2"||e.Effect=="Stun")e.Effect="";
        }
        if(e.Gun==0&&e.Damage>0){
            if(Round%2==0){e.Danger.Clear();e.Damage=0;e.Intent="Offline";e.Effect="Gun destroyed";}
            else e.Damage=Math.Min(1,e.Damage);
        }
    }
    void PartsPanel(PenSet p){
        if(!PartMode)return;
        var e=Guardian;
        string key=Prompts==PadType.None?"TAB":Prompts==PadType.Sony?"△":Prompts==PadType.Usb?"4":"Y";
        p.Badge(241,31,75,26,Color.FromArgb(236,ink),1.5f);
        p.Text(key+"   "+e.Name.ToUpperInvariant(),245,35,3.85f,Color.PaleTurquoise);
        for(int j=0;j<4;j++){
            int x=243+18*j;Color col=part==j?ink:paper;
            if(part==j)p.Badge(x,39,17,11,paper,1);
            p.Text(PartName(e,j),x+8.5f,42,3.6f,col,1);
            int hp=Integrity(e,j);
            p.Text(hp==0?(j==3?"+3":"×"):hp.ToString(),x+8.5f,47,3.8f,col,1);
        }
        string hint=part==0?"Full damage":part==3?(e.Plates==0?"Exposed   /   +3 damage":"Break for core access"):part==2?"Disable alternate shots":
            e.Kind=="mother"?"Prevent rebuild":e.Kind=="choir"?"Stop stun":e.Kind=="shepherd"?"Stop rally and push":"Stop movement and push";
        p.Text(hint,278,53,3.75f,paper,1);
    }
}