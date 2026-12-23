using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
Link echoPose,lastEcho;
 bool echoTint;
readonly Vector2[] scars=new Vector2[24];
float ImpactZoom=>Enabled(9)?Mathf.Max(0,1-(clock-heavyAt)*4)*33:0;
void Crater(){
 if(!Enabled(9))return;
 scars[scarCount++%24]=new Vector2(worldX+360+drift,clock);
}
void ShiftActors(ref float x,ref float y,ref float u,ref float v,ref int dir){
 float d=clock-dodgeAt;
 if(d<.36f)x-=30*Mathf.Sin(d*8.72f);
 if(clock-teleportAt<.31f&&phase==Phase.Chain){x=Mathf.Min(447,u+33);y=v;dir=-1;}
 if(Enabled(7)&&Reality==7)u+=Mathf.Sin(clock*4)*3;
}
void RingArt(float x,float y,float r,float squashY,float a,string c,int count=44){
 for(int i=0;i<count;i++){
 float p=a+i*6.283185f/count,b=p+6.283185f/count;
 L(x+Mathf.Cos(p)*r,y+Mathf.Sin(p)*r*squashY,x+Mathf.Cos(b)*r,y+Mathf.Sin(b)*r*squashY,0,i%6==0?white:c);}
}
void BoltArt(float x,float y,float u,float v,string c,int seed){
 for(int j=1;j<=10;j++){
 float dx=Mathf.Lerp(x,u,1f/(11-j))+(j==10?0:Mathf.Sin(seed+j*33+Mathf.Floor(clock*30))*8);
 float dy=Mathf.Lerp(y,v,1f/(11-j));
 L(x,y,dx,dy,1,c);L(x,y,dx,dy,0,white);x=dx;y=dy;}
}
void NovaArt(float x,float y,float p,string c,int id){
 if(p<0||p>=1)return;
 float f=1-(1-p)*(1-p);
 RingArt(x,y,4+f*47,.25f+.55f*(id%3),clock*3,c);
 for(int i=0;i<18;i++){
 float a=i*2.39996f+id*2+p*(id%2==0?1:-1),r=12+i%7*6;
 float dx=Mathf.Cos(a)*r,dy=Mathf.Sin(a)*r;
 L(x+dx*f,y+dy*f,x+dx*(f+.4f*(1-p)),y+dy*(f+.4f*(1-p)),p<.3f?1:0,i%3==0?white:c);}
}
void BeyondArt(float x,float y,float u,float v){
 if(vault.rules==0&&vault.nightWins==0&&runKind!=5)return;
 float age=clock-secretAt;
 if(secretId>=0&&age<.59f)FinisherArt(secretId,age/.59f,u,v);
 if(clock-soulAt<.7f&&vault.soul>=0){
 int id=vault.soul;float q=(clock-soulAt)/.7f;
 PaintFoe(id,u-88,v,1.1f,q,0,true);
 SignatureArt(q,u-9,v,u-84,v,id);
 NovaArt(u,v-28,q,tint[id],schools[id]);}
 if(clock-castAt<.42f)NovaArt(u,v-30,(clock-castAt)/.42f,evolved?gold:jobColors[Actor],Actor);
 if(clock-echoAt<.33f){
 float f=(clock-echoAt)/.33f;
 echoTint=true;
 PoseStrike(1,StrikePose(echoPose),f,u+63-34*f,v-13*Mathf.Sin(f*3.14f),.88f,-1,false);
 echoTint=false;
 if(Shot(echoPose)||MagicBeat(echoPose))BoltArt(u+40,v-30,u,v-21,"CE80FF",2);
 RingArt(u+30,v-23,28*f,.64f,clock,"DE88FF");}
 if(clock-teleportAt<.27f)BoltArt(u-50,v-29,x,y-17,blue,step);
 if(clock-dodgeAt<.32f){
 for(int j=1;j<=2;j++){
 int frame=Actor==0?16:65;echoTint=true;ShowHero(Actor,Motion.Run,.32f,x+10.5f*j,y,.8f,1,false);echoTint=false;
 for(int i=0;i<12;i++)L(x+5,y-i*4,x+j*17,y-i*4,0,i%2==0?blue:dark);}}
 if(clock-recoveryAt<.36f)RingArt(x,y-24,36,1,clock*9,blue,6);
 if(Enabled(6)&&Actor==2){
 RingArt(x,y-58,16,.27f,clock,gold);
 for(int j=0;j<2;j++){
 float a=clock*3+j*3.14f,b=x+39*Mathf.Cos(a),d=y-32+18*Mathf.Sin(a);
 StarPixel(b,d,4);L(b,d,b-6,d-5,0,white);L(b,d,b+6,d-5,0,white);}}
 if(formHits[Actor]>0){
 string c=jobColors[Actor];
 for(int j=0;j<18;j++){
 float a=clock*4+j*.349f;
 L(x+Mathf.Cos(a)*27,y-33+Mathf.Sin(a)*32,x+Mathf.Cos(a+.15f)*29,y-36+Mathf.Sin(a+.15f)*34,0,c);}
 for(int j=-1;j<=1;j+=2){
 if(Actor==0)BoltArt(x+j*17,y-60,x+j*28,y,c,j);
 else for(int i=0;i<9;i++)L(x+j*10,y-35,x+j*(43-i*2),y-65+i*6,0,i%2==0?c:white);}}
 if(vault.nightWins>0&&Enabled(9))for(int j=-2;j<=2;j++)L(x+j*4,y-58,x+j*4,y-62-(j%2==0?3:0),1,gold);
 if(Enabled(1)&&shields>0){
 for(int i=0;i<shields;i++){
 float a=clock+i*6.283f/(3+floor/25),b=u+34*Mathf.Cos(a),d=v-39+12*Mathf.Sin(a);
 O(b,d,4,7,"5F6897");L(b-3,d-5,b+3,d-5,0,white);L(b-3,d-5,b,d+6,0,blue);
 if(shields<3+floor/25){L(b-1,d-5,b+1,d,0,dark);L(b+1,d,b-2,d+3,0,dark);}}}
 if(clock-shellAt<.7f)NovaArt(u,v-36,(clock-shellAt)/.7f,blue,4);
 if(Enabled(9)){
 for(int i=0;i<Mathf.Min(scarCount,24)&&camRise<12&&!below;i++){
 float b=X(scars[i].x-worldX),d=Y(174),q=clock-scars[i].y;
 if(b< -60||b>540)continue;
 O(b,d,29,5,"150F1B");
 for(int j=-5;j<=5;j++){
 L(b,d,b+j*9,d+5*Mathf.Sin(j*24),0,j%2==0?"813A35":"37233A");
 if(q<.55f)O(b+j*15*q,d-(75+6*j)*q+165*q*q,2,2,"B4917C");}}
 if(cinema||clock-shellAt<.21f){
 for(int i=0;i<7;i++){
 float a=i*.897f+1.25f,b=u,d=v-35;
 for(int j=0;j<5;j++){
 float tx=b+Mathf.Cos(a)*17+Mathf.Sin(i+j)*6,ty=d+Mathf.Sin(a)*17;
 L(b,d,tx,ty,0,j%2==0?"FFCB9C":"D38774");b=tx;d=ty;}}}
 }
 if(Reality==5)for(int i=0;i<120;i++)O(i*4,180+5*Mathf.Sin(clock*6+i*.3f),2,2,i%6==0?white:"419FB8");
 if(Reality==2&&phase==Phase.Warn&&strike+1==Wave)for(int i=-9;i<=9;i++)L(x+i*3,175,x+i*3,175-Mathf.Clamp01(t/Impact)*Mathf.Abs(Mathf.Sin(i+clock*7))*29,0,i%3==0?gold:red);
 if(Reality==7&&round%2==0){
 CrownArt(Active,u,v,1.3f);
 for(int sign=-1;sign<=1;sign+=2)for(int j=0;j<12;j++){
 float a=clock*3+j*.21f;
 L(u+sign*18,v-42+j,u+sign*(68-2*j),v-95+6*j+8*Mathf.Sin(a),1,j%3==0?gold:tint[Active]);}}
 if(Reality==3&&phase==Phase.Warn&&strike%2==1)
 for(int i=0;i<10;i++){float a=clock+i*.6283f;StarPixel(x+Mathf.Cos(a)*39,y-24+Mathf.Sin(a)*35,2);}
 if(poison>0)for(int i=0;i<7;i++)O(x+Mathf.Sin(i*3+clock)*19,y-Mathf.Repeat(clock*28+i*7,57),1,1,"A5FC64");
}
void FinisherArt(int id,float f,float u,float v){
 string c=SecretHue(id);
 if(id>=7){
 int rays=3+id%6;
 float angle=(id%2==0?1:-1)*f*5;
 for(int i=0;i<rays;i++){
 float a=angle+6.283185f*i/rays,b=a+6.283185f*(1+id%2)/rays;
 float r=12+Mathf.Sin(f*3.14159f)*(32+id%4*7);
 float x=u+r*Mathf.Cos(a),y=v-29+r*Mathf.Sin(a);
 L(x,y,u+r*Mathf.Cos(b),v-29+r*Mathf.Sin(b),0,i%2==0?white:c);
 if(id%3==0)StarPixel(x,y,3);else if(id%3==1)L(x,y,u,v-29,0,c);}
 if(id==11||id==16)BoltArt(u,10,u,v-23,c,id);
 if(id==15||id==18)RingArt(u,v-34,47*(1-f),.4f,clock,blue);
 if(id==20)for(int j=-2;j<=2;j++)BoltArt(u+j*70,22,u,v-21,c,j);
 }
 NovaArt(u,v-28,f,c,id);
 switch(id){
 case 0:for(int j=0;j<5;j++)RingArt(u,v-10-78*f+j*6,6+j*4,.29f,f*8,c);break;
 case 1:case 6:for(int j=-1;j<=1;j++)BoltArt(u+j*54,15,u+j*9,v,c,j);break;
 case 2:BoltArt(u-78,v-26,u,v-26,blue,2);O(u,v-26,15*(1-f),15*(1-f),gold);break;
 case 3:O(u,v-28,23*(1-f),23*(1-f),dark);RingArt(u,v-28,38-34*f,.5f,f*6,"FD7BFF");break;
 case 4:for(int i=-2;i<=2;i++)L(u+i*18+60*(1-f),v-154+f*148,u+i*18+35*(1-f),v-122+f*122,2,gold);break;
 case 5:for(int i=0;i<5;i++)L(u-39,v-44+i*6,u+39,v-i*11,0,hues[i]);break;}
}
void Director(){
 float q=ultTime/1.82f;
 if(entry>0){
 float f=1-entry/1.4f;
 PaintFoe(floor,240,199,1.45f+.28f*Ease(0,.65f,f),Ease(.26f,.9f,f),0,false);
 RingArt(240,196,99,.17f,clock,tint[floor]);return;}
 int h=ultimate;
 string c=jobColors[h];
 float strikeAt=Ease(.64f,.95f,q);
 float bx=286,by=182,scale=1.25f;
 if(h==0){
 float lift=Ease(.11f,.48f,q);by-=76*lift-72*strikeAt;scale-=lift*.42f;
 for(int i=0;i<84;i++){
 float y=Mathf.Repeat(i*31+q*300,245);
 L(i*71%480,y,i*71%480,y+lift*9,0,i%4==0?white:"8486DF");}
 float jump=Ease(.2f,.57f,q),px=bx-54-30*jump+61*strikeAt,py=181-84*jump+67*strikeAt;
 if(q<.31f)PoseStrike(0,Motion.Rise,q/.31f,px,py,1.12f,1,false);
 else{
 float dive=Ease(.51f,.88f,q);
 for(int i=-1;i<=1;i++)BoltArt(px-46,py-48+i*11,px,py-23,"636BFF",i);
 PoseStrike(0,Motion.Dive,dive,px,py,1.18f,1,false);
 if(q>.6f)BoltArt(px+18,py-15,bx,by-26,blue,2);}
 if(q>.51f)for(int i=-2;i<=2;i++)BoltArt(bx+i*30,11,bx,by-19,c,i);
 }
 if(h==1){
 bx=242+Mathf.Sin(q*55)*5;by=163;
 for(int j=0;j<7;j++)RingArt(240,92,61+j*3,.92f,q+j*.29f,j%3==0?"602363":"361440",64);
 O(240,92,60,60,"8B366C");O(244,89,58,58,"1C0A31");RingArt(240,92,61,1,q,"EF89BC");
 for(int i=0;i<16;i++){float a=i*.3927f+q*.64f;L(240+Mathf.Cos(a)*62,92+Mathf.Sin(a)*62,240+Mathf.Cos(a)*(i%2==0?92:74),92+Mathf.Sin(a)*(i%2==0?92:74),0,"FD65AC");}
 for(int i=0;i<24;i++){
 float delay=.026f*i,p=Mathf.InverseLerp(delay,delay+.31f,q);
 if(p<=0||p>=1)continue;
 float a=2.4f*i,dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 int dir=dx>0?-1:1;float x=bx+dx*(214-181*p),y=by-25+dy*(100-67*p);
 for(int j=-1;j<=1;j++)L(x,y-23+j*3,x+dx*50,y-23+dy*42+j*3,0,j==0?c:"8335BA");
 echoTint=true;PoseStrike(1,i%3==0?Motion.Rise:Motion.Cut,p,x,y,.79f,dir,false);echoTint=false;}
 PoseStrike(1,Motion.Cut,Ease(.37f,.96f,q),111.5f+97*strikeAt,186-28*Mathf.Sin(strikeAt*3.14f),1.32f,1,false);
 }
 if(h==2){
 PoseStrike(2,Motion.Cast,Ease(0,.8f,q),136,168.5f-40.5f*Mathf.Sin(q*3.14f),1.4f,1,false);
 for(int j=0;j<4;j++)RingArt(bx,45+j*45,Mathf.Lerp(14,82,Ease(0,.6f,q)),.17f,q*6+j,c);
 for(int j=-12;j<=12;j++){
 float y=Mathf.Repeat(j*41-q*146,161)+28;
 float x=bx+j*6+Mathf.Sin(j*9)*11;StarPixel(x,y,j%2==0?3:1);
 if(q>.46f)L(bx+j*4,20,bx+j*2,20+171*Ease(.46f,.73f,q),1,Mathf.Abs(j)<6?white:j%2==0?"FFA944":"FFDD72");}
 if(q>.69f)for(int j=-2;j<=2;j++)RingArt(bx,182+j*3,19+Ease(.69f,.94f,q)*95,.13f,q*4,gold);}
 PaintFoe(Active,bx,by,scale,0,strikeAt*.65f,false);
 if(q>.72f)NovaArt(bx,by-22,(q-.72f)/.28f,c,h);
}
Texture2D[] faces;
Texture2D FaceArt(bool ally,bool active,int value,int max){
 var portrait=LabFace(ally);
 if(portrait)return portrait;
 var idle=ally?(radiant?haloIcon:miraIcon):kaiIcon;
 if(!Enabled(9)||ally&&radiant||!active)return idle;
 if(faces==null)faces=new[]{Portrait(16),Portrait(24),Portrait(3),Portrait(65),Portrait(70),Portrait(67)};
 int n=ally?3:0;
 if(ouch>0||value*3<max)return faces[n+1];
 if(phase==Phase.Chain)return faces[n+(Mathf.Repeat(clock*3,1)<.48f?0:2)];
 return phase==Phase.Warn?faces[n]:idle;
}
void PortraitMood(int x,bool active,int value,int max){
 float f=active?Mathf.Max(0,ouch)*2:0;
 if(f>0)Stripe(x+5,10,40,41,red,f);
 if(labFaces[0]){
 if(value*3<max)Stripe(x+5,10,40,41,red,.13f+.09f*Mathf.Sin(clock*5));
 return;}
 if(value*3<max||f>0||Mathf.Repeat(clock,4)<.09f){
 int a=value*3<max?1:0;
 for(int i=0;i<6;i++){Box(x+16+i,26+a*i*.4f,1,2,dark);Box(x+30-i,26+a*i*.4f,1,2,dark);}}
 if(active&&phase==Phase.Chain&&step>3)Stripe(x+16,26,16,1,gold,.7f);
}

}
