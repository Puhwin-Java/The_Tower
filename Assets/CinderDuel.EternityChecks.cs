using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
#if UNITY_EDITOR
 public static void VerifyEternity(){
  if(!Application.isBatchMode)throw new System.InvalidOperationException("Batch test only");
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/CinderDuel.unity");
  UnityEditor.SessionState.SetBool("Ashfall.Check",true);
  UnityEditor.EditorApplication.isPlaying=true;
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void CheckAfterLoad(){
  if(!Application.isBatchMode||!UnityEditor.SessionState.GetBool("Ashfall.Check",false))return;
  UnityEditor.SessionState.SetBool("Ashfall.Check",false);
  UnityEditor.EditorApplication.delayCall+=()=>{
   try{Object.FindFirstObjectByType<CinderDuel>().TestExpansion();Debug.Log("ASHFALL_CHECK_PASS");UnityEditor.EditorApplication.Exit(0);}
   catch(System.Exception e){Debug.LogException(e);UnityEditor.EditorApplication.Exit(1);}
  };
 }
 void TestExpansion(){
  void Check(bool ok,string message){if(!ok)throw new System.Exception(message);}
  ValidateTowerRoster();
  vault=new Archive();practice=false;runKind=0;floor=0;ResetFight();page=Page.Battle;
  int power=15;ExpansionHit(ref power,Link.Jab);
  Check(power==15&&MaxChain==(radiant?25:20)&&Gravity==1460&&shields==0&&ExtraPace==1,"base");
  for(int i=0;i<100;i++){
   floor=i;ResetFight();Check(legion[i].Length>0&&boss>0,"missing "+i);
   do{caster=Active;round=1;BuildAssault();Check(Wave>0&&Wave<=sequence.Length,"wave "+i);
   for(strike=0;strike<Wave;strike++){PlanEnemyHit();Check(Impact>0,"beat");}
   }while(NextOpponent());
  }
  Debug.Log("Checked 100 encounters");
  vault.rules=8191;vault.known=(1<<recipes.Length)-1;floor=99;ResetFight();entry=0;
  for(int i=0;i<recipes.Length;i++){if(recipes[i]==null)continue;NewRoute();int result=-1;foreach(var l in recipes[i])result=MatchSecret(l);Check(result==i,"recipe "+i);}
  NewRoute();var mixed=new[]{Link.Jab,Link.Back,Link.Rift,Link.Spin,Link.Uppercut};for(int i=0;i<5;i++)Check(MatchSecret(mixed[i])==(i==4?5:-1),"chaos");
  for(int i=0;i<3;i++)PerfectDefense(ref power);Check(secretId==6,"counter");
  for(int i=0;i<3;i++){ultimate=i;for(int j=0;j<8;j++){ultTime=.23f*j;LateUpdate();}}
  ultimate=-1;
  foreach(int i in new[]{1,2,3,4,5,6}){BeginRun(i);entry=0;LateUpdate();Check(boss>0,"run");}
  BeginRun(4);entry=0;BeginChain(0,false);
  for(step=1;step<151;step++){choice=Link.Jab;RecordHit();ExpansionHit(ref power,choice);Check(step<MaxChain,"chain");}
  LateUpdate();Check(framesKept>0,"replay");Check(shields>0,"jab");
  for(int i=0;i<10;i++)ExpansionHit(ref power,Link.Uppercut);
  Check(shields==0,"break");
  SelectPartner(true);hp=0;Resurrect();Check(hp>0,"resurrect");hp=0;Resurrect();Check(hp==0,"revive limit");
  Check(JsonUtility.FromJson<Archive>(JsonUtility.ToJson(vault)).rules==8191,"save");
 }
#endif
}
