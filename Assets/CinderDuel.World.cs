using UnityEngine;
public partial class CinderDuel {
 Texture2D titleArt;
 Texture2D[] scenes=new Texture2D[11],scenery=new Texture2D[11];
 readonly string[] skyTop={"102C63","151536","280E2A","12245C","090520","14071F","061D29","291633","4B1642","101435","171030"};
 readonly string[] horizon={"FFBF89","F59472","FF6A32","82EFE9","763FAD","CB264A","72E5A0","F79439","FFBE91","3CAEEF","FFE7A6"};
 readonly string[] decks={"735044","413355","501E2B","305071","262345","36142E","183844","4D2934","753856","1C3760","433357"};
 void SkillArt(float p,float x,float y){
 string hue=tint[skill/2];
 int points=skill%2==0?5:8;
 for(int i=0;i<points;i++){
 float a=clock*5+i*6.283185f/points;
 float r=26+Mathf.Sin(p*3.14159f)*11;
 float xx=x+r*Mathf.Cos(a),yy=y-22+r*.72f*Mathf.Sin(a);
 O(xx,yy,3,3,hue);O(xx,yy,1,1,white);
 L(xx,yy,x+r*Mathf.Cos(a+.3f),y-22+r*.72f*Mathf.Sin(a+.3f),0,hue);}}
 void SignatureArt(float p,float x,float y,float u,float v,int borrowed=-1){
 string color=tint[borrowed<0?Striker:borrowed];
 int styleId=borrowed<0?Style:schools[borrowed];
 float t0=Mathf.Clamp01((p-.26f)/.74f);
 float r=Mathf.Lerp(u-20,x+11,t0*t0);
 float h=y-23;
 if(styleId>=6){
 int kind=styleId==10?(borrowed<0?strike:borrowed)%5:styleId-6;
 if(kind==0){
 for(int i=0;i<6;i++){
 float a=r+i*16,b=34+13*Mathf.Sin(clock*8+i);
 L(a+11,y,a,y-b,3,"165346");L(a+8,y,a,y-b,1,color);
 L(a+5,y-12,a-6,y-22,1,color);O(a,y-b,2,2,white);}
 }else if(kind==1){
 float b=h-72*Mathf.Sin(Mathf.PI*t0);
 for(int i=0;i<12;i++){
 float a=i*.5236f+clock*5;
 L(r+Mathf.Cos(a)*10,b+Mathf.Sin(a)*10,r+Mathf.Cos(a)*18,b+Mathf.Sin(a)*18,2,color);}
 O(r,b,13,13,"361B37");L(r,b,r+8,b-6,1,white);L(r,b,r-4,b-8,0,gold);
 }else if(kind==2){
 for(int d=-1;d<=1;d+=2){
 float xx=x+11+d*(r-x-11);
 for(int i=0;i<24;i++){
 float a=i*.115f-1.33f;
 O(xx+d*(1-Mathf.Cos(a))*32,h+Mathf.Sin(a)*23,2,2,i%4==0?white:color);}
 }}
 else if(kind==3){
 float b=h-120*(1-t0*t0);
 for(int i=0;i<9;i++){
 float xx=x+11+Mathf.Sin(i*34+Mathf.Floor(clock*21))*8;
 L(xx,b-i*13,x+11,b-(i+1)*13,2,color);L(xx,b-i*13,x+11,b-(i+1)*13,0,white);}
 O(x+11,b,6,5,white);
 }else{
 for(int i=0;i<8;i++){
 float a=clock*4+i*.7854f;
 float xx=r+Mathf.Cos(a)*28,yy=h+Mathf.Sin(a)*28;
 L(r,h,xx,yy,2,"E55887");L(r,h,xx,yy,0,white);}
 O(r,h,11,11,color);O(r,h,6,6,white);}
 return;}
 if(styleId==0){
 for(int i=0;i<46;i++){
 float top=y-6-30*Mathf.Exp(-i*.08f)+Mathf.Sin(i*.2f+clock*9)*3;
 L(r+i,top,r+i,y,0,"2174AD");O(r+i,top,2,2,color);}
 for(int i=0;i<16;i++)O(r+i*2,h-9+Mathf.Sin(i+clock*5)*6,1,1,white);}
 else if(styleId==1){
 for(int i=0;i<7;i++){
 float a=clock*6+i*.898f;
 L(r,h,r+Mathf.Cos(a)*22,h+Mathf.Sin(a)*22,2,"6B3C31");
 L(r,h,r+Mathf.Cos(a)*23,h+Mathf.Sin(a)*23,0,color);}
 O(r,h,7,7,gold);}
 else if(styleId==2){
 float b=h-112*Mathf.Sin(t0*3.14159f)-26*(1-t0);
 for(int i=22;i>0;i--)O(r+i*1.45f,b-i*.6f,14-i*.54f,12-i*.46f,i%3==0?gold:red);
 O(r,b,9,10,"401C29");L(r-7,b-4,r+5,b+6,1,Flame);}
 else if(styleId==3){
 float b=h-112*(1-t0*t0);
 for(int i=-1;i<=1;i++){float xx=x+12+i*28*(1-t0);
 L(xx+14,b-27,xx,b,3,"2D7DBD");L(xx+12,b-25,xx,b,1,color);O(xx,b,2,2,white);}}
 else if(styleId==4){
 for(int i=0;i<40;i++){float a=i*.157f+clock*6;
 O(r+Mathf.Cos(a)*20,h+Mathf.Sin(a)*12,2,2,i%4==0?white:color);}
 O(r,h,13,13,"13082C");O(r,h,6,6,"57267D");}
 else{
 float b=h+Mathf.Sin(t0*Mathf.PI)*(strike%2==0?-55:35);
 for(int i=0;i<14;i++){float a=clock*6+i*.45f;
 L(r,b,r+Mathf.Cos(a)*22,b+Mathf.Sin(a)*22,1,red);}
 O(r,b,16,16,color);O(r,b,13,13,"120920");O(r-6,b-5,3,3,white);}}
 void BuildStages(){
 var save=canvas;var buffer=pixels;int w=W,h=H;
 var rnd=new System.Random(304);
 int R(int n)=>rnd.Next(n);
 void Sky(int n){
 for(int j=0;j<270;j++){
 float q=Mathf.Clamp01(j/137f);
 P(0,j,W,1,ColorUtility.ToHtmlStringRGB(Color.Lerp(C(skyTop[n]),C(horizon[n]),q*q)));}
 for(int i=0;i<250;i++)P(R(W),R(117),1,1,"DBDBFF");}
 void Keep(int x,int y,int width,int bottom,string light){
 int half=width/2;
 P(x-half,y,width,bottom-y,"100F24");P(x-half,y,2,bottom-y,"56304C");
 for(int j=y+5;j<bottom;j+=14){
 P(x-half,j,width,2,"291930");
 for(int k=x-half+4;k<x+half-2;k+=6)if(R(4)==0)P(k,j+3,2,5,light);}
 for(int i=0;i<width;i++){
 int b=half+3-i/2;
 P(x-b,y-i,b*2,1,"151127");P(x-b,y-i,2,1,"57223A");}
 P(x,y-width-13,1,15,"241830");
 for(int i=0;i<16;i++)P(x+i,y-width-13+(int)(Mathf.Sin(i*.4f)*2),1,6-i/3,"D43242");}
 StartArt();Sky(5);
 for(int j=0;j<60;j++)P(R(480),55+R(108),R(80),R(3)+1,"861C42");
 O(350,100,84,84,"79132E");O(350,100,79,79,"F74C40");O(350,100,75,75,"FF9961");
 for(int i=0;i<470;i++)P(280+R(141),65+R(70),R(7),1,"FC815C");
 for(int i=0;i<15;i++){int x=220+R(260);Keep(x,155+R(50),12+R(18),260,"AA444C");}
 for(int j=0;j<7;j++){int x=348+(j-3)*21;Keep(x,69+Mathf.Abs(j-3)*28,24,270,gold);}
 Keep(348,68,36,270,"FF9566");
 for(int i=0;i<4;i++){int y=85+i*42;P(324,y,49,3,"562337");P(322,y-1,54,1,"CA5341");}
 for(int x=0;x<480;x++){
 int y=(int)(223+15*Mathf.Sin(x*.048f)+R(9));P(x,y,1,80,dark);}
 for(int x=0;x<306;x++)for(int j=0;j<270;j++){
 int idx=j*480+x;
 pixels[idx]=Color32.Lerp(new Color32(9,8,25,255),pixels[idx],Ease(178,306,x));}
 // Keep the left title field dark while allowing a few scattered stars.
 for(int i=0;i<125;i++)P(R(255),R(268),1,1,"362644");
 titleArt=Finish();
 for(int n=0;n<11;n++){
 StartArt();Sky(n);
 if(n==0){
 O(300,96,30,30,"FFE5AE");P(0,112,480,158,"197EA2");
 for(int j=0;j<870;j++){int y=112+R(52);P(R(480),y,2+R(26),1,j%2==0?"59C9C5":"156498");P(292+R(42)-15,y,R(13),1,"FFD89B");}
 }else if(n==4){
 O(170,90,66,66,"A785DA");O(183,81,58,58,"513584");
 for(int j=-110;j<=110;j++)if(j<65||j>82)P(170+j,92-j/4,1,5,"F4B4BD");}
 else if(n==5){O(238,86,64,64,"FF6039");O(238,86,61,61,"FFB260");O(241,83,59,59,"240B23");}
 else if(n==6){
 O(315,83,40,40,"B2FFD9");
 for(int j=0;j<45;j++){int x=R(480),y=R(95);
 P(x,y,6,150,"155052");O(x,y,26,18,"137167");O(x-6,y-7,18,10,"328F71");}}
 else if(n==7){
 for(int i=0;i<14;i++)Keep(R(480),90+R(60),14,180,gold);
 O(238,90,62,62,"4A2544");O(238,90,56,56,gold);O(238,90,54,54,"2A1836");
 for(int i=0;i<60;i++){float a=i*.10472f;
 L(238+50*Mathf.Cos(a),90+50*Mathf.Sin(a),238+45*Mathf.Cos(a),90+45*Mathf.Sin(a),i%5==0?1:0,gold);}
 L(238,90,258,56,1,white);L(238,90,215,83,2,gold);}
 else if(n==8){
 O(126,80,32,32,"FFDEAC");O(194,66,12,12,"FFACC9");
 for(int i=0;i<480;i++)for(int z=0;z<3;z++){
 int y=93+z*18+(int)(Mathf.Sin(i*.023f+z*4)*15);
 P(i,y,1,100,z==0?"ED877C":z==1?"BF546E":"87365C");P(i,y,1,1,"FFD395");}}
 else if(n==9){
 for(int i=0;i<84;i++){int x=R(480),y=R(53);O(x,y,45,19,"182453");O(x,y-6,42,19,"29296A");}
 for(int i=0;i<7;i++){int x=R(480);for(int j=0;j<9;j++){
 int xx=x+R(26)-13;L(x,44+j*11,xx,55+j*11,0,"ACDAFF");x=xx;}}}
 else if(n==10){
 for(int i=0;i<72;i++){float a=i*.08727f;
 L(240,86,240+Mathf.Cos(a)*115,86+Mathf.Sin(a)*115,0,"E1A581");}
 O(240,86,66,66,"FFF6D1");O(240,86,61,61,"AE668D");O(240,86,53,53,"FFE3A4");O(240,86,47,47,"FFFBDD");
 for(int j=0;j<15;j++)Keep(R(480),121+R(30),12,170,gold);}
 else if(n==2){
 for(int x=0;x<480;x++){
 int y=48+(int)(Mathf.Abs(x-235)*.58f)+R(4);P(x,y,1,200,"481C2E");P(x,y,1,6,"FE6B25");}
 for(int i=0;i<72;i++){int x=225+R(28);L(x,59,x+R(65)-32,10+R(38),1,i%3==0?gold:"A2252E");}}
 else if(n==1){O(306,77,36,36,"FFDAA1");for(int i=0;i<12;i++)Keep(165+i*18,77+R(48),15,177,gold);}
 else{
 for(int i=0;i<480;i++){
 int y=(int)(41+13*Mathf.Sin(i*.025f)+6*Mathf.Sin(i*.08f));
 P(i,y,1,12+R(10),"378AB4");P(i,y,1,2,"95FFDE");
 int peak=(int)(65+56*Mathf.Abs(Mathf.Sin(i*.025f)));P(i,peak,1,108,"355299");P(i,peak,1,9+R(14),"D0EBFB");}}
 scenes[n]=Finish();
 StartArt(2048,270);
 for(int i=0;i<2048;i++){
 int y=139+R(5);P(i,y,1,126,decks[n]);P(i,y,1,3,tint[n]);}
 for(int x=20;x<2048;x+=116+R(93)){
 int y=50+R(59);
 if(n==0){for(int i=0;i<94;i++)P(x+(int)(i*i*.002f),y+i,5,1,"2B1632");
 for(int d=-1;d<=1;d+=2)for(int i=0;i<40;i++){int v=y+(int)(i*i*.024f-i*.66f);P(x+i*d,v,2,3+R(7),"103743");P(x+i*d,v-9,2,3,"19504E");}}
 else if(n==6){for(int j=0;j<98;j++)P(x+(int)(Mathf.Sin(j*.09f)*6),y+j,6,1,"122C35");
 for(int j=0;j<12;j++)O(x+R(52)-26,y+R(21),12,7,j%2==0?"123839":"18544E");}
 else if(n==8||n==10){P(x,y,14,150-y,decks[n]);P(x,y,2,150-y,tint[n]);P(x-4,y,22,6,decks[n]);O(x+7,y-9,3,6,tint[n]);}
 else if(n==9){L(x,145,x+19,y,4,decks[n]);L(x,145,x+19,y,1,tint[n]);}
 else if(n==1||n==5||n==7){Keep(x,y,22+R(14),150,tint[n]);}
 else if(n==2||n==3){
 for(int i=0;i<4;i++){int length=25+R(65);for(int k=0;k<length;k++){
 int u=x+i*11-k/6;P(u,145-k,10,1,n==2?"291430":"3174A1");P(u,145-k,2,1,tint[n]);}}}
 else{O(x,y,22,22,"2A1950");O(x-3,y-4,18,17,"523981");L(x-35,y+8,x+33,y-9,1,"DA92D3");}}
 scenery[n]=Finish();}
 canvas=save;pixels=buffer;W=w;H=h;}
 readonly int[] chapterHall={1,2,3,4,5,6,7,9,8};
 bool ClassicStage=>Zone<0&&floor%4==2&&floor!=2;
 void Landscape(){
 int variant=floor/10;
 float travel=worldX+pan;
 if(NewStage){
 float slide=84*Mathf.Sin(travel*.0016f+floor*.72f);
 VistaLayer(Vista(StageVista),-96+slide,1152);
 Stripe(0,0,960,500,tint[floor],.045f);
 }else if(ClassicStage){
 int id=(floor/4)%11;
 Img(scenes[id],0,0,2);
 float shift=Mathf.Repeat(travel*.47f,2048);
 float layerScale=2+(battleZoom-100)*.006f;
 for(int i=0;i<2;i++)Img(scenery[id],layerScale*(i*2048-shift),altitude*410+145*(2-layerScale),layerScale);
 }else{
 float width=960+(64+variant*34)*Mathf.Max(.15f,1+(battleZoom-100)*.028f);
 float x=(960-width)*(.5f+.44f*Mathf.Sin(travel*.0018f+floor*.93f));
 GUI.color=Color.white;
 if((floor/3)%2==1)GUI.DrawTextureWithTexCoords(new Rect(x,0,width,500),arena,new Rect(1,0,-1,1));
 else GUI.DrawTexture(new Rect(x,0,width,500),arena);
 Stripe(0,0,960,500,tint[floor],.025f+.018f*variant);
 }
 if(Zone==8){
 float orbital=clock*.34f+floor;
 Stripe(0,0,960,500,tint[floor],.16f);
 for(int i=0;i<106;i++){
 float a=i*2.4f+orbital,r=18+Mathf.Repeat(i*7+clock*10,148);
 Stripe(491+Mathf.Cos(a)*r*1.77f,190+Mathf.Sin(a)*r*.48f,2+i%4,2,i%4==0?white:tint[floor],.74f);}
 }
 if(variant>=4||form>0){
 float cx=720+72*Mathf.Sin(travel*.0006f);
 for(int j=0;j<88;j++){
 float a=clock*.19f+j*.0714f;
 Stripe(cx+Mathf.Cos(a)*86,156+Mathf.Sin(a)*86,3,3,tint[floor],.64f);
 if(j%4==0)Stripe(cx+Mathf.Cos(a)*94,156+Mathf.Sin(a)*94,2,8,gold,.68f);}
 }
 for(int i=0;i<52+variant*12;i++){
 float x=Mathf.Repeat(i*107-travel*.62f+clock*((floor%5)-2)*12,960);
 float y=Mathf.Repeat(i*73+clock*(halls[floor]==3?-42:17+i%21),397);
 if(floor%5==1)Stripe(x,y,1,9,"B9D4FF",.55f);
 else Stripe(x,y,i%3+1,2+i%2,i%4==0?white:tint[floor],.34f+.25f*Mathf.Sin(i+clock*3));}
 for(int j=0;j<3;j++){
 float x=Mathf.Repeat(j*421-travel*.28f+clock*12,1300)-340;
 for(int k=0;k<9;k++)Stripe(x+k*9,308+j*18+6*Mathf.Sin(j+clock),295-k*18,2+k,tint[floor],.015f);}
 }
}
