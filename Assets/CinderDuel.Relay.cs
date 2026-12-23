using UnityEngine;

public partial class CinderDuel {
 // A relay swaps the acting hero, never the chain or its reward counters.
 bool tagRequested,relayUsed;
 int lastTagStep;
 float tagAt;
 readonly int[] relayTraits=new int[3];
 readonly Link[] relayLinks=new Link[3];
 int RelayPoint=>runKind==4?(radiant?12:10):Mathf.Max(1,MaxChain/2);
 bool CanTag=>!relayActive&&phase==Phase.Chain&&!Team&&Both&&!instinct&&!cinema&&!queued&&
    step>0&&step<MaxChain&&lastTagStep!=step;
 void ResetRelay(){
    relayActive=relayGrace=tagRequested=relayUsed=false;
    lastTagStep=-1;tagAt=-100;
    System.Array.Clear(relayTraits,0,3);
    System.Array.Clear(relayLinks,0,3);
 }
 // All three contacts share the current chain step. Damage goes straight to the turn total.
 static readonly float[] relayBeats={.18f,.405f,.69f};
 const float RelayLength=.89f;
 float relayAge;
 int relayHits;
 bool relayActive,relayGrace;
 string RelayArtName=>radiant?"Heaven's Cross":"Eclipse Cross";
 bool TryRelay(){
    if(!CanTag||kickFalling||(!tagRequested&&(relayUsed||step!=RelayPoint)))return false;
    relayActive=true;relayAge=0;relayHits=0;
    tagRequested=false;relayUsed=true;lastTagStep=step;
    relayTraits[Actor]=traitCount;relayLinks[Actor]=traitLink;
    clickLink=choice=Link.None;clickStrike=false;
    Tone(9);return true;
 }
 void RelayTick(float dt){
    relayAge+=dt;
    flash=Mathf.Max(0,flash-dt);fx=Mathf.Max(0,fx-dt);praiseAge+=dt;
    while(relayHits<3&&relayAge>=relayBeats[relayHits]){
       int hit=relayHits++,partner=miraActive?0:PartnerId;
       int power=hit==2?12+Atk(Actor)+Atk(partner):5+Atk(hit==0?Actor:partner);
       impactDir=hit==0?1:-1;
       fx=.1f;Smack(hit==2);Tone(9+hit*3);
       Hurt(Mathf.Max(1,Mathf.RoundToInt((power+cleared/4)*Bonus)),RelayArtName+"   "+relayHits+"/3");
       if(cinema||boss<=0){relayActive=false;return;}
       if(hit==2){shotContactFrame=Time.frameCount;CueImpact(radiant?gold:orchid);freeze=Mathf.Max(.04f,freeze);}
       if(freeze>0)return;
    }
    if(relayAge<RelayLength)return;
    float oldPace=Pace;
    miraActive=!miraActive;UseProfile(Actor);
    traitCount=relayTraits[Actor];traitLink=relayLinks[Actor];traitAt=-100;
    relayActive=false;relayGrace=true;
    lastRoute=recent=-1;markHero=Actor;tagAt=clock;
    // Give the new owner an entire beat, even if the switch was requested near the deadline.
    span=span*Pace/oldPace+.14f*AttackSpeed;
    t=contactTime=0;clickStrike=false;clickLink=choice=Link.None;
    Tone(12);
 }
 float RelayPulse(int i){
    float d=relayAge-relayBeats[i];
    return Ease(-.145f,0,d)*(1-Ease(0,.145f,d));
 }
 void RelayFrame(ref float ax,ref float ay,ref float bx,ref float by){
    float lift=Ease(.18f,.33f,relayAge)*(1-Ease(.405f,.59f,relayAge));
    float exit=Ease(.69f,RelayLength,relayAge);
    bx+=9*RelayPulse(0)-8*RelayPulse(1);
    by-=34*lift;
    ax=Mathf.Lerp(bx-42,ax,exit);
    ay=Mathf.Lerp(by,ay,exit);
 }
 void RelayArt(float x,float y,float u,float v,float z){
    float q=relayAge;
    float jump=Ease(.04f,.405f,q),cross=Ease(.405f,.62f,q),back=Ease(.69f,RelayLength,q);
    float both=RelayPulse(2);
    string accent=radiant?"FFCC57":"F27BFF";
    for(int i=0;i<2;i++){
       bool outgoing=i==0;
       int h=outgoing?Actor:miraActive?0:PartnerId;
       string color=h==0?"71EAFF":accent;
       float attack=RelayPulse(i);
       // The first striker vaults over the target while the second cuts under them.
       float side=outgoing?Mathf.Lerp(-1,1,cross):Mathf.Lerp(1,-1,cross);
       int dir=side>0?-1:1;
       float px=u+side*(58-26*attack-22*both)*z;
       float py=v+(outgoing?-41:15)*Mathf.Sin(cross*Mathf.PI)*z;
       if(outgoing){
          px=Mathf.Lerp(x,px,Ease(0,.13f,q));
          py-=16*attack*z;
          float home=altitude>.15f?u+90*z:X(55);
          px=Mathf.Lerp(px,home,back);
          py=Mathf.Lerp(py,altitude>.15f?v-20:Y(174),back)-Mathf.Sin(back*Mathf.PI)*42*z;
       }else{
          px=Mathf.Lerp(Mathf.Min(460,u+102*z),px,jump);
          py-=(1-jump)*Mathf.Min(96*z,Mathf.Max(0,v-75));
          px=Mathf.Lerp(px,x,back);py=Mathf.Lerp(py,y,back);
       }
       float size=z*(outgoing?(altitude>.15f?1-back:1):Ease(0,.15f,q));
       if(size<.06f)continue;
       float energy=Mathf.Max(attack,both);
       for(int j=-3;j<=3;j++){
          float len=(12+30*energy-3*Mathf.Abs(j))*size;
          float sy=py-(21+j*4)*size;
          L(px-dir*len,sy-j*energy,px,sy,0,j==0?white:color);
       }
       int[] sequence=h==0?(q<.5f?attacksKai[outgoing?6:10]:attacksKai[8]):
                      h==1?(q<.5f?miraRise:miraSlash):(q<.5f?haloSweep:haloWing);
       if(PoseStrike(h,h==2?Motion.Cast:q<.5f?Motion.Rise:Motion.Cut,energy,px,py,size,dir,false))continue;
       if(back>.04f){
          int ready=h==0?(heightBoss>32?58:16):65;
          DrawMotion(sequence[sequence.Length-1],ready,
             Ease(.03f,.95f,back),px*2,py*2,size,back>.65f?1:dir);
       }else Animate(sequence,energy,px*2,py*2,size,dir);
    }
    float cx=u,cy=v-25*z;
    float converge=Ease(.42f,.69f,q);
    if(q>.42f&&q<.79f){
       for(int i=0;i<2;i++)for(int j=0;j<25;j++){
          float a=converge*4.9f-j*.061f+i*Mathf.PI;
          float r=(73-60*converge+j*.45f)*z;
          O(cx+Mathf.Cos(a)*r,cy+Mathf.Sin(a)*r*.66f,2-j*.065f,1.3f,j<3?white:i==0?blue:accent);
       }
    }
    for(int i=0;i<relayHits;i++){
       float a=(q-relayBeats[i])/.19f;
       if(a<0||a>=1)continue;
       string c=i==2?white:(i==0)==miraActive?accent:blue;
       RingArt(cx,cy,(12+48*a)*z,.64f,q*4,c);
       StarPixel(cx,cy,(i==2?22:13)*(1-a)*z);
       if(i==2)for(int j=-1;j<=1;j+=2){
          float r=(18+69*a)*z;
          L(cx-r,cy-j*r*.55f,cx+r,cy+j*r*.55f,1,j==1?accent:blue);
          L(cx-r*.8f,cy-j*r*.44f,cx+r*.8f,cy+j*r*.44f,0,white);
       }
    }
 }
 void RelayDock(){
    string c=radiant?gold:orchid;
    Txt(RelayArtName+"    "+relayHits+" / 3",0,431,960,21,c);
    Txt("Next    "+(miraActive?"Kai":Partner),0,462,960,15,white);
 }
 void RelayHint(){
    if(relayActive||phase!=Phase.Chain||Team||instinct||!Both||cinema||step==0)return;
    bool justTagged=clock-tagAt<.58f;
    if(!justTagged&&!CanTag)return;
    string text=justTagged?Hero+"   /   Tag in":tagRequested?"Tag queued":
        !relayUsed&&step+1==RelayPoint?"Next hit   /   "+(miraActive?"Kai":Partner):
        KeyName(9)+"   Tag "+(miraActive?"Kai":Partner);
    string c=jobColors[justTagged?Actor:miraActive?0:PartnerId];
    // The portrait and bound Swap action stay available even when a run label is present.
    float top=runKind==0?93:257;
    Stripe(12,top,146,24,dark,.85f);
    Txt(text,13,top+1,144,13,c);
 }
}

