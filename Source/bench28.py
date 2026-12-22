import bpy,math,struct,os
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
mats=[]
for title,col in [('Oak',(.43,.18,.054,1)),('Cast iron',(.025,.112,.089,1)),('Brass',(.58,.34,.13,1)),('New',(.43,.18,.054,1)),('Old',(.3,.14,.05,1))]:
 m=bpy.data.materials.new(title);m.diffuse_color=col;mats.append(m)
def mat(i):
 o=bpy.context.object;o.data.materials.append(mats[i]);o.name=mats[i].name
 return o
def block(m,x,z,y,w,h,d,b=.008,r=0):
 bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,z))
 o=mat(m);o.dimensions=(w,d,h);bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.rotation_euler.x=-r
 mod=o.modifiers.new("Soft edge","BEVEL");mod.width=b;mod.segments=4;mod.harden_normals=True
def pipe(points,r,m=1):
 curve=bpy.data.curves.new("Casting","CURVE");curve.dimensions='3D';curve.resolution_u=9;curve.bevel_depth=r;curve.bevel_resolution=3;curve.use_fill_caps=True
 poly=curve.splines.new('BEZIER');poly.bezier_points.add(len(points)-1)
 for k,(x,z,y) in enumerate(points):
  q=poly.bezier_points[k];q.co=x,y,z;q.handle_left_type=q.handle_right_type='AUTO'
 o=bpy.data.objects.new("Arc",curve);curve.materials.append(mats[m]);bpy.context.collection.objects.link(o)
def cap(x,z,y,r=.013,m=2):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=7,radius=r,location=(x,y,z));mat(m)
for j in range(5):
 y=-.25+j*.12;block(0,0,.46,y,2.39,.055,.112,.011)
 for s in (-1,1):cap(.993*s,.483,y)
for j in range(4):
 z=.633+.133*j;y=.238+.021*j
 block(3 if j==2 else 0,0,z,y,2.39,.122,.055,.011,.156)
 for s in (-1,1):
  cap(s*.993,z,y-.026)
  if j==2:
   block(4,s*.84,z,y,.71,.122,.055,.008,.156)
   for k in range(6):block(4,s*.485,z-.05+.02*k,y+.003*(k-3),.061+.122*abs(math.sin(k*11+s)),.019,.045,.003,.156)
for s in (-1,1):
 x=s*.993
 def arc(points,r=.021):pipe([(x,z,y) for z,y in points],r)
 arc([(.038,-.304),(.21,-.19),(.399,-.252),(.402,.255),(.22,.19),(.038,.32)],.034)
 arc([(.397,.239),(.52,.252),(.729,.285),(1.072,.338)],.032)
 arc([(.377,-.216),(.542,-.25),(.708,-.335),(.771,-.234),(.753,.145),(.85,.309)],.025)
 arc([(.518,-.244),(.555,-.164),(.619,-.182),(.643,-.244),(.61,-.278)],.014)
 for k in (-1,1):
  arc([(.129,.236*k),(.282,.095*k),(.348,.17*k),(.30,.204*k),(.269,.16*k)],.015)
  block(1,x,.034,.312*k,.135,.048,.128,.012)
  for t in (-1,1):cap(x+.046*t,.058,.312*k,.012)
 block(0,x,.792,-.053,.095,.045,.43,.019,.045)
 for y in [-.202,.108]:cap(x,.816,y,.009)
 cap(x,1.076,.338,.038,1)
pipe([(-1,.302,.09),(1,.302,.09)],.024)
base=os.path.dirname(__file__)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(base,"OakBench.blend"))
graph=bpy.context.evaluated_depsgraph_get()
groups=[[] for m in mats]
for ob in bpy.context.scene.objects:
 obj=ob.evaluated_get(graph);me=obj.to_mesh();me.calc_loop_triangles();mx=obj.matrix_world
 group=groups[mats.index(ob.data.materials[0])]
 for tri in me.loop_triangles:
  for idx in reversed(tri.loops):
   a=mx@me.vertices[me.loops[idx].vertex_index].co
   b=mx.to_3x3()@me.corner_normals[idx].vector
   group.append(struct.pack('<6f',a.x,a.z,a.y,b.x,b.z,b.y))
 obj.to_mesh_clear()
with open(os.path.join(base,"Studio/Assets/Resources/OakBench.bytes"),'wb') as f:
 for g in groups:f.write(struct.pack('<I',len(g)));f.write(b''.join(g))
print('BENCH',list(map(len,groups)))
