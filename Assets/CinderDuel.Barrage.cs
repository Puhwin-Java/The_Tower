using UnityEngine;
public partial class CinderDuel {
 const int CastCost=8;
 bool salvo;
 int pulse,spellPower,turnDamage;
 float castAge;
 readonly float[] marks={.14f,.315f,.475f,.62f,.885f};
 readonly int[] values=new int[6];
 readonly float[] born=new float[6],hitX=new float[6],hitY=new float[6];
 int numberIndex;
 string SpellTitle=>choice==Link.Storm?"LIGHTNING":ElementName(choice);
 string SpellColor=>choice==Link.Lava?"FF783E":choice==Link.Cloud?"B89CFF":choice==Link.Whirlpool?"4CFFD5":choice==Link.Frost?"A6EAFF":"62B2FF";
 void ResumeHits(bool automatic,bool last,bool opener){
 if(opener&&gateArt&&!gateCrossed){StartGate(last);return;}
 if(!automatic){CelestialHit(opener);if(boss<=0)return;}
 if(!automatic&&HasMode(SupportBit)&&step>0&&step%4==0){
 assisting=true;assistOpen=opener;assistLast=last;assistCount=0;assistClock=0;return;}
 ContinueAfterAid(automatic,last,opener);
 }
 void ContinueAfterAid(bool automatic,bool last,bool opener){
 if(automatic&&step==rushHits){instinct=false;handoff=true;step=0;praiseAge=10;damageRate=100;Enter(Phase.Chain,.88f);return;}
 if(!automatic&&!last&&HasMode(RageBit)){remaining=Mathf.Min(4,1+step/5);NextRage();return;}
 if(last)FinishChain((instinct?"Killer Instinct":ArtName)+"   /   "+MaxChain+"-hit finish!");
 else {Enter(Phase.Chain,(previousLink==Link.Frost||previousLink==Link.Ice?.82f:Elemental(previousLink)?.66f:previousLink==Link.Spin?.63f:previousLink==Link.Rift?.71f:previousLink==Link.Uppercut||opener&&launched?.74f:previousLink==Link.Dive?.64f:previousLink==Link.Storm?.65f:.53f)*(Team?.93f:1)*Tempo);if(AutoRush)QueueRush();}return;}
 void StartSalvo(int power){
 charge-=CastCost;salvo=true;castAge=0;pulse=0;spellPower=power;
 praiseAge=10;flash=fx=0;Tone(8);
 }
 void SalvoTick(float dt){
 castAge+=dt/Pace;
 if(Martial(choice)){MartialTick();return;}
 if(Shot(choice)){ShotTick();return;}
 if(castAge<marks[pulse])return;
 pulse++;
 bool finish=pulse==5;
 fx=.23f;freeze=finish?.085f:.026f;
 Smack(finish);Tone(9+pulse);
 if(finish){Strike(step==MaxChain);SuperContact();praiseAge=0;}
 Hurt(finish?spellPower:Mathf.Max(1,Mathf.RoundToInt(spellPower*.34f)),SpellTitle+"  "+pulse+"/5");
 if(boss==0||finish)salvo=false;
 if(boss>0&&finish)ResumeHits(false,step==MaxChain,false);
 }
 void SalvoUI(){
 float f=Ease(0,.1f,castAge);
 Stripe(0,119,960,7*f,dark,.88f);
 Stripe(0,375,960,11*f,dark,.92f);
 Txt(SpellTitle,0,432,960,23,SpellColor);
 for(int i=0;i<5;i++){
 int x=340+57*i;
 Box(x,472,51,5,i<pulse?SpellColor:"544663");
 if(i==pulse)Box(x,470,51,2,white);}
 }
 void SalvoArt(float x,float y){
 int i=pulse;
 float q=Ease(i==0?0:marks[i-1],marks[i],castAge);
 float a=i*2.4f,cy=y-24;
 string c=SpellColor;
 float sx=x+Mathf.Cos(a)*85,sy=cy+Mathf.Sin(a)*61;
 if(choice==Link.Cloud||choice==Link.Storm){
 if(choice==Link.Cloud){sx=x+(i-2)*28;sy=cy-96;}
 else {sx=x-(i%2==0?115:-108);sy=cy-43+i*11;}
 float ox=sx,oy=sy;
 for(int j=1;j<=15;j++){
 float k=j/15f*q;
 float px=Mathf.Lerp(sx,x,k)+Mathf.Sin(j*48+i*9)*9*(1-k);
 float py=Mathf.Lerp(sy,cy,k)+Mathf.Cos(j*22+i)*8*(1-k);
 L(ox,oy,px,py,i==4?3:2,"4B36AB");L(ox,oy,px,py,1,c);L(ox,oy,px,py,0,white);
 if(j%4==0)L(px,py,px+Mathf.Sin(j)*18,py-12,0,c);
 ox=px;oy=py;}
 }else if(choice==Link.Lava){
 for(int j=-8;j<=8;j++){
 float xx=x+(i-2)*9+j,py=y+25-(93-Mathf.Abs(j)*6)*q;
 L(xx,y+32,xx-(i-2)*12,py,1,Mathf.Abs(j)<3?"FFF69C":Mathf.Abs(j)<6?"FF8924":"CB203D");}
 }else if(choice==Link.Whirlpool){
 for(int j=0;j<68;j++){
 float angle=castAge*18+j*.13f;
 float r=(1-q)*52+j*.54f;
 O(x+Mathf.Cos(angle)*r,cy+Mathf.Sin(angle)*r*.46f+j*.62f-21,3,2,j%5==0?white:j%3==0?c:"2889DB");}
 }else{
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 float px=x+dx*(1-q)*115,py=cy+dy*(1-q)*83;
 for(int j=-6;j<=6;j++){
 L(px,py,px+dx*41-dy*j,py+dy*41+dx*j,0,j<0?white:c);
 L(px+dx*41-dy*j,py+dy*41+dx*j,px+dx*62,py+dy*62,0,j<0?c:"4F85ED");}}
 if(i>0)for(int n=0;n<20;n++){
 float theta=n*2.4f+a,r=(castAge-marks[i-1])*295;
 L(x+Mathf.Cos(theta)*r,cy+Mathf.Sin(theta)*r,x+Mathf.Cos(theta)*(r+9),cy+Mathf.Sin(theta)*(r+9),0,n%2==0?white:c);}
 }
 void TrackDamage(int amount){
 int k=numberIndex++%values.Length;
 turnDamage+=amount;values[k]=amount;born[k]=clock;
 hitX[k]=Mathf.Clamp(labelX+((k%3)-1)*47,85,880);
 hitY[k]=Mathf.Clamp(labelY+18,178,355);
 }
 void ImpactText(string s,float x,float y,int size,string tint){
 Txt(s,x-101,y+3,202,size,"140921");
 Txt(s,x-99,y-2,202,size,"140921");
 Txt(s,x-100,y+2,202,size+1,tint);
 Txt(s,x-100,y,202,size,white);
 }
 void DamageUI(){
 if(turnDamage<=0)return;
 if(powerText!=""&&clock-powerAt<.52f)ImpactText(powerText,88,231,16,gold);
 int rank=turnDamage>=500?4:turnDamage>=250?3:turnDamage>=125?2:turnDamage>=50?1:0;
 string tint=rank==4?"FF4BD1":rank==3?"FF4E39":rank==2?"FFAC2D":rank==1?"65EFFF":"F7D998";
 float pop=1-Ease(0,.22f,clock-born[(numberIndex-1)%values.Length]);
 Stripe(12,123,146,48,dark,.8f);
 for(int j=0;j<rank*6;j++){
 float f=Mathf.Repeat(clock*(.8f+rank*.18f)+j*.618f,1);
 float x=18+Mathf.Repeat(j*49+Mathf.Sin(j+clock*6)*5,137);
 Stripe(x,170-46*f,2,3+rank,tint,(1-f)*.9f);}
 Box(12,123,2,48,tint);
 Txt("Damage",15,120,141,12,tint);
 ImpactText(turnDamage.ToString(),87+rank*pop*Mathf.Sin(clock*87),136,21+rank+(int)(pop*4),tint);
 for(int k=0;k<values.Length;k++){
 float age=clock-born[k];if(values[k]<=0||age>.58f)continue;
 float lift=Ease(0,.58f,age),punch=1-Ease(.02f,.17f,age);
 float x=hitX[k]+(k%2==0?-17:17)*lift,y=hitY[k]-lift*48;
 if(Enabled(18)){x+=Mathf.Sin(k*23)*lift*49;y-=30*Mathf.Sin(lift*3.14f);}
 int size=22+rank*2+(int)(punch*12)-(int)(Ease(.46f,.58f,age)*14);
 ImpactText("-"+values[k],x,y,size,tint);}
 if(flash>0&&!cinema)Txt(effect,labelX-150,labelY-16,300,15,tint);
 }
}