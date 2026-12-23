using UnityEngine;
public partial class CinderDuel {
 readonly string[] heroNames={"Kai","Mira","Radiant Cleric"},jobs={"Storm Vanguard","Nightblade","Lightweaver"},jobColors={"68EDFF","FF80AE","FFDA79"};
 readonly string[][] signatures={
 new[]{"","Bolt upper","Crater kick","Charge jab","Sky cleave","Lightning","Arc wheel","Storm step","Thunderhead","Magma spire","Maelstrom","Frost lance","Iron grip","Punch Back"},
 new[]{"","Rose thorn","Raven dive","Twin fang","Crescent","Lightning","Petal dance","Shade blink","Thunderhead","Magma spire","Maelstrom","Frost lance","Silk bind","Punch Back"},
 new[]{"","Light pillar","Judgment","Sun ray","Halo arc","Lightning","Dawn wheel","Pilgrimage","Thunderhead","Magma spire","Maelstrom","Frost lance","Holy seal","Punch Back"}};
 readonly string[][] perks={
 new[]{"","Launch with +6 power","Heavy impact +8","Recover 1 extra KI","Air finisher +9","Storm +8 power","Sunder +6","Surge +2 KI","Storm +8 power","Storm +8 power","Storm +8 power","Storm +8 power","+1 per hit","Build 1 KI"},
 new[]{"","Bleed for 2 turns","Heal 4 HP","Double crit chance","Double crit chance","Drain 5 HP","Heal 4 HP","Double Lucky chance","Drain 5 HP","Drain 5 HP","Drain 5 HP","Drain 5 HP","Drain 4 HP","Heal 4 HP"},
 new[]{"","Heal party 3 HP","Smite +7 power","Heal weaker ally 5","Gain 2 KI","Heal party 5 HP","Heal party 3 HP","Gain 2 KI","Heal party 5 HP","Heal party 5 HP","Heal party 5 HP","Heal party 5 HP","Heal party 3 HP","Heal both allies 3 HP"}};
 int PartnerId=>radiant?2:1;
 int Actor=>miraActive?PartnerId:0;
 int profile=-1,super=-1;
 string ProfileKey=>profile<=0?SaveKey:SaveKey+"hero."+profile+".";
 readonly int[] xp=new int[3],relic=new int[3];
 readonly int[,] loot=new int[3,4];
 readonly string[] treasures={"Heartstone","Fang","Hawk eye","Fortune"};
 int RankOf(int h)=>1+xp[h]/100;
 int Gear(int h,int k)=>relic[h]==k?Mathf.Min(10,loot[h,k]):0;
 int Health(int h)=>(h==0?120:h==1?105:112)+cleared*7+(RankOf(h)-1)*4+Gear(h,0)*12+ExtraStat(h,0);
 int Atk(int h)=>(h==0?6:h==1?4:3)+(RankOf(h)-1)/2+Gear(h,1)*2+ExtraStat(h,1);
 int CritPct(int h)=>(h==1?16:8)+Mathf.Min(10,RankOf(h)/4)+Gear(h,2)*2+ExtraStat(h,2);
 int LuckPct(int h)=>(h==2?4:2)+Mathf.Min(4,RankOf(h)/10)+Gear(h,3)+ExtraStat(h,3);
 string HeroKey(int h)=>SaveKey+"growth."+h+".";
 void LoadHeroes(){
 for(int h=0;h<3;h++){
 string prefix=HeroKey(h);xp[h]=Mathf.Clamp(PlayerPrefs.GetInt(prefix+"xp"),0,4900);
 relic[h]=Mathf.Clamp(PlayerPrefs.GetInt(prefix+"relic",-1),-1,3);
 for(int i=0;i<4;i++)loot[h,i]=Mathf.Clamp(PlayerPrefs.GetInt(prefix+i),0,10);
 }}
 string payout="";
 void Rewards(){
 int owner=UnityEngine.Random.value<.5f?0:PartnerId;
 int item=UnityEngine.Random.Range(0,4);
 for(int i=0;i<4&&loot[owner,item]>=10;i++)item=(item+1)%4;
 bool full=loot[owner,item]>=10;
 if(!full)loot[owner,item]++;
 if(relic[owner]<0)relic[owner]=item;
 int gain=(firstWin?100:35)+(full?25:0);
 payout=(full?"Bonus XP":heroNames[owner]+" + "+treasures[item]+" "+loot[owner,item])+"    /    +"+gain+" XP";
 for(int h=0;h<3;h++){
 if(h!=0&&h!=PartnerId)continue;
 int old=RankOf(h);xp[h]=Mathf.Min(4900,xp[h]+gain);
 if(RankOf(h)>old)payout+="    /    "+heroNames[h]+" Lv "+RankOf(h);
 
 string prefix=HeroKey(h);PlayerPrefs.SetInt(prefix+"xp",xp[h]);PlayerPrefs.SetInt(prefix+"relic",relic[h]);
 PlayerPrefs.SetInt(prefix+item,loot[h,item]);
 }
 PlayerPrefs.Save();
 }
 void UseProfile(int id){
 if(profile==id)return;
 profile=id;kitSlot=0;
 for(int i=0;i<2;i++){
 int n=PlayerPrefs.GetInt(ProfileKey+"slot"+i,PlayerPrefs.GetInt(SaveKey+"slot"+i,-1));
 equipped[i]=n>=0&&n<Unlocked?n:-1;}
 signatures[id].CopyTo(linkNames,0);
 rune=id==0?Link.Lava:id==1?Link.Frost:Link.Whirlpool;
 Link[] defaults=id==0?new[]{Link.Uppercut,Link.Dive,Link.Jab,Link.Spin,Link.Grab,Link.Back}:
 id==1?new[]{Link.Uppercut,Link.Slash,Link.Jab,Link.Rift,Link.Grab,Link.Back}:new[]{Link.Uppercut,Link.Dive,Link.Jab,Link.Rift,Link.Grab,Link.Back};
 defaults.CopyTo(kit,0);
 super=Mathf.Clamp(PlayerPrefs.GetInt(ProfileKey+"superV2",PlayerPrefs.GetInt(ProfileKey+"super",-1)==5?kit.Length:PlayerPrefs.GetInt(ProfileKey+"super",-1)),-1,kit.Length);
 LoadKit();
 }
 void PickSuper(int i){
 super=super==i?-1:i;PlayerPrefs.SetInt(ProfileKey+"superV2",super);PlayerPrefs.Save();
 }
 bool Boosted(Link link)=>super>=0&&link==(super==kit.Length?rune:kit[super]);
 bool boosted;
 void PaySuper(Link l){
 boosted=l!=Link.None&&Boosted(l)&&charge>(MagicBeat(l)?CastCost:0);
 if(boosted)charge--;
 }
 string powerText="";
 float powerAt=-10;
 void Mend(int n){
 if(hp>0)hp=Mathf.Min(KaiCap,hp+n);
 if(miraHP>0)miraHP=Mathf.Min(MiraCap,miraHP+n);
 }
 int traitCount;
 Link traitLink;
 string traitProc="";
 float traitAt=-10;
 readonly string[] traitNames={"Voltage","Ambush","Prayer"};
 void TraitHud(){
 if(phase!=Phase.Chain||AutoRush||step==0)return;
 string c=jobColors[profile];int goal=profile==2?4:3;
 Stripe(12,173,146,25,dark,.75f);
 Txt(clock-traitAt<.52f?traitProc:traitNames[profile]+"  "+traitCount+"/"+goal,14,174,142,13,c);
 for(int i=0;i<goal;i++)Box(16+i*139/goal,196,139/goal-2,2,i<traitCount?c:"54435D");
 if(Enabled(5)||Enabled(11)){
 Stripe(12,200,146,25,dark,.75f);
 Txt(formHits[profile]>0?formsTitle[profile]+"  "+formHits[profile]:"Energy  "+energy[profile]+"/12",14,201,142,13,c);
 Box(16,223,138*energy[profile]/12f,2,c);}
 }
 void RoleAttack(ref int power,Link l,int h){
 traitCount=h==1&&traitLink==l?1:traitCount+1;traitLink=l;
 bool proc=traitCount>=(h==2?4:3);
 if(proc){
 traitAt=clock;traitCount=0;
 if(h==0){power+=12;traitProc="Discharge";}
 if(h==1)traitProc="Ambush crit";
 if(h==2){ward=true;Mend(8);traitProc="Holy ward";}
 }
 int crit=CritPct(h),luck=LuckPct(h);
 if(h==0){
 if(l==Link.Jab||l==Link.Back||l==Link.Rift)charge=Mathf.Min(ChargeLimit,charge+(l==Link.Rift?2:1));
 if(l==Link.Uppercut||l==Link.Spin)power+=6;
 if(l==Link.Dive||MagicBeat(l))power+=8;
 if(l==Link.Slash)power+=9;
 }else if(h==1){
 if(l==Link.Jab||l==Link.Slash)crit*=2;
 if(l==Link.Rift)luck*=2;
 if(l==Link.Uppercut)burn=Mathf.Max(burn,2);
 if(l==Link.Dive||l==Link.Back||l==Link.Spin||MagicBeat(l))miraHP=Mathf.Min(MiraCap,miraHP+(MagicBeat(l)?5:4));
 }else{
 if(l==Link.Jab){
 if(hp>0&&hp*MiraCap<miraHP*KaiCap)hp=Mathf.Min(KaiCap,hp+5);else miraHP=Mathf.Min(MiraCap,miraHP+5);}
 if(l==Link.Slash||l==Link.Rift)charge=Mathf.Min(ChargeLimit,charge+2);
 if(l==Link.Dive)power+=7;
 if(l==Link.Uppercut||l==Link.Back||l==Link.Spin)Mend(3);
 if(MagicBeat(l))Mend(5);
 }
 int roll=UnityEngine.Random.Range(0,100);
 int grade=roll<luck?2:proc&&h==1||roll<luck+crit?1:0;
 power=Mathf.RoundToInt((power+Atk(h))*(boosted?1.15f:1)*(grade==2?2.5f:grade==1?1.5f:1));
 powerText=(boosted?"SUPER  ":"")+(grade==2?"LUCKY x2.5":grade==1?"CRITICAL x1.5":"");
 powerAt=clock;
 }
 void HeroPage(){
 for(int i=0;i<3;i++){
 int h=i;
 Card(64+i*280,48,270,44,heroNames[h]+"   /   Lv "+RankOf(h),profile==h?jobColors[h]:"A998B3",()=>UseProfile(h));}
 int id=profile;string c=jobColors[id];
 Panel(64,106,830,110,c);
 GUI.color=Color.white;GUI.DrawTexture(new Rect(76,116,90,90),id==0?kaiIcon:id==1?miraIcon:haloIcon);
 Txt(jobs[id],173,114,311,23,c);
 Txt(RankOf(id)==50?"Max level":xp[id]%100+" / 100 XP",175,150,309,15);
 Gauge(197,186,260,8,RankOf(id)==50?1:(xp[id]%100)*.01f,c);
 Txt("HP "+Health(id)+"     /     Attack +"+Atk(id),488,117,387,19,white);
 Txt("Critical "+CritPct(id)+"% x1.5   /   Lucky "+LuckPct(id)+"% x2.5",488,152,387,16,c);
 Txt(id==0?"Voltage   /   Every third hit adds 12 power":id==1?"Ambush   /   Switch moves twice for a guaranteed crit":"Prayer   /   Every fourth hit heals 8 HP and shields allies",472,181,415,13,white);
 Txt("Relics   /   Equip one. Duplicate drops upgrade it to rank 10.",60,220,840,16,gold);
 for(int i=0;i<4;i++){
 int n=i,x=65+i*210,k=loot[id,i];
 if(Button(new Rect(x,252,202,58),"",relic[id]==i?gold:k>0?white:"645977")&&k>0){
 relic[id]=n;PlayerPrefs.SetInt(HeroKey(id)+"relic",n);PlayerPrefs.Save();}
 Txt(treasures[i]+(k>0?"  "+k:""),x,256,202,16,relic[id]==i?gold:white);
 Txt(k==0?"Undiscovered":(relic[id]==i?"Equipped  ":"")+"+"+(i==0?k*12:i==3?k:k*2)+(i==0?" HP":i==1?" Attack":i==2?"% Critical":"% Lucky"),x,281,202,13,c);}
 Txt("Super slot    /    +15% power for 1 extra KI on contact. Click again to remove.",60,317,840,16,gold);
 for(int i=0;i<=kit.Length;i++){
 int n=i;Card(65+i*119,350,113,39,SlotKey(i)+"  "+linkNames[(int)SlotMove(i)],super==i?gold:SlotInk(i),()=>PickSuper(n));}
 Txt(super<0?"No Super slot selected.":"Super "+(super==kit.Length?"element":"slot "+(super+1))+"    /    Normal attack when KI is low",65,395,830,15,c);
 Card(65,444,260,44,"Combo slots",gold,()=>page=Page.Loadout);
 Card(340,444,267,44,"Follow-ups",white,()=>page=Page.Follow);
 Card(624,444,270,44,"Main menu",white,()=>page=Page.Title);
 }

