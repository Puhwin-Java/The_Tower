using UnityEngine;
public partial class CinderDuel {
 bool radiant;
 Texture2D haloIcon;
 string Partner=>radiant?"Cleric":"Mira";
 readonly string[] clericArts={"Grace","Sanctuary","Sunfire","Ascension"};
 readonly string[] clericTips={"Grace  /  Restore 3 HP to each standing ally per hit","Sanctuary  /  Three hits halve incoming damage","Sunfire  /  Ignite and gain 12 power on spin kicks","Ascension  /  Launch and gain 14 power on down kicks"};
 readonly string[] oldArts=new string[4],oldTips=new string[4];
 static readonly int[] haloMap={77,79,81,82,86,87,83};
 static readonly int[] haloRun={78,79,80,81,82,81};
 static readonly int[] haloSweep={83,84,85,86,87};
 static readonly int[] haloCast={78,88,89,90,91};
 static readonly int[] haloWing={88,89,90,92,92};
 void LoadRadiant(){
 var file=Resources.Load<TextAsset>("KaiMotion/RadiantCleric");
 var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);sheet.LoadImage(file.bytes);
 var src=sheet.GetPixels32();
 haloIcon=new Texture2D(268,268,TextureFormat.RGBA32,false);
 haloIcon.SetPixels(sheet.GetPixels(5,1024-286,268,268));haloIcon.Apply();
 // Source rectangles, foot registration and scale for the differently sized rows.
 int[,] frames={
 {1044,10,1146,167,1099,164,78},{302,193,390,297,349,294,112},
 {394,193,483,297,443,294,112},{487,193,587,297,545,294,112},
 {589,193,683,297,644,294,112},{686,193,785,297,742,294,112},
 {241,370,318,449,282,445,112},{324,314,421,449,376,445,102},
 {423,317,540,449,489,444,102},{541,321,724,453,638,446,95},
 {733,320,913,449,824,445,95},{559,463,666,609,627,603,99},
 {670,454,806,610,744,602,92},{810,450,919,613,860,604,90},
 {922,451,1073,618,996,604,89},{1233,304,1536,613,1401,599,46}};
 for(int n=0;n<frames.GetLength(0);n++){
 var a=artKai[77+n]=new Cel();
 float k=frames[n,6]*.01f;
 int ox=frames[n,4],oy=frames[n,5];
 for(int j=0;j<Side;j++)for(int i=0;i<Side;i++){
 int x=ox+Mathf.RoundToInt((i-96)/k),y=oy+Mathf.RoundToInt((j-BaseY)/k);
 if(x<frames[n,0]||x>=frames[n,2]||y<frames[n,1]||y>=frames[n,3])continue;
 if(n==15&&y<465&&x<1276)continue;
 Color32 c=src[(1023-y)*1536+x];if(c.a>19)a.image[j*Side+i]=c;
 }
 float up=n==15?76:n==6?38:n>=2&&n<=5?56:72;
 a.joints[0]=new Vector2(n>=2&&n<=5?13:0,-up);
 a.joints[1]=new Vector2(0,-up*.46f);
 a.joints[2]=new Vector2(20,-up*.58f);a.joints[3]=new Vector2(9,-3);a.joints[4]=new Vector2(-9,-3);
 a.joints[5]=new Vector2(0,-up*.7f);a.joints[6]=new Vector2(-25,-up*.6f);a.joints[7]=new Vector2(-25,-up*.23f);
 }
 Destroy(sheet);Resources.UnloadAsset(file);
 System.Array.Copy(arts,6,oldArts,0,4);System.Array.Copy(desc,6,oldTips,0,4);
 SelectPartner(PlayerPrefs.GetInt(SaveKey+"radiant",1)==1);
 }
 void SelectPartner(bool selected){
 radiant=selected;System.Array.Copy(selected?clericArts:oldArts,0,arts,6,4);
 System.Array.Copy(selected?clericTips:oldTips,0,desc,6,4);
 }
 void PartySelect(){
 Panel(500,387,407,111,"A87C4D");
 GUI.color=Color.white;GUI.DrawTexture(new Rect(510,398,88,88),LabFace(true)?LabFace(true):radiant?haloIcon:miraIcon);
 Txt(radiant?"Radiant Cleric":"Mira",600,395,296,19,gold);
 Txt(radiant?"Grace heals both allies":"Bloodrose heals Mira",600,422,296,13,white);
 Card(615,451,267,34,radiant?"Switch to Mira":"Switch to Radiant Cleric",white,()=>{
 SelectPartner(!radiant);PlayerPrefs.SetInt(SaveKey+"radiant",radiant?1:0);PlayerPrefs.Save();});
 }
 void RadiantPose(float x,float y,float size,int dir,bool active){
 float p=Mathf.Clamp01(t/Mathf.Max(.01f,span));
 if(active&&phase==Phase.Chain){
 if(Opening&&p<.55f){Animate(haloRun,p/.55f,x*2,y*2,size,dir);return;}
 float q=Opening?Mathf.InverseLerp(.55f,1,p):salvo?Mathf.Clamp01(castAge/.91f):Release;
 if(!Opening&&choice==Link.None){DrawMotion(77,78,.5f+.5f*Mathf.Sin(clock*5),x*2,y*2,size,dir);return;}
 Animate(Opening&&move==7||salvo?haloWing:Opening&&(move==6||move==9)||MagicBeat(choice)?haloCast:haloSweep,q,x*2,y*2,size,dir);return;}
 int pose=active&&phase==Phase.Warn&&(held||parry>0||ouch>0)?83:77;
 DrawMotion(pose,pose,0,x*2,y*2,size,dir);
 }
 readonly string[] gripNames={"","Jab","Headbutt","Lightning","Fire","Cosmic"};
 readonly string[] gripColors={"","FFD57E","FFA580","87F6FF","FF7040","E9A7FF"};
 void GripSpark(float x,float y,float q){
 if(gripMove<3||q<=0)return;
 string color=gripColors[gripMove];
 for(int j=0;j<14;j++){
 float a=j*.45f+clock*8,r=4+q*(10+j%4*2);
 float dx=Mathf.Cos(a)*r,dy=Mathf.Sin(a)*r;
 if(gripMove==3){
 float v=y-j*4;
 L(x+Mathf.Sin(j*27)*5,v,x+Mathf.Sin((j+1)*27)*5,v-4,1,"526CD4");
 L(x+Mathf.Sin(j*27)*5,v,x+Mathf.Sin((j+1)*27)*5,v-4,0,white);
 }else if(gripMove==4){
 O(x+dx*.63f,y+dy-10*q,3*q,6*q,color);O(x+dx*.63f,y+dy-8*q,2*q,3*q,gold);
 }else StarPixel(x+dx,y+dy*.5f-dx*.41f,3*q);
 }
 O(x,y,6*q,6*q,gripMove==5?"260B49":white);
 }
}
