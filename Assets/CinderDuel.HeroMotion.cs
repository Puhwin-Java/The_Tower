using UnityEngine;
public partial class CinderDuel {
 // PixelLab poses are authored on a 96px canvas, facing right.
 enum Motion { Idle, Run, Jump, Fall, Land, Jab, Kick, Rise, Cut, Dive, Cast, Guard, Hurt, Flip, Spin, Walk, Dash, Tuck, Drift, PushOff }
 readonly BodyMotion[,] heroLibrary=new BodyMotion[3,20];
 void LoadHeroMotions(){
 
 
 for(int i=0;i<3;i++)for(int j=0;j<20;j++)
 heroLibrary[i,j]=DecodeMotion("hero"+i+"_"+(j>16?j+1:j));
 }
 static float SoleLine(Figure f){
 // Treat a few detached sparks as air. Look for the first row of solid boot pixels.
 int ink=0;
 for(int y=95;y>=0;y--){
 for(int x=12;x<85;x++)if(f.data[y*96+x].a>150)ink++;
 if(ink>=5)return y+1;
 }
 return 85;
 }
 static float SoleAt(BodyMotion clip,float key){
 int a=Mathf.Min(8,(int)key);
 return Mathf.Lerp(clip.sole[a],clip.sole[Mathf.Min(8,a+1)],key-a);
 }
 void FloorShade(float x,float y,float size,float lift){
 if(lift>100||size<=0)return;
 float spread=(21+lift*.056f)*size;
 float strength=.72f*(1-Mathf.Clamp01(lift/100));
 for(int j=-4;j<=4;j++){
 int row=Mathf.RoundToInt(y*2)+j;
 if(row<0||row>=H)continue;
 float q=j/(5.8f*size);
 for(int col=Mathf.Max(0,(int)(x*2-spread*2));col<Mathf.Min(W,x*2+spread*2);col++){
 float u=(col-x*2)/(spread*2);
 float weight=strength*(1-q*q-u*u);
 if(weight<=0)continue;
 int at=(H-row-1)*W+col;
 Color32 c=pixels[at];
 pixels[at]=Color32.Lerp(c.a==0?new Color32(12,8,30,0):c,new Color32(9,6,25,255),weight);
 }}
 }
 int PartyArt(bool ally)=>!ally?0:radiant?2:1;
 // Keep the actor ID for gameplay and swap only the battle artwork and its pivot.
 int BattleModel(int who) => (page==Page.Battle || page==Page.Pause) && who<2 ? 1-who : who;
 static int ModelPivot(int model) => model==0?49:model==1?47:45;
 bool ShowHero(int who,Motion moveId,float time,float x,float y,float size,int dir,bool plant=true,float turn=0){
 int model=BattleModel(who);
 var clip=heroLibrary[model,(int)moveId];
 if(clip==null||size<=0)return false;
 float key=Mathf.Clamp01(time)*8;
 int a=Mathf.Min(8,(int)key);
 float f=key-a;
 float unit=size*(who==2?.88f:.86f);
 float feet=plant?SoleAt(clip,key):clip.sole[0];
 float pivot=ModelPivot(model);
 float left=x*2-2*unit*(dir<0?96-pivot:pivot);
 float top=y*2-2*unit*feet;
 float inv=.5f/unit;
 bool rolling=turn!=0;
 float cs=Mathf.Cos(turn),sn=Mathf.Sin(turn);
 float cx=x*2,cy=(y-27*unit)*2;
 int x0=Mathf.Max(0,Mathf.FloorToInt(left)),x1=Mathf.Min(W,Mathf.CeilToInt(left+192*unit));
 int y0=Mathf.Max(0,Mathf.FloorToInt(top)),y1=Mathf.Min(H,Mathf.CeilToInt(top+192*unit));
 if(rolling){
 int pad=Mathf.CeilToInt(136*unit);
 x0=Mathf.Max(0,(int)cx-pad);x1=Mathf.Min(W,(int)cx+pad);
 y0=Mathf.Max(0,(int)cy-pad);y1=Mathf.Min(H,(int)cy+pad);
 }
 for(int row=y0;row<y1;row++){
 int line=(H-1-row)*W;
 float sy=(row+.5f-top)*inv;
 if(!rolling&&(sy<0||sy>=96))continue;
 for(int col=x0;col<x1;col++){
 float sx=(col+.5f-left)*inv;
 if(rolling){
 float dx=(col+.5f-cx)*inv,dy=(row+.5f-cy)*inv;
 sx=pivot+cs*dx+sn*dy;
 sy=feet-27-sn*dx+cs*dy;
 if(sy<0||sy>=96)continue;
 }
 if(dir<0)sx=96-sx;
 if(sx<0||sx>=96)continue;
 Color32 c=TweenKey(clip,a,f,sx,sy,moveId>=Motion.Dash);if(c.a<50)continue;
 if(negativeMix>0)c=InvertContact(c,true);
 if(echoTint)c=Color32.Lerp(c,new Color32(83,27,140,235),.5f);
 if(c.a<205)c=Color32.Lerp(pixels[line+col],c,c.a/255f);
 pixels[line+col]=c;
 }}
 return true;
 }
 static Motion StrikePose(Link link){
 switch(link){
 case Link.Uppercut:return Motion.Rise;
 case Link.Dive:case Link.Axe:return Motion.Dive;
 case Link.Spin:case Link.Drill:return Motion.Spin;
 case Link.Slash:case Link.Splitter:case Link.Rift:return Motion.Cut;
 case Link.Knee:return Motion.Kick;
 case Link.Jab:case Link.Back:case Link.Fists:case Link.Throw:case Link.Grab:return Motion.Jab;
 default:return Motion.Cast;
 }}
 bool PoseStrike(int who,Motion pose,float progress,float x,float y,float size,int dir,bool planted=true){
 int model=BattleModel(who);
 var clip=heroLibrary[model,(int)pose];if(clip==null)return false;
 float q=Mathf.Clamp01(progress);
 float key=q*clip.contact;
 float dx=(clip.tip[clip.contact].x-ModelPivot(model))*.86f;
 float travel=Mathf.Clamp(31-dx,-3,14)*size*Ease(.32f,1,q);
 return ShowHero(who,pose,key*.125f,x+dir*travel,y,size,dir,planted);
 }
 bool PartyPose(bool partner,float x,float y,float size,int dir,bool block){
 int who=PartyArt(partner);
 if(heroLibrary[BattleModel(who),0]==null)return false;
 float ground=Y(174);
 bool grounded=camRise<6&&Mathf.Abs(y-ground)<9&&juggleY<3&&heightBoss<8;
 if(grounded)y=ground;
 if(phase==Phase.Warn){
 if(block||guard>0||parry>0)return ShowHero(who,Motion.Guard,.43f+.08f*Mathf.Sin(11*clock),x,y,size,1,grounded);
 if(ouch>0)return ShowHero(who,Motion.Hurt,1-Mathf.Clamp01(ouch/.34f),x,y,size,1,grounded);
 }
 if(phase==Phase.Rest&&t<.38f){
 if(!grounded&&y<ground-12)return ShowHero(who,Motion.Drift,FallCycle,x,y,size,dir,false);
 return ShowHero(who,Motion.Land,Mathf.Lerp(.4f,1,t/.38f),x,y,size,dir);
 }
 if(phase!=Phase.Chain)return ShowHero(who,Motion.Idle,Mathf.Repeat(clock*.92f+.25f*who,1),x,y,size,dir);
 float p=Mathf.Clamp01(t/Mathf.Max(.001f,span));
 if(Opening){
 bool vault=move==2||move==5||move==8||move==9;
 if(vault&&p>.28f&&p<.69f)return ShowHero(who,Motion.Jump,Mathf.InverseLerp(.28f,.69f,p)*.68f,x,y,size,dir,false);
 if(p<.64f){
 float run=p/(vault?.28f:.64f);
 // The launch ends on frame four of the dash. Keep that exact silhouette at the join.
 bool launch=run<.66f;
 float key=launch?Ease(0,.66f,run):.5f+.5f*Ease(.66f,1,run);
 return ShowHero(who,launch?Motion.PushOff:Motion.Dash,key,x,y,size,dir,grounded);
 }
 Motion first=skill>=0?Motion.Cast:move==0||move==9?Motion.Rise:move==1||move==6?Motion.Cut:move==2?Motion.Dive:move==3?Motion.Kick:move==8?Motion.Spin:move==7?Motion.Cast:Motion.Jab;
 return PoseStrike(who,first,Mathf.InverseLerp(.64f,1,p),x,y,size,dir,grounded);
 }
 if(choice!=Link.None&&Release>.001f)return PoseStrike(who,StrikePose(choice),Release,x,y,size,dir,grounded);
 if(previousLink!=Link.None&&t<.16f*Tempo){
 Motion last=StrikePose(previousLink);var clip=heroLibrary[BattleModel(who),(int)last];
 if(clip!=null)return ShowHero(who,last,Mathf.Lerp(clip.contact,8,t/(.16f*Tempo))*.125f,x,y,size,dir,grounded);
 }
 if(heightBoss>22)return ShowHero(who,rise>0?Motion.Jump:Motion.Drift,rise>0?.32f+.32f*p:FallCycle,x,y,size,dir,false);
 return ShowHero(who,Motion.Idle,Mathf.Repeat(clock*1.6f,1),x,y,size,dir);
 }
 bool SidePose(bool ally,float x,float y,float scale,int dir,bool team){
 int who=PartyArt(ally);
 if(team&&phase==Phase.Chain){
 float p=Mathf.Clamp01(t/Mathf.Max(.001f,span));
 if(p<.58f)return ShowHero(who,Motion.Jump,p,x,y,scale,dir,false);
 return PoseStrike(who,who==2?Motion.Cast:Motion.Cut,Mathf.InverseLerp(.58f,1,p),x,y,scale,dir,false);
 }
 return ShowHero(who,Motion.Idle,Mathf.Repeat(clock*.8f+.2f,1),x,y,scale,dir);
 }
}
