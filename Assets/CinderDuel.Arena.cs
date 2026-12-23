using UnityEngine;
public partial class CinderDuel {
 // The player chooses the link on contact. Show both available beats in advance.
 bool MagicBeat(Link link)=>Elemental(link)||link==Link.Storm;
 float Beat(bool magic)=>Opening?span:span+(magic?.055f:-.035f)*Tempo;
 float BeatWindow=>AttackSpeed*(Window+(previousLink==Link.Rift?.085f:previousLink==Link.Frost?.06f:0))*(1-.48f*Ramp)+(relayGrace?.065f*AttackSpeed:0);
 bool OnBeat(Link link,float at)=>Mathf.Abs(at-Beat(MagicBeat(link)))<=BeatWindow;
 void TargetRings(float x,float y){
 if(relayActive||Transit||assisting||stringActive||salvo||grabbing||phase!=Phase.Chain||queued||AutoRush||extra!=0||cinema)return;
 fine=true;
 float cx=x*2,cy=y*2-(49+Rank*1.6f)*Z(0);
 void Ring(float radius,string color,int width,bool dash){
 for(int i=0;i<72;i++){
 if(dash&&i%6>=4)continue;
 float a=i*.08726646f,b=a+.08726646f;
 L(cx+radius*Mathf.Cos(a),cy+radius*Mathf.Sin(a),cx+radius*Mathf.Cos(b),cy+radius*Mathf.Sin(b),width,color);
 }}
 Ring(20,"20152F",2,false);Ring(20,white,0,true);
 void Cue(bool magic){
 float beat=Beat(magic),left=beat-t;
 if(left< -BeatWindow)return;
 float p=Mathf.Clamp01(left/beat);
 float radius=20+Mathf.Max(-13,left*108/beat)+(magic?12*p:0);
 bool live=Mathf.Abs(left)<=BeatWindow;
 string tint=magic?"57F5FF":"FFCC4A";
 Ring(radius,dark,live?3:2,magic);
 Ring(radius,tint,live?2:1,magic);
 if(live)Ring(radius,white,0,magic);
 }
 bool physical=Opening;
 if(!Opening)foreach(Link link in kit)if(Available(link)&&!MagicBeat(link))physical=true;
 if(!Opening&&Available(rune))Cue(true);
 if(physical)Cue(false);fine=false;
 }
 float fissureAge=5,fissureX;
 void ResetArena(){fissureAge=5;}
 void Fragments(float x,float y,float age,bool floorHit,int seed){
 if(age>=.86f)return;
 float z=Z(0);
 int total=floorHit?46:68;
 for(int j=0;j<total;j++){
 float a=j*2.39996f+seed;
 float origin=0;
 float vx=floorHit?Mathf.Cos(a)*(55+j%9*22):42+Mathf.Cos(a)*145+j%7*19;
 float vy=(floorHit?132:52)+(j*47%180);
 float dy=origin-vy*age+410*age*age;
 if(dy>4)continue;
 float xx=x+z*(vx*age+Mathf.Sin(a)*19),yy=y+dy*z;
 float r=(2+j%5)*z*(1-Ease(.45f,.86f,age));
 float spin=a+age*(j%2==0?12:-15);
 float dx=r*Mathf.Cos(spin),h=r*Mathf.Sin(spin);
 L(xx-dx,yy-h,xx+dx,yy+h,(int)(r*.52f),"1B142C");
 L(xx-dx,yy-h-1,xx+dx,yy+h-1,(int)(r*.32f),j%4==0?"A87A72":"534563");
 L(xx-dx,yy-h-2,xx,yy-2,0,j%3==0?"FFC572":"BA9CB0");
 }
 }
 void Destruction(){
 float ground=Y(174);
 if(fissureAge>=.86f)return;
 float x=X(fissureX-worldX),q=Ease(0,.17f,fissureAge)*(1-Ease(.32f,.8f,fissureAge));
 O(x,ground,63*q,10*q,"FF7040");O(x,ground,60*q,9*q,"0B071B");
 for(int j=0;j<12;j++){
 float a=j*.523599f,xx=x,yy=ground;
 for(int n=1;n<=6;n++){
 float nx=x+Mathf.Cos(a)*n*19*q,ny=ground+(Mathf.Sin(a)*n*5+Mathf.Sin(j*7+n*4)*4)*q;
 L(xx,yy,nx,ny,1,"201630");L(xx,yy,nx,ny,0,n<4?"FFB357":"F95A43");xx=nx;yy=ny;}}
 Fragments(x,ground,fissureAge,true,0);
 }
}
