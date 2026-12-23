using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 int executionHero,executionType;
 bool hushNow=>Enabled(18)&&page==Page.Battle&&!cinema&&phase==Phase.Chain&&queued&&!salvo&&!stringActive&&freeze<=0&&contactTime>t&&contactTime-t<.054f&&(fourth||step>=9||choice==Link.Dive||choice==Link.Uppercut);
 void StyleSound(){
 bool quiet=hushNow;
 if(quiet==hushed)return;
 if(quiet)arrival=sound.volume;
 sound.volume=quiet?.09f:arrival;hushed=quiet;
 }
 void SetExecution(string label){
 executionHero=label=="RIPOSTE"?Actor:markHero;
 executionType=label=="RIPOSTE"?0:styleLast==Link.Drill||styleLast==Link.Dive||label=="METEOR KICK"?1:Shot(styleLast)||MagicBeat(styleLast)?2:3;
 }
 string ExecutionName=>executionType==0?"MIRROR REQUIEM":executionType==1?"CORE COLLAPSE":executionType==2?"STARFALL":executionHero==0?"THUNDER GOD":executionHero==1?"SHADOW EMPRESS":"SERAPH";
 void ExecuteScene(){
 float q=Ease(.22f,.74f,film),det=Ease(.7f,1.16f,film);
 int h=executionHero;string c=jobColors[h];
 float u=288,v=170;
 if(executionType==1)v-=98*(1-q);
 if(executionType==2)u+=Mathf.Sin(35*film)*5;
 if(det<.63f)PaintFoe(Active,u,v,1.08f*(1-det),0,.74f,false);
 float x=executionType==0?244:executionType==1?u-21:Mathf.Lerp(154,345,q);
 float y=executionType==1?v-38:170;
 if(h==0&&executionType==3)for(int i=0;i<4;i++)Spectral(x-23*i,y,0,1);
 if(h==1)for(int i=0;i<6;i++)Spectral(u+Mathf.Cos(i*1.047f+q)*62,v+Mathf.Sin(i*1.047f+q)*48,1,i<2||i==5?-1:1);
 if(h==2)for(int j=-1;j<=1;j+=2)for(int i=0;i<13;i++)
 L(x,y-32,x+j*(80-i*3),y-105+i*8,2,i%2==0?gold:white);
 if(executionType==0)RingArt(x+18,y-30,42,q,film*8,gold);
 if(executionType==2)for(int i=0;i<6;i++)RingArt(u,v-24,55-i*6,.51f,q*5+i,orchid);
 if(q<.94f)PoseStrike(h,executionType==1?Motion.Kick:h==2?Motion.Cast:Motion.Cut,Ease(.08f,.61f,q),x,y,1.02f,1,false);
 else ShowHero(h,Motion.Idle,0,x,y,1.02f,x>u?1:-1);
 if(film>.68f){
 if(h==0)BoltArt(u+34,0,u,v,blue,2);
 if(h==2)L(u,0,u,v,5,gold);
 NovaArt(u,v-23,det,c,Active%6);
 for(int i=0;i<31;i++){
 float a=i*2.4f,d=det*(50+i%8*12);
 float dx=u+Mathf.Cos(a)*d,dy=v-24+Mathf.Sin(a)*d;
 switch(Active%4){
 case 0:L(dx,dy,dx+10,dy-17,1,tint[Active]);break;
 case 1:O(dx,dy-d,3,4,gold);break;
 case 2:O(dx,dy+det*47,4,3,"684675");break;
 default:L(dx,v-25,dx,dy,0,orchid);break;}
 }}
 }
 void IsolateColor(){
 bool mono=Enabled(19)&&markHero==1&&phase==Phase.Chain&&(step>=12||formHits[1]>0);
 if(!mono&&(!Enabled(18)||impactLevel==0||Time.unscaledTime-impactStart>.075f))return;
 for(int i=0;i<pixels.Length;i++){
 Color32 p=pixels[i];
 if(p.a==0||p.b>155&&p.b>p.g+18||!mono&&(p.r>224&&p.g<193||p.g>183&&p.b>203))continue;
 byte g=(byte)((p.r*3+p.g*5+p.b*2)/10);
 pixels[i]=new Color32(g,g,g,p.a);}
 }
}
