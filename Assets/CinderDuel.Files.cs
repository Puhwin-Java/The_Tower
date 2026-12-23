using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 const string FileIndex="Ashfall.ActiveFile";
 int saveSlot=1,replaceFile;
 string saveRoot="";
 static string FileVersion(int id)=>"Ashfall.File."+id+".generation";
 static string FileRoot(int id){
 int v=PlayerPrefs.GetInt(FileVersion(id),0);
 // Keep the original keys intact for pre-slot players.
 return id==1&&v==0?"":"Ashfall."+id+"."+v+".";
 }
 void ReadSaveIndex(){
 saveSlot=Mathf.Clamp(PlayerPrefs.GetInt(FileIndex,1),1,5);
 saveRoot=FileRoot(saveSlot);memory=PlayerPrefs.GetInt(SaveKey+"memory");
 }
 bool FileExists(int id)=>id==saveSlot||PlayerPrefs.HasKey(FileVersion(id))||
    PlayerPrefs.HasKey(FileRoot(id)+LegacyTower+"wins")||PlayerPrefs.HasKey(FileRoot(id)+ControlRoot);
 void SelectFile(int id,bool create){
 if(id<1||id>5)return;
 FlushTraining();StoreHall();
 if(create)PlayerPrefs.SetInt(FileVersion(id),PlayerPrefs.GetInt(FileVersion(id))+1);
 PlayerPrefs.SetInt(FileIndex,id);PlayerPrefs.Save();ReadSaveIndex();
 vault=new Archive();carryHealth=hubGift=false;runKind=roomBattle=0;hubNext=-1;practice=false;replaceFile=0;
 cleared=Mathf.Clamp(PlayerPrefs.GetInt(SaveKey+"wins"),0,Floors);
 floor=Mathf.Min(cleared,Floors-1);book=floor/10;
 SelectPartner(PlayerPrefs.GetInt(SaveKey+"radiant",1)==1);
 LoadHeroes();LoadEternity();profile=-1;UseProfile(0);
 ResetFight();page=Page.Title;
 if(create){SaveMemory(7);PlayerPrefs.SetInt(SaveKey+"gate",1);SaveTower();StoreHall();}
 if(GatePending||FirstKeep)ResumeStory();
 }
 void SaveMenu(){
 TitleVista();Stripe(0,0,960,540,"09081A",.86f);
 Txt("Tower chronicles",66,20,828,29,gold);
 Txt("Five independent journeys     /     Controls and camera are shared",65,65,830,15,white);
 if(replaceFile>0){
 Panel(163,149,634,231,coral);
 Txt("Start over in slot "+replaceFile+"?",180,177,600,24,gold);
 Txt("This replaces this slot's tower, heroes, gear and dungeon progress.",182,225,596,16,white);
 Card(199,294,267,49,"Keep save",mint,()=>replaceFile=0);
 Card(494,294,267,49,"Replace save",coral,()=>SelectFile(replaceFile,true));
 return;}
 for(int i=1;i<=5;i++){
 int id=i,y=102+(i-1)*69;
 bool used=FileExists(id),active=saveSlot==id;
 int wins=active?cleared:PlayerPrefs.GetInt(FileRoot(id)+LegacyTower+"wins");
 int chapter=PlayerPrefs.GetInt(FileRoot(id)+LegacyTower+"memory");
 bool outside=PlayerPrefs.GetInt(FileRoot(id)+LegacyTower+"gate")==1;
 bool cleric=active?radiant:PlayerPrefs.GetInt(FileRoot(id)+LegacyTower+"radiant",1)==1;
 Panel(78,y,804,61,active?gold:used?"675888":"403756");
 Txt("0"+id,91,y+12,52,21,active?gold:white);
 Txt(!used?"Empty":chapter==8?"Inside the castle":outside?"Castle approach":wins>=Floors?"Tower conquered":"Floor "+(wins+1)+" / "+Floors,148,y+4,342,17,used?white:"978FA9");
 Txt(chapter==8?"Find your allies":outside?"Radiant Cleric":used?"Kai  +  "+(cleric?"Radiant Cleric":"Mira")+(active?"   /   Active":""):"Begin a new journey",148,y+30,342,13,active?gold:"B8ADD0");
 if(used)Card(504,y+10,168,41,active?"Continue":"Load",mint,()=>{if(active){if(outside||FirstKeep)ResumeStory();else page=Page.Title;}else SelectFile(id,false);});
 Card(687,y+10,176,41,"New game",used?"D49988":gold,()=>{if(used)replaceFile=id;else SelectFile(id,true);});
 if(page!=Page.Files)return;
 }
 Card(330,465,300,44,"Main menu",white,()=>page=Page.Title);
 }
}
