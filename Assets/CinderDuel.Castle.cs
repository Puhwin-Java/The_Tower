using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 const int GateRoom=8,GateKnight=9;
 bool GateFight=>roomBattle==GateRoom;
 bool GatePending=>PlayerPrefs.GetInt(SaveKey+"gate")==1;
 float alertAge,guardX,guardY;
 void ApproachCastle(){
 roomBattle=runKind=floor=book=form=guards=0;practice=false;
 SelectPartner(true);miraActive=true;hp=0;miraHP=MiraCap;UseProfile(2);
 page=Page.Approach;walkX=207;walkY=239;walkDir=1;walkPhase=roomAge=alertAge=0;
 guardX=243;guardY=121;striding=volley=false;negativeMix=0;
 PrepareBestiary();ReadyBody(GateKnight);
 }
 void GateTick(Keyboard k){
 float dt=Mathf.Min(.05f,Time.deltaTime);roomAge+=dt;
 if(k!=null&&k.escapeKey.wasPressedThisFrame){page=Page.Title;return;}
 if(alertAge>0){
 alertAge+=dt;
 float rush=Ease(.49f,1.02f,alertAge);
 guardX=Mathf.Lerp(243,walkX+16,rush);guardY=Mathf.Lerp(121,walkY-6,rush);
 if(alertAge>=1.18f){
 roomBattle=GateRoom;ResetFight();page=Page.Battle;
 }
 return;}
 if(k==null)return;
 float dx=(k[Key.D].isPressed||k[Key.RightArrow].isPressed?1:0)-(k[Key.A].isPressed||k[Key.LeftArrow].isPressed?1:0);
 float dy=(k[Key.S].isPressed||k[Key.DownArrow].isPressed?1:0)-(k[Key.W].isPressed||k[Key.UpArrow].isPressed?1:0);
 float dist=dt*(dx*dy!=0?.7071f:1)*109;
 float px=walkX,py=walkY;
 walkX=Mathf.Clamp(px+dx*dist,73,407);
 walkY=Mathf.Clamp(py+dy*dist*.76f,Mathf.Abs(walkX-240)<32?102:134,247);
 striding=walkX!=px||walkY!=py;
 if(dx!=0)walkDir=dx>0?1:-1;
 if(striding)walkPhase+=dt*1.55f;
 float x=walkX-243,y=(walkY-121)*1.21f;
 if(x*x+y*y<74*74){alertAge=.001f;striding=false;walkDir=x>0?-1:1;Tone(12);}
 }
 void DrawPilgrim(){
 float size=Mathf.Lerp(.57f,.92f,Mathf.InverseLerp(110,249,walkY));
 FloorShade(walkX,walkY,size,0);
 if(striding)for(int i=0;i<4;i++){
 float f=Mathf.Repeat(walkPhase*2+i*.25f,1);
 O(walkX+Mathf.Sin(i*8)*6,walkY-7*f,1.4f*(1-f),1.4f*(1-f),"E0AB74");}
 ShowHero(2,striding?Motion.Walk:alertAge>.5f?Motion.Guard:Motion.Idle,
 striding?Mathf.Repeat(walkPhase,1):alertAge>.5f?.46f:Mathf.Repeat(clock*.83f,1),walkX,walkY,size,walkDir);
 }
 void GateView(){
 float focus=Ease(0,.45f,alertAge);
 float z=1.08f+.095f*focus;
 float ox=(480-walkX*2)*.19f,oy=(392-walkY*2)*.15f;
 Rect frame=new Rect(Mathf.RoundToInt(480*(1-z)+ox),Mathf.RoundToInt(270*(1-z)+oy),960*z,540*z);
 GUI.color=Color.white;GUI.DrawTexture(frame,Vista(27));
 Stripe(0,0,960,540,"100F2A",.14f);
 if(Event.current.type==EventType.Repaint){
 System.Array.Clear(pixels,0,pixels.Length);fine=false;
 for(int j=0;j<2;j++)for(int i=0;i<9;i++){
 float q=Mathf.Repeat(clock*.84f+i*.123f,1);
 O(194+j*92+Mathf.Sin(i*11+clock*4)*q*8,53-q*23,1,1,i%2==0?gold:"FF923C");}
 if(walkY<guardY)DrawPilgrim();
 float scale=.71f+(guardY-121)*.002f;
 FloorShade(guardX,guardY,scale,0);
 PaintFoe(GateKnight,guardX,guardY,scale,alertAge>0?.14f+.81f*Ease(.38f,1.04f,alertAge):0,0,false);
 if(walkY>=guardY)DrawPilgrim();
 Finish();}
 GUI.color=Color.white;GUI.DrawTexture(frame,actors);
 if(alertAge>0){
 float gx=frame.x+guardX*2*z,gy=frame.y+(guardY-61)*2*z;
 Txt("!",gx-33,gy-40,66,38,dark);Txt("!",gx-33,gy-43,66,38,coral);
 Stripe(0,0,960,55,dark,.92f);Txt("Halt!   The gate is sealed!",80,10,800,23,gold);
 if(alertAge>1)Stripe(0,0,960,540,"FFF1BD",Ease(1,1.18f,alertAge));
 }else{
 Stripe(0,0,960,51,dark,.84f);
 Txt("Castle approach",12,9,265,20,gold);
 Txt("Reach the north gate",280,11,400,17,white);
 Card(807,7,139,36,"Esc   Menu",white,()=>page=Page.Title);
 Stripe(0,504,960,36,dark,.86f);
 Txt("Radiant Cleric     /     WASD or arrow keys to walk",45,508,870,15,gold);
 }
 if(roomAge<.55f)Stripe(0,0,960,540,dark,1-Ease(0,.55f,roomAge));
 }
 void GateTitle(){
 GUI.color=Color.white;GUI.DrawTexture(new Rect(0,0,960,540),Vista(26));
 Stripe(0,0,960,540,dark,.48f);
 Txt("ASHFALL",0,74,960,57,white);
 Txt(FirstKeep?"Inside the castle":"Castle approach",0,161,960,20,gold);
 Card(302,288,356,55,"Continue",gold,ResumeStory);
 Card(302,357,356,48,"Save files",white,()=>page=Page.Files);
 }
 void GateResult(){
 bool won=boss==0;int d=SlideY;
 FlameFrame(won,129+d,378+d);
 Txt("Castle approach",100,148+d,760,17,gold);
 Txt(won?"The gate opens":"Cleric defeated",90,185+d,780,34,won?gold:coral);
 Txt(won?"Find the two captives in the castle.":"Try again from the courtyard.",90,244+d,780,17,white);
 if(t<.6f)return;
 if(won)Card(295,293+d,370,52,"Enter the castle",gold,OpenDungeon);
 else{
 Card(200,295+d,268,48,"Retry",gold,ResetFight);
 Card(492,295+d,268,48,"Courtyard",white,ApproachCastle);}
 }
}
