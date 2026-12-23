using UnityEngine;
public partial class CinderDuel {
 class Figure {
 public int w,h;
 public Color32[] data;
 }
 readonly Figure[][] legion=new Figure[Floors][];
 Texture2D hub,chronicle,arena;
 int arenaIndex=-1;
 Texture2D Sheet(string id){
 var file=Resources.Load<TextAsset>("RuinArt/"+id);
 var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
 tex.LoadImage(file.bytes);tex.wrapMode=TextureWrapMode.Clamp;Resources.UnloadAsset(file);return tex;
 }
 Figure Slice(Texture2D sheet,int src,int left,int top,int right,int bottom){
 float r=sheet.width/900f;
 int x=Mathf.RoundToInt(left*r),y=Mathf.RoundToInt(top*r);
 int w=Mathf.Min(sheet.width-x,Mathf.RoundToInt(right*r)-x),h=Mathf.Min(sheet.height-y,Mathf.RoundToInt(bottom*r)-y);
 Color[] raw=sheet.GetPixels(x,sheet.height-y-h,w,h);
 var pix=new Color32[w*h];int l=w,a=h,b=0,z=0;
 for(int j=0;j<h;j++)for(int i=0;i<w;i++){
 Color32 c=raw[(h-1-j)*w+i];
 int d=src==1?Mathf.Max(Mathf.Abs(c.r-69),Mathf.Max(Mathf.Abs(c.g-69),Mathf.Abs(c.b-80))):
 src==3?Mathf.Max(Mathf.Abs(c.r-9),Mathf.Max(Mathf.Abs(c.g-11),Mathf.Abs(c.b-16))):Mathf.Max(c.r,Mathf.Max(c.g,c.b));
 int cut=src==1?10:src==3?7:4;
 if(d<=cut)continue;
 c.a=(byte)Mathf.Min(255,(d-cut)*28);pix[j*w+i]=c;
 if(d<cut+6)continue;
 l=Mathf.Min(l,i);z=Mathf.Max(z,i);a=Mathf.Min(a,j);b=Mathf.Max(b,j);}
 if(l>z||a>b)return new Figure{w=w,h=h,data=pix};
 var f=new Figure{w=z-l+1,h=b-a+1};f.data=new Color32[f.w*f.h];
 for(int j=0;j<f.h;j++)System.Array.Copy(pix,(j+a)*w+l,f.data,j*f.w,f.w);
 return f;
 }
 void LoadLegion(){
 hub=Sheet("a0");chronicle=Sheet("b0");
 int[] div={13,56,106,151,207,261,316,376,450,524};
 for(int src=1;src<=3;src++){
 var sheet=Sheet("b"+src);
 for(int n=0;n<Floors;n++){
 int[] box=cuts[n];if(box[0]!=src)continue;
 if(src!=3){legion[n]=new[]{Slice(sheet,src,box[1],box[2],box[3],box[4])};continue;}
 int row=box[1],top=div[row]+2,bot=div[row+1]-2;
 int[] bounds={94,129,164,202,207,243,271,298,327,332,370,403,440,476,657,689,716,744,767};
 if(row>=6){
 int[] crop=row==6?new[]{94,151,151,202,94,151,207,252,252,292,292,327,207,252,332,385,385,433,433,477,433,477,657,703,703,740,740,768}:
 row==7?new[]{94,151,151,202,94,151,207,249,249,286,286,328,207,249,332,378,378,429,429,478,429,478,657,697,697,733,733,768}:
 new[]{94,152,152,204,94,152,208,247,247,286,286,328,208,247,332,382,382,429,429,478,429,478,656,697,697,733,733,768};
 var wide=new Figure[14];
 for(int j=0;j<14;j++)wide[j]=Slice(sheet,src,crop[2*j],top,crop[2*j+1],bot);
 legion[n]=wide;continue;
 }
 var frames=new Figure[14];int k=0;
 for(int j=0;j<bounds.Length-1;j++){
 if(j==3||j==8||j==13||j==17)continue;
 frames[k++]=Slice(sheet,src,bounds[j],top,bounds[j+1],bot);}
 legion[n]=frames;}
 Destroy(sheet);}
 }
 void DressBoss(){
 PrepareBestiary();
 int hall=Zone<0?halls[floor]:chapterHall[Zone];
 if(arenaIndex!=hall){
 if(arena)Destroy(arena);arenaIndex=hall;arena=Sheet("a"+arenaIndex);}
 var f=legion[Active][0];
 if(bossIcon)Destroy(bossIcon);
 bossIcon=new Texture2D(48,48,TextureFormat.RGBA32,false);
 var icon=new Color32[48*48];int side=Mathf.Min(f.w,Mathf.Max(10,f.h*2/3));
 for(int j=0;j<48;j++)for(int i=0;i<48;i++){
 int sx=(f.w-side)/2+(47-i)*side/48,sy=Mathf.Min(f.h-1,j*side/48);
 icon[(47-j)*48+i]=f.data[sy*f.w+sx];}
 bossIcon.SetPixels32(icon);bossIcon.Apply();
 }
 void PaintFoe(int id,float x,float y,float size,float p,float recoil,bool support){
 if(AnimateEnemy(id,x,y,size,p,support))return;
 Figure[] poses=legion[id];
 int kind=schools[id],motion=id%7;
 float cycle=clock*(2.4f+.23f*(id%8))+id;
 float wind=Ease(.08f,.61f,p),snap=Ease(.61f,.97f,p);
 float thrust=snap-wind*.31f;
 int pose=0;
 if(poses.Length>1){
 pose=recoil>.16f?11+Mathf.Min(2,(int)((1-recoil)*3)):p>.48f?7+Mathf.Min(3,(int)(Ease(.48f,1,p)*4)):p>0?3+(int)(p*8)%4:(int)(clock*5)%3;}
 var f=poses[pose];
 float target=(id<5?82:96+id*.66f)+(id%5==4?19:0);
 float scale=size*Mathf.Min(target/poses[0].h,212f/poses[0].w)*(support?.64f:1+form*.12f);
 if(!support&&salvo&&(choice==Link.Suplex||choice==Link.Throw)){
 // Inverse sampling around the torso keeps the lifted opponent attached during the roll.
 float q=TechniqueTime;
 float angle=choice==Link.Suplex?-Mathf.PI*Ease(.06f,.89f,q):6.283185f*Ease(.22f,1,q);
 float ca=Mathf.Cos(angle),sa=Mathf.Sin(angle);
 x*=2;
 float cy=y*2-f.h*scale*.5f;
 int reach=Mathf.CeilToInt((f.w+f.h)*scale*.5f);
 for(int j=Mathf.Max(0,(int)cy-reach);j<Mathf.Min(H,(int)cy+reach);j++){
 for(int i=Mathf.Max(0,(int)x-reach);i<Mathf.Min(W,(int)x+reach);i++){
 float dx=(i-x)/scale,dy=(j-cy)/scale;
 int col=(int)(f.w*.5f-dx*ca-dy*sa),row=(int)(f.h*.5f+dy*ca-dx*sa);
 if(col<0||row<0||col>=f.w||row>=f.h)continue;
 Color32 sample=f.data[row*f.w+col];
 if(sample.a>=45)pixels[(H-1-j)*W+i]=sample;
 }}
 return;
 }
 float lift=0;
 float arc=Mathf.Sin(p*Mathf.PI);
 x=x*2+size*(recoil*15-thrust*(volley?10:18));
 y=y*2-size*(lift+arc*(motion==0?24:motion==1?12:motion==4?33:4));
 float squish=1-.07f*arc+.05f*snap-.13f*recoil+.018f*Mathf.Sin(cycle);
 if(phase==Phase.Slam&&kickSent&&!support)squish*=.49f;
 Color32 hue=C(tint[id]);
 // A thin edge on the leading side follows the silhouette, even on flying enemies.
 float charge=Ease(.14f,.73f,p)*(1-Ease(.87f,1,p));
 Color32 edge=Color32.Lerp(hue,new Color32(255,247,220,255),.48f);
 int rimStep=Mathf.Max(1,Mathf.CeilToInt(1.6f/scale));
 int top=Mathf.Max(0,(int)(y-f.h*scale*squish)),end=Mathf.Min(H,(int)y);
 for(int j=top;j<end;j++){
 float v=(y-j)/(scale*squish);
 int row=f.h-1-(int)v;if(row<0||row>=f.h)continue;
 float q=v/f.h,shoulder=Ease(.2f,.7f,q);
 float bend=shoulder*(recoil*14-thrust*(8+motion*2)+Mathf.Sin(cycle)*2);
 float stride=arc*Mathf.Sin(p*17)*(1-shoulder)*6;
 float limb=Mathf.Sin(q*3.14159f);
 float stretch=1+limb*thrust*(.1f+.03f*motion);
 float center=x+(bend+stride)*size;
 int radius=(int)(f.w*scale*stretch*.5f)+2;
 int line=(H-j-1)*W;
 for(int i=Mathf.Max(0,(int)center-radius);i<Mathf.Min(W,(int)center+radius);i++){
 float u=(center-i)/(scale*stretch);
 float outer=Mathf.Clamp01(Mathf.Abs(u)*2/f.w);
 int r=row;
 if(poses.Length==1){
 float flap=(motion==2||kind==10||id>=42?6:2)*Mathf.Sin(cycle*1.8f+outer*2)+arc*(motion+1);
 r+=(int)(outer*outer*flap*scale/size);
 if(r<0||r>=f.h)continue;}
 int col=(int)(u+f.w*.5f);
 if(col<0||col>=f.w)continue;
 var c=f.data[r*f.w+col];if(c.a<45)continue;
 if(Enabled(9)&&!support&&boss<MaxLife*.55f&&((col+2*r+id)%29<2||r>f.h*.7f))c=Color32.Lerp(c,new Color32(154,29,44,255),.46f);
 if(id>=50)c=Color32.Lerp(c,hue,.12f+.12f*q);
 if(support)c=Color32.Lerp(c,new Color32(20,18,40,255),.3f);
 else if(form>0)c=Color32.Lerp(c,hue,.14f*form);
 if(charge>0&&(col+rimStep>=f.w||r<rimStep||f.data[r*f.w+col+rimStep].a<45||f.data[(r-rimStep)*f.w+col].a<45))
 c=Color32.Lerp(c,edge,charge*.84f);
 if(recoil>.64f)c=Color32.Lerp(c,new Color32(255,231,213,255),(recoil-.64f)*1.45f);
 pixels[line+i]=negativeMix>0&&!support?InvertContact(c,false):c;
 }}
 }
 void Ash(float x,float y,float s,float hit,float recoil,bool slam){
 bool attack=phase==Phase.Warn;
 float p=attack?Mathf.Clamp01(t/Impact):0;
 if(guards>0&&altitude<.24f){
 for(int n=0;n<guards;n++){
 int id=n==0?floor:GuardId(1);
 float bx=Mathf.Min(443,x+61+n*39),by=y-23-n*17;
 PaintFoe(id,bx,by,s,attack&&Striker==id?p:0,0,true);
 if(attack&&Striker==id)O(bx,by-57,3,3,gold);
 }}
 if(form>0||Frenzy)for(int j=0;j<32;j++){
 float a=j*.19635f+clock*(1+form*.3f);
 O(x+Mathf.Cos(a)*(39+form*5),y-32+Mathf.Sin(a)*37,j%4==0?2:1,1,tint[Active]);}
 if(Active>=50)CrownArt(Active,x,y,s);
 PaintFoe(Active,x,y,s,attack&&Striker==Active?p:0,recoil,false);
 }
}