 bool assisting,assistLast,assistOpen;
 int assistCount;
 float assistClock;
 void AidTick(float dt){
 assistClock+=dt;
 while(assistCount<6&&assistClock>=.115f+assistCount*.091f){
 assistCount++;fx=.15f;Smack(assistCount==6);Tone(7+assistCount);
 bool final=assistCount==6;
 if(final){Mend(8);freeze=.045f;}
 Hurt(Mathf.RoundToInt((7+Atk(2)*.7f)*(final?2:1)*Bonus),final?"DIVINE PILLAR":"RADIANT FLURRY");
 if(boss<=0){assisting=false;return;}
 }
 if(assistClock>=.68f){assisting=false;
 // Flurry pauses physics. Keep the launch trail visible when travel resumes.
 if(burstMove!=Link.None&&Mathf.Abs(clock-assistClock-blastAt)<.05f)blastAt=clock;
 ContinueAfterAid(false,assistLast,assistOpen);}
 }
 void AidArt(float u,float v){
 float q=Ease(0,.14f,assistClock)*(1-Ease(.55f,.68f,assistClock));
 int dir=u>375?1:-1;
 float x=u-dir*(48+30*(1-q)),y=v-12-9*Mathf.Sin(assistClock*5);
 PoseStrike(2,Motion.Cast,Mathf.Clamp01(q),x,y,Z(0),dir,false);
 if(assistClock>.5f){
 float r=Mathf.Sin(Mathf.Clamp01((assistClock-.5f)/.18f)*Mathf.PI);
 for(int j=-4;j<=4;j++)L(u+j*4*r,v,u+j*4*r,v-155*r,1,j%2==0?gold:white);
 StarPixel(u,v-29,32*r);
 for(int i=0;i<46;i++)O(u+52*r*Mathf.Cos(i*.137f),v+12*r*Mathf.Sin(i*.137f),2,1,white);}
 for(int i=0;i<6;i++){
 float p=(assistClock-i*.091f)/.115f;
 if(p<0||p>1.55f)continue;
 float a=Mathf.Min(1,p),tx=Mathf.Lerp(x,u,a),ty=Mathf.Lerp(y-36,v-20+i%3*4,a)-Mathf.Sin(a*Mathf.PI)*(18+i%3*9);
 L(tx-dir*12,ty-5,tx,ty,1,"FF9136");L(tx-dir*11,ty-4,tx,ty,0,white);
 StarPixel(tx,ty,p>1?(1.55f-p)*24:5);}
 }
 void RoleFx(float u,float v){
 if(clock-powerAt>.33f||phase!=Phase.Chain)return;
 float p=(clock-powerAt)/.33f;
 if(clock-traitAt<.33f){
 if(profile==0){
 for(int i=0;i<13;i++){
 float a=Mathf.Sin(i*29+Mathf.Floor(clock*22))*8,b=Mathf.Sin((i+1)*29+Mathf.Floor(clock*22))*8;
 L(u+a,v-14-i*9,u+b,v-23-i*9,2,"333CB0");L(u+a,v-14-i*9,u+b,v-23-i*9,0,white);}
 }else if(profile==1){
 for(int d=-1;d<=1;d+=2){float r=12+40*p;
 L(u-r,v-25-r*d,u+r,v-25+r*d,2,"BC1465");L(u-r,v-25-r*d,u+r,v-25+r*d,0,white);}
 }else{
 StarPixel(u,v-38,32*(1-p));for(int i=0;i<44;i++)O(u+41*Mathf.Cos(i*.143f),v+9*Mathf.Sin(i*.143f),2,1,gold);}
 }
 for(int i=0;i<8;i++){
 float a=i*.7854f+p*3,dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 float x=u+dx*(13+24*p),y=v-22+dy*(13+24*p);
 if(profile==2)StarPixel(x,y,6*(1-p));
 else if(profile==1)O(x,y,3*(1-p),1.6f,"FF588B");
 else{L(x,y,x+dx*5+3,y+dy*5,0,"7FEFFF");L(x+dx*5+3,y+dy*5,x+dx*10,y+dy*10,0,white);}
 }}
}
