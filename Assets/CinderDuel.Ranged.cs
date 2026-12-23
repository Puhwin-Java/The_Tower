using UnityEngine;
public partial class CinderDuel {

 static bool Shot(Link l)=>l>=Link.Fireball&&l<=Link.Tide;
 static int ShotId(Link l)=>(int)l-(int)Link.Fireball;
 readonly string[] shotTips={
 "A burning orb ignites the target for two turns.",
 "Up to five meteors strike in sequence. The last hit drives the target down.",
 "A spiral wave pushes the target far to the right.",
 "Three electric arcs restore 2 KI.",
 "Ice splinters extend your next timing window.",
 "A spinning sun disc rebounds and hits from behind.",
 "A miniature black hole launches the enemy high.",
 "A rising tidal serpent heals your active fighter for 6 HP."};
 readonly int[] shotPower={12,15,12,9,10,13,11,10};
 readonly string[] shotTones={"FF6336","FF9950","D180FF","74DFFF","93FFFF","FFDD65","9D7CFF","40E9CE"};
 readonly int[] shotSpeeds={940,380,1970,760,340,-1520,175,610};
 readonly int[] shotRise={85,0,128,152,66,120,420,260};
 int moveTab;
 readonly string[] moveGroups={"Melee","Ranged","Elements","Strikes","Throws"};
 readonly Link[][] catalogue={
 new[]{Link.Jab,Link.Back,Link.Uppercut,Link.Dive,Link.Spin,Link.Slash,Link.Rift,Link.Grab},
 new[]{Link.Fireball,Link.Meteor,Link.Galaxy,Link.Arc,Link.Ice,Link.Sun,Link.GravityWell,Link.Tide},
 new[]{Link.Storm,Link.Cloud,Link.Lava,Link.Whirlpool,Link.Frost},
 new[]{Link.FlashStep,Link.Axe,Link.Knee,Link.Fists,Link.Shadows,Link.Splitter},
 new[]{Link.Suplex,Link.Throw,Link.Drill,Link.Rush}};
 void BrowseMoves(){
 for(int n=0;n<moveGroups.Length;n++){
 int id=n;Card(65+n*167,166,162,34,moveGroups[n]+"   /   "+catalogue[n].Length,moveTab==n?gold:"9891B3",()=>moveTab=id);}
 string hint=moveTab==2?"Use "+KeyName(ElementInput)+" to cast the equipped element for 8 KI.":"Choose a regular slot above. Every fourth use of a move triggers its super.";
 var list=catalogue[moveTab];
 for(int n=0;n<list.Length;n++){
 Link l=list[n];int x=65+n%4*209,y=208+n/4*61;
 string c=Shade(ClassOf(l));
 Rect area=new Rect(x,y,202,56);
 if(Button(area,"",Equipped(l)?c:"564865"))EquipLink(l);
 if(area.Contains(Event.current.mousePosition))hint=MoveInfo(l)+"   /   "+superTitles[(int)l];
 Txt(linkNames[(int)l],x+7,y+3,138,16,white);
 Txt(ClassOf(l)+(MagicBeat(l)?"  /  8 KI":"")+(l==Link.Cloud||AirLink(l)?"  /  Air":l==Link.Storm?"  /  Ground":""),x+7,y+28,138,12,c);
 if(Equipped(l))KeyBadge(x+147,y+14,50,26,LinkKey(l),SlotInk(SlotOf(l)));else Txt("Equip",x+148,y+14,49,13,"C5B9D6");
 if(Equipped(l))Box(x,y,4,56,SlotInk(SlotOf(l)));}
 Txt(hint,65,329,830,15,"FFE6AC");
 Txt(moveTab==2?"Elements use the cyan timing ring.":"Melee and ranged use the gold ring. Slot colors match your battle controls.",58,417,844,14,"91ECFF");
 }
 // The same travel times drive flight, contact and damage. Never spawn zero-damage shots.
 const float ShotTravel=.145f;
 int shotCount,shotContactFrame=-1;
 float shotSpacing,shotEndTime=-10;
 Link spentShot;
 bool spentSuper;
 float ContactAt(int index)=>ShotTravel+index*shotSpacing;
 float ShotLane(int index)=>index-(shotCount-1)*.5f;
 void LaunchShot(int total){
 salvo=true;castAge=0;pulse=0;spellPower=total;fx=flash=0;
 shotCount=Mathf.Min(choice==Link.Meteor?5:3,total);
 shotSpacing=choice==Link.Meteor?.046f:.074f;
 shotEndTime=-10;
 Tone(8+ShotId(choice)%5);
 }
 void ShotTick(){
 int id=ShotId(choice);
 while(salvo && pulse<shotCount && castAge>=ContactAt(pulse)){
 // Differencing cumulative shares assigns all rounding leftovers exactly once.
 int damage=(int)(((long)spellPower*(pulse+1))/shotCount-((long)spellPower*pulse)/shotCount);
 pulse++;bool end=pulse==shotCount;
 shotContactFrame=Time.frameCount;
 fx=.15f;
 if(end){freeze=.032f;Smack(true);}
 else sound.PlayOneShot(crack,.42f);
 if(end){
 spentShot=choice;spentSuper=fourth;shotEndTime=clock;
 impactDir=choice==Link.Sun?-1:1;
 chaseStart=chase;driftSpeed=shotSpeeds[id];pushSpeed=-65;
 if(choice==Link.Fireball)burn=Mathf.Max(2,burn);
 if(choice==Link.Arc)charge=Mathf.Min(ChargeLimit,charge+2);
 if(choice==Link.Tide){
 if(MiraTurnAtHit)miraHP=Mathf.Min(MiraCap,miraHP+6);else hp=Mathf.Min(KaiCap,hp+6);}
 if(choice==Link.Meteor){rise=heightBoss>0?-1100:0;launched=heightBoss>0;if(!launched)landing=.28f;}
 else{rise=Mathf.Sqrt(2*Gravity*Mathf.Clamp(2460-heightBoss,0,shotRise[id]));launched=rise>0||heightBoss>0;}
 SuperContact();salvo=false;recent=lastRoute=-1;
 }
 Hurt(damage,linkNames[(int)choice]+"   "+pulse+"/"+shotCount);
 // Fan out the individual numbers so adjacent impacts stay legible.
 int k=(numberIndex-1)%values.Length;
 float lane=ShotLane(pulse-1);
 hitX[k]=Mathf.Clamp(labelX,180,780)+lane*69;
 hitY[k]=Mathf.Clamp(labelY+25+(pulse%2)*27,176,329);
 if(boss<=0){salvo=false;return;}
 if(end){ResumeHits(false,step==MaxChain,false);return;}
 // A guard or phase change can impose its own hit stop.
 if(freeze>0)return;
 }
 }
 void ShotDock(){
 Txt(fourth?superTitles[(int)choice]:linkNames[(int)choice],0,430,960,21,shotTones[ShotId(choice)]);
 for(int i=0;i<shotCount;i++)Box(480-36*shotCount+72*i,470,66,6,i<pulse?white:shotTones[ShotId(choice)]);
 }
 void ShotPose(float x,float y,float size,int dir){
 if(PoseStrike(PartyArt(MiraTurnAtHit),Motion.Cast,.85f+.15f*Mathf.Sin(35*castAge),x,y,size,dir,heightBoss<10))return;
 if(MiraTurnAtHit&&radiant&&HeroCut(2,x,y,size,dir,Ease(0,.17f,castAge)))return;
 float q=.6f+.4f*Mathf.Sin(36*castAge-1);
 if(MiraTurnAtHit)Animate(radiant?haloCast:miraSlash,q,x*2,y*2,size,dir);
 else DrawMotion(40,43,q,x*2,y*2,size,dir);
 }
 void ShotBursts(float u,float v){
 bool active=salvo&&Shot(choice);
 if(!active && clock-shotEndTime>=.115f)return;
 Link source=active?choice:spentShot;
 if(!Shot(source))return;
 int count=active?pulse:shotCount;
 float size=(active?fourth:spentSuper)?1.45f:1;
 string color=shotTones[ShotId(source)];
 for(int i=0;i<count;i++){
 float age=active?(castAge-ContactAt(i))*Pace:clock-shotEndTime+(shotCount-i-1)*shotSpacing*Pace;
 if(age<0||age>=.115f)continue;
 float f=age/.115f,x=u+(source==Link.Meteor?ShotLane(i)*6:0),y=v-24;
 float scale=size*(i+1==shotCount?1.35f:1);
 for(int j=0;j<9;j++){
 float a=i*2.4f+j*.69813f,dx=Mathf.Cos(a)*scale,dy=Mathf.Sin(a)*scale;
 float start=4+f*21,end=start+(1-f)*(8+j%3*5);
 L(x+dx*start,y+dy*start,x+dx*end,y+dy*end,0,j%3==0?white:color);}
 O(x,y,scale*9*(1-f),scale*8*(1-f),color);
 O(x,y,scale*6*(1-f),scale*5*(1-f),white);
 }}
 void ShotArt(float x,float y,float u,float v){
 int id=ShotId(choice);string c=shotTones[id];float r=fourth?1.55f:1;
 v-=24;y-=24;
 for(int i=0;i<shotCount;i++){
 float q=1+(castAge-ContactAt(i))/ShotTravel;if(q<0||i<pulse)continue;
 q=Mathf.Min(q,1);
 float lane=ShotLane(i);
 float a=Mathf.Lerp(x,u,q),b=Mathf.Lerp(y,v,q)+lane*Mathf.Sin(q*3.14f)*17;
 float d=Mathf.Sign(u-x);
 if(id==0||id==1){
 if(id==1){float fall=1-q*q;a=u+lane*6-lane*58*fall;b=v-152*fall;}
 for(int n=12;n>=0;n--){
 float k=n/12f,xx=a+(id==0?-d*33:-lane*18)*k,yy=b+(id==0?3*Mathf.Sin(n+clock*40):-50*k);
 O(xx,yy,r*(10-9*k),r*(9-8*k),n>6?"B62C58":c);}
 O(a,b,6*r,6*r,gold);O(a,b,3*r,3*r,white);
 InkFrame(inferno,a,b,(id==0?23:28)*r,1,clock*5+i);}
 else if(id==2||id==6){
 for(int n=0;n<80;n++){
 float f=n*.0125f,t=f*9+clock*15+i*2,rad=(5+f*21)*r;
 O(a+rad*Mathf.Cos(t),b+rad*Mathf.Sin(t)*(id==6?.52f:1),2,2,n%6==0?white:c);}
 InkFrame(vortex,a,b,(id==6?42:32)*r,.94f,clock*3+i);
 if(id==6){O(a,b,12*r,12*r,"1A093F");StarPixel(a+9*r,b,5*r);}
 else for(int n=-25;n<=25;n++)O(a-d*n*n*.032f,b+n*r,2,1.5f,white);}
 else if(id==3){
 float xx=x,yy=y;
 for(int n=1;n<=12;n++){
 float px=Mathf.Lerp(x,a,n/12f),py=Mathf.Lerp(y,b,n/12f)+(n==12?0:Mathf.Sin(n*67+clock*52)*10*r);
 L(xx,yy,px,py,fourth?3:1,"395BE8");L(xx,yy,px,py,0,white);xx=px;yy=py;}InkFrame(plasma,a,b,20*r,1,-clock*7);StarPixel(a,b,9*r);}
 else if(id==4){
 for(int k=-5;k<=5;k++)L(a-21*r*d,b+k*r,a+10*d,b,0,k==0?white:k<0?c:"4D8DF5");
 StarPixel(a-16*d,b,5*r);}
 else if(id==5){
 a+=d*45*Mathf.Sin(q*3.14f);b-=22*Mathf.Sin(q*6.28f);
 for(int n=0;n<44;n++){float t=clock*19+n*.143f;
 O(a+16*r*Mathf.Cos(t),b+9*r*Mathf.Sin(t),2,2,n%4==0?white:c);}
 StarPixel(a,b,10*r);}
 else{
 for(int n=0;n<20;n++){
 float f=Mathf.Max(0,q-n*.018f),xx=Mathf.Lerp(x,u,f),yy=Mathf.Lerp(y,v,f)+Mathf.Sin(f*6.28f)*22;
 O(xx,yy,r*(10-.46f*n),r*(8-.35f*n),n%3==0?white:c);}}
 }
 }
}
