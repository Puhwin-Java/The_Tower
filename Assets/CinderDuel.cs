using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public partial class CinderDuel : MonoBehaviour {
 enum Phase { Pick, Chain, Duet, Slam, Warn, Rest, End }
 Phase phase;
 int hp=120,boss=350,round=1,move,step,heat,burn,enemy,strike,prev=-1;
 float t,span,parry=-1,cool,flash,ouch,fx,guard,clock;
 bool held,drag;
 string note="Choose an art to begin",effect="";

 float Ramp=>Mathf.Clamp01(step/Mathf.Max(1,(runKind==4?20:MaxChain)-1f));
 const float AttackSpeed=1.05f;
 float AttackClock=>phase==Phase.Chain||phase==Phase.Warn||phase==Phase.Duet||phase==Phase.Slam?AttackSpeed:1f;
 float Tempo=>(1-.36f*Ramp)*Pace;
 float ComboPower=>1+.05f*Mathf.Max(0,step-1)+(step==MaxChain?.05f:0);
 int Tier=>Mathf.Min(5,step/4);
 readonly string[] elements={"CHARGE","VOLT","FIRE","TIDE","BLAST","SUPERNOVA"};
 readonly string[] hues={"A6AED2","AC92FF","FF8550","4CE5FF","FFCE53","FF78AF"};
 void Infuse(ref int power){
 switch(Tier){
 case 1:power+=3;break;
 case 2:burn=Mathf.Max(burn,2);break;
 case 3:
 if(MiraTurnAtHit)miraHP=Mathf.Min(MiraCap,miraHP+3);
 else hp=Mathf.Min(KaiCap,hp+3);
 break;
 case 4:power+=6;break;
 case 5:power+=15;break;
 }
 }
 bool MiraTurnAtHit=>Team?step%2==0:miraActive;
 enum Link { None,Uppercut,Dive,Jab,Slash,Storm,Spin,Rift,Cloud,Lava,Whirlpool,Frost,Grab,Back,Fireball,Meteor,Galaxy,Arc,Ice,Sun,GravityWell,Tide,Suplex,FlashStep,Axe,Knee,Fists,Throw,Shadows,Splitter,Drill,Rush }
 Link choice,clickLink,previousLink;

 static bool Elemental(Link link)=>(int)link>=(int)Link.Cloud&&(int)link<=(int)Link.Frost;
 static string ElementName(Link link)=>link==Link.Cloud?"THUNDERHEAD":link==Link.Lava?"MAGMA SPIRE":link==Link.Whirlpool?"MAELSTROM":"FROST LANCE";
 float contactTime,worldX;
 int lastRoute=-1;
 bool InSky=>launched&&heightBoss>12;
 float WindTime=>Tempo*(Shot(choice)?.082f:Elemental(choice)?.26f:choice==Link.Spin?.23f:choice==Link.Rift?.19f:choice==Link.Storm?.24f:choice==Link.Slash?.18f:.14f);
 float Release=>choice==Link.None?0:Ease(contactTime-WindTime,contactTime,t);
 int BranchRoute=>choice==Link.Back?5:choice==Link.Cloud?14:choice==Link.Lava?6:choice==Link.Whirlpool?2:choice==Link.Frost?8:choice==Link.Spin?2:choice==Link.Rift?0:choice==Link.Slash?13:choice==Link.Storm?14:choice==Link.Uppercut?6:choice==Link.Dive?10:move==0||move==5?8:step%3==0?9:5;
 string[] arts={"Stormstep","Foxfire","Caldera","Skybreak","Twin Flare","Star Relay","Bloodrose","Frost Veil","Ember Waltz","Moonfall"}, attacks={"Moon cleave","Twin rush","Falling star"};
 string[] desc={"Flash launch  /  Sky slash adds 16 damage","Ignite sweep  /  Lightning detonates burn for +19","Quake stomp  /  Uppercut adds 21 damage","High kick  /  Down kick adds 20 damage","Team  /  Vary hits for +6 on even strikes","Team  /  High launch and +8 on sky slashes","Bloodrose  /  Drain 4 HP per hit","Freeze guard  /  3 hits halve incoming damage","Burning dance  /  +12 on spin kicks","Lunar launch  /  +14 on down kicks"};
 string[] ink={"64E6FF","FF885C","FFCB56","D4A2FF","FF91BB","83FFDB","FF7792","85DAFF","FFA55B","C7A2FF"};
 int[] dmg={8,10,14,9,12,12,11,15,9,10};
 bool Team=>move==4||move==5;
 int miraHP=105;
 bool guardedAtContact,miraActive,ward,mouseBlock,clickStrike,clickParry;
 bool Both=>hp>0&&miraHP>0;
 string Hero=>miraActive?Partner:"Kai";
 int Art(int slot)=>miraActive&&slot<4?slot+6:slot;
 void Swap(){
 if(mode!=0||phase!=Phase.Pick||!Both)return;
 miraActive=!miraActive;UseProfile(Actor);drag=false;recent=-1;Tone(7);}
 // Each slot remembers the previous chain until the new hit replaces it.
 readonly int[] routeHistory=new int[ChainCeiling],routeRepeats=new int[ChainCeiling];
 int routeLength,priorLength,repeatRun;
 bool sameRoute;
 int damageRate=100;
 void RecordHit(){
 int at=(step-1)%ChainCeiling;
 if(at==0){priorLength=routeLength;sameRoute=true;repeatRun=0;}
 int id=at==0?(gateArt?301:counterChain?200+move:skill>=0?100+skill:50+move):(int)choice;
 sameRoute=sameRoute&&at<priorLength&&routeHistory[at]==id;
 routeRepeats[at]=sameRoute?Mathf.Min(4,routeRepeats[at]+1):0;
 repeatRun=at>0&&routeHistory[at-1]==id?Mathf.Min(4,repeatRun+1):0;
 routeHistory[at]=id;routeLength=step;
 int penalty=Mathf.Max(repeatRun,routeRepeats[at]);
 damageRate=counterChain&&at==0?100:penalty==4?15:penalty==3?30:100-25*penalty;
 }
 readonly float[] starterTime={.87f,.76f,1.14f,.98f,.91f,1.06f,.82f,1.09f,.93f,1.03f};
 void StarterBonus(ref int power){
 if(skill>=0)return;
 if(move==0&&step==2&&choice==Link.Slash)power+=16;
 if(move==1&&step==2&&choice==Link.Storm){power+=19;burn=0;}
 if(move==2&&step==2&&choice==Link.Uppercut)power+=21;
 if(move==3&&step==2&&choice==Link.Dive)power+=20;
 if(move==4&&step>1&&repeatRun==0&&step%2==0)power+=6;
 if(move==5&&choice==Link.Slash)power+=8;
 if(move==8&&choice==Link.Spin)power+=12;
 if(move==9&&choice==Link.Dive)power+=14;
 }
 bool flawless,counterChain;
 float counterOrigin;
 void ResetFight(){ResetCelestial();ResetImpact();ResetEternity();shotEndTime=-10;shotContactFrame=-1;
 UseProfile(0);assisting=boosted=false;assistCount=0;powerAt=-10;payout="";
 ResetSupers();mode=extra=remaining=0;handoff=flipping=cinema=false;
 defenseAge=1;missAge=1;
 charge=practice?(refill?ChargeLimit:practiceCharge):0;instinct=false;below=breaking=false;descent=0;pattern=0;
 flawless=counterChain=false;
 routeLength=priorLength=repeatRun=0;damageRate=100;
 ClearSchools();burstKind=0;ResetGrip();strata=0;ResetArena();worldX=0;lastRoute=-1;previousLink=Link.None;enraged=volley=false;skill=-1;hp=KaiCap;miraHP=MiraCap;PrepareEncounter();round=1;move=step=enemy=strike=burn=0;prev=recent=-1;
 miraActive=expanded=drag=queued=held=ward=nextEnemy=mouseBlock=clickStrike=clickParry=false;
 freeze=flash=ouch=fx=parry=cool=guard=bloom=pan=trackY=tilt=shake=squash=0;
 zoom=CameraDistance(-38f);
 oldX=113;oldB=360;oldY=oldH=174;impactDir=facing=1;
 if(Alone){hp=0;miraActive=true;}
 praiseAge=10;note="Choose an art";Enter(Phase.Pick);PrepareRun();if(roomBattle>0&&(vault.treasure&2)!=0)charge=Mathf.Max(charge,15);Tone(6);}
 void OnApplicationFocus(bool focused){if(!focused)mouseBlock=clickStrike=clickParry=false;}
 float Window=>(runKind==6?.72f:1)*(.205f-.026f*heat)*(Team?.72f:1);
 float praiseAge=10;
 int praiseHits;
 bool Tandem=>Team&&step==MaxChain-1;
 bool MiraTurn=>Team&&!Tandem&&step%2==1;
 string[] grades={"OK","GOOD","GREAT","PERFECT","ULTRA PERFECT","LEGENDARY PERFECT","ULTRA KILLER PERFECT"};
 string[] shine={"B9D5FF","65FFD0","76E7FF","FFCE53","FFF1A2","91FFFF","FFDD57"};
 float Bonus=>1+.2f*heat;
 float Impact=>EnemyBeat+DelayBeat;
 Color C(string hex){if(!colors.TryGetValue(hex,out var c)){ColorUtility.TryParseHtmlString("#"+hex,out c);colors[hex]=c;}return c;}
 Dictionary<string,Color> colors=new Dictionary<string,Color>();
 AudioSource sound;
 AudioClip[] tones=new AudioClip[16];
 Texture2D vista;
 void Start(){
 if(!Object.FindFirstObjectByType<AudioListener>())gameObject.AddComponent<AudioListener>();
 }
 void Awake(){
 LoadPixelLab();LoadHeroMotions();
 ReadSaveIndex();
 battleZoom=Mathf.Clamp(PlayerPrefs.GetInt(ZoomPref,DefaultZoom),MinZoom,MaxZoom);
 sound=gameObject.AddComponent<AudioSource>();
 for(int i=0;i<tones.Length;i++){float[] a=new float[8000];float f=110*Mathf.Pow(2,i/4f);
 for(int j=0;j<a.Length;j++){float x=j/32000f;a[j]=.13f*Mathf.Exp(-17*x)*(Mathf.Sin(6.283f*f*x)+.32f*Mathf.Sign(Mathf.Sin(12.566f*f*x)));}
 tones[i]=AudioClip.Create("Bell",8000,1,32000,false);tones[i].SetData(a,0);}
 MakeAudio();Paint();LoadKai();LoadMira();LoadBlade();LoadRadiant();LoadHeroes();UseProfile(0);LoadKeys();LoadEternity();kaiIcon=Portrait(0);miraIcon=Portrait(64);BuildCave();RestoreTower();profile=-1;UseProfile(0);
 }
 AudioClip thud,crack;
 float freeze,altitude,enemyStride,enemyRun,enemyCoil,enemyAir,angleKick;
 int facing=1,impactDir=1;
 void MakeAudio(){
 var rng=new System.Random(57);
 AudioClip Clip(float low){
 float[] samples=new float[10584];
 float phaseSound=0;
 for(int i=0;i<samples.Length;i++){
 float sec=i/44100f;
 phaseSound+=6.283185f*(low+160*Mathf.Exp(-42*sec))/44100f;
 float noise=(float)rng.NextDouble()*2-1;
 samples[i]=.55f*Mathf.Sin(phaseSound)*Mathf.Exp(-20*sec)+.39f*noise*Mathf.Exp(-54*sec);}
 var clip=AudioClip.Create("Impact",samples.Length,1,44100,false);clip.SetData(samples,0);return clip;}
 thud=Clip(54);crack=Clip(97);}
 void Smack(bool heavy){sound.PlayOneShot(heavy?thud:crack);}
 void Tone(int i){sound.PlayOneShot(tones[i]);}
 void Enter(Phase p,float d=0){if(p==Phase.Pick){UseProfile(Actor);stringActive=false;salvo=false;turnDamage=numberIndex=0;System.Array.Clear(values,0,values.Length);}choice=clickLink=Link.None;contactTime=0;guardedAtContact=false;clickStrike=clickParry=false;if(p==Phase.Pick||p==Phase.Warn&&strike==0)ClearMotion();phase=p;t=0;span=d;}
 // Speeds are in arena pixels per second. Only successful hits add momentum.
 float Gravity=>Zone==4?980:1460;
 float heightBoss,rise,camRise,drift,driftSpeed,push,pushSpeed,chase,chaseStart,landing,flightTime;
 bool launched;
 void ClearMotion(){ClearJuggle();
 heightBoss=rise=camRise=drift=driftSpeed=push=pushSpeed=chase=chaseStart=landing=flightTime=0;
 launched=false;}
 void Strike(bool last){
 chaseStart=chase;
 if(choice==Link.Uppercut){if(below)GroundImpact(true);strata=0;below=false;breaking=false;}
 float force=choice==Link.Jab?1490:choice==Link.Dive?1250:choice==Link.Uppercut?400:340;
 if(!handoff&&step==1&&skill<0)force=move==1?1220:move==2?120:move==3?1140:move==4?1180:move==6?185:move==8?1090:force;
 if(choice==Link.Jab||choice==Link.Dive)impactDir=1;
 if(choice==Link.Back){impactDir=-1;force=2190;driftSpeed=0;}
 driftSpeed+=impactDir*force*(last?1.25f:1);
 pushSpeed-=impactDir*(last?125:70);
 if(Elemental(choice)){
 float lift=choice==Link.Lava?405:choice==Link.Whirlpool?183:choice==Link.Cloud?134:82;
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,lift));
 driftSpeed=impactDir*(choice==Link.Frost?790:choice==Link.Whirlpool?55:240);
 launched=true;flightTime=0;
 }else if(choice==Link.Spin||choice==Link.Rift){
 bool spin=choice==Link.Spin;
 driftSpeed=spin?(last?-1580:-1160):impactDir*155;
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,spin?134:185));
 launched=true;flightTime=0;
 }else if(choice==Link.Slash){
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,104));launched=true;
 }else if(choice==Link.Storm){
 heightBoss=0;rise=0;launched=breaking=false;landing=.24f;
 }else if(choice==Link.Uppercut||!handoff&&step==1&&(move==0||move==3||move==5||move==9)){
 rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,step==1?(move==5?900:move==9?720:move==3?450:565):470));
 launched=true;flightTime=0;
 }else if(choice==Link.Dive){
 ArmKick();if(kickFalling)rise=-Mathf.Max(1350,heightBoss*3.8f);
 }else if(heightBoss>10){rise=Mathf.Clamp(rise*.23f+186,-140,300);}
 else rise=last?305:move==2?218:98;
 }
 void PhysicsStep(float dt){JuggleTick(dt);StyleTravel(dt);
 // Analytic drag and constant acceleration keep impacts independent of render rate.
 float dragRate=heightBoss>0?6.5f:9;
 float decay=Mathf.Exp(-dragRate*dt);
 float travel=driftSpeed*(1-decay)/dragRate;driftSpeed*=decay;
 // Keep the displacement in the arena even after the camera catches up.
 
 float carry=travel*.88f;
 float before=worldX;worldX=Mathf.Clamp(worldX+carry,-2880,EastLimit);
 float shift=worldX-before;
 drift=Mathf.Clamp(drift+travel-shift,-75,110);push-=shift;
 if(phase==Phase.Rest||phase==Phase.End)push+=shift*.85f;
 decay=Mathf.Exp(-10*dt);push+=pushSpeed*(1-decay)/10;pushSpeed*=decay;
 fissureAge+=dt;
 landing=Mathf.Max(0,landing-dt);
 if(launched)flightTime+=dt;
 if(kickFalling||heightBoss>0||rise>0){
 float fallingGravity=Gravity*(HasMode(GalaxyBit)&&rise<=0&&!breaking?.52f:1);
 heightBoss+=rise*dt-.5f*fallingGravity*dt*dt;rise-=fallingGravity*dt;
 if(heightBoss<=0){
 if(kickFalling)LandKick();else if(breaking)BreakFloor();else if(rise< -380){landing=.32f;Smack(true);}
 heightBoss=rise=0;launched=false;}}
 if(phase==Phase.Chain){
 float catchUp=Ease(.11f,.87f,t/span);
 chase=Mathf.Lerp(chaseStart,drift-push,catchUp);}
 if(phase==Phase.Rest||phase==Phase.End){
 float reset=1-Mathf.Exp(-dt*Ease(.24f,.72f,t)*12);
 chase*=1-reset;push*=1-reset;drift*=1-reset;}
 float followTarget=Mathf.Max(0,heightBoss-58);
 camRise=Mathf.Lerp(camRise,followTarget,1-Mathf.Exp(-dt*13));
 camRise=Mathf.Clamp(camRise,Mathf.Max(0,heightBoss-77),Mathf.Max(0,heightBoss-27));
 descent=Mathf.MoveTowards(descent,below?1:0,dt*2.25f);
 if((phase==Phase.Warn||phase==Phase.Rest)&&juggleY>0)camRise=Mathf.Max(camRise,juggleY-31);
 altitude=Ease(5,245,camRise);
 }
 void Choose(int slot){if(phase!=Phase.Pick||slot>=4&&!Both)return;BeginChain(Art(slot),false);}
 void BeginChain(int i,bool counter){ResetCelestial();NewRoute();
 ResetSupers();traitCount=0;traitLink=Link.None;traitAt=-10;ClearSchools();UseProfile(Actor);ResetGrip();handoff=false;flipping=false;instinct=false;counterChain=counter;skill=-1;lastRoute=-1;previousLink=Link.None;recent=-1;ClearMotion();expanded=false;drag=false;queued=false;move=i;step=0;damageRate=100;praiseAge=10;nextEnemy=!counter;
 Enter(Phase.Chain,counter?.46f:starterTime[i]*Pace);
 if(counter){
 // The defender earns a free launch before the regular turn handoff.
 counterOrigin=volley?340:166;
 ward=held=mouseBlock=false;parry=cool=0;
 queued=true;contactTime=span;freeze=.055f;
 }else Tone(6+i);
 }
 void Hurt(int n,string label){if(runKind!=4&&(!practice||!lockBoss)){n=Mathf.Min(n,boss);boss-=n;}if(n>0)TrackDamage(n);flash=.32f;effect=label;
 if(boss==0&&NextOpponent())return;
 if(n>0)ImpactOnDamage(label);
 if(boss==0){beamBeat=0;clash=0;stringActive=false;grabbing=false;Award();cinema=true;film=0;freeze=0;finalLabel=label;SetExecution(label);Tone(14);}}
 const int SlamThreshold=15;
 const float KickContact=.31f;
 bool kickSent;
 float slamStartX,slamStartY,crashAge;
 int SlamDamage=>Mathf.RoundToInt((40+step+cleared)*Bonus)+slamExtra;
 void FinishChain(string message){
 mode=0;extra=0;handoff=false;flipping=true;
 if(step<SlamThreshold){Rest(message,!counterChain);return;}
 if(Team&&Both&&step>=20){StartDuet();return;}
 StartMeteor();
 }
 void StartMeteor(){
 // A final dive hands its stored stars to the finisher. Only one landing pays out.
 if(kickFalling){starBank=Mathf.Min(5,starBank+starReserve);starReserve=0;kickFalling=false;}
 slamExtra=0;
 Enter(Phase.Slam);
 kickSent=false;crashAge=-1;breaking=false;
 slamStartX=oldX+push+chase;slamStartY=oldY;
 driftSpeed*=.32f;
 rise=Mathf.Min(Mathf.Clamp(rise,400,530),Mathf.Sqrt(2*Gravity*Mathf.Max(0,SummitHeight-heightBoss)));
 launched=true;landing=0;impactDir=restFacing=1;recent=-1;
 Tone(12);
 }
 void AdvanceSlam(float dt){
 if(!kickSent){
 if(t<KickContact)return;
 kickSent=true;ArmKick();
 if(kickFalling)rise=-Mathf.Max(385,heightBoss*2.85f);driftSpeed=225;
 freeze=.064f;Smack(true);return;
 }
 if(launched)return;
 if(crashAge<0){
 crashAge=0;landing=.32f;freeze=.068f;fx=.34f;GroundImpact(false);
 oldX=360+drift-45;oldB=360+drift;oldY=oldH=174;
 push=pushSpeed=chase=chaseStart=drift=driftSpeed=0;
 Tone(4);Hurt(SlamDamage,"METEOR KICK");return;
 }
 crashAge+=dt;
 if(crashAge>.34f)Rest(step+" hits   /   Meteor Kick   +"+SlamDamage+" damage",!counterChain);
 }
 void DrawSlam(float x,float y,float u,float v,float size){
 float p=Mathf.Clamp01(t/KickContact);
 if(crashAge<0){
 float start=Ease(.36f,.94f,p);
 for(int j=0;j<15;j++){
 float d=j*2.4f;
 float xx=x+17-d*.64f,yy=y-8-d;
 if(start>.05f) L(xx,yy,xx-14*start,yy-21*start,0,j%3==0?white:"FF6537");
 }
 if(kickSent)for(int j=-3;j<=3;j++)
 L(u+j*5,v-17,u+j*6,v-60-5*Mathf.Abs(j),0,j%2==0?gold:"FF5E40");
 PoseStrike(PartyArt(miraActive),Motion.Dive,p,x,y,size,1,false);
 }else{
 float f=Mathf.Clamp01(crashAge/.34f);
 ShowHero(PartyArt(miraActive),Motion.Land,f,x,y,size,1);
 for(int i=0;i<54;i++){
 float a=i*2.4f,r=(1-(1-f)*(1-f))*(66+i%6*9);
 float dx=Mathf.Cos(a)*r,dy=Mathf.Sin(a)*r*.14f;
 O(u+dx,v+dy,3*(1-f),2*(1-f),i%3==0?white:gold);
 float h=(16+i%8*6)*Mathf.Sin(f*Mathf.PI);
 O(u+dx*.78f,v-h,2*(1-f),3*(1-f),i%2==0?"FF6734":"62435A");
 }
 }}
 void Rest(string msg,bool toEnemy){note=msg;nextEnemy=toEnemy;Enter(Phase.Rest,1.05f);}
 bool nextEnemy;
 void Update(){
 var k=Keyboard.current;StyleSound();ScoreTick();
 if(page!=Page.Pause)draggingSpeed=false;
 if(draggingZoom&&page!=Page.Pause){draggingZoom=false;PlayerPrefs.Save();}
 if(page!=Page.Battle){clock+=BattleDelta;MenuKeys(k);return;}
 if(replaying){PlaybackKeys(k);return;}
 if(k!=null&&k.escapeKey.wasPressedThisFrame){if(modeDrawer){modeDrawer=false;return;}page=Page.Pause;return;}
 if(k!=null&&InputDown(binds[10])){ResetFight();return;}
 if(cinema){FinalBlow();return;}
 if(modeDrawer&&phase==Phase.Pick)return;
 if(CanTag&&InputDown(binds[9]))tagRequested=true;
 if(ExpansionTick(k))return;
 if(Mouse.current==null||!Mouse.current.leftButton.isPressed)mouseBlock=false;
 if(phase==Phase.Warn&&k!=null&&InputDown(binds[8]))clickParry=true;
 float dt=BattleDelta*ExtraPace*AttackClock;if(freeze>0){freeze-=dt;return;}clock+=dt;
 if(groundBonusPending){groundBonusPending=false;PayLanding();if(cinema)return;}
 if(relayActive){RelayTick(dt);return;}
 if(Transit){if(gateTransit)GateTick(dt);else DepthTick(dt);return;}
 changeTime-=dt;praiseAge+=dt;if(!assisting&&!salvo&&!stringActive)t+=dt;if(phase!=Phase.Duet&&!assisting&&!grabbing&&!salvo&&!stringActive)PhysicsStep(dt);
 if(cinema||depthLeft>0)return;
 flash-=dt;ouch-=dt;fx-=dt;defenseAge+=dt;missAge+=dt;guard-=dt;cool-=dt;parry-=dt;
 held=mouseBlock||k!=null&&InputDown(binds[7],true);
 if(phase==Phase.End)return;
 if(phase==Phase.Duet){AdvanceDuet();return;}
 if(phase==Phase.Slam){AdvanceSlam(dt);return;}
 if(phase==Phase.Pick){
 if(runKind==4)charge=ChargeLimit;
 if(mode==0&&practice&&refill)charge=ChargeLimit;
 if(k==null)return;
 if(InputDown(binds[22])){ActivateMode();return;}
 if(InputDown(binds[11])&&charge>=10){Unleash();return;}
 if(InputDown(binds[9]))Swap();
 if(InputDown(binds[20]))heat=Mathf.Max(0,heat-1);
 if(InputDown(binds[21]))heat=Mathf.Min(5,heat+1);
 if(InputDown(binds[18]))Cast(0);else if(InputDown(binds[19]))Cast(1);else if(InputDown(binds[12]))Choose(0);else if(InputDown(binds[13]))Choose(1);else if(InputDown(binds[14]))Choose(2);else if(InputDown(binds[15]))Choose(3);else if(InputDown(binds[16]))Choose(4);else if(InputDown(binds[17]))Choose(5);return;}
 if(phase==Phase.Chain){
 if(assisting){AidTick(dt);return;}
 if(stringActive){AdvanceString(dt);return;}
 if(salvo){SalvoTick(dt);return;}
 if(grabbing){GripTick(dt);return;}
 if(extra!=0){ResolveExtra();return;}
 if(TryRelay())return;
 bool opener=Opening;
 bool automatic=AutoRush;
 if(automatic)k=null;
 bool tap=clickStrike||k!=null&&InputDown(binds[0]);clickStrike=false;
 Link input=clickLink;clickLink=Link.None;
 if(!opener&&!automatic&&input==Link.None)input=SlotPress();
 if(!opener&&input!=Link.None&&!Available(input))input=Link.None;
 bool pressed=opener?tap:input!=Link.None;
 if(relayGrace&&t<.14f*AttackSpeed)return;
 float timing=BeatWindow;
 float tappedAt=t;
 if(!queued&&pressed&&OnBeat(input,tappedAt)){
 relayGrace=false;queued=true;choice=opener?Link.None:input;
 contactTime=opener?span:Mathf.Max(Beat(MagicBeat(choice)),t+WindTime);}
 if(queued&&t<contactTime)return;
 if(queued&&choice==Link.Grab){PaySuper(choice);StartGrip();return;}
 if(!queued&&!pressed&&t<=Beat(true)+timing)return;
 if(!queued)relayGrace=false;
 if(!queued&&HasMode(RecoveryBit)){mode&=~RecoveryBit;StartExtra(4);return;}
 if(!queued){Miss();recent=-1;Tone(0);FinishChain(t<span?"Too early   /   Chain broken":"Missed contact   /   Chain broken");return;}
 recent=move>=6||MiraTurn?-1:opener?(skill>=0?skillRoutes[skill]:routes[move][0]):BranchRoute;
 lastRoute=recent;previousLink=choice;restFacing=choice==Link.Spin||choice==Link.Back?-1:facing;
 
 queued=false;step++;praiseHits=step;praiseAge=0;bool last=!automatic&&step==MaxChain;
 int power=(opener?dmg[move]:Shot(choice)?shotPower[ShotId(choice)]:Elemental(choice)?(Team?23:18):choice==Link.Spin?(Team?16:12):choice==Link.Rift?(Team?10:7):choice==Link.Storm?(Team?17:13):choice==Link.Slash?(Team?16:12):Team?12:choice==Link.Dive?10:choice==Link.Uppercut?9:8)+(last?(Team?34:21):0);
 if(skill<0&&(move==1&&opener||move==8))burn=3;
 if(move==6&&skill<0){
 if(radiant){if(hp>0)hp=Mathf.Min(KaiCap,hp+3);if(miraHP>0)miraHP=Mathf.Min(MiraCap,miraHP+3);}
 else miraHP=Mathf.Min(MiraCap,miraHP+4);}
 if(skill<0&&move==7&&step>=3)ward=true;
 if(choice==Link.Lava)burn=Mathf.Max(3,burn);
 if(choice==Link.Whirlpool){
 if(MiraTurnAtHit)miraHP=Mathf.Min(MiraCap,miraHP+5);else hp=Mathf.Min(KaiCap,hp+5);}
 if(choice==Link.Cloud)power+=4;
 if(!automatic){PaySuper(choice);CountMove(choice);}else boosted=false;
 if(!automatic&&!MagicBeat(choice))charge=Mathf.Min(ChargeLimit,charge+1);
 if(!automatic)RecordHit();if(automatic){damageRate=100;power+=20;}
 int basePower=power;StarterBonus(ref power);bool linked=power>basePower;Talent(ref power);power+=cleared;Infuse(ref power);
 if(!automatic)ApplySchool(opener?(skill>=0?skillType[skill]:artType[move]):ClassOf(choice),ref power);
 if(!automatic){RoleAttack(ref power,choice,profile);ExpansionHit(ref power,choice);ReadStyle(choice);}
 if(fourth)power=Mathf.RoundToInt(power*1.75f);
 if(!automatic&&Martial(choice)){StartMartial(Mathf.Max(1,Mathf.RoundToInt(power*Bonus*ComboPower*damageRate*.01f)));return;}
 if(!automatic&&Shot(choice)){
 LaunchShot(Mathf.Max(1,Mathf.RoundToInt(power*Bonus*ComboPower*damageRate*.01f)));return;}
 if(!automatic&&MagicBeat(choice)){
 impactDir=restFacing;
 StartSalvo(Mathf.Max(1,Mathf.RoundToInt(power*Bonus*ComboPower*damageRate*.01f)));return;}
 if(!automatic){StartString(Mathf.Max(1,Mathf.RoundToInt(power*Bonus*ComboPower*damageRate*.01f)),opener,last,linked);return;}
 fx=.34f;freeze=last?.092f:.038f*Tempo;impactDir=restFacing;Strike(last);Smack(last||choice==Link.Lava||choice==Link.Spin||move==2||choice==Link.Storm);if(choice==Link.Cloud||choice==Link.Storm||Tier==1)sound.PlayOneShot(crack,.8f);if(Tier>=4)sound.PlayOneShot(thud,.7f);Tone(Mathf.Min(14,4+step+(last?3:0)));Hurt(Mathf.Max(1,Mathf.RoundToInt(power*Bonus*ComboPower*damageRate*.01f)),automatic?"INSTINCT":last?"SUPERNOVA":counterChain&&opener?"COUNTER":linked?"LINK BONUS":Elemental(choice)?ElementName(choice):choice==Link.Spin?"CYCLONE":choice==Link.Rift?"RIFT CHASE":choice==Link.Storm?"TEMPEST":choice==Link.Slash?"SKY CUT":step+" HIT");
 if(boss==0)return;
 ResumeHits(automatic,last,opener);return;}
 if(phase==Phase.Rest){
 if(t<span||launched||landing>.2f)return;
 if(nextEnemy)EnemyTurn();
 else{round++;ward=false;if(Both)miraActive=!miraActive;else miraActive=hp==0;note="Choose your next art";Enter(Phase.Pick);}return;}
 // Keep taps across hit stop, but require a committed parry per swing.
 if(clickParry){
 clickParry=false;
 if(cool<=0){
 parry=ParryLength;
 cool=.32f*AttackSpeed;Tone(8);
 }
 
 }
 if(t<Impact)return;
 // Preserve a valid parry if this frame stepped past contact.
 if(parry<=0&&t-dt<Impact&&parry+(t-Impact)>0)parry=.01f;
 guardedAtContact|=held;
 if(parry<=0&&t<Impact+AttackSpeed*(enraged?.03f:.045f))return;
 held=guardedAtContact;bool evade=TryEvade();if(!evade){EnemyImpulse();
 pushSpeed-=parry>0?35:held?75:enemy==2?290:185;driftSpeed+=parry>0?295:64;
 Smack(enemy==2);if(parry>0){defenseAge=0;deflected=true;guard=.38f;int counter=skill==3&&step>0?50:16;PerfectDefense(ref counter);Hurt(counter,"RIPOSTE");Tone(13);note="Perfect parry   /   "+counter+" counter damage";if(boss==0)return;}
 else{parryString=0;flawless=false;int n=enemy==0?22:enemy==1?14:30;n+=floor*2+(volley?4:0)+(Frenzy?9:0);bool block=held;if(!block)Miss();deflected=false;defenseAge=block?0:1;if(block)n=4+floor/3+(Frenzy?3:0);
 if(ward)n=(n+1)/2;
 if(volley&&!block)n=BossHit(n);
 n=EnemyDamage(n);
 if(runKind==4||practice&&lockHP)n=0;else n=ExtraDefense(n,block);
 if(miraActive)miraHP=Mathf.Max(0,miraHP-n);else hp=Mathf.Max(0,hp-n);
 note=Hero+"   /   "+(block?"Blocked":"Hit")+"   /   -"+n+" HP";ouch=.34f;Tone(block?4:0);
 Resurrect();if(hp==0&&miraHP==0){FlushTraining();Enter(Phase.End);return;}
 if((miraActive?miraHP:hp)==0){strike=Wave;note=Hero+" is down";}}
 }else{Say("Afterimage");flawless=false;parryString=0;}
 if(slowHits>0)slowHits--;
 if(++strike<Wave){parry=cool=0;PlanEnemyHit();Enter(Phase.Warn);return;}
 if(burn>0){burn--;Hurt(6,"BURN");if(boss==0)return;}
 mouseBlock=false;
 if(flawless){BeginChain(miraActive?9:0,true);return;}
 flipping=false;Rest(note,false);
 }
 Texture2D canvas;

 Texture2D mountains,trees,front,actors;
 Color32[] pixels;
 int W,H;
 void StartArt(int w=480,int h=270){
 W=w;H=h;pixels=new Color32[w*h];canvas=new Texture2D(w,h,TextureFormat.RGBA32,false);canvas.filterMode=FilterMode.Point;}
 void P(int x,int y,int w,int h,string color){
 if(!fine&&W==960){x*=2;y*=2;w*=2;h*=2;}
 Color32 c=C(color);int end=Mathf.Min(W,x+w);
 for(int j=Mathf.Max(0,y);j<Mathf.Min(H,y+h);j++)for(int i=Mathf.Max(0,x);i<end;i++)pixels[(H-j-1)*W+i]=c;}
 Texture2D Finish(){canvas.SetPixels32(pixels);canvas.Apply(false);return canvas;}
 void O(float x,float y,float a,float b,string c){
 if(a<=0||b<=0)return;
 for(int j=-(int)b;j<=b;j++){int d=(int)(a*Mathf.Sqrt(Mathf.Max(0,1-j*j/(b*b))));P((int)x-d,(int)y+j,d*2+1,1,c);}}
 void L(float x,float y,float X,float Y,int r,string c){
 int n=1+(int)Mathf.Max(Mathf.Abs(X-x),Mathf.Abs(Y-y));
 for(int j=0;j<=n;j++)P(Mathf.RoundToInt(Mathf.Lerp(x,X,j/(float)n))-r,Mathf.RoundToInt(Mathf.Lerp(y,Y,j/(float)n))-r,r*2+1,r*2+1,c);}
 const string dark="0B0923",gold="FFC456",white="FFF5CB",blue="66F6FF",red="EE3951";
 Texture2D cosmos;
 void Galaxy(){
 StartArt();
 var rnd=new System.Random(417);
 float R()=>(float)rnd.NextDouble();
 // Inclined spiral disc with dust lanes, luminous core and scattered clusters.
 for(int j=0;j<270;j++)for(int i=0;i<480;i++){
 float dx=i-166,dy=j-98;
 float xx=dx*.94f-dy*.342f,yy=(dx*.342f+dy*.94f)*2.55f;
 float r=Mathf.Sqrt(xx*xx+yy*yy);
 float a=Mathf.Atan2(yy,xx);
 float wave=.5f+.5f*Mathf.Sin(a*3-r*.076f+Mathf.Sin(i*.16f+j*.08f)*.35f+R()*.57f);
 float neb=Mathf.Exp(-r*.012f)*(.23f+wave*wave*.92f);
 float glow=Mathf.Exp(-r*.041f);
 float dust=.5f+.5f*Mathf.Sin(i*.028f+j*.056f+Mathf.Sin(i*.05f)*.55f);
 pixels[(269-j)*480+i]=new Color(.027f+.06f*dust+.42f*neb+glow,.021f+.034f*dust+.19f*neb+.92f*glow,.104f+.14f*dust+.77f*neb+.62f*glow);}
 for(int i=0;i<1800;i++){
 int x=rnd.Next(480),y=rnd.Next(270);
 if(i<35){L(x-1,y,x+1,y,0,"76A8EB");L(x,y-2,x,y+2,0,"76A8EB");}
 P(x,y,1,1,i<120?white:i%3==0?"927ECE":"4D5E9A");}
 for(int i=0;i<2400;i++){
 float r=R()*159,a=r*.0253f+i%3*2.0944f+(R()+R()-1)*.53f;
 float xx=Mathf.Cos(a)*r,yy=Mathf.Sin(a)*r*.39f;
 P((int)(166+xx*.94f+yy*.342f),(int)(98-xx*.342f+yy*.94f),1,1,i%7==0?white:i%3==0?"F4A9F9":"84B4FF");}
 O(166,98,7,3,"FFD2E3");O(166,98,4,2,white);
 cosmos=Finish();}
 void Paint(){
 var rng=new System.Random(901);
 int R(int n)=>rng.Next(n);
 StartArt();
 for(int y=0;y<270;y++){
 string a=y<68?"0D0B37":y<108?"663586":y<132?"FC7688":"47C7E8";
 string b=y<68?"663586":y<108?"FC7688":y<132?"7859AA":"0D2267";
 float q=y<68?y/68f:y<108?(y-68)/40f:y<132?(y-108)/24f:(y-132)/24f;
 P(0,y,480,1,ColorUtility.ToHtmlStringRGB(Color.Lerp(C(a),C(b),q)));}
 for(int i=0;i<230;i++)P(R(480),R(85),1,1,"C8C2FF");
 for(int i=0;i<110;i++){int y=42+R(65);P(R(480),y,8+R(88),1+R(3),y<70?"492777":"CF517C");}
 for(int i=3;i>=0;i--)O(158,73,32+i*4,32+i*4,new[]{white,"FFDA9C","FFAD97","F38198"}[i]);
 for(int i=0;i<35;i++)P(105+R(85),83+R(20),R(33),1,"FFA18B");
 for(int i=0;i<440;i++){int y=132+R(28);P(R(480),y,1+R(13),1,"598BC8");P(158+R(18+y-132)-15,y,R(12),1,"FFCDAB");}
 vista=Finish();
 StartArt();
 for(int l=0;l<3;l++)for(int x=0;x<480;x++){
 int y=120+l*6-(int)(Mathf.Abs(x-219)*.105f+Mathf.Abs(13*Mathf.Sin(x*.046f+l))+Mathf.Abs(5*Mathf.Sin(x*.14f)))+R(3);
 string col=l==0?"594D9E":l==1?"393779":"1A215A";
 P(x,y,1,135-y+l*3,col);
 if(l==2&&R(4)==0)for(int j=0;j<5;j++)P(x-j,y-10+j*3,j*2+1,4,col);}
 for(int k=0;k<2;k++){
 int x=k==0?92:338,y=k==0?57:28;
 for(int j=0;j<108;j++){int a=(int)(j*.81f+5*Mathf.Sin(.23f*j)+R(3));P(x-a,y+j,2*a+1,1,"202064");P(x-a,y+j,2+a/3,1,"394295");P(x+a-3,y+j,3,1,"151747");
 if(j%6==0)L(x-a,y+j,x-a-13,y+j+23,1,"6C72BE");}}
 mountains=Finish();
 StartArt();
 for(int side=0;side<2;side++){
 int x=side==0?24:456,d=side==0?1:-1;
 for(int i=0;i<38;i++){int u=x+d*R(82),y=119+R(33);L(u,y,u,154,2,"111036");for(int j=0;j<7;j++)L(u,y-30+j*5,u+d*(j+2),y-22+j*5,2,"131541");}
 for(int j=0;j<164;j++){int u=x+(int)(16*Mathf.Sin(j*.047f));P(u-14,j,29,1,dark);P(u+d*14,j,3,1,"392658");P(u+d*17,j,1,1,"99507A");}
 for(int i=0;i<14;i++){int u=x+d*R(123);L(x,76,u,5,4,dark);L(x,69,u,2,1,"373072");L(u,18,u,25+R(42),0,"142658");}
 for(int i=0;i<170;i++){int u=x+d*R(185),y=R(38)-(int)(Mathf.Abs(x-u)*.14f);O(u,y,14,9,"0B1137");O(u,y+6,9,4,"142858");P(u,y+10,5,2,"16617C");P(u+1,y+12,2,2,"2CADAC");}}
 trees=Finish();
 StartArt();
 for(int i=0;i<230;i++){int x=R(480),y=212+R(32)-(int)(Mathf.Abs(240-x)*.16f);O(x,y,11,7,dark);L(x,y,x+R(13)-6,y-R(14),1,"172354");P(x,y-8,3,2,"247891");}
 front=Finish();Galaxy();BuildSkyGarden();BuildHorizon();StartArt(960,540);actors=Finish();}
 float pan,zoom,shake,trackY,tilt,squash;
 // Perspective projection in arena coordinates, positive depth points away.
 float Z(float depth)=>320f/(320f+depth-zoom);
 float X(float x,float depth=0)=>240+(x-240-pan)*Z(depth)+shake;
 float Y(float y,float depth=0)=>120+trackY+(y-120)*Z(depth);
 void Layer(Texture2D tex,float depth){
 float s=Z(depth)*(320+depth)/320f*1.08f;
 float travel=worldX+pan;
 float sy=2*(120-120*s+altitude*(depth>700?79:224));
 if(tex==trees||tex==front){
 Img(tex,2*(240-240*s-travel*Z(depth)+shake),sy,2*s);return;}
 float shift=Mathf.Repeat(travel*Z(depth)+240*s-240,480*s);
 for(int i=0;i<2;i++)Img(tex,2*(i*480*s-shift+shake),sy,2*s);}
 Texture2D ridge,weather;
 void BuildHorizon(){
 var rng=new System.Random(298);
 int R(int n)=>rng.Next(n);
 StartArt(3072,270);
 // Far shore: reed beds, ruined aqueduct, lantern city, then a volcanic ridge.
 for(int i=0;i<3072;i++){
 int y=133-(int)(Mathf.Sin(i*.024f)*7+Mathf.Sin(i*.071f)*4)-R(4);
 P(i,y,1,162-y,"191837");
 if(i%5==0)for(int k=0;k<5;k++)P(i-k,y-16+k*4,k*2+1,4,"1E204C");}
 for(int i=435;i<820;i+=54){
 int y=88+R(8);P(i,y,10,155-y,"282044");P(i-6,y,22,5,"463054");
 P(i+1,y+6,2,49,"734066");
 for(int k=0;k<45;k++){int drop=16-(int)Mathf.Sqrt(Mathf.Max(0,484-(k-22)*(k-22)));
 P(i+10+k,y-4,1,14+drop,"30254C");}
 P(i,y-6,54,3,"9C506B");P(i+3,y-16,4,10,"190F37");P(i+2,y-15,6,6,"FF9966");}
 for(int i=850;i<1580;i+=19){
 int y=60+R(62);P(i,y,19,152-y,"291B41");
 for(int j=0;j<8;j++)P(i-4+j*2,y-j,27-3*j,1,"130F31");
 for(int k=0;k<12;k++)P(i+2+R(14),y+4+R(36),2,4,k%2==0?"EF9168":"96505F");}
 for(int i=1560;i<2470;i++){
 int y=48+(int)(Mathf.Abs(Mathf.Sin(i*.014f))*68)+R(3);
 P(i,y,1,150-y,"311733");P(i,y,1,4,"903043");}
 for(int i=1572;i<2420;i+=44){
 int x=i;for(int j=0;j<13;j++){int nx=x+R(15)-7;L(x,91+j*5,nx,96+j*5,1,"B13030");L(x,91+j*5,nx,96+j*5,0,"FF8634");x=nx;}}
 for(int i=2470;i<3072;i+=33){int y=47+R(63);P(i,y,24,150-y,"1D1B48");P(i+4,y,3,78,"535185");P(i+9,y+6,3,62,"3AABCD");}
 ridge=Finish();
 StartArt(480,270);
 for(int k=0;k<9;k++){
 int x=30+R(410),y=35+R(192);
 for(int n=0;n<11;n++){int u=x+R(70)-35,v=y+R(8);
 O(u,v,8+R(14),4+R(5),"43397199");P(u-7,v-5,16,2,"BE95BE99");}}
 weather=Finish();}
 void SkyPass(){
 // World height drives the same scenery in opposite directions on ascent and descent.
 if(camRise<2)return;
 float travel=worldX+pan;
 for(int band=0;band<2;band++){
 float offset=Mathf.Repeat(camRise*(.38f+band*.43f),270);
 float left=-Mathf.Repeat(travel*(.14f+band*.25f)+clock*(2+band),480);
 for(int i=0;i<2;i++)for(int j=-1;j<=0;j++){
 GUI.color=new Color(1,1,1,Mathf.Min(1,camRise/54)*(camRise<560?.20f:.65f));
 GUI.DrawTexture(new Rect(2*(left+i*480),2*(offset+j*270),960,540),weather);}}
 }
 void SkyObjects(){
 if(camRise<2)return;
 if(camRise<560){if(camRise>85)Highwind();return;}
 float travel=worldX+pan;
 for(int i=0;i<20;i++){
 int y=(int)(camRise*.83f-80-i*72);
 if(y< -62||y>260)continue;
 int x=(int)Mathf.Repeat(63+i*217-travel*.53f,574)-47;
 if(i%4==2){
 O(x,y,28,28,"9B548A");O(x-5,y-5,22,22,"EA986E");
 for(int j=-46;j<=46;j++){int v=y-j/4+(int)(5*Mathf.Sin(j*.067f));P(x+j,v,1,2,"FFD199");}
 }else{
 int w=20+i%3*9;
 for(int n=0;n<w;n++)P(x-w+n,y+n,2*(w-n),1,n%4==0?"362750":"23193E");
 P(x-w,y-3,w*2,4,"578196");P(x-w,y-3,w*2,1,"89F9E8");
 for(int n=0;n<3;n++)P(x-w+5+n*3,y,2,15+(int)(6*Mathf.Sin(clock*3+n)),1==n?"73DBED":"38679D");}}
 for(int i=0;i<34;i++){
 float sy=Mathf.Repeat(i*61+camRise*1.14f+clock*6,255);
 int x=(int)Mathf.Repeat(i*97-travel*.9f,480);
 int tail=(int)Mathf.Clamp(rise*.019f,-26,26);
 L(x,sy,x,sy+tail,0,"746FAE");P(x,(int)sy,2,2,"F0D9FF");}}
 void Floor(){
 int scroll=(int)(altitude*125*(below?0:breaking?Ease(40,330,heightBoss):1)); for(int j=146+scroll;j<270;j++){
 float z=54f/Mathf.Max(5,j-scroll-120-trackY);float depth=320*(z-1)+zoom;
 int row=Mathf.FloorToInt(depth/46);
 int offset=Mathf.FloorToInt((pan+worldX-240-shake*z)/58f);
 P(0,j,480,1,below?"251733":"171539");
 for(int i=offset-6;i<offset+18;i++){
 int x=(int)X(i*58-worldX+(row&1)*29,depth),w=(int)X(i*58-worldX+(row&1)*29+57,depth)-x;
 int v=(row*7+i*13)&3;float f=depth-row*46;
 P(x,j,w,1,f<3?"101232":f>42?"786797":below?(v==2?"412651":"31234D"):v==1?decks[School]:v==2?"40385E":decks[School]);
 if(f>36)P(x+3,j,w/4,1,"565086");
 // World-locked chips and seams on the stone, lit by the chapter's braziers.
 if(w>=8&&f>7&&f<33){
 int seed=(i*13+row*17)&31;
 int at=x+2+(w-5)*seed/32;
 if(Mathf.Abs(f-9-(seed%18))<1.5f)P(at,j,Mathf.Max(1,w/11),1,"28243D");
 if((seed&3)==1&&f<18)P(at+(int)(f*.28f),j,1,1,"272139");
 }
 }}
 for(int i=-32;i<92;i++)P((int)X(i*13-Mathf.Repeat(worldX,13),110),145+scroll,8,2,below?"9567BE":stageLight[floor/10]);}

 void Limb(float x,float y,float u,float v,int w,string shade,string light){
 L(x,y,u,v,w+1,dark);L(x,y,u,v,w,shade);L(x,y-w,u,v-w,0,light);
 if(!fine||w<3)return;
 float dx=u-x,dy=v-y,n=Mathf.Max(.001f,Mathf.Sqrt(dx*dx+dy*dy));
 float a=-dy/n*w,b=dx/n*w;
 L(x+a,y+b,u+a,v+b,0,"624250");
 L(x-a,y-b,u-a,v-b,0,"130E1B");
 for(int i=0;i<3;i++){
 float f=.23f+i*.32f,xx=x+dx*f,yy=y+dy*f;
 L(xx-a,yy-b,xx+dx*.11f,yy+dy*.11f,1,Onyx);
 L(xx+a,yy+b,xx+dx*.11f,yy+dy*.11f,1,Onyx);
 L(xx-a,yy-b-1,xx+dx*.11f,yy+dy*.11f-1,0,i==2?Copper:light);
 L(xx+a,yy+b-1,xx+dx*.11f,yy+dy*.11f-1,0,i==2?Copper:"654658");}
 }
 float stride,sprint,crouch,airborne,upper,heel,windup,follow;
 bool expanded,queued;
 float bloom,menuX,menuY;
 const string Onyx="100B18",Steel="342838",Silver="9A8190",Wine="510D20",Copper="CB6841",Flame="FF4A21";
 bool fine;
 // Cloth strips share a travelling wave but fray at different lengths.
 void Mantle(float x,float y,float s,int d,float speed,bool longHair){
 for(int j=0;j<16;j++){
 float k=j/15f,len=(24+4*Mathf.Sin(j*1.5f)+8*(1-k))*(1+speed*.47f);
 string dye=j==0?"BF2536":j%5==0?"811027":j%5==1?"620D23":j%5==2?"440B1C":"280B19";
 float px=x,py=y;
 for(int n=1;n<=16;n++){
 float f=n/16f;
 float xx=x-d*s*(len*f*(1-.36f*k));
 float yy=y+s*(j*.44f+f*(20*k-4-speed*13)+f*f*7+f*3*Mathf.Sin(f*5-clock*6+k*2));
 L(px,py,xx,yy,n<12?3:1,dye);px=xx;py=yy;}
 if(j%3==0)L(px,py,px-d*6,py+3,0,Copper);}
 if(!longHair)return;
 for(int j=0;j<10;j++){
 float px=x+2*d,py=y-7*s;
 string col=j%3==0?"46243C":j%3==1?"25152D":"130E20";
 for(int i=1;i<=23;i++){
 float f=i/23f;
 float xx=x-d*s*f*(25+6*Mathf.Sin(j*7));
 float yy=y+s*(-7+j*.62f+f*(j*.7f-5*speed)+Mathf.Sin(f*7-clock*5+j*.34f)*f*3);
 L(px,py,xx,yy,i<16?2:0,col);px=xx;py=yy;}}}
