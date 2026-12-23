using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 const int ChainCeiling=60;
 int MaxChain=>runKind==4?int.MaxValue:practice&&practiceLimit>0?practiceLimit:radiant?25:20;
 bool practice,lockHP=true,lockBoss=true,refill;
 int practiceLimit=0,practiceCharge=24,practiceFloor;
 Page labReturn;
 int oldLimit,oldCharge,oldFloor;
 bool oldParty,oldBoss,oldRefill;
 void CloseLab(){
 practiceLimit=oldLimit;practiceCharge=oldCharge;practiceFloor=oldFloor;
 lockHP=oldParty;lockBoss=oldBoss;refill=oldRefill;page=labReturn;
 }
 void OpenLab(){
 labReturn=page;
 oldLimit=practiceLimit;oldCharge=practiceCharge;oldFloor=practiceFloor;oldParty=lockHP;oldBoss=lockBoss;oldRefill=refill;
 if(!practice)practiceFloor=page==Page.Title?Mathf.Min(cleared,Floors-1):floor;
 page=Page.Lab;
 }
 void StartPractice(){roomBattle=0;runKind=0;
 practice=true;floor=practiceFloor;
 ResetFight();page=Page.Battle;
 }
 void LabRow(int y,string title,string value,System.Action less,System.Action more){
 Box(76,y,808,46,"201B32");
 Txt(title,84,y+8,260,18,white);
 Card(372,y+4,52,38,"–",gold,less);
 Txt(value,427,y+7,396,18,"8DF0DC");
 Card(828,y+4,48,38,"+",gold,more);
 }
 void Lab(){
 Txt("Testing room",65,42,830,28,gold);
 Txt("Practice any floor without changing tower progress. Starting resets this fight.",65,78,830,16);
 LabRow(114,"Opponent",(practiceFloor+1)+"   /   "+lords[practiceFloor],()=>practiceFloor=(practiceFloor+Floors-1)%Floors,()=>practiceFloor=(practiceFloor+1)%Floors);
 LabRow(168,"Manual hit limit",practiceLimit==0?"Hero default":practiceLimit+" hits",()=>practiceLimit=Mathf.Max(0,practiceLimit-1),()=>practiceLimit=Mathf.Min(ChainCeiling,practiceLimit+1));
 Txt("Quick limits",85,221,245,15,"C1B8CE");
 int[] caps={0,10,20,25,40,60};
 for(int i=0;i<caps.Length;i++){int cap=caps[i];Card(373+85*i,218,78,34,cap==0?"Auto":cap.ToString(),cap==practiceLimit?gold:white,()=>practiceLimit=cap);}
 LabRow(260,"Killer Instinct",practiceCharge+" / 60     •     "+RushCount(practiceCharge)+" auto hits",()=>practiceCharge=Mathf.Max(0,practiceCharge-1),()=>practiceCharge=Mathf.Min(60,practiceCharge+1));
 int[] charges={0,10,24,36,48,60};
 Txt("Starting charge",85,313,245,15,"C1B8CE");
 for(int i=0;i<charges.Length;i++){int c=charges[i];Card(373+85*i,310,78,34,c==60?"Full":c.ToString(),practiceCharge==c?gold:white,()=>practiceCharge=c);}
 Card(77,362,256,43,"Hero HP   /   "+(lockHP?"Locked":"Normal"),lockHP?gold:white,()=>lockHP=!lockHP);
 Card(351,362,256,43,"Boss HP   /   "+(lockBoss?"Locked":"Normal"),lockBoss?gold:white,()=>lockBoss=!lockBoss);
 Card(625,362,256,43,"Auto refill   /   "+(refill?"On":"Off"),refill?gold:white,()=>refill=!refill);
 Card(77,439,185,45,"Back",white,CloseLab);
 Card(613,439,268,45,"Start practice",gold,StartPractice);
 Txt("Auto refill fills the meter each turn.",267,447,340,14,"C6B5D4");
 }
}
