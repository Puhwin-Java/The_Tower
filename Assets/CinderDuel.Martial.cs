using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 static bool Martial(Link l)=>l>=Link.Suplex&&l<=Link.Rush;
 static bool AirLink(Link l)=>l==Link.Slash||l==Link.Suplex||l==Link.Drill;
 int MasteryIndex(int h,Link l)=>Martial(l)?10*h+(int)l-22:22*h+(int)l;
 int Mastery(int h,int i)=>(Martial((Link)i)?vault.martialUses:vault.uses)[MasteryIndex(h,(Link)i)];
 readonly string[] techTips={
 "Air grab. Somersault and drive the target into the floor.",
 "Pass through the target and strike from behind.",
 "Leap over their guard and drop a crushing heel.",
 "Lift both fighters with a rising knee.",
 "Ten rapid blows. One chain step and one damage budget.",
 "Swing the target out and throw across the arena.",
 "Three shadow strikes from alternating sides.",
 "Drive a shockwave along the ground.",
 "Air only. Corkscrew through two layers of the arena.",
 "Charge shoulder first and send the target flying."};
 readonly float[] techLength={.44f,.25f,.36f,.29f,.49f,.4f,.41f,.34f,.5f,.31f};
 readonly int[] techCount={1,1,1,1,10,1,3,1,4,1};
 int Technique=0;
 float TechniqueTime=>Mathf.Clamp01(castAge/techLength[Technique]);
 bool firstLayer;
 void StartMartial(int total){firstLayer=false;
 Technique=(int)choice-22;spellPower=total;salvo=true;castAge=0;pulse=0;flash=fx=0;
 }
 void MartialTick(){
 int n=techCount[Technique];
 // A drill punches through the first stratum mid-spin, then the second on landing.
 if(choice==Link.Drill&&pulse>=2&&TechniqueTime>=.55f&&!firstLayer){
 firstLayer=true;BreakFloor();return;
 }
 while(salvo&&pulse<n&&TechniqueTime>=(pulse==n-1?1:.16f+.84f*pulse/(n-1))){
 int amount=(int)((long)spellPower*(pulse+1)/n-(long)spellPower*pulse/n);
 bool end=++pulse==n;
 fx=.13f;
 if(end){
 impactDir=choice==Link.FlashStep?-1:1;restFacing=impactDir;chaseStart=chase;pushSpeed=-50;
 driftSpeed=impactDir*(choice==Link.Throw?3200:choice==Link.Rush?2450:choice==Link.Splitter?620:350);
 float up=choice==Link.Knee?530:choice==Link.Throw?115:choice==Link.Splitter?64:23;
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,up));launched=true;
 breaking=false;flightTime=0;
 if(choice==Link.Axe){ArmKick();if(kickFalling)rise=-Mathf.Max(1650,heightBoss*4);}
 if(choice==Link.Suplex){
 if(heightBoss>1){rise=-Mathf.Max(1650,heightBoss*4);breaking=true;}
 else BreakFloor();
 }
 if(choice==Link.Drill)BreakFloor();
 if(choice==Link.Knee&&below){GroundImpact(true);below=false;strata=0;breaking=false;}
 SuperContact();salvo=false;recent=lastRoute=-1;freeze=.05f;Smack(true);
 }else sound.PlayOneShot(crack,.4f);
 if(amount>0){
 Hurt(amount,linkNames[(int)choice]+"  "+pulse+"/"+n);
 int k=(numberIndex+values.Length-1)%values.Length;
 hitX[k]=Mathf.Clamp(labelX,210,750)+((pulse*3)%5-2)*41;
 hitY[k]=Mathf.Clamp(labelY+30*(pulse%3),160,325);
 }
 if(boss<=0){salvo=false;return;}
 if(end){ResumeHits(false,step==MaxChain,false);return;}
 if(freeze>0||choice==Link.Drill&&pulse==2&&!firstLayer)return;
 }
 }
 void MartialPositions(ref float x,ref float y,ref float u,ref float v,ref int dir){
 float q=TechniqueTime,a=Mathf.Sin(q*Mathf.PI),b=q*q;
 dir=1;x=u-40;y=v;
 switch(choice){
 case Link.Suplex:u-=16*a;v-=48*a;x=u+24*Mathf.Cos(q*3.14f);y=v+13*Mathf.Cos(q*3.14f)+21*a;dir=q<.5f?-1:1;break;
 case Link.FlashStep:x=u+Mathf.Lerp(-84,38,Ease(.08f,.78f,q));dir=x>u?-1:1;break;
 case Link.Axe:y-=79*a+17*q;x-=42*(1-q);break;
 case Link.Knee:y+=22-60*b;v-=14*b;break;
 case Link.Fists:x+=6*Mathf.Cos(q*71);u+=q*14;break;
 case Link.Throw:u+=94*b-32*a;v-=56*a;x-=12*b;break;
 case Link.Shadows:dir=pulse%2==0?1:-1;x=u-dir*(36+18*Mathf.Abs(Mathf.Sin(3*q*Mathf.PI)));y-=15*a;break;
 case Link.Splitter:x-=99*q;v-=7*a;break;
 case Link.Drill:y-=88*(1-q)+23;x+=24+15*Mathf.Sin(19*q);v+=42*b;break;
 case Link.Rush:x-=92*(1-b);break;
 }
 }
 void MartialPose(float x,float y,float u,float v,float z,int dir){
 float q=TechniqueTime;
 float rot=choice==Link.Drill?12.566f*q:choice==Link.Suplex?-6.283f*q:0;
 bool kick=choice==Link.Knee||choice==Link.Axe||choice==Link.Drill;
 float hit=choice==Link.Fists||choice==Link.Shadows?Mathf.Abs(Mathf.Sin(q*techCount[Technique]*Mathf.PI+1.5f)):q;
 if(PoseStrike(PartyArt(MiraTurnAtHit),choice==Link.Suplex?Motion.Flip:choice==Link.Shadows?Motion.Cut:StrikePose(choice),hit,x,y,z,dir,heightBoss<10))return;
 if(!MiraTurnAtHit&&rot==0){
 if(choice==Link.Knee){DrawMotion(33,34,Ease(0,.74f,q),x*2,y*2,z,dir);return;}
 if(choice==Link.Axe){DrawMotion(58,59,Ease(.37f,.89f,q),x*2,y*2,z,dir);return;}
 if(choice==Link.Splitter){DrawMotion(57,60,Ease(0,.66f,q),x*2,y*2,z,dir);return;}
 if(choice==Link.Rush||choice==Link.FlashStep){Animate(attacksKai[0],q*.79f,x*2,y*2,z,dir);return;}
 if(choice==Link.Throw){Animate(attacksKai[4],q,x*2,y*2,z,dir);return;}
 }
 if(MiraTurnAtHit&&rot==0&&choice!=Link.Fists){
 Animate(radiant?haloSweep:kick?miraRise:miraSlash,hit,x*2,y*2,z,dir);return;
 }
 int f=MiraTurnAtHit?65:choice==Link.Drill?58:kick?8:16;
 DrawMotion(f,MiraTurnAtHit?69:choice==Link.Drill?59:kick?12:17,hit,x*2,y*2,z,dir,rot);
 }
 void MartialArt(float x,float y,float u,float v){
 float q=TechniqueTime;
 string c=fourth?gold:choice==Link.Shadows?orchid:choice==Link.FlashStep?blue:coral;
 if(choice==Link.Throw){
 for(int j=-1;j<=1;j+=2){
 float cx=x+18,cy=y-29;
 L(cx,cy+j*3,u,v-28+j*6,1,c);
 O(cx,cy,3,3,white);}
 }
 if(choice==Link.Splitter){float s=Mathf.Lerp(x,u,q);for(int i=0;i<6;i++)L(s-i*6,v,s-i*6-6,v-27+i*4,2,i==0?white:c);}
 if(choice==Link.FlashStep||choice==Link.Rush||choice==Link.Shadows)
 for(int i=0;i<9;i++)L(x-67+i*4,y-8-5*i,x+20,y-8-5*i,1,i%4==0?white:c);
 if(choice==Link.Drill||choice==Link.Knee)for(int i=0;i<4;i++)RingArt(x,y-38+12*i,28-i*3,.27f,Mathf.Sin(14*q)*.3f,c);
 if(choice==Link.Axe||choice==Link.Suplex||choice==Link.Throw)RingArt(x,y-23,43,.85f,3*q,c);
 if(pulse>0)NovaArt(u-8,v-23+8*Mathf.Sin(63*q),.18f+q*.44f,c,pulse);
 }
 void MartialDock(){
 Txt(fourth?superTitles[(int)choice]:linkNames[(int)choice],0,430,960,21,fourth?gold:coral);
 }
}
