using UnityEngine;
public partial class CinderDuel {
 readonly Link[] kit={Link.Uppercut,Link.Dive,Link.Jab,Link.Spin,Link.Grab,Link.Back};
 readonly string[] linkNames={"","Uppercut","Down kick","Jab","Sky slash","Lightning","Spin kick","Rift chase","Thunderhead","Magma spire","Maelstrom","Frost lance","Grab","Punch Back","Fireball","Meteor Shower","Galaxy Wave","Arc Chain","Ice Shards","Solar Disc","Gravity Well","Tidal Dragon",
 "Dragon Suplex","Flash Step","Axe Kick","Rising Knee","Machine Gun Fists","Gravity Throw","Shadow Barrage","Earth Splitter","Spiral Drill","Dragon Rush"};

 int kitSlot;
 Link rune=Link.Lava;
 readonly int[] preset={1,2,3,4,5};
 string GripName(int n)=>gripNames[preset[n]];
 int SlotAction(int i)=>i==kit.Length?ElementInput:i+1;
 Link SlotMove(int i)=>i==kit.Length?rune:kit[i];
 int SlotOf(Link l)=>l==rune?kit.Length:System.Array.IndexOf(kit,l);
 string SlotKey(int i)=>KeyName(SlotAction(i));
 string LinkKey(Link l)=>SlotOf(l)<0?"Equip":SlotKey(SlotOf(l));
 Link SlotPress(){
 for(int i=0;i<=kit.Length;i++)if(InputDown(binds[SlotAction(i)])&&Available(SlotMove(i)))return SlotMove(i);
 return Link.None;
 }
 readonly string[] slotPalette={"7EF5BB","8FCEFF","FFDB76","F8A2D5","C0A1FF","FF9970","56F0FF"};
 string SlotInk(int i)=>slotPalette[i];
 void KeyBadge(int x,int y,int w,int h,string text,string shade){
 Box(x,y+2,w,h,"090B1A");Box(x,y,w,h,shade);Box(x+2,y+2,w-4,h-4,"131125");
 Stripe(x+2,y+2,w-4,h-4,shade,.15f);Txt(text,x+2,y+h*.5f-13,w-4,15,white);
 }
  bool Equipped(Link l)=>l==rune||System.Array.IndexOf(kit,l)>=0;
 string LinkColor(Link l)=>l==Link.Grab?"FF9377":MagicBeat(l)?"57F5FF":"FFCC4A";
 string LinkHint(Link l)=>l==Link.Grab?"Every 5 hits":AirLink(l)||l==Link.Cloud?"Air only":l==Link.Storm?"Ground only":MagicBeat(l)?"Element":"Physical";
 bool Available(Link l)=>Equipped(l)&&(!MagicBeat(l)||charge>=CastCost)&&(l!=Link.Grab||step>=nextGrab)&&(!AirLink(l)&&l!=Link.Cloud||InSky)&&(l!=Link.Storm||!InSky);
 void LoadKit(){LoadPools();
 for(int i=0;i<preset.Length;i++)preset[i]=Mathf.Clamp(PlayerPrefs.GetInt(ProfileKey+"grab"+i,i+1),1,5);
 int n=PlayerPrefs.GetInt(ProfileKey+"element",0);
 bool savedRune=n>0&&n<linkNames.Length&&MagicBeat((Link)n);
 if(savedRune)rune=(Link)n;
 int count=0;
 var saved=new Link[kit.Length];
 for(int i=0;i<kit.Length;i++){
 int id=PlayerPrefs.GetInt(ProfileKey+"link"+i,0);
 if(id<=0||id>=linkNames.Length)continue;
 Link l=(Link)id;
 if(MagicBeat(l)){if(!savedRune){rune=l;savedRune=true;}continue;}
 if(System.Array.IndexOf(saved,l)<0)saved[count++]=l;}
 if(count==5&&System.Array.IndexOf(saved,Link.Back)<0)saved[count++]=Link.Back;
 foreach(var l in kit)if(count<kit.Length&&System.Array.IndexOf(saved,l)<0)saved[count++]=l;
 saved.CopyTo(kit,0);
 }
 void SaveLoadout(){
 for(int i=0;i<kit.Length;i++)PlayerPrefs.SetInt(ProfileKey+"link"+i,(int)kit[i]);
 for(int i=0;i<preset.Length;i++)PlayerPrefs.SetInt(ProfileKey+"grab"+i,preset[i]);
 PlayerPrefs.SetInt(ProfileKey+"element",(int)rune);PlayerPrefs.Save();
 }
 void EquipLink(Link l){
 if(page!=Page.Loadout)return;
 if(MagicBeat(l))rune=l;
 else{
 int old=System.Array.IndexOf(kit,l);
 if(old>=0)kit[old]=kit[kitSlot];
 kit[kitSlot]=l;kitSlot=(kitSlot+1)%kit.Length;}
 SaveLoadout();
 }
 void KitMenu(){
 for(int j=0;j<3;j++){int h=j;Card(65+j*280,38,265,36,heroNames[h],profile==h?jobColors[h]:"93859F",()=>UseProfile(h));}
 Txt("Choose a slot, then a move. Keys are shared by all heroes.",61,76,836,15,white);
 for(int i=0;i<=kit.Length;i++){
 int x=65+i*119;Link l=SlotMove(i);
 string col=SlotInk(i);bool selected=moveTab==2?i==6:i==kitSlot;
 if(Button(new Rect(x,106,113,51),"",selected?white:col)){if(i==kit.Length)moveTab=2;else{kitSlot=i;if(moveTab==2)moveTab=0;}}
 Stripe(x+2,108,109,47,col,selected?.26f:.055f);
 Txt((super==i?"S+ ":"")+(i==6?"KI":"#"+(i+1)),x+3,107,39,12,col);
 KeyBadge(x+44,109,65,22,SlotKey(i),col);
 Txt(linkNames[(int)l],x+2,130,109,14,white);
 if(selected)Box(x,156,113,5,white);}
 BrowseMoves();
 Txt("GRAB",55,373,120,16,gold);
 Txt("Click to cycle",55,392,120,11,white);
 for(int i=0;i<preset.Length;i++){
 int n=i;Card(178+144*i,371,139,41,(i+1)+"  "+GripName(i),gripColors[preset[i]],()=>{preset[n]=preset[n]%5+1;SaveLoadout();});}

 Card(65,455,126,40,"Classes",gold,()=>page=Page.Schools);
 Card(197,455,167,40,"Follow-ups","FFB192",()=>page=Page.Follow);
 Card(370,455,172,40,"Secret combos","E3AAFF",OpenCodex);
 Card(548,455,98,40,"Keys",blue,OpenKeys);
 Card(652,455,126,40,"Heroes","86E8BD",()=>page=Page.Heroes);
 Card(784,455,110,40,"Done",white,()=>page=Page.Title);
 }
 void ComboSlots(){
 RouteHint();
 for(int i=0;i<=kit.Length;i++){
 Link l=i==kit.Length?rune:kit[i];int x=7+135*i;bool ok=Available(l);
 string color=ok?SlotInk(i):"9489A5";
 var area=new Rect(x,431,133,62);
 if(area.Contains(Event.current.mousePosition)){
 Stripe(167,351,626,32,dark,.92f);
 Txt(MoveInfo(l),171,354,618,14,white);}
 if(Button(area,"",color)&&ok)clickLink=l;
 bool ready=repeatsInChain[(int)l]%4==3;
 Stripe(x+2,433,129,53,color,ready?.26f:ok?.1f:.02f);
 KeyBadge(x+5,436,44,24,SlotKey(i),color);
 Txt((super==i?"S+ ":"")+(i==6?"Element":"Slot "+(i+1)),x+51,435,78,12,color);
 string hint=l==Link.Grab&&!ok?(nextGrab-step)+" hits left":i==kit.Length&&charge<CastCost?"Need 8 KI":LinkHint(l);
 Txt(!ok?hint:ready?superTitles[(int)l]:linkNames[(int)l],x+3,459,127,15,ready&&ok?gold:ok?white:color);
 if(ready&&ok)Box(x+1,432,131,3,gold);
 MoveTicks(l,x);
 }}
 bool grabbing,gripContact;
 int nextGrab=5,gripHits,gripMove;
 float gripTime;
 void ResetGrip(){grabbing=false;nextGrab=5;gripHits=gripMove=0;gripTime=0;}
 void StartGrip(){
 CountMove(Link.Grab);evolved=TrainMove(profile,Link.Grab);if(evolved)castAt=clock;
 if(profile==1)miraHP=Mathf.Min(MiraCap,miraHP+4);if(profile==2)Mend(3);
 ResetGrip();gripContact=false;gripMove=preset[0];grabbing=true;nextGrab=step+5;
 queued=false;clickLink=choice=Link.None;
 chase=chaseStart=drift-push;driftSpeed=pushSpeed=0;Tone(7);
 }
 void ReleaseGrip(){
 grabbing=false;previousLink=Link.Jab;recent=lastRoute=-1;
 driftSpeed=Enabled(13)?740:335;rise=Enabled(13)?580:heightBoss>0?180:95;launched=true;SuperContact();
 Enter(Phase.Chain,.73f*Tempo+.08f);
 }
 const float GripBeat=.083f;
 void GripTick(float dt){
 if(Enabled(13)&&heightBoss<12)worldX=Mathf.Min(EastLimit,worldX+dt*380);
 gripTime+=dt;
 while(grabbing){
 if(!gripContact)gripMove=preset[gripHits];
 if(!gripContact&&gripTime>=.038f){
 gripContact=true;
 int n=gripHits++;flash=.18f;fx=.12f;impactDir=1;Smack(gripMove==2);
 Hurt(Mathf.Max(1,Mathf.RoundToInt(((gripMove==2?5:4)+(profile==0?1:0)+(evolved?2:0))*Bonus*(boosted?1.15f:1)*(fourth?1.75f:1))),GripName(n));
 if(cinema||!grabbing)return;
 }
 if(gripTime<GripBeat)return;
 gripTime-=GripBeat;gripContact=false;
 if(gripHits==preset.Length){ReleaseGrip();return;}
 }}
 void GripBar(){
 Txt("GRAB   "+gripHits+" / 5",9,444,166,19,gold);
 for(int i=0;i<preset.Length;i++){
 int x=179+154*i;
 string color=i<gripHits?gripColors[preset[i]]:"857493";
 Panel(x,438,149,47,color);Txt(GripName(i),x,446,149,17,color);}
 }
 void DrawGrip(float x,float y,float size,bool mira){
 float q=Ease(0,.038f,gripTime)*(1-Ease(.038f,GripBeat,gripTime));
 if(PoseStrike(PartyArt(mira),gripMove>=3?Motion.Cast:Motion.Jab,q,x,y,size,1,heightBoss<10)){
 GripSpark(x+22*size,y-26*size,q);return;}
 int hold=mira?70:16;
 float dx=gripMove==2?13*q:3*q;
 DrawMotion(hold,mira?(radiant?(gripMove>=3?90:85):66):gripMove==2?2:17,q,(x+dx)*2,(y-3*q)*2,size,1,gripMove==2?q*.28f:0);
 // Anchor the gripping hand while the striking shoulder and helmet advance.
 float wrist=x+19*size,collar=y-(27+Rank*.5f)*size;
 string edge=mira?"92E8FF":"FFAF64";
 Limb(x+(4+dx*.45f)*size,y-26*size,x+11*size,collar+5,2,"352539",edge);
 Limb(x+11*size,collar+5,wrist,collar,2,"221B32",edge);
 O(wrist,collar,4,3,dark);O(wrist,collar,3,2,"775269");
 for(int i=-1;i<=1;i++)L(wrist+i*2,collar-2,wrist+i*2+1,collar,0,edge);
 GripSpark(wrist+4,collar,q);
 if(q>.6f)for(int i=-1;i<=1;i++)L(wrist+2,collar-3,wrist+8+i*4,collar-12+i*3,0,white);
 }
}
