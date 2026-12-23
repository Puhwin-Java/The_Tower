using UnityEngine;
public partial class CinderDuel {
 // A single accepted input owns a fixed damage budget and one combo step.
 bool stringActive,stringLast,stringOpener;
 int stringIndex,stringBudget;
 float stringTime;
 int[] strikes;
 static readonly int[] fists={3,4},launch={3,4,6},boots={1,2,10},blade={13,2,13},cross={3,2,4,5},spinChain={1,2,11,2},rushChain={3,4,2,6};
 static readonly int[][] openers={launch,fists,boots,spinChain,cross,rushChain,blade,fists,spinChain,launch};
 int[] FollowPattern(bool opener){
 if(opener)return skill>=0?(skill%2==0?blade:cross):openers[move];
 switch(choice){
 case Link.Uppercut:return launch;
 case Link.Dive:return boots;
 case Link.Spin:return spinChain;
 case Link.Slash:return blade;
 case Link.Rift:return cross;
 default:return fists;}
 }
 // Cosmetic sequences use a separate random stream. The original routes still own timing.
 readonly System.Random flairRandom=new System.Random();
 int burstKind,burstSeed;
 float burstAt=-10;
 float VisualLift(){
 if(!stringActive||stringIndex==0)return 0;
 int previous=paths[rolled[stringIndex-1]];
 if(previous!=2&&previous!=6)return 0;
 float f=Mathf.Clamp01(stringTime/StrikeSpan);
 return (previous==2?31:22)*4*f*(1-f);
 }
 void ContactStyle(int route){
 burstKind=rolled[stringIndex]>=8?rolled[stringIndex]-3:route==8?1:route==13?2:route==10||route==5?3:route==2||route==6?4:0;
 if(burstKind==0)return;
 burstAt=clock;burstSeed=flairRandom.Next(1000);
 if(burstKind==1)sound.PlayOneShot(crack,.62f);
 }
 void Accent(float x,float y){
 float age=clock-burstAt;
 if(burstKind==0||age<0||age>.19f)return;
 float f=age/.19f,fade=1-Ease(.42f,1,f);
 y-=23;
 if(burstKind==2||burstKind==6){
 float side=burstKind==2?1:-1;
 for(int n=0;n<58;n++){
 float k=n/57f,a=k*3.75f+f*1.6f-2.5f;
 float dx=Mathf.Cos(a)*43*side,dy=Mathf.Sin(a)*17-dx*.4f;
 float w=Mathf.Sin(k*Mathf.PI)*fade;
 O(x+dx,y+dy,6*w,5*w,"4C218A");O(x+dx,y+dy,3*w,3*w,"AB42E8");
 O(x+dx,y+dy,1.5f*w,1.5f*w,"FFE2FF");
 if(n==36||n==12)StarPixel(x+dx,y+dy,fade*(n==36?8:4));
 }}
 if(burstKind>=5){NewAccent(x,y,f,fade);return;}
 if(burstKind==1){
 for(int j=-1;j<=1;j++){
 float px=x+j*6,py=y;
 for(int i=1;i<=12;i++){
 float k=i/12f;
 float xx=x+j*(6+44*k)+Mathf.Sin(i*33+burstSeed+j*17+(int)(age*31))*8;
 float yy=y-(j==0?151:87)*k;
 if(k<=fade){
 L(px,py,xx,yy,j==0?2:1,"4647D7");
 L(px,py,xx,yy,0,j==0?white:"85EBFF");
 if(i%3==0)L(xx,yy,xx+Mathf.Sin(i*12+j)*15,yy-11,0,"ACEFFF");}
 px=xx;py=yy;}}
 O(x,y,10*fade,5*fade,"98E8FF");O(x,y,6*fade,4*fade,white);
 }else if(burstKind==2){
 for(int i=0;i<26;i++){
 float a=(i-13)*.115f+f*.81f;
 float r=21+f*23;
 O(x+Mathf.Sin(a)*r,y+Mathf.Cos(a)*r*.48f-15*Mathf.Sin(a),2.3f*fade,1.5f*fade,i%4==0?white:"CD91FF");}
 }else if(burstKind==3){
 for(int i=0;i<19;i++){
 float a=burstSeed+i*2.4f,r=(12+i%6*6)*f;
 float xx=x+Mathf.Cos(a)*r,yy=y+Mathf.Sin(a)*r-19*f;
 O(xx,yy,(2+i%3)*fade,4*fade,"FF4725");O(xx,yy,1.6f*fade,2*fade,"FFF691");}
 }else{
 for(int i=-3;i<=3;i++){
 float xx=x+i*6,yy=y+(14+Mathf.Abs(i)*3)*f;
 L(xx,yy,xx+3,yy+14*fade,0,i%2==0?"6DFFF7":white);}
 }
 }
 int Portion(int i){
 int count=strikes.Length+1;
 return stringBudget*(i+1)/count-stringBudget*i/count;
 }
 float StrikeSpan=>((strikes[stringIndex]==3||strikes[stringIndex]==4)?.094f:.125f)*Mathf.Lerp(1,.82f,Ramp)*Pace;
 void StartString(int total,bool opener,bool last,bool linked){
 stringActive=true;stringLast=last;stringOpener=opener;
 strikes=FollowPattern(opener);RollStyle();stringIndex=0;stringBudget=total;stringTime=0;
 impactDir=restFacing;fx=.18f;freeze=.022f;Smack(false);
 Hurt(Portion(0),linked?"LINK BONUS":opener&&counterChain?"COUNTER":"CONTACT");
 }
 void AdvanceString(float dt){
 stringTime+=dt;
 if(stringTime<StrikeSpan)return;
 int route=ShowRoute;
 ContactStyle(route);stringIndex++;stringTime=0;
 bool finish=stringIndex==strikes.Length;
 fx=finish?.34f:.15f;freeze=finish?(stringLast?.084f:.037f):.016f;
 impactDir=restFacing;
 if(finish){
 stringActive=false;Strike(stringLast);SuperContact();
 if(!MiraTurnAtHit)recent=lastRoute=route;
 if(Tier>=4)sound.PlayOneShot(thud,.7f);
 if(Tier==1)sound.PlayOneShot(crack,.7f);
 }
 Smack(finish||route==10);Tone(Mathf.Min(15,4+step+stringIndex));
 string name=accents[rolled[stringIndex-1]];
 if(Enabled(19)){
 if(markHero==0&&choice==Link.Jab&&stringIndex==2){name="DELAYED THUNDER";Smack(true);}
 if(markHero==1&&finish){name="SHADOW ECHO";echoAt=clock;Smack(false);}
 if(markHero==2&&step%5==0&&finish){name="SERAPH BLADE";Smack(true);}
 }
 Hurt(Portion(stringIndex),finish&&stringLast?"SUPERNOVA":name);
 if(finish&&boss>0)ResumeHits(false,stringLast,stringOpener);
 }
 void StringPositions(ref float ax,ref float ay,float bx,float by,ref int dir){
 float q=Mathf.Clamp01(stringTime/StrikeSpan),arc=Mathf.Sin(q*Mathf.PI);
 int route=ShowRoute;
 dir=restFacing;
 ax=bx-dir*(32+arc*8-Ease(.48f,1,q)*8);
 ay=by+(route==6?7:0)-arc*(route==10?29:route==2?12:3);
 }
 void DrawString(float x,float y,float size,int dir){
 int route=ShowRoute;
 float q=Mathf.Clamp01(stringTime/StrikeSpan);
 bool mira=MiraTurnAtHit;
 Motion pose=route==13?Motion.Cut:route==6?Motion.Rise:route==10?Motion.Dive:route==1||route==2?Motion.Kick:route==11?Motion.Spin:route==8?Motion.Cast:Motion.Jab;
 if(PoseStrike(PartyArt(mira),pose,q,x,y,size,dir,heightBoss<12))return;
 int[] frames=mira&&route==13?miraSlash:mira&&route==6?miraRise:attacksKai[route];
 float f=Ease(0,.97f,q);
 if((route==13||mira&&radiant&&(route==8||route==6))&&HeroCut(mira?(radiant?2:1):0,x,y,size,dir,f))return;
 if(mira&&radiant)Animate(route==8||route==6?haloCast:route==10?haloWing:haloSweep,f,x*2,y*2,size,dir);
 else if(mira)Animate(route==6||route==2?miraRise:route==0?miraDash:miraSlash,f,x*2,y*2,size,dir);
 else Animate(frames,mira&&route!=13&&route!=6?Ease(.25f,1,q):f,x*2,y*2,size,dir);
 if(q>.38f)for(int i=0;i<9;i++){
 float a=q*2.4f-i*.09f;
 float xx=x+dir*(11+15*Mathf.Sin(a));
 float yy=y-22+Mathf.Cos(a)*14*(route==10?-1:1);
 L(xx,yy,xx-dir*5,yy+(route==10?-4:2),0,i<2?white:mira?"85EFFF":"FF7448");}
 }
 void StringDock(){
 Txt("AUTO STRIKES",24,442,233,17,gold);
 for(int j=0;j<strikes.Length;j++){
 float w=382f/strikes.Length;
 Box(280+j*w,454,w-7,8,j<stringIndex?gold:"584961");
 if(j==stringIndex)Box(280+j*w,454,(w-7)*Mathf.Clamp01(stringTime/StrikeSpan),8,white);}
 Txt("Wait for the ring",682,442,255,17,white);
 }
 // Boss strings contain one or more casts and separately defendable melee contacts.
 int waveBudget;
 bool priorCast;
 void PlanEnemyHit(){
 bool first=strike==0;
 priorCast=!first&&volley;
 currentBlow=sequence[strike];volley=currentBlow==aiS||Tech>=8;
 pattern=volley?(round-1+form+strike/3)%3:0;
 enemy=volley?(Style+strike)%3:currentBlow==aiK||currentBlow==aiD?2:currentBlow==aiJ||currentBlow==aiU?1:0;
 if(Tech>=0&&Tech<8)enemy=Tech==0||Tech==2||Tech==4||Tech==5||Tech==7?2:Tech==3?1:0;
 prev=enemy;
 }
 float EnemyBeat{
 get{
 float sec=Tech>=0?techBeat[Tech]:volley?PatternBeat:currentBlow==aiJ?.61f:currentBlow==aiU?.74f:currentBlow==aiD?.86f:currentBlow==aiK?.81f:currentBlow==aiB?.67f:.73f;
 if(strike==0)sec=Mathf.Max(sec,1.23f);
 else if(priorCast&&!volley)sec+=.16f;
 return Mathf.Max(.435f,sec/Speed);
 }}
 int EnemyDamage(int amount)=>Mathf.Max(1,Mathf.RoundToInt(amount*(float)waveBudget/Wave));
 string BossMove=>Tech>=0?techniques[Tech]:volley?EnemyArt:currentBlow==aiJ?"JAB":currentBlow==aiU?"UPPERCUT":currentBlow==aiK?"RISING KICK":currentBlow==aiD?"METEOR HEEL":currentBlow==aiB?"DASH CROSS":"HOOK";
}
