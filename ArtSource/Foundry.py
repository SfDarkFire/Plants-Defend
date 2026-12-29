"""Surface construction, baked paint and rigid armature export for the Flywheel rig.
All geometry is built in metres. Bone frames are absolute, +Z follows a tool's axis.
Use only from the isolated background authoring process in Flywheel.py.
"""
from pathlib import Path
import bpy, bmesh, sys
from math import *
from mathutils import Vector as V, Matrix, Euler, Quaternion
from mathutils.bvhtree import BVHTree
from functools import lru_cache
from collections import defaultdict

if not bpy.app.background:
    raise RuntimeError("Run as a background job in a clean file")
BASE=Path(__file__).parent
PREVIEW='preview' in sys.argv
X,Y,Z=(V(v) for v in [(1,0,0),(0,1,0),(0,0,1)])
O=V((0,0,0))
def tr(p):return Matrix.Translation(V(p))
def rot(x=0,y=0,z=0):return Euler(tuple(radians(a) for a in (x,y,z))).to_matrix().to_4x4()
def axis(d,guide=X):
    z=V(d).normalized()
    if abs(z.dot(guide))>.995: guide=Y if abs(z.y)<.98 else Z
    y=z.cross(guide).normalized()
    return Matrix((y.cross(z),y,z)).transposed().to_4x4()
