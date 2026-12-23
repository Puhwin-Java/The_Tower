using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
int runKind,runDepth,bankHp,bankAlly,runPower,runHeal,runKI,runWard,trainingFloor;
bool carryHealth,hubGift;
readonly int[] offers=new int[3];
readonly string[] runNames={"Campaign","Endless Tower","Boss Rush","Survival","Training Room","Roguelike","Nightmare"};
readonly string[] trials={"","Endless ascent. Boss health rises every floor.","Chain ten major bosses. Keep your remaining HP.","Survive single-phase waves with limited healing.","Unlimited links. Press the replay key to scrub the last 90 frames.","Draft a random boon after every floor. Defeat ten lords.","Narrow timing. Win five floors to earn a unique golden crown."};
readonly string[] gifts={"Fury   +10 attack","Renewal   +20 HP per floor","Insight   +8 starting KI","Aegis   reduce hits by 3","Phoenix   revive both","Lightning   extra arc every third hit","Blood pact   drain 3 HP per strike"};
int rogueBits;
int RunLength=>runKind==2||runKind==5?10:runKind==6?5:int.MaxValue;
void ModeList(){
 for(int i=1;i<=6;i++){
  int n=i,y=123+45*(i-1);
  Card(54,y,228,39,runNames[i],gold,()=>BeginRun(n));
  Txt(trials[i],290,y+4,507,14,white);
  Txt(i==4?"Practice":"Best "+vault.records[i],801,y+4,103,13,gold);
 }
 Card(56,401,60,33,"-",white,()=>trainingFloor=(trainingFloor+99)%100);
 Txt("Training   /   "+(trainingFloor+1)+"  "+lords[trainingFloor],125,401,306,14,white);
 Card(444,401,60,33,"+",white,()=>trainingFloor=(trainingFloor+1)%100);
 Card(525,401,365,34,cleared<100?"Prestige at 100":confirm==1?"Confirm new ascent":"Prestige   /   New ascent",gold,()=>{
 if(cleared<100)return;
 if(confirm!=1){confirm=1;hallMessage="Restarts floor progress. Keep gear, souls and XP. Growth grants +12 HP, +3 attack and stronger foes.";return;}
 vault.prestige++;for(int i=0;i<100;i++)vault.souls[i]=true;
 vault.expedition=-1;cleared=floor=book=0;profile=-1;SaveTower();StoreHall();page=Page.Title;});
 Txt("Challenge runs use separate records. Returning to the title ends the run.",60,446,840,14,white);
}
void BeginRun(int id){roomBattle=0;
 runKind=id;runDepth=runPower=runHeal=runKI=runWard=rogueBits=0;carryHealth=false;
 practice=false;StartRound();
}
void StartRound(){
 floor=runKind==4?trainingFloor:runKind==2?runDepth*10+9:runKind==6?Mathf.Clamp(cleared-4,0,95)+runDepth:runKind==5?UnityEngine.Random.Range(0,5)+runDepth*3:runDepth%100;
 ResetFight();page=Page.Battle;
}
int ScaledLife(int n){
 float m=(Enabled(8)?1+.23f*vault.prestige:1)*(runKind==1?1+.085f*runDepth:runKind==3?.53f+.075f*runDepth:runKind==6?1.45f:1);
 return Mathf.Max(1,Mathf.RoundToInt(n*m));
}
void PrepareRun(){
 if(runKind==4){charge=ChargeLimit;for(int i=0;i<3;i++)energy[i]=12;}
 if(runKind!=0&&carryHealth){
  int recovery=runKind==5?runHeal:runKind==3?5:0;
  hp=Mathf.Min(KaiCap,bankHp+recovery);miraHP=Mathf.Min(MiraCap,bankAlly+recovery);
  if(hp==0){miraActive=true;UseProfile(Actor);}
 }
 if(runKind==0&&hubGift&&!practice){if(Enabled(12))charge=10;hubGift=false;}
 if(runKind==5)charge=Mathf.Min(60,runKI);
 if(Passive(Actor,5))charge=Mathf.Min(60,charge+3);
}
void WinRun(){
 firstWin=false;runDepth++;vault.records[runKind]=Mathf.Max(vault.records[runKind],runDepth);
 if(runKind==6&&runDepth==5)vault.nightWins++;
 bankHp=hp;bankAlly=miraHP;carryHealth=runKind==2||runKind==3||runKind==5;
 if(runKind==5)for(int i=0;i<3;i++){
  int n=UnityEngine.Random.Range(0,7);
  while((i>0&&n==offers[0])||(i>1&&n==offers[1])||(n>=5&&(rogueBits&(1<<n))!=0))n=(n+1)%7;
  offers[i]=n;
 }
 StoreHall();
}
void Draft(int n){
 if(n==0)runPower+=10;if(n==1)runHeal+=20;if(n==2)runKI+=8;if(n==3)runWard+=3;
 if(n==4){bankHp=KaiCap;bankAlly=MiraCap;}
 rogueBits|=1<<n;StartRound();
}
void RunWin(){
 bool done=runDepth>=RunLength;
 Txt(runNames[runKind]+"   /   "+runDepth+" cleared   /   Best "+vault.records[runKind],70,252,820,21,gold);
 Txt(done?(runKind==6?"Nightmare crown earned":"Trial complete"):runKind==5?"Choose a blessing":"HP   "+bankHp+"  +  "+bankAlly,60,291,840,17,white);
 if(t<1.05f)return;
 if(!done&&runKind==5){
 for(int i=0;i<3;i++){int n=offers[i];Card(70+i*274,339,269,50,gifts[n],gold,()=>Draft(n));}}
 else if(!done)Card(304,337,352,49,"Continue",gold,StartRound);
 Card(305,399,350,42,"End run",white,()=>{runKind=0;page=Page.Title;});
}
bool AtHub=>Enabled(12)&&!practice&&runKind==0&&floor%5==4;
float pilgrim=490;
void VisitHub(){OpenHall();hubNext=floor+1;tab=6;pilgrim=490;}
void WalkHub(Keyboard k){
 float d=(k.rightArrowKey.isPressed||k.dKey.isPressed?1:0)-(k.leftArrowKey.isPressed||k.aKey.isPressed?1:0);
 pilgrim=Mathf.Clamp(pilgrim+d*Time.deltaTime*320,134,810);
 if(k.enterKey.wasPressedThisFrame)HubAction(Mathf.Clamp(Mathf.RoundToInt((pilgrim-158)/213),0,3));
}
readonly string[] keepers={"Merchant","Fountain","Blacksmith","Keeper"};
readonly string[] lore={"Kai’s storm was born on the hundredth floor.","Mira climbs to find the shadow that escaped her.","The Cleric carries a bell that once woke the gods.","Aion guards the gate. Nyx remembers who built it."};
void HubAction(int i){
 pilgrim=158+i*213;
 if(i==0){
 if(vault.coins<15){hallMessage="A merchant cache costs 15 gold.";return;}
 vault.coins-=15;int n=UnityEngine.Random.Range(0,15);
 vault.inventory[n]=Mathf.Min(6,vault.inventory[n]+1);StoreHall();hallMessage=heroNames[n/5]+"   /   "+rarity[vault.inventory[n]]+" "+equipment[n%5]+" acquired";return;}
 if(i==1){hp=KaiCap;miraHP=MiraCap;hubGift=true;hallMessage="Both heroes fully healed. The next campaign battle starts with 10 KI.";return;}
 if(i==2){tab=3;hallMessage="Select a slot and forge it. Return through Refuge.";return;}
 hallMessage=lore[(cleared/5)%4];
}
void HubMenu(){
 if(!Enabled(12)){Txt("Enable Refuges under Rules to visit.",60,249,840,24,gold);return;}
 if(cleared<5&&hubNext<0){Txt("Reach floor 5 to open the refuge",60,249,840,24,gold);return;}
 GUI.color=Color.white;GUI.DrawTextureWithTexCoords(new Rect(44,119,870,265),Vista(13),new Rect(0,.19f,1,.54f));
 Stripe(44,119,870,265,"0C0B21",.38f);
 Txt("Refuge   /   Walk with A and D, use Enter or click a landmark",54,127,841,17,white);
 for(int i=0;i<4;i++){
 int n=i,x=158+i*213;
 GUI.color=Color.white;GUI.DrawTexture(new Rect(x-30,200+3*Mathf.Sin(clock+i),60,60),i==0?miraIcon:i==3?bossIcon:haloIcon);
 Card(x-97,271,194,36,keepers[i]+(i==0?"   15g":""),Mathf.Abs(x-pilgrim)<107?gold:white,()=>HubAction(n));
 }
 GUI.color=Color.white;GUI.DrawTexture(new Rect(pilgrim-28,315+3*Mathf.Sin(pilgrim*.09f),56,56),kaiIcon);
 Card(237,412,480,49,"Return to the tower",gold,()=>{if(hubNext>=0&&hubNext<Floors)StartFloor(hubNext);else page=Page.Tower;});
}

}
