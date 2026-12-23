using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
bool replaying;
int extraRequest=-1;
int framesKept,frameBack,latest;
readonly Color32[][] tape=new Color32[90][];
readonly string[] stamps=new string[90];
Texture2D still,preview;
void CaptureDrill(){
 if(runKind!=4||replaying)return;
 latest=(latest+1)%90;framesKept=Mathf.Min(90,framesKept+1);
 Color32[] dest=tape[latest]??(tape[latest]=new Color32[480*270]);
 for(int i=0;i<270;i++)for(int j=0;j<480;j++)dest[i*480+j]=pixels[i*1920+j*2];
 stamps[latest]=phase+"    /    "+step+" hits     /     "+(phase==Phase.Warn?"Impact "+(Impact-t).ToString("0.000"):phase==Phase.Chain?"Contact "+(Beat(false)-t).ToString("0.000"):"Ready")+"    "+(queued?"Input queued":"");
}
void PlaybackKeys(Keyboard k){
 if(k==null)return;
 if(k.escapeKey.wasPressedThisFrame||PressExtra(5)){replaying=false;return;}
 if(k.leftArrowKey.wasPressedThisFrame)frameBack=Mathf.Min(framesKept-1,frameBack+1);
 if(k.rightArrowKey.wasPressedThisFrame)frameBack=Mathf.Max(0,frameBack-1);
}
void DrawReplayCard(int id){
 if(!preview)preview=new Texture2D(480,270,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
 if(Event.current.type==EventType.Repaint){
 var old=canvas;var buffer=pixels;int w=W,h=H;
 try{
 W=480;H=270;canvas=preview;pixels=previewBuffer;System.Array.Clear(pixels,0,pixels.Length);
 float f=Mathf.Repeat(clock*.68f,1);
 float elev=id==1?80*(1-f):id==0?64*f:0;
 PaintFoe(Active,139,(185-elev)*.5f,.85f,0,Mathf.Sin(f*3.14f),false);
 PoseStrike(Actor,id==1?Motion.Dive:id==0?Motion.Rise:Motion.Jab,f,89.5f+28*f,(179-elev)*.5f,.73f,1,false);
 FinisherArt(id,f,278,185-elev);Finish();
 }finally{canvas=old;pixels=buffer;W=w;H=h;}}
 GUI.color=Color.white;GUI.DrawTexture(new Rect(375,288,193,95),preview);
}
readonly Color32[] previewBuffer=new Color32[480*270];
bool SpecialScreen(){
 if(replaying){
 int n=(latest+90-frameBack)%90;
 if(!still)still=new Texture2D(480,270,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
 if(Event.current.type==EventType.Repaint){still.SetPixels32(tape[n]);still.Apply(false);}
 Box(0,0,960,500,dark);Img(still,0,0,2);
 Txt(stamps[n],35,20,888,18,gold);
 Card(50,431,207,48,"Earlier",white,()=>frameBack=Mathf.Min(framesKept-1,frameBack+1));
 Txt("Frame   -"+frameBack,263,435,155,18,gold);
 Card(427,431,201,48,"Later",white,()=>frameBack=Mathf.Max(0,frameBack-1));
 Card(654,431,242,48,"Resume",gold,()=>replaying=false);
 return true;}
 if(ultimate>=0||entry>0){
 Box(0,0,960,54,dark);Box(0,408,960,92,dark);
 Txt(entry>0?districts[Mathf.Min(8,floor/10)]+"   /   "+stages[floor]:jobs[ultimate],0,13,960,18,gold);
 Txt(entry>0?lords[floor]:finals[ultimate],34,416,892,32,entry>0?tint[floor]:jobColors[ultimate]);
 Txt(entry>0?(Enabled(16)&&(floor+Actor)%7==3?heroNames[Actor]+(Actor==0?"   /   Thunder remembers you.":Actor==1?"   /   Even your shadow fears me.":"   /   This light is your last warning."):signature[floor])+"    /    Space to skip":"Signature art",0,464,960,15,white);
 return true;}
 if(beamBeat>0&&!cinema){BeamScreen();return true;}
 if(clash>0&&!cinema){
 Stripe(0,0,960,500,dark,.65f);
 float r=36+Mathf.Abs(clash-.16f)*147;
 for(int j=0;j<64;j++){
 float a=j*.09817f;Box(478+Mathf.Cos(a)*r,231+Mathf.Sin(a)*r,4,4,r<52?white:gold);
 Box(478+Mathf.Cos(a)*36,231+Mathf.Sin(a)*36,3,3,blue);}
 Txt(KeyName(8),390,213,180,31,gold);Txt("Clash   /   Parry as the rings meet",0,412,960,24,white);
 return true;}
 return false;
}
void ExpansionHud(){
 if(phase==Phase.End||cinema)return;
 StyleHud();
 if(runKind!=0)Txt(runNames[runKind]+(runKind==4?"    "+ShortName(extraKeys[5])+" replay":"   "+(runDepth+1)),12,93,250,13,gold);
 if(clock-noticeAt<.86f){
 Stripe(310,93,340,24,dark,.88f);
 Txt(proclamation,312,94,336,14,gold);
 }
 if(phase==Phase.Pick&&!expanded&&!modeDrawer){
 RouteHint();
 if(Zone>=0)Txt(districts[Zone]+"   /   "+dangers[Reality],125,387,710,16,white);
 if(Enabled(5)||Enabled(11)||Enabled(8)&&vault.soul>=0){
 Stripe(60,435,840,46,dark,.9f);
 int h=Actor;
 Txt(heroNames[h]+"    "+energy[h]+"/12",67,443,177,16,jobColors[h]);
 if(Enabled(5)&&Button(new Rect(245,439,193,38),formHits[h]>0?formsTitle[h]+"   "+formHits[h]:ShortName(extraKeys[3])+"  Transform  6",energy[h]>=6||formHits[h]>0?gold:"9386A1"))extraRequest=3;
 if(Enabled(11)&&Button(new Rect(445,439,182,38),ShortName(extraKeys[2])+"  Ultimate  12",energy[h]>=12?gold:"9386A1"))extraRequest=2;
 if(Enabled(8)&&vault.soul>=0&&Button(new Rect(633,439,260,38),soulSpent?"Soul spent":ShortName(extraKeys[4])+"  "+signature[vault.soul],soulSpent?"9386A1":gold))extraRequest=4;}
 }
 if(phase==Phase.Warn){
 if(Enabled(3))Txt(ShortName(extraKeys[0])+"   Dodge",4,451,108,13,blue);
 if(Enabled(2)&&juggleY>7)Txt(ShortName(extraKeys[1])+"  Recover",849,450,108,13,Mathf.Abs(juggleV)<100?gold:white);
 if(Reality>0)Txt(dangers[Reality],228,363,500,16,gold);}
}
void FinishPose(){
 if(!Enabled(9))return;
 float q=Ease(.12f,1,t);
 if(Event.current.type==EventType.Repaint){
 System.Array.Clear(pixels,0,pixels.Length);
 PoseStrike(Actor,Actor==2?Motion.Cast:Actor==1?Motion.Cut:Motion.Kick,q,121,80.5f,1.12f,1);
 RingArt(121,81,59,.99f,clock,jobColors[Actor]);Finish();}
 Img(actors,0,0,1);
}
AudioSource[] score;
void ScoreTick(){
 bool play=Enabled(10)&&page==Page.Battle&&!replaying;
 if(!play&&score==null)return;
 if(score==null){
 score=new AudioSource[3];
 int[] tune={0,7,12,3,-5,2,7,10,-2,5,10,14,-4,3,8,7};
 double start=AudioSettings.dspTime+.15;
 for(int layer=0;layer<3;layer++){
 var a=score[layer]=gameObject.AddComponent<AudioSource>();
 a.loop=true;a.volume=0;a.playOnAwake=false;
 int rate=22050;float[] wave=new float[rate*8];
 for(int i=0;i<wave.Length;i++){
 float time=(float)i/rate;
 int beat=(int)(time*2);
 float local=time%(.5f/(layer==2?2:1));
 float freq=110*Mathf.Pow(2,(tune[layer==0?beat/4*4:beat]+(layer==1?12:0))/12f);
 float phaseA=6.28318f*freq*local;
 wave[i]=layer==2?.55f*Mathf.Exp(-local*26)*Mathf.Sin(340*local+28*(1-Mathf.Exp(-32*local))):
 (.49f*Mathf.Sin(phaseA)+.24f*Mathf.Sin(1.5f*phaseA)+.15f*Mathf.Sin(phaseA*2))*Mathf.Sin(local*6.283185f)*Mathf.Exp(-local*(layer==0?1:5));}
 a.clip=AudioClip.Create("Eternity "+layer,wave.Length,1,rate,false);a.clip.SetData(wave,0);a.PlayScheduled(start);}
 }
 for(int i=0;i<3;i++){
 float target=!play?0:i==0?.24f:phase==Phase.Chain&&step>=i*4?.28f:0;
 score[i].volume=hushed?0:Mathf.MoveTowards(score[i].volume,target,Time.unscaledDeltaTime*1.4f);}
}
void StopScore(){
 if(faces!=null)foreach(var icon in faces)Destroy(icon);
 if(still)Destroy(still);if(preview)Destroy(preview);
 if(score!=null)foreach(var a in score)if(a&&a.clip)Destroy(a.clip);
}

}
