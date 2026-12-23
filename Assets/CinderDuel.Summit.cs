using UnityEngine;
public partial class CinderDuel {
 const float EastLimit=36000;
 bool ClericLead=>radiant&&miraActive;
 float Pace=>ClericLead?.88f:1f;
 float ParryLength=>AttackSpeed*(runKind==6?.72f:1)*(enraged?.072f:Mathf.Max(.078f,.119f-floor*.0011f))*(ClericLead?.90f:1f);
 int duoHits;
 readonly float[] duoBeats={.21f,.47f,.73f,1.08f};
 void StartDuet(){
 Enter(Phase.Duet,1.24f);duoHits=0;
 driftSpeed=pushSpeed=0;breaking=false;rise=0;
 chase=chaseStart=drift-push;Tone(12);
 }
 void AdvanceDuet(){
 if(duoHits<4&&t>=duoBeats[duoHits]){
 int n=duoHits++;impactDir=n%2==0?1:-1;
 fx=.24f;freeze=n==3?.095f:.039f;Smack(n>=2);Tone(10+n);
 int atk=Atk(n%2==0?0:PartnerId);
 Hurt(Mathf.RoundToInt((20+cleared+atk)*(n==3?1.8f:1)*Bonus),"TWIN NOVA   "+duoHits+"/4");
 return;}
 if(duoHits==4&&t>=span){
 oldX=327;oldY=174+camRise-heightBoss;StartMeteor();}
 }
 void DuetPose(float u,float v,float scale){
 
 float s=Ease(0,.15f,t)*(1-Ease(1.08f,1.24f,t));
 for(int i=0;i<2;i++){
 int dir=i==0?1:-1;
 float beat=i==0?(t<.47f?.21f:.73f):(t<.73f?.47f:1.08f);
 float p=Ease(beat-.2f,beat,t),back=Ease(beat,beat+.18f,t);
 float lunge=Mathf.Max(p*(1-back),Ease(.88f,1.08f,t));
 float x=u-dir*(27+(1-lunge)*49)*scale;
 float y=v-(1-lunge)*(i==0?22:38)*s;
 string c=i==0?"6DEBFF":radiant?gold:"FF699D";
 for(int j=-4;j<=4;j++)L(x-dir*8,y-20+j*3,x-dir*(19+32*lunge-Mathf.Abs(j)*3),y-20+j*3,0,j==0?white:c);
 int[] seq=i==0?(t<.47f?jabFlow:kickFlow):radiant?(t<.73f?haloSweep:haloWing):miraSlash;
 PoseStrike(PartyArt(i==1),i==0?(t<.47f?Motion.Jab:Motion.Kick):radiant?Motion.Cast:Motion.Cut,lunge,x,y,scale,dir,false);
 }
 for(int i=0;i<2;i++)for(int j=0;j<30;j++){
 float a=t*10+i*Mathf.PI-j*.043f;
 float r=(95-70*Ease(.79f,1.08f,t))*s;
 O(u+r*Mathf.Cos(a),v-26+r*.45f*Mathf.Sin(a),2-j*.05f,1.6f,j<4?white:i==0?"75DDFF":gold);}
 if(duoHits>0)StarPixel(u,v-22,(duoHits==4?43:20)*(1-Ease(duoBeats[duoHits-1],duoBeats[duoHits-1]+.17f,t)));
 }
 bool draggingZoom;
 void SetBattleZoom(int value){
 battleZoom=Mathf.Clamp(value,MinZoom,MaxZoom);
 PlayerPrefs.SetInt(ZoomPref,battleZoom);
 if(!draggingZoom)PlayerPrefs.Save();
 }
 void ZoomMeter(){
 const int left=303,width=390,y=303;
 var e=Event.current;
 var track=new Rect(left-10,y-19,width+20,38);
 bool over=track.Contains(e.mousePosition);
 if(e.type==EventType.MouseDown&&e.button==0)draggingZoom=over;
 if(draggingZoom&&(e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
 bool release=e.type==EventType.MouseUp;
 SetBattleZoom(MinZoom+Mathf.RoundToInt((e.mousePosition.x-left)*(MaxZoom-MinZoom)/width));
 if(release){draggingZoom=false;PlayerPrefs.Save();}
 e.Use();
 }
 Stripe(67,281,826,44,"100D20",.88f);
 Txt("Battle zoom",72,290,128,16,white);
 Txt(battleZoom+"%",200,289,60,17,gold);
 if(Button(new Rect(260,286,32,34),"-",mint))SetBattleZoom(battleZoom-5);
 if(Button(new Rect(704,286,32,34),"+",mint))SetBattleZoom(battleZoom+5);
 if(Button(new Rect(747,286,141,34),"Reset   "+DefaultZoom+"%",gold))SetBattleZoom(DefaultZoom);
 float fill=(battleZoom-MinZoom)*width/(float)(MaxZoom-MinZoom);
 Box(left,y-3,width,6,"483F62");
 Box(left,y-3,fill,6,mint);
 for(int n=MinZoom;n<=MaxZoom;n+=5){
 float x=left+(n-MinZoom)*width/(float)(MaxZoom-MinZoom);
 Box(x-1,y-6,2,12,n==100?gold:"81769C");}
 Box(left+fill-6,y-10,12,20,dark);
 Box(left+fill-4,y-8,8,16,draggingZoom||over?white:gold);
 }
 int speedPercent=100;
 bool draggingSpeed;
 float PlaybackRate=>speedPercent*.01f;
 float BattleDelta=>Time.deltaTime*(page==Page.Battle?PlaybackRate:1f);
 void SpeedMeter(){
 const int left=303,width=390,y=503;
 var e=Event.current;
 bool over=new Rect(left-10,y-19,width+20,38).Contains(e.mousePosition);
 if(e.type==EventType.MouseDown&&e.button==0)draggingSpeed=over;
 if(draggingSpeed&&(e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
 speedPercent=5+5*Mathf.RoundToInt(29*Mathf.Clamp01((e.mousePosition.x-left)/width));
 if(e.type==EventType.MouseUp)draggingSpeed=false;
 e.Use();
 }
 Stripe(67,y-22,826,44,"100D20",.88f);
 Txt("Battle speed",72,y-13,128,16,white);
 Txt(speedPercent+"%",200,y-14,60,17,gold);
 if(Button(new Rect(260,y-17,32,34),"-",mint))speedPercent=Mathf.Max(5,speedPercent-5);
 if(Button(new Rect(704,y-17,32,34),"+",mint))speedPercent=Mathf.Min(150,speedPercent+5);
 if(Button(new Rect(747,y-17,141,34),"Normal  100%",gold))speedPercent=100;
 float fill=(speedPercent-5)*width/145f;
 Box(left,y-3,width,6,"483F62");Box(left,y-3,fill,6,mint);
 foreach(int mark in new[]{5,25,50,75,100,125,150})
 Box(left+(mark-5)*width/145f-1,y-6,2,12,mark==100?gold:"81769C");
 Box(left+fill-6,y-10,12,20,dark);Box(left+fill-4,y-8,8,16,draggingSpeed||over?white:gold);
 }
 void PauseControls(){
 Txt("Ascent paused",50,38,860,26,gold);
 Txt(Hero+"    /    "+jobs[Actor]+"    /    "+(runKind==4?"Unlimited":MaxChain+" hit limit"),68,72,824,17,jobColors[Actor]);
 Txt("Choose an art    /    "+(Both?"Solo and team":"Solo only"),65,98,830,15,white);
 for(int i=0;i<6;i++){
 int n=i;bool ready=phase==Phase.Pick&&(i<4||Both);
 string name=KeyName(12+i)+"   "+arts[Art(i)];
 if(Button(new Rect(67+i%3*278,126+i/3*38,270,34),name,ready?(i>=4?gold:white):"877A91")&&ready){
 page=Page.Battle;Choose(n);return;}}
 Txt("Difficulty "+(heat+1)+"/6    /    "+Bonus.ToString("0.0")+"x damage     /     Higher levels narrow the timing window",65,205,830,16,gold);
 for(int i=0;i<6;i++){
 int n=i;Card(67+i*139,236,131,36,(i+1).ToString(),heat==i?gold:"948AAA",()=>heat=n);}
 ZoomMeter();SpeedMeter();
 Card(67,335,270,42,"Resume",gold,()=>page=Page.Battle);
 Card(345,335,270,42,"Key bindings",white,OpenKeys);
 if(!Alone&&Button(new Rect(623,335,270,42),KeyName(9)+"   Swap to "+(miraActive?"Kai":Partner),phase==Phase.Pick&&mode==0&&Both?gold:"897F99")&&phase==Phase.Pick&&Both&&mode==0){page=Page.Battle;Swap();return;}
 Card(67,386,270,42,"Retry",white,()=>{ResetFight();page=Page.Battle;});
 if(!Alone)Card(345,386,270,42,"Testing",gold,OpenLab);
 Card(623,386,270,42,GateFight?"Courtyard":roomBattle>0?"Return to room":"Tower map",white,()=>{if(roomBattle>0)ReturnToRoom();else{practice=false;page=Page.Tower;}});
 Txt(Alone?"Solo   /   Radiant Cleric":"Tag with "+KeyName(9)+" or a portrait. Cleric parties get 25 hits.",67,446,545,14,white);ImpactOption();
 }
 void CrownArt(int id,float x,float y,float s){
 bool apex=id==79||id==Floors-1;string c=apex?(form==0?gold:form==1?"63F9FF":form==2?"C797FF":"FF4A68"):tint[id];
 float r=(apex?53:37)*s;
 float cy=y-41*s;
 int rays=apex?12+form*2:5+id%5;
 for(int i=0;i<rays;i++){
 float a=i*6.283185f/rays+clock*(id%2==0?1:-1)*(.45f+form*.11f);
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a),l=r*(1.2f+.08f*Mathf.Sin(5*clock+i));
 L(x+dx*r,cy+dy*r,x+dx*l,cy+dy*l,1,c);
 if(apex)StarPixel(x+dx*l,cy+dy*l,3+form);}
 if(!apex)return;
 for(int side=-1;side<=1;side+=2)for(int j=0;j<9;j++){
 float f=j/8f,a=clock*3+f*2;
 float tx=x+side*(68+31*Mathf.Sin(f*2.7f)+6*Mathf.Cos(a))*s,ty=cy+(-59+93*f+6*Mathf.Sin(a))*s;
 L(x+side*14*s,cy,tx,ty,3,"411750");
 L(x+side*14*s,cy,tx,ty,1,j%2==0?c:gold);
 L(tx,ty,tx-9*side,ty+3,0,white);}
 }
}

