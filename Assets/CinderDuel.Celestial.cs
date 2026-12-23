using UnityEngine;
public partial class CinderDuel {
 const float SummitHeight=2460f,GateDuration=.82f;
 bool gateArt,gateTransit,gateLast,gateCrossed;
 float gateTime,boltAt,starAt;
 int boltLinks,starBank;
 Link boltLast;
 int depthLeft,depthCount,impactReserve,starReserve,starBurst,slamExtra;
 float depthTime,dropHeight,crashAt;
 bool kickFalling,groundBonusPending;
 bool Transit=>gateTransit||depthLeft>0;
 void ResetCelestial(){ResetRelay();
 modeDrawer=gateArt=gateTransit=gateLast=gateCrossed=kickFalling=groundBonusPending=false;
 boltLinks=starBank=depthLeft=depthCount=impactReserve=starReserve=starBurst=slamExtra=0;
 boltLast=Link.None;gateTime=depthTime=dropHeight=0;
 boltAt=starAt=crashAt=-100;
 }
 void OpenGate(){
 if(phase!=Phase.Pick||page!=Page.Battle)return;
 BeginChain(miraActive?9:0,false);gateArt=true;
 }
 void StartGate(bool last){
 gateTransit=true;gateLast=last;gateTime=0;
 rise=driftSpeed=pushSpeed=0;breaking=false;
 Tone(12);Say("Astral Gate");
 }
 void GateTick(float dt){
 gateTime+=dt;
 float q=gateTime/GateDuration;
 if(!gateCrossed&&q>=.46f){
 gateCrossed=true;Tone(15);Smack(true);
 below=false;strata=0;descent=0;altitude=1;flightTime=0;
 heightBoss=SummitHeight;camRise=SummitHeight-56;launched=true;
 drift=push=chase=chaseStart=0;
 }
 if(q<1)return;
 gateTransit=false;previousLink=Link.Rift;recent=lastRoute=-1;
 oldH=oldY=118;oldB=360;oldX=326;
 Say("Event Horizon");ResumeHits(false,gateLast,true);
 }
 void GatePositions(ref float x,ref float y,ref float u,ref float v){
 float q=gateTime/GateDuration;
 float compression=Ease(.06f,.45f,q)-Ease(.52f,.96f,q);
 x=326+15*compression;u=360-15*compression;
 y=v=(gateCrossed?118:174)-19*compression;
 }
 // Only resolved inputs feed the modes. Flurry, Rage and multi-hit effects never advance them.
 void CelestialHit(bool opener){
 if(HasMode(GalaxyBit)&&heightBoss>12&&choice!=Link.Dive&&choice!=Link.Axe){
 starBank=Mathf.Min(5,starBank+1);starAt=clock;
 }
 if(!HasMode(LightningBit))return;
 if(opener||choice!=boltLast)boltLinks++;
 else boltLinks=1;
 boltLast=choice;
 if(boltLinks<3)return;
 boltLinks=0;boltAt=clock;
 int refund=Mathf.Min(4,ChargeLimit-charge);
 charge+=refund;
 Tone(14);Smack(true);freeze=Mathf.Max(.04f,freeze);
 Hurt(Mathf.RoundToInt((14+cleared/2+step)*Bonus),"CHAIN LIGHTNING");
 Say("Chain Lightning"+(refund>0?"   +"+refund+" KI":""));
 }
 // Measure height before the physics step resets it. Count only remaining, distinct strata.
 void ArmKick(){
 if(kickFalling)return;
 kickFalling=true;dropHeight=Mathf.Clamp(heightBoss,0,SummitHeight);
 starReserve=starBank;starBank=0;
 if(dropHeight<=1){
 // A grounded kick must crack the floor in the contact frame. Pay after base damage.
 kickFalling=false;depthCount=below&&strata==3?0:1;
 impactReserve=starReserve*(10+cleared/8);
 groundBonusPending=true;BreakFloor();return;}
 breaking=launched=true;
 }
 void LandKick(){
 kickFalling=false;breaking=false;
 int available=below?Mathf.Max(0,3-strata):3;
 int target=dropHeight>=1550?3:dropHeight>=620?2:1;
 depthCount=0;depthLeft=Mathf.Min(available,target);
 impactReserve=Mathf.RoundToInt(dropHeight/35f)+starReserve*(10+cleared/8);
 depthTime=0;
 if(depthLeft>0)DepthTick(0);
 else{GroundImpact(false);landing=.32f;PayLanding();}
 }
 void DepthTick(float dt){
 depthTime-=dt;
 if(depthTime>0)return;
 depthCount++;depthLeft--;depthTime=.094f;
 BreakFloor();
 if(depthLeft==0)PayLanding();
 }
 void PayLanding(){
 int bonus=Mathf.RoundToInt((impactReserve+depthCount*(12+cleared/10))*Bonus);
 impactReserve=0;
 if(bonus<=0||cinema||boss<=0)return;
 crashAt=clock;starBurst=starReserve;
 string title=starReserve>0?"STAR CRUSH":"IMPACT";
 if(phase==Phase.Slam)slamExtra=bonus;else Hurt(bonus,title);
 Say(title+"   +"+bonus+"   /   "+depthCount+" layer"+(depthCount==1?"":"s"));
 starReserve=0;
 }
 void GateArt(float x,float y,float u,float v){
 float q=gateTime/GateDuration;
 float size=Ease(0,.34f,q)*(1-Ease(.6f,1,q));
 float cx=(x+u)/2,cy=(y+v)/2-23;
 for(int i=0;i<4;i++)RingArt(cx,cy,(61-i*5)*size,.74f+q*.13f,clock*6+i,i%2==0?orchid:"777BFF");
 for(int i=0;i<45;i++){
 float a=i*2.4f+q*8;
 float r=(45+Mathf.Repeat(i*13-155*q,53))*size;
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 L(cx+r*dx,cy+r*dy,cx+r*dx-9*dy*size,cy+r*dy+9*dx*size,0,i%3==0?gold:orchid);
 }
 if(q>.32f&&q<.62f){
 float radius=64*Mathf.Sin((q-.32f)*Mathf.PI/.3f);
 O(cx,cy,radius,radius,"1B0D44");
 RingArt(cx,cy,radius,1,q*7,white);
 NovaArt(cx,cy,(q-.32f)/.3f,orchid,4);
 }}
 void CelestialArt(float x,float y,float u,float v){
 if(gateTransit)GateArt(x,y,u,v);
 if(HasMode(LightningBit)){
 for(int i=0;i<=boltLinks;i++){
 float a=i*2.09f+clock*5;
 float dx=x+27*Mathf.Cos(a),dy=y-27+26*Mathf.Sin(a);
 L(dx,dy,dx-5,dy+7,1,"4B88FF");L(dx-5,dy+7,dx+2,dy+5,0,white);L(dx+2,dy+5,dx-3,dy+13,0,"74FFFF");
 }}
 if(clock-boltAt<.27f){
 float q=(clock-boltAt)/.27f;
 for(int i=-1;i<=1;i++)BoltArt(u+37*i,v-168,u,v-24,i==0?white:"538AFF",i+8);
 NovaArt(u,v-24,q,"6AFBFF",2);
 }
 if(HasMode(GalaxyBit)){
 RingArt(x,y-24,31,.3f,-.38f,"AA69FF");
 for(int i=0;i<5;i++){
 float a=clock*3+i*1.257f;
 float tx=x+32*Mathf.Cos(a),ty=y-24+11*Mathf.Sin(a)-10*Mathf.Cos(a);
 if(i<starBank)StarPixel(tx,ty,clock-starAt<.19f?5:3);
 else O(tx,ty,1,1,"9E79C3");
 }}
 if(starReserve>0&&kickFalling){
 for(int i=0;i<starReserve;i++){
 float a=clock*15+i*2.4f;
 float tx=u+Mathf.Cos(a)*29,ty=v-21-9*i;
 L(tx,ty,tx+6*Mathf.Sin(a),ty-28,1,"822DDF");StarPixel(tx,ty,4);
 }}
 if(clock-crashAt<.38f){
 float q=(clock-crashAt)/.38f;
 if(starBurst>0){
 for(int i=0;i<starBurst;i++){
 float sx=u+(i-(starBurst-1)*.5f)*(23+43*q);
 float sy=v-11-(26+i%2*27)*Mathf.Sin(q*Mathf.PI);
 L(u,v,sx,sy,1,orchid);StarPixel(sx,sy,8*(1-q));}
 NovaArt(u,v-16,q,orchid,5);}
 for(int i=0;i<depthCount+1;i++)RingArt(u,v,18+q*(76+17*i),.19f,.12f*i,dropHeight>600?orchid:gold);
 for(int j=-9;j<=9;j++){
 float dx=u+j*q*12,dy=v-(16+j*j%47)*Mathf.Sin(q*Mathf.PI);
 L(dx,dy,dx+3,dy+2,2,j%2==0?"BF6544":"805772");
 }}
 }
}
