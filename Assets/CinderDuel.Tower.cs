using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 enum Page { Title, Tower, Skills, Battle, Pause, Guide, Bindings, Lab, Loadout, Follow, Schools, Heroes, Eternity, Files, Dungeon, Lesson, Approach }
 Page page=Page.Title,backPage=Page.Title;

 int floor,cleared,slot,skill=-1;
 int[] equipped={-1,-1};
 const string LegacyTower="CinderDuel.Tower.v1.";
 string SaveKey=>saveRoot+LegacyTower;
 readonly string[] skills={"Tidal Cut","Pearl Guard","Thorn Rush","King's Debt","Lava Burst","Phoenix","Ice Needle","Whiteout","Nova Lance","Star Hammer"};
 readonly string[] info={"Heal 12 HP on the opening hit","Reduce the next attack by half","Every third hit deals 16 extra damage","Parries counter for 50 this turn","Ignite the boss for five turns","Restore 24 HP to your ally on hit three","Add 9 damage to each jab","Slow the next enemy attack by 30%","Air slashes deal 18 extra damage","Add 65 damage on the final hit"};
 readonly int[] school={1,2,1,3,2,0,1,0,3,0};
 int Level=>1+cleared;
 int KaiCap=>Health(0);
 int MiraCap=>Health(PartnerId);
 bool Frenzy=>guards==0&&(form>0||floor>=4&&boss<=MaxLife/2);
 int Unlocked=>Mathf.Min(cleared*2,10);
 bool volley,enraged;
 int Wave=>swings;
 float Cadence{
 get{
 if(strike==0)return 1.64f;
 switch(Style){
 case 6:return strike%3==0?1.24f:.88f;
 case 7:return strike%2==1?1.38f:.72f;
 case 8:return strike%3==1?.79f:1.07f;
 case 9:return strike%4==3?1.29f:.76f;
 case 10:return strike%3==2?1.17f:.68f+.09f*(strike%2);
 default:return strike%2==1?1.08f:.84f;
 }
 }}
 float Speed=>(1+floor*.0105f+(enraged?.13f:0)+form*.045f)*(skill==7&&step>0?.77f:1);
 void RestoreTower(){
 cleared=Mathf.Clamp(PlayerPrefs.GetInt(SaveKey+"wins"),0,Floors);
 floor=Mathf.Min(cleared,Floors-1);
 for(int i=0;i<2;i++){int n=PlayerPrefs.GetInt(SaveKey+"slot"+i,-1);equipped[i]=n>=0&&n<Unlocked?n:-1;}
 book=floor/10;BuildStages();LoadLegion();PrepareEncounter();}
 void SaveTower(){
 PlayerPrefs.SetInt(SaveKey+"wins",cleared);
 for(int i=0;i<2;i++)PlayerPrefs.SetInt(ProfileKey+"slot"+i,equipped[i]);
 PlayerPrefs.Save();}
 bool firstWin;
 void Award(){
 if(GateFight){SaveMemory(8);PlayerPrefs.SetInt(SaveKey+"gate",0);PlayerPrefs.Save();return;}
 if(roomBattle>0){DungeonReward();if(roomBattle!=4)return;}
 if(runKind!=0){WinRun();return;}if(!practice)ExtraLoot();
 if(practice){firstWin=false;return;}
 StyleReward();firstWin=cleared==floor;Rewards();
 if(!firstWin)return;
 cleared=floor+1;
 if(cleared==1){equipped[0]=0;equipped[1]=1;
 for(int h=0;h<3;h++)for(int i=0;i<2;i++)PlayerPrefs.SetInt((h==0?SaveKey:SaveKey+"hero."+h+".")+"slot"+i,i);}
 SaveTower();}
 void StartFloor(int n){roomBattle=0;FlushTraining();runKind=0;practice=false;floor=Mathf.Clamp(n,0,Mathf.Min(cleared,Floors-1));book=floor/10;ResetFight();page=Page.Battle;}
 void OpenSkills(Page back){backPage=back;page=Page.Skills;slot=0;}
 void Equip(int i){
 if(i<0||i>=Unlocked)return;
 int other=1-slot;
 if(equipped[other]==i)equipped[other]=equipped[slot];
 equipped[slot]=i;SaveTower();Tone(10);slot=other;}
 void Cast(int index){
 if(phase!=Phase.Pick||equipped[index]<0)return;
 int id=equipped[index];Choose(school[id]);skill=id;}
 string ArtName=>gateArt?"Astral Gate":skill>=0?skills[skill]:arts[move];
 readonly int[] skillRoutes={4,11,9,6,10,7,5,8,0,12};
 void Talent(ref int power){
 if(skill<0)return;
 if(step==1)power+=8;
 switch(skill){
 case 0:if(step==1){if(miraActive)miraHP=Mathf.Min(MiraCap,miraHP+12);else hp=Mathf.Min(KaiCap,hp+12);}break;
 case 1:ward=true;break;
 case 2:if(step%3==0)power+=16;break;
 case 4:burn=5;break;
 case 5:if(step==3){if(miraActive)hp=Mathf.Min(KaiCap,hp+24);else miraHP=Mathf.Min(MiraCap,miraHP+24);}break;
 case 6:if(choice==Link.Jab)power+=9;break;
 case 8:if(choice==Link.Slash)power+=18;break;
 case 9:if(step==MaxChain)power+=65;break;
 }}
 void MenuKeys(Keyboard k){
 
 if(page==Page.Approach){GateTick(k);return;}
 if(page==Page.Title&&(GatePending||FirstKeep)){if(k!=null&&k.enterKey.wasPressedThisFrame)ResumeStory();return;}
 if(page==Page.Dungeon){Explore(k);return;}
 if(page==Page.Lesson){LessonTick(k);return;}
 if(page==Page.Files){if(k!=null&&k.escapeKey.wasPressedThisFrame){if(replaceFile>0)replaceFile=0;else page=Page.Title;}return;}
 if(page==Page.Title)runKind=0;
 if(page==Page.Eternity){HallKeys(k);return;}
 if(page==Page.Follow||page==Page.Schools){if(k!=null&&k.escapeKey.wasPressedThisFrame)page=Page.Loadout;return;}
 if(page==Page.Lab){if(k!=null&&k.escapeKey.wasPressedThisFrame)CloseLab();return;}

 if(page==Page.Bindings){if(k!=null)CaptureKey(k);return;}
 if(k==null)return;
 if(k.escapeKey.wasPressedThisFrame){
 if(page==Page.Battle)page=Page.Pause;
 else if(page==Page.Pause)page=Page.Battle;
 else page=page==Page.Skills?backPage:Page.Title;
 }else if(k.enterKey.wasPressedThisFrame){
 if(page==Page.Title)StartFloor(Mathf.Min(cleared,Floors-1));
 else if(page==Page.Pause)page=Page.Battle;}
 }
 void Card(int x,int y,int w,int h,string label,string color,System.Action go){
 var bounds=new Rect(x,y,w,h);
 bool on=bounds.Contains(Event.current.mousePosition);
 Panel(x,y,w,h,on?white:color);
 Stripe(x+3,y+3,w-6,h-6,color,on?.24f:.09f);
 Box(x+2,y+2,2,h-4,color);
 Stripe(x+5,y+4,w-9,(h-8)*.46f,white,on?.085f:.038f);
 for(int side=0;side<2;side++){
 float cx=side==0?x+8:x+w-9;
 for(int k=-3;k<=3;k++)Box(cx-3+Mathf.Abs(k),y+h/2+k,7-2*Mathf.Abs(k),1,on?white:color);}
 if(on){
 Box(x+8,y+h-4,w-14,2,color);
 float glint=Mathf.Repeat(clock*.78f,1)*(w-34);
 Stripe(x+9+glint,y+2,16,2,white,.85f);}
 Txt(label,x,y+h/2-15,w,19,on?white:color);
 if(on&&Event.current.type==EventType.MouseDown&&Event.current.button==0){Event.current.Use();Tone(5);go();}}
 void Menu(){
 
 if(page==Page.Approach){GateView();return;}
 if(page==Page.Title&&(GatePending||FirstKeep)){GateTitle();return;}
 if(page==Page.Dungeon){DungeonView();return;}
 if(page==Page.Lesson){LessonView();return;}
 if(page==Page.Files){SaveMenu();return;}
 if(page==Page.Title){roomBattle=0;runKind=0;FlushTraining();}
 TitleVista();Stripe(0,0,456,540,"090819",.44f);Stripe(456,0,504,540,"080720",.54f);
 for(int i=0;i<58;i++)Box((i*113+clock*8)%960,540-(clock*(11+i%10)+i*47)%543,2,3,i%3==0?gold:"B16467");
 if(page==Page.Title){
 PartySelect();
 Seal(195,0,66);
 Box(63,232,1,37,gold);
 Box(63,381,1,67,gold);
 Box(60,228,7,6,gold);Box(60,448,7,6,gold);
 Panel(20,275,86,99,gold);
 GUI.color=Color.white;
 if(labFaces[0])GUI.DrawTexture(new Rect(23,282,80,80),labFaces[0]);
 Card(500,30,407,46,"Save files     /     Slot "+saveSlot+" of 5",gold,()=>{replaceFile=0;page=Page.Files;});
 Card(500,87,196,46,vault.learned?"Replay tutorial":"Tutorial",mint,StartLesson);
 Card(705,87,202,46,"Dungeon",orchid,OpenDungeon);
 Card(500,145,407,46,"Combat style   /   New rules",mint,()=>{OpenHall();tab=7;});
 Card(500,204,407,46,"Secret combos   /   21 recipes",orchid,OpenCodex);
 Card(500,264,407,50,"Eternity   /   Expansion & modes",coral,OpenHall);
 Card(500,328,407,46,"Heroes   /   Stats, relics & Super slot",mint,()=>{UseProfile(0);page=Page.Heroes;});
 Txt("C I N D E R    D U E L",24,53,412,21,gold);
 Txt("ASHFALL",26,82,408,65,white);
 Txt("T H R O N E   O F   E T E R N I T Y",18,169,426,17,"FFAF88");
 Card(119,235,310,53,cleared==0?"Begin ascent":cleared==Floors?"Challenge the summit":"Continue   /   Floor "+(cleared+1),gold,()=>StartFloor(Mathf.Min(cleared,Floors-1)));
 Card(119,300,148,43,"Tower map",white,()=>page=Page.Tower);
 Card(276,300,153,43,"Testing",coral,OpenLab);
 Card(119,355,148,43,"Equip skills",mint,()=>OpenSkills(Page.Title));
 Card(276,355,153,43,"Combo slots",blue,()=>{UseProfile(0);kitSlot=0;page=Page.Loadout;});
 Card(119,410,148,43,"How to play",white,()=>page=Page.Guide);
 Card(276,410,153,43,"Key bindings",blue,OpenKeys);
 Txt("Party level "+Level+"     /     "+cleared+" floors cleared",22,475,500,16,"CCAAB1");
 return;}
 if(page==Page.Eternity){Hall();return;}
 Panel(42,29,876,482,"916977");
 if(page==Page.Heroes){HeroPage();return;}
 if(page==Page.Schools){SchoolGuide();return;}
 if(page==Page.Follow){FollowMenu();return;}
 if(page==Page.Loadout){KitMenu();return;}
 if(page==Page.Bindings){BindingsPage();return;}
 if(page==Page.Lab){Lab();return;}

 if(page==Page.Tower){TowerPages();return;}
 if(page==Page.Skills){
 for(int j=0;j<3;j++){int h=j;Card(105+j*254,40,246,38,heroNames[h],profile==h?jobColors[h]:"9884A5",()=>UseProfile(h));}
 for(int i=0;i<2;i++){int n=i;Card(105+i*390,89,360,44,KeyName(18+i)+"    "+(equipped[i]<0?"Empty":skills[equipped[i]]),slot==i?gold:white,()=>slot=n);}
 int hover=-1;
 for(int i=0;i<10;i++){
 int n=i,x=105+(i%2)*390,y=151+i/2*49;
 if(new Rect(x,y,360,42).Contains(Event.current.mousePosition))hover=i;
 if(i<Unlocked)Card(x,y,360,42,skills[i]+"   /   "+skillType[i]+(equipped[0]==i?"   ["+KeyName(18)+"]":equipped[1]==i?"   ["+KeyName(19)+"]":""),tint[i/2],()=>Equip(n));
 else Txt(skills[i]+"   /   Clear floor "+(1+i/2),x,y+6,360,16,"9B8DA5");}
 Txt(hover>=0?info[hover]:"The first five floors unlock two skills each. Your choices save automatically.",50,402,860,17,white);
 Card(366,449,228,42,"Back",gold,()=>page=backPage);return;}
 if(page==Page.Pause){PauseControls();return;}
 Txt("How to play",45,54,870,32,gold);
 string[] lines={
 $"Open ARTS or use {KeyName(12)}–{KeyName(15)}. {KeyName(9)} swaps heroes. {KeyName(16)} and {KeyName(17)} start team moves.",
 $"Tap {KeyName(0)} on contact. Vary your moves to keep full damage.",
 $"Slots 1–3     {KeyName(1)}    /    {KeyName(2)}    /    {KeyName(3)}     •     Slots 4–6     {KeyName(4)}    /    {KeyName(5)}    /    {KeyName(6)}",
 "Swap moves in Combo slots. Each key stays with its slot across all heroes.",
 $"{KeyName(ElementInput)} casts the equipped element for 8 KI. Thunderhead needs air. Lightning needs ground.",
 "Open Secret combos for exact recipes and your current keys.",
 $"{KeyName(7)} blocks. Tap {KeyName(8)} at each impact. Parry every hit for a free combo.",
 $"{KeyName(18)} and {KeyName(19)} use equipped skills. {KeyName(10)} retries. Esc pauses.",
 "4 Volt  /  8 Fire  /  12 Tide  /  16 Blast  /  20 Supernova",
 $"{KeyName(11)} spends charge for 2–15 automatic hits, then a fresh manual combo.",
 $"{KeyName(22)} activates your mode. Rage adds strikes. Comeback saves one miss.",
 "Swap mid-chain to tag. Cleric parties get 25 hits. 15 hits earn Meteor Kick. 20 team hits add Twin Nova.",
 "Flurry costs 25 KI. Every fourth step calls six strikes and heals 8 HP.",
 "Click modes before attacking. Two cost 55 KI total. All three cost 60.",
 "Every fourth use of a move is a super. Mix moves and watch the pips fill."};
 for(int i=0;i<lines.Length;i++)Txt(lines[i],55,92+i*22,850,15,white);
 Card(366,439,228,42,"Back",gold,()=>page=Page.Title);
 }
void Result(){
 if(GateFight)GateResult();else if(roomBattle>0)RoomResult();else if(boss==0)VictoryScreen();else DefeatScreen();
 }
}
