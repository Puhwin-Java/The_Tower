using UnityEngine;
public partial class CinderDuel {
 // Each PixelLab strip contains the source key, action, and return to guard.
 readonly Figure[][] labStrips = new Figure[3][];
 readonly Texture2D[] labFaces = new Texture2D[3], vistas = new Texture2D[35];
 Texture2D insignia;
 Figure cutArc, plasma, vortex, inferno, coffer;
 Texture2D ReadLab(string key){
 var source=Resources.Load<TextAsset>("PixelLab/"+key);
 if(source==null)return null;
 var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
 tex.LoadImage(source.bytes);
 Resources.UnloadAsset(source);
 tex.filterMode=FilterMode.Point;
 tex.wrapMode=TextureWrapMode.Clamp;
 return tex;
 }
 Figure[] ReadFrames(string key,int count){
 var tex=ReadLab(key);
 if(!tex)return null;
 int w=tex.width/count,h=tex.height;
 var raw=tex.GetPixels32();
 var result=new Figure[count];
 for(int n=0;n<count;n++){
 var f=result[n]=new Figure{w=w,h=h,data=new Color32[w*h]};
 for(int j=0;j<h;j++)System.Array.Copy(raw,(h-1-j)*tex.width+n*w,f.data,j*w,w);
 }
 Destroy(tex);return result;
 }
 Figure Emblem(string key)=>ReadFrames(key,1)?[0];
 void LoadPixelLab(){
 string[] facesByHero={"kai","mira","sol"}, lands={"moon","grove","forge","iceSky","riftSky"};
 for(int i=0;i<3;i++)labFaces[i]=ReadLab(facesByHero[i]);
 for(int i=0;i<vistas.Length;i++){
 vistas[i]=ReadLab("land"+i);
 if(!vistas[i]&&i<5)vistas[i]=ReadLab(lands[i]);
 if(i<3)labStrips[i]=ReadFrames("attack"+i,9);
 }
 insignia=ReadLab("crest");
 cutArc=Emblem("blade");plasma=Emblem("boltFx");vortex=Emblem("voidFx");
 inferno=Emblem("flameFx");coffer=Emblem("cache");
 }
 void UnloadPixelLab(){
 foreach(var tex in labFaces)if(tex)Destroy(tex);
 foreach(var tex in vistas)if(tex)Destroy(tex);
 if(insignia)Destroy(insignia);
 }
 // Composite in the same top-left coordinate system as the combat sprites.
 void InkFrame(Figure f,float x,float y,float width,float opacity=1,float angle=0,int dir=1,bool fighter=false,bool friend=true){
 if(f==null||width<1||opacity<=0)return;
 float factor=f.w/(width*2),cos=Mathf.Cos(angle),sin=Mathf.Sin(angle);
 x*=2;y*=2;
 float radius=(f.w*Mathf.Abs(cos)+f.h*Mathf.Abs(sin))*.5f/factor;
 float halfH=(f.h*Mathf.Abs(cos)+f.w*Mathf.Abs(sin))*.5f/factor;
 int end=Mathf.Min(W,Mathf.CeilToInt(x+radius)),bottom=Mathf.Min(H,Mathf.CeilToInt(y+halfH));
 int start=Mathf.Max(0,(int)(x-radius));
 for(int j=Mathf.Max(0,(int)(y-halfH));j<bottom;j++){
 float dy=(j+.5f-y)*factor;
 int offset=(H-j-1)*W;
 for(int i=start;i<end;i++){
 float dx=(i+.5f-x)*factor;
 int u=(int)(f.w*.5f+dir*(dx*cos+dy*sin)),v=(int)(f.h*.5f+dy*cos-dx*sin);
 if(u<0||u>=f.w||v<0||v>=f.h)continue;
 Color32 src=f.data[v*f.w+u];if(src.a<5)continue;
 if(fighter&&negativeMix>0)src=InvertContact(src,friend);
 var dest=pixels[offset+i];
 int a=(int)(src.a*opacity),back=dest.a*(255-a)/255,total=a+back;
 if(a==0)continue;
 pixels[offset+i]=new Color32((byte)((src.r*a+dest.r*back)/total),(byte)((src.g*a+dest.g*back)/total),(byte)((src.b*a+dest.b*back)/total),(byte)total);
 }}
 }
 void TitleVista(){
 if(!vistas[0]){Img(titleArt,0,0,2);return;}
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(-96+Mathf.RoundToInt(12*Mathf.Sin(clock*.12f)),-42,1152,648),vistas[0]);
 Stripe(0,0,960,540,"0D0821",.31f);
 }
 void Seal(float x,float y,float side){
 if(!insignia)return;
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(x,y,side,side),insignia);
 }
 Texture2D LabFace(bool ally)=>labFaces[ally?(radiant?2:1):0];
 Texture2D Vista(int chapter){
 return vistas[Mathf.Clamp(chapter,0,vistas.Length-1)]??vistas[0];
 }
 void VistaLayer(Texture2D tex,float x,float width){
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(Mathf.RoundToInt(x),-46,width,width*9/16),tex);
 Stripe(0,0,960,502,"090921",.21f);
 for(int j=0;j<10;j++)Stripe(0,331+j*17,960,17,"0A0920",.024f*j);
 }
 // Frame numbers correspond to the instant each weapon reaches full extension.
 static readonly int[] labContact={5,3,6,7,5};
 bool NewStage=>Vista(floor/10);
 int StageVista=>GateFight?27:roomBattle>0?28+Room:floor%10==9?floor/10:floor%10==4?16+floor/10:(floor%2==0?floor/10:16+floor/10);
 static readonly string[] stageLight={"F6CA8A","76E8BD","F39B59","ABEDFF","FFE0AD","59D4E0","D589FF","FF975D","A490FF","FF7091"};
 void Balcony(){
 string trim=stageLight[floor/10];
 P(0,140,480,6,"18132D");P(0,140,480,1,trim);P(0,144,480,1,"52486A");
 int offset=(int)Mathf.Repeat((worldX+pan)*.52f,88);
 for(int j=0;j<7;j++){
 int x=j*88-offset;
 P(x-6,132,13,14,"19182E");P(x-4,134,2,11,"473A61");
 P(x-8,131,17,3,"433857");P(x-7,131,15,1,trim);
 for(int k=0;k<4;k++){
 float t=Mathf.Repeat(clock*1.7f+.25f*k+j*.61f,1);
 O(x+Mathf.Sin(5*t+j)*2,131-10*t,4*(1-t),5*(1-t),k%2==0?trim:gold);}
 O(x,129,1,2,white);
 }
 }
 bool HeroCut(int who,float x,float y,float size,int dir,float progress,bool recover=false){
 var strip=labStrips[who];if(strip==null)return false;
 float key=Mathf.Lerp(recover?labContact[who]:0,recover?8:labContact[who],progress);
 float width=88*size;
 float advance=Ease(.18f,1,key/labContact[who])*(1-Ease(labContact[who],8,key));
 float center=x+dir*size*(4+advance*(who==2?3:who==1?14:7));
 InkFrame(strip[Mathf.RoundToInt(key)],center,y-20.9f*size,width,1,0,dir,true);
 if(who==2&&advance>.3f)RingArt(center+dir*19*size,y-24*size,advance*22*size,.87f,clock*5,gold,8);
 return true;
 }
 bool ChainCut(bool partner,float x,float y,float size,int dir){
 if(Team||phase!=Phase.Chain||Opening||salvo||extra!=0)return false;
 int who=partner?(radiant?2:1):0;
 if(choice==Link.Slash&&Release>0)return HeroCut(who,x,y,size,dir,Release);
 if(previousLink==Link.Slash&&t<.14f*Tempo&&choice==Link.None)
 return HeroCut(who,x,y,size,dir,t/(.14f*Tempo),true);
 return false;
 }
 void ContactFlourish(float x,float y,float q,int level,bool incoming){
 if(q>=1||q<0)return;
 float fade=1-Ease(.18f,.95f,q);
 if(incoming&&lastDeflect){
 RingArt(x,y,13+q*24,.94f,clock*6,blue,8);
 InkFrame(plasma,x,y,26+q*26,.65f*fade,-q*3);return;}
 Figure flash=incoming?null:priorSchool==AttackSchool.Lightning?plasma:priorSchool==AttackSchool.Fire?inferno:priorSchool==AttackSchool.Cosmic?vortex:null;
 if(flash!=null)InkFrame(flash,x,y,21+q*32,.8f*fade,q*2);
 if(incoming||level>=3||previousLink==Link.Slash){
 int dir=incoming||impactDir<0?-1:1;
 InkFrame(cutArc,x+dir*5,y,31+q*23+Mathf.Min(12,level),.86f*fade,(level%2==0?1:-1)*(.4f+q*1.65f),dir);}
 }
}

