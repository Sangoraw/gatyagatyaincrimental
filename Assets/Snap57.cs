using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class PeelStudio {
 // Pull against a planted bowl. After the last catch, clear the rim before turning over.
 void Single57(float t,float pull,float lift,float tilt,float jitter,float clamp,float twist,float pulse,float impact){
  float u=Clamp01(t/Lerp(.113f,.092f,throwPower));
  float rise=u*(2-u);
  float cast=Smooth((t-.052f)/.242f);
  float land=Smooth((t-.138f)/.247f);
  float hit=Max(0,t-.385f);
  float rebound=Abs(Sin(33*hit))*Exp(-hit*11);
  float ring=Sin(hit*34)*Exp(-hit*9);
  float rock=Sin(32*t)*Exp(-t*9);
  float load=Smooth(pull);
  stage.localPosition=P(.7f*pulse+.025f*impact,.108f+.04f*impact,
     -.08f*load+.40f*rise+.14f*cast);
  float give=.042f*pull+.024f*clamp;
  float up=lift+ .947f*rise+.11f*Sin(PI*u)-1.34f*land+.17f*rebound;
  lid.localPosition=P(.009f*jitter+.27f*rise+1.19f*cast+.08f*ring,
      up,.16f*cast-.12f*Sin(PI*u));
  lid.localRotation=Q.Euler(12*rise+32*cast+7*ring,-18*twist+14*cast,
      tilt-8*rise-54*cast-47*land+12*ring);
  baseShell.localPosition=P(-.12f*rise-1.05f*cast-.06f*rock,
      -give-.795f*rise+.42f*cast-.07f*rock,.11f*cast);
  baseShell.localRotation=Q.Euler(-24*rise-6*cast,5*twist,3*pull+11*cast+8*rock);
  // Only compensate for the part that would leave the top of the camera.
  if(t>0&&t<.31f){
   float half=cam.fieldOfView*.5f*Deg2Rad;
   var view=cam.transform;
   var p=view.InverseTransformPoint(lid.position);
   float depth=(p.y*Cos(half)+1.045f)/Sin(half)-p.z;
   stage.position+=view.forward*(Max(0,depth)*(1-Smooth((t-.205f)/.105f)));
  }
 }
 void Prize57(float t){
  float u=Clamp01((t-.092f)/.355f);
  float emerge=1-Pow(1-u,2.5f);
  float arc=Sin(u*PI);
  float settle=Sin(PI*Clamp01((t-.448f)/.13f));
  cat.localPosition=P(-.23f*(1-emerge),-.56f+.90f*emerge+.34f*arc+.047f*settle,
       -.08f-.70f*emerge);
  cat.localScale=V.one*Lerp(.24f,prize==4?1.24f:1.13f,emerge);
  cat.localRotation=Q.Euler(-29*(1-emerge),prize==4?-76+86*emerge+13*arc:25*(1-emerge),-12*arc);
 }
}