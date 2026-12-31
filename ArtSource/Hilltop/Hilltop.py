"""Run in background Blender from the project root. Local +X is right, -Y towards the visitor."""
from pathlib import Path
import sys
import random

HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE.parent))
import Neighborhood as garden
from Characters import clamp, Sculpt, bpy, bmesh, V, Euler, tint, rgb, sin, cos, radians, pi, tau
from Neighborhood import block

bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
mat=bpy.data.materials.new('Hilltop')
if not mat.node_tree: mat.use_nodes=True
nodes=mat.node_tree.nodes
paint=nodes.new("ShaderNodeVertexColor")
paint.layer_name="Daybreak"
mat.node_tree.links.new(paint.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
font=bpy.data.fonts.load('C:/Windows/Fonts/georgiab.ttf')
rand=random.Random(236)
gold='E4A044'
shine='FFDB79'
brass='955026'
shade='46312F'
ink='182334'
spruce='12473C'
moss='83AD36'
iron='28243B'
objects=[]

def start():
    global s
    s=garden.s=Sculpt()

def finish(name,soft=False):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(s.v,[],s.faces)
    mesh.update()
    bm=bmesh.new()
    bm.from_mesh(mesh)
    if name!='Hillside': # Open ground has explicit upward winding
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    attr=mesh.color_attributes.new(name='Daybreak',type='FLOAT_COLOR',domain='POINT')
    for poly in mesh.polygons: poly.use_smooth=soft
    for v in mesh.vertices:
        attr.data[v.index].color=(*tint(s.c[v.index],.89+.098*v.normal.z+rand.uniform(-.021,.021)),1.)
    mesh.materials.append(mat)
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    objects.append(obj)

def move(first,x,y,z,rx=0,ry=0,rz=0):
    q=Euler(tuple(map(radians,(rx,ry,rz)))).to_matrix()
    for i in range(first,len(s.v)): s.v[i]=tuple(q@V(s.v[i])+V((x,y,z)))

def cord(pts,r,c,axis=(0,-1,0),n=8):
    s.sweep([(*p,r,r) for p in pts],c,n,axis)

def loop(x,y,z,a,b,r,c,phase=0,count=36):
    cord([(x+a*sin(tau*i/count+phase),y,z+b*cos(tau*i/count+phase)) for i in range(count+1)],r,c)

def slab(shape,x,y,z,rows):
    # Successive bands describe the cross-section, including the recessed faces.
    s.loft([[(x+u*sx,y+dy,z+v*sz) for u,v in shape] for dy,sx,sz,c in rows],
           lambda i,j:rows[j][3])

def panel(x,y,z,w,h,ch):
    a=w*.5;b=h*.5
    pts=[(-a+ch,-b),(a-ch,-b),(a,-b+ch),(a,b-ch),(a-ch,b),(-a+ch,b),(-a,b-ch),(-a,-b+ch)]
    m=min(h/.55,1)
    slab(pts,x,y,z,[(d*m,1-off*m/a,1-off*m/b,c) for d,off,c in
        [(.026,0,'554243'),(-.014,.016,'584340'),(-.041,.039,'F4D098'),(-.053,.052,shine),
         (-.053,.069,gold),(-.034,.089,brass),(-.022,.098,'775344'),(-.023,.113,'EACCA3')]])

def letters(text,w,x,y,z):
    data=bpy.data.curves.new('Type','FONT')
    data.body=text
    data.font=font
    data.resolution_u=5
    data.align_x=data.align_y='CENTER'
    data.extrude=.01
    obj=bpy.data.objects.new('Type',data)
    scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    mesh=obj.to_mesh()
    lo=[min(v.co[k] for v in mesh.vertices) for k in (0,1)]
    hi=[max(v.co[k] for v in mesh.vertices) for k in (0,1)]
    scale=w/(hi[0]-lo[0])
    for offset,dy,c in [(-.022,.003,'FFE7BA'),(0,0,'101C2B')]:
        start=len(s.v)
        for v in mesh.vertices:
            u,t,d=v.co
            s.v.append((x+scale*(u-(lo[0]+hi[0])*.5),y+dy-d*scale*.48,z+scale*(t-(lo[1]+hi[1])*.5+offset)))
            s.c.append(rgb(c))
        s.faces.extend(tuple(start+i for i in f.vertices) for f in mesh.polygons)
    obj.to_mesh_clear()
    bpy.data.objects.remove(obj,do_unlink=True)
    bpy.data.curves.remove(data)

def leaf(x,y,z,dx,dz,w,c,d):
    side=V((-dz,0,dx)).normalized()
    s.leaf([(x+dx*t,y-w*f,z+dz*t+w*sin(pi*t)*.33,w*a,w*b) for t,f,a,b in
           [(0,0,.03,.05),(.26,.12,.87,.19),(.5,.2,1,.22),(.82,.15,.46,.12),(1,0,.01,.01)]],side,c,d)

def sunrise(x,y,z,r):
    s.orb((x,y,z),(r,.046,r),gold,32,8)
    loop(x,y-.022,z,r*.96,r*.96,.014,shine)
    for i in range(-4,5):
        a=i*pi/9
        s.sweep([(x+sin(a)*t*r,y,z+cos(a)*t*r,h*r,w*r) for t,h,w in
            [(1.18,.042,.044),(1.34,.101,.148),(1.98-(i%2)*.29,.01,.008)]],gold,6)
    for k in (-1,1):
        for j,c in enumerate([shade,shine]):
            leaf(x,y-.067-j*.018,z-r*1.12,k*r*1.85,r*.99,r*(.58-j*.12),brass if j else c,c)
        cord([(x+k*r*t,y-.121,z+r*h) for t,h in [(0,-1.15),(.4,-.78),(1.11,-.39),(1.65,-.19)]],.009,brass)

def ivy(x,y,z,length):
    pts=[]
    for i in range(length):
        u=x+.071*sin(i*1.11)
        v=z-.134*i
        pts.append((u,y,v))
        k=(-1)**i
        leaf(u,y-.016,v,.155*k,-rand.uniform(.13,.25),rand.uniform(.065,.106),'25552F',rand.choice([moss,'B3C33C','64962D']))
        if i%4==0:
            for j in range(3):s.orb((u-.04*j,y-.058,v-.056-.03*(j%2)),(.025,.025,.025),'638838',7,4)
    cord(pts,.019,'405229')

start()
outline=[(-1.72,.38),(-1.67,1.35),(-1.57,2.52),(-1.5,2.76),(-1.34,2.87),
         (-1.24,2.87),(-1.18,3.09),(-.89,3.09)]
outline+=[(.95*sin(i*pi/20),2.82+.87*cos(i*pi/20)) for i in range(-7,1)]
outline+=[(-x,z) for x,z in outline[-2::-1]]
slab([(x,z-1.85) for x,z in outline],0,0,1.85,[
    (.42,.91,.93,'82766A'),(.31,.993,.99,'8D8179'),(-.25,1,1,'A9957B'),
    (-.331,.969,.974,'C7B79D'),(-.353,.944,.946,'AA977F'),(-.354,.908,.91,'B5A089'),
    (-.311,.874,.884,'6E574C'),(-.301,.856,.868,'948071'),(-.311,.84,.852,'BAA890')])
for z,w,d,y,h,c in [(.084,4.12,2,-.25,.25,'91806D'),(.286,3.81,1.754,-.263,.2,'AC9982'),(.434,3.65,1.625,-.25,.143,'C9B294')]:
    a=w*.5;b=d*.5
    pts=[(-a+.22,-b),(a-.27,-b),(a,-b+.25),(a,b-.18),(a-.22,b),(-a+.18,b),(-a,b-.16),(-a,-b+.22)]
    s.loft([[(u*t,y+v*t,z+dz) for u,v in pts] for t,dz in [(.976,-h/2),(1,-h/2+.036),(1,h/2-.038),(.971,h/2)]],
           lambda i,j:tint(c,[.54,.72,.92,1.17][j]))
finish('Monument')
start()
sunrise(0,-.372,2.98,.253)
finish('Solstice',True)
for name,caption,h,w,ht,span in [('Adventure','Приключение',2.24,2.657,.627,2.24),('Leave','Выйти',1.567,1.56,.566,1.05)]:
    start()
    panel(0,-.346,h,w,ht,.168)
    finish(name)
    start()
    letters(caption,span,0,-.378,h)
    finish(name+'Type')
start()
ivy(1.397,-.397,2.823,10)
ivy(1.54,-.342,2.527,8)
ivy(-1.48,-.356,1.65,7)
for k in [-1,1]:
    for j in range(19):
        u=rand.random()
        s.orb((k*(1.22+.43*u),-.357,2.811-.46*u+rand.uniform(-.052,.052)),(.081,.051,.056),rand.choice([moss,'586F27']),7,4)
finish('Creeper',True)

# Bound book with spine ribs, metal corners and ribbon
start()
block((0,0,0),(.68,.138,.76),'FFD68B')
for i in range(-2,3):block((0,i*.022,.002),(.682,.004,.761),'C78C51')
for k in [-1,1]:
    block((0,k*.088,0),(.754,.055,.809),'17555A')
    for j in [-1,1]:
        block((k*.321,-.119,0),(.013,.012,.716),gold)
        block((0,-.119,k*.357),(.652,.012,.014),gold)
        block((k*.326,-.122,j*.36),(.083,.022,.067),gold)
block((-.362,0,0),(.078,.228,.812),'153D44')
for z in [-.355,-.255,.255,.355]:block((-.366,0,z),(.081,.233,.038),gold)
block((.323,-.012,0),(.16,.259,.12),brass)
s.orb((.294,-.142,0),(.069,.029,.068),gold)
s.orb((.294,-.17,0),(.03,.012,.03),'308777')
cord([(-.08,-.13,-.246),(.024,-.13,-.017),(-.009,-.13,.185)],.015,gold)
for i in range(5):
    leaf(.002-.045*(i==0),-.134,-.156+i*.072,(-1)**i*.181,.118,.049,gold,shine)
s.sweep([(-.154,y,z,.051,.009) for y,z in [(0,-.355),(-.11,-.428),(-.208,-.452),(-.27,-.467)]],'C52337',6,(1,0,0))
move(0,-.995,-.736,.88,-31,-4,-5)
finish('Almanac')

start()
loop(0,0,.129,.153,.144,.017,'F8E7C3')
for i,angle in enumerate([24,-6,-45]):
    a=len(s.v)
    if i<2:
        block((0,0,-.225),(.08,.034,.262),'DEDDE1')
        block((-.02,-.018,-.226),(.015,.01,.238),'838594')
        for z in [-.303,-.261,-.194]:
            block((.037,0,z),(.052,.031,.042),'D3D7E2',(0,33,0))
        block((0,0,-.039),(.185,.071,.165),'313443')
        block((0,-.037,-.048),(.125,.013,.012),'677282')
    else:
        s.orb((0,0,-.163),(.139,.061,.215),'9D1F2A',16,9,p=.49)
        s.orb((0,-.029,-.163),(.123,.041,.19),'DD3536',16,9,p=.55)
        block((0,-.073,-.189),(.172,.012,.053),'FFE6C9')
        for k in (-1,1):
            block((k*.049,-.072,-.146),(.015,.012,.074),'FFE6C9',(0,-k*28,0))
            block((k*.061,-.074,-.22),(.031,.01,.036),'FFE6C9')
        block((0,-.072,-.113),(.074,.012,.015),'FFE6C9')
    loop(0,-.035,.001,.025,.025,.007,shine,count=16)
    move(a,(i-1)*.142,-.043*i,.08 if i!=1 else -.006,0,angle)
move(0,.01,-.738,.771,-44)
finish('RoadKeys')

start()
s.body([(.506+z,r,r*.94,-.707,1.053,c) for z,r,c in
        [(0,.216,brass),(.027,.25,gold),(.063,.236,'FFE6AE'),(.151,.321,'E0AB69'),
         (.292,.353,'FFEACA'),(.412,.31,'FFF1BE'),(.551,.184,'FAD49B'),(.575,.184,'196348'),
         (.596,.176,'318254'),(.613,.182,'FFD080'),(.622,.211,brass),(.655,.217,gold),
         (.675,.206,shine),(.673,.159,brass),(.58,.14,shade)]],gold,32)
loop(1.34,-.676,.923,.124,.147,.037,'FFD997')
for h,r in [(.118,.279),(.48,.244)]:
    for k in (-1,1):
        leaf(1.053,-.708-r,.506+h,.14*k,.056,.034,spruce,'408845')
finish('Porcelain',True)
start()
panel(1.053,-1.03,.821,.706,.204,.059)
letters('Настройки',.56,1.053,-1.047,.821)
finish('Preferences')
start()
for i in range(9):
    a=2.4*i
    x=1.053+.273*sin(a)*(i!=0)
    y=-.701+.193*cos(a)*(i!=0)
    z=1.435-.105*(i%3)+rand.uniform(-.041,.051)
    cord([(1.053,-.718,1.127),(x*.58+.429,(y-.713)*.5,1.237),(x,y,z)],.011,'58922B')
    leaf(1.053,-.701,1.131,.308*sin(a),.156+.075*cos(a),.061,'206234','89BA3E')
    first=len(s.v)
    for j in range(11):
        t=tau*j/11
        s.orb((.077*sin(t),0,.077*cos(t)),(.027,.023,.058),'FFFAEE',8,5,(0,t*57.2958,0))
    s.orb((0,-.024,0),(.05,.035,.049),'FFC31D')
    move(first,x,y,z,rand.uniform(14,47),0,sin(a)*55)
finish('Daisies',True)

# Decorative wrought iron. The two leaves meet under a shared solar medallion.
start()
for k in [-1,1]:
    for j in range(8):
        x=.038+j*.212
        h=2.115+.61*(.5+.5*cos(x*pi/1.53))
        r=.037 if j in (0,7) else .018
        cord([(k*x,0,.092),(k*x,0,h+.075)],r,iron)
        s.body([(h+.042,.028,.027,0,k*x),(h+.108,.073,.065,0,k*x),(h+.231,.004,.004,0,k*x)],iron,6)
        for t in [.281,h]:s.orb((k*x,0,t),(.048,.053,.054),brass,8,4)
    for t in [.118,.268]:
        cord([(k*.035,0,t),(k*1.521,0,t)],.034,iron)
    for t in [0,-.456]:
        cord([(k*(i*.063),0,2.127+.6*(.5+.5*cos(i*.063*pi/1.53))+t) for i in range(25)],.042,iron)
    for j in [0,1]:
        pts=[]
        for i in range(42):
            a=i*.182
            r=.41-.045*a
            u=.389+cos(a)*r
            v=.71+sin(a)*r
            pts.append((k*(u if j==0 else 1.53-u),-.042,v))
        cord(pts,.028,iron)
        cord([(k*(.79 if j==0 else .74),-.042,.75),(k*(.84 if j==0 else .691),-.04,1.28),
              (k*(1.17 if j==0 else .358),-.04,1.846)],.03,iron)
        for i in range(4):
            leaf(k*(.764+(.09+i*.052)*(1-2*j)),-.062,1.24+.126*i,k*(1-2*j)*(-1)**i*.14,.16,.054,iron,'564059')
s.orb((0,-.058,2.367),(.371,.069,.37),iron,32,8)
loop(0,-.094,2.367,.378,.378,.024,brass)
sunrise(0,-.144,2.371,.17)
finish('Gate',True)
start()
for k in [-1,1]:
    x=1.966*k
    for z,r,c in [(.164,.454,'716576'),(.389,.409,'A89A94'),(2.532,.424,'A89A94'),(2.651,.479,'BCAD9F')]:
        block((x,0,z),(2*r,2*r,.127 if z>.27 else .328),c,cut=.039)
    for j in range(5):block((x,0,.659+j*.406),(.704,.709,.403),['897F86','998F8B','958C8A'][j%3],cut=.022)
    s.body([(2.713,.619,.619,0,x),(2.951,.161,.161,0,x)],'8D8582',4)
    block((x,-.416,1.963),(.138,.249,.564),iron)
    s.body([(1.716,.153,.153,-.521,x),(2.075,.193,.193,-.521,x)],'FFDC83',6)
    for h,r,c in [(1.691,.178,iron),(2.078,.216,iron),(2.111,.221,brass),(2.237,.064,iron)]:
        s.body([(h-.02,r,r,-.521,x),(h+.02,r,r,-.521,x)],c,6)
    s.body([(2.115,.222,.222,-.521,x),(2.267,.038,.038,-.521,x)],iron,6)
    s.orb((x,-.521,2.288),(.049,.046,.069),gold)
    for j in range(6):
        a=j*tau/6
        cord([(x+r*sin(a),-.521-r*cos(a),h) for r,h in [(.153,1.688),(.192,2.071)]],.016,iron)
    ivy(x+k*.313,-.387,2.583,9)
finish('Pillars')

# Continuous grassy crest, descending approach and climbing burial ground.
def height(x,y):
    if y<-6.8:return min(8.35,(-6.8-y)*.413)
    crest=4.62+2.06*clamp((x+1.08)/1.88)
    t=clamp(max((y-crest)/(12.8-crest),(abs(x)-5.8)/10*clamp((y+5.9)/4.5)))
    steps=sum(clamp((y-z)/2.63) for z in [21.64,33.59,45.54])
    return -4.7*t*t*(3-2*t)+1.85*steps

start()
xs=[-102,-40,-20]+[i*.5 for i in range(-38,39)]+[20,40,102]
ys=[-44,-27,-6.8]+[i*.5 for i in range(-13,31)]+[21.64,24.27,33.59,36.22,45.54,48.17,66,100]
for j,y in enumerate(ys):
    for i,x in enumerate(xs):
        a=len(s.v)
        s.v.append((x,y,height(x,y)-.013))
        s.c.append(tint('79AD39' if y>-6.7 else '456247',rand.uniform(.85,1.05)))
        if i*j:s.faces.append((a-len(xs)-1,a-len(xs),a,a-1))
finish('Hillside',True)
start()
# Individual, interlocking stone courses follow the contour rather than floating over it.
def route(y):
    if y<0:return 0
    start=-1.02*(1-cos(min(pi,y*.748)))*.5-.56*sin(y*.56)-.33*sin(y*.124)
    descent=-2.05-.35*sin(.834*y+1)
    bend=.5-.5*cos(pi*clamp((y-3.15)/2.65))
    approach=.5+.5*cos(pi*clamp((y-10.15)/6.7))
    return (start*(1-bend)+descent*bend)*approach
for row in range(-12,41):
    y=row*.53
    l=rand.uniform(-.082,.041)
    for i in range(4):
        r=(i+1)*.517+rand.uniform(-.082,.041)
        pts=[(l+.083,.013),(r-.142,.013),(r-.013,.117),(r-.013,.417),
             (r-.086,.519),(l+.111,.519),(l+.013,.424),(l+.013,.107)]
        def point(u,v,t,d):
            z=y+.265+(v-.265)*t
            x=route(z)+(l+r)*.5-1.034+(u-(l+r)*.5)*t
            return (x,z,height(x,z)+d)
        c=rand.choice(['C99A72','DEB581','D4AA82','E2BD8C','E8C597','B98A65'])
        s.loft([[point(u,v,t,d) for u,v in pts] for t,d in
                [(1,-.141),(1,.006),(.891,.039),(.823,.044)]],lambda i,j:tint(c,[.41,.63,.94,1.03][j]))
        l=r
finish('Trail')
start()
for i in range(3):
    y=21.64+11.95*i
    # Let grass show between terraces. The central steps continue the footpath.
    for j in range(11):
        z=y+(j+.5)*2.63/11
        block((0,z,height(0,z)-.06),(2.035,.243,.382),'D5AD87' if j%2 else 'DDB790')
    block((0,y+3.03,height(0,y+3.03)-.045),(104,.762,.109),'CFAB8A')
    for k in (-1,1):
        for j in range(4):
            block((k*1.1,y+j*.87,height(0,y+j*.87)+.162),(.165,.177,.551),'A96640')
        cord([(k*1.1,y,height(0,y)+.379),(k*1.1,y+2.63,height(0,y+2.63)+.379)],.057,'B37244',(1,0,0))
for k in (-1,1):
    block((k*25.39,13.314,-4.75),(48.36,.875,.122),'CFAB8A')
finish('Lanes')
bpy.data.fonts.remove(font)
out=HERE.parents[1]/'Assets/Art/Hilltop'
out.mkdir(parents=True,exist_ok=True)
bpy.ops.export_scene.fbx(filepath=str(out/'Hilltop.fbx'),object_types={'MESH'},
    axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',
    bake_space_transform=True,use_triangles=True,colors_type='SRGB',bake_anim=False)
for obj in objects:
    if obj.name in {'Gate','Pillars'}:obj.location.x=5.1
    if obj.name in {'Hillside','Trail','Lanes'}:obj.hide_set(True)
for screen in bpy.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':
            space=area.spaces.active
            space.shading.type='SOLID'
            space.shading.color_type='VERTEX'
            space.overlay.show_overlays=False
            space.region_3d.view_distance=6.9
            space.region_3d.view_location=(2.541,0,1.67)
            space.region_3d.view_rotation=Euler((radians(77),0,radians(13))).to_quaternion()
            space.region_3d.view_perspective='ORTHO'
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'Hilltop.blend'),compress=True)
