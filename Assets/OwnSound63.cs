using UnityEngine;
using System.IO;
// A folder "音" beside the game: a WAV there with the same name as a sound of the trial plays instead of it.
public static class OwnSound63 {
 public static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"..","音"));
 public static AudioClip Load(string name){
  string path=Path.Combine(Folder,name+".wav");
  try{
   if(!File.Exists(path)||new FileInfo(path).Length>60000000)return null;
   var b=File.ReadAllBytes(path);var c=Read(b,name);if(c==null)Debug.LogWarning("音 "+name+".wav は読めない形式です（16・24・32ビットのWAVにしてください）");return c;
  }catch(System.Exception e){Debug.LogWarning("音 "+name+".wav を読めません: "+e.Message);return null;}
 }
 public static AudioClip Read(byte[] b,string name){
  if(b.Length<44||b[0]!='R'||b[1]!='I'||b[8]!='W'||b[9]!='A')return null;
  int at=12,form=0,ch=0,hz=0,bits=0;
  while(at+8<=b.Length){
   string id=System.Text.Encoding.ASCII.GetString(b,at,4);int n=System.BitConverter.ToInt32(b,at+4);at+=8;if(n<0||n>b.Length-at)n=b.Length-at;
   if(id=="fmt "&&n>=16){form=System.BitConverter.ToUInt16(b,at);ch=System.BitConverter.ToUInt16(b,at+2);hz=System.BitConverter.ToInt32(b,at+4);bits=System.BitConverter.ToUInt16(b,at+14);if(form==0xFFFE&&n>=26)form=System.BitConverter.ToUInt16(b,at+24);}
   if(id=="data"){
    if(ch<1||ch>2||hz<8000||hz>192000||!(form==1&&(bits==16||bits==24||bits==32)||form==3&&bits==32))return null;
    int size=bits/8,all=n/size/ch*ch;if(all<ch)return null;var s=new float[all];
    for(int i=0;i<all;i++){int p=at+i*size;s[i]=form==3?Mathf.Clamp(System.BitConverter.ToSingle(b,p),-1,1):bits==16?System.BitConverter.ToInt16(b,p)/32768f:bits==24?((b[p]<<8|b[p+1]<<16|b[p+2]<<24)>>8)/8388608f:System.BitConverter.ToInt32(b,p)/2147483648f;if(float.IsNaN(s[i]))s[i]=0;}
    var c=AudioClip.Create(name,all/ch,ch,hz,false);c.SetData(s,0);return c;
   }
   at+=n+(n&1);
  }
  return null;
 }
}
