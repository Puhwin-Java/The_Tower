using UnityEngine;
public partial class CinderDuel {
 // The later tower reuses bestiary designs. Their attack strips are encounter-specific.
 static readonly int[] bodyIndex={0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,8,35,13,25,42,27,12,19,31,39,18,21,36,41,34,28,33,46,32,24,37,16,40,30,43,44,48,45,47,49,30,35,38,29,44,42,39,45,33,49,43,34,47,37,24,46,14,39,48,49};
 const int RunTrack=100, FootTrack=150, HandTrack=250, CastTrack=350;
 static readonly int[] castFrames={0,0,5,0,4,4,3,3,0,0,0,0,4,0,5,0,4,5,4,4,0,4,3,4,3,0,3,0,4,3,3,4,5,4,5,4,4,3,3,4,4,4,3,3,3,0,3,4,3,3};
 
 sealed class BodyMotion {
 public Figure[] keys;
 public int contact;
 public Vector2[] tip=new Vector2[9];
 public float[] sole=new float[9];
 public byte[] flow;
 }
 readonly BodyMotion[] bestiaryMoves=new BodyMotion[400];
 int lastOwner=-1,lastAction=-1;
 float contactX,contactY;
 bool priorProjectile;
 float storedRelease;
 float TipShift(BodyMotion motion,float unit,bool vertical){
 Vector2 strikeTip=motion.tip[motion.contact];
 return vertical?contactY-23+(85-strikeTip.y)*unit:contactX+4+(strikeTip.x-40)*unit;
 }
 int bodyContactFrame=-1;
 // Lazy-load the active party of enemies. Release decoded frames on a floor change.
 int loadedFloor=-1;
 void PrepareBestiary(){
 if(loadedFloor!=floor){
 System.Array.Clear(bestiaryMoves,0,bestiaryMoves.Length);
 loadedFloor=floor;
 }
 lastOwner=-1;
 ReadyBody(Active);
 if(guards>0)ReadyBody(floor);
 if(guards>1)ReadyBody(GuardId(1));
 }
 void ReadyBody(int id){
 int m=bodyIndex[id];
 TrackFor(id);TrackFor(RunTrack+m);
 if(castFrames[m]>0)TrackFor(CastTrack+m);
 TrackFor(HandTrack+id);TrackFor(FootTrack+id);
 }
 BodyMotion TrackFor(int key){
 if(bestiaryMoves[key]!=null)return bestiaryMoves[key];
 string token=key<RunTrack?"a"+key:key<FootTrack?"r"+(key-RunTrack):key<HandTrack?"k"+(key-FootTrack):key<CastTrack?"p"+(key-HandTrack):"c"+(key-CastTrack);
 return bestiaryMoves[key]=DecodeMotion(token);
 }
 BodyMotion DecodeMotion(string token){
 var file=Resources.Load<TextAsset>("BestiaryMotion/"+token);
 if(file==null)return null;
 var payload=file.bytes;Resources.UnloadAsset(file);
 // PNG followed by contact key and two 25 x 25 vector grids per transition.
 const int fields=20000;
 int n=payload.Length-fields-1;
 if(n<8)return null;
 byte[] png=new byte[n];System.Array.Copy(payload,png,n);
 var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
 tex.LoadImage(png);
 if(tex.width!=864||tex.height!=96){Destroy(tex);return null;}
 var rgba=tex.GetPixels32();Destroy(tex);
 var clip=new BodyMotion{keys=new Figure[9],contact=payload[n],flow=new byte[fields]};
 System.Array.Copy(payload,n+1,clip.flow,0,fields);
 for(int i=0;i<9;i++){
 var f=clip.keys[i]=new Figure{w=96,h=96,data=new Color32[9216]};
 int count=0;
 for(int j=0;j<96;j++){
 System.Array.Copy(rgba,(95-j)*864+i*96,f.data,j*96,96);
 for(int x=0;x<96;x++)if(f.data[j*96+x].a>=96)count++;
 }
 clip.sole[i]=SoleLine(f);
 // Ignore isolated particles when locating the leading hand, blade, fang or claw.
 int take=Mathf.Max(5,count/50),used=0;
 float sx=0,sy=0;
 for(int x=95;x>=0&&used<take;x--)for(int y=0;y<96;y++){
 if(f.data[y*96+x].a<96)continue;
 sx+=x;sy+=y;used++;
 }
 clip.tip[i]=used>0?new Vector2(sx/used,sy/used):new Vector2(60,60);
 }
 return clip;
 }
 int SelectBodyAction(int id){
 int m=bodyIndex[id];
 if(volley&&castFrames[m]>0)return CastTrack+m;
 if(volley)return id;
 if(enemy==2)return FootTrack+id;
 if(currentBlow==Blow.Jab||currentBlow==Blow.Lift||Tech==3||Tech==6)return HandTrack+id;
 return id;
 }
 void CaptureBossHit(){
 lastOwner=Striker;lastAction=SelectBodyAction(lastOwner);
 storedRelease=volley?.72f:0;priorProjectile=volley;bodyContactFrame=Time.frameCount;
 }
 static Color32 SampleBody(Color32[] a,float x,float y){
 if(x<0||y<0||x>=96||y>=96)return default;
 return a[(int)y*96+(int)x];
 }
 static float MotionLane(byte[] vectors,int p,float x,float y){
 float a=vectors[p]+x*(vectors[p+2]-vectors[p]);
 float b=vectors[p+50]+x*(vectors[p+52]-vectors[p+50]);
 return a+y*(b-a)-128;
 }
 static Color32 TweenKey(BodyMotion clip,int n,float part,float x,float y,bool soften=false){
 if(part<.025f||n==8)return SampleBody(clip.keys[n].data,x,y);
 if(part>.975f)return SampleBody(clip.keys[n+1].data,x,y);
 int i=(int)x>>2,j=(int)y>>2;
 int pos=n*2500+(j*25+i)*2;
 float tx=x*.25f-i,ty=y*.25f-j;
 var buf=clip.flow;
 float dx=MotionLane(buf,pos,tx,ty),dy=MotionLane(buf,pos+1,tx,ty);
 var a=SampleBody(clip.keys[n].data,x-part*dx,y-part*dy);
 pos+=1250;
 var b=SampleBody(clip.keys[n+1].data,x-(1-part)*MotionLane(buf,pos,tx,ty),y-(1-part)*MotionLane(buf,pos+1,tx,ty));
 // Keep the silhouette solid when a limb passes in front of the torso.
 if(a.a<30||b.a<30){
 if(!soften)return part<.5f?a:b;
 // Feather a disoccluding edge across the middle of the step without darkening the sprite.
 Color32 edge=a.a>b.a?a:b;
 float mix=Mathf.InverseLerp(.28f,.72f,part);mix=mix*mix*(3-2*mix);
 edge.a=(byte)(edge.a*(a.a>b.a?1-mix:mix));
 return edge;
 }
 return Color32.Lerp(a,b,part);
 }

