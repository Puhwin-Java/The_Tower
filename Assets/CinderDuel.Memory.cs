using UnityEngine;
public partial class CinderDuel {
 // Preserve the existing save key. Stage 8 tracks recruitment inside the castle.
 int memory;
 bool FirstKeep=>memory==8;
 bool Alone=>GateFight||FirstKeep&&vault.seals==0;
 void SaveMemory(int id){
 memory=id;PlayerPrefs.SetInt(SaveKey+"memory",id);PlayerPrefs.Save();
 }
 void ResumeStory(){
 if(FirstKeep){SelectPartner(true);OpenDungeon();return;}
 if(memory>0&&memory<7)SaveMemory(7);
 ApproachCastle();
 }
}
