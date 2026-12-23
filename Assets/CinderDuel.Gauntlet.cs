using UnityEngine;
public partial class CinderDuel {
 const int Floors=100;
 readonly string[] stages={"Ruin Gate","Chapel Graves","Ash Market","Gallows Walk","Pesthouse","Briar Road","Siege Yard","Gibbet Hill","Red Causeway","Banner Court","Crow Steps","Moss Rampart","Silent Parish","Silver Bridge","Oath Hall","Rotwood","Hanging Ruins","Moonlit Well","Veil Crossing","Choir of Dust","Charred Steps","Kiln Gallery","Brazen Foundry","Obsidian Span","Flame Citadel","Blue Hollow","Shatter Vault","Snowbound Steps","White Bastion","Frost Cathedral","Titan Crossing","Hushed Choir","Sky Tribunal","Wandering Keep","Crimson Throne","Hall of Tears","Hollow Spire","Starless Maw","Northern Lights","Sanctum of Gold","March of Stone","Broken Covenant","Drowned Heaven","Celestial Breach","Abyssal Crown","Dying Halo","Blood Horizon","Shattered Zenith","End of Stars","Throne Beyond",
 "Glass Tides","Drowned Abbey","Ivory Jetty","Coral Rift","The Maelstrom","Red Ice","Frozen Orchard","Aurora Hall","Glacial Crown","Sea of Mirrors","Molten Stair","Cinder Forge","Burning Library","Crater Wall","Sunless Kiln","Sky Furnace","Riven Spire","Storm Divide","Ashen Orbit","Crown of Embers","Ghost Meridian","Dark Matter","Spiral Choir","Lunar Gate","Singularity","Last Horizon","Broken Cosmos","Heavenfall","The Last Star","Throne of Eternity",
 "Noonless Sea","Bone Compass","Sunken Clock","Stair of Salt","Moonless Well","Star Ossuary","Mirror Choir","Vault of Names","Lost Meridian","Inverted City","Echo Garden","Throne of Dust","Still Orbit","Prism of Ash","False Dawn","The Ninth Seal","Unwritten Sky","Last Cathedral","The Great Silence","Origin of Night"};
 readonly string[] lords={"Ragged Cutthroat","Bone Sentinel","Torch Pilgrim","Dusk Archer","Plague Doctor","Gutter Wolf","Gate Ram","Hollow Axeman","Flint Rider","Iron Castellan","Night Scavenger","Tusk Reaver","Bell Witch","Rune Sentry","Crypt Marshal","Thorn Giant","Gloom Weaver","Feral Husk","Wraith Rider","Grave Oracle","Magma Hound","Cinder Guard","Ash Minotaur","Blight Drake","Pyre Dragon","Frost Channeler","Glacier Golem","Rime Duelist","Moon Gargoyle","Winter Wyrm","Runic Colossus","Void Harvester","Thunder Judge","Black Fortress","Ember Monarch","Sunken Paladin","Dread Summoner","Rift Behemoth","Storm Matron","Dawn Seraph","War Cathedral","Abyss Knight","Elder Hydra","Star Eater","Hell Sovereign","Twilight Angel","Eclipse Dragon","Astral Tyrant","The Unmade","First Light",
 "Glass Corsair","Tide Apostle","Pearl Warden","Reef Titan","Leviathan","Scarlet Rime","Pale Huntress","Winter Regent","Sleet Reaper","Mirror Seraph","Scorch Rider","Iron Prophet","Ash Librarian","Lava Knight","Furnace King","Solar Harpy","Gale Executioner","Thunder Drake","Orbital Judge","Vulcan Eternal","Spectral Regent","Void Bishop","Choir Devourer","Moonbreaker","Black Sun","Horizon Fiend","Chaos Archon","Crownless God","Star Grave","Aion the Infinite",
 "The Cartographer","Watcher of Tides","Nacre Oracle","Pale Navigator","Thal the Hollow","Astral Widow","Mirror Saint","Keeper of Names","The Lost Hour","Iris Unbound","Echo Tyrant","Dust Incarnate","Orbit Eater","Prism Warden","Sunless King","Vesper Ascendant","Scribe of Ruin","Seraph of Null","The Silent Eye","Nyx Beyond Time"};
 readonly string[] signature={"Hookstep","Rib Rattle","Lantern Toss","Black Fletching","Fever Cloud","Raking Leap","Iron Volley","Widow Cleave","Cinder Charge","Castle Breaker","Carrion Dive","Bristle Rush","Funeral Peal","Sigil Lock","Dead March","Root Prison","Silk Spiral","Pack Hunt","Ghost Cavalry","Soul Eclipse","Furnace Bite","Coal Hammer","Anvil Drop","Scalding Wind","Dragon Breath","Ice Veins","Fault Line","Crystal Flash","Marble Dive","Absolute Zero","Mountain Fall","Soul Scythe","Arc Verdict","Rampart Roar","Royal Immolation","Tidal Blade","Shade Pact","Crushing Orbit","Sky Rend","Radiant Sentence","Siege Hymn","Violet Edge","Threefold Ruin","Gravity Maw","Infernal Edict","Judgment Wing","Midnight Flare","Heavenfall","World Silence","Final Creation",
 "Glass Torrent","Sunken Prayer","Ivory Spear","Coral Crush","Abyssal Tide","Red Freeze","Ice Blossom","Prism Barrage","Northern Scythe","Mirror Fall","Blazing Charge","Smiths Curse","Cinder Script","Erupting Edge","Forge Collapse","Helios Dive","Sky Guillotine","Voltage Claw","Ruin Spiral","Ashen Eclipse","Ghost March","Mass Inversion","Silent Hymn","Lunar Split","Event Horizon","Time Rend","Void Spiral","Judgment Day","Nova Requiem","Endless Night",
 "Fold Space","Void Tide","Pearl Storm","Ghost Compass","Drown the Moon","Star Thread","Mirror Edge","Erase","Hourglass","Horizon Split","Echo Fang","Ash Domain","Orbit Crush","Light Divide","Dead Sun","Seal Break","Rewrite","Null Choir","Silent Rain","First Darkness"};
 readonly int[] halls={1,2,1,2,2,2,1,3,3,1,2,1,2,5,9,2,2,5,5,9,3,3,3,3,3,4,4,7,6,9,6,8,5,7,3,4,8,9,5,8,1,6,4,5,3,9,3,8,9,5,
 4,2,5,7,4,3,7,5,4,9,3,1,2,3,9,5,6,7,8,3,2,9,6,5,8,7,6,9,8,5,
 5,7,9,6,8,2,4,1,7,9,6,3,5,4,8,9,2,6,8,5},schools={0,3,2,0,1,6,7,3,0,5,4,8,9,7,5,6,1,8,4,1,2,7,3,0,2,3,7,9,4,3,6,1,9,7,5,0,1,4,9,10,7,5,8,4,2,1,5,10,4,10,
 0,1,7,8,6,3,4,9,1,10,0,7,2,3,5,4,6,9,8,2,1,5,6,7,4,8,2,9,5,10,
 4,0,8,6,10,9,3,2,1,7,4,6,9,8,2,0,1,7,3,10};
 readonly int[][] cuts={new[]{3,0},new[]{3,1},new[]{1,114,6,154,48},new[]{2,110,29,147,67},new[]{3,2},new[]{2,49,163,94,199},new[]{1,663,109,726,162},new[]{3,3},new[]{2,432,1,490,68},new[]{3,4},new[]{2,94,165,137,199},new[]{2,139,160,185,199},new[]{1,245,53,298,104},new[]{2,292,25,326,67},new[]{3,5},new[]{2,202,273,282,338},new[]{1,489,280,583,344},new[]{1,548,165,609,216},new[]{2,517,69,580,132},new[]{2,367,203,422,267},new[]{2,431,143,502,199},new[]{1,769,165,818,215},new[]{2,575,136,651,199},new[]{2,503,138,572,199},new[]{3,6},new[]{2,422,87,461,133},new[]{2,144,286,202,337},new[]{1,616,218,670,274},new[]{1,584,278,676,345},new[]{2,214,351,339,432},new[]{2,352,142,431,198},new[]{2,582,71,651,133},new[]{2,486,201,556,266},new[]{2,354,270,463,338},new[]{3,7},new[]{1,429,343,508,422},new[]{2,655,74,752,134},new[]{2,550,272,642,338},new[]{2,555,204,653,266},new[]{3,8},new[]{2,461,272,547,337},new[]{1,758,346,837,421},new[]{2,379,345,496,433},new[]{2,496,341,582,433},new[]{2,738,265,899,339},new[]{1,342,430,461,562},new[]{2,728,136,892,200},new[]{1,553,426,728,564},new[]{1,727,426,900,566},new[]{2,694,339,898,433},
 new[]{2,432,1,490,68},new[]{1,429,343,508,422},new[]{2,292,25,326,67},new[]{2,422,87,461,133},new[]{2,379,345,496,433},new[]{1,616,218,670,274},new[]{1,245,53,298,104},new[]{2,367,203,422,267},new[]{2,582,71,651,133},new[]{3,8},new[]{2,517,69,580,132},new[]{1,769,165,818,215},new[]{2,655,74,752,134},new[]{1,758,346,837,421},new[]{3,7},new[]{1,584,278,676,345},new[]{2,354,270,463,338},new[]{2,728,136,892,200},new[]{2,486,201,556,266},new[]{3,6},new[]{2,550,272,642,338},new[]{1,489,280,583,344},new[]{2,461,272,547,337},new[]{2,352,142,431,198},new[]{2,496,341,582,433},new[]{2,738,265,899,339},new[]{1,727,426,900,566},new[]{1,342,430,461,562},new[]{1,553,426,728,564},new[]{2,694,339,898,433},
 new[]{2,352,142,431,198},new[]{1,429,343,508,422},new[]{2,555,204,653,266},new[]{2,214,351,339,432},new[]{2,738,265,899,339},new[]{2,379,345,496,433},new[]{3,8},new[]{1,342,430,461,562},new[]{2,354,270,463,338},new[]{2,694,339,898,433},new[]{2,496,341,582,433},new[]{3,7},new[]{1,553,426,728,564},new[]{2,550,272,642,338},new[]{3,6},new[]{2,728,136,892,200},new[]{3,5},new[]{3,8},new[]{1,727,426,900,566},new[]{2,694,339,898,433}};
 readonly string[] tint={"5AF0D4","99DAFF","FF7245","5AF0D4","C686FF","80F5AB","FFA837","99DAFF","5AF0D4","FF4766","CC98FF","FF89C4","72DCFF","FFA837","FF4766","80F5AB","C686FF","FF89C4","CC98FF","C686FF","FF7245","FFA837","99DAFF","5AF0D4","FF7245","99DAFF","FFA837","72DCFF","CC98FF","99DAFF","80F5AB","C686FF","72DCFF","FFA837","FF4766","5AF0D4","C686FF","CC98FF","72DCFF","FFE59C","FFA837","FF4766","FF89C4","CC98FF","FF7245","C686FF","FF4766","FFE59C","CC98FF","FFE59C",
 "78F8E9","B8ADFF","FFE6A4","FF83AE","36FAFF","FF385E","C1FFA3","96D3FF","CA91FF","FFF2BB","FF9437","FFCE88","FF6250","FF3541","FFB329","FFE98C","83F7FF","A770FF","F28DFF","FF682A","A1E1FF","9F83FE","FF85CD","A6AAFF","FF5A84","52D7FF","AB73F9","FFDB49","FF7563","FFD884",
 "85AFFF","AFFFFF","D4AEFF","FFDBAD","7686FF","FFB6F4","A6F8FF","FFB498","99C7FF","BF94FF","FF88DF","FFBD8F","89BBFF","DDADFF","FFB645","FF85DE","77F8FF","BF9FFF","FFD8C2","FFD587"};
 readonly int[] vitality={240,265,291,319,436,380,413,447,483,651,560,601,643,687,916,780,829,879,931,1231,1040,1097,1155,1215,1596,1340,1405,1471,1539,2011,1680,1753,1827,1903,2476,2060,2141,2223,2307,2991,2480,2569,2659,2751,3556,2940,3037,3135,3235,4171,
 4700,4825,4950,5075,5980,5325,5450,5575,5700,6699,5950,6075,6200,6325,7417,6575,6700,6825,6950,8136,7200,7325,7450,7575,8855,7825,7950,8075,8200,12500,
 9400,9670,9940,10210,12880,10750,11020,11290,11560,14230,12100,12370,12640,12910,15580,13450,13720,13990,14260,22730};
 int book,guards,form;
 int Rank=>floor/5;
 int School=>schools[Active];
 int Active=>GateFight?GateKnight:guards>0?GuardId(guards):floor;
 int GuardId(int n)=>Mathf.Max(0,floor-(n==1?1:3));
 int GuardCount=>RoomGuard?0:runKind==3||runKind==2?0:floor>=50?(floor%5==4?2:floor%3==0?1:0):floor==49?2:floor%5==3?2:floor%5==2||floor%10==9?1:0;
 int Forms=>RoomGuard?1:runKind==3?1:floor==99||floor==79?4:floor>=50?(floor%5==4?3:2):floor==49?3:floor%5==4?2:1;
 int MaxLife=>ScaledLife(BaseLife);
 int BaseLife=>GateFight?82:RoomGuard?Mathf.Max(50,vitality[floor]/3):guards>0?Mathf.RoundToInt(vitality[floor]*.22f):form==0?vitality[floor]:Mathf.RoundToInt(vitality[floor]*(form==1?.61f:.77f));
 string StageStatus=>guards>0?"GUARDS  "+guards:Forms>1?"PHASE   "+(form+1)+" / "+Forms:Frenzy?"ENRAGED":"TURN   "+round;
 float changeTime;
 string changeText;
 void PrepareEncounter(){
 guards=GuardCount;form=0;changeTime=0;boss=MaxLife;DressBoss();
 }
 bool NextOpponent(){
 if(guards>0)guards--;
 else if(form+1<Forms)form++;
 else return false;
 ResetShell();boss=MaxLife;burn=0;changeTime=1.1f;changeText=form>0?"PHASE "+(form+1)+"   /   "+lords[floor]:lords[Active]+" enters";
 freeze=Mathf.Max(freeze,.14f);DressBoss();Tone(12);return true;
 }
 // Keep the attack sequence fixed until the next enemy turn, even if a parry removes a guard.
 int caster,swings;
 int Assault=>phase==Phase.Warn?caster:Active;
 int Striker=>volley&&guards>0?floor:phase==Phase.Warn&&caster==Active?caster:Active;
 int Style=>(schools[Striker]+form*3+(Reality==7?round:0))%11;
 readonly string[] modifiers={"Surge","Siphon","Ignite","Shatter","Gravity","Eclipse","Bramble","Rupture","Mirage","Overload","Judgment"};
 // The crest telegraphs the incoming trajectory. Each rank adds a different break on contact.
 void Heraldry(float p,float x,float y,float u,float v){
 float q=Ease(.07f,.98f,p);
 float sx=u-12,sy=v-35;
 int id=Striker,points=3+id%6;
 string hue=tint[id];
 float r=Mathf.Sin(Mathf.PI*q)*(13+id%4*3);
 for(int j=0;j<points;j++){
 float a=j*6.283185f/points+q*(id%2==0?4:-4),b=a+6.283185f*(1+id%2)/points;
 L(sx+r*Mathf.Cos(a),sy+r*Mathf.Sin(a),sx+r*Mathf.Cos(b),sy+r*Mathf.Sin(b),0,hue);}
 for(int n=0;n<=id/10;n++){
 float f=Ease(.29f+n*.067f,1,p);
 float dx=Mathf.Lerp(sx,x+10,f),dy=Mathf.Lerp(sy,y-22,f);
 float arc=Mathf.Sin(f*Mathf.PI)*(19+id%7*6);
 switch(id/10){
 case 0:dy-=arc;break;
 case 1:dy+=arc*Mathf.Cos(f*6.28f+n*3);break;
 case 2:dx+=arc*Mathf.Sin(n*2.09f);dy-=arc*(1+n*.22f);break;
 case 3:dy+=arc*Mathf.Sin(f*10+n*1.57f);dx+=arc*Mathf.Cos(f*8+n);break;
 default:dx+=arc*Mathf.Cos(n*1.26f+f*6);dy+=arc*Mathf.Sin(n*1.26f+f*6);break;}
 O(dx,dy,4,4,hue);O(dx,dy,2,2,white);}
 }
 void Telegraph(){
 if(changeTime>0&&phase!=Phase.End){float y=209-13*(1-changeTime);Stripe(298,y,364,34,dark,.88f);Txt(changeText,298,y+2,364,18,tint[Active]);}
 }
 void TowerPages(){
 Txt("TOWER   /   "+(book*10+1)+" – "+(book*10+10),150,44,660,24,gold);
 for(int j=0;j<10;j++){
 int n=book*10+j,x=j<5?64:487,y=89+j%5*58;
 bool open=n<=cleared;string col=open?tint[n]:"94869F";
 if(Button(new Rect(x,y,407,52),"",col)&&open){StartFloor(n);return;}
 Txt((n+1).ToString("00")+"   "+lords[n],x+4,y+1,266,16,col);
 Txt(stages[n],x+4,y+24,266,13,open?white:col);
 Txt(n<cleared?"Cleared":open?"Fight":"Locked",x+270,y+11,125,16,col);}
 for(int i=0;i<Floors/10;i++){int id=i;Card(64+i*84,384,80,38,(i*10+1)+" – "+(i*10+10),book==i?gold:white,()=>book=id);}
 Card(78,441,212,44,"Main menu",white,()=>page=Page.Title);
 Txt(cleared+" / "+Floors+" cleared",298,451,357,16,gold);
 Card(666,441,212,44,"Equip skills",gold,()=>OpenSkills(Page.Tower));
 }
}
