#if UNITY_EDITOR
using UnityEngine;
public partial class CinderDuel {
 [ContextMenu("Validate tower roster")]
 void ValidateTowerRoster(){
  if(lords.Length!=Floors||stages.Length!=Floors||cuts.Length!=Floors||halls.Length!=Floors||schools.Length!=Floors||vitality.Length!=Floors||tint.Length!=Floors||signature.Length!=Floors)throw new System.InvalidOperationException("Tower roster length mismatch");
  for(int i=0;i<Floors;i++){
   if(halls[i]<1||halls[i]>9||schools[i]<0||schools[i]>=patternsA.Length||cuts[i].Length!=(cuts[i][0]==3?2:5))throw new System.InvalidOperationException("Invalid floor "+(i+1));
  }
 }
}
#endif