def along(a,b,guide=X):return tr(a) @ axis(V(b)-V(a),guide)
def at(m):return m.to_translation()
def clip(u):return min(1,max(0,u))
@lru_cache(None)
def rgb(code):
    return tuple(((int(code[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4))
@lru_cache(None)
def circle(n):
    return [(cos(i*tau/n),sin(i*tau/n)) for i in range(n)]
# Vertex channels: enamel/metal gloss, emission group and projection in bind space.
# A negative gloss selects the rubber coating.
paint=.39
metal=.74
polish=.93
rubber=-.18
lamp=1
reactor=2
beacon=3
glass=4

class Shop:
    def __init__(self,frames):
        self.rest=frames
        self.v=[];self.faces=[];self.info=[];self.weights=defaultdict(list)
        self.use('Root')
    def use(self,bone):
        self.bone=bone
        self.frame=self.rest[bone][1]
    def grid(self,rings,c,g=paint,light=0,local=None,loop=False,wrap=True,cap=True):
        base=len(self.v);n=len(rings[0]);m=len(rings)
        M=self.frame if local is None else self.frame @ local
        for j,row in enumerate(rings):
            for i,v in enumerate(row):
                self.v.append(tuple(M @ V(v)))
                colour=c(i,j) if callable(c) else c
                self.info.append((rgb(colour),g+2 if self.bone=="Cargo" or self.bone.startswith("Tyre") else g,light))
        self.weights[self.bone].extend(range(base,len(self.v)))
        for j in range(m if loop else m-1):
            a=base+n*j;b=base+n*((j+1)%m)
            for i in range(n if wrap else n-1):
                k=(i+1)%n
                self.faces.append((a+i,a+k,b+k,b+i))
        if not loop and cap:
            self.faces.extend([tuple(range(base+n-1,base-1,-1)),tuple(range(base+(m-1)*n,base+n*m))])
    def lathe(self,M,profile,c,n=32,g=paint,light=0,loop=False):
        # Profile entries are (height, radius [, colour]).
        self.grid([[(x*r,y*r,h) for x,y in circle(n)] for h,r,*_ in profile],
            lambda i,j:profile[j][2] if len(profile[j])>2 else c,g,light,M,loop)
    def drum(self,M,h,r,c,n=32,b=.025,g=paint,light=0):
        b=min(b,h*.42,r*.45)
        self.lathe(M,[(0,r-b),(b*.28,r-.28*b),(b,r),(h-b,r),(h-.28*b,r-.28*b),(h,r-b)],c,n,g,light)
    def ring(self,M,h,ri,ro,c,n=48,b=.02,g=metal,light=0):
        b=min(b,h*.38,(ro-ri)*.38)
        self.lathe(M,[(0,ri+b),(0,ro-b),(b,ro),(h-b,ro),(h,ro-b),(h,ri+b),
                      (h-b,ri),(b,ri)],c,n,g,light,True)
    def ball(self,M,r,c,n=16,s=10,g=paint,light=0):
        if not isinstance(M,Matrix): M=tr(M)
        a,b,d=(r,r,r) if isinstance(r,(float,int)) else r
        self.grid([[(a*u*cos(t),b*v*cos(t),d*sin(t)) for u,v in circle(n)]
             for t in [(j+.16)/(s-.68)*pi-pi/2 for j in range(s)]],c,g,light,M)
    def box(self,M,dims,c,r=.06,b=.02,g=paint,light=0,sub=4):
        # Rounded rectangle, independent face bevel and corner fillets.
        w,h,d=(v*.5 for v in dims)
        r=min(r,w*.98,h*.98);b=min(b,d*.8,r*.9)
        rings=[]
        for z,inset in [(-d,b),(-d+.29*b,.29*b),(-d+b,0),(d-b,0),(d-.29*b,.29*b),(d,b)]:
            row=[]
            for j,(sx,sy) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]):
                for i in range(sub+1):
                    a=pi*.5*(j+i/sub)
                    row.append((sx*(w-r)+(r-inset)*cos(a),sy*(h-r)+(r-inset)*sin(a),z))
            rings.append(row)
        self.grid(rings,c,g,light,M)
    def tube(self,pts,r,c,n=10,g=paint,light=0):
        pts=list(map(V,pts));loops=[];guide=X
        for i,p in enumerate(pts):
            M=axis(pts[min(i+1,len(pts)-1)]-pts[max(i-1,0)],guide)
            guide=M.to_3x3()@X
            radius=r[i] if isinstance(r,list) else r
            loops.append([p+M.to_3x3()@V((radius*x,radius*y,0)) for x,y in circle(n)])
        self.grid(loops,c,g,light)
    def bolt(self,M,r=.085,c='E59335',sides=8):
        self.lathe(M,[(0,r*1.14,'552F21'),(.23*r,r*1.14,'603519'),(.26*r,r),(.63*r,r),
                      (.83*r,r*.81)],c,sides,metal)
    def bake(self,scene):
        mesh=bpy.data.meshes.new("Flywheel • coachwork")
        mesh.from_pydata(self.v,[],self.faces);mesh.update()
        bm=bmesh.new();bm.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
        broken=sum(1 for e in bm.edges if not e.is_manifold)
        bad=sum(1 for f in bm.faces if f.calc_area()<1e-10)
        print("Shell QA",len(self.v),"vertices,",sum(len(f)-2 for f in self.faces),
              "triangles,",broken,"open edges,",bad,"degenerate faces",flush=True)
        assert not broken and not bad
        bm.to_mesh(mesh);bm.free();mesh.update()
        obj=bpy.data.objects.new('Coachwork',mesh);scene.collection.objects.link(obj)
        for f in mesh.polygons:f.use_smooth=True
        layer=mesh.color_attributes.new(name="Livery",type='FLOAT_COLOR',domain='POINT')
        uv=mesh.uv_layers.new(name='Surface')
        bind=mesh.uv_layers.new(name='Patina')
        uv=mesh.uv_layers.get('Surface')
        uv.data.foreach_set("uv",[a for l in mesh.loops for a in self.info[l.vertex_index][1:]])
        projected=[(x+.348*y,z-.634*y) for x,y,z in self.v]
        bind.data.foreach_set("uv",[a for l in mesh.loops for a in projected[l.vertex_index]])
        layer=mesh.color_attributes.get('Livery')
        samples=4 if PREVIEW else 16
        sphere=[(sqrt((j+.5)/samples)*cos(j*2.39996),sqrt((j+.5)/samples)*sin(j*2.39996),
                 sqrt(1-(j+.5)/samples)) for j in range(samples)]
        bvh=BVHTree.FromPolygons(self.v,[list(p.vertices) for p in mesh.polygons])
        colors=[]
        for v,(c,glow,em) in zip(mesh.vertices,self.info):
            n=v.normal.normalized();u=n.orthogonal().normalized();w=n.cross(u)
            occ=0
            if not em:
                start=v.co+n*.005
                for a,b,h in sphere:
                    d=bvh.ray_cast(start,u*a+w*b+n*h,.64)[3]
                    if d is not None:occ+=1-d/.64
            colors.extend([*(s*(1-.64*occ/samples) for s in c),1])
        layer.data.foreach_set('color',colors)
        mat=bpy.data.materials.new('Flywheel')
        if not mat.node_tree:mat.use_nodes=True
        nt=mat.node_tree;shader=nt.nodes.get("Principled BSDF")
        color=nt.nodes.new("ShaderNodeVertexColor");color.layer_name="Livery";color.location=(-370,270)
        nt.links.new(color.outputs['Color'],shader.inputs['Base Color'])
        surf=nt.nodes.new('ShaderNodeUVMap');surf.uv_map="Surface";surf.location=(-850,-20)
        split=nt.nodes.new('ShaderNodeSeparateXYZ');split.location=(-620,-20)
        nt.links.new(surf.outputs[0],split.inputs[0])
        nt.links.new(split.outputs[0],shader.inputs['Metallic'])
        nt.links.new(color.outputs[0],shader.inputs['Emission Color'])
        nt.links.new(split.outputs[1],shader.inputs['Emission Strength'])
        mesh.materials.append(mat)
        return obj

def bind(scene,shop,obj):
    data=bpy.data.armatures.new('Flywheel • mechanism')
    arm=bpy.data.objects.new('Rig',data);scene.collection.objects.link(arm)
    bpy.context.view_layer.objects.active=arm
    arm.select_set(True);data.display_type='STICK'
    bpy.ops.object.mode_set(mode='EDIT')
    for key,(parent,M) in shop.rest.items():
        b=data.edit_bones.new(key)
        b.head=at(M);b.tail=b.head+M.to_3x3()@Y*.35
        b.align_roll(M.to_3x3()@Z)
        if parent:b.parent=data.edit_bones[parent]
    bpy.ops.object.mode_set(mode='OBJECT')
    for name,ids in shop.weights.items():
        obj.vertex_groups.new(name=name).add(ids,1,'REPLACE')
    obj.parent=arm
    obj.modifiers.new('Mechanism','ARMATURE').object=arm
    bpy.context.view_layer.update()
    return arm

def keyframes(arm,rest,clips,pose):
    arm.animation_data_create()
    relative={k:(B.inverted()@rest[p][1] if p else B.inverted()) for k,(p,B) in rest.items()}
    for name,frames in clips.items():
        action=bpy.data.actions.new(name=name);action.use_fake_user=True
        arm.animation_data.action=action
        previous={}
        for i in range(frames+1):
            world=pose(name,i/frames)
            for k,(parent,M) in world.items():
                delta=relative[k] @ (world[parent][1].inverted() @ M if parent else M)
                b=arm.pose.bones[k]
                loc,q,s=delta.decompose()
                if k in previous and previous[k].dot(q)<0:q.negate()
                previous[k]=q
                b.location=loc;b.rotation_mode='QUATERNION';b.rotation_quaternion=q;b.scale=s
                for prop in ('location','rotation_quaternion','scale'):
                    b.keyframe_insert(data_path=prop,frame=i+1,group=k)
        print("Action",name,frames,flush=True)
    arm.animation_data.action=bpy.data.actions['Idle']

def output(scene,arm,name):
    scene.frame_start=1;scene.frame_end=121;scene.frame_set(1)
    bpy.context.view_layer.update()
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                space=area.spaces.active
                space.shading.type='SOLID';space.shading.color_type='VERTEX'
                space.overlay.show_overlays=False
                space.region_3d.view_location=(0,0,11.8)
                space.region_3d.view_distance=30.5
                space.region_3d.view_rotation=Euler((radians(87),0,radians(13))).to_quaternion()
                space.region_3d.view_perspective='ORTHO'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/(name+'.blend')),compress=True)
    bpy.ops.export_scene.fbx(filepath=str(BASE.parent/'Assets/Art/Models'/(name+'.fbx')),
        object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',
        apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,use_triangles=True,
        colors_type='SRGB',bake_anim=True,bake_anim_use_nla_strips=False,
        bake_anim_use_all_actions=True,bake_anim_simplify_factor=.18)
