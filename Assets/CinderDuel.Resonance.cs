using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
readonly Key[] extraKeys={Key.LeftShift,Key.LeftCtrl,Key.U,Key.I,Key.O,Key.L};
readonly string[] keyTitles={"Dodge","Recover","Ultimate","Transform","Boss soul","Replay"};
int captureExtra=-1;
void ExtraBindings(){
 for(int i=0;i<6;i++){int n=i;
 Card(56+i%3*285,380+i/3*44,275,39,keyTitles[i]+"    "+(captureExtra==i?"Press key":ShortName(extraKeys[i])),gold,()=>{captureExtra=n;listenFrame=Time.frameCount;});}
}
void CaptureExtra(Keyboard k){
 if(k.escapeKey.wasPressedThisFrame){captureExtra=-1;return;}
 foreach(Key b in NewInputs(k)){
 if(System.Array.IndexOf(binds,b)>=0||System.Array.IndexOf(extraKeys,b)>=0){hallMessage="Already assigned. Choose an unused input.";return;}
 extraKeys[captureExtra]=b;PlayerPrefs.SetInt(ControlRoot+"bind"+captureExtra,(int)b);captureExtra=-1;hallMessage="";StoreHall();break;}
}
void ResolveExtraKeys(){
 for(int n=0;n<extraKeys.Length;n++){
 if(System.Array.IndexOf(binds,extraKeys[n])<0)continue;
 foreach(Key k in new[]{Key.U,Key.I,Key.O,Key.L,Key.LeftCtrl,Key.LeftShift,Key.RightShift,Key.RightCtrl,Key.Digit9,Key.Digit0,Key.Minus,Key.Equals,Key.Comma,Key.Period,Key.Slash,Key.Semicolon,Key.Quote,Key.Backquote}){
 if(System.Array.IndexOf(binds,k)>=0||System.Array.IndexOf(extraKeys,k)>=0)continue;
 extraKeys[n]=k;PlayerPrefs.SetInt(ControlRoot+"bind"+n,(int)k);break;}
 }
}
bool PressExtra(int i)=>System.Array.IndexOf(binds,extraKeys[i])<0&&InputDown(extraKeys[i]);
readonly string[] secrets={"Dragon Ascension","Heaven’s Fall","Plasma Explosion","Planetary Collapse","Extinction Event","Chaos Barrage","Divine Counter","Iron Reversal","Fault Line","Flash Step","Solar Flare","Tempest Crown","Blood Moon","Crimson Orbit","Starfall Waltz","Deep Freeze","Thunder Break","Phoenix Wheel","Tidal Lock","Eclipse Drive","Zero Hour"};
readonly Link[][] recipes={
 new[]{Link.Jab,Link.Jab,Link.Uppercut},
 new[]{Link.Uppercut,Link.Slash,Link.Dive},
 new[]{Link.Fireball,Link.Storm},
 new[]{Link.Meteor,Link.GravityWell},
 new[]{Link.Galaxy,Link.Uppercut,Link.Dive},
 null,
 null,
 new[]{Link.Jab,Link.Back,Link.Spin},
 new[]{Link.Uppercut,Link.Dive,Link.Jab},
 new[]{Link.Jab,Link.Rift,Link.Jab},
 new[]{Link.Sun,Link.Fireball,Link.Meteor},
 new[]{Link.Uppercut,Link.Cloud},
 new[]{Link.Uppercut,Link.Slash,Link.Back},
 new[]{Link.Spin,Link.Jab,Link.Spin},
 new[]{Link.GravityWell,Link.Galaxy,Link.Meteor},
 new[]{Link.Ice,Link.Tide,Link.Frost},
 new[]{Link.Back,Link.Arc,Link.Uppercut},
 new[]{Link.Spin,Link.Fireball,Link.Lava},
 new[]{Link.Tide,Link.Whirlpool},
 new[]{Link.Rift,Link.Galaxy,Link.Back,Link.Jab},
 new[]{Link.Jab,Link.Uppercut,Link.Slash,Link.Rift,Link.Dive}};
