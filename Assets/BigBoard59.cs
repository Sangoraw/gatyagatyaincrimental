using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 Transform big59,bed59;
 MeshRenderer[] card59=new MeshRenderer[25];
 Material[] lit59=new Material[5];
 Material dark59,star59;
 void FloorBoard59(Transform bed){
  bed59=bed;
  big59=Group(world,"福の輪 大型盤",P(-6.58f,0,.52f));
  big59.localEulerAngles=P(0,-13,0);
  var p=big59;var red=Paint("A6231B",.53f,12);var cream=Paint("FFE5A4",.56f,12);
  dark59=Paint("372323");star59=Paint("FFF0AD",.8f,9);
  Round(p,coal,0,.12f,0,3.66f,.24f,.91f,.07f);
  Round(p,red,0,1.9f,0,3.52f,3.56f,.61f,.13f);
  Round(p,brass,0,1.91f,-.305f,3.43f,3.46f,.08f,.09f);
  Round(p,cream,0,1.91f,-.349f,3.34f,3.37f,.066f,.08f);
  Round(p,navy,0,.447f,-.39f,3.19f,.39f,.048f,.053f);
  Word(p,"★　八 花　福 の 輪　★",P(-.21f,3.365f,-.40f),.241f,"A11C0B");
  Word(p,"ス マ ー ト ボ ー ル    ・    ビ ン ゴ",P(-.24f,.45f,-.432f),.123f,"FFECAA");
  Round(p,red,1.313f,3.305f,-.42f,.52f,.52f,.08f,.05f);
  for(int i=0;i<5;i++)lit59[i]=Paint(dyes[i],.8f,9);
  for(int k=0;k<25;k++)card59[k]=Ball(p,dark59,1.313f+.094f*(k%5-2),3.305f+.094f*(2-k/5),-.482f,.041f).GetComponent<MeshRenderer>();
  for(int s=-1;s<=1;s+=2)for(int j=0;j<10;j++)
    Ball(p,j%2==0?star59:brass,s*1.627f,.48f+j*.32f,-.401f,.039f);
  for(int j=0;j<trail59.Length;j++){
   trail59[j]=Ball(bed,Paint(j<2?"FFF2A8":"FFAF3B",.88f,9),0,0,0,.024f-j*.004f);
   trail59[j].gameObject.SetActive(false);
  }
  bed59.SetParent(big59,false);
  bed59.localRotation=Q.identity;bed59.localScale=P(1.81f,1.56f,1.14f);
  bed59.localPosition=P(0,-.109f,.194f);
  falling.localScale=P(1.14f,1.32f,1.2f);CardLights59();
 }
 readonly Transform[] trail59=new Transform[5];
 V previous59;bool tracked59;
 void Follow59(){
  bool live=falling.gameObject.activeSelf&&big59.gameObject.activeSelf;
  V now=falling.localPosition;
  bool reset=!tracked59||(now-previous59).sqrMagnitude>.08f;
  V last=now;
  for(int i=0;i<trail59.Length;i++){
   Transform dot=trail59[i];
   dot.gameObject.SetActive(live);
   if(!live)continue;
   V old=dot.localPosition;
   dot.localPosition=reset?now:V.Lerp(old,last,.72f);
   last=old;
  }
  previous59=now;tracked59=live;
 }
 void CardLights59(){
  if(!big59||!big59.gameObject.activeSelf)return;
  for(int i=0;i<25;i++){
   Material m=i==12||((shine47>>i&1)!=0&&(spinning||Carnival||winTime>0))?star59:
    (d.marked>>i&1)!=0?lit59[(i%5+i/5*2)%5]:dark59;
   if(card59[i].sharedMaterial!=m)card59[i].sharedMaterial=m;
  }
 }
 bool BoardBlock59(V p){
  if(!big59||trial)return false;
  V local=big59.InverseTransformPoint(p);
  return Abs(local.x)<2.06f&&local.z>-.99f&&local.z<.74f;
 }
}