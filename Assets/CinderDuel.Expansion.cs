using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 const int ElementInput=23;
 const string SlotSave=LegacyTower+"slots.v1.";
 readonly Key[] defaults={Key.A,Key.W,Key.S,Key.D,Key.Q,Key.B,Key.X,Key.Space,Key.F,Key.Tab,Key.R,Key.K,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.LeftArrow,Key.RightArrow,Key.G,Key.V};
 readonly string[] actions={"Opening strike","Slot 1","Slot 2","Slot 3","Slot 4","Slot 5","Slot 6","Block","Parry","Swap hero","Retry","Killer Instinct","Art 1","Art 2","Art 3","Art 4","Team 1","Team 2","Skill 1","Skill 2","Easier","Harder","Hero mode","Element slot"};
 string bindNotice="";
  Key[] binds;
 int listening=-1;
 Page keyReturn;
 // Stored outside the keyboard range so existing keyboard preferences still load.
 const int MouseBase=1000;
 static readonly string[] MouseLabels={"LMB","RMB","MMB","Mouse 4","Mouse 5"};
 int listenFrame,consumeMouseFrame=-1;
 UnityEngine.InputSystem.Controls.ButtonControl MouseButton(int i){
 var m=Mouse.current;
 if(m==null)return null;
 switch(i){case 0:return m.leftButton;case 1:return m.rightButton;case 2:return m.middleButton;case 3:return m.backButton;case 4:return m.forwardButton;default:return null;}
 }
 bool OverBattleUI(){
 var p=Mouse.current.position.ReadValue();
 float z=Mathf.Min(Screen.width/960f,Screen.height/BattleHeight);
 float x=(p.x-Screen.width*.5f)/z+480,y=(Screen.height*.5f-p.y)/z+BattleHeight*.5f;
 if(x<0||x>960||y<0||y>BattleHeight)return true;
 if(y>=84&&y<=118&&(x<=284||x>=829))return true;
 if(phase==Phase.Pick)return expanded||y<124||y>378||new Rect(menuX-50,menuY-24,100,60).Contains(new Vector2(x,y));
 return y>=428;
 }
 bool InputDown(Key code,bool hold=false){
 int id=(int)code-MouseBase;
 if(id<0){
 var kb=Keyboard.current;
 return kb!=null&&code!=Key.None&&(hold?kb[code].isPressed:kb[code].wasPressedThisFrame);}
 var button=MouseButton(id);
 return button!=null&&(hold?button.isPressed:button.wasPressedThisFrame)&&(id!=0||!OverBattleUI());
 }
 IEnumerable<Key> NewInputs(Keyboard kb){
 if(Time.frameCount<=listenFrame)yield break;
 for(int i=0;i<5;i++)if(MouseButton(i)?.wasPressedThisFrame==true){
 consumeMouseFrame=Time.frameCount;yield return (Key)(MouseBase+i);}
 foreach(var key in kb.allKeys)if(key.wasPressedThisFrame&&key.keyCode!=Key.None)yield return key.keyCode;
 }
 string KeyName(int id)=>ShortName(binds[id]);
 string ShortName(Key code){
 if((int)code>=MouseBase)return MouseLabels[(int)code-MouseBase];
 string n=code.ToString().Replace("Digit","").Replace("Arrow","").Replace("Numpad","Num");
 return n=="LeftShift"?"LShift":n=="RightShift"?"RShift":n;
 }
 void LoadKeys(){
 binds=(Key[])defaults.Clone();
 if(PlayerPrefs.HasKey(SlotSave+0)){
  for(int i=0;i<binds.Length;i++)binds[i]=(Key)PlayerPrefs.GetInt(SlotSave+i,(int)defaults[i]);
  return;
 }
 // Snapshot Kai's layout once. Legacy preferences remain available for older versions.
 int[] legacy={0,1,2,3,4,25,5,6,25,25,25,25,23,24,26,27,28,29,30,31,32,33};
 Key[] old={Key.A,Key.W,Key.S,Key.D,Key.E,Key.Q,Key.C,Key.Space,Key.F,Key.Tab,Key.R,Key.K,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.LeftArrow,Key.RightArrow,Key.G,Key.B,Key.X,Key.V,Key.Z,Key.T,Key.Y,Key.H,Key.J,Key.N,Key.M,Key.P};
 for(int i=0;i<old.Length;i++)old[i]=(Key)PlayerPrefs.GetInt(LegacyTower+"key"+i,(int)old[i]);
 binds[0]=old[0];
 for(int i=7;i<=22;i++)binds[i]=old[i];
 for(int i=1;i<=7;i++)binds[SlotAction(i-1)]=Key.None;
 for(int i=0;i<7;i++){
  int id=SlotAction(i);
  Key desired=i==6?old[25]:Martial(kit[i])?defaults[id]:old[legacy[(int)kit[i]]];
  if(desired==Key.None||System.Array.IndexOf(binds,desired)>=0){
   foreach(Key free in new[]{defaults[id],Key.W,Key.S,Key.D,Key.Q,Key.B,Key.X,Key.V,Key.E,Key.C,Key.T,Key.Y,Key.Z,Key.P,Key.N,Key.M,Key.H,Key.J,Key.Digit9,Key.Digit0,Key.Minus,Key.Equals,Key.Comma,Key.Period,Key.Slash})
    if(System.Array.IndexOf(binds,free)<0){desired=free;break;}
  }
  binds[id]=desired;
 }
 WriteBindings();
 }
 void WriteBindings(){
 for(int i=0;i<binds.Length;i++)PlayerPrefs.SetInt(SlotSave+i,(int)binds[i]);
 PlayerPrefs.Save();
 }
 void SaveKeys(){ResolveExtraKeys();WriteBindings();}
  void OpenKeys(){bindNotice="";listening=-1;keyReturn=page;page=Page.Bindings;}
 void CaptureKey(Keyboard k){
 if(k.escapeKey.wasPressedThisFrame){if(listening<0)page=keyReturn;listening=-1;return;}
 if(listening<0)return;
 foreach(Key code in NewInputs(k)){
 Key old=binds[listening];int other=System.Array.IndexOf(binds,code);
 if(other>=0)binds[other]=binds[listening];
 binds[listening]=code;
 int extraId=System.Array.IndexOf(extraKeys,code);
 if(extraId>=0){extraKeys[extraId]=old;PlayerPrefs.SetInt(ControlRoot+"bind"+extraId,(int)old);}
 bindNotice=actions[listening]+"   /   "+ShortName(code)+(other>=0&&other!=listening?"     "+actions[other]+"   /   "+ShortName(old):extraId>=0?"     "+keyTitles[extraId]+"   /   "+ShortName(old):"");
 SaveKeys();Tone(7);
  listening=-1;break;
 }}
 readonly int[][] controlGroups={new[]{1,2,3,4,5,6,ElementInput,0},new[]{12,13,14,15,16,17,18,19},new[]{7,8,9,11,22,20,21,10}};
 readonly string[] groupTitles={"Combo slots","Arts & skills","Defense & system"};
 void BindingsPage(){
 Txt("Key bindings",54,35,852,24,gold);
 Txt(listening>=0?"Press a key or mouse button for "+actions[listening]+"   /   Esc cancels":bindNotice!=""?bindNotice:"All heroes share these keys. Click a row to rebind. Occupied keys swap.",60,69,840,15,white);
 for(int j=0;j<3;j++){
 int x=63+j*281;
 string accent=j==0?blue:j==1?"D2AAFF":"FFA88A";
 Txt(groupTitles[j],x,101,269,17,accent);
 for(int row=0;row<8;row++){
 int id=controlGroups[j][row],y=136+row*37;
 var r=new Rect(x,y,269,34);
 bool hover=r.Contains(Event.current.mousePosition);
 string c=listening==id?gold:j==0&&row<7?SlotInk(row):accent;
 Box(x,y,269,34,listening==id?"583C27":hover?"413456":"171428");
 Box(x,y,5,34,c);
 Txt(actions[id],x+10,y+3,166,15,white);
 KeyBadge(x+180,y+4,82,26,listening==id?"...":KeyName(id),c);
 if(hover&&Event.current.type==EventType.MouseDown&&Event.current.button==0){Event.current.Use();bindNotice="";listenFrame=Time.frameCount;listening=id;}
 }}
 Card(65,449,230,40,"Restore defaults",gold,()=>{listening=-1;binds=(Key[])defaults.Clone();bindNotice="Defaults restored";SaveKeys();});
 Txt("Swap moves in Combo slots. Keys stay put.",302,455,370,14,blue);
 Card(680,449,214,40,"Back",white,()=>{listening=-1;page=keyReturn;});
 }
 const int ChargeLimit=60;
 int rushHits;
 static int RushCount(int amount)=>amount<10?0:amount/4;
 int charge;
 bool instinct;
 bool AutoRush=>instinct&&phase==Phase.Chain&&step<rushHits;
 readonly Link[] flurry={Link.None,Link.Jab,Link.Slash,Link.Spin,Link.Rift,Link.Uppercut,Link.Cloud,Link.Slash,Link.Jab,Link.Spin,Link.Rift,Link.Uppercut,Link.Lava,Link.Frost,Link.Uppercut};
 void Unleash(){
 if(charge<10||phase!=Phase.Pick||page!=Page.Battle)return;
 BeginChain(miraActive?9:0,false);
 rushHits=RushCount(charge);instinct=true;charge=0;QueueRush();Tone(15);
 }
 void QueueRush(){
 choice=flurry[step];queued=true;
 span=step==0?.55f:step==4?.39f:step==3?.32f:.265f;
 contactTime=span;
 }
 Texture2D kaiIcon,miraIcon,bossIcon,cavern;
 Texture2D Portrait(int frame,bool foe=false){
 var cel=artKai[frame];var face=cel.joints[0];
 var tex=new Texture2D(34,34,TextureFormat.RGBA32,false);
 tex.filterMode=FilterMode.Point;
 for(int y=0;y<34;y++)for(int x=0;x<34;x++){
 int u=Mathf.Clamp(96+(int)face.x+x-20,0,191),v=Mathf.Clamp(BaseY+(int)face.y+y-15,0,191);
 tex.SetPixel(foe?33-x:x,33-y,cel.image[v*Side+u]);}
 tex.Apply();return tex;
 }
 void Gauge(float x,float y,float width,float height,float fraction,string color){
 Box(x-1,y-1,width+2,height+2,"080917");Box(x,y,width,height,"403044");
 float fill=width*Mathf.Clamp01(fraction);
 if(fill>0){Box(x,y,fill,height,color);Box(x,y+height-2,fill,2,"66334B");GUI.color=new Color(1,1,1,.58f);GUI.DrawTexture(new Rect(x,y,fill,2),Texture2D.whiteTexture);}
 for(int j=1;j<5;j++)Box(x+j*width/5,y,1,height,"24192B");
 }
 // Battle HUD in the same 960-unit space as the arena.
 bool HudTap(int x,int width,string label,string color,bool enabled=true){
 var e=Event.current;
 bool over=enabled&&new Rect(x,59,width,30).Contains(e.mousePosition);
 Stripe(x,59,width,30,over?color:dark,over?.93f:.87f);
 Txt(label,x+3,62,width-6,14,over?dark:color);
 if(!over||e.type!=EventType.MouseDown||e.button!=0)return false;
 e.Use();return true;
 }
 void PartyBar(int x,bool ally){
 int value=ally?miraHP:hp,max=ally?MiraCap:KaiCap;
 bool active=ally==miraActive;
 string col=value==0?"78687F":ally?(radiant?gold:"FF829B"):"50E0C8";
 var e=Event.current;
 bool hover=!active&&(CanTag||mode==0&&Both&&phase==Phase.Pick)&&new Rect(x,7,169,48).Contains(e.mousePosition);
 if(active||hover)Stripe(x,7,169,48,hover?white:col,.095f);
 if(active)Box(x,10,2,42,gold);
 Box(x+4,9,42,43,active?gold:col);
 Box(x+5,10,40,41,"19112A");
 GUI.color=value>0?Color.white:Color.gray;
 GUI.DrawTexture(new Rect(x+5,10,40,41),FaceArt(ally,active,value,max));
 if(Enabled(9))PortraitMood(x,active,value,max);
 Txt(ally?Partner:"Kai",x+44,11,55,15,active?gold:white);
 Txt(value>0?value+"/"+max:"Down",x+99,12,68,13,white);
 Gauge(x+49,38,111,7,(float)value/max,col);
 if(hover&&e.type==EventType.MouseDown&&e.button==0){e.Use();if(CanTag)tagRequested=true;else Swap();}
 }
 void Life(int x,string name,int value,int max,string col){
 GUI.color=Color.white;GUI.DrawTexture(new Rect(x+283,9,44,44),bossIcon);
 Txt(name,x+5,10,176,16,white);
 Txt(value+"/"+max,x+181,11,98,14,white);
 Gauge(x+10,38,264,7,(float)value/max,col);
 }
 void InstinctBar(){
 int hits=RushCount(charge);
 bool can=hits>0&&phase==Phase.Pick;
 string c=charge==ChargeLimit?gold:charge>=24?"FF986B":hits>0?mint:"C8AEDC";
 var e=Event.current;
 bool hover=can&&new Rect(12,59,340,30).Contains(e.mousePosition);
 Stripe(12,59,340,30,hover?"453057":dark,.9f);
 Txt(AutoRush?"Rush":"KI",16,62,45,14,c);
 float fraction=AutoRush?(rushHits-step)/(float)rushHits:charge/(float)ChargeLimit;
 Box(63,71,126,6,"493A54");
 Box(63,71,126*Mathf.Clamp01(fraction),6,c);
 for(int i=1;i<=2;i++)Box(63+126f*(i==1?10:24)/ChargeLimit,69,1,10,white);
 Txt(AutoRush?(step+1)+"/"+rushHits:charge+"/"+ChargeLimit,192,62,60,13,white);
 Txt(can?KeyName(11)+"  "+hits+" hits":AutoRush?"Auto":hits>0?hits+" hits":"Ready at 10",252,62,97,13,c);
 if(hover&&e.type==EventType.MouseDown&&e.button==0){e.Use();Unleash();}
 }
 void BattleHeader(){
 Stripe(12,7,936,48,"0D0D20",.92f);
 Box(352,15,1,32,"53435B");Box(614,15,1,32,"53435B");
 if(Alone)PartyBar(12,true);else{PartyBar(12,false);PartyBar(182,true);}
 Txt(GateFight?"Castle approach":"Floor "+(floor+1)+"   /   "+RealmName,358,8,251,16,gold);
 Txt(practice?MaxChain+" hit   /   "+StageStatus:StageStatus,358,30,251,12,Frenzy?coral:"D2C6DB");
 Life(619,GateFight?"Gate Warden":lords[Active],boss,MaxLife,tint[Active]);
 InstinctBar();ModeUI();RelayHint();
 if(HudTap(752,94,speedPercent==100?"Esc  Menu":"Esc  "+speedPercent+"%",speedPercent==100?"DACFE4":gold))page=Page.Pause;
 if(HudTap(849,99,KeyName(10)+"  Reset","DACFE4"))ResetFight();
 string status=Enabled(1)?(shields>0?"Armor "+shields:"Exposed +20%"):"";
 if(burn>0)status+=(status==""?"":"   /   ")+"Burn "+burn;
 if(Enabled(16)&&boss*10<=MaxLife)status=(status==""?"":status+"   /   ")+"Desperation";
 if(status!=""){Stripe(692,93,256,24,dark,.8f);Txt(status,694,94,252,13,burn>0||Frenzy?coral:blue);}
 }
 bool below,breaking;
 float descent;
 void BreakFloor(){
 GroundImpact(false);
 strata=below?Mathf.Min(3,strata+1):1;fissureAge=0;fissureX=worldX+360+drift;freeze=Mathf.Max(freeze,.052f);
 breaking=launched=false;heightBoss=rise=camRise=altitude=0;below=true;landing=.32f;Smack(true);
 }
 void BuildCave(){
 var oldCanvas=canvas;var oldPixels=pixels;int w=W,h=H;
 StartArt(768,270);
 var rng=new System.Random(313);
 int R(int n)=>rng.Next(n);
 for(int j=0;j<H;j++)P(0,j,W,1,ColorUtility.ToHtmlStringRGB(Color.Lerp(C("09081C"),C("326A85"),Ease(25,175,j))));
 for(int i=0;i<340;i++)P(R(W),R(165),1,2,"8CABE7");
 for(int i=0;i<76;i++){
 int x=R(W),y=58+R(76);
 P(x,y,11,176-y,"202045");P(x,y,2,176-y,"354676");
 for(int j=0;j<10;j++)P(x+j,y-j,2,11,"202045");
 }
 for(int x=0;x<W;x++){
 int len=18+(int)(21*Mathf.Sin(x*.049f))+R(9);
 P(x,0,1,len+15,"23183B");P(x,0,1,len+6,"120E27");
 P(x,142+R(7),1,144,"180F2E");}
 for(int i=0;i<33;i++){
 int x=R(W),height=27+R(59);
 for(int j=0;j<height;j++){
 int width=(int)(11*Mathf.Min(1,(height-j)/17f));
 int u=x+j/4;
 P(u-width,152-j,width*2+1,1,"43359B");P(u-width,152-j,width,1,"556EDF");P(u-width,152-j,2,1,"89F3FA");
 if(j>height-20)P(u,152-j,width,1,"90BCFF");}
 }
 for(int i=0;i<650;i++)P(R(W),141+R(24),R(14)+1,1,i%4==0?"FE823E":"972D48");
 cavern=Finish();canvas=oldCanvas;pixels=oldPixels;W=w;H=h;
 }
 void DepthLayer(){
 if(descent<=0)return;
 float slide=Ease(0,1,descent),offset=Mathf.Repeat((worldX+pan)*.64f,1536);
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(-96-84*Mathf.Sin(offset*.004090615f),540*(1-slide)-54+Mathf.Min(48,camRise*.31f),1152,648),Vista(10));
 for(int i=0;i<45;i++){
 float x=Mathf.Repeat(i*179-worldX+clock*9,960);
 float y=540*(1-slide)+355-Mathf.Repeat(i*139+clock*(26+i%19),300);
 Box(x,y,2,4,i%3==0?"FFBF66":"97F8FF");}
 }
 void Rupture(float x,float y){
 if(descent<=0)return;
 if(camRise<10)for(int i=0;i<55;i++){
 float xx=Mathf.Repeat(i*73-worldX-pan,480);
 L(xx,176+i%11,xx+4,174+i%11,0,i%3==0?"FF945C":"B04949");}
 if(descent>=1)return;
 for(int i=0;i<38;i++){
 float f=descent;
 float xx=x+Mathf.Sin(i*13)*f*165;
 float yy=y-(24+i%9*9)*Mathf.Sin(f*3.14f)+18*f;
 O(xx,yy,2+i%4,2+i%3,"21152F");O(xx,yy-2,2,1,i%2==0?"FF8745":"9889B7");}
 }
 // Each floor has two additional sequences. Resolve their timing with the same
 // impact clock used for the visible attack and the parry window.
 int pattern;
 readonly string[] secondArt={"Riptide rings","Briar spears","Cinder rain","Ice wheel","Rift cross","Blood moon","Root crush","Gear storm","Glass scythes","Arc grid","Celestial rain"};
 readonly string[] thirdArt={"Coral burst","Thorn wheel","Lava fissure","Hailfall","Orbit collapse","Scarlet cross","Spore spiral","Time fracture","Sand pillars","Ball lightning","Last judgment"};
 readonly int[] patternsA={0,1,2,3,4,5,1,0,3,4,2};
 readonly int[] patternsB={1,3,1,2,0,4,5,4,1,5,6};
 int Shape=>form==2?strike%6:((pattern==1?patternsA[Style]:patternsB[Style])+Striker/11+form)%7;
 string EnemyArt=>!volley?attacks[enemy]:pattern==0?signature[Striker]:modifiers[Style]+"   /   "+(pattern==1?secondArt[Style]:thirdArt[Style]);
 int BossHit(int damage){
 // Blocking and parrying prevent the floor-specific secondary effects.
 if(volley){
 switch(Striker/10){
 case 1:if(strike==0)charge=Mathf.Max(0,charge-2);break;
 case 2:if(strike>0)damage+=strike*2;break;
 case 3:if(strike==Wave-1)boss=Mathf.Min(MaxLife,boss+damage/3);break;
 case 4:if(strike==Wave-1)damage+=10+form*6;else pushSpeed-=80;break;
 case 5:charge=Mathf.Max(0,charge-3);break;
 case 6:damage+=6+strike*4;pushSpeed-=215;break;
 case 7:damage+=12+form*7;boss=Mathf.Min(MaxLife,boss+damage/4);break;
 }}
 switch(Style){
 case 0:pushSpeed-=pattern==1?260:125;break;
 case 1:case 6:
 boss=Mathf.Min(MaxLife,boss+damage/(pattern==1?3:2));break;
 case 2:if(pattern==2)burn=0;return damage+strike*3;
 case 3:case 7:return strike==Wave-1?damage+10:damage-3;
 case 4:pushSpeed=pattern==1?300:-420;break;
 case 5:if(pattern==1)boss=Mathf.Min(MaxLife,boss+12);else pushSpeed-=220;break;
 case 8:pushSpeed=strike%2==0?-400:260;break;
 case 9:if(strike==Wave-1)pushSpeed-=520;return damage+2*strike;
 case 10:if(pattern==2)boss=Mathf.Min(MaxLife,boss+18);return damage+strike*2;
 }
 return damage;
 }
 void EnemyTurn(){WorldTurn();
 recent=-1;nextEnemy=false;enraged=Frenzy;caster=Active;strike=0;
 int cycle=(round-1+form)%5;
 pattern=enraged?(round-1)%3:cycle==1?1:cycle==3?2:0;
 waveBudget=Mathf.Clamp(1+floor/13+(guards>0?guards:0)+(pattern==2?1:0)+(enraged?1:0)+form,1,8);
 BuildAssault();RivalTurn();
 PlanEnemyHit();flawless=true;parry=cool=0;Enter(Phase.Warn);
 }
 float PatternBeat{
 get{
 if(pattern==0)return Cadence*(.94f+(Striker%7)*.021f);
 if(strike==0)return 1.36f+.08f*(floor%4);
 return .78f+.14f*((floor+strike*(pattern+1)+Shape)%5);
 }}
 void BossSpell(float p,float x,float y,float u,float v){
 string hue=tint[Striker];
 float q=Ease(.15f,1,p),cy=y-24,spin=clock*(4+Rank*.35f);
 float px=Mathf.Lerp(u-24,x+10,q*q);
 float py=cy-34*Mathf.Sin(q*Mathf.PI);
 int shape=Shape;
 if(shape==6)shape=strike%6;
 if(shape==0||shape==3){
 InkFrame(shape==0?vortex:plasma,px,py,28+8*q,.93f,spin);
 for(int ring=0;ring<2;ring++)for(int j=0;j<38;j++){
 float a=spin*(ring==0?1:-1)+j*.16535f,r=14+ring*8;
 float xx=px+Mathf.Cos(a)*r,yy=py+Mathf.Sin(a)*r*(shape==0?.54f:1);
 O(xx,yy,2,2,j%5==0?white:hue);
 if(shape==3&&j%5==0)L(xx,yy,xx+Mathf.Cos(a+.5f)*10,yy+Mathf.Sin(a+.5f)*10,1,hue);}
 O(px,py,6,6,white);
 }else if(shape==1){
 for(int j=0;j<6;j++){
 float xx=px+j*14,tip=y-(28+13*Mathf.Sin(j+1))*Ease(0,.7f,p);
 for(int n=-5;n<=5;n++)L(xx+n,y,xx-8,tip,0,n<0?hue:"48324E");
 L(xx-5,y,xx-8,tip,0,white);}
 }else if(shape==2){
 for(int j=-2;j<=2;j++){
 float xx=x+9+j*(15+24*(1-q));
 float yy=cy-(1-q*q)*(85+12*Mathf.Abs(j));
 L(xx,yy,xx+9,yy-34,2,hue);O(xx,yy,6,8,hue);O(xx,yy,3,5,white);}
 }else if(shape==4){
 for(int d=-1;d<=1;d+=2){
 float xx=x+8+d*(1-q*q)*132;
 L(xx-20,cy-32,xx+20,cy+32,3,hue);L(xx-20,cy-32,xx+20,cy+32,0,white);
 L(xx+20,cy-32,xx-20,cy+32,2,hue);}
 }else{
 for(int j=0;j<42;j++){
 float a=spin+j*.49f,r=1+j*.69f;
 O(px+r*Mathf.Cos(a),cy+r*Mathf.Sin(a),3,3,j%3==0?white:hue);}
 O(px,cy,10,10,"160E32");O(px,cy,5,5,hue);}
 }
}
