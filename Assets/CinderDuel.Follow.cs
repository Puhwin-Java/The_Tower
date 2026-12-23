using UnityEngine;
public partial class CinderDuel {
 readonly Link[] sources={Link.Jab,Link.Uppercut,Link.Dive,Link.Spin,Link.Slash,Link.Rift};
 readonly string[] accents={"Rising heel","Thunder palm","Ember hook","Moon slash","Uppercut","Meteor heel","Quick jab","Cross","Frost bloom","Shadow rush","Gale wheel","Solar burst"};
 readonly string[] accentColor={"72FADE","8FCBFF","FF935B","DEA7FF","92FFE3","FF815C","FFDD8A","FFCB84","83EDFF","BC90FF","7CF7CC","FFF199"};
 readonly int[] paths={2,8,5,13,6,10,3,4,14,0,11,9};
 readonly int[] pool=new int[27],rolled=new int[4],lastLead=new int[27];
 int selectedSource,previousAccent=-1;
 const int EveryAccent=(1<<12)-1;
 string PoolKey(int id)=>ProfileKey+"follow."+id;
 void LoadPools(){
 for(int i=0;i<pool.Length;i++){
 pool[i]=PlayerPrefs.GetInt(PoolKey(i),EveryAccent)&EveryAccent;
 if(pool[i]==0)pool[i]=EveryAccent;
 lastLead[i]=-1;
 }}
 void StorePool(int mask){
 if(mask==0||page!=Page.Follow)return;
 pool[selectedSource]=mask;PlayerPrefs.SetInt(PoolKey(selectedSource),mask);PlayerPrefs.Save();
 }
 string SourceName(int id)=>id==26?"Punch Back":id<6?linkNames[(int)sources[id]]:id>=16?skills[id-16]:id<12?arts[id-6]:profile==2?clericArts[id-12]:profile==1?oldArts[id-12]:arts[id-6];
 int ShowRoute=>LastPose(paths[rolled[stringIndex]]);
 void RollStyle(){
 int id=stringOpener?(skill>=0?16+skill:6+move):System.Array.IndexOf(sources,choice);
 if(!stringOpener&&choice==Link.Back)id=26;
 if(id<0)id=0;
 int allowed=pool[id],bag=allowed;
 for(int n=0;n<strikes.Length;n++){
 if(bag==0)bag=allowed;
 int avoid=n==0?lastLead[id]:previousAccent;
 int choices=bag;
 if(avoid>=0&&(choices&~(1<<avoid))!=0)choices&=~(1<<avoid);
 int chosen=0,count=0;
 for(int j=0;j<accents.Length;j++)if((choices&(1<<j))!=0&&flairRandom.Next(++count)==0)chosen=j;
 if(n==0)lastLead[id]=chosen;
 previousAccent=rolled[n]=chosen;bag&=~(1<<chosen);
 }}
 void FollowMenu(){
 Txt(heroNames[profile]+"   /   Follow-ups",66,39,827,24,gold);
 Txt("Choose visual follow-ups by class. Only your timed moves trigger bonuses.",60,76,840,15);
 int tab=selectedSource==26||selectedSource<6?0:selectedSource<16?1:2;
 for(int n=0;n<3;n++){
 if(Button(new Rect(62+n*103,111,99,36),n==0?"Moves":n==1?"Arts":"Skills",tab==n?gold:white))selectedSource=n==0?0:n==1?6:16;}
 int start=tab==0?0:tab==1?6:16;
 for(int i=0;i<(tab==0?7:10);i++){
 int id=tab==0&&i==6?26:start+i;
 if(Button(new Rect(62,154+i*30,305,28),SourceName(id)+"   /   "+SourceType(id),id==selectedSource?gold:"AB9BB8"))selectedSource=id;}
 Txt(SourceName(selectedSource)+"   /   "+SourceType(selectedSource),389,109,498,19,Shade(SourceType(selectedSource)));
 int mask=pool[selectedSource];int selected=0;
 int[] grouped={0,4,6,7,1,8,10,2,5,11,3,9};
 for(int pos=0;pos<grouped.Length;pos++){
 int j=grouped[pos];
 int x=390+pos%2*252,y=152+pos/2*44;
 bool on=(mask&(1<<j))!=0;
 if(on)selected++;
 if(Button(new Rect(x,y,183,39),accents[j]+" / "+(AttackSchool)flairType[j],on?huesClass[flairType[j]]:"81768E"))StorePool(mask^(1<<j));
 if(Button(new Rect(x+186,y,57,39),"Only",on&&selected==1&&mask==(1<<j)?gold:"C0AEC5"))StorePool(1<<j);
 if(on)Box(x+3,y+3,6,33,huesClass[flairType[j]]);}
 Txt(selected==1?"One selected. Every follow-up uses this attack.":selected+" selected. Hit count, damage and timing stay fixed.",377,420,522,15,white);
 Card(398,457,215,38,"Enable all",white,()=>StorePool(EveryAccent));
 Card(630,457,250,38,"Back to combo slots",gold,()=>page=Page.Loadout);
 }
 void NewAccent(float x,float y,float f,float fade){
 if(burstKind==5){
 for(int i=0;i<12;i++){
 float a=i*.5236f+.24f,r=(10+i%3*7)*f+7;
 float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
 L(x+dx*r,y+dy*r,x+dx*(r+11*fade),y+dy*(r+11*fade),1,"59BFFF");
 L(x+dx*r,y+dy*r,x+dx*(r+14*fade),y+dy*(r+14*fade),0,white);}
 }else if(burstKind==6){
 for(int j=-5;j<=5;j++){
 float xx=x+Mathf.Sin(j*5)*8,yy=y+j*4;
 L(xx-57*fade,yy+10,xx+15,yy-5,1,"542685");
 L(xx-37*fade,yy+6,xx+13,yy-5,0,"DE9AFF");}
 }else if(burstKind==7){
 for(int n=0;n<48;n++){
 float a=f*8+n*.23f,r=7+n*.65f;
 O(x+Mathf.Cos(a)*r,y+Mathf.Sin(a)*r*.47f-21*f,fade*2,fade*1.5f,n%4==0?white:"6DFAC5");}
 }else{
 for(int i=0;i<16;i++){
 float a=i*.3927f+f*.3f,r=6+26*f;
 L(x+Mathf.Cos(a)*r,y+Mathf.Sin(a)*r,x+Mathf.Cos(a)*(r+fade*(i%2==0?16:7)),y+Mathf.Sin(a)*(r+fade*(i%2==0?16:7)),0,"FFDD68");}
 O(x,y,11*fade,9*fade,"FF8434");O(x,y,7*fade,6*fade,white);
 }}
}