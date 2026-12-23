using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 void RoomPillar(int x,int y,string c){
 O(x,y,17,6,"100E22");
 P(x-12,y-7,25,8,"181426");P(x-10,y-9,21,4,"625474");
 P(x-8,y-48,17,41,"251C3A");P(x-7,y-48,3,40,"67587A");P(x+4,y-48,2,40,"47395B");
 for(int i=0;i<4;i++)P(x-8,y-15-i*9,17,1,dark);
 P(x-11,y-50,23,6,"4E405B");P(x-12,y-51,25,2,"97809E");
 P(x-7,y-55,15,4,"361930");
 for(int i=0;i<7;i++){
 float f=Mathf.Repeat(clock*1.7f+i*.153f,1);
 O(x+Mathf.Sin(clock*7+i*2)*4,y-55-f*16,4*(1-f),6*(1-f),i%2==0?c:gold);}
 O(x,y-56,3,4,white);
 }
 void RoomArch(int x,int y,string c){
 for(int i=0;i<4;i++){
 int r=27-i*3;
 string paint=i==0?"151028":i==1?"796384":i==2?c:"10091D";
 O(x,y-26,r,r,paint);P(x-r,y-26,2*r+1,27,paint);}
 for(int i=0;i<12;i++){
 float h=Mathf.Repeat(clock*15+i*3,32);
 O(x+Mathf.Sin(3*i+h*.09f)*13,y-h,1,1,c);}
 P(x-21,y,43,2,c);
 for(int i=-1;i<=1;i+=2){P(x+23*i-4,y-4,9,5,"82647D");P(x+23*i-4,y-30,9,4,"A18898");}
 }
 void RoomFixture(){
 string c=roomInk[Room];float bob=3*Mathf.Sin(clock*3);
 if(RoomEnemy){
 O(240,159,32,7,"100820");
 PaintFoe(RoomFoe,240,159,Room==4?1.04f:.88f,0,0,false);
 StarPixel(240,Room==4?75:101,5+bob*.4f);return;}
 if(Room==5){
 if(coffer!=null&&(vault.treasure&1)==0){
 InkFrame(coffer,240,145,54);StarPixel(249,129+bob,5);return;}
 P(219,140,43,24,"331932");P(221,142,39,19,"904023");
 for(int i=0;i<3;i++)P(224+i*15,140,3,24,gold);
 P(220,149,41,3,gold);P(237,148,7,8,"FFF2AE");
 if((vault.treasure&1)==0)StarPixel(240,128+bob,8);
 else P(219,138,43,10,dark);
 }else if(Room==6){
 O(240,159,31,10,"726498");O(240,156,28,9,"1B1352");O(240,156,22,6,c);
 for(int i=0;i<3;i++)RingArt(240,150-i*7+bob,20-i*4,.3f,clock,c);
 if((vault.treasure&2)==0){O(240,120+bob,7,11,blue);StarPixel(240,120+bob,10);}
 }else if(Room==1){
 for(int j=0;j<2;j++){
 int x=217+j*46;
 string shade=(vault.seals&(1<<j))==0?"68547A":roomInk[2+j];
 RingArt(x,154,16,1,clock,shade,4);O(x,154,4,4,shade);}
 }else if(Room==0){for(int j=0;j<3;j++)for(int s=-1;s<=1;s+=2)L(240,141+j*12+bob,240+s*12,149+j*12+bob,1,j==0?white:c);}
 }
 bool patrolRight;
 bool Patrol(float dt){
 if(alertAge==0){
 float phaseAngle=roomAge*1.14f+Room;
 guardX=240+109*Mathf.Sin(phaseAngle);guardY=156+22*Mathf.Sin(phaseAngle*2);
 patrolRight=Mathf.Cos(phaseAngle)>0;
 float x=walkX-guardX,y=(walkY-guardY)*1.35f;
 if(roomAge<.32f||x*x+y*y>81*81)return false;
 alertAge=.001f;Tone(12);striding=false;
 }
 alertAge+=dt;patrolRight=walkX>guardX;
 if(alertAge>.37f){
 guardX=Mathf.Lerp(guardX,walkX+(patrolRight?-14:14),dt*8);
 guardY=Mathf.Lerp(guardY,walkY,dt*8);}
 if(alertAge>.91f)EngageRoom();
 return true;
 }
 float KeepY(float y)=>146+(y-91)*.59f;
 void PatrolSprite(){
 float y=KeepY(guardY),size=.61f+(guardY-91)*.002f;
 FloorShade(guardX,y,size,0);
 var run=TrackFor(RunTrack+bodyIndex[RoomFoe]);
 float key=Mathf.Repeat(clock*(alertAge>0?1.9f:1.1f),1)*8;
 if(run!=null)DrawEnemyKey(run,(int)key,key-(int)key,RoomFoe,guardX,y,size,false,0,patrolRight);
 else PaintFoe(RoomFoe,guardX,y,size,0,0,false);
 if(alertAge>0){int x=(int)guardX,h=(int)(y-74*size);
 O(x,h,6,11,dark);P(x-2,h-8,4,10,coral);P(x-2,h+4,4,4,gold);}
 }
 void RenderRoom(){
 System.Array.Clear(pixels,0,pixels.Length);fine=false;
 string c=roomInk[Room];
 if(passages[Room,0]>=0)StarPixel(240,132,6+Mathf.Sin(clock*4));
 if(passages[Room,1]>=0)StarPixel(444,185,6);
 if(passages[Room,3]>=0)StarPixel(36,185,6);
 if(passages[Room,2]>=0)StarPixel(240,224,6);
 if(FirstKeep&&RoomEnemy&&Room!=4){
 ShowHero(vault.seals==0?0:1,Motion.Idle,Mathf.Repeat(clock*.8f,1),323,153,.58f,-1);
 for(int i=-2;i<=2;i++)P(322+i*9,108,2,47,"4E5068");
 P(302,111,43,3,gold);}
 if(!RoomEnemy&&(Room==1||Room==5||Room==6))RoomFixture();
 if(RoomEnemy&&guardY<=walkY)PatrolSprite();
 float size=.58f+(walkY-91)*.002f;
 float phaseKey=Mathf.Repeat(striding?walkPhase*.13f:clock*.8f,1);
 if(!Alone){
 FloorShade(trailX,KeepY(trailY),size,0);
 ShowHero(FirstKeep?0:PartyArt(true),striding?Motion.Walk:Motion.Idle,phaseKey,trailX,KeepY(trailY),size*.93f,walkDir);}
 FloorShade(walkX,KeepY(walkY),size,0);
 ShowHero(FirstKeep?2:0,striding?Motion.Walk:Motion.Idle,phaseKey,walkX,KeepY(walkY),size,walkDir);
 if(RoomEnemy&&guardY>walkY)PatrolSprite();
 for(int i=0;i<24;i++)O(32+Mathf.Repeat(i*47+clock*4,415),220-Mathf.Repeat(i*73+clock*6,155),1,1,i%3==0?gold:c);
 Finish();
 }
}
