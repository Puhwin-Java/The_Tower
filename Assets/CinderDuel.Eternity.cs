using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
const string ControlRoot="CinderDuel.Eternity.v1.";
string EKey=>saveRoot+ControlRoot;
[System.Serializable] class Archive {
 public int rules,coins,prestige,known,nightWins,soul=-1,styleRecord,trim;
 public int expedition=-1,room,seals,visited,treasure,stairs;
 public bool learned;
 public int[] martialUses=new int[30];
 public int[] inventory=new int[15],worn=new int[15],nodes=new int[9],passives=new int[3],uses=new int[66],records=new int[7];
 public bool[] souls=new bool[100];
}
Archive vault=new Archive();
void LoadEternity(){
 for(int i=0;i<extraKeys.Length;i++)extraKeys[i]=(Key)PlayerPrefs.GetInt(ControlRoot+"bind"+i,(int)extraKeys[i]);
 var data=PlayerPrefs.GetString(EKey,"");
 if(data!="")JsonUtility.FromJsonOverwrite(data,vault);
 if(vault.martialUses==null||vault.martialUses.Length!=30)vault.martialUses=new int[30];
 ResolveExtraKeys();
 pinned=PlayerPrefs.GetInt(EKey+"pinned",-1);
 if(pinned<0||pinned>=recipes.Length||recipes[pinned]==null)pinned=-1;
}
bool unsavedMove;
void FlushTraining(){if(unsavedMove)StoreHall();}
void OnApplicationQuit(){FlushTraining();}
void StoreHall(){unsavedMove=false;PlayerPrefs.SetString(EKey,JsonUtility.ToJson(vault));PlayerPrefs.Save();}
bool Enabled(int n)=>(vault.rules&(1<<n))!=0;
readonly string[] ruleNames={"Secret combos","Armor breaks","Air recovery","Dodge","Parry clashes","Transformations","Hero powers","Realm hazards","Hero growth","Battle effects","Adaptive music","Ultimates","Refuges"};
readonly string[] explanations={
"21 secret combos award bonus damage. See Codex for moves, keys and starter tips.",
"Heavy blows crack armor. Break all plates for 20% more damage.",
"Tap the recovery key near the apex to arrest a launch and gain a ward.",
"Tap dodge just before contact. Avoid damage but forfeit a flawless counter.",
"Perfect parry a final heavy blow, then parry the closing ring for a bonus.",
"Spend 6 energy to enhance your next eight manual hits.",
"Kai blinks on Rift, Mira echoes strikes and slows time, the Cleric can revive.",
"Adds hazards and changes to gravity or enemy pacing by district.",
"Enable gear, talents, passives, evolution and soul attacks. Earn gold on wins.",
"Adds portraits, scars, entrance shots, heavy zoom and victory poses.",
"A layered score builds with the combo. Switch it off to keep only combat audio.",
"Build 12 energy on one hero, then use their ultimate before choosing an art.",
"Visit a refuge after every fifth floor. Buy equipment, heal and meet the keeper."};
readonly string[] tabs={"Rules","Modes","Talents","Armory","Souls","Codex","Refuge","Style"};
int tab,inspectHero,inspectItem,soulPage,recipe,selectedRule,confirm,hubNext=-1,study=1;
string hallMessage="";
readonly string[] rarity={"Empty","Common","Rare","Epic","Legendary","Mythic","Celestial"};
readonly string[] rarityInk={"887C99","D4CCDE","78CFFF","C699FF","FFAE4F","FF6574","FFF6AC"};
readonly string[] equipment={"Helm","Armor","Boots","Ring","Charm"};
readonly string[] attrs={"HP","HP","Attack","Critical %","Lucky %"};
readonly int[] perRank={6,10,2,2,1};
readonly string[] branches={"Storm coil","Phase blade","Live wire","Blood moon","Afterimage","Night veil","Mercy","Choir","Ascension"};
readonly string[] effects={"Lightning +6","Rift +10","Form +2 hits","Drain +2 HP","Echo +5","Slow +1 hit","Heal +2","Smite +5","Revive +15%"};
readonly string[] boons={"Vitality +24","Edge +4","Focus +5%","Luck +3%","Leech +2 HP","Opener +3 KI"};
int Node(int h,int n)=>Enabled(8)?vault.nodes[h*3+n]:0;
bool Passive(int h,int n)=>Enabled(8)&&(vault.passives[h]&(1<<n))!=0;
int ExtraStat(int h,int n){
 if(!Enabled(8))return 0;
 int v=Passive(h,n)?(n==0?24:n==1?4:n==2?5:3):0;
 if(n<2)v+=vault.prestige*(n==0?12:3);
 for(int j=0;j<5;j++)if(Mathf.Max(0,j-1)==n)v+=vault.worn[5*h+j]*perRank[j];
 return v;
}
readonly System.Random rewardRoll=new System.Random();
void ExtraLoot(){
 if(!Enabled(8))return;
 int h=rewardRoll.Next(2)==0?0:PartnerId,j=rewardRoll.Next(5),index=h*5+j;
 int r=Mathf.Clamp(1+floor/25+rewardRoll.Next(3),1,6);
 vault.souls[floor]=true;vault.inventory[index]=Mathf.Max(vault.inventory[index],r);
 vault.coins+=15+floor;
 dropText=heroNames[h]+"  /  "+rarity[r]+" "+equipment[j]+"   +"+(15+floor)+" gold   /   "+signature[floor];
 StoreHall();
}
string dropText="";
void OpenHall(){fusionGuide=false;tab=0;confirm=0;hubNext=-1;hallMessage="";page=Page.Eternity;}
void HallKeys(Keyboard k){
 if(k==null)return;
 if(captureExtra>=0){CaptureExtra(k);return;}
 if(k.escapeKey.wasPressedThisFrame){page=Page.Title;hubNext=-1;}
 if(tab==6&&Enabled(12)&&(cleared>=5||hubNext>=0))WalkHub(k);
}
void Hall(){
 if(tab==5&&profile<0)UseProfile(0);
 Stripe(0,0,960,540,"0B0819",.84f);
 Txt("ETERNITY",34,15,235,28,gold);
 Txt(vault.coins+" gold     /     Prestige "+vault.prestige+"     /     "+cleared+" floors",280,19,455,16,white);
 Card(760,14,164,39,"Main menu",gold,()=>{page=Page.Title;captureExtra=-1;});
 for(int i=0;i<tabs.Length;i++){int n=i;Card(36+111*i,64,107,38,tabs[i],tab==i?gold:i==5?orchid:i==2?mint:i==3?blue:"C4B9D1",()=>{fusionGuide=false;tab=n;confirm=0;hallMessage="";captureExtra=-1;});}
 Panel(36,111,886,381,"866040");
 if(tab==2||tab==3)for(int i=0;i<3;i++){int h=i;Card(57+i*285,125,274,37,heroNames[h],inspectHero==h?jobColors[h]:"998AA8",()=>inspectHero=h);}
 switch(tab){
 case 0:RulesMenu();break;
 case 1:ModeList();break;
 case 2:TreeMenu();break;
 case 3:Armory();break;
 case 4:Souls();break;
 case 5:Codex();break;
 case 6:HubMenu();break;case 7:StyleMenu();break;}
 Txt(hallMessage!=""?hallMessage:tab>=2&&tab<=4&&!Enabled(8)?"Hero growth is off. Enable it under Rules to apply bonuses.":tab==5?"Equip replaces unused moves from the right. Pin shows the next key during your combo.":"Changes save automatically.   /   Esc returns to the title.",40,499,880,14,gold);
}
void RulesMenu(){
 for(int i=0;i<ruleNames.Length;i++){
  int x=56+i%3*285,y=125+i/3*42;
  Rect r=new Rect(x,y,275,36);
  if(r.Contains(Event.current.mousePosition))selectedRule=i;
  if(Button(r,"",Enabled(i)?mint:"837994")){vault.rules^=1<<i;StoreHall();}
 string c=Enabled(i)?mint:"C0B3D1";
 Stripe(x+3,y+3,269,30,c,Enabled(i)?.1f:.025f);
 Box(x+7,y+7,53,23,Enabled(i)?"13554D":"392C44");
 Txt(Enabled(i)?"ON":"OFF",x+8,y+5,51,13,c);Txt(ruleNames[i],x+62,y+3,207,16,white);
 }
 Card(341,293,275,36,"Enable all",gold,()=>{vault.rules=(1<<21)-1;StoreHall();});
 Card(626,293,275,36,"Original combat",white,()=>{vault.rules=0;StoreHall();});
 Txt(explanations[selectedRule],51,337,858,16,white);
 ExtraBindings();
}
void TreeMenu(){
 int h=inspectHero,m=h*3,left=Mathf.Min(9,2+cleared/6)-vault.nodes[m]-vault.nodes[m+1]-vault.nodes[m+2];
 Txt(jobs[h]+"   /   "+left+" talent points left   /   One point every six floors",60,168,840,16,gold);
 for(int i=0;i<3;i++){
  int n=m+i,x=57+i*285;
  Card(x,204,274,44,branches[n]+"   "+vault.nodes[n]+"/3",jobColors[h],()=>{
   if(vault.nodes[n]>=3)vault.nodes[n]=0;else if(left>0)vault.nodes[n]++;else hallMessage="Refund talent points to change branches.";StoreHall();});
  Txt(effects[n]+" per rank",x,250,274,14,white);
 }
 Txt("Choose three passives     /     Click a full branch to refund it",60,291,838,16,gold);
 for(int i=0;i<6;i++){
  int n=i;
  Card(57+285*(i%3),330+46*(i/3),274,39,boons[n],(vault.passives[h]&(1<<n))!=0?gold:"B6A9C9",()=>{
   int mask=vault.passives[h]^(1<<n),count=0;
   for(int b=mask;b>0;b>>=1)count+=b&1;
   if(count<=3){vault.passives[h]=mask;hallMessage="";}else hallMessage="Remove an active passive before adding a fourth.";StoreHall();});
 }
 Card(302,431,352,40,"Refund talent points",white,()=>{for(int i=0;i<3;i++)vault.nodes[m+i]=0;StoreHall();});
}
void Armory(){
 int h=inspectHero;
 for(int i=0;i<5;i++){
  int n=h*5+i,y=177+i*45,r=vault.inventory[n];
  Card(57,y,194,39,equipment[i],i==inspectItem?gold:white,()=>inspectItem=n%5);
  Txt(rarity[r]+"    +"+r*perRank[i]+" "+attrs[i],259,y+4,319,16,rarityInk[r]);
  if(Button(new Rect(592,y,289,39),r==0?"No drop":vault.worn[n]==r?"Equipped   /   Remove":"Equip",vault.worn[n]>0?gold:white)&&r>0){vault.worn[n]=vault.worn[n]==r?0:r;StoreHall();}
 }
 int id=h*5+inspectItem,cost=20+vault.inventory[id]*25;
 Txt("HP "+Health(h)+"    ATK "+Atk(h)+"    Crit "+CritPct(h)+"%    Lucky "+LuckPct(h)+"%",56,407,474,17,white);
 Card(539,405,342,42,vault.inventory[id]>=6?"Celestial":equipment[inspectItem]+"   Forge   "+cost+" gold",gold,()=>{
  if(vault.coins>=cost&&vault.inventory[id]<6){vault.coins-=cost;vault.inventory[id]++;StoreHall();}else hallMessage="Collect gold from tower victories. Celestial is the highest tier.";});
 Txt("The armory keeps your best drop per slot. Equip forged items to apply them.",54,452,840,14,white);
}
void Souls(){
 for(int i=0;i<10;i++){
  int n=soulPage*10+i,x=56+i%2*425,y=127+i/2*54;
  bool owned=vault.souls[n]||n<cleared;
  if(Button(new Rect(x,y,415,49),(n+1)+"   "+lords[n]+"   /   "+(owned?signature[n]:"Locked"),vault.soul==n?gold:owned?white:"9688A5")&&owned){
   vault.soul=vault.soul==n?-1:n;StoreHall();}
 }
 for(int i=0;i<10;i++){int n=i;Card(56+i*85,405,79,35,(i+1).ToString(),soulPage==i?gold:white,()=>soulPage=n);}
 Txt(vault.soul<0?"Select a defeated boss to borrow its signature.":signature[vault.soul]+"   /   "+SoulTrait(vault.soul)+"   /   Cast once per battle before an art.",56,448,850,15,gold);
}

}
