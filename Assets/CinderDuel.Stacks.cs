using UnityEngine;
public partial class CinderDuel {
 const int RageBit=1,RecoveryBit=2,SupportBit=4,LightningBit=8,GalaxyBit=16;
 bool HasMode(int bit)=>(mode&bit)!=0;
 static readonly int[] modeBits={RageBit,RecoveryBit,SupportBit,LightningBit,GalaxyBit};
 static readonly int[] modePrices={40,40,25,30,35};
 static readonly string[] modeNames={"Rage","Comeback","Flurry","Lightning","Galaxy"};
 static readonly string[] modeHues={"FF795C","77FBFF",gold,"62BDFF","D394FF"};
 static readonly string[] modeTips={
 "Fast bonus hits between links. Longer chains add more hits.",
 "Recover one missed input with a rising kick.",
 "The Cleric joins every fourth link for six rapid strikes.",
 "Change moves to charge. Three charges call a bolt and restore 4 KI.",
 "Fall slower. Bank up to 5 stars in the air for a stronger slam."};
 bool modeDrawer;
 int ModeCount{get{int count=0;foreach(int b in modeBits)if(HasMode(b))count++;return count;}}
 int ModeSpent=>mode==0?0:ModeCount==1?modePrices[System.Array.IndexOf(modeBits,mode)]:ModeCount==2?55:60;
 int AddCost(int bit)=>mode==0?modePrices[System.Array.IndexOf(modeBits,bit)]:ModeSpent==55?5:55-ModeSpent;
 bool ModeAvailable(int bit){
 if(HasMode(bit)||ModeCount>=3||charge<AddCost(bit)||phase!=Phase.Pick||page!=Page.Battle)return false;
 if(bit==LightningBit||bit==GalaxyBit)return true;
 if(bit==SupportBit)return !radiant||Both;
 return bit==RageBit?hp>0:radiant||miraHP>0;
 }
 void AddMode(int bit){
 if(!ModeAvailable(bit))return;
 if(bit==SupportBit&&radiant&&miraActive){
 miraActive=false;UseProfile(0);drag=expanded=false;recent=-1;}
 charge-=AddCost(bit);mode|=bit;Tone(14);
 }
 int PrimaryMode=>miraActive?(radiant?SupportBit:RecoveryBit):RageBit;
 void ModeUI(){
 if(phase==Phase.Pick){
 int b=PrimaryMode,i=System.Array.IndexOf(modeBits,b);
 bool can=ModeAvailable(b);
 string price=HasMode(b)?" ON":ModeCount>=3?"":" "+AddCost(b)+" KI";
 if(HudTap(356,154,KeyName(22)+" "+modeNames[i]+price,can||HasMode(b)?modeHues[i]:"B2A5BE",can))AddMode(b);
 if(HudTap(514,234,modeDrawer?"Close modes":"Modes   "+ModeCount+"/3    +",orchid)){
 modeDrawer=!modeDrawer;expanded=false;}
 return;
 }
 int x=356;
 for(int i=0;i<modeBits.Length;i++)if(HasMode(modeBits[i])){
 string suffix=i==3?" "+boltLinks+"/3":i==4?" "+starBank+"/5":"";
 HudTap(x,128,modeNames[i]+suffix,modeHues[i],false);x+=132;}
 }
 void ModePicker(){
 Panel(104,105,752,286,"936AB7");
 Txt("Choose up to three modes    /    "+charge+" KI",111,114,736,18,gold);
 for(int i=0;i<modeBits.Length;i++){
 int b=modeBits[i],y=148+i*46;
 bool active=HasMode(b),can=ModeAvailable(b);
 string c=modeHues[i];
 string state=active?"Active":ModeCount>=3?"Full":AddCost(b)+" KI";
 if(Button(new Rect(120,y,196,39),modeNames[i]+"   "+state,can||active?c:"948DA3")&&can)AddMode(b);
 Box(325,y+4,3,31,c);
 Txt(modeTips[i],332,y+6,505,14,white);
 }
 }
 void ActivateMode(){AddMode(PrimaryMode);}
 readonly int[] repeatsInChain=new int[(int)Link.Rush+1];
 readonly string[] superTitles={"","Skybreaker","Meteor Crash","Comet Jab","Eclipse Cut","Thundergod","Ultra Kick","Void Break","Stormfall","Eruption","Great Surge","Glacier","Titan Throw","Reverse Comet","Inferno Core","Extinction Rain","Spiral Nova","Sky Circuit","Glacial Storm","Solar Eclipse","Singularity","Leviathan","Wyrm Burial","Phantom Cut","Guillotine","Zenith Knee","Thunder Knuckles","Orbit Break","Midnight Legion","Seismic Ruin","Core Piercer","Dragon Stampede"};
 Link chargedMove,burstMove;
 int blastDir;
 float blastAt=-10;
 bool fourth;
 void ResetSupers(){
 System.Array.Clear(repeatsInChain,0,repeatsInChain.Length);
 chargedMove=burstMove=Link.None;fourth=false;blastAt=-10;
 }
 void CountMove(Link link){
 chargedMove=link;
 fourth=link!=Link.None&&++repeatsInChain[(int)link]%4==0;
 }
 void MoveTicks(Link l,int x){
 int count=repeatsInChain[(int)l]%4;
 for(int i=0;i<4;i++)Box(x+8+i*30,487,26,3,i<count?(count==3?"FFB538":"A8F4FF"):"53445F");
 }
 int LastPose(int normal){
 if(!fourth||stringIndex!=strikes.Length-1)return normal;
 switch(chargedMove){
 case Link.Back:case Link.Jab:return 5;
 case Link.Dive:return 10;
 case Link.Spin:return 11;
 case Link.Uppercut:return 6;
 case Link.Slash:return 13;
 case Link.Rift:return 0;
 default:return normal;}
 }
 void SuperContact(){
 if(!fourth)return;
 if(step>=8 && boss>0)CueImpact(jobColors[Actor]);
 fourth=false;burstMove=chargedMove;blastAt=clock;blastDir=impactDir==0?1:impactDir;
 float lift=0,speed=0;
 switch(burstMove){
 case Link.Jab:
 blastDir=worldX< -2230?1:worldX>EastLimit-650?-1:(flairRandom.Next(2)==0?-1:1);
 speed=4200;lift=95;break;
 case Link.Back:blastDir=-1;speed=4500;lift=122;break;
 case Link.Spin:blastDir=-1;speed=3650;lift=370;break;
 case Link.Dive:blastDir=1;speed=2550;if(heightBoss>1){rise=-Mathf.Max(2300,heightBoss*5);breaking=launched=true;}break;
 case Link.Uppercut:lift=1240;speed=900;break;
 case Link.Slash:lift=330;speed=2850;break;
 case Link.Rift:lift=520;speed=1800;break;
 case Link.Grab:blastDir=1;lift=220;speed=2700;break;
 case Link.Storm:lift=145;speed=1800;break;
 case Link.Cloud:lift=380;speed=1350;break;
 case Link.Lava:lift=875;speed=1100;break;
 case Link.Whirlpool:lift=510;speed=490;break;
 case Link.Frost:lift=205;speed=2900;break;
 }
 if(Martial(burstMove)){speed=Mathf.Max(640,Mathf.Abs(driftSpeed)*1.65f);if(rise>0)rise*=1.28f;}
 if(Shot(burstMove)){
 int id=ShotId(burstMove);blastDir=shotSpeeds[id]<0?-1:1;speed=Mathf.Abs(shotSpeeds[id])*2+480;
 lift=shotRise[id]*2+65;
 if(id==1){lift=0;if(heightBoss>0){rise=-2100;breaking=launched=true;}else BreakFloor();}
 if(id==0)burn=5;
 if(id==3)charge=Mathf.Min(ChargeLimit,charge+4);
 if(id==7)Mend(10);}
 if(lift>0){
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,lift));
 breaking=false;launched=rise>0||heightBoss>0;flightTime=0;}
 driftSpeed=speed*blastDir;impactDir=blastDir;
 pushSpeed=-blastDir*155;freeze=Mathf.Max(freeze,.083f);Smack(true);Tone(15);
 }
 void SuperFx(float u,float v){
 float q=(clock-blastAt)/.46f;if(q<0||q>=1||burstMove==Link.None)return;
 string c=Shade(ClassOf(burstMove));
 bool vertical=burstMove==Link.Uppercut||burstMove==Link.Dive||burstMove==Link.Lava;
 float angle=vertical?(burstMove==Link.Dive?1.57f:-1.57f):blastDir<0?Mathf.PI:0;
 float dx=Mathf.Cos(angle),dy=Mathf.Sin(angle);
 v-=24;
 for(int i=0;i<19;i++){
 float gap=(i-9)*2.8f,r=(17+i*17%59)*(1-q);
 float x=u-gap*dy-dx*10,y=v+gap*dx-dy*10;
 L(x,y,x-r*dx,y-r*dy,0,i%4==0?white:c);}
 for(int i=0;i<76;i++){
 float a=i*.08267f+q*4,r=12+q*57;
 float h=Mathf.Sin(a)*r,w=Mathf.Cos(a)*r*.55f-q*18;
 float x=u+h*dy+w*dx,y=v-h*dx+w*dy;
 O(x,y,2.5f*(1-q),2.5f*(1-q),i%4==0?white:c);
 if(i%9==0)StarPixel(x,y,6*(1-q));}
 }
 void SuperLabel(){
 float age=clock-blastAt;
 if(age<0||age>.68f||burstMove==Link.None)return;
 float pop=1-Ease(0,.19f,age);
 ImpactText(superTitles[(int)burstMove],805,191-12*pop,21+(int)(pop*6),gold);
 }
}