static readonly int[,] Joints={
{248,360,254,98,252,210,301,219,317,345,186,350},
{695,357,756,172,680,264,782,244,749,341,601,348},
{1160,350,1254,211,1160,260,1209,248,1182,312,1062,334},
{1592,349,1729,205,1605,260,1714,255,1606,306,1492,338},
{236,790,336,634,247,700,392,651,281,746,125,777},
{698,785,832,644,704,692,783,684,728,730,613,773},
{1110,787,1110,610,1110,686,1110,735,1160,780,1060,780},
{1585,783,1658,659,1585,707,1675,767,1587,765,1538,746},
{250,362,254,88,253,200,317,190,316,348,182,352},
{670,358,748,142,686,232,779,189,742,346,570,349},
{1110,355,1122,194,1118,288,1175,253,1274,336,1062,348},
{1544,359,1540,108,1560,191,1596,121,1709,106,1519,349},
{212,794,208,527,218,635,270,548,410,555,191,779},
{678,794,713,539,676,617,747,590,843,697,712,784},
{1133,795,1200,611,1135,688,1238,686,1171,775,1034,782},
{1568,794,1580,520,1570,632,1645,629,1639,783,1501,781},
{233,363,250,103,242,208,292,139,307,348,164,352},
{660,357,695,125,669,233,793,153,729,345,549,349},
{1110,357,1183,120,1143,222,1250,165,1214,342,1031,345},
{1562,360,1573,124,1574,220,1703,136,1665,348,1485,348},
{235,786,327,581,246,669,416,601,331,777,105,780},
{662,789,721,582,680,668,795,604,754,775,528,780},
{1110,795,1152,575,1120,672,1202,613,1214,780,1022,782},
{1570,793,1580,538,1570,642,1624,568,1654,777,1497,779},
{263,368,321,238,260,298,335,291,334,355,191,354},
{688,366,738,202,683,277,769,234,756,354,616,357},
{1115,367,1141,160,1121,252,1207,134,1166,314,1046,356},
{1558,367,1572,106,1566,186,1642,62,1591,235,1527,303},
{234,803,257,526,245,609,311,511,283,654,217,710},
{683,808,741,604,682,680,755,656,711,767,626,741},
{1123,809,1193,687,1120,742,1188,797,1140,795,1084,772},
{1554,807,1643,652,1565,724,1658,698,1620,793,1454,797},
{239,374,251,79,245,202,305,213,327,362,161,361},
{656,375,749,232,681,296,696,365,691,349,537,362},
{1150,373,1242,82,1149,163,1273,137,1177,237,1058,313},
{1554,348,1564,124,1560,198,1600,155,1741,164,1498,307},
{216,813,224,590,216,664,248,623,394,627,132,781},
{658,807,694,535,663,606,695,574,803,619,606,760},
{1111,811,1220,672,1133,729,1159,796,1190,784,1021,791},
{1575,819,1598,534,1587,656,1675,709,1671,803,1498,806},
{239,350,262,115,247,205,321,153,328,337,155,342},
{656,349,686,120,654,219,754,165,761,338,558,342},
{1132,348,1234,174,1142,245,1227,231,1183,317,1034,337},
{1539,351,1611,157,1548,228,1714,189,1625,337,1405,342},
{225,786,272,593,227,678,362,625,321,776,92,779},
{666,783,709,592,675,672,767,625,748,765,529,775},
{1110,791,1166,561,1109,657,1157,620,1212,777,1034,778},
{1576,790,1592,555,1580,656,1637,678,1661,778,1503,780},
{257,392,280,100,255,221,335,230,349,378,181,387},
{694,391,755,158,682,251,799,223,790,377,589,382},
{1102,392,1166,168,1112,248,1266,191,1194,375,1019,385},
{1543,392,1583,161,1553,252,1633,201,1662,378,1436,382},
{219,813,260,610,216,696,360,630,315,799,104,799},
{676,821,737,600,667,689,830,642,762,806,530,811},
{1104,814,1171,609,1105,698,1194,668,1224,795,1034,796},
{1573,813,1626,576,1575,674,1659,682,1674,798,1498,802},
{253,401,322,256,250,314,348,359,300,386,164,392},
{716,390,761,104,704,189,804,133,718,253,639,313},
{1138,324,1182,83,1157,161,1229,105,1189,216,1113,291},
{1557,377,1604,187,1554,248,1639,260,1679,360,1615,311},
{210,799,256,650,205,704,263,694,290,793,171,773},
{670,797,709,648,642,733,750,754,751,779,606,757},
{1116,800,1183,677,1101,742,1144,786,1193,777,1042,779},
{1570,799,1610,580,1564,670,1654,641,1673,784,1501,786}};
 const int Side=192,BaseY=147;
 class Cel {
 public Color32[] image=new Color32[Side*Side];
 public Vector2[] joints=new Vector2[8];
 }
 Cel[] artKai=new Cel[93];
 readonly string[] packs={"ember_knight_eight_frame_storm_assault","ember_knight_kick_combo_sprite_sheet","ember_knight_punch_combo_sprite_sheet","ember_knight_uppercut_combo","lightning_knight_combo_sprite_sheet","lightning_knight_punch_animation","obsidian_knight_s_eight_frame_barrage","dark_fantasy_aerial_dive_kick_sprite_sheet"};
 int priorRate;
 void LoadKai(){
 priorRate=Application.targetFrameRate;
 if(!Application.isEditor)Application.targetFrameRate=60;
 for(int sheet=0;sheet<8;sheet++){
 var raw=Resources.Load<TextAsset>("KaiMotion/"+packs[sheet]);
 var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
 tex.LoadImage(raw.bytes);
 int width=tex.width,height=tex.height;
 var source=tex.GetPixels32();
 for(int slot=0;slot<8;slot++){
 int id=sheet*8+slot;
 int ox=Joints[id,0],oy=Joints[id,1];
 int left=slot%4*width/4,right=(slot%4+1)*width/4;
 int top=slot/4*height/2,bot=(slot/4+1)*height/2;
 var cel=artKai[id]=new Cel();
 for(int n=0;n<5;n++)cel.joints[n]=new Vector2((Joints[id,2+n*2]-ox)/3f,(Joints[id,3+n*2]-oy)/3f);
 cel.joints[5]=Vector2.Lerp(cel.joints[0],cel.joints[1],.39f);
 cel.joints[6]=cel.joints[5]+new Vector2(-48,0);
 cel.joints[7]=cel.joints[1]+new Vector2(-44,12);
 // Area sample the RGB art into premultiplied pixels. Only near-black backing is keyed out.
 for(int j=0;j<Side;j++){
 int sy=oy+(j-BaseY)*3;if(sy<=top||sy>=bot-1)continue;
 for(int i=0;i<Side;i++){
 int sx=ox+(i-96)*3;if(sx<=left||sx>=right-1)continue;
 int r=0,g=0,b=0,a=0;
 for(int dy=-1;dy<=1;dy++){
 int k=(height-1-sy+dy)*width+sx;
 for(int dx=-1;dx<=1;dx++){
 Color32 q=source[k+dx];int bright=Mathf.Max(q.r,Mathf.Max(q.g,q.b));
 if(bright<3)continue;
 int opacity=bright>=10?255:(bright-2)*32;
 a+=opacity;r+=q.r;g+=q.g;b+=q.b;}}
 cel.image[j*Side+i]=new Color32((byte)(r/9),(byte)(g/9),(byte)(b/9),(byte)(a/9));}}
 SealArmor(cel);
 }
 Destroy(tex);
 Resources.UnloadAsset(raw);
 }}
 // Preserve black interior detail inside armor, hair and cape folds.
 static void SealArmor(Cel cel){
 var data=cel.image;
 var sums=new int[Side*Side];
 for(int y=1;y<Side;y++){
 int sum=0;
 for(int x=1;x<Side;x++){
 int k=y*Side+x;
 if(data[k].a>115)sum++;
 sums[k]=sum+sums[k-Side];}}
 for(int y=6;y<Side-6;y++)for(int x=6;x<Side-6;x++){
 int k=y*Side+x;
 if(data[k].a==255)continue;
 int mass=sums[k+Side*5+5]-sums[k+Side*5-6]-sums[k-Side*6+5]+sums[k-Side*6-6];
 if(mass<20)continue;
 float dx=x-96-cel.joints[1].x,dy=y-BaseY-cel.joints[1].y;
 bool core=dx*dx+dy*dy<1000;
 int density=Mathf.Clamp((mass-(core?21:43))*7,0,255);
 if(density>data[k].a)data[k].a=(byte)density;}}
 // Compute the inverse motion field on a coarse lattice. Adjacent cells share their edges.
 const int Grid=25;
 readonly Vector2[] field=new Vector2[Grid*Grid];
 void Flow(Cel first,Cel second,float f){
 for(int y=0;y<Grid;y++)for(int x=0;x<Grid;x++){
 float px=x*8-96,py=y*8-BaseY,sx=0,sy=0,weight=0;
 for(int n=0;n<8;n++){
 Vector2 u=first.joints[n],v=second.joints[n];
 float dx=v.x-u.x,dy=v.y-u.y;
 float a=px-u.x-dx*f,b=py-u.y-dy*f;
 float w=1/(49+a*a+b*b);w*=w;
 sx+=dx*w;sy+=dy*w;weight+=w;}
 field[y*Grid+x]=new Vector2(sx/weight,sy/weight);}}
 static Color32 ReadCel(Color32[] data,float x,float y){
 if(x<0||y<0||x>=Side-1||y>=Side-1)return default;
 int i=(int)x,j=(int)y,k=i+j*Side;
 float dx=x-i,dy=y-j;
 var a=data[k];var b=data[k+1];var c=data[k+Side];var d=data[k+Side+1];
 if((a.a|b.a|c.a|d.a)==0)return default;
 float l=(1-dx)*(1-dy),r=dx*(1-dy),u=(1-dx)*dy,v=dx*dy;
 return new Color32((byte)(a.r*l+b.r*r+c.r*u+d.r*v),(byte)(a.g*l+b.g*r+c.g*u+d.g*v),(byte)(a.b*l+b.b*r+c.b*u+d.b*v),(byte)(a.a*l+b.a*r+c.a*u+d.a*v));}
 void DrawMotion(int from,int to,float f,float x,float y,float size,int dir,float rotation=0){
 if(radiant){
 if(from>=64&&from<=70)from=haloMap[from-64];
 if(to>=64&&to<=70)to=haloMap[to-64];}
 Cel first=artKai[from],second=artKai[to];
 bool moving=from!=to&&f>0;
 if(moving)Flow(first,second,f);
 float blend=Ease(.19f,.81f,f);
 float breathe=phase==Phase.Pick||phase==Phase.Warn?.014f*Mathf.Sin(clock*4):0;
 bool flutter=Enabled(9)&&rotation==0;
 float wind=flutter?Mathf.Min(4f,1.2f+Mathf.Abs(pushSpeed)*.003f+Mathf.Abs(rise)*.001f+Mathf.Abs(driftSpeed)*.002f):0;
 float sx=dir/(size*.95f),sy=1/(size*.95f*(1+breathe));
 int x0=Mathf.Max(0,(int)(x-96*size)),x1=Mathf.Min(W,(int)(x+96*size));
 int y0=Mathf.Max(0,(int)(y-145*size)),y1=Mathf.Min(H,(int)(y+43*size));
 float rc=Mathf.Cos(rotation),rs=Mathf.Sin(rotation);
 if(rotation!=0){y1=Mathf.Min(H,(int)(y+66*size));}
 for(int row=y0;row<y1;row++){
 float v=(row-y)*sy+BaseY;if(rotation==0&&(v<0||v>=191))continue;
 int line=(H-row-1)*W;
 for(int col=x0;col<x1;col++){
 float u=(col-x)*sx+96;
 if(flutter){
 v=(row-y)*sy+BaseY;
 if(u<78&&v<BaseY-11)v+=Mathf.Clamp01((78-u)*.025f)*wind*Mathf.Sin(clock*6+u*.082f+row*.012f);
 if(v<0||v>=191)continue;}
 if(rotation!=0){
 float dx=(col-x)*sx,dy=(row-y)*sy+44;
 u=96+dx*rc+dy*rs;v=BaseY-44+dy*rc-dx*rs;
 if(v<0||v>=191)continue;}
 if(u<0||u>=191)continue;
 Color32 c;
 if(!moving)c=ReadCel(first.image,u,v);
 else{
 // Both grid coordinates must use the validated, inverse-rotated sample.
 int iy=(int)v>>3,ix=(int)u>>3,k=ix+iy*Grid;
 float fx=u*.125f-ix,fy=v*.125f-iy;
 Vector2 delta=Vector2.LerpUnclamped(Vector2.LerpUnclamped(field[k],field[k+1],fx),Vector2.LerpUnclamped(field[k+Grid],field[k+Grid+1],fx),fy);
 var p1=ReadCel(first.image,u-f*delta.x,v-f*delta.y);
 var p2=ReadCel(second.image,u+(1-f)*delta.x,v+(1-f)*delta.y);
 if((p1.a|p2.a)==0)continue;
 c=Color32.Lerp(p1,p2,blend);}
 if(c.a<5)continue;
 if(negativeMix>0)c=InvertContact(c,true);
   if(echoTint)c=new Color32((byte)(c.r*.47f),(byte)(c.g*.25f),(byte)Mathf.Min(255,c.b+42),(byte)(c.a*.64f));
 int idx=line+col;var under=pixels[idx];
 int inv=255-c.a,alpha=c.a+under.a*inv/255;
 int baseWeight=under.a*inv/255;
 pixels[idx]=new Color32((byte)Mathf.Min(255,(c.r*255+under.r*baseWeight)/alpha),(byte)Mathf.Min(255,(c.g*255+under.g*baseWeight)/alpha),(byte)Mathf.Min(255,(c.b*255+under.b*baseWeight)/alpha),(byte)alpha);
 }}}
 // Each row ends on the contact pose. Recovery runs at the beginning of the next beat.
 static readonly int[][] attacksKai={
 new[]{0,1,2,3,4},new[]{8,9,10},new[]{8,9,11,12},new[]{16,17},new[]{16,18,19},
 new[]{16,20,21},new[]{24,25,26,27},new[]{32,33,34,35,36},new[]{40,41,42,43,44},
 new[]{48,49,50,51,52,53},new[]{56,57,58,59,60},new[]{8,9,13,14},new[]{32,33,34,37},new[]{71,72,73,74,75,76},new[]{0,32,41,33}};
 static readonly int[][] recoveryKai={
 new[]{4,5,7},new[]{10,9,8},new[]{12,13,14,15},new[]{17,22,23},new[]{19,22,23},
 new[]{21,22,23},new[]{27,28,29,30,31},new[]{36,37,38,39},new[]{44,45,46,47},
 new[]{53,54,55},new[]{60,61,62,63},new[]{14,15},new[]{37,38,39},new[]{76,75,73,72},new[]{33,38,39}};
 static readonly int[][] routes={
 new[]{6,0,8,12,10},new[]{1,3,4,9},new[]{11,2,10},new[]{7,8,2,5,12,10},
 new[]{5,-1,2,-1,9,-1,0},new[]{6,-1,7,-1,8,-1,9,-1,10}};
 static readonly int[] rush={0,1,2,3};
 int recent=-1,restFacing=1;
 void Animate(int[] frames,float pos,float x,float y,float scale,int dir){
 float k=Mathf.Clamp01(pos)*(frames.Length-1);
 int n=(int)k;float mix=k-n;
 DrawMotion(frames[n],frames[Mathf.Min(n+1,frames.Length-1)],mix,x,y,scale,dir);}
 void Kai(float x,float y,float size,int dir,float target,bool block){
 if(ChainCut(false,x,y,size,dir))return;
 if(phase==Phase.Chain&&Opening&&move==1&&skill<0&&t>.54f*span&&HeroCut(0,x,y,size,dir,Mathf.InverseLerp(.54f*span,span,t)))return;
 x*=2;y*=2;
 if(phase==Phase.Chain){
 float p=Mathf.Clamp01(t/span);
 if(!Opening){
 int ready=heightBoss>32?58:16;
 if(lastRoute>=0&&t<.16f*Tempo){
 var tail=recoveryKai[lastRoute];
 Animate(tail,Mathf.Min(1,t/(.16f*Tempo))*(heightBoss>32?.48f:1),x,y,size,dir);return;}
 if(MiraTurn||choice==Link.None){DrawMotion(ready,ready,0,x,y,size,dir);return;}
 int[] path=attacksKai[BranchRoute];
 float release=Release;
 int pre=choice==Link.Dive?2:choice==Link.Storm?0:1;
 if(release<.26f)DrawMotion(ready,path[pre],release/.26f,x,y,size,dir);
 else Animate(path,Mathf.Lerp(pre/(float)(path.Length-1),1,(release-.26f)/.74f),x,y,size,dir);
 return;}
 int route=skill>=0?skillRoutes[skill]:routes[move][0];
 int[] seq=attacksKai[route];
 int skip=step==0&&route!=6&&route!=10?1:0;
 if(step==0&&p<.56f){Animate(rush,p/.56f,x,y,size,dir);return;}
 float start=.56f;
 float local=Mathf.InverseLerp(start,1,p);
 int lead=3;
 if(local<.18f){DrawMotion(lead,seq[skip],local/.18f,x,y,size,dir);return;}
 // Match the fist or boot to the near side of the boss regardless of source pivot.
 int contact=seq[seq.Length-1];
 bool boot=route==1||route==2||route==7||route==10||route==11||route==12;
 float extent=artKai[contact].joints[boot?3:2].x*.95f*size;
 float offset=Mathf.Clamp((target*2-x)*dir-27*size-extent,-23*size,26*size);
 x+=dir*offset*Ease(.42f,1,local);
 Animate(seq,Mathf.Lerp(skip/(float)(seq.Length-1),1,Mathf.InverseLerp(.18f,1,local)),x,y,size,dir);
 }else if((phase==Phase.Rest||phase==Phase.End)&&recent>=0&&t<.57f){
 var exit=recoveryKai[recent];
 if(t<.34f)Animate(exit,t/.34f,x,y,size,restFacing);
 else DrawMotion(exit[exit.Length-1],0,Ease(.34f,.57f,t),x,y,size,1);
 }else{
 int pose=ouch>0?30:block?16:guard>0?41:0;
 DrawMotion(pose,pose,0,x,y,size,1);}
 }
 // Authored pivots for the irregularly spaced crimson knight sheet.
 void LoadBlade(){
 var source=new Texture2D(2,2);
 source.LoadImage(Resources.Load<TextAsset>("KaiOriginal").bytes);
 var art=source.GetPixels32();int sw=source.width,sh=source.height;
 Destroy(source);
 void Clip(int index,int ox,int oy,int[] outline,int[] glow=null){
 int l=sw,r=0,t=sh,b=0;
 for(int i=0;i<outline.Length;i+=2){l=Mathf.Min(l,outline[i]);r=Mathf.Max(r,outline[i]);t=Mathf.Min(t,outline[i+1]);b=Mathf.Max(b,outline[i+1]);}
 if(glow!=null)for(int i=0;i<glow.Length;i+=2){l=Mathf.Min(l,glow[i]);r=Mathf.Max(r,glow[i]);t=Mathf.Min(t,glow[i+1]);b=Mathf.Max(b,glow[i+1]);}
 bool Inside(int[] path,float x,float y){
 bool inside=false;
 for(int i=0,j=path.Length-2;i<path.Length;j=i,i+=2){
 float a=path[i+1],c=path[j+1];
 if((a>y)!=(c>y)&&x<path[i]+(path[j]-path[i])*(y-a)/(c-a))inside=!inside;}
 return inside;}
 int w=r-l,h=b-t;
 var data=new Color32[w*h];
 for(int j=t;j<b;j++)for(int i=l;i<r;i++){
 var color=art[(sh-1-j)*sw+i];
 if(!Inside(outline,i+.5f,j+.5f)){
 if(glow==null||!Inside(glow,i+.5f,j+.5f))continue;
 int energy=color.r-Mathf.Max(color.b,color.g);
 color.a=(byte)Mathf.Clamp(Mathf.Max((energy-18)*3,(color.r-145)*3),0,255);
 if(color.a<20)continue;}
 data[(j-t)*w+i-l]=color;}
 var cel=artKai[71+index]=new Cel();
 const float scale=1.36f;
 for(int y=0;y<Side;y++)for(int x=0;x<Side;x++){
 int u=Mathf.RoundToInt((x-96)/scale)+ox-l,v=Mathf.RoundToInt((y-BaseY)/scale)+oy-t;
 if(u<0||u>=w||v<0||v>=h)continue;
 Color32 c=data[v*w+u];c.r=(byte)(c.r*c.a/255);c.g=(byte)(c.g*c.a/255);c.b=(byte)(c.b*c.a/255);
 cel.image[y*Side+x]=c;}
 Vector2 face=new Vector2(index==0?13:index==1?31:index==2?48:index==3?52:39,index==0?-55:-40)*scale;
 for(int i=0;i<8;i++)cel.joints[i]=artKai[2].joints[i];
 cel.joints[0]=face;cel.joints[1]=new Vector2(7,-31);cel.joints[5]=(face+cel.joints[1])*.5f;}

 Clip(0,65,145,new[]{11,121,13,110,20,100,31,96,47,89,53,86,51,82,57,84,55,80,61,83,59,77,63,80,68,80,73,75,79,75,84,80,82,87,85,96,84,102,88,109,94,114,93,122,94,135,103,142,103,143,88,143,88,136,85,128,81,135,78,130,73,139,72,134,65,141,66,131,60,140,59,137,55,139,51,136,45,141,45,136,41,140,42,145,33,145,35,137,30,141,27,138,19,143,19,139,21,134,17,130,11,137,12,129,19,117,25,111,20,113,20,110,13,116},
 new[]{16,144,26,121,39,111,44,117,23,144});
 Clip(1,219,144,new[]{161,111,169,100,182,92,194,91,182,88,200,87,194,84,207,81,225,85,233,84,238,87,245,83,251,85,255,91,251,98,247,106,242,111,249,114,248,121,233,130,230,139,225,133,226,129,214,136,211,133,205,136,203,133,198,136,197,144,190,144,195,132,201,123,176,135,182,128,199,115,189,117,181,120,161,127,176,113,172,116,184,103,174,105,180,99},
 new[]{171,135,199,112,207,116,181,136});
 Clip(2,370,143,new[]{317,109,328,97,349,93,355,90,339,84,352,82,367,85,377,83,396,89,407,91,414,89,423,91,427,97,423,104,413,111,415,117,410,123,393,130,388,137,389,127,397,120,380,129,362,133,353,143,352,137,358,131,376,118,356,123,336,127,356,116,329,120,343,111,333,112,339,104,325,105},
 new[]{329,128,365,109,381,108,374,118,343,130});
 Clip(3,527,142,new[]{477,104,491,92,507,90,496,83,519,84,542,90,559,87,570,91,580,88,586,91,586,102,579,105,576,113,578,119,563,127,552,137,554,128,562,121,536,125,516,135,509,142,511,134,525,120,508,122,486,120,508,110,489,111,501,103},
 new[]{453,119,507,106,536,105,540,113,497,125});
 Clip(4,78,241,new[]{22,192,33,180,49,175,56,169,74,173,86,176,96,184,108,188,117,188,124,191,127,197,121,204,111,210,116,216,115,221,95,232,91,239,88,233,99,222,79,228,60,232,47,241,46,235,64,223,79,211,53,219,39,219,54,208,26,210,43,200,24,201,44,192,63,191,55,184,33,185},
 new[]{5,214,54,194,90,191,85,203,11,219,7,229,53,235,105,232,135,211,126,191,91,178,108,178,143,192,150,211,146,222,113,236,36,241,3,226});
 Clip(5,225,240,new[]{168,187,180,178,193,175,204,178,217,167,232,171,245,185,252,191,259,189,265,195,262,203,252,211,263,216,263,223,249,234,251,223,234,228,218,231,197,238,193,236,209,224,226,211,193,222,201,211,176,216,190,205,180,206,195,196,178,193,199,192,183,180},
 new[]{153,208,176,222,216,205,226,208,184,226,163,231,199,239,247,231,279,213,281,194,231,158,260,166,291,193,299,222,286,238,244,247,190,244,154,234});
 }
 void LoadMira(){
 var raw=Resources.Load<TextAsset>("KaiMotion/MiraCrimson");
 var tex=new Texture2D(2,2);tex.LoadImage(raw.bytes);var src=tex.GetPixels32();
 int[,] marks={
 {0,60,35,98,36,37,36,65,46,63,50,95,21,96},
 {86,171,137,98,156,52,140,72,160,74,154,95,116,95},
 {190,300,263,97,286,54,270,72,288,75,276,84,234,95},
 {303,448,412,97,435,53,415,72,433,77,407,84,365,95},
 {0,122,71,170,87,132,68,145,101,147,84,156,38,167},
 {123,246,196,170,212,132,199,145,225,157,211,163,171,168},
 {247,344,312,170,325,135,308,151,329,157,334,168,283,168}};
 for(int frame=0;frame<7;frame++){
 var cell=artKai[64+frame]=new Cel();
 int ox=marks[frame,2],oy=marks[frame,3];
 for(int i=0;i<5;i++)cell.joints[i]=new Vector2(marks[frame,4+2*i]-ox,marks[frame,5+2*i]-oy)*1.45f;
 cell.joints[5]=Vector2.Lerp(cell.joints[0],cell.joints[1],.39f);
 cell.joints[6]=cell.joints[5]+new Vector2(-48,0);cell.joints[7]=cell.joints[1]+new Vector2(-44,12);
 for(int j=0;j<Side;j++)for(int i=0;i<Side;i++){
 int x=ox+Mathf.RoundToInt((i-96)/1.45f),y=oy+Mathf.RoundToInt((j-BaseY)/1.45f);
 if(x<marks[frame,0]||x>=marks[frame,1]||y<(frame<4?24:108)||y>=oy)continue;
 if(frame==4&&x<37&&y>=141&&y<=156)continue;
 var c=src[(174-y)*448+x];
 int peak=Mathf.Max(c.r,Mathf.Max(c.g,c.b));if(peak<3)continue;
 c.a=(byte)Mathf.Min(255,peak*25);cell.image[j*Side+i]=c;}
 SealArmor(cell);}
 Destroy(tex);Resources.UnloadAsset(raw);}
 static readonly int[] miraDash={64,65,66,67};
 static readonly int[] miraSlash={65,66,67,68,69};
 static readonly int[] miraRise={70,65,67,69,68};
 void Mira(float x,float y,float scale,int dir,float attack,float jump,bool team){
 bool solo=miraActive&&!team;
 if(solo&&ChainCut(true,x,y,scale,dir))return;
 if(solo&&phase==Phase.Chain&&Opening&&skill<0&&move==6&&t>.55f*span&&HeroCut(radiant?2:1,x,y,scale,dir,Mathf.InverseLerp(.55f*span,span,t)))return;
 if(radiant){RadiantPose(x,y,scale,dir,solo||team);return;}
 float px=x*2,py=y*2;
 if(phase==Phase.Chain&&(solo||team)&&extra==0){
 float p=Mathf.Clamp01(t/span);
 if(Opening&&p<.61f){Animate(miraDash,p/.61f,px,py,scale,dir);return;}
 if(team&&!MiraTurn&&!Tandem){DrawMotion(65,66,jump,px,py,scale,dir);return;}
 if(choice==Link.Spin||choice==Link.Whirlpool){Animate(attacksKai[2],Release,px,py,scale,dir);return;}
 if(choice==Link.Rift){Animate(miraDash,Release,px,py,scale,dir);return;}
 if(choice==Link.Cloud||choice==Link.Storm){DrawMotion(64,70,Release,px,py,scale,dir);return;}
 if(!Opening&&choice==Link.None){DrawMotion(70,65,Ease(0,.26f,t),px,py,scale,dir);return;}
 float q=Opening?Mathf.InverseLerp(.61f,1,p):.22f+Release*.78f;
 if(step>0&&q<.21f){DrawMotion(70,65,q/.21f,px,py,scale,dir);return;}
 if(step==0&&skill<0&&move==7){DrawMotion(70,68,Ease(.45f,1,q),px,py,scale,dir);return;}
 if(Opening)q=move==8?Mathf.Repeat(q*1.99f,1):move==9?q:.52f+.48f*q;
 else q=Mathf.InverseLerp(.21f,1,q);
 Animate(choice==Link.Lava||choice==Link.Uppercut||step==0&&move==9?miraRise:miraSlash,q,px,py,scale,dir);
 if(q>.52f)for(int j=0;j<24;j++){
 float angle=(q-.52f)*5-1.4f-j*.056f;
 O(x+dir*(10+25*Mathf.Cos(angle)),y-20+22*Mathf.Sin(angle),j<8?1.6f:.9f,1,j<4?white:ink[move]);}
 }else if(solo&&phase==Phase.Warn&&(held||parry>0||ouch>0))DrawMotion(70,70,0,px,py,scale,dir);
 else if(solo&&phase==Phase.Rest&&nextEnemy)DrawMotion(70,64,Ease(.05f,.62f,t),px,py,scale,dir);
 else DrawMotion(64,64,0,px,py,scale,dir);}
 void ComboMeter(){
 string shade=hues[Tier];
 if(phase==Phase.Chain&&!Opening&&!AutoRush&&extra==0){Txt(classReport,6,389,210,15,Shade(priorSchool));}
 else Txt(instinct?"Killer Instinct":handoff?"Manual combo":ArtName,8,389,210,17,ink[move]);
 Txt(damageRate<100?"REPEAT   "+damageRate+"% DMG":Team?(Tandem?"Both":MiraTurn?Partner:"Kai"):Hero,8,412,210,14,damageRate<100?"FF8C69":white);
 Txt(runKind==4&&!instinct?step+" hits":step+" / "+(instinct?rushHits:MaxChain),214,395,101,22,step==0?white:shade);
 int meterCap=instinct?rushHits:runKind==4?20:MaxChain;
 for(int i=0;i<meterCap;i++){
 float unit=378f/meterCap;
 float left=326+unit*i;
 string color=hues[Mathf.Min(5,(i+1)/4)];
 float pop=i==step-1?5*(1-Ease(0,.19f,praiseAge)):0;
 Box(left,404-pop,unit-2,15+pop,i<step?color:"37344F");
 if(i<step)Box(left,404-pop,unit-2,3,white);
 if(i%4==3)Box(left,423,unit-2,3,color);
 }
 Txt(elements[Tier],711,396,133,17,shade);
 Txt((ComboPower*damageRate*.01f).ToString("0.00")+"x",844,394,106,22,white);
 }
 void Praise(){
 if(praiseAge>.59f||praiseHits<1)return;
 int rank=praiseHits>=16?6:praiseHits>=10?5:Mathf.Min(4,praiseHits-1);
 float age=praiseAge,fade=1-Ease(.38f,.59f,age);
 float pop=1+.28f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(age/.16f));
 int size=(int)((28+rank*4)*pop);
 float cy=172-age*39;
 string word=grades[rank],shade=shine[rank];
 font.fontSize=size;float width=font.CalcSize(new GUIContent(word)).x;
 if(width>418){
 size=Mathf.FloorToInt(size*416/width);font.fontSize=size;
 width=font.CalcSize(new GUIContent(word)).x;}
 float cx=turnDamage>0?375:259;
 var prev=GUI.color;
 var oldMatrix=GUI.matrix;
 GUIUtility.RotateAroundPivot(-4+2*Ease(0,.2f,age),new Vector2(cx,cy));
 float half=Mathf.Min(222,width*.5f+24);
 void Stripe(float x,float y,float w,float h,string col,float alpha){
 Color tint=C(col);tint.a=fade*alpha;GUI.color=tint;
 GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
 string edge=rank==6?"FF395F":rank==5?"844AFE":rank==4?hues[Mathf.Max(1,Tier)]:shade;
 for(int j=0;j<7;j++){
 float line=size*.18f;
 float offset=(3-j)*4;
 Stripe(cx-half+offset,cy-line*3.5f+j*line,half*2,line+1,"100D26",.86f);}
 if(rank>=5){
 for(int i=0;i<11;i++){
 float sx=cx-half+Mathf.Repeat(age*850+i*7,2*half);
 Stripe(sx,cy-size*.6f,4,size*1.2f,edge,.36f-i*.028f);}
 for(int d=-1;d<=1;d+=2){
 Stripe(cx-half-5,cy+d*(size*.64f+6),half*2+10,2,shade,.97f);
 if(rank==6)for(int i=-3;i<=3;i++)Stripe(cx+i*17-5,cy+d*(size*.64f+12),10,3,gold,1);}
 }
 Stripe(cx-half+12,cy-size*.63f,half*1.8f,3,edge,1);
 Stripe(cx-half*.8f-12,cy+size*.63f,half*1.8f,3,edge,1);
 for(int j=0;j<rank+3;j++){
 float sign=j%2==0?1:-1;
 Stripe(cx+sign*(half-9+age*56)-12,cy+(j-3)*6,26,2,edge,.8f);}
 
 void Print(float dx,float dy,string c){
 Color color=C(c);color.a=fade;GUI.color=color;
 GUI.Label(new Rect(cx-235+dx,cy-size*.5f-5+dy,470,size+10),word,font);}
 for(int j=0;j<8;j++){float a=j*.785398f;Print(Mathf.Cos(a)*3,Mathf.Sin(a)*3+2,dark);}
 Print(0,4,rank>=4?"E5316A":"514284");Print(0,2,edge);Print(0,0,age<.09f?white:shade);
 for(int j=0;j<3+rank*4;j++){
 float a=j*2.4f+age*1.4f;
 float sx=cx+Mathf.Cos(a)*(width*.55f+9+age*37),sy=cy+Mathf.Sin(a)*(size*.62f+age*35);
 float radius=1+Mathf.Abs(Mathf.Sin(age*17+j))*(rank+2);
 Color color=C(rank>=4?ink[j%6]:shade);color.a=fade;GUI.color=color;
 GUI.DrawTexture(new Rect(sx-radius,sy-1,radius*2,2),Texture2D.whiteTexture);
 GUI.DrawTexture(new Rect(sx-1,sy-radius,2,radius*2),Texture2D.whiteTexture);}
 GUI.matrix=oldMatrix;GUI.color=prev;}
 float oldX=113,oldY=174,oldB=360,oldH=174,labelX,labelY;
 float Ease(float a,float b,float value)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,value));
 void ElementArt(float x,float y){
 bool casting=phase==Phase.Chain&&Elemental(choice);
 Link spell=casting?choice:previousLink;
 if(!Elemental(spell)||!casting&&fx<=0)return;
 float q=casting?Release:1+Mathf.Clamp01(1-fx/.34f);
 float energy=Mathf.Min(Ease(0,.32f,q),1-Ease(1.35f,2,q));
 if(energy<=.01f)return;
 float cy=y-26;
 float spin=clock*9;
 if(spell==Link.Cloud){
 float top=Mathf.Max(49,cy-78);
 for(int i=0;i<11;i++){
 float xx=x+(i-5)*8*energy,yy=top+Mathf.Sin(i*4+spin*.5f)*4;
 float r=(11+6*Mathf.Sin(i*.32f))*energy;
 O(xx,yy+3,r,r*.7f,"809CFF");O(xx,yy,r,r*.71f,"282557");
 O(xx-3,yy-4,r*.75f,r*.45f,"484879");}
 for(int i=0;i<19;i++){
 float xx=x-40+i*4.5f,yy=top+9+Mathf.Repeat(i*17+clock*124,35);
 L(xx,yy,xx-2,yy+4,0,"9DAEFF");}
 for(int j=-2;j<=2;j++){
 float px=x+j*15,py=top+6;
 float fall=Ease(.32f+.09f*Mathf.Abs(j),.95f,q);
 if(fall<=0||q>1.76f-.09f*Mathf.Abs(j))continue;
 for(int n=1;n<=9;n++){
 float f=n/9f,xx=x+j*(15-f*11)+Mathf.Sin(n*43+j+Mathf.Floor(clock*27))*8;
 float yy=Mathf.Lerp(top+6,cy+8,f*fall);
 L(px,py,xx,yy,1,"5858FF");L(px,py,xx,yy,0,j==0?white:"A8F9FF");
 if(n==5)L(xx,yy,xx+j*6,yy+10,0,"C1CDFF");
 px=xx;py=yy;}}
 }else if(spell==Link.Lava){
 float ground=Mathf.Min(207,Y(174)+camRise);
 for(int i=-3;i<=3;i++){
 float xx=x+i*13;
 float h=(ground-cy+49-Mathf.Abs(i)*11)*Ease(.16f+Mathf.Abs(i)*.11f,.95f,q)*energy;
 O(xx,ground-2,14*energy,4*energy,"E62E24");
 for(int j=0;j<22;j++){
 float f=j/22f,xx2=xx+Mathf.Sin(spin+j*.42f+i)*f*5;
 float yy=ground-h*f,r=(9-f*7)*energy;
 O(xx2,yy,r,h/32+1,"CF2717");O(xx2-1,yy,r*.62f,h/32+1,"FF8627");
 if(j%4!=0)O(xx2,yy,r*.21f,h/32+1,"FFF494");}
 O(xx+Mathf.Sin(i*22+spin)*7,ground-h-12*energy,2*energy,3*energy,gold);}
 }else if(spell==Link.Whirlpool){
 for(int j=0;j<100;j++){
 float a=spin+j*.23f,f=j/100f;
 float r=energy*(14+f*36);
 float xx=x+Mathf.Cos(a)*r,yy=y-66*f+Mathf.Sin(a)*r*.22f;
 O(xx,yy,4*energy,2.6f*energy,"226CBE");
 O(xx,yy-2,3*energy,1.5f*energy,j%5==0?white:"49F6F8");
 if(j%6==0)O(xx+8*Mathf.Sin(a),yy-8,1,2,white);}
 }else{
 for(int i=0;i<8;i++){
 float a=i*.785398f+.55f;
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 float r=38*(1-Ease(.25f,1,q))+58*Ease(1,2,q);
 float xx=x+dx*r,yy=cy+dy*r;
 for(int j=-4;j<=4;j++)L(xx-dy*j,yy+dx*j,xx+dx*23*energy,yy+dy*23*energy,0,j<0?"6793FF":"B9FCFF");
 L(xx,yy,xx+dx*20*energy,yy+dy*20*energy,0,white);
 if(q>=1)O(xx,yy,2*energy,2*energy,white);}
 }
 }
 float defenseAge=1;
 bool deflected;
 float missAge=1;
 void Miss(){perfectRun=0;missAge=0;defenseAge=1;praiseAge=10;}
 void DefenseBanner(){
 bool missed=missAge<.64f&&missAge<defenseAge;
 if(!missed&&defenseAge>=.57f)return;
 float q=missed?missAge/.64f:defenseAge/.57f;
 float pop=Mathf.Sin(Mathf.PI*Mathf.Clamp01(q*3.6f));
 float fade=1-Ease(.62f,1,q);
 float x=223+(missed?Mathf.Sin(q*37)*7*(1-q):0),y=182-q*32;
 string color=missed?"FF3949":deflected?"FFE34E":"6EF7FF",shadow=missed?"9C0024":deflected?"FC5019":"2551FB";
 var saved=GUI.matrix;var prev=GUI.color;
 GUIUtility.RotateAroundPivot(deflected?-7:4,new Vector2(x,y));
 GUIUtility.ScaleAroundPivot(Vector2.one*(1+.23f*pop),new Vector2(x,y));
 void Bar(float dx,float dy,float w,float h,string c){
 var tint=C(c);tint.a=fade;GUI.color=tint;
 GUI.DrawTexture(new Rect(x+dx,y+dy,w,h),Texture2D.whiteTexture);}
 for(int i=-5;i<=5;i++)Bar(-102-i*2,i*5-2,204,5,"120F2A");
 Bar(-96,-28,217,3,color);Bar(-122,26,210,4,shadow);
 for(int i=0;i<14;i++){
 float d=i%2==0?1:-1;
 float dx=d*(96+q*(20+i*3)),dy=(i%7-3)*10;
 Bar(dx-10,dy,20,2,i%3==0?white:color);
 if(i%3==0)Bar(dx-1,dy-7,2,14,white);}
 font.fontSize=missed?49:deflected?40:36;
 void Stamp(int dx,int dy,string c){
 var tint=C(c);tint.a=fade;GUI.color=tint;
 GUI.Label(new Rect(x-128+dx,y-32+dy,256,64),missed?"MISSED!":deflected?"PARRY!":"BLOCK!",font);}
 Stamp(3,5,shadow);Stamp(0,2,color);Stamp(0,-1,!missed&&q<.25f?white:color);
 GUI.matrix=saved;GUI.color=prev;
 }
 void ImpactFlourish(float x,float y,float u,float v){
 if(defenseAge<.38f){
 float q=defenseAge/.38f;
 float r=24+q*(deflected?38:13);
 string glow=deflected?"FFD54C":"61EFFF";
 for(int i=-28;i<28;i++){
 float a=i*.049f;
 float xx=x+r*Mathf.Cos(a),yy=y-22+r*Mathf.Sin(a);
 if(i%7<5||q<.45f){
 O(xx,yy,3*(1-q),3*(1-q),deflected?"FF712D":"3554ED");
 O(xx,yy,1.7f*(1-q),1.7f*(1-q),i%4==0?white:glow);}
 if(i%4==0){
 float d=r+12+q*(i%9+14);
 L(xx,yy,x+d*Mathf.Cos(a),y-22+d*Mathf.Sin(a),0,glow);}
 }
 }
 if(fx<=0||step<2)return;
 float age=Mathf.Clamp01(1-fx/.34f);
 float scale=Mathf.Min(1,step/20f);
 float radius=(22+scale*64)*(1-(1-age)*(1-age));
 string hot=Tier==0?ink[move]:hues[Tier];
 float cx=u-impactDir*11,cy=v-28;
 int rays=5+Mathf.Min(step,30);
 for(int i=0;i<rays;i++){
 float a=i*2.39996f+step*.72f;
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a)*.77f;
 float dist=radius*(.82f+.12f*(i%5));
 float len=(1-age)*(5+scale*(i%4+1)*7);
 float xx=cx+dist*dx,yy=cy+dist*dy;
 if(i%4==0&&step>=8&&age<.42f)L(xx,yy,xx+dx*len,yy+dy*len,1,hot);
 L(xx,yy,xx+dx*len,yy+dy*len,0,i%3==0?white:hot);
 if(step>=12&&i%3==0&&age<.7f){
 float star=5*(1-age);
 L(xx-star,yy,xx+star,yy,0,white);L(xx,yy-star,xx,yy+star,0,white);}
 }
 if(step<5)return;
 int rings=step>=20?3:step>=10?2:1;
 for(int n=0;n<rings;n++){
 float rot=step*.7f+n*1.12f+age*1.6f;
 float dx=Mathf.Cos(rot),dy=Mathf.Sin(rot);
 for(int j=0;j<54;j++){
 float a=j*.11636f+age*4;
 if(j%9>6||age>.85f)continue;
 float xx=Mathf.Cos(a)*radius*(1+n*.17f),yy=Mathf.Sin(a)*radius*.4f;
 float w=(1-age)*(n==0?1.9f:1.2f);
 O(cx+xx*dx-yy*dy,cy+xx*dy+yy*dx,w,w,j%6==0?white:n==2?gold:hot);}
 }
 }
 void ComboBurst(float x,float y){
 if(fx<=0||Tier==0)return;
 float q=Mathf.Clamp01(1-fx/.34f),life=1-q;
 float r=11+52*(1-life*life);
 bool nova=Tier==5;
 if(Tier==1||nova){
 for(int j=0;j<6;j++){
 float a=j*1.0472f+step;
 float px=x,py=y;
 for(int n=1;n<=6;n++){
 float offset=Mathf.Sin(n*39+j*7+Mathf.Floor(clock*33))*9*life;
 float xx=x+Mathf.Cos(a)*n*r/6-Mathf.Sin(a)*offset;
 float yy=y+Mathf.Sin(a)*n*r/6+Mathf.Cos(a)*offset;
 if(q<.6f)L(px,py,xx,yy,1,"724CFF");
 L(px,py,xx,yy,0,q<.65f?white:"BA9DFF");px=xx;py=yy;
 }}}
 if(Tier==2||nova){
 for(int i=0;i<23;i++){
 float px=x+Mathf.Cos(i*2.4f)*r*.58f+5*Mathf.Sin(clock*32+i);
 float py=y+14-q*(42+i%6*9)+Mathf.Sin(i*17)*10;
 O(px,py,4*life,9*life,"FC3927");O(px,py+2,2*life,6*life,"FFCB46");
 }}
 if(Tier==3||nova){
 for(int j=0;j<50;j++){
 float a=j*.12566f+q*4;
 float py=y+Mathf.Sin(a)*r*.34f-q*18;
 O(x+Mathf.Cos(a)*r,py,3*life,2*life,j%3==0?white:"36CAFF");
 if(j%3==0)O(x+Mathf.Cos(a)*r*1.2f,py-24*Mathf.Sin(q*3.14f+j*.06f),1.8f*life,3*life,"95F4FF");
 }}
 if(Tier>=4){
 float size=r*(nova?1.52f:1);
 for(int i=0;i<32;i++){
 float a=i*.19635f+step;
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 float d=size*(1+.18f*Mathf.Sin(i*7));
 L(x+dx*d*.71f,y+dy*d*.71f,x+dx*d,y+dy*d,q<.42f?1:0,i%2==0?gold:"FF6437");
 O(x+dx*size*.73f,y+dy*size*.73f,4*life,4*life,nova?"FF68A5":"FF9238");}
 if(q<.22f)O(x,y,21*(1-q/.22f),21*(1-q/.22f),white);
 }}
 void SpecialEffects(float u,float v){
 bool storm=choice==Link.Storm||fx>0&&previousLink==Link.Storm;
 bool slash=choice==Link.Slash||fx>0&&previousLink==Link.Slash;
 if(!storm&&!slash)return;
 float q=choice!=Link.None?Release:1+Mathf.Clamp01(1-fx/.34f);
 if(slash){
 float side=choice==Link.Slash?(MiraTurn?-1:1):impactDir;
 float start=-2.1f+q*2.75f;
 for(int j=0;j<39;j++){
 float a=start-j*.058f;
 float r=39+q*9;
 float px=u+side*(Mathf.Cos(a)*r-13),py=v-33+Mathf.Sin(a)*r*.75f;
 float w=(1-j/40f)*Mathf.Min(1,q*3)*(2-q);
 if(w>.06f){
 O(px,py,3*w,3*w,"DA224D");
 O(px,py,1.6f*w,1.6f*w,j<17?white:"FF9136");}}
 }
 if(!storm)return;
 int tick=Mathf.FloorToInt(clock*26);
 // Stagger the outer lightning strikes around one central impact.
 for(int k=-5;k<=5;k++){
 float seed=k*79.3f+tick*4.27f;
 float stage=Mathf.Clamp01((q-.27f-Mathf.Abs(k)*.09f)*2.1f);
 if(stage<=0||q>1.34f+(.12f*(k+5)%.65f))continue;
 float end=u+k*14+Mathf.Sin(seed)*5;
 float ox=end+Mathf.Sin(seed+4)*36,oy=24;
 for(int n=1;n<=15;n++){
 float f=n/15f;
 float px=Mathf.Lerp(ox,end,f)+Mathf.Sin(seed+n*12.17f)*(1-f)*24;
 float py=Mathf.Lerp(24,v,f*stage);
 L(ox,oy,px,py,k==0?3:1,"4254C7");
 L(ox,oy,px,py,k==0?1:0,k%2==0?white:blue);
 if(n%4==0)L(px,py,px+Mathf.Cos(seed+n)*21,py+17,0,"929CFC");
 ox=px;oy=py;}
 if(stage>=.98f){O(end,v,9,2,blue);O(end,v,5,1,white);}}
 if(q>=1){
 float wave=(q-1)*85;
 for(int n=0;n<58;n++){
 float a=n*.11f;
 O(u+wave*Mathf.Cos(a),v+wave*.14f*Mathf.Sin(a),2,1,n%2==0?blue:white);}}
 }
 const string ZoomPref="Ashfall.BattleZoom";
 const int MinZoom=70,DefaultZoom=85,MaxZoom=120;
 int battleZoom=DefaultZoom;
 // Scale projected distance before the two-fighter safety clamp, including spell close-ups.
 float CameraDistance(float original)=>320f-(320f-original)*100f/battleZoom;
 void FrameDuel(float hero,float foe,bool attacking,bool defending){
 // Project both fighters inside the safe area, including cape and shake margins.
 float dt=BattleDelta;
 float left=Mathf.Min(hero,foe),right=Mathf.Max(hero,foe);
 float distance=right-left;
 float preferred=CameraDistance((attacking||defending?-10:-38)+ImpactZoom);
 
 float limit=320*(1-distance/336f);
 float pushIn=salvo?dt*300f*Ease(0,.2f,castAge)*100f/battleZoom:0;
 zoom=Mathf.Min(limit,Mathf.Lerp(zoom,Mathf.Min(preferred,limit),1-Mathf.Exp(-dt*8))+pushIn);
 float half=168/Z(0);
 float center=(left+right)*.5f-240;
 float target=defending?Mathf.Lerp(center,hero-113,.44f):center*.63f+(attacking&&Team?35:0);
 float low=right-240-half,high=left-240+half;
 float smooth=Mathf.Lerp(pan,Mathf.Clamp(target,low,high),1-Mathf.Exp(-dt*(defending?12:7)));
 pan=Mathf.Clamp(smooth,low,high);
 }
 void LateUpdate(){
 if(page!=Page.Battle||replaying)return;
 // Render the actual contact once before holding it for the existing hit stop.
 if(freeze>0 && bodyContactFrame!=Time.frameCount && shotContactFrame!=Time.frameCount && faultFrame!=Time.frameCount)return;
 System.Array.Clear(pixels,0,pixels.Length);
 if(cinema&&Enabled(18)&&film>.22f){ExecuteScene();Finish();return;}
 if(ultimate>=0||entry>0){Director();Finish();return;}
 bool chain=phase==Phase.Chain,warn=phase==Phase.Warn;
 float p=chain?Mathf.Min(1,t/span):warn?Mathf.Min(1,t/Impact):0;
 float reach=Ease(.77f,1,p),run=Ease(.09f,.80f,p),depth=0,bDepth=0;
 float ax=113,ay=174,bx=360,by=174;
 int dir=1;
 float recoil=Mathf.Max(0,flash/.32f),hurt=Mathf.Max(0,ouch/.34f);
 sprint=windup=upper=heel=crouch=airborne=follow=stride=0;
 bloom=Mathf.MoveTowards(bloom,expanded&&phase==Phase.Pick?1:0,BattleDelta*4.6f);
 enemyRun=enemyAir=enemyCoil=0;angleKick=0;
 
 if(chain){
 if(Opening){
 // Ease into a steady sprint, then plant and coil before striking.
 float r=Mathf.Clamp01((p-.065f)/.73f);
 float dist=r<.14f?r*r/.28f:r>.86f?.86f-(1-r)*(1-r)/.28f:r-.07f;
 ax=113+dist/.86f*197+13*Ease(.81f,1,p);
 stride=(ax-113)/60f;
 sprint=Ease(0,.15f,r)*(1-Ease(.82f,1,r));
 crouch=.52f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(p/.14f))+Ease(.7f,.84f,p)*(1-Ease(.84f,.99f,p));
 windup=Ease(.67f,.84f,p)*(1-Ease(.84f,.98f,p));
 reach=Ease(.84f,1,p);
 if(move==0||move==5||move==9){upper=reach;}
 if(skill<0){
 float leap=Mathf.Sin(Mathf.PI*Ease(.18f,1,p));
 if(move==0)ax+=21*Mathf.Sin(p*Mathf.PI);
 if(move==1)ay+=7*leap;
 if(move==4)ay-=18*leap;
 if(move==5)ay-=47*leap;
 if(move==6){ax+=22*leap;ay-=9*leap;}
 if(move==7)ax-=42*leap;
 if(move==8){ay-=26*leap;ax+=18*Mathf.Sin(p*6.28f)*leap;}
 if(move==9)ay-=68*leap;
 }
 if(move==1){ay+=3*reach;}
 if(move==2){ax-=8*reach;ay-=36*Mathf.Sin(Mathf.PI*Ease(.48f,1,p));crouch+=reach*.6f;}
 if(counterChain){
 bx=Mathf.Lerp(counterOrigin,360,Ease(0,.7f,p));
 ax=Mathf.Lerp(113,323,Ease(.05f,.88f,p));
 ay=174-14*Mathf.Sin(p*Mathf.PI);
 }
 if(move==3){heel=Ease(.74f,.99f,p);angleKick=Mathf.Lerp(.24f,-.87f,reach);ax+=7*reach;ay-=5*reach;}
 }else{
 float arc=Mathf.Sin(p*Mathf.PI);
 float target=174-heightBoss+camRise;
 float close=Ease(.33f,1,p);
 float pursuit=Ease(0,.38f,p);
 bool high=heightBoss>18;
 airborne=Mathf.Clamp01(heightBoss/42);
 ax=323-arc*22+Release*7;
 ay=target+Mathf.Min(heightBoss,60)*(1-pursuit)-arc*(high?18:5);
 if(MiraTurn){ax-=33*Ease(0,.48f,p);}
 if(choice==Link.Slash){
 ax+=12*Release;ay-=18*Mathf.Sin(Release*Mathf.PI);
 }else if(choice==Link.Storm){
 ax-=24*Release;ay+=3*Release;
 }else if(choice==Link.Uppercut){
 upper=Release;ay+=6*Mathf.Sin(Release*Mathf.PI);
 }else if(choice==Link.Dive){
 heel=Release;ay-=30*Mathf.Sin(Release*2.4f);
 }else if(choice==Link.Jab){ax+=6*Release;}
 reach=Release;windup=1-close;
 }
 }else if(warn){
 float wind=Ease(0,.28f,p)*(1-run);
 enemyCoil=Ease(.09f,.4f,p)*(1-Ease(.65f,.99f,p));
 bx=Mathf.Lerp(360+wind*14,166,run);
 if(currentBlow==aiU||currentBlow==aiK){
 float close=Ease(.09f,.80f,p);
 bx=Mathf.Lerp(strike>0?166:360,160,close)+22*Mathf.Sin(close*Mathf.PI);
 by+=12*Mathf.Sin(close*Mathf.PI)-9*Ease(.77f,1,p);
 reach=Ease(.63f,1,p);
 }else if(enemy==2){
 float flight=Ease(.36f,1,p);if(strike>0)bx=166;
 bx=strike>0?166+88*Mathf.Sin(flight*Mathf.PI):Mathf.Lerp(360,166,run);
 enemyAir=Mathf.Sin(Mathf.PI*flight);
 by-=Mathf.Max(20,85-juggleY)*enemyAir;reach=Ease(.75f,1,p);
 }else{
 if(enemy==1&&strike>0)bx=166+96*Ease(0,.34f,p)-96*run;
 enemyStride=(360-bx)*.123f;
 enemyRun=Ease(.34f,.5f,p)*(1-Ease(.84f,1,p));
 by-=Mathf.Abs(Mathf.Cos(enemyStride))*3*enemyRun;
 reach=Ease(enemy==0?.77f:.68f,1,p);}
 }else if(phase==Phase.Rest||phase==Phase.End){
 float f=Ease(.1f,.78f,t);airborne=Mathf.Sin(Mathf.PI*f);
 ax=Mathf.Lerp(oldX,113,f);ay=Mathf.Lerp(oldY,174,f)-26*Mathf.Sin(f*Mathf.PI);
 bx=Mathf.Lerp(oldB,360,f);by=Mathf.Lerp(oldH,174,f);
 }else{oldX=113;oldY=174;oldB=360;oldH=174;}
 if((chain||warn)&&extra==0){oldX=ax;oldY=ay;oldB=bx;oldH=by;}
 facing=chain&&MiraTurn?-1:dir;
 bx+=drift;ax+=push+chase;
 if(chain&&!Opening){
 // Vault across the target, then spring back to the attacking side.
 if((previousLink==Link.Spin||previousLink==Link.Back)&&t<.47f*Tempo){
 float back=Ease(.08f,.47f,t/Tempo);
 ax=Mathf.Lerp(bx+31+60*Ease(0,.15f,t),ax,back);
 ay=Mathf.Lerp(by+camRise-heightBoss,ay,back)-48*Mathf.Sin(back*Mathf.PI);
 dir=back<.5f?-1:1;
 }
 if(choice==Link.Back){float f=Ease(0,.66f,Release);ax=Mathf.Lerp(ax,bx+43-14*Release,f);ay-=16*Mathf.Sin(f*Mathf.PI);dir=f>.48f?-1:1;}
 else if(choice==Link.Spin&&!MiraTurn){
 float turn=Release;
 ax=Mathf.Lerp(ax,bx+31,turn);
 ay-=39*Mathf.Sin(turn*Mathf.PI);
 dir=turn>.48f?-1:1;
 }else if(choice==Link.Rift&&!MiraTurn){
 ax=Mathf.Lerp(ax,bx-28,Release)-36*Mathf.Sin(Release*Mathf.PI);
 ay-=8*Mathf.Sin(Release*Mathf.PI);
 }
 }
 if(!warn)by+=camRise-heightBoss;
 if(phase==Phase.Slam){
 float vault=Ease(0,KickContact,t);
 float land=crashAge<0?0:Ease(0,.16f,crashAge);
 bx=crashAge<0?360+drift:oldB;
 ax=Mathf.Lerp(slamStartX,bx-24-21*land,vault);
 ay=Mathf.Lerp(slamStartY,by-22*(1-land),vault)-29*Mathf.Sin(vault*Mathf.PI);
 }
 if(warn&&volley){bx=360-20*reach;by=174-10*Mathf.Sin(p*Mathf.PI);
 if(pattern!=0){
 float arc=Mathf.Sin(p*Mathf.PI);
 if(Shape==2||Shape==6)by-=43*arc;
 if(Shape==3||Shape==4)bx-=86*arc;
 if(Shape==1)by+=8*arc;
 }}else if(warn)bx+=push*reach;
 if((phase==Phase.Rest||phase==Phase.End)&&launched){
 ay=Mathf.Min(ay,by+Mathf.Lerp(-18,42,Ease(0,.5f,t)));}
 
 if(warn&&strike>0){
 if(volley&&!priorCast)bx=Mathf.Lerp(166+push,bx,Ease(0,.42f,p));
 if(!volley&&priorCast)bx=Mathf.Lerp(345,bx,Ease(0,.78f,p));
 if(!volley&&!priorCast)bx=166+push+(currentBlow==aiB?96:currentBlow==aiD?35:25)*Mathf.Sin(p*Mathf.PI);
 }
 if(warn||phase==Phase.Rest||phase==Phase.End){
 ay-=juggleY;by-=bossY;
 if(juggleY>0){ay+=camRise;by+=camRise;by=Mathf.Clamp(by,91,181);}
 if(warn&&Tech>=0&&!volley)TechPose(p,ref bx,ref by);
 if(warn)by=Mathf.Clamp(by,112+Rank*.8f,181);
 if(warn&&strike>0&&!volley&&priorCast)bx=Mathf.Lerp(345,166+push,Ease(.09f,.8f,p));
 if(warn&&volley&&priorCast)bx=345;
 }
 by-=VisualLift();
 if(phase==Phase.Duet){bx=320+drift;ax=bx-34;ay=by;by-=9*Mathf.Sin(t*11);depth=bDepth=0;}
 if(assisting){ax=bx-39;ay=by;dir=1;}
 if(stringActive)StringPositions(ref ax,ref ay,bx,by,ref dir);
 if(salvo&&Martial(choice))MartialPositions(ref ax,ref ay,ref bx,ref by,ref dir);
 else if(salvo&&Shot(choice)){dir=MiraTurnAtHit?-1:1;ax=bx-dir*(46+75*Ease(0,ShotTravel,castAge));ay=by;}
 else if(salvo){float lift=Ease(0,.18f,castAge)*(1-Ease(.68f,.885f,castAge));ax-=26*lift;ay-=12*lift;by-=lift*(9+6*Mathf.Sin(castAge*19));}
 if(relayActive)RelayFrame(ref ax,ref ay,ref bx,ref by);
 if(gateTransit)GatePositions(ref ax,ref ay,ref bx,ref by);
 if(grabbing){ax=bx-23;ay=by;dir=1;depth=0;}
 if(extra!=0)ExtraPath(ref ax,ref ay,bx,by,p);
 if(below&&descent<1){float drop=27*Mathf.Sin(descent*Mathf.PI);ay-=drop;by-=drop*.7f;}
 if(!warn)enemyAir=Mathf.Clamp01(heightBoss/42);
 float sky=altitude*.42f;
 tilt=Mathf.Lerp(tilt,-(warn?reach*.15f:0)+sky*.42f+altitude*.22f+recoil*impactDir*.38f,1-Mathf.Exp(-14*BattleDelta));
 squash=.12f*recoil+enemyCoil*.1f;
 squash+=.29f*Mathf.Sin(Mathf.PI*landing/.32f);
 trackY=Mathf.Lerp(trackY,Mathf.Clamp((174-ay)*.23f,0,22),1-Mathf.Exp(-13*BattleDelta));
 FrameDuel(ax,bx,chain||phase==Phase.Slam,warn);

 shake=(recoil+hurt+landing*4)*Mathf.Sin(clock*95)*3;
 Horizons();
 if(NewStage&&!below&&altitude<=.02f)Balcony();
 if(below||altitude>.02f||ClassicStage||NewStage)Floor();
 float x=X(ax,depth),y=Y(ay,depth),u=X(bx,bDepth),v=Y(by,bDepth);
 ShiftActors(ref x,ref y,ref u,ref v,ref dir);StyleShift(ref x,ref y,ref u,ref v,ref dir);impactX=u*2;impactY=v*2-62;
 labelX=Mathf.Clamp(u*2,135,825);labelY=Mathf.Max(128,v*2-184);
 if(camRise<8){FloorShade(x,Y(174),Z(depth),Mathf.Max(0,Y(174)-y));FloorShade(u,Y(174),1.24f*Z(bDepth),Mathf.Max(0,Y(174)-v));}
 else if(!below&&camRise<960)SkyObjects();
 if(chain&&heightBoss>6&&rise>135){
 LaunchWind(u,v,Z(bDepth),rise);
 if(!Opening&&ay<161)LaunchWind(x,y,Z(depth),rise*.78f);
 }
 if((warn||phase==Phase.Rest)&&juggleY>5)LaunchWind(x,y,Z(depth),juggleV);
 string fire=ink[move];
 if(!stringActive&&chain&&step>0&&choice==Link.Jab)for(int n=0;n<7;n++){
 float sx=MiraTurn?u+23:x+7;
 float sy=v-31+n*2;
 L(sx,sy,sx+(MiraTurn?-1:1)*Release*(13+n*2),sy,0,n%2==0?white:fire);}
 menuX=x*2;menuY=y*2-147;
 if(chain){
 for(int j=0;j<10;j++){
 float f=Mathf.Repeat(clock*2+j*.31f,1);
 if(sprint>.1f){
 float dust=x-f*39;
 O(dust,Y(173)-f*6,3*(1-f),2*(1-f),"A58B97");
 L(x-13-f*37,y-7-j*3,x-16-f*45,y-7-j*3,0,j%3==0?fire:"7876BA");}}
 if((upper>.1f||heel>.2f)&&!MiraTurn){
 float angle=move==3&&step==0?angleKick:heel>.2f?Mathf.Lerp(-1.6f,.52f,reach):Mathf.Lerp(.5f,-.86f,upper);
 float cy=y-(heel>.2f?15:16);
 for(int i=0;i<24;i++){
 float a=angle+(heel>.2f?-1:1)*i*.055f;
 float rad=31-i*.16f;
 O(x+dir*Mathf.Cos(a)*rad,cy+Mathf.Sin(a)*rad,i<12?2:1,i<12?2:1,i<7?white:blue);}}
 }
 if(landing>0){
 float wave=1-landing/.32f;
 for(int n=-14;n<=14;n++){
 float h=Mathf.Sin(wave*3.14159f)*(4+Mathf.Abs(n*7%13));
 L(u+n*wave*5,v,u+n*wave*6,v-h,0,n%3==0?white:fire);}}
 
 // Mira vaults to the far side, then trades strikes with Kai.
 float mx=X(55+Mathf.Min(0,push)*(warn||phase==Phase.Rest&&!nextEnemy?1:0)),my=Y(174),mp=0,mAir=0;
 int md=1;
 bool teaming=Team&&chain&&extra!=4&&!grabbing;
 if(teaming){
 float swing=Ease(.46f,.99f,p);
 float gap=(MiraTurn||Tandem)?Mathf.Lerp(66,37,swing):Mathf.Lerp(37,66,Ease(.01f,.6f,p));
 mx=u+(gap-Release*7)*Z(0);my=v;md=-1;
 mp=(MiraTurn||Tandem)?Ease(.58f,1,p):0;
 mAir=heightBoss>25?1:Mathf.Sin(p*Mathf.PI)*.5f;
 my-=Mathf.Sin(p*Mathf.PI)*(Tandem?34:move==5?16:7);
 if(step==0){
 float vault=Ease(.12f,.94f,p);mAir=Mathf.Sin(vault*Mathf.PI);
 mx=Mathf.Lerp(X(55),u+66*Z(0),vault);my=Y(174)-92*mAir;md=vault<.5f?1:-1;}
 if(Tandem&&p>.5f)for(int j=0;j<22;j++){
 float r=(j*23+clock*76)%44;
 L(mx+r,my-j*2,mx+r+6,my-j*2,0,j%2==0?white:ink[move]);}
 }else if(Team&&(phase==Phase.Rest||phase==Phase.End)&&nextEnemy){
 float back=Ease(.08f,.78f,t);
 mx=Mathf.Lerp(u+42,X(55),back);my=Mathf.Lerp(v,Y(174),back)-74*Mathf.Sin(back*Mathf.PI);
 md=back<.5f?-1:1;mAir=Mathf.Sin(back*Mathf.PI);}
 
 bool miraFront=miraActive&&!teaming&&!(Team&&nextEnemy&&(phase==Phase.Rest||phase==Phase.End));
 if(salvo&&Shot(choice)&&teaming){mx=u+dir*54*Z(0);my=v;}
 if(stringActive&&teaming){mx=u+dir*55*Z(0);my=v;}
 
 if(!relayActive&&phase!=Phase.Duet&&!(assisting&&radiant)&&mx>-44&&mx<524&&(altitude<.2f||teaming||Team&&nextEnemy)){
 if(altitude<.05f)FloorShade(mx,Y(174),Z(0),Mathf.Max(0,Y(174)-my));
 if((stringActive||salvo&&(Shot(choice)||Martial(choice)))&&teaming)SidePose(!MiraTurnAtHit,mx,my,Z(0),-dir,false);
 else if(miraFront){if(hp>0)SidePose(false,mx,my,Z(0)*.98f,1,false);}
 else if(miraHP>0)SidePose(true,mx,my,Z(0)*.98f,md,teaming);}
 if(!stringActive&&chain&&(choice==Link.Spin||choice==Link.Rift)&&Release>0){
 float cx=MiraTurn?mx:x,cy=(MiraTurn?my:y)-22;
 if(choice==Link.Spin){
 for(int j=0;j<56;j++){
 float a=Release*7.85f+1.57f-j*.089f;
 float radius=(39-j*.29f)*Ease(0,.32f,Release);
 O(cx+radius*Mathf.Cos(a),cy+radius*.36f*Mathf.Sin(a),j<14?2:1,j<12?2:1,j<10?white:j<29?"FFB447":"F74365");
 }
 }else{
 int side=MiraTurn?-1:1;
 for(int j=-7;j<=7;j++){
 float dx=cx-side*(12+Mathf.Abs(j)*2);
 L(dx,cy+j*2,dx-side*(56-6*Mathf.Abs(j))*Release,cy+j*2,0,j%3==0?white:"55ECD9");
 }
 }
 }
 negativeMix=impactLevel==0?0:.94f*(1-Ease(.037f,.112f,FaultAge));
 GroundShards(playerSlam?x:u,playerSlam?y:v);
 if(HasMode(RageBit))Aura(x,y);
 if(Enabled(13)&&chain&&step>=10&&(stringActive||salvo||queued)){
 for(int j=3;j>=1;j--)Spectral(x-dir*j*14,y-j*2,markHero,dir,Z(depth)*(.95f-.06f*j));
 }
 contactX=x;contactY=y;
 if(cinema||boss>0||t<.45f)Ash(u,v,Z(bDepth),warn?reach:0,recoil,enemy==2);
 if(warn&&Tech>=8)TechArt(p,x,y,u,v);
 SlamDebris(x,y);
 if(relayActive)RelayArt(x,y,u,v,Z(depth));
 else if(phase==Phase.Duet)DuetPose(u,v,Z(depth));
 else if(juggleY>4&&(warn||phase==Phase.Rest)&&!held&&parry<=0&&guard<=0)
 ShowHero(PartyArt(miraFront),juggleV>0?Motion.Hurt:Motion.Drift,juggleV>0?.34f:FallCycle,x,y,Z(depth),1,false);
 else if(salvo&&Martial(choice))MartialPose(x,y,u,v,Z(depth),dir);
 else if(salvo&&Shot(choice))ShotPose(x,y,Z(depth),dir);
 else if(stringActive)DrawString(x,y,Z(depth),dir);
 else if(grabbing)DrawGrip(x,y,Z(depth),miraFront);
 else if(extra!=0)DrawExtra(x,y,Z(depth));
 else if(flipping&&phase==Phase.Rest&&t<.84f)FlipPose(x,y,Z(depth),miraFront);
 else if(chain&&!Opening&&rise<0&&heightBoss>15&&!queued&&!Team)FallPose(x,y,Z(depth),miraFront);
 else if(phase==Phase.Slam)DrawSlam(x,y,u,v,Z(depth));
 else if((miraFront?miraHP:hp)>0&&PartyPose(miraFront,x,y,Z(depth),dir,warn&&(held||parry>0))){}
 else if(miraFront){if(miraHP>0||t<.45f)Mira(x,y,Z(depth),dir,reach,airborne,false);}
 else if(hp>0||t<.45f)Kai(x,y,Z(depth),dir,u,warn&&(held||parry>0));
 negativeMix=0;
 if(warn&&(held||ward)||parry>0||guard>0)
 for(int i=-17;i<=17;i++)P((int)x+21-i*i/32,(int)y-21+i,2,1,parry>0||guard>0?white:blue);
 if(burn>0)for(int i=0;i<15;i++)O(u+Mathf.Sin(i*32)*23,v-(clock*42+i*7)%34,1,2,i%2==0?gold:red);
 if(warn&&volley&&Tech<0){
 float source=guards>0&&Striker==floor?Mathf.Min(443,u+61):u;
 float sy=source==u?v:v-23;
 if(pattern!=0)BossSpell(p,x,y,source,sy);else SignatureArt(p,x,y,source,sy);
 Heraldry(p,x,y,source,sy);}
 Rupture(u,v);Destruction();
 if(skill>=0&&chain&&step==0)SkillArt(p,x,y);
 SpecialEffects(u,v);
 ComboBurst(u,v-25);
 ImpactFlourish(x,y,u,v);
 if(salvo&&Martial(choice))MartialArt(x,y,u,v);else if(salvo&&Shot(choice))ShotArt(x,y,u,v);else if(salvo)SalvoArt(u,v);else ElementArt(u,v);
 ShotBursts(u,v);
 if(fx>0||guard>0||ouch>0){
 float q=Mathf.Clamp01(1-Mathf.Max(fx,Mathf.Max(guard,ouch))/.38f);
 float cx=fx>0?u-impactDir*13:x+14,cy=fx>0?v-(move==2?9:30):y-22;
 string c=fx>0?fire:guard>0?gold:defenseAge<.4f?"4BDFFF":red;
 for(int i=0;i<22;i++){
 float a=i*2.4f,r=(27+i%5*8)*(1-(1-q)*(1-q)),dx=Mathf.Cos(a)+impactDir*.42f,dy=Mathf.Sin(a)-.42f;
 float gravity=31*q*q,tail=11*(1-q);
 if(q<.72f+i%4*.08f)L(cx+dx*r,cy+dy*r+gravity,cx+dx*(r+tail),cy+dy*(r+tail)+gravity,0,i%3==0?white:c);
 if(fx>0&&(move==1||move==4||move==8))O(cx+dx*r*.6f,cy+dy*r*.5f-q*28,5*(1-q),8*(1-q),i%3==0?gold:"F64922");
 if(fx>0&&(move==3||Team)){float radius=61*q;L(cx+radius*Mathf.Cos(a),cy+.46f*radius*Mathf.Sin(a),cx+radius*Mathf.Cos(a+.24f),cy+.46f*radius*Mathf.Sin(a+.24f),0,c);}
 if(fx>0&&move==2){float h=Mathf.Sin(q*3.14f)*(34+i%4*9);L(cx-32+i*3,v,cx-32+i*3,v-h,1,red);L(cx-32+i*3,v-h,cx-32+i*3,v-h+9,1,gold);}}
 if(fx>0&&recent==0&&q<.55f)DrawMotion(6,6,0,u*2,v*2,.9f,1);
 if(fx>0&&(move==0||move==5))for(int i=0;i<12;i++){
 float a=cx+Mathf.Sin(i*8+clock*40)*9,b=cx+Mathf.Sin((i+1)*8+clock*40)*9;
 L(a,cy-i*9,b,cy-i*9-9,1,blue);L(a,cy-i*9,b,cy-i*9-9,0,white);}
 O(cx,cy,12*(1-q),12*(1-q),white);}
 if(assisting)AidArt(u,v);else RoleFx(u,v);
 StyleArt(x,y,u,v);CelestialArt(x,y,u,v);BeyondArt(x,y,u,v);SuperFx(u,v);DuelSparks(x,y,u,v);Accent(u,v);OrbitFX(u,v);TargetRings(u,v);IsolateColor();Finish();CaptureDrill();}
 void Box(float x,float y,float w,float h,string c){GUI.color=C(c);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
 void Img(Texture2D tex,float x,float y,float scale,string tint="FFFFFF"){GUI.color=C(tint);GUI.DrawTexture(new Rect(x,y,tex.width*scale,tex.height*scale),tex);}
 GUIStyle font;
 void Txt(string s,float x,float y,float w,int size=18,string c="FFF3DC"){
 font.fontSize=size;
 var content=new GUIContent(s);
 float need=font.CalcSize(content).x;
 if(need>w-5)font.fontSize=Mathf.Max(8,Mathf.FloorToInt(size*(w-5)/need));
 GUI.color=C(c);GUI.Label(new Rect(x,y-6,w,size+22),content,font);}
 void Panel(float x,float y,float w,float h,string c="5C5278"){Box(x,y,w,h,c);Box(x+1,y+1,w-2,h-2,"100F21");Box(x+3,y+3,w-6,h-6,"21192D");Box(x+4,y+4,w-8,2,"38283D");Box(x+2,y+2,4,3,c);Box(x+w-6,y+h-5,4,3,c);}
 bool Button(Rect r,string label,string color){
 var ev=Event.current;bool over=r.Contains(ev.mousePosition);
 Panel(r.x,r.y,r.width,r.height,over?white:color);
 Txt(label,r.x,r.center.y-14,r.width,Mathf.Min(17,(int)(r.width/Mathf.Max(1,label.Length)*1.65f)),over?white:color);
 if(over&&ev.type==EventType.MouseDown&&ev.button==0){ev.Use();return true;}return false;}
 void ArtsMenu(Event e,Vector2 mouse){
 float f=Mathf.SmoothStep(0,1,bloom);
 float cx=menuX,cy=menuY+8+Mathf.Sin(clock*3)*3;
 Rect center=new Rect(cx-47,cy-20,94,40);
 bool hover=center.Contains(mouse);
 Box(cx-47,cy-16,94,40,dark);Panel(cx-47,cy-20,94,40,hover?white:gold);
 Txt(expanded?"Close":"ARTS",cx-47,cy-15,94,18,hover?white:gold);
 for(int i=0;i<5;i++)Box(cx-9+i*2,cy+20+i*2,18-i*4,2,gold);
 bool click=e.type==EventType.MouseDown&&e.button==0;
 if(click&&hover){expanded=!expanded;e.Use();return;}
 int focus=-1;
 if(f>.01f)for(int i=0;i<(Both?6:4);i++){
 int index=Art(i);
 float a=clock*2.4f+i*2.09f;
 float x=cx+((i>=4?307:i==3?150:(i-1)*150)+Mathf.Sin(a)*5)*f;
 float y=cy+((i==1?-86:i==3||i==5?48:-27)+Mathf.Cos(a)*5)*f;
 bool over=f>.8f&&new Rect(x-68,y-29,136,58).Contains(mouse);
 if(over)focus=index;
 float w=(over?140:130)*f,h=(over?60:54)*f;
 Box(x-w/2,y-h/2+5,w,h,dark);Panel(x-w/2,y-h/2,w,h,over?white:ink[index]);
 if(f>.74f){if(i>=4)Txt("TEAM  "+KeyName(12+i),x-65,y-23,130,13,white);else Txt(KeyName(12+i),x-65,y-23,130,14,white);Txt(arts[index],x-65,y+2,130,15,Shade(artType[index]));}
 if(over&&click){Choose(i);e.Use();return;}}
 if(focus>=0){Stripe(221,438,518,36,dark,.88f);Txt(desc[focus],225,442,510,16,white);}
 }
 const float BattleHeight=500;
 void OnGUI(){
 if(font==null)font=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,font=Resources.Load<Font>("CinzelDecorative-Bold"),fontStyle=FontStyle.Normal,wordWrap=false,padding=new RectOffset()};
 float viewH=page==Page.Battle?BattleHeight:540f;
 float z=Mathf.Min(Screen.width/960f,Screen.height/viewH);
 var old=GUI.matrix;Box(0,0,Screen.width,Screen.height,"09091B");
 GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*z)/2,(Screen.height-viewH*z)/2,0),Quaternion.identity,Vector3.one*z);
 GUI.BeginGroup(new Rect(0,0,960,viewH));
 var e=Event.current;var mouse=e.mousePosition;
 if(consumeMouseFrame==Time.frameCount&&e.type==EventType.MouseDown)e.Use();
 if(page!=Page.Battle){Menu();GUI.EndGroup();GUI.color=Color.white;GUI.matrix=old;return;}
 var styleView=GUI.matrix;StyleCamera();Landscape();
 if(ultimate>=0||entry>0){
 Stripe(0,0,960,500,dark,.78f);
 if(ultimate==0){GUI.color=new Color(1,1,1,Ease(.24f,.83f,ultTime));GUI.DrawTexture(new Rect(-96,-54,1152,648),Vista(12));}
 }
 if(altitude>0&&!below)CloudSea();
 if(!below)SkyPass();DepthLayer();Fracture();
 if(ultimate>=0){
 var view=GUI.matrix;float q=ultTime/1.82f;
 float pushIn=ultimate==0?.26f*(1-Ease(.1f,.5f,q))+.15f*Ease(.67f,.94f,q):ultimate==1?.18f*Mathf.Sin(q*3.14f):.32f*Ease(.36f,.9f,q);
 GUIUtility.ScaleAroundPivot(Vector2.one*(1+pushIn),new Vector2(ultimate==1?480:550,ultimate==0?315-161*Mathf.Sin(q*3.14f):251));
 Img(actors,0,0,1);GUI.matrix=view;
 }else Img(actors,0,0,1);
 GUI.matrix=styleView;PaintImpact();StyleOverlay();
 if(SpecialScreen()){GUI.EndGroup();GUI.color=Color.white;GUI.matrix=old;return;}
 if(cinema){DamageUI();FilmOverlay();GUI.EndGroup();GUI.color=Color.white;GUI.matrix=old;return;}
 Praise();
 DefenseBanner();
 DamageUI();
 BattleHeader();Telegraph();TraitHud();SuperLabel();
 int dock=phase==Phase.Pick?424:phase==Phase.Chain||step==MaxChain?386:404;
 if(phase!=Phase.Pick){Box(0,dock,960,500-dock,"100D20");Box(0,dock,960,2,"735036");Box(326,dock,308,2,gold);}
 if(step==MaxChain&&phase==Phase.Rest&&(nextEnemy||counterChain))ComboMeter();
 if(phase==Phase.Pick){
 if(modeDrawer)ModePicker();else ArtsMenu(e,mouse);
 if(expanded&&phase==Phase.Pick&&Button(new Rect(115,389,428,34),"Astral Gate   /   Warp both to the summit",orchid)){OpenGate();}
 if(expanded&&phase==Phase.Pick)for(int i=0;i<2;i++)if(equipped[i]>=0){
 int id=equipped[i];if(Button(new Rect(567+i*192,389,183,34),KeyName(18+i)+"  "+skills[id],Shade(skillType[id])))Cast(i);}
 }
 else if(phase==Phase.Chain||phase==Phase.Warn){
 if(phase==Phase.Chain){
 ComboMeter();
 if(clock-noticeAt>=.86f&&Marks>0&&!AutoRush&&priorSchool!=AttackSchool.None){
 Stripe(364,93,232,24,dark,.82f);
 Txt("Cosmic "+Marks+"/3    +"+(Marks*12)+"%    +"+Marks+" KI",366,94,228,13,"E7B4FF");}
 if(relayActive)RelayDock();
 else if(Transit)Txt(gateTransit?"Astral Gate   /   Event Horizon":"Breaking through   "+depthCount,0,434,960,22,orchid);
 else if(assisting)Txt("Radiant Flurry    /    "+assistCount+" of 6",0,439,960,24,gold);
 else if(stringActive)StringDock();
 else if(salvo&&Martial(choice))MartialDock();
 else if(salvo&&Shot(choice))ShotDock();
 else if(salvo)SalvoUI();
 else if(grabbing)GripBar();
 else if(extra!=0){Txt(ExtraName,0,432,960,24,extra==4?"74FFFF":"FF7355");Txt("Continue after impact",0,462,960,15,white);}
 else if(AutoRush){Txt("KILLER INSTINCT    /    "+(step+1)+" OF "+rushHits,0,430,960,22,gold);Txt("Next   /   Fresh manual combo",0,462,960,16,white);}
 else if(!Opening){
 ComboSlots();
 }else if(counterChain){
 Txt("PERFECT DEFENSE   /   Auto-launch",50,431,860,24,"71FFF4");
 Txt("Time your next move after the hit",50,464,860,16,white);
 }else
 if(Button(new Rect(261,438,438,46),(Team?(Tandem?"Both":MiraTurn?Partner:"Kai"):Hero)+"   /   "+KeyName(0)+"   Strike on contact",ink[move]))clickStrike=true;}
 else{
 Txt((flawless&&strike>0?"PERFECT  "+strike+" / "+Wave+"     •     ":"")+BossMove+(Wave>1?"    /    "+(strike+1)+" of "+Wave:""),0,409,960,23,"FFAC61");
 if(Button(new Rect(113,447,353,44),held?"BLOCKING":ward?KeyName(7)+"   Block  +  "+arts[7]:KeyName(7)+"   Hold to block",blue))mouseBlock=true;
 if(Button(new Rect(494,447,353,44),parry>0?KeyName(8)+"   PARRY READY":guard>0?"PARRIED !":cool>0?"Recovering...":KeyName(8)+"   Parry at impact",gold))clickParry=true;}}
 else if(phase==Phase.Duet){
 Txt("TWIN NOVA    /    "+duoHits+" of 4",0,411,960,26,gold);
 Txt("Kai    +    "+Partner,0,452,960,18,white);}
 else if(phase==Phase.Slam){
 Txt("METEOR KICK",0,412,960,28,gold);
 Txt(step+" hits    /    Free finisher",0,451,960,18,white);}
 else if(phase==Phase.Rest)Txt(note,0,step==MaxChain&&(nextEnemy||counterChain)?443:433,960,26);
 else Result();
 ExpansionHud();
 GUI.EndGroup();GUI.color=Color.white;GUI.matrix=old;
 }
 void OnDestroy(){UnloadPixelLab();StopScore();Destroy(arena);Destroy(hub);Destroy(chronicle);Destroy(bossIcon);Destroy(kaiIcon);Destroy(miraIcon);Destroy(haloIcon);Destroy(cavern);Application.targetFrameRate=priorRate;Destroy(titleArt);foreach(var tx in scenes)Destroy(tx);foreach(var tx in scenery)Destroy(tx);foreach(var clip in tones)if(clip)Destroy(clip);Destroy(thud);Destroy(crack);Destroy(actors);Destroy(trees);Destroy(mountains);Destroy(ridge);Destroy(weather);Destroy(cosmos);Destroy(skyGarden);Destroy(front);Destroy(vista);}
}
