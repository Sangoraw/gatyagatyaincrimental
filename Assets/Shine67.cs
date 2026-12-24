using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
// Every floor is the same shop, a little less worn on the way down. When its lights come back it is as it was while the shop was open:
// walls, floor and lamps whole again, the things of those days in place (Then67.cs); plain on the 8th floor, splendid on the 1st.
public partial class PeelStudio {
 static float Deep67(int f)=>(7-f)/7f;                                  // 0 on the 8th floor, 1 on the ground floor
 static float Worn67(int f)=>Lerp(1,.20f,Pow(Deep67(f),.85f));          // the dirt a floor still has when the player arrives
 static float Shine67(int f)=>Lerp(.18f,.88f,Pow(Deep67(f),1.1f));          // how it gleams when it is back
 static float Left67(float f)=>0;                                       // nothing of the closed years stays
 const float Wipe67=.42f;                                               // how much of the dirt goes with the capsules, before the great moment
 float Early67=>.30f*Progress63*Shine67(d.floor);
 float Wear67(){
  if(opening!=0)return Worn67(d.floor)*(1-Wipe67);
  float worn=Smooth(1+d.bottom-deckY/4);return worn*Worn67(d.bottom)*(d.floor==d.bottom?1-Wipe67*Progress63:1)+(1-worn)*Left67(deckY/4);
 }
 // x: the shine a ring of light brings, y: what is there now
 void Shine67Set(){
  if(!trial||tour||d.rooftop){Shader.SetGlobalVector("_Shine67",Vector4.zero);return;}
  float now,full,left=opening!=0?Left67(d.floor)/Max(.01f,Wear67()):0;
  if(opening!=0){full=Shine67(d.floor);now=.30f*full;}
  else if(riding){float at=deckY/4;int low=Clamp(FloorToInt(at),0,7),high=Min(7,low+1);float A(int f)=>f>d.bottom?Shine67(f):0;now=full=Lerp(A(low),A(high),at-low);}
  else{now=full=d.floor>d.bottom||d.finish?Shine67(d.floor):Early67;if(Isles70(d.floor))full=Max(.42f,Shine67(d.floor));}
  if(recall68>=0){now*=.62f;full*=.62f;}
  Shader.SetGlobalVector("_Shine67",new Vector4(full,now,left,0));
  Show67();
 }
}
