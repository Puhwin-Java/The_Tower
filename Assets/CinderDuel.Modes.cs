using UnityEngine;
public partial class CinderDuel {
 // Hero mode lasts for the selected chain. Extra attacks never consume manual links.
 int mode,extra,remaining;
 bool handoff,flipping,cinema;
 float film,extraX,extraY;
 string finalLabel;
 bool Opening=>step==0&&!handoff;
 string ExtraName=>extra==4?"COMEBACK  /  Rising kick":extra==3?"RAGE  /  Meteor kick":extra==2?"RAGE  /  Roundhouse":"RAGE  /  Jab";
 void NextRage(){
 remaining--;float r=UnityEngine.Random.value;
 StartExtra(r<.66f?1:r<.93f?2:3);
 }
 void StartExtra(int kind){
 extra=kind;queued=false;
 extraX=oldX+push+chase;extraY=oldY;
 chaseStart=chase;
 if(kind==4){extraY=Mathf.Min(extraY,174+camRise-heightBoss);rise=-Mathf.Max(340,heightBoss*2.7f);breaking=false;}
 Enter(Phase.Chain,kind==4?.74f:kind==3?.255f:kind==2?.15f:.105f);contactTime=span;
 }
 void ResolveExtra(){
 if(t<span)return;
 int kind=extra;
 fx=.32f;impactDir=1;freeze=kind==4?.052f:kind==1?.012f:.029f;
 Smack(kind!=1);Tone(kind==1?7:11);
 if(clock-blastAt>.64f)driftSpeed=Mathf.Max(driftSpeed,kind==1?510:kind==2?845:480);
 if(kind==3){ArmKick();if(kickFalling)rise=-Mathf.Max(1300,heightBoss*4);landing=.27f;}
 if(kind==4){if(below)GroundImpact(true);rise=640;launched=true;below=false;}
 Hurt(Mathf.RoundToInt((kind==1?6:kind==2?11:kind==3?23:16)*Bonus),ExtraName);
 if(boss==0)return;
 extra=0;oldX=328;oldY=174-heightBoss+camRise;
 chase=chaseStart=drift-push;
 if(remaining>0){NextRage();return;}
 if(kind==4){handoff=true;previousLink=Link.Uppercut;recent=lastRoute=-1;}
 else{previousLink=Link.Jab;recent=lastRoute=kind==1?3:kind==2?2:10;}
 Enter(Phase.Chain,kind==4?.89f:.64f*Tempo);
 }
 void ExtraPath(ref float ax,ref float ay,float bx,float by,float p){
 float hit=Ease(0,.96f,p);
 ax=Mathf.Lerp(extraX,bx-32,hit)-Mathf.Sin(p*Mathf.PI)*8;
 ay=Mathf.Lerp(extraY,by,hit)-Mathf.Sin(p*Mathf.PI)*(extra==3?48:extra==2?9:2);
 if(extra==4){
 float land=Ease(0,.56f,p),kick=Ease(.58f,1,p);
 ax=Mathf.Lerp(extraX,bx-60,land)+31*kick;
 ay=Mathf.Lerp(extraY,174,land)-15*Mathf.Sin(kick*2.5f);
 }}
 static readonly int[] jabFlow={16,17},kickFlow={9,11,12},meteorFlow={57,58,59,60},saveFlow={67,65,70,70,11,12};
 void DrawExtra(float x,float y,float size){
 float p=Mathf.Clamp01(t/span);
 if(PoseStrike(PartyArt(miraActive),extra==1?Motion.Jab:extra==3?Motion.Dive:Motion.Kick,p,x,y,size,1,heightBoss<10))return;
 if(!miraActive&&extra==4){Animate(kickFlow,p,x*2,y*2,size,1);return;}
 if(miraActive&&extra!=4){Animate(radiant?(extra==3?haloWing:haloSweep):(extra==1?miraSlash:miraRise),p,x*2,y*2,size,1);return;}
 if(extra==4&&radiant){Animate(haloWing,p,x*2,y*2,size,1);return;}
 if(extra==4&&p<.7f){DrawMotion(67,70,Ease(.03f,.68f,p),x*2,y*2,size,1);return;}
 if(extra==4&&p>.47f)for(int i=-7;i<=7;i++)O(x+i*(p-.47f)*9,y-6*Mathf.Sin(p*6+i),1,1,"6FFFFF");
 Animate(extra==1?jabFlow:extra==2?kickFlow:extra==3?meteorFlow:saveFlow,p,x*2,y*2,size,1);
 }
 void Aura(float x,float y){
 for(int i=0;i<38;i++){
 float f=Mathf.Repeat(clock*(1.35f+i%5*.18f)+i*.618f,1);
 float a=i*2.4f+clock*2.1f;
 float xx=x+(23+4*Mathf.Sin(a*3))*(1-f*.44f)*Mathf.Cos(a);
 float yy=y-57*f+4*Mathf.Sin(a);
 L(xx,yy,xx+3*Mathf.Sin(a+f),yy-8*(1-f),1,"A71332");
 L(xx,yy,xx+2*Mathf.Sin(a),yy-5*(1-f),0,i%4==0?"FFBE74":"FF363B");
 }}
 float FallCycle=>Mathf.Repeat(clock*1.65f,1);
 void FallPose(float x,float y,float size,bool mira){
 float q=Ease(0,830,-rise)*Ease(10,65,heightBoss);
 ShowHero(PartyArt(mira),Motion.Drift,FallCycle,x,y,size,1,false);
 for(int i=0;i<6;i++){
 float xx=x+(i%2==0?-1:1)*(18+i*2)*size;
 float yy=y-(5+Mathf.Repeat(clock*106+i*14,54))*size;
 L(xx,yy,xx,yy-14*q*size,0,"ADB9FC");}
 }
 void FlipPose(float x,float y,float size,bool mira){
 float q=Mathf.InverseLerp(.06f,.78f,t);
 float spin=Ease(.10f,.91f,q);
 float tuck=Ease(0,1,q);
 if(q>=1){ShowHero(PartyArt(mira),Motion.Idle,0,x,y,size,1);return;}
 // The authored knee tuck and the return arc share one simulation clock.
 ShowHero(PartyArt(mira),Motion.Tuck,tuck,x,y-9*size*Mathf.Sin(q*Mathf.PI),size,1,true,-2*Mathf.PI*spin);
 }
 void LaunchWind(float x,float y,float scale,float speed){
 float power=Ease(135,850,speed);
 if(power<.03f)return;
 for(int i=0;i<12;i++){
 float f=Mathf.Repeat(clock*(2.8f+power)+i*.317f,1);
 float side=(i%2==0?-1:1)*scale;
 float width=9+(i%4)*3;
 float length=(27+60*power)*scale;
 float tail=f*(1-f)*.83f;
 float a=x+side*(width+26*f*f),b=y+length*f;
 float k=Mathf.Max(0,f-tail);
 L(x+side*(width+26*k*k),y+length*k,a,b,0,i%3==0?"E3FBFF":"7BA8D8");
 }
 for(int i=0;i<2;i++){
 float f=Mathf.Repeat(clock*3+i*.5f,1);
 float r=scale*(10+29*f)*power;
 for(int side=-1;side<=1;side+=2){
 for(int j=0;j<6;j++){
 float u=j*.18f+.11f,v=u+.18f;
 L(x+side*r*u,y+scale*(f*44+6*u*u),x+side*r*v,y+scale*(f*44+6*v*v),0,j<3?"D7F7FF":"75AADE");
 }}}
 }
 // Slow only battle simulation, keeping UI and editor time independent.
 void FinalBlow(){
 film+=Time.unscaledDeltaTime*PlaybackRate;
 float dt=Time.unscaledDeltaTime*PlaybackRate*Mathf.Lerp(.09f,.42f,Ease(.57f,1.2f,film));
 if(phase==Phase.Chain)t=Mathf.Min(contactTime,t+dt);
 if(phase==Phase.Warn)t=Mathf.Min(Impact,t+dt);
 clock+=dt;PhysicsStep(dt);flash=Mathf.Max(0,flash-dt);fx=Mathf.Max(0,fx-dt);
 defenseAge+=dt;guard-=dt;
 if(film>1.24f){cinema=false;extra=mode=0;instinct=false;Enter(Phase.End);Tone(15);}
 }
 void Stripe(float x,float y,float w,float h,string col,float alpha){
 Color c=C(col);c.a=Mathf.Clamp01(alpha);GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
 void FilmOverlay(){
 float f=Ease(0,.24f,film);
 Box(0,0,960,38*f,dark);Box(0,500-38*f,960,38*f,dark);
 float cy=labelY+96,cx=labelX;
 if(finalLabel=="RIPOSTE"){cx=X(oldX+push)*2+42;cy=Y(oldY)*2-43;}
 for(int j=0;j<42;j++){
 float a=j*2.4f,r=film*(72+j%7*28);
 Stripe(cx+Mathf.Cos(a)*r,cy+Mathf.Sin(a)*r,3+j%5,2,j%3==0?white:gold,1-Ease(.55f,1.2f,film));}
 Txt(Enabled(18)?ExecutionName:finalLabel=="RIPOSTE"?"PERFECT PARRY":"FINAL BLOW",0,451+12*f,960,21,gold);
 Stripe(0,0,960,500,white,.58f*(1-Ease(0,.17f,film)));
 Stripe(0,0,960,500,dark,Ease(.91f,1.24f,film));
 }
 void VictoryScreen(){
 Stripe(0,0,960,500,"09091B",.94f);
 float reveal=Ease(.24f,1.14f,t);
 for(int i=0;i<64;i++){
 float h=Mathf.Repeat(i*71+t*(13+i%7),500);
 Stripe((i*283)%960,500-h,2,3,gold,.45f+.33f*Mathf.Sin(i+t*3));}
 GUI.color=new Color(1,1,1,.56f*reveal);GUI.DrawTextureWithTexCoords(new Rect(0,8,960,185),Vista(StageVista),new Rect(0,.30f,1,.34f));
 for(int i=0;i<Floors;i++){
 float q=Ease(i*.009f,i*.009f+.32f,t);
 float w=85-i*.66f,y=181-1.71f*i+15*(1-q);
 Stripe(480-w*.5f,y,w,2,i<=floor?"CE893C":"494363",q);
 Stripe(477,y,6,2,i<=floor?"FFF5BB":"21192D",q);
 if(i==floor)Stripe(480-157*reveal,y,314*reveal,2,gold,q);
 }
 FinishPose();int d=SlideY;
 FlameFrame(true,187+d,436+d);
 if(t<.18f)return;
 Txt(practice?"PRACTICE COMPLETE":floor==Floors-1?"TOWER CONQUERED":"FLOOR "+(floor+1)+" CONQUERED",0,202+d,960,32,gold);
 if(t<.76f)return;
 if(runKind!=0){RunWin();return;}
 if(Enabled(8))Txt(dropText,132,268+d,696,13,gold);
 Txt(lords[floor]+"    /    "+stages[floor],0,252+d,960,19,white);
 Txt(practice?"Tower progress unchanged":firstWin&&floor<5?"Unlocked   "+skills[floor*2]+"   +   "+skills[floor*2+1]:"Party level "+Level+"     /     "+cleared+" of "+Floors+" floors cleared",0,293+d,960,17,"96E8E3");
 if(Enabled(15))Txt(styleRanks[grade]+"   /   Style bonus   +"+styleGold+" gold",0,443+d,960,16,gradeColors[grade]);
 if(!practice)Txt(payout,112,322+d,736,16,gold);
 if(t<1.05f)return;
 Card(171,363,194,51,practice?"Retry":AtHub?"Visit refuge":floor==Floors-1?"Tower map":"Ascend",gold,()=>{if(practice)ResetFight();else if(AtHub)VisitHub();else if(floor==Floors-1)page=Page.Tower;else StartFloor(floor+1);});
 Card(383,363,194,51,practice?"Testing":"Equip skills",white,()=>{if(practice)OpenLab();else OpenSkills(Page.Battle);});
 Card(595,363,194,51,"Main menu",white,()=>{practice=false;page=Page.Title;});
 }
}


