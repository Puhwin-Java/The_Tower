using UnityEngine;
public partial class CinderDuel {
 enum AttackSchool {Physical,Lightning,Fire,Cosmic,None}
 readonly string[] huesClass={"FFCE73","6FEAFF","FF825C","DE97FF","FFFFFF"};
 readonly AttackSchool[] artType={AttackSchool.Lightning,AttackSchool.Fire,AttackSchool.Fire,AttackSchool.Physical,AttackSchool.Fire,AttackSchool.Cosmic,AttackSchool.Physical,AttackSchool.Lightning,AttackSchool.Fire,AttackSchool.Cosmic};
 readonly AttackSchool[] skillType={AttackSchool.Lightning,AttackSchool.Cosmic,AttackSchool.Physical,AttackSchool.Physical,AttackSchool.Fire,AttackSchool.Fire,AttackSchool.Lightning,AttackSchool.Lightning,AttackSchool.Cosmic,AttackSchool.Cosmic};
 readonly int[] flairType={0,1,2,3,0,2,0,0,1,3,1,2};
 AttackSchool ClassOf(Link l){
 switch(l){
 case Link.Storm:case Link.Cloud:case Link.Whirlpool:case Link.Frost:return AttackSchool.Lightning;
 case Link.Fireball:case Link.Sun:case Link.Meteor:case Link.Lava:return AttackSchool.Fire;
 case Link.GravityWell:case Link.Galaxy:return AttackSchool.Cosmic;
 case Link.Arc:case Link.Tide:case Link.Ice:return AttackSchool.Lightning;
 case Link.Slash:case Link.Rift:return AttackSchool.Cosmic;
 default:return AttackSchool.Physical;}
 }
 AttackSchool SourceType(int id)=>id==26?AttackSchool.Physical:id<6?ClassOf(sources[id]):id<16?artType[id-6]:skillType[id-16];
 string Shade(AttackSchool c)=>huesClass[(int)c];
 AttackSchool priorSchool=AttackSchool.None;
 int sigils,orbitLevel;
 string classReport="";
 float orbitStart=-10;
 int Marks=>(sigils&1)+((sigils>>1)&1)+((sigils>>2)&1);
 void ClearSchools(){priorSchool=AttackSchool.None;sigils=orbitLevel=0;classReport="";orbitStart=-10;}
 void ApplySchool(AttackSchool next,ref int power){
 int gain=0,boost=0;
 if(priorSchool!=next){
 if(priorSchool==AttackSchool.Physical)boost=15;
 if(priorSchool==AttackSchool.Fire)boost=25;
 if(priorSchool==AttackSchool.Lightning)gain=2;
 }
 if(next==AttackSchool.Cosmic){
 orbitLevel=Marks;orbitStart=clock;
 boost+=12*orbitLevel;gain+=orbitLevel;sigils=0;
 }else sigils|=1<<(int)next;
 gain=Mathf.Min(gain,Mathf.Max(0,ChargeLimit-charge));charge+=gain;
 power+=Mathf.RoundToInt(power*boost*.01f);
 classReport=next.ToString()+(boost>0?"  +"+boost+"%":"")+(gain>0?"  +"+gain+" KI":"");
 priorSchool=next;
 }
 void SchoolGuide(){
 Txt("ATTACK CLASSES",60,35,840,25,gold);
 Txt("Switch classes to trigger a bonus. Each distinct non-Cosmic class stores one star per chain.",38,74,884,16);
 string[] trait={"Impact   /   Next different class gains 15% power","Conduction   /   Switch class to gain 2 KI","Ignition   /   Next different class gains 25% power","Collapse   /   Spend all stars for +12% power and +1 KI each"};
 for(int i=0;i<4;i++){
 int y=110+i*77;AttackSchool c=(AttackSchool)i;string color=Shade(c);
 Panel(57,y,846,71,color);Txt(c.ToString().ToUpperInvariant(),60,y+18,160,18,color);
 Txt(trait[i],220,y+5,670,16,color);
 string list="";
 for(int n=1;n<linkNames.Length;n++)if(ClassOf((Link)n)==c)list+=(list==""?"":"   /   ")+linkNames[n];
 Txt(list,220,y+34,670,15,white);
 }
 Txt("Only timed moves build stars. Grab and random follow-ups leave your bonuses intact.",30,418,900,15);
 Card(340,458,280,37,"Back to combo slots",gold,()=>page=Page.Loadout);
 }
 void StarPixel(float x,float y,float r){
 O(x,y,r*.49f,r*.49f,"A033FC");
 L(x-r,y,x+r,y,0,"FF99FA");L(x,y-r,x,y+r,0,"FFCCFF");O(x,y,r*.23f,r*.23f,"FFFFFF");
 }
 void OrbitFX(float x,float y){
 float f=(clock-orbitStart)/.48f;
 if(f<0||f>=1)return;
 y-=28;
 float fade=1-Ease(.66f,1,f),r=(27+orbitLevel*5)*fade;
 float cx=x+22,cy=y-16;
 for(int i=0;i<3;i++){
 float p=Mathf.Clamp01(f*3-i*.24f);
 if(p>=1)continue;
 float mx=x+(1-p)*76+i*10,my=y-(1-p)*82;
 L(mx,my,mx+21,my-23,2,"5927C5");L(mx,my,mx+15,my-17,1,"F66BDF");
 L(mx,my,mx+10,my-11,0,white);O(mx,my,3,3,gold);O(mx,my,2,2,white);
 }
 for(int arm=0;arm<3;arm++)for(int n=0;n<48;n++){
 float t=n/48f,a=arm*2.0944f+f*8-t*3.6f,d=r*(.2f+t);
 float dx=Mathf.Cos(a)*d,dy=Mathf.Sin(a)*d*.54f-dx*.39f;
 O(cx+dx,cy+dy,(1-t)*4*fade,(1-t)*4*fade,"5125AF");
 O(cx+dx,cy+dy,(1-t)*2*fade,(1-t)*2*fade,n%5==0?"FFD6FF":"BC64FF");
 }
 O(cx,cy,r*.41f,r*.41f,"A553FF");O(cx,cy,r*.34f,r*.34f,"FFCEFF");O(cx,cy,r*.28f,r*.28f,"0B062B");
 for(int n=0;n<72;n++){
 float a=n*.0872665f,dx=r*Mathf.Cos(a)*.72f,dy=r*Mathf.Sin(a)*.16f-dx*.36f;
 if(n>=36&&Mathf.Abs(dx)<r*.39f)continue;
 O(cx+dx,cy+dy,1.5f*fade,1.5f*fade,"FF729B");O(cx+dx,cy+dy,.7f,.7f,white);
 if(n%18==0)StarPixel(cx+dx,cy+dy,5*fade);
 }
 }
}
