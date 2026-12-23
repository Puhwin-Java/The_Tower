using UnityEngine;

public partial class CinderDuel {
 const string ImpactPref="Ashfall.ImpactFrames";
 int impactLevel;
 int impactStep=-1;
 float impactStart,impactX,impactY;
 string impactColor;

 float faultStart=-20,negativeMix;
 int faultFrame=-1;
 bool burstUp,playerSlam;
 void GroundImpact(bool up,bool onPlayer=false){
    if(impactLevel==0)return;
    float gap=Time.unscaledTime-faultStart;
    if(gap<(impactLevel==1?1.2f:.18f))return;
    faultStart=Time.unscaledTime;faultFrame=Time.frameCount;
    burstUp=up;playerSlam=onPlayer;
 }
 float FaultAge=>Time.unscaledTime-faultStart;
 // Tint only the sprite pixels, preserving coverage at antialiased edges.
 Color32 InvertContact(Color32 c,bool premultiplied){
    int top=premultiplied?c.a:255;
    int rr=Mathf.Max(0,top-c.r),gg=Mathf.Max(0,top-c.g),bb=Mathf.Max(0,top-c.b);
    Color32 negative=burstUp
      ?new Color32((byte)(rr*3/4),(byte)gg,(byte)bb,c.a)
      :new Color32((byte)rr,(byte)(gg*7/8),(byte)(bb*2/3),c.a);
    return Color32.Lerp(c,negative,negativeMix);
 }
 void GroundShards(float x,float y){
    float f=FaultAge/.245f;
    if(f<0||f>=1||impactLevel==0)return;
    string rim=burstUp?"62ECFF":"FF8357";
    float p=1-(1-f)*(1-f),width=47+74*p;
    float kick=.52f+.48f*p;
    RingArt(x,y,width,.14f,0,rim,56);
    if(f<.46f){
      float reach=1-f/.46f;
      for(int sign=-1;sign<=1;sign+=2){
       float end=x+sign*(width+62*reach);
       L(x,y,end,y-3,1,rim);L(x,y,end,y-3,0,white);
       L(x,y,x+sign*41*reach,y-89*reach,1,rim);
       L(x,y,x+sign*41*reach,y-89*reach,0,white);
      }
    }
    for(int j=-9;j<=9;j++){
      float side=j/9f,dx=side*width,travel=(1-side*side)*(60+(j*j%7)*9);
      float tip=burstUp?y-15-travel*kick:y-3-travel*.66f*Mathf.Sin((.25f+.75f*f)*Mathf.PI);
      float tail=(burstUp?1:-1)*(1-f)*(8+travel*.28f);
      float px=x+dx;
      L(px,tip,px-side*12*(1-f),tip+tail,f<.32f&&j%3==0?1:0,j%3==0?white:rim);
      if(j%2==0){
       float h=2+(1-f)*3;
       O(px,tip,h,h*.76f,"21162E");L(px-h,tip,px,tip-h*.72f,0,rim);}
    }
 }
 void ResetImpact(){
    faultStart=-20;faultFrame=-1;negativeMix=0;
    impactStart=-100;
    impactStep=-1;
    impactLevel=PlayerPrefs.GetInt(ImpactPref+".level",PlayerPrefs.GetInt(ImpactPref,1)==0?0:2);
 }
 void ImpactOption(){
    if(Button(new Rect(623,438,270,35),"Impact frames   "+(impactLevel==2?"Frequent":impactLevel==1?"Rare":"Off"),impactLevel>0?gold:white)){
        impactLevel=(impactLevel+1)%3;faultStart=-20;
        PlayerPrefs.SetInt(ImpactPref+".level",impactLevel);PlayerPrefs.Save();
        impactStart=-100;
    }
 }
 void ImpactOnDamage(string hit){
    if(boss==0) CueImpact("FF7436",true);
    else if(hit=="RIPOSTE" && flawless && Wave>=3 && strike+1==Wave) CueImpact("60EFFF");
    else if(phase==Phase.Duet && duoHits==4 && hit.StartsWith("TWIN NOVA")) CueImpact("D394FF");
    else if(impactLevel==2){
     if(hit=="RIPOSTE"||hit=="CLASH")CueImpact(blue);
     else if(hit=="METEOR KICK"||phase==Phase.Duet&&duoHits==1)CueImpact(gold);
     else if(phase==Phase.Chain&&step>0&&impactStep!=step){
      impactStep=step;
      if(step==1||step%3==0||fourth||choice==Link.Dive||choice==Link.Uppercut||MagicBeat(choice))
       CueImpact(choice==Link.None?jobColors[Actor]:Shade(ClassOf(choice)));
     }
    }
 }
 void CueImpact(string color,bool final=false){
    float gap=impactLevel==1?6f:final?.22f:.85f;
    if(impactLevel==0 || Time.unscaledTime-impactStart<gap)return;
    impactStart=Time.unscaledTime;
    impactColor=color;
 }
 // Three graphic beats, independent of the combat simulation.
 void PaintImpact(){
    float age=Time.unscaledTime-impactStart;
    if(age<0 || age>=(impactLevel==2?.067f:.05f) || Event.current.type!=EventType.Repaint)return;
    int beat=Mathf.Min(2,(int)(age*(impactLevel==2?45:60)));
    float x=impactX,y=impactY;
    var pivot=new Vector2(x,y);
    var matrix=GUI.matrix;
    var tint=GUI.color;
    try{
        Stripe(0,0,960,500,"10091D",beat==0?.39f:beat==1?.21f:.08f);
        for(int i=0;i<20;i++){
            GUI.matrix=matrix;
            GUIUtility.RotateAroundPivot(i*18-16+(i%5==0?0:i%4*2),pivot);
            bool major=i%5==0;
            float start=beat*(major?14:26)+i%5*3;
            float len=(major?126:30+i*37%51)*(1-.21f*beat);
            float w=major?10:4;
            for(int j=0;j<3;j++){
                float h=w*(3-j)/3;
                Stripe(x+start+j*len/3,y-h/2,len/3+1,h,impactColor,.97f-.23f*beat);
            }
            Stripe(x+start,y-w*.15f,len*.74f,w*.3f,"FFF7D9",1-.24f*beat);
            if(beat>0)Stripe(x+start+len+9,y-2,6,3,"FFE197",.84f);
        }
    }finally{GUI.matrix=matrix;GUI.color=tint;}
 }
}
