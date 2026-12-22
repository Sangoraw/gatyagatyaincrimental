using UnityEngine;
// The last touch on the picture: shade where things meet, a glow round lamps and coins, a little weight in the corners.
public class Finish63:MonoBehaviour {
 public static readonly System.Diagnostics.Stopwatch watch=System.Diagnostics.Stopwatch.StartNew();public static string marks="",old="";public static bool probe;
 public static void Mark(string s){if(probe)marks+=s+" "+(watch.Elapsed.TotalMilliseconds%100000).ToString("0.0")+" | ";}
 void OnPreCull(){Mark("cull");}void OnPreRender(){Mark("render");}void OnPostRender(){Mark("drawn");}
 public Material m;public float shade=1.35f,glow=.7f,look=1;Camera c;
 void OnEnable(){c=GetComponent<Camera>();c.depthTextureMode|=DepthTextureMode.Depth;}
 void OnDisable(){if(c)c.depthTextureMode=DepthTextureMode.None;}
 void OnRenderImage(RenderTexture src,RenderTexture dst){
  Mark("finish");
  if(!m){Graphics.Blit(src,dst);return;}
  int w=Mathf.Max(8,src.width/2),h=Mathf.Max(8,src.height/2);float t=Mathf.Tan(c.fieldOfView*.5f*Mathf.Deg2Rad);m.SetVector("_Lens",new Vector4(t*c.aspect,t,1f/src.width,1f/src.height));
  var a=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.RGHalf);var b=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.RGHalf);
  Graphics.Blit(src,a,m,0);m.SetVector("_Way",new Vector2(1f/w,0));Graphics.Blit(a,b,m,1);m.SetVector("_Way",new Vector2(0,1f/h));Graphics.Blit(b,a,m,1);
  var g=RenderTexture.GetTemporary(w/2,h/2,0);var g2=RenderTexture.GetTemporary(w/2,h/2,0);Graphics.Blit(src,g,m,2);
  for(int i=0;i<2;i++){float k=1.4f+2.4f*i;m.SetVector("_Way",new Vector2(k*2/w,0));Graphics.Blit(g,g2,m,3);m.SetVector("_Way",new Vector2(0,k*2/h));Graphics.Blit(g2,g,m,3);}
  m.SetTexture("_Shade",a);m.SetTexture("_Glow",g);m.SetFloat("_Amount",shade);m.SetFloat("_Bloom",glow);m.SetFloat("_Look",look);Graphics.Blit(src,dst,m,4);
  RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);RenderTexture.ReleaseTemporary(g);RenderTexture.ReleaseTemporary(g2);
 }
}
