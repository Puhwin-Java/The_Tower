using UnityEngine;
using UnityEngine.InputSystem;
public partial class CinderDuel {
 // North, east, south, west. Each door has a return route.
 static readonly int[,] passages={
 {1,-1,-1,-1},{4,3,0,2},{-1,1,5,-1},{-1,-1,6,1},
 {-1,-1,1,-1},{2,-1,-1,-1},{3,-1,-1,-1}};
 static readonly int[] mapX={1,1,0,2,1,0,2},mapY={2,1,1,1,0,2,2};
 static readonly string[] chamber={"Pilgrim's Landing","Hall of Seals","Ash Barracks","Moon Crypt","Crown Chamber","Hidden Treasury","Star Well"};
 static readonly string[] roomInk={"D8AD69","BA92FF","FF7741","62D3FE","FFDF80","FFD057","6CFFE3"};
 int rescued,roomBattle,walkDir=1;
 float walkX,walkY,trailX,trailY,walkPhase,roomAge,messageAge;
 bool striding;
 string roomMessage="";
 bool RoomGuard=>GateFight||roomBattle==2||roomBattle==3;
 int Room=>vault.room;
 bool Sealed=>Room==1&&vault.seals!=3;
 bool RoomEnemy=>Room==2&&(vault.seals&1)==0||Room==3&&(vault.seals&2)==0||Room==4&&vault.stairs==0;
 int RoomFoe=>Room==4?vault.expedition:vault.expedition<3?(vault.expedition+Room-1)%3:vault.expedition-(Room==2?3:1);
 void OpenDungeon(){
 FlushTraining();runKind=0;practice=false;roomBattle=0;
 int next=Mathf.Min(cleared,Floors-1);
 if(vault.expedition!=next||vault.stairs!=0){
 vault.expedition=next;vault.room=vault.seals=vault.visited=vault.treasure=vault.stairs=0;}
 EnterRoom(Mathf.Clamp(Room,0,6),-1);
 }
 void EnterRoom(int id,int door){
 alertAge=0;guardX=240;guardY=155;vault.room=id;vault.visited|=1<<id;page=Page.Dungeon;roomAge=messageAge=0;
 walkX=door==1?83:door==3?397:240;
 walkY=door==0?199:door==2?114:door<0?200:158;
 trailX=walkX-35;trailY=walkY-4;walkDir=door==3?-1:1;striding=false;
 floor=vault.expedition;form=guards=0;negativeMix=0;volley=false;driftSpeed=pushSpeed=rise=0;
 StoreHall();
 }
 void ReturnToRoom(){if(GateFight){if(GatePending)ApproachCastle();else OpenDungeon();return;}roomBattle=0;practice=false;EnterRoom(Room,-1);}
 void RoomNotice(string s){roomMessage=s;messageAge=1.55f;Tone(8);}
 void EngageRoom(){
 roomBattle=Room;runKind=0;practice=false;floor=RoomFoe;book=floor/10;ResetFight();page=Page.Battle;
 }
 void DungeonReward(){
 if(RoomGuard){rescued=FirstKeep?(vault.seals==0?1:2):0;vault.seals|=roomBattle==2?1:2;vault.coins+=12;if(FirstKeep&&vault.seals==3)SaveMemory(0);}
 else vault.stairs=1;
 StoreHall();
 }
 void RoomResult(){
 bool won=boss==0;
 if(won&&roomBattle==4){VictoryScreen();return;}
 int d=SlideY;
 FlameFrame(won,129+d,378+d);
 Txt(chamber[Room],100,149+d,760,18,roomInk[Room]);
 Txt(won&&rescued!=0?(vault.seals==3?"Mira rescued":"Kai rescued"):won?"Seal recovered":"Party defeated",100,192+d,760,36,won?gold:coral);
 Txt(won?"+12 gold    /    "+(rescued==2?"Mira available in party selection":vault.seals==3?"The crown gate is open":"One seal remains"):"Your room checkpoint is safe.",105,250+d,750,16,white);
 if(t<.6f)return;
 Card(197,299+d,272,48,won?"Continue exploring":"Retry",gold,()=>{if(won)ReturnToRoom();else ResetFight();});
 Card(490,299+d,272,48,won?"Main menu":"Back to room",white,()=>{if(won){roomBattle=0;page=Page.Title;}else ReturnToRoom();});
 }
 int NearDoor(){
 if(Mathf.Abs(walkX-240)<35){if(walkY<111)return 0;if(walkY>202)return 2;}
 if(Mathf.Abs(walkY-158)<27){if(walkX>408)return 1;if(walkX<72)return 3;}
 return -1;
 }
 bool NearCenter=>Mathf.Abs(walkX-240)<53&&Mathf.Abs(walkY-163)<36;
 void UseRoom(){
 int dir=NearDoor();
 if(dir>=0&&passages[Room,dir]>=0){
 if(dir==0&&Sealed){RoomNotice("Defeat both sentinels to break the seal");return;}
 Tone(6);EnterRoom(passages[Room,dir],dir);return;}
 if(!NearCenter){RoomNotice("Approach a doorway or a glowing object");return;}
 if(RoomEnemy){RoomNotice("Approach the patrol");return;}
 if(Room==5&&(vault.treasure&1)==0){vault.treasure|=1;vault.coins+=35;StoreHall();RoomNotice("Treasury opened    +35 gold");return;}
 if(Room==6&&(vault.treasure&2)==0){vault.treasure|=2;StoreHall();RoomNotice("Starlight    +15 starting KI in this dungeon");return;}
 RoomNotice(RoomObjective());
 }
 string RoomObjective(){
 if(RoomEnemy)return alertAge>0?"Spotted!": "Watch the patrol   /   "+lords[RoomFoe];
 if(Room==0)return "Go north to the Hall of Seals";
 if(Room==1&&FirstKeep)return vault.seals==0?"Search the west or east wing for Kai":"Find Mira in the other wing";
 if(Room==1)return Sealed?"Defeat the west and east sentinels":"Go north to challenge the tower boss";
 if(Room==5&&(vault.treasure&1)==0)return "Approach the treasure and press Enter";
 if(Room==6&&(vault.treasure&2)==0)return "Approach the well and press Enter";
 return Room==2||Room==3?"Return to the hall or explore the south passage":"Return through the north passage";
 }
 bool Blocked(float x,float y){
 return FirstKeep&&RoomEnemy&&Room!=4&&Mathf.Abs(x-323)<22&&y<118;
 }
 void Explore(Keyboard k){
 float dt=Mathf.Min(.05f,Time.deltaTime);roomAge+=dt;messageAge-=dt;
 if(k==null)return;
 if(k.escapeKey.wasPressedThisFrame){page=Page.Title;return;}
 if(RoomEnemy&&Patrol(dt))return;
 float dx=(k[Key.D].isPressed||k[Key.RightArrow].isPressed?1:0)-(k[Key.A].isPressed||k[Key.LeftArrow].isPressed?1:0);
 float dy=(k[Key.S].isPressed||k[Key.DownArrow].isPressed?1:0)-(k[Key.W].isPressed||k[Key.UpArrow].isPressed?1:0);
 float dist=dt*133*(dx*dy!=0?.7071f:1);
 float nx=Mathf.Clamp(walkX+dx*dist,43,437),ny=Mathf.Clamp(walkY+dy*dist,91,221);
 if(!Blocked(nx,walkY))walkX=nx;
 if(!Blocked(walkX,ny))walkY=ny;
 striding=dx!=0||dy!=0;if(dx!=0)walkDir=dx>0?1:-1;
 if(striding)walkPhase+=dt*10;
 trailX=Mathf.Lerp(trailX,Mathf.Clamp(walkX-walkDir*35,32,448),1-Mathf.Exp(-dt*8));
 trailY=Mathf.Lerp(trailY,walkY-4,1-Mathf.Exp(-dt*8));
 if(roomAge<.22f)return;
 int door=NearDoor();
 bool edge=door==0&&walkY<=92&&dy<0||door==2&&walkY>=220&&dy>0||door==1&&walkX>=436&&dx>0||door==3&&walkX<=44&&dx<0;
 if(k.enterKey.wasPressedThisFrame||k[Key.E].wasPressedThisFrame||edge&&passages[Room,door]>=0&&messageAge<=0)UseRoom();
 }
 void DungeonView(){
 if(Event.current.type==EventType.Repaint)RenderRoom();
 var sky=Vista(28+Room);
 if(sky){GUI.color=Color.white;GUI.DrawTexture(new Rect(-18,-42,996,560),sky);}
 else Img(scenes[(vault.expedition+Room)%11],0,0,2);Stripe(0,0,960,540,"0B0A22",.14f);Img(actors,0,0,1);
 Stripe(0,0,960,61,dark,.92f);
 Txt("Floor "+(vault.expedition+1),10,6,166,17,gold);
 Txt("Slot "+saveSlot+"   /   "+vault.coins+" gold",10,32,166,13,white);
 Txt(chamber[Room],178,8,543,25,roomInk[Room]);
 Card(808,11,141,38,"Esc   Exit",white,()=>page=Page.Title);
 for(int i=0;i<7;i++){
 int x=715+mapX[i]*21,y=6+mapY[i]*17;
 Box(x,y,17,13,i==Room?gold:(vault.visited&(1<<i))!=0?"A487CC":"40364B");
 if(i==Room)Box(x+5,y+3,7,7,dark);}
 for(int i=0;i<2;i++)Box(778,15+i*19,12,12,(vault.seals&(1<<i))!=0?roomInk[2+i]:"47374B");
 int door=NearDoor();
 string objective=door>=0&&passages[Room,door]>=0?"Enter    /    "+chamber[passages[Room,door]]+(Sealed&&door==0?"   •   Locked":""):RoomObjective();
 Stripe(0,465,960,75,dark,.94f);
 Txt(messageAge>0?roomMessage:objective,40,469,880,18,gold);
 Txt("WASD or arrows to walk     /     E or Enter to interact     /     Rooms autosave",22,503,916,14,white);
 if(roomAge<.24f)Stripe(0,0,960,540,dark,1-Ease(0,.24f,roomAge));
 }
}
