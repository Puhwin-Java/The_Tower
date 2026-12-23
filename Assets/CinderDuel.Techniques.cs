using UnityEngine;
public partial class CinderDuel {
 readonly string[] techniques={"Skybreaker Kick","Atlas Slam","Crescent Sweep","Phantom Elbow","Spiral Knee","Fault Stomp","Reversal Palm","Comet Dive","Ash Barrage","Storm Cage","Glacial Spire","Gravity Pulse","Solar Wheel","Tidal Crush","Eclipse Ray"};
 readonly float[] techBeat={.89f,1.02f,.79f,.72f,.77f,.95f,.85f,.91f,1.01f,.94f,1.12f,1.03f,.97f,1.06f,1.18f};
 readonly string[] techColors={"FFE397","FF8657","BB87FF","FF467C","6AE7FF","F69455","FFB46D","FF6833","FF8752","65C8FF","8CFFFF","BE87FF","FFDD61","51D8DA","F78DFA"};
 int Tech=>(int)currentBlow-(int)Blow.SkyKick;
 void PatternMix(){
 int n=(floor+round-1+form*4)%15;
 int at=(floor+round+form-1)%(Wave-2);
 sequence[at]=(Blow)((int)Blow.SkyKick+n);
 if(n==0)sequence[at+1]=Blow.Atlas;
 else if(n==1&&at>0)sequence[at-1]=Blow.SkyKick;
 if(floor>=8)sequence[Wave-1]=(Blow)((int)Blow.SkyKick+(n+7)%15);
 if(floor>=35)sequence[Wave-2]=(Blow)((int)Blow.SkyKick+(n+11)%15);
 }
 float slamAge=2;
 void TechForce(){
 int n=Tech;if(n<0)return;
 float force=lastDeflect?.25f:held?.52f:1;
 switch(n){
 case 0:juggleV=Mathf.Sqrt(840*Mathf.Max(0,387-juggleY));break;
 case 1:case 5:case 7:case 13:
 juggleV=n==1?-1100:n==7?-820:-570;
 if(juggleY<1){GroundImpact(false,true);slamAge=0;landing=.3f;juggleV=0;}
 pushSpeed-=(n==5?440:145)*force;break;
 case 2:pushSpeed-=480*force;juggleV=130;break;
 case 3:pushSpeed-=710*force;break;
 case 4:juggleV=300;pushSpeed-=175*force;break;
 case 6:pushSpeed=610*force;break;
 case 8:pushSpeed-=300*force;break;
 case 9:juggleV=160;break;
 case 10:juggleV=365;break;
 case 11:pushSpeed=420*force;juggleV=235;break;
 case 12:pushSpeed-=520*force;juggleV=108;break;
 case 14:pushSpeed-=870*force;break;
 }
 }
 void SlamDebris(float x,float y){
 if(slamAge>.42f)return;
 float q=slamAge/.42f;
 for(int i=0;i<33;i++){
 float dx=(i%2==0?-1:1)*(8+i*2)*q,dy=4*q*(1-q)*(6+i*19%36);
 O(x+dx,y-dy,3*(1-q),2*(1-q),i%3==0?"FEB556":"815461");
 L(x+dx,y,x+dx*1.3f,y-2,0,"FFAE72");}
 }
 void TechPose(float p,ref float bx,ref float by){
 float a=Mathf.Sin(Mathf.PI*p);
 switch(Tech){
 case 0:by+=18*a-12*Ease(.72f,1,p);break;
 case 1:by-=36*a;bx+=40*a;break;
 case 2:by+=15*a;bx-=17*a;break;
 case 3:bx+=75*Mathf.Sin(3.14f*Ease(0,.95f,p));break;
 case 4:by-=27*a;bx+=Mathf.Sin(p*12)*15*a;break;
 case 5:by-=33*a;break;
 case 6:bx-=37*a;break;
 case 7:by-=61*a;bx+=47*a;break;
 }
 }
 void TechArt(float p,float x,float y,float u,float v){
 int n=Tech;string c=techColors[n];
 float f=Ease(.34f,1,p);
 float a=Mathf.Lerp(u-10,x+8,f),b=Mathf.Lerp(v-24,y-24,f);
 y-=23;
 for(int j=0;j<48;j++){
 float t=j*.131f+clock*3;
 float r=5+33*(1-p);
 O(x+r*Mathf.Cos(t),y+r*Mathf.Sin(t),1,1,j%3==0?white:c);}
 switch(n){
 case 8:for(int j=-2;j<=2;j++){
 float xx=x+(1-f)*(100+j*41),yy=y-(1-f)*(118+j*14);
 L(xx,yy,xx+21,yy-25,2,c);O(xx,yy,5,5,white);}break;
 case 9:for(int j=-1;j<=1;j+=2)for(int k=0;k<12;k++){
 float xx=x+j*(1-f)*72;
 L(xx+6*Mathf.Sin(k*17+clock*43),y-98+k*11,xx+6*Mathf.Sin((k+1)*17+clock*43),y-87+k*11,1,c);}break;
 case 10:for(int j=-2;j<=2;j++)for(int k=-6;k<=6;k++)L(x+j*14+k,y+23,x+j*14,y+23-(53-10*Mathf.Abs(j))*f,0,k==0?white:k<0?c:"4161AB");break;
 case 11:for(int j=0;j<100;j++){
 float t=clock*6+j*.2f,r=(1-f)*j*.6f;
 O(x+r*Mathf.Cos(t),y+r*Mathf.Sin(t),2,1,c);}
 O(x,y,13*f,13*f,"1C0931");break;
 case 12:for(int j=0;j<48;j++){
 float t=j*.131f+clock*11;
 L(a+12*Mathf.Cos(t),b+12*Mathf.Sin(t),a+24*Mathf.Cos(t+.22f),b+24*Mathf.Sin(t+.22f),1,j%4==0?white:c);}break;
 case 13:for(int j=0;j<42;j++){
 float t=j*.105f;
 O(a+17*Mathf.Cos(t),b-23*Mathf.Sin(t),7,5,j%5==0?white:c);}break;
 case 14:L(u,v-34,a,b,4,"AD268D");L(u,v-34,a,b,2,c);L(u,v-34,a,b,0,white);StarPixel(a,b,14);break;
 }
 }
}
