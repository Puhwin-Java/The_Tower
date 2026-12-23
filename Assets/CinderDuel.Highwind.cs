using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {

 readonly string[] moveSummary={
 "","Launch the enemy and return from underground.","Drive the enemy down through the floor.",
 "Quick punch that pushes right.","Cut through an airborne enemy.","Strike a grounded enemy five times.",
 "Spin behind the enemy and kick left.","Blink into range and extend the next timing window.",
 "Call five bolts on an airborne target.","Five fiery eruptions launch and burn.",
 "Five surges restore 5 HP.","Fire five shards and extend the next timing window.",
 "Every five steps, land five free strikes.","Slip behind the target and punch them far left."};
 string MoveInfo(Link l)=>Martial(l)?techTips[(int)l-22]:Shot(l)?shotTips[ShotId(l)]:moveSummary[(int)l]+"   /   "+perks[profile][(int)l];
 Texture2D skyGarden;
 void BuildSkyGarden(){
 StartArt(600,335);
 var random=new System.Random(91);
 for(int j=0;j<H;j++){
 float f=(j/3)*3f/H;
 Color32 c=f<.50f?Color.Lerp(C("22317C"),C("62BEE3"),2*f):Color.Lerp(C("62BEE3"),C("FFCCA0"),(f-.50f)*2);
 for(int i=0;i<W;i++)pixels[(H-j-1)*W+i]=c;}
 for(int n=0;n<92;n++)O(random.Next(600),random.Next(0,92),.7f,.7f,"B7DBEE");
 for(int j=7;j>=0;j--){
 int r=24+j*4;
 string[] rings={"FFFCDE","FFEDAF","FFE7AE","FFDAAD","FFCEAB","F1C7C3","CDBFDE","A1BBE0"};
 O(444,115,r,r,rings[j]);}
 for(int i=0;i<12;i++)P(402+random.Next(-20,66),103+random.Next(40),12+random.Next(35),1,"FFF5CE");
 void Cloud(int x,int y,int w,string shadow,string mid,string light){
 for(int k=0;k<9;k++){
 int dx=x+w*(k-4)/5,r=(int)(w*(.16f+random.NextDouble()*.21f)),dy=y+Mathf.Abs(k-4)*w/19;
 O(dx,dy,r,r*.55f,light);O(dx-2,dy+3,r,r*.54f,mid);O(dx-4,dy+8,r,r*.49f,shadow);}
 P(x-w,y+w/6,w*2,5,shadow);
 }
 for(int i=0;i<17;i++)Cloud(i*42,165+random.Next(53),random.Next(40,86),"87B8DA","C9E0EA","FFF6D5");
 for(int k=0;k<7;k++){
 int x=35+k*91,y=172+random.Next(58),w=k==1?53:random.Next(15,39);
 for(int j=0;j<w;j++){
 int a=w-j+random.Next(4);
 P(x-a,y+j,a*2,1,j%9<3?"425A91":"4D6398");P(x+a/3,y+j,a*2/3,1,"7890BA");}
 for(int i=-2;i<=2;i++){
 int xx=x+i*w/3,h=random.Next(8,26);
 P(xx,y-h,2,h,"47527A");O(xx,y-h,9,6,"388895");O(xx-2,y-h-3,6,4,"83E2CA");}
 P(x-w,y-4,2*w,5,"388895");P(x-w,y-4,w*2,1,"ACF8DF");
 for(int j=0;j<64;j++){
 int xx=x+w/2+j*j/420;
 P(xx,y+j,5+j/20,1,"5BBEE7");P(xx+3,y+j,1,1,"F7FFFF");
 if(j%6==0)P(xx-2,y+j,1,2,"E3FAFF");}
 for(int j=0;j<6;j++)O(x-w+random.Next(w*2),y-4,3+random.Next(4),3,"4D99A4");
 }
 for(int i=0;i<14;i++)Cloud(i*50,250+random.Next(35),random.Next(54,101),"869ED2","EABDD1","FFF7E2");
 skyGarden=Finish();
 }
 void CloudSea(){
 float x=-120-106*Mathf.Sin((worldX+pan)*.0014f);
 GUI.color=new Color(1,1,1,Ease(12,132,camRise));
 GUI.DrawTexture(new Rect(-96-90*Mathf.Sin((worldX+pan)*.0014f),-104+98*Ease(50,590,camRise),1152,648),Vista(11));
 if(camRise>450){
 GUI.color=new Color(1,1,1,Ease(450,650,camRise));
 GUI.DrawTexture(new Rect(-96-65*Mathf.Sin(pan*.004f),-48,1152,648),Vista(12));}
 }
 void Highwind(){
 for(int i=0;i<9;i++){
 float x=Mathf.Repeat(156+clock*18+i*13-(worldX+pan)*.23f,530)-25;
 float y=30+Mathf.Abs(i-4)*6+Mathf.Sin(i+clock)*3+camRise*.09f;
 float tilt=3*Mathf.Sin(clock*6+i);
 L(x-4,y+tilt,x,y,0,"273968");L(x,y,x+4,y+tilt,0,"273968");}
 for(int i=0;i<6;i++){
 int x=(int)Mathf.Repeat(i*173+clock*9-(worldX+pan)*.47f,610)-65;
 int y=(int)Mathf.Repeat(34+i*91+camRise*.44f,338)-36;
 for(int j=-3;j<=3;j++){
 int r=16-Mathf.Abs(j)*3;
 O(x+j*10,y,r,r*.45f,"FFF9DF");O(x+j*10,y+3,r,r*.44f,"ACCCEF");}
 P(x-50,y+6,86,1,"DBF2FF");}
 }
}