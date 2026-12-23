using UnityEngine;
public partial class CinderDuel {
 enum Blow { Jab, Lift, Hook, Heel, Dive, Cross, Cast, SkyKick,Atlas,Sweep,Elbow,Knee,Stomp,Palm,Comet,AshRain,Cage,Spire,GravityPulse,Wheel,Tidal,Eclipse }
 static readonly Blow aiJ=Blow.Jab,aiU=Blow.Lift,aiH=Blow.Hook,aiK=Blow.Heel,aiD=Blow.Dive,aiB=Blow.Cross,aiS=Blow.Cast;
 static readonly Blow[][] chainsAI={
 new[]{aiJ,aiU,aiJ,aiS,aiD}, new[]{aiK,aiB,aiS,aiH,aiD}, new[]{aiS,aiJ,aiH,aiU,aiB,aiD},
 new[]{aiH,aiK,aiS,aiB,aiD}, new[]{aiB,aiJ,aiU,aiH,aiS,aiD},new[]{aiU,aiS,aiJ,aiK,aiD},
 new[]{aiJ,aiB,aiK,aiH,aiS,aiD},new[]{aiS,aiK,aiJ,aiB,aiD},new[]{aiB,aiU,aiS,aiH,aiD},
 new[]{aiH,aiJ,aiK,aiB,aiS,aiD},new[]{aiK,aiS,aiU,aiJ,aiH,aiD}};
 Blow[] sequence=new Blow[14];
 static readonly Blow[][] aionPatterns={
 new[]{aiJ,aiU,aiS,aiH,aiB,aiK,aiJ,aiS,aiD},
 new[]{aiS,aiK,aiB,aiD,aiS,aiU,aiJ,aiH,aiS,aiD},
 new[]{aiB,aiU,aiJ,aiK,aiS,aiD,aiS,aiB,aiH,aiK,aiS,aiD},
 new[]{aiS,aiJ,aiU,aiS,aiD,aiH,aiB,aiK,aiS,aiU,aiJ,aiS,aiB,aiD}};
 Blow currentBlow;
 float juggleY,juggleV,bossY,hitBorn=-10;
 bool lastDeflect;
 int hitFlare;
 void BuildAssault(){
 if(caster==79||caster==Floors-1){var final=aionPatterns[form];swings=final.Length;final.CopyTo(sequence,0);waveBudget=8+form;PatternMix();return;}
 int id=(schools[caster]+form*3+(Reality==7?round:0))%chainsAI.Length;
 var row=chainsAI[id];
 int count=Mathf.Clamp(row.Length+(round+floor)%2+(enraged?2:0)+(floor>=50?1:0),waveBudget,10);
 swings=count;
 int extraBlows=count-row.Length;
 for(int i=0;i<extraBlows;i++)sequence[i]=i==0?(round%2==0?aiB:aiJ):i==1?aiK:aiS;
 row.CopyTo(sequence,extraBlows);
 if((round+form)%2==0){
 for(int i=0;i<count;i++){
 if(sequence[i]==aiU)sequence[i]=aiK;
 else if(sequence[i]==aiK)sequence[i]=aiU;
 else if(sequence[i]==aiJ)sequence[i]=aiH;
 else if(sequence[i]==aiH)sequence[i]=aiJ;
 }}
 if(enraged)sequence[count-2]=aiS;
 PatternMix();
 }
 void ClearJuggle(){slamAge=2;juggleY=juggleV=bossY=0;hitBorn=-10;}
 void JuggleTick(float dt){slamAge+=dt;
 if(juggleY>0||juggleV>0){
 juggleY+=dt*(juggleV-210*dt);juggleV-=420*dt;
 if(juggleY<=0){
 if(juggleV< -290){if(juggleV<=-450)GroundImpact(false,true);slamAge=0;landing=.25f;Smack(true);}
 juggleY=juggleV=0;}}
 float target=phase==Phase.Warn&&!volley?juggleY*(priorCast?Ease(0,.68f,t/Impact):1):0;
 bossY=Mathf.Lerp(bossY,target,1-Mathf.Exp(-dt*14));
 }
 void EnemyImpulse(){
 CaptureBossHit();hitBorn=clock;lastDeflect=parry>0;hitFlare=strike;
 bool lift=currentBlow==aiU||currentBlow==aiK;
 if(lift){
 float peak=Mathf.Max(juggleY+8,currentBlow==aiU?77:91);
 juggleV=Mathf.Sqrt(840*Mathf.Max(0,Mathf.Min(96,peak)-juggleY));
 }else if(currentBlow==aiD)juggleV=-450;
 else if(juggleY>1)juggleV=Mathf.Sqrt(840*Mathf.Max(0,Mathf.Min(89,juggleY+21)-juggleY));
 TechForce();
 if(currentBlow==aiB||currentBlow==aiD)pushSpeed-=lastDeflect?55:held?95:230;
 freeze=lastDeflect?.058f:lift||currentBlow==aiD?.065f:.034f;
 }
 void DuelSparks(float x,float y,float u,float v){
 bool incoming=clock-hitBorn<.26f&&clock>=hitBorn;
 if(!incoming&&(phase!=Phase.Chain||fx<=0))return;
 float q=incoming?(clock-hitBorn)/.26f:Mathf.Clamp01(1-fx/(stringActive?.18f:.34f));
 int level=incoming?hitFlare:Mathf.Min(step,20);
 float cx=incoming?x+8:u-5,cy=(incoming?y:v)-25;
 string col=incoming?(lastDeflect?"61FFFF":tint[Active]):Shade(priorSchool);
 ContactFlourish(cx,cy,q,level,incoming);
 int rays=10+level;
 for(int i=0;i<rays;i++){
 float angle=i*2.4f+level*1.73f,dx=Mathf.Cos(angle),dy=Mathf.Sin(angle);
 float r=(9+(i*17%27)+level)*(1-(1-q)*(1-q));
 float len=(1-q)*(6+i%9);
 L(cx+dx*r,cy+dy*r,cx+dx*(r+len),cy+dy*(r+len),0,i%3==0?white:col);
 if(i%4==0)StarPixel(cx+dx*r,cy+dy*r,3*(1-q));
 }
 if(level>=4||incoming&&lastDeflect)for(int i=0;i<52;i++){
 float a=i*.121f,r=(11+q*38);
 O(cx+r*Mathf.Cos(a),cy+r*.68f*Mathf.Sin(a),1-q,1-q,i%4==0?white:col);}
 }
 void FlameFrame(bool won,float top,float bottom){
 string edge=won?"FFCE70":"FF4935",hot=won?"FFF1AE":"FF9938";
 Stripe(0,0,960,500,"080413",(won?.12f:.83f)*Ease(0,.46f,t));
 for(int i=0;i<96;i++){
 float q=Mathf.Repeat(clock*(.38f+i%7*.031f)+i*.618f,1);
 float x=(i*317)%960+Mathf.Sin(clock*3+i)*13;
 Stripe(x,497-q*480,1+i%3,2+i%6,i%3==0?hot:edge,Mathf.Sin(q*3.14f)*.8f);}
 for(int i=0;i<94;i++){
 float x=104+i*8,h=(12+16*Mathf.Sin(i*.37f+clock*6)+14*Mathf.Sin(i*2.7f-clock*9)+22)*(won?.42f:1);
 float curl=Mathf.Sin(i*.55f+clock*5)*7;
 for(int n=0;n<6;n++){
 float k=n/6f,w=13-11*k;
 Stripe(x+curl*k*k+5*k,top-(n+1)*h/6,w,h/6+1,n<2?hot:n<4?edge:won?"EEAA40":"D82430",.91f-.74f*k);
 }
 Stripe(x,bottom,8,h*.24f,edge,.34f);
 if(i%5==0)Stripe(x+curl,top-h-6,2,3,hot,.8f);
 }
 Stripe(99,top,762,bottom-top,won?"181127":"260C1A",.99f);
 for(int j=0;j<2;j++){
 float yy=j==0?top:bottom;
 Stripe(98,yy,764,2,hot,1);Stripe(144,yy+(j==0?6:-6),672,1,edge,.65f);
 for(int i=-6;i<=6;i++)Box(480-6+Mathf.Abs(i),yy+i,13-2*Mathf.Abs(i),1,hot);}
 }
 int SlideY=>Mathf.RoundToInt(520*(1-Ease(.02f,.72f,t))-9*Mathf.Sin(Mathf.PI*Ease(.54f,.94f,t)));
 void DefeatScreen(){
 int d=SlideY;
 FlameFrame(false,124+d,380+d);
 Txt("FLOOR "+(floor+1)+"    /    "+lords[floor],140,148+d,680,16,"FFB577");
 string title=practice?"Practice over":"Party defeated";
 Txt(title,100,182+d,760,46,"9C1F26");Txt(title,100,179+d,760,46,"FFCC95");
 Txt(practice?"Tower progress unchanged":"Try a different skill pairing.",140,246+d,680,17,white);
 if(t<.72f)return;
 Card(171,295+d,194,49,"Retry",gold,()=>{if(runKind!=0)BeginRun(runKind);else if(practice)ResetFight();else StartFloor(floor);});
 Card(383,295+d,194,49,practice?"Testing":"Equip skills",white,()=>{if(practice)OpenLab();else OpenSkills(Page.Battle);});
 Card(595,295+d,194,49,"Main menu",white,()=>{practice=false;page=Page.Title;});
 }
}

