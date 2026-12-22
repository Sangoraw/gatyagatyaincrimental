using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// Smooth union of tapered finger and palm segments. Polygonized just once on load.
public sealed class SoftGlove {
 struct Bone { public V a,d; public float r,dr,k,inv; }
 readonly List<Bone> list=new List<Bone>();
 public void Add(V a,V b,float r,float r2,float blend=.055f){
  list.Add(new Bone{a=a,d=b-a,r=r,dr=r2-r,k=blend,inv=1/Max(.000001f,(b-a).sqrMagnitude)});
 }
 float Field(V v){
  float f=20;
  foreach(var b in list){
   V q=v-b.a; float u=Clamp01(V.Dot(q,b.d)*b.inv);
   float d=(q-b.d*u).magnitude-(b.r+u*b.dr);
   float a=Max(b.k-Abs(d-f),0);
   f=Min(f,d)-a*a/(4*b.k);
  }
  return f;
 }
 static readonly int[,] tetra={{0,1,3,7},{0,3,2,7},{0,2,6,7},{0,6,4,7},{0,4,5,7},{0,5,1,7}};
 readonly V[] points=new V[8],gradients=new V[8];
 readonly float[] values=new float[8];
 readonly int[] inside=new int[4],outside=new int[4];
 readonly List<V> verts=new List<V>(),normals=new List<V>();
 readonly List<int> tris=new List<int>();
 int Crossing(int i,int j){
  float f=values[i]/(values[i]-values[j]);
  verts.Add(V.LerpUnclamped(points[i],points[j],f));normals.Add(V.LerpUnclamped(gradients[i],gradients[j],f).normalized);
  return verts.Count-1;
 }
 void Tri(int a,int b,int c){
  bool front=V.Dot(V.Cross(verts[b]-verts[a],verts[c]-verts[a]),normals[a])>0;
  tris.Add(a);tris.Add(front?b:c);tris.Add(front?c:b);
 }
 void Cell(){
  for(int t=0;t<6;t++){
   int n=0,m=0;
   for(int j=0;j<4;j++){int k=tetra[t,j];if(values[k]<0)inside[n++]=k;else outside[m++]=k;}
   if(n==0||m==0)continue;
   int[] a=n==3?outside:inside,b=n==3?inside:outside;
   int i0=Crossing(a[0],b[0]),i1=Crossing(a[0],b[1]);
   if(n==2){int i2=Crossing(a[1],b[0]),i3=Crossing(a[1],b[1]);Tri(i0,i1,i2);Tri(i2,i1,i3);}
   else Tri(i0,i1,Crossing(a[0],b[2]));
  }
 }
 public Mesh Build(V lo,V hi,float step=.033f){
  int nx=CeilToInt((hi.x-lo.x)/step)+1,ny=CeilToInt((hi.y-lo.y)/step)+1,nz=CeilToInt((hi.z-lo.z)/step)+1;
  float[] grid=new float[nx*ny*nz];
  int slice=nx*ny;
  for(int z=0;z<nz;z++)for(int y=0;y<ny;y++)for(int x=0;x<nx;x++)grid[z*slice+y*nx+x]=Field(lo+new V(x,y,z)*step);
  for(int z=1;z<nz-2;z++)for(int y=1;y<ny-2;y++)for(int x=1;x<nx-2;x++){
   int ix=z*slice+y*nx+x;if(Abs(grid[ix])>step*2.25f)continue;
   int count=0;
   for(int j=0;j<8;j++){
    int u=j&1,v=(j>>1)&1,w=(j>>2)&1,h=ix+u+v*nx+w*slice;
    points[j]=lo+new V(x+u,y+v,z+w)*step;
    gradients[j]=new V(grid[h+1]-grid[h-1],grid[h+nx]-grid[h-nx],grid[h+slice]-grid[h-slice]);
    values[j]=grid[h];if(values[j]<0)count++;
   }
   if(count>0&&count<8)Cell();
  }
  var mesh=new Mesh();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
  mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetTriangles(tris,0);mesh.RecalculateBounds();return mesh;
 }
}