readonly Link[] trail=new Link[5];
readonly int[] energy=new int[3],formHits=new int[3];
readonly string[] finals={"Heaven-Splitting Thunder","Eclipse Massacre","Heaven’s Judgment"},formsTitle={"Overcharged","Nightfall","Ascendant"};
readonly string[] districts={"Fallen Kingdom","Cursed Forest","Volcanic Depths","Frozen Empire","Celestial Realm","Abyssal Ocean","Shattered Reality","Divine Judgment","The Outer Gods"};
readonly string[] dangers={"No hazards","Poison on hit / heal on parry","Eruption on final hit / block","Frost delays heavy blows","Low gravity","Tides push on impact","Alternating time shifts","Bosses change stance","Reality shifts each phase"};
int Zone=>Enabled(7)?Mathf.Min(8,floor/10):-1;
int Reality=>Zone==8?1+(floor+round+form)%7:Zone;
float DelayBeat=>Reality==3&&strike%2==1?.21f:0;
int shields,parryString,secretId,poison,echoForce,slowHits,ultimate=-1,scarCount;
float secretAt=-20,echoAt,teleportAt,dodgeAt,recoveryAt,shellAt,entry,clash,ultTime,castAt,heavyAt,soulAt;
bool raised,soulSpent,evolved;
string proclamation="";
float noticeAt;
float ExtraPace=>phase==Phase.Warn&&slowHits>0?.78f:phase==Phase.Warn&&Reality==6?(strike%2==0?.89f:1.09f):1;
void Say(string text){proclamation=text;noticeAt=clock;}
void NewRoute(){styleLast=Link.None;impactStep=-1;lastEcho=Link.None;System.Array.Clear(trail,0,5);echoForce=0;secretId=-1;}
void ResetShell(){shields=Enabled(1)?3+floor/25:0;}
void ResetEternity(){ResetStyle();
 ResetShell();NewRoute();extraRequest=-1;raised=soulSpent=replaying=evolved=false;
 entry=(Enabled(9)&&floor%5==4||Enabled(16)&&(floor+Actor)%7==3)?1.4f:0;
 clash=ultTime=0;ultimate=-1;poison=parryString=slowHits=scarCount=framesKept=0;
 echoAt=teleportAt=dodgeAt=recoveryAt=shellAt=noticeAt=secretAt=castAt=heavyAt=soulAt=-100;
 for(int i=0;i<3;i++)energy[i]=formHits[i]=0;
}
int MatchSecret(Link l){
 for(int i=0;i<4;i++)trail[i]=trail[i+1];trail[4]=l;
 for(int i=0;i<recipes.Length;i++){
 var a=recipes[i];if(a==null)continue;bool ok=true;
 for(int j=0;j<a.Length;j++)if(trail[5-a.Length+j]!=a[j])ok=false;
 if(ok)return i;}
 if(trail[0]==Link.None)return -1;
 for(int i=0;i<5;i++)for(int j=i+1;j<5;j++)if(trail[i]==trail[j])return -1;
 return 5;
}
void Discover(int index,ref int power){
 if(index<0)return;
 secretAt=heavyAt=clock;secretId=index;power+=32+(index<7?index*5:recipes[index].Length*6)+floor;
 if((vault.known&(1<<index))==0){vault.known|=1<<index;StoreHall();}
 Tone(14);Say(secrets[index]);
 if(impactLevel==2)CueImpact(SecretHue(index));
}
bool TrainMove(int h,Link l){
 if(!Enabled(8)||l==Link.None)return false;
 int[] counts=Martial(l)?vault.martialUses:vault.uses;
 int idx=MasteryIndex(h,l);
 if(runKind==0&&!practice){counts[idx]++;unsavedMove=true;if(counts[idx]==30)StoreHall();}
 return counts[idx]>=30;
}
void ExpansionHit(ref int power,Link l){
 int h=profile;
 if(Enabled(11)||Enabled(5)||Enabled(6))energy[h]=Mathf.Min(12,energy[h]+1+(h==0&&step%4==0?1:0));
 evolved=false;
 if(Enabled(8)){
 if(Passive(h,4))Mend(2);
 if(l!=Link.None){
 evolved=TrainMove(h,l);
 if(evolved){power+=9;castAt=clock;}
 }
 if(h==0)power+=(l==Link.Rift?10*Node(0,1):l==Link.Storm||l==Link.Arc||l==Link.Cloud?6*Node(0,0):0);
 if(h==1)miraHP=Mathf.Min(MiraCap,miraHP+2*Node(1,0));
 if(h==2){Mend(2*Node(2,0));power+=5*Node(2,1);}
 }
 if(runKind==5){power+=runPower;if((rogueBits&32)!=0&&step%3==0){power+=17;castAt=clock;}if((rogueBits&64)!=0)Mend(3);}
 if(Enabled(6)){
 if(h==0){power+=energy[h];if(l==Link.Rift||step%6==0){teleportAt=clock;power+=14;}}
 if(h==1){
 int prev=echoForce;echoForce=power/3;
 if(prev>0){power+=prev+Node(1,1)*5;echoAt=clock;echoPose=lastEcho;}
 lastEcho=l;
 if(step%5==0)slowHits=2+Node(1,2);}
 if(h==2&&step%3==0){Mend(5);castAt=clock;}
 }
 if(formHits[h]>0){
 formHits[h]--;power+=Mathf.Max(8,power/4);
 if(h==0){charge=Mathf.Min(ChargeLimit,charge+1);castAt=clock;}
 if(h==1){echoAt=clock;miraHP=Mathf.Min(MiraCap,miraHP+4);}
 if(h==2){Mend(6);ward=true;}}
 bool heavy=fourth||l==Link.Dive||l==Link.Uppercut||MagicBeat(l)||l==Link.Meteor;
 if(heavy){heavyAt=clock;if(l==Link.Dive||l==Link.Meteor)Crater();}
 if(Enabled(1)){
 if(shields==0)power+=power/5;
 else if(heavy&&--shields==0){shellAt=clock;Say("Armor shattered");Smack(true);}}
 if(Enabled(0)&&l!=Link.None)Discover(MatchSecret(l),ref power);
}
void PerfectDefense(ref int counter){perfectRun++;RateStyle(3);
 if(Enabled(0)&&++parryString%3==0)Discover(6,ref counter);
 if(Reality==1){Mend(7);poison=0;}
 if(Enabled(20)&&volley&&strike+1==Wave){beamBeat=1;beamClock=0;}
 else if(Enabled(4)&&strike+1==Wave&&(Tech>=0||volley||currentBlow==aiD||currentBlow==aiK)){clash=.9f;}
}
void Resurrect(){if(Alone)return;
 if(!Enabled(6)||!radiant||raised||hp>0&&miraHP>0||hp+miraHP==0)return;
 raised=true;float rate=.45f+.15f*Node(2,2);
 if(hp==0)hp=Mathf.CeilToInt(KaiCap*rate);else miraHP=Mathf.CeilToInt(MiraCap*rate);
 Say("Lightweaver   /   Resurrection");castAt=clock;Tone(15);
}
void WorldTurn(){
 if(Reality==1)Mend(3);
 if(Reality==7){changeTime=.86f;changeText="Ascended stance   /   "+signature[Active];}
}
int ExtraDefense(int n,bool block){
 if(Reality==1&&!block)poison=3;
 if(poison>0){poison--;n+=3;}
 if(Reality==2&&strike+1==Wave){Crater();if(!block)n+=12;}
 if(Reality==5)pushSpeed-=block?35:195;
 if(Reality==7&&!block&&round%2==0)n+=5;
 if(runKind==5)n=Mathf.Max(1,n-runWard);
 return n;
}
bool TryEvade()=>Enabled(3)&&clock-dodgeAt<=.14f&&Mathf.Abs(t-Impact-(clock-dodgeAt))<=.102f&&parry<=0;
string SoulTrait(int id)=>new[]{"Heal","Restore KI","Ignite","Ward","Double force"}[schools[id]%5];
void CastSoul(){
 int id=vault.soul,k=schools[id]%5;soulSpent=true;soulAt=clock;
 int power=45+id+cleared;
 if(k==0)Mend(20);if(k==1)charge=Mathf.Min(60,charge+8);if(k==2)burn=4;if(k==3)ward=true;if(k==4)power*=2;
 Say(signature[id]);Hurt(power,signature[id]);Smack(true);
}
bool ExpansionTick(Keyboard k){
 if(phase==Phase.End)return false;
 if(runKind==4&&PressExtra(5)&&framesKept>0){replaying=true;frameBack=0;return true;}
 if(entry>0){entry-=BattleDelta;if(k!=null&&k.spaceKey.wasPressedThisFrame)entry=0;return true;}
 if(ultimate>=0){
 ultTime+=BattleDelta*AttackSpeed;clock+=BattleDelta*AttackSpeed;
 if(ultTime>=1.82f){
 int h=ultimate;ultimate=-1;heavyAt=clock;Smack(true);CueImpact(jobColors[h]);Hurt(160+cleared*4+Atk(h)*4,finals[h]);if(boss>0)Rest(finals[h],true);}
 return true;}
 if(beamBeat>0){BeamTick();return true;}
 if(clash>0){
 clash-=BattleDelta;
 if(clash<=0)Say("Clash missed");
 if(InputDown(binds[8])){
 if(Mathf.Abs(clash-.16f)<.105f){charge=Mathf.Min(ChargeLimit,charge+5);Say("Clash won   +5 KI");Hurt(45+floor,"CLASH");Smack(true);}else Say("Clash missed");
 clash=0;}
 return true;}
 if(phase==Phase.Pick){
 int h=Actor;
 int request=extraRequest;extraRequest=-1;
 if(Enabled(11)&&energy[h]>=12&&(request==2||PressExtra(2))){expanded=false;ultimate=h;ultTime=0;energy[h]=0;Tone(13);return true;}
 if(Enabled(5)&&energy[h]>=6&&formHits[h]==0&&(request==3||PressExtra(3))){energy[h]-=6;formHits[h]=8+(h==0?2*Node(0,2):0);Say(formsTitle[h]);Tone(12);return true;}
 if(Enabled(8)&&vault.soul>=0&&!soulSpent&&(request==4||PressExtra(4))){CastSoul();return true;}
 }
 if(phase==Phase.Warn&&freeze<=0&&Enabled(3)&&PressExtra(0)&&clock-dodgeAt>.36f&&t>=Impact-.12f)dodgeAt=clock;
 if(Enabled(2)&&(phase==Phase.Rest||phase==Phase.Warn)&&juggleY>7&&Mathf.Abs(juggleV)<100&&clock-recoveryAt>.48f&&PressExtra(1)){
 juggleV=-115;recoveryAt=clock;ward=true;pushSpeed=0;Say("Air recovery");Tone(9);}
 return false;
}
const string mint="79F3BB",orchid="D8A0FF",coral="FF987B";
int pinned=-1;
string SuggestedStarter(int id){
 int slot=id==2?1:0;
 return (profile==0?arts[slot]:profile==1?oldArts[slot]:clericArts[slot])+"  ["+KeyName(12+slot)+"]";
}
string SecretHue(int id){
 var a=recipes[id];return a==null?id==6?blue:orchid:Shade(ClassOf(a[a.Length-1]));
}
void OpenCodex(){
 int hero=page==Page.Loadout?profile:0;
 OpenHall();tab=5;UseProfile(hero);
}
bool RouteReady(int id){
 var a=recipes[id];if(a==null)return true;
 foreach(Link l in a)if(!Equipped(l))return false;
 return true;
}
void FitRoute(){
 var a=recipes[recipe];if(a==null)return;
 foreach(Link l in a){
 if(Equipped(l))continue;
 if(MagicBeat(l)){rune=l;continue;}
 for(int i=kit.Length-1;i>=0;i--){
 if(i==super||System.Array.IndexOf(a,kit[i])>=0)continue;
 kit[i]=l;break;}
 }
 SaveLoadout();hallMessage="Equipped for "+heroNames[profile]+". Slot bindings are unchanged.";
}
void Codex(){
 int first=recipe/7*7;
 for(int i=0;i<3;i++){
 int h=i;
 Card(55+i*96,125,91,34,(1+i*7)+"–"+(7+i*7),first==i*7?gold:"ACA6C4",()=>{recipe=h*7;hallMessage="";});
 Card(367+i*178,125,172,34,h==2?"Cleric":heroNames[h],profile==h?jobColors[h]:"ADA4C0",()=>{UseProfile(h);hallMessage="";});}
 for(int i=0;i<7;i++){
 int id=first+i,y=168+i*44;bool known=(vault.known&(1<<id))!=0;
 string tone=SecretHue(id);
 if(Button(new Rect(55,y,282,39),"",id==recipe?white:"5F526E")){recipe=id;hallMessage="";}
 Stripe(57,y+2,278,35,tone,id==recipe?.26f:.035f);
 Box(56,y+1,5,37,tone);
 Txt(known?"OK":(id+1).ToString("00"),62,y+5,37,13,known?mint:tone);
 Txt(secrets[id],100,y+4,232,16,id==recipe?white:tone);
 }
 var route=recipes[recipe];bool show=(vault.known&(1<<recipe))!=0;
 if(route==null)Txt(secrets[recipe],360,168,537,21,SecretHue(recipe));
 else{
 Txt(secrets[recipe],365,168,261,19,SecretHue(recipe));
 Txt("Start  /  "+SuggestedStarter(recipe),633,170,263,15,gold);}
 if(route==null){
 Txt(recipe==5?"Land five different moves in a row after your starter.":"Perfect parry three times in a row with "+KeyName(8)+".",355,228,548,16,white);
 }else{
 int w=530/route.Length;
 for(int j=0;j<route.Length;j++){
 Link l=route[j];int i=SlotOf(l),x=368+j*w;
 string c=i<0?coral:SlotInk(i);
 Box(x,209,w-6,76,"121025");Box(x,209,w-6,3,c);
 Txt((j+1)+"   "+linkNames[(int)l],x+1,214,w-8,14,c);
 Txt(i<0?"Missing":(i==6?"Element":"Slot "+(i+1))+"   "+SlotKey(i),x+1,237,w-8,14,white);
 Txt(l==Link.Cloud?"Air • 8 KI":l==Link.Storm?"Ground • 8 KI":MagicBeat(l)?"8 KI":l==Link.Slash?"Air only":ClassOf(l).ToString(),x+1,258,w-8,11,c);
 }}
 if(show)DrawReplayCard(recipe);
 else Txt("Land it to see the replay",361,310,225,14,"CFBBD9");
 if(Button(new Rect(590,295,302,35),Enabled(0)?"Secret combos   ON":"Enable secret combos",Enabled(0)?mint:coral)){
 vault.rules^=1;StoreHall();hallMessage="";}
 if(route!=null){
 if(!RouteReady(recipe)){if(Button(new Rect(590,338,302,36),"Equip missing moves",coral))FitRoute();}
 else if(Button(new Rect(590,338,302,36),pinned==recipe?"Unpin battle guide":Enabled(0)?"Pin battle guide":"Enable & pin guide",blue)){
 pinned=pinned==recipe?-1:recipe;PlayerPrefs.SetInt(EKey+"pinned",pinned);if(pinned>=0)vault.rules|=1;StoreHall();hallMessage=pinned<0?"Guide removed.":"Guide pinned for compatible loadouts.";}}
 else Txt(recipe==5?"Mix any five distinct links.":"A block resets the streak.",585,341,314,14,white);
 if(Button(new Rect(370,386,100,35),"Slots",blue)){moveTab=0;page=Page.Loadout;}
 Txt(study==12?"30 grabs grant +2 per hit":"30 uses grant +9 power",475,388,416,14,gold);
 if(Button(new Rect(370,431,45,38),"<",gold))study=study==1?linkNames.Length-1:study-1;
 if(Button(new Rect(849,431,45,38),">",gold))study=study==linkNames.Length-1?1:study+1;
 Txt(linkNames[study]+"    Kai "+Mastery(0,study)+"   Mira "+Mastery(1,study)+"   Cleric "+Mastery(2,study),417,436,430,14,white);
}
void RouteHint(){
 if(pinned<0||!Enabled(0)||!RouteReady(pinned))return;
 if(phase==Phase.Pick&&!expanded){
 Stripe(240,349,480,34,dark,.91f);
 Txt(secrets[pinned]+"    /    Start with "+SuggestedStarter(pinned),245,351,470,16,gold);
 return;}
 if(phase!=Phase.Chain||AutoRush)return;
 var route=recipes[pinned];
 int done=route.Length-1;
 for(;done>0;done--){
 bool ok=true;
 for(int j=0;j<done;j++)if(trail[5-done+j]!=route[j])ok=false;
 if(ok)break;}
 Link next=route[done];int i=SlotOf(next);
 Box(164,350,632,33,"100E24");Box(164,350,5,33,SlotInk(i));
 Txt(secrets[pinned]+"    "+(done+1)+"/"+route.Length,171,352,255,16,SecretHue(pinned));
 Txt(Opening?"Land your starter":linkNames[(int)next]+"   /   "+(Available(next)?SlotKey(i):MagicBeat(next)&&charge<8?"Need 8 KI":LinkHint(next)),432,352,358,16,SlotInk(i));
}
}