 // Translate a strike to the actual on-screen guard point, including launches and knockback.
 bool CanPlantStride(float y){
 return camRise<3&&bossY<2&&enemyAir<.035f&&altitude<.025f&&y>=Y(174)-4&&y<=Y(174)+13;
 }
 bool AnimateEnemy(int id,float x,float y,float size,float p,bool support){
 bool battle=page==Page.Battle;
 bool follow=battle&&lastOwner==id&&clock>=hitBorn&&clock-hitBorn<.145f&&
 (phase==Phase.Warn||phase==Phase.Rest||phase==Phase.End);
 bool retreat=battle&&!support&&phase==Phase.Rest&&lastOwner==id&&!priorProjectile&&t>.14f&&t<.78f&&clock-hitBorn<.9f;
 if(!follow&&!retreat&&p<=0)return false;
 int model=bodyIndex[id];
 bool cast=follow?priorProjectile:volley;
 bool crossing=!follow&&battle&&!cast&&!support&&(strike==0||priorCast);
 float start=crossing?.64f:cast?.09f:.21f;
 bool approach=retreat||crossing&&p>=.09f&&p<start;
 bool moving=approach&&CanPlantStride(y);
 int action=follow?lastAction:SelectBodyAction(id);
 var clip=TrackFor(moving?RunTrack+model:action)??TrackFor(id);
 if(clip==null)return false;
 var rest=legion[id][0];
 float height=(id<5?82:96+id*.66f)+(id%5==4?19:0);
 float unit=.5f*size*Mathf.Min(height/rest.h,212f/rest.w)*Mathf.Max(rest.h,rest.w)/66;
 unit*=support?.64f:1+form*.12f;
 float key,drive=0;
 if(follow){
 float end=Ease(.018f,.145f,clock-hitBorn);
 key=Mathf.Lerp(Mathf.Lerp(clip.contact,8,storedRelease),8,end);
 drive=1-end;
 }else if(approach&&!moving){
 // Hold the attack preparation in flight rather than cycling the feet.
 float coil=retreat?1-Ease(.14f,.78f,t):Ease(.09f,start,p);
 key=clip.contact*.33f*coil;
 }else if(moving){
 float stridePhase=retreat?1-Mathf.InverseLerp(.14f,.78f,t):(p-.09f)/(start-.09f);
 float strides=model==6||model==33||model==40?1:2;
 key=Mathf.Repeat(strides*stridePhase,1)*8;
 float landing=Mathf.Abs(Mathf.Sin(key*.78539816f));
 // The run keys already contain lift. Plant the low foot on the projected ground.
 if(juggleY<5&&landing<.58f)for(int trail=0;trail<5;trail++){
 float puff=Mathf.Repeat(clock*4+trail*.2f,1);
 O(x+(6+21*puff)*size,y-(trail%3+1)*puff,2*(1-puff),1.4f*(1-puff),"A89399");
 }
 }else{
 float progress=Mathf.InverseLerp(start,cast?.72f:1,p);
 float strikeCurve=progress<.58f?.39f*progress/.58f:.39f+.61f*Ease(.58f,1,progress);
 key=clip.contact*strikeCurve;
 if(crossing&&!CanPlantStride(y))key=clip.contact*(.33f+.67f*strikeCurve);
 drive=Ease(.47f,1,progress);
 if(cast&&p>.72f)key=Mathf.Lerp(clip.contact,8,Ease(.72f,1,p)*.72f);
 if(!cast)x+=size*6*Mathf.Sin(progress*Mathf.PI*2)*.72f;
 }
 int a=Mathf.Min(8,(int)key);
 float fraction=key-a;
 Vector2 tip=Vector2.LerpUnclamped(clip.tip[a],clip.tip[Mathf.Min(8,a+1)],fraction);
 bool down=currentBlow==aiD||Tech==1||Tech==5||Tech==7;
 if(!cast&&!support&&battle&&drive>0){
 float toX=Mathf.Max(contactX+size*28+unit*5,TipShift(clip,unit,false));
 float toY=TipShift(clip,unit,true);
 x+=Mathf.Clamp(toX-x,-95*size,46*size)*drive;
 if(juggleY>4||enemyAir>.06f)y+=Mathf.Clamp(toY-y,-45*size,8*size)*drive;
 }
 if(moving||battle&&CanPlantStride(y)){
 y=Y(174);
 FloorShade(x,y,size,0);
 }
 float soleCorrection=85-SoleAt(clip,key);
 y+=(moving?soleCorrection:Mathf.Clamp(soleCorrection,-10,12))*unit;
 float handX=x+(40-tip.x)*unit,handY=y+(tip.y-85)*unit;
 if(!follow&&!cast&&action>=FootTrack&&action<CastTrack&&drive>.38f){
 // A small trail anchored at the contact point leaves the striking limb visible.
 for(int k=1;k<=5;k++){
 float age=k*.12f;
 float dx=(1+age)*k*1.7f*size;
 float dy=(action<HandTrack?1:-1)*(k*k*.19f)*size;
 O(handX+dx,handY+dy,1.7f-age*2,1.3f-age,k<2?white:tint[id]);
 }
 }
 if(!moving&&!follow){
 if(cast){
 float charge=Ease(.03f,.6f,p)*(1-Ease(.63f,.92f,p));
 if(charge>.02f){
 InkFrame(id%3==0?plasma:id%3==1?vortex:inferno,handX,handY,charge*25*size,.93f,clock*6);
 RingArt(handX,handY,charge*17*size,.9f,clock*5,tint[id],8);
 }}
 else if(drive>.04f){
 float cut=down?-1.1f:currentBlow==aiU||currentBlow==aiK||Tech==0?.97f:.2f;
 float angle=cut+(drive-.5f)*(down?-1.3f:1.3f);
 if(action<FootTrack&&model!=3)InkFrame(cutArc,handX+4,handY,drive*(19+9*size),.78f*drive,angle,-1);
 StarPixel(handX,handY,1+3*drive);
 }}
 DrawEnemyKey(clip,a,fraction,id,x,y,unit,support,moving?0:drive);
 return true;
 }
 void DrawEnemyKey(BodyMotion clip,int a,float part,int id,float x,float y,float unit,bool support,float flashAmount,bool right=false){
 float stepPx=1/(unit*2),left=x*2-(right?80:112)*unit,top=y*2-170*unit;
 int x0=Mathf.Max(0,Mathf.FloorToInt(left)),x1=Mathf.Min(W,Mathf.CeilToInt(left+192*unit));
 int y0=Mathf.Max(0,Mathf.FloorToInt(top)),y1=Mathf.Min(H,Mathf.CeilToInt(top+192*unit));
 Color32 hue=C(tint[id]);
 for(int j=y0;j<y1;j++){
 int line=(H-1-j)*W;
 float sy=(j+.5f-top)*stepPx;
 if(sy<0||sy>=96)continue;
 for(int i=x0;i<x1;i++){
 float sx=96-(i+.5f-left)*stepPx;if(right)sx=96-sx;
 if(sx<0||sx>=96)continue;
 var c=TweenKey(clip,a,part,sx,sy);if(c.a<60)continue;
 if(support)c=Color32.Lerp(c,new Color32(20,18,40,255),.3f);
 else if(form>0||id>=50)c=Color32.Lerp(c,hue,.12f*form+(id>=50?.14f:0));
 if(flashAmount>.1f&&sx<94&&clip.keys[a].data[(int)sy*96+(int)sx+1].a<45)
 c=Color32.Lerp(c,hue,flashAmount*.65f);
 pixels[line+i]=negativeMix>0&&!support?InvertContact(c,false):c;
 }}
 }
}
