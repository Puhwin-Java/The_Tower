using UnityEngine;
public partial class CinderDuel {
 int strata;
 string RealmName=>below?(strata==1?"Crystal Depths":strata==2?"Ember Vault":"Molten Core"):
 camRise>1580?"Event Horizon":camRise>960?"Spiral Nebula":camRise>560?"Outer Orbit":camRise>85?"Highwind Isles":stages[floor];
 void Horizons(){
 float scroll=worldX+pan;
 if(below){CavernPass(scroll);return;}
 if(camRise<560)return;
 float h=camRise;
 for(int i=0;i<4;i++){
 float x=Mathf.Repeat(i*173-clock*(34+i*9)-scroll*.12f,620)-65;
 float y=Mathf.Repeat(i*67+clock*13+h*.22f,209);
 L(x,y,x+36,y-11,0,"8763AD");L(x,y,x+13,y-4,0,"FBADDA");O(x,y,2,1,white);}
 float px=97+Mathf.Sin(scroll*.002f)*55,py=58+(h-450)*.18f;
 if(py<260){
 O(px,py,54,54,"6F8ECC");O(px,py,52,52,"282650");
 for(int n=-49;n<44;n++){
 float width=Mathf.Sqrt(2500-n*n);
 L(px-width,py+n,px+width*.58f-6*Mathf.Sin(n*.16f),py+n,0,n%11==0?"E1BBE7":n<0?"9783D8":"5D55AC");}
 for(int n=-86;n<86;n++){
 float slope=n*.24f+10*Mathf.Sqrt(Mathf.Max(0,1-n*n/7396f));
 P((int)px+n,(int)(py+slope),1,3,"FFBC98");P((int)px+n,(int)(py+slope)+5,1,1,"FFEDD6");}}
 if(h<690)return;
 float cx=330+38*Mathf.Sin(scroll*.001f),cy=79+33*Mathf.Sin(h*.004f);
 float scale=Ease(690,1280,h);
 for(int i=0;i<460;i++){
 float r=(8+i%115)*scale;
 float a=i/115*1.5708f+r*.045f+clock*.18f;
 float x=cx+Mathf.Cos(a)*r,y=cy+Mathf.Sin(a)*r*.38f-(x-cx)*.26f;
 O(x,y,1+i%3,1,i%7==0?"FFDEB9":i%4==0?"C092FB":"754A98");}
 O(cx,cy,14*scale,8*scale,"FFB6BC");O(cx,cy,8*scale,5*scale,white);
 if(h<1280)return;
 float size=Ease(1280,2000,h),bx=117+23*Mathf.Sin(scroll*.003f),by=88+6*Mathf.Cos(clock*.5f);
 for(int i=0;i<4;i++)O(bx,by,(49-i*3)*size,(49-i*3)*size,i==0?"682C64":i==1?"DB5572":i==2?"FFBD78":"0A061B");
 for(int i=-94;i<95;i++){
 float b=i*.18f+Mathf.Sin(i*.05f+clock*2)*1.6f;
 L(bx+i*size,by+b*size,bx+i*size,by+(b+4)*size,0,i%4==0?"FF7543":"FFDF95");}
 }
 void CavernPass(float scroll){
 float q=Ease(0,1,descent),offset=(1-q)*260;
 if(q<=0)return;
 string glow=strata==1?"68EDFF":strata==2?"FF924A":"FFDB65";
 string mid=strata==1?"4153BA":strata==2?"9A3348":"EB4223";
 if(strata>1){
 P(0,(int)offset,480,156,strata==2?"321730":"55132B");
 for(int i=0;i<480;i+=2){
 int h=24+(int)(9*Mathf.Sin(i*.039f+clock)+6*Mathf.Cos(i*.097f));
 P(i,(int)offset+151-h,2,h+8,mid);
 P(i,(int)offset+151-h,2,2,glow);}
 }
 for(int i=0;i<23;i++){
 int x=(int)Mathf.Repeat(i*29-scroll*.54f,650)-65;
 int h=25+(i*37%44);
 for(int a=-14;a<15;a++){
 int len=(int)(h*(1-Mathf.Abs(a)/15f));
 P(x+a,(int)offset,1,len,"170F29");P(x+a,(int)offset+len,1,3,"482540");}
 if(i%4==1){
 int start=(int)offset+h;
 P(x-2,start,5,155-h,mid);P(x,start,1,155-h,glow);
 for(int j=0;j<4;j++)P(x-1,start+(int)Mathf.Repeat(clock*57+j*29,140-h),2,6,white);}
 if(i%2==0)for(int j=0;j<41;j++){
 int w=1+(40-j)/4;
 P(x+j/4-w,(int)offset+149-j,w*2,1,mid);P(x+j/4-w,(int)offset+149-j,2,1,glow);}
 }
 for(int i=0;i<65;i++){
 int x=(int)Mathf.Repeat(i*143-scroll*.87f+9*Mathf.Sin(clock+i),480);
 int y=(int)(offset+155-Mathf.Repeat(i*67+clock*(12+i%23),146));
 P(x,y,1,2,glow);}
 }
}