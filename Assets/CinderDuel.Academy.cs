using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 int lesson,lessonSlot;
 float lessonTime,lessonWait;
 bool lessonSuccess;
 string lessonHint="";
 static readonly string[] drills={"Pick an art","Opening strike","Extend the chain","Tag your partner","Block","Perfect parry","Killer Instinct"};
 void StartLesson(){
 FlushTraining();roomBattle=runKind=0;practice=false;floor=0;
 bool gift=hubGift;ResetFight();hubGift=gift;entry=0;page=Page.Lesson;
 lessonHeld=false;lesson=0;lessonTime=lessonWait=0;lessonSuccess=false;lessonHint="";
 lessonSlot=0;
 for(int i=0;i<kit.Length;i++)if(Available(kit[i])){lessonSlot=i;break;}
 }
 int LessonInput=>lesson==0?12:lesson==1?0:lesson==2?SlotAction(lessonSlot):lesson==3?9:lesson==4?7:lesson==5?8:11;
 bool TimedLesson=>lesson==1||lesson==2||lesson==4||lesson==5;
 float LessonWindow=>lesson==5?ParryLength:lesson==4?.26f:BeatWindow;
 string DrillText(){
 switch(lesson){
 case 0:return "Open with "+arts[0]+". In battle, you can also click ARTS to choose a move.";
 case 1:return "Strike as the gold circle closes around the target.";
 case 2:return "Time slot "+(lessonSlot+1)+" to continue. Slots keep their keys when you replace a move.";
 case 3:return "Tag in "+Partner+". The three bonus hits keep your chain count unchanged.";
 case 4:return "Hold block through contact to reduce incoming damage.";
 case 5:return "Tap just before impact. Parry every swing to earn a counterattack.";
 default:return "Spend 24 KI for six free strikes, then continue with your own combo.";
 }}
 void LessonAction(){
 if(lesson>=drills.Length||lessonWait>0)return;
 float left=1-lessonTime;
 bool success=!TimedLesson||lesson==4&&left<=0||lesson==5&&left>=0&&left<=LessonWindow||lesson<4&&Mathf.Abs(left)<=LessonWindow;
 lessonSuccess=success;
 lessonHint=success?"Good!":left>0?"Too early   /   Try again":"Late   /   Try again";
 lessonWait=success?(lesson==3||lesson==6?1.02f:.54f):.62f;
 if(success){Smack(lesson>0);Tone(8+lesson);}else Tone(0);
 }
 void LessonTick(Keyboard k){
 if(k!=null&&k.escapeKey.wasPressedThisFrame){page=Page.Title;return;}
 if(lesson>=drills.Length){if(k!=null&&k.enterKey.wasPressedThisFrame)OpenDungeon();return;}
 float dt=Time.deltaTime;
 if(lessonWait>0){
 lessonWait-=dt;if(lessonWait>0)return;
 if(lessonSuccess)lesson++;
 lessonTime=lessonWait=0;lessonHint="";lessonSuccess=false;
 if(lesson==drills.Length){vault.learned=true;StoreHall();Tone(15);}
 return;}
 lessonTime+=dt*(lesson==5?.54f:.72f);
 if(lesson==4){
 if(lessonTime>=1){if(InputDown(binds[7],true)||lessonHeld)LessonAction();
 else{lessonHint="Hold through impact";lessonWait=.6f;}}
 return;}
 if(InputDown(binds[LessonInput]))LessonAction();
 else if(TimedLesson&&lessonTime>1+(lesson==5?0:LessonWindow))LessonAction();
 }
 bool lessonHeld;
 void RenderLesson(){
 System.Array.Clear(pixels,0,pixels.Length);fine=false;
 float q=Mathf.Clamp01(lessonTime),hit=lessonSuccess?1-Mathf.Clamp01(lessonWait/(lesson==3||lesson==6?1.02f:.54f)):0;
 bool defend=lesson==4||lesson==5;
 float ax=defend?177:149+104*Ease(.06f,1,q),bx=defend?322-106*Ease(.28f,1,q):293;
 float y=161;
 O(ax,y,25,4,dark);O(bx,y,34,5,dark);
 PaintFoe(0,bx,y,1.18f,defend?q:0,lessonSuccess?1-hit:0,false);
 if(lesson==3&&lessonSuccess){
 PoseStrike(PartyArt(true),Motion.Cut,Mathf.Abs(Mathf.Sin(hit*9.42f)),bx+43,y-39*Mathf.Sin(hit*3.14f),1,-1,false);
 RingArt(bx,y-26,25+hit*15,.64f,hit*6,orchid);}
 float strike=lesson==6&&lessonSuccess?Mathf.Abs(Mathf.Sin(hit*18.85f)):Ease(.72f,1,q);
 PoseStrike(0,defend?Motion.Guard:Motion.Jab,defend&&lessonSuccess?1:strike,ax,y,1.08f,1);
 if(lessonSuccess&&lesson>0){
 if(lesson==3||lesson==6){
 int times=lesson==3?3:6;
 NovaArt(bx-12,y-24,Mathf.Repeat(hit*times,1),lesson==3?orchid:gold,lesson);
 }else NovaArt(bx-12,y-24,hit,defend?blue:gold,lesson);}
 if(defend&&lessonSuccess)RingArt(ax,y-24,34+hit*16,.93f,hit*6,blue);
 if(TimedLesson&&!lessonSuccess){
 string c=defend?blue:gold;
 RingArt(bx,y-27,19,1,clock,white);
 RingArt(bx,y-27,19+55*(1-q),1,-clock,c);
 if(lesson==4&&(lessonHeld||InputDown(binds[7],true)))RingArt(ax,y-27,32,1,clock,blue);}
 Finish();
 }
 void LessonView(){
 VistaLayer(Vista(13),-96,1152);Stripe(0,0,960,540,dark,.43f);
 if(lesson>=drills.Length){
 Panel(109,104,742,322,gold);
 Txt("Training complete",126,136,708,32,gold);
 Txt("Walk with WASD or the arrows. Use E or Enter near doors and treasure.",127,208,706,16,white);
 Txt("Recover both seals to reach the boss. Your progress saves by room.",127,241,706,16,mint);
 Card(155,314,311,54,"Enter dungeon",gold,OpenDungeon);
 Card(494,314,311,54,"Main menu",white,()=>page=Page.Title);return;}
 if(Event.current.type==EventType.Repaint)RenderLesson();
 Img(actors,0,0,1);
 Stripe(0,0,960,103,dark,.93f);
 Txt("Training    /    "+(lesson+1)+" of "+drills.Length,18,16,265,18,mint);
 Txt(drills[lesson],274,12,413,25,gold);
 Card(758,13,182,39,"Skip   /   Esc",white,()=>page=Page.Title);
 Txt(DrillText(),24,62,912,17,white);
 Stripe(0,365,960,175,dark,.94f);
 if(lesson==6||lesson==3){
 int count=lesson==6?6:3;
 int n=lessonSuccess?Mathf.Min(count,1+(int)(count*(1-lessonWait/1.02f))):0;
 Txt(lesson==6?"24 KI   /   "+n+" of 6 free hits":"Tag   /   "+n+" of 3 bonus hits",260,320,440,18,gold);}
 string cue=lessonHint!=""?lessonHint:!TimedLesson?"Try it now":lesson==4?"Hold to block":1-lessonTime<=LessonWindow?"Now!":"Watch the ring";
 Txt(cue,24,379,912,23,lessonWait>0&&!lessonSuccess?coral:gold);
 Rect action=new Rect(262,427,436,57);
 Event e=Event.current;
 if(lesson==4&&e.type==EventType.MouseUp)lessonHeld=false;
 if(Button(action,KeyName(LessonInput)+"    "+(lesson==2?"Slot "+(lessonSlot+1):drills[lesson]),mint)){
 if(lesson==4)lessonHeld=true;else LessonAction();}
 for(int i=0;i<7;i++)Box(261+i*63,504,56,5,i<lesson?mint:i==lesson?gold:"493E68");
 }
}
