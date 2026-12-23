using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 readonly string[] styleRules={"Pursuit","Element fusion","Style ranks","Boss instincts","Cinematic camera","Impact & execution","Awakened heroes","Beam clashes"};
 readonly string[] styleHints={"Drag • wall bounce • blitz • dimension break","Mix two elements on consecutive hits","Variety and perfect defense earn gold and trails","Adaptation • catches • desperate attacks","Team portraits • camera tilt • projectile tracking","Impact freeze • color isolation • boss deaths","Thunder God • Shadow Empress • Seraph","Parry a final projectile, then match two beats"};
 readonly string[] styleRanks={"D","C","B","A","S","SS","SSS","TRANSCENDENT"};
 readonly string[] gradeColors={"C4B9D1",mint,blue,orchid,coral,gold,"FF77BF","FCF3BE"};
 readonly string[] combinations={"","Plasma Storm","Steam Burst","Thunder Sea","Supernova","Void Thunder","Shatter","Black Tide"};
 readonly string[] mixColor={white,"FC6AFF","F3EEDE","42E3FF","FF964F","AE78FF","AAEFFF","633DEC"};
 bool fusionGuide;
 readonly string[] mixPair={"","Fire + Lightning","Fire + Ice","Water + Lightning","Cosmic + Fire","Cosmic + Lightning","Ice + Physical","Cosmic + Water"};
 readonly string[] mixBenefit={"","Burn for 3 turns","Heal 5 HP","Gain 3 KI","Burn for 4 turns","Blink and gain 2 KI","Break one armor plate","Heal 8 HP"};
 void FusionGuide(){
 Txt("Element fusion",60,121,838,22,gold);
 Txt("Land two moves in either order during one chain. Equipped attacks keep their slot keys.",60,155,838,14,white);
 for(int i=1;i<8;i++){
 int y=148+i*33;
 Stripe(61,y,837,30,i%2==0?"282343":"352549",.94f);
 Box(61,y,4,30,mixColor[i]);
 Txt(mixPair[i],70,y+3,249,15,white);
 Txt(combinations[i],318,y+3,274,16,i==7?"B998FF":mixColor[i]);
 Txt(mixBenefit[i],593,y+3,289,14,white);
 }
 Txt("Ice includes Frost. Water includes Whirlpool and Tide. Shatter requires Armor breaks.",60,415,839,14,mint);
 Card(60,444,390,35,"Back to style",gold,()=>fusionGuide=false);
 Card(467,444,430,35,Enabled(14)?"Fusion   /   On":"Fusion   /   Off",Enabled(14)?mint:white,()=>{vault.rules^=1<<14;StoreHall();});
 }
 void StyleMenu(){
 if(fusionGuide){FusionGuide();return;}
 for(int i=0;i<8;i++){
 int n=i+13,x=56+i%2*426,y=122+i/2*61;
 bool on=Enabled(n);
 Card(x,y,417,53,"",on?mint:"766C90",()=>{vault.rules^=1<<n;StoreHall();});
 Txt(on?"ON":"OFF",x+5,y+12,63,16,on?mint:"AA9EB6");
 Txt(styleRules[i],x+68,y+3,339,16,on?gold:white);
 Txt(styleHints[i],x+65,y+26,341,12,"C6BEDE");
 }
 Card(56,375,413,40,"Enable style + hero forms + secrets",gold,()=>{vault.rules|=((255<<13)|1|32|64|512|2048);StoreHall();});
 Card(483,375,415,40,"Trail   /   "+(vault.trim==0?"Default":vault.trim==1?"Solar":"Astral"),orchid,()=>{vault.trim=(vault.trim+1)%(vault.styleRecord>=7?3:vault.styleRecord>=5?2:1);StoreHall();});
 Txt("Best   "+styleRanks[vault.styleRecord]+"      /      SS unlocks Solar      /      Transcendent unlocks Astral",50,428,858,16,gold);
 Txt("Equip techniques under Strikes and Throws.",56,458,517,14,white);
 Card(583,451,315,33,"Fusion recipes   /   7",mint,()=>fusionGuide=true);
 }
 int grade,variety,transitions,perfectRun,stylePoints,styleGold,mix,mostUsed,markHero;
 uint usedMoves;
 readonly int[] habits=new int[32];
 float mixAt,breakAt,catchAt,blitzAt,pursueAt,bounceAt,heroAt,scarTime,beamClock;
 int beamBeat;
 bool desperate,wallPending;
 Link styleLast;
 void ResetStyle(){
 grade=variety=transitions=perfectRun=stylePoints=styleGold=mix=mostUsed=beamBeat=0;
 usedMoves=0;desperate=wallPending=false;styleLast=Link.None;
 mixAt=breakAt=catchAt=blitzAt=pursueAt=bounceAt=heroAt=scarTime=-100;
 System.Array.Clear(habits,0,habits.Length);
 }
 // Compatible pairs are unordered, including ice against a physical strike.
 int Affinity(Link l){
 switch(l){
 case Link.Fireball:case Link.Sun:case Link.Meteor:case Link.Lava:return 1;
 case Link.Cloud:case Link.Storm:case Link.Arc:return 2;
 case Link.Frost:case Link.Ice:return 3;
 case Link.Whirlpool:case Link.Tide:return 4;
 case Link.Slash:case Link.Galaxy:case Link.GravityWell:case Link.Rift:case Link.Shadows:return 5;
 default:return 0;}
 }
 int Fusion(Link l,Link r){
 if(l==Link.None||r==Link.None)return 0;
 int a=Affinity(l),b=Affinity(r);
 switch(10*Mathf.Min(a,b)+Mathf.Max(a,b)){
 case 12:return 1;case 13:return 2;case 24:return 3;case 15:return 4;case 25:return 5;case 3:return 6;case 45:return 7;default:return 0;}
 }
 void RateStyle(int points){
 if(!Enabled(15))return;
 stylePoints+=points;
 int rank=stylePoints>=40&&variety>=7&&perfectRun>=15?7:
 stylePoints>=28&&variety>=5&&perfectRun>=10?6:stylePoints>=19&&variety>=4?5:
 stylePoints>=13&&variety>=3?4:stylePoints>=8?3:stylePoints>=5?2:variety>=2?1:0;
 grade=Mathf.Max(rank,grade);
 }
 void StyleReward(){
 if(!Enabled(15))return;
 styleGold=grade*(grade+1);vault.coins+=styleGold;vault.styleRecord=Mathf.Max(grade,vault.styleRecord);StoreHall();
 }
 void ReadStyle(Link l){
 markHero=Team?(MiraTurnAtHit?PartnerId:0):profile;heroAt=clock;
 if(l==Link.None){perfectRun++;return;}
 int n=(int)l;
 if(++habits[n]>habits[mostUsed])mostUsed=n;
 bool change=styleLast!=Link.None&&l!=styleLast;
 if((usedMoves&(1u<<n))==0){usedMoves|=1u<<n;variety++;}
 if(change)transitions++;
 int pair=Fusion(styleLast,l);
 if(Enabled(14)&&pair!=0){
 mix=pair;mixAt=clock;Say(combinations[mix]);
 // Use existing resources and status systems without adding extra combo steps.
 switch(pair){
 case 1:burn=Mathf.Max(3,burn);break;
 case 2:Mend(5);break;
 case 3:charge=Mathf.Min(ChargeLimit,charge+3);break;
 case 4:burn=Mathf.Max(4,burn);heavyAt=clock;break;
 case 5:charge=Mathf.Min(ChargeLimit,charge+2);teleportAt=clock;break;
 case 6:if(Enabled(1)&&shields>0&&--shields==0)shellAt=clock;break;
 case 7:Mend(8);break;
 }
 }
 if(Enabled(13)){
 if(l==Link.Dive||l==Link.Axe)wallPending=false;
 if((styleLast==Link.Dive||styleLast==Link.Axe)&&(l==Link.Uppercut||l==Link.Knee)){pursueAt=clock;Say("Meteor pursuit");}
 if(l==Link.FlashStep||l==Link.Rift||l==Link.Shadows||step>=10&&step%4==0)blitzAt=clock;
 if(step==16){breakAt=clock;Say("Dimensional break");}
 }
 if(Enabled(16)&&l==Link.Jab&&habits[n]>=3&&(habits[n]+floor)%3==0){catchAt=clock;Say("Caught!   /   Guard reversed");}
 perfectRun++;
 RateStyle((change?2:0)+(pair>0?2:0)+(fourth?2:0)+(secretAt==clock?4:0)+(transitions>0&&change&&transitions%5==0?2:0));
 styleLast=l;
 }
 void StyleHud(){
 if(Enabled(15)&&phase!=Phase.Pick){
 string c=gradeColors[grade];
 Stripe(802,123,146,48,dark,.78f);
 Txt(styleRanks[grade],803,120,144,grade==7?13:20,c);
 Txt(variety+" moves   /   "+perfectRun+" clean",803,143,144,12,white);
 Box(807,168,136*Mathf.Min(1,stylePoints/40f),2,c);
 }
 
 }
 void RivalTurn(){
 if(!Enabled(16)||swings<1)return;
 desperate=boss*10<=MaxLife;
 if(desperate){
 if(swings<sequence.Length)swings++;
 sequence[swings-1]=(Blow)(14+(floor+form)%8);Say("You fall with me!");}
 else if(habits[mostUsed]>=3){
 Link favored=(Link)mostUsed;
 sequence[swings-1]=Shot(favored)?Blow.SkyKick:AirLink(favored)||favored==Link.Uppercut?Blow.Atlas:Blow.GravityPulse;
 Say("I know your "+linkNames[mostUsed]+"!");}
 else if(round%2==1)Say(Style%3==0?"Face the storm.":Style%3==1?"Try to keep up.":"Your guard will break.");
 }
 void BeamTick(){
 beamClock+=BattleDelta;
 if(beamClock>.63f){beamBeat=0;Say("Beam clash missed");return;}
 if(!InputDown(binds[8]))return;
 if(Mathf.Abs(beamClock-.46f)>.112f){beamBeat=0;Say("Beam clash missed");return;}
 if(++beamBeat<=2){beamClock=0;Tone(9);return;}
 beamBeat=0;charge=Mathf.Min(ChargeLimit,charge+5);RateStyle(4);Say("Beam reversal   +5 KI");Smack(true);Hurt(45+floor,"CLASH");
 }
 void BeamScreen(){
 Stripe(0,0,960,500,dark,.76f);
 float center=beamBeat==1?455:620;
 for(int i=0;i<10;i++){
 float y=228+Mathf.Sin(beamClock*39+i)*12;
 Stripe(0,y,center,5,i%3==0?white:blue,.9f);
 Stripe(center,y,960-center,5,i%3==0?white:coral,.9f);}
 Txt("BEAM CLASH   /   "+beamBeat+" of 2",0,94,960,31,gold);
 Txt("Parry   "+ShortName(binds[8])+"   when the sparks meet",0,306,960,19,white);
 Box(center-3,189,6,91,gold);
 for(int s=-1;s<=1;s+=2)Box(center-5+s*480*(.46f-beamClock),201,10,64,white);
 }
}

