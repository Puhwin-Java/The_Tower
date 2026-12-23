using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 float wallDir,wallDelay,scarX,scarY,arrival=-100;
 bool hushed;
 void StyleTravel(float dt){
 if(kickFalling||!Enabled(13)||phase!=Phase.Chain){wallPending=false;return;}
 if(!wallPending&&Mathf.Abs(driftSpeed)>2050&&clock-bounceAt>.6f){
 wallPending=true;wallDelay=.115f;wallDir=Mathf.Sign(driftSpeed);}
 if(wallPending&&(wallDelay-=dt)<=0){
 wallPending=false;bounceAt=clock;driftSpeed=-wallDir*1080;rise=Mathf.Max(460,rise);launched=true;
 freeze=Mathf.Max(.035f,freeze);Smack(true);Say("Wall rebound");}
 }
 void StyleShift(ref float x,ref float y,ref float u,ref float v,ref int dir){
 if(Enabled(16)&&phase==Phase.Warn&&!volley&&strike>0&&(Style+strike)%3==0){
 float q=Ease(.22f,.52f,t/Impact)-Ease(.57f,.84f,t/Impact);
 u=Mathf.Lerp(u,Mathf.Max(26,x-40),q);}
 if(phase!=Phase.Chain)return;
 if(Enabled(13)&&clock-bounceAt<.28f){
 float a=Ease(0,.22f,clock-bounceAt);
 x=Mathf.Lerp(x,u-wallDir*34,Mathf.Sin(a*3.14f));}
 if(Enabled(13)&&clock-pursueAt<.26f){
 float a=1-Ease(.04f,.26f,clock-pursueAt);
 x=Mathf.Lerp(x,u-18,a);y=Mathf.Min(218,y+a*48);}
 if(Enabled(13)&&clock-blitzAt<.26f&&stringActive){
 dir=stringIndex%2==0?1:-1;x=u-dir*34;y=v-12*Mathf.Sin(35*(clock-blitzAt));}
 if(Enabled(16)&&clock-catchAt<.26f&&stringActive){
 float reversal=Ease(.07f,.21f,clock-catchAt);
 x=u-28+60*reversal;y=v-31*Mathf.Sin(reversal*Mathf.PI);dir=reversal<.5f?1:-1;
 }
 if(Enabled(19)&&markHero==1&&guards>0&&clock-heroAt<.23f&&stringActive){
 dir=stringIndex%2==0?1:-1;x=u-dir*36;}
 }
 void Spectral(float x,float y,int hero,int facing,float size=.78f){
 bool old=echoTint;echoTint=true;
 int f=hero==0?17:69;
 ShowHero(hero,Motion.Run,Mathf.Repeat(clock*2,1),x,y,size,facing,false);echoTint=old;
 }
 void StyleArt(float x,float y,float u,float v){
 if(Enabled(16)){
 if(clock-catchAt<.16f){Limb(u,v-28,x+16,y-26,4,"3C233A",gold);RingArt(x+16,y-26,9,.9f,clock*9,coral);}
 if(phase==Phase.Warn&&!volley&&strike>0&&(Style+strike)%3==0&&t/Impact>.22f&&t/Impact<.84f)
 RingArt(u,v-23,33,.94f,clock*6,orchid);
 }
 if(Enabled(13)&&phase==Phase.Chain){
 if(grabbing&&heightBoss<12)for(int i=0;i<18;i++){
 float d=Mathf.Repeat(clock*3+i*.17f,1);
 O(u-90*d,v-16*Mathf.Sin(3.14f*d),3,1+i%3,i%2==0?gold:"B78469");}
 
 float blitz=clock-blitzAt;
 if(blitz<.33f)for(int j=-1;j<=1;j+=2){
 Spectral(u+j*48,v-22*Mathf.Sin(blitz*25*j),markHero,-j);
 L(u+j*94,v-22,u,v-28,1,orchid);}
 if(clock-pursueAt<.33f)BoltArt(u,v+55,u-12,v-36,blue,3);
 if(wallPending||clock-bounceAt<.36f){
 float age=wallPending?0:clock-bounceAt;
 float edge=Mathf.Clamp(u+wallDir*(22+age*88),12,465);
 for(int i=0;i<16;i++){
 float s=age*(44+i*5),h=v-10-i*5;
 float a=edge-wallDir*s*Mathf.Sin(i*26);
 L(a,h+s*.65f,a+wallDir*(11+i%3*4),h-5+s*.6f,3,i%2==0?"574365":"887087");
 L(a,h+s*.65f,a,h+5+s*.65f,1,age>0?gold:"D8ADC1");}
 if(age>0)NovaArt(edge,v-28,age*2.7f,gold,5);}
 }
 if(Enabled(14)&&clock-mixAt<.58f)FusionArt(u,v-23,(clock-mixAt)/.58f);
 if(Enabled(19))AwakenedArt(x,y,u,v);
 if(Enabled(18)){
 if(Mathf.Abs(driftSpeed)>350||Mathf.Abs(rise)>650){
 float d=Mathf.Sqrt(driftSpeed*driftSpeed+rise*rise);
 for(int i=0;i<15;i++){
 float a=i*2.4f,r=18+i%4*5,tx=u+Mathf.Cos(a)*r,ty=v-23+Mathf.Sin(a)*r;
 float s=Mathf.Min(92,d*.034f)*(i%4+1)*.25f;
 L(tx,ty,tx-s*driftSpeed/d,ty+s*rise/d,0,i%3==0?white:gold);}}
 if(clock-scarTime<1.5f&&!below){
 for(int i=-3;i<=3;i++)L(scarX,scarY,scarX+i*12,scarY+Mathf.Sin(i*15)*4,0,clock-scarTime<.45f?blue:"4B304F");}
 }
 if(vault.trim>0&&Enabled(15)&&phase==Phase.Chain)
 for(int i=0;i<11;i++)O(x-i*4,y-19+Mathf.Sin(clock*10+i)*9,1.1f,1.1f,vault.trim==1?gold:orchid);
 }
 void FusionArt(float u,float v,float q){
 string c=mixColor[mix];float r=13+64*q;
 switch(mix){
 case 1:case 5:
 for(int i=0;i<4;i++)BoltArt(u+Mathf.Sin(i*14+q*4)*55,v-126,u,v,i%2==0?c:mix==1?coral:orchid,i);
 if(mix==5)O(u,v,22*(1-q),22*(1-q),dark);
 RingArt(u,v,r,.65f,q*8,c);break;
 case 2:
 for(int i=0;i<14;i++)O(u+Mathf.Sin(i*15)*r,v-65*q+Mathf.Cos(i)*12,10*(1-q),14*(1-q),i%2==0?c:"BD98C6");break;
 case 3:case 7:
 for(int i=-4;i<=4;i++)RingArt(u+i*13,v+19-10*Mathf.Sin(q*8+i),16,.56f,i*.04f,c);
 if(mix==3)BoltArt(u,v-118,u,v+19,blue,4);
 else for(int j=1;j<5;j++)RingArt(u,v,r*j/4,.4f,q*4,orchid);break;
 case 4:NovaArt(u,v,q,gold,3);RingArt(u,v,r*1.5f,.21f,-.29f,coral);break;
 case 6:for(int i=0;i<23;i++){
 float dx=Mathf.Cos(i*37),dy=Mathf.Sin(i*37);
 L(u+dx*r,v+dy*r,u+dx*(r+12),v+dy*(r+12)+q*6,1,i%3==0?white:c);}break;
 }
 }
 void AwakenedArt(float x,float y,float u,float v){
 if(phase!=Phase.Chain)return;
 float age=clock-heroAt;
 int h=markHero;
 bool formActive=formHits[h]>0||step>=12;
 if(h==0){
 if(step>=3)for(int i=0;i<Mathf.Min(5,step/3);i++)
 BoltArt(x+3,y-44+i*6,x-24-i*4,y-48+i*9,formActive?gold:blue,i);
 if((styleLast==Link.Jab||styleLast==Link.Fists)&&age>.12f&&age<.32f){
 BoltArt(u-13,v-150,u,v-22,blue,7);NovaArt(u,v-23,(age-.12f)*5,blue,3);
 if(scarTime<heroAt){scarTime=clock;scarX=u;scarY=v;}}
 }else if(h==1){
 if(age<.38f){
 Spectral(u+38,v-16*age,1,-1);
 if(age>.17f)NovaArt(u+36,v-24,(age-.17f)*4.7f,orchid,5);
 if(formActive)Spectral(u-41,v-21,1,1);}
 }else{
 RingArt(x,y,34,.26f,0,gold);RingArt(x,y-53,18,.33f,0,white);
 if(step>0&&step%5==0&&age<.42f){
 float sy=v-27-113*(1-Ease(0,.22f,age));
 L(u,sy-55,u,sy,3,gold);L(u,sy-56,u,sy,1,white);L(u-14,sy-43,u+14,sy-43,2,gold);
 if(age>.2f)NovaArt(u,v-24,(age-.2f)*4,gold,5);}
 if(formActive){
 Spectral(x-19,y,2,1,1.65f);
 for(int j=-1;j<=1;j+=2)for(int i=0;i<3;i++)for(int k=0;k<6;k++){
 float a=i*.6f-.92f+.12f*Mathf.Sin(clock*8)+.04f*k;
 float r=58-k*4;
 L(x+j*9,y-28,x+j*r*Mathf.Cos(a),y-28+r*Mathf.Sin(a),1,k%3==0?gold:white);}
 }}
 }
 void StyleCamera(){
 if(!Enabled(17))return;
 float tilt=phase==Phase.Chain&&(styleLast==Link.Dive||styleLast==Link.Axe||styleLast==Link.Spin)?1-Ease(.02f,.32f,clock-heroAt):0;
 float bullet=salvo&&Shot(choice)&&fourth?Mathf.Sin(Mathf.Clamp01(castAge/ShotTravel)*Mathf.PI):0;
 float swell=.032f*tilt+.075f*bullet+.023f*Mathf.Clamp01(Mathf.Abs(driftSpeed)/2600);
 if(swell<=0)return;
 GUIUtility.ScaleAroundPivot(Vector2.one*(1+swell),new Vector2(Mathf.Lerp(480,impactX,bullet),250));
 GUIUtility.RotateAroundPivot(1.45f*tilt,new Vector2(480,250));
 }
 void Fracture(){
 if(Enabled(16)&&(form>0||boss*10<=MaxLife))Stripe(0,0,960,500,boss*10<=MaxLife?"BC161F":tint[Active],.12f+.045f*Mathf.Sin(clock*5));
 float a=clock-breakAt;
 bool night=Enabled(19)&&phase==Phase.Chain&&markHero==1&&(formHits[1]>0||step>=12);
 if(!night&&(!Enabled(13)||a>3.3f))return;
 float open=night?1:Ease(0,.28f,a)*(1-Ease(2.7f,3.3f,a));
 for(int i=0;i<32;i++){
 float k=Mathf.Clamp01(open*1.8f-.76f*Mathf.Abs(Mathf.Sin(i*63)));
 GUI.color=night?new Color(.39f,.35f,.48f,k):new Color(.75f,.46f,1,k);
 GUI.DrawTextureWithTexCoords(new Rect(i*30,0,31,500),Vista(12),new Rect(i/32f,(1-k)*.3f,.032f,.7f));
 if(k>0&&k<1)Stripe(i*30,0,2,500,white,k);}
 GUI.color=Color.white;
 }
 void StyleOverlay(){
 if(Enabled(18)&&freeze>0&&phase!=Phase.End){
 for(int i=0;i<22;i++){
 float d=Mathf.Repeat(Time.unscaledTime*2+i*.38f,1);
 Stripe(impactX+Mathf.Cos(i*17)*d*82,impactY+Mathf.Sin(i*17)*d*67,2+i%4,3,i%3==0?white:gold,1-d);}
 }
 if(!Enabled(17))return;
 if(phase==Phase.Duet&&duoHits==0||ultimate>=0&&ultTime<.33f||phase==Phase.Chain&&Team&&Opening&&t<.29f){
 bool solo=ultimate>=0;
 for(int j=0;j<(solo?1:2);j++){
 float k=solo?ultTime:t;
 float x=(j==0?-1:1)*(1-Ease(0,.17f,k))*300+(solo?389:j==0?250:527);
 int h=solo?ultimate:j==0?0:PartnerId;
 Stripe(x-18,109,218,185,dark,.88f);
 GUI.color=Color.white;GUI.DrawTexture(new Rect(x,111,180,180),h==0?kaiIcon:h==1?miraIcon:haloIcon);
 Box(x-18,290,218,4,jobColors[h]);}}
 if(clock-heavyAt<.26f)for(int i=0;i<28;i++){
 float w=(1-Ease(.01f,.26f,clock-heavyAt))*(12+9*Mathf.Sin(i+clock*41));
 Stripe(0,18*i,w,18,orchid,.53f);Stripe(960-w,18*i,w,18,orchid,.53f);}
 }
}
