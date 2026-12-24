"""Modular, vertex-painted outdoor set. Run from a separate Blender background process."""
import sys, random
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *

FOLDER=BASE.parent/'Assets/Art/Neighborhood'
FOLDER.mkdir(exist_ok=True,parents=True)
rng=random.Random(491)
pick=rng.choice
rand=rng.uniform
s=None
wood='995332';plank='CF8249';edge='F0AE65';pine='245751';cream='FFE8B4';stone='837692'
steel='27394E';bronze='9C532C';honey='FFCE57';glass='366080'
def block(b,size,c,rot=(0,0,0),cut=.025):
    x,y,z=size
    q=Euler(tuple(radians(v) for v in rot)).to_matrix()
    r=min(x*.26,y*.26,z*.26,cut)
    loops=[]
    for h,v in [(-z/2,r),(-z/2+r,0),(z/2-r,0),(z/2,r)]:
        loops.append([V(b)+q@V((i*(x/2-v),j*(y/2-v),h)) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]])
    s.loft(loops,lambda i,j:tint(c,[.73,.92,1,1.08][j]),'panel')
def bar(a,b,width,c,depth=None):
    v=V(b)-V(a);rot=v.to_track_quat('Z','Y').to_euler()
    block((V(b)+V(a))*.5,(width,depth or width,v.length),c,tuple(x*180/pi for x in rot))
def pole(x,y,z,r,h,c,n=8):
    s.body([(z,r,r,y,x),(z+h,r,r,y,x)],c,n)
def ovalball(pt,rs,c,n=9,m=5,rot=(0,0,0),p=1):
    s.orb(pt,rs,c,n,m,rot,p)
def bush(x=0,y=0,z=.26,r=.42,kind=0):
    colors=[['265749','387B44','659F40','95BA48'],['145350','23604C','2F8355','71AB53'],['264845','236961','448F65','7AA955']][kind]
    for j in range(7):
        a=tau*j/7
        ovalball((x+r*.69*cos(a),y+r*.6*sin(a),z+r*(.14 if j%2 else -.076)),(r*.604,r*.58,r*(.58+.09*(j%3))),colors[j%3],7,4,(0,rand(-30,30),a*57))
    ovalball((x,y,z+r*.41),(r*.85,r*.86,r*.68),colors[3],8,5)
def flower(x,y,z,c,sz=.14):
    for j in range(5):
        a=tau*j/5
        ovalball((x+sz*.6*sin(a),y+sz*.29*cos(a),z+sz*.56*cos(a)),(sz*.43,sz*.34,sz*.51),c,5,3,(-20,a*57,0))
    ovalball((x,y-sz*.22,z+sz*.17),(sz*.4,sz*.34,sz*.36),honey,6,3)
def border(kind):
    bush(kind=kind)
    for i in range(12):
        a=tau*i/12
        z=rand(.38,.72)
        s.leaf([(r*sin(a),r*cos(a),z*t,w,h) for r,t,w,h in [(.22,.2,.02,.018),(.492,.88,.136,.05),(.61,1,.105,.034),(.718,.873,.005,.004)]],(cos(a),-sin(a),0),'23563A','7FB348',6)
    for j in range(5):
        a=j*2.39;r=.377 if j else .045
        flower(sin(a)*r,r*cos(a),.69-.2*r+rand(-.06,.08),['FF9160','B387DE','FFDE91'][kind],rand(.114,.162))
def tree(autumn=False):
    s.sweep([(0,0,-.17,.73,.695),(.08,0,.51,.51,.47),(-.19,.11,1.67,.389,.39),(-.07,0,2.52,.343,.337),(.256,.025,3.54,.269,.306),(0,.037,4.84,.172,.158)],'724233',10)
    for i in range(7):
        a=tau*i/7
        s.sweep([(r*sin(a),r*cos(a),z,w,w) for r,z,w in [(.125,.775,.291),(.589,.181,.227),(1.2,-.032,.062)]],'724433',6,(cos(a),-sin(a),0))
    palette=['205642','30743F','44883B','76A333','ACBF39'] if not autumn else ['28504C','286551','31804D','479946','92B73B']
    for i in range(8):
        a=tau*i/8;h=rand(3.52,4.91)
        s.sweep([(r*sin(a),r*cos(a),z,w,w) for r,z,w in [(.01,2.24,.249),(.618,2.88,.21),(1.45,h-.592,.193),(1.845,h,.118),(2.62,h+.416,.036)]],'815036',7,(cos(a),-sin(a),0))
        for j in range(4):
            r=rand(1.47,2.45);theta=a+j*.22
            ovalball((r*sin(theta),r*cos(theta),h+.32+j*.292),(rand(1,1.58),rand(1,1.38),rand(.715,1.28)),palette[j],8,5,(rand(-20,20),rand(-17,17),a*57),.88)
    for j in range(13):
        r=rand(.11,1.71);theta=2.39*j
        ovalball((r*sin(theta),r*cos(theta),6.32-.28*r+rand(-.15,.42)),(1.552,1.425,1.151),pick(palette[2:]),9,5,(0,rand(-16,16),theta*57))
def cypress():
    pole(0,0,0,.152,2,'604441')
    for j in range(10):
        a=2.399*j;h=rand(3.51,5.86)
        s.sweep([(r*sin(a),r*cos(a),z,w,w) for z,r,w in [(.441,.114,.101),(1.282,.412,.322),(2.255,.404,.37),(3.029,.251,.316),(h-.324,.137,.157),(h,.25,.006)]],pick(['173C50','1D5356','255451','35735B']),7,(cos(a),-sin(a),0))
def fence():
    for z in (.29,1.023):block((0,.062,z),(2.8,.121,.155),wood)
    for j in range(9):
        x=j*.307-1.228;h=1.148+.094*cos(j*pi*.249)
        block((x,0,h*.5),(.279,.138,h),pick(['CA7741',plank,'D5844A']))
        s.body([(h-.02,.14,.069,0,x),(h+.063,.126,.069,0,x),(h+.157,.023,.058,0,x)],edge,8,.35)
        for z in (.29,1.023):ovalball((x,-.078,z),(.023,.011,.023),bronze,5,3)
    block((-1.4,-.01,.692),(.21,.22,1.44),wood)
    block((-1.4,-.01,1.394),(.271,.27,.11),edge)
    s.body([(1.43,.197,.193,-.01,-1.4),(1.582,.043,.045,-.01,-1.4)],plank,4)
def rail():
    for j in range(11):
        x=(j-5)*.24;h=1.37+.319*(x/1.2)**2
        pole(x,0,0,.032,h,steel,6)
        s.body([(h-.034,.022,.022,0,x),(h+.041,.074,.074,0,x),(h+.224,.005,.005,0,x)],steel,5)
        oval(s,x,0,h-.044,.06,.06,.029,bronze,6)
    for off in (.08,.238):
        tube(s,[(i*.2,0,1.37-off+.319*(i/6)**2) for i in range(-6,7)],.039,steel,6)
    block((0,0,.242),(2.661,.079,.077),steel)

def pier(lit):
    block((0,0,.131),(.978,.961,.292),'645677',cut=.057)
    for i in range(5):
        h=.433+i*.358
        block((0,0,h),(.784,.791,.358),pick(['877893','968699','9C8BA0']),cut=.037)
    block((0,0,2.088),(.91,.892,.157),stone)
    block((0,0,2.225),(1.032,1.023,.173),'B6A1AA',cut=.047)
    if lit:
        profile=[(2.303,.288,steel),(2.391,.304,bronze),(2.446,.176,steel),(2.573,.158,bronze),(2.609,.213,bronze),
                 (2.647,.189,'FFAA37'),(3.003,.253,'FFF293'),(3.049,.312,bronze),(3.114,.33,bronze),(3.241,.137,'D0793E'),(3.298,.073,bronze)]
        s.body([(z,r,r,0,0,c) for z,r,c in profile],bronze,8)
        for j in range(8):
            a=tau*j/8
            tube(s,[(r*sin(a),r*cos(a),z) for r,z in [(.197,2.602),(.265,3.073)]],.018,bronze,5)
        ovalball((0,0,3.337),(.092,.092,.116),bronze,8,4)
        for k in (-1,1):
            tube(s,[(x*k,-.045,z) for x,z in [(.095,2.429),(.264,2.384),(.358,2.461),(.339,2.553),(.256,2.571),(.221,2.524),(.254,2.493)]],.021,bronze,7)
        tube(s,[(.29,-.45,2.313),(.25,-.498,2.086),(.31,-.457,1.588),(.22,-.456,.953),(.388,-.456,.361)],.022,pine,5)
        for j in range(17):
            k=1 if j%2 else -1
            x=.27+.06*sin(j*.611);z=2.322-.113*j
            s.leaf([(x+k*r,-.514-.1*r,z-r,w,h) for r,w,h in [(0,.019,.016),(.06,.099,.037),(.135,.076,.032),(.207,.006,.003)]],(.74,0,k*.67),'2D6D39','A4CA43',6)
def slab(kind):
    block((0,0,.088),(.978,.512,.187),'544964')
    block((0,0,.236),(.783,.423,.157),stone)
    if kind==1:
        block((0,0,.856),(.331,.311,1.44),'A79AA6')
        block((0,0,1.174),(.911,.311,.281),'9A8B9F')
        ovalball((0,-.17,1.179),(.116,.055,.116),stone)
    else:
        z=1.09 if kind==0 else .784
        block((0,0,(z+.21)*.5),(.7,.268,z-.21),stone)
        ovalball((0,0,z),(.351,.134,.363),stone,12,6,(0,0,0),.66)
        block((0,-.142,.59*z+.113),(.463,.037,.39),'6C627F')
        for j in range(3):block((0,-.171,.59*z+.02+j*.084),(.177+.083*(j%2),.027,.023),'AAA2B0',cut=.004)
        ovalball((0,-.144,z+.078),(.092,.046,.09),'BAC9AD',6,4)
        for j in range(4):ovalball((-.264+j*.09,-.027,z+.267+sin(j*.817)*.049),(.102,.151,.072),'749549',7,4)
def roof(x,y,z,w,d,h,col):
    # Gable and overhanging slate courses.
    s.loft([[(x-w/2,q,z),(x+w/2,q,z),(x,q,z+h)] for q in (y-d/2,y+d/2)],col)
    a=atan2(h,w/2)
    for k in (-1,1):
        for j in range(8):
            f=(j+.37)/8;xc=x+k*(w/2+.39)*f;zc=z+h-(h+.39*2*h/w)*f
            block((xc,y,zc+.085),((w/2+.39)/cos(a)/8+.068,d+.691,.134),pick(['295967','366670','32606D']),(0,k*a*180/pi,0))
        for l in (-1,1):
            bar((x,y+l*(d/2+.345),z+h+.124),(x+k*(w/2+.4),y+l*(d/2+.345),z-.4*2*h/w+.093),.154,cream)
        block((x+k*(w/2+.343),y,z-.374*2*h/w),(.162,d+.762,.196),pine)
def window(x,y,z,w=1.152,h=1.488):
    block((x,y,z),(w+.185,.16,h+.137),cream)
    block((x,y-.091,z),(w,.095,h),glass)
    block((x,y-.163,z),(.069,.069,h),cream)
    block((x,y-.157,z+.112),(w,.07,.07),cream)
    block((x,y-.094,z-h*.5),(w+.31,.325,.125),cream)
    for k in (-1,1):
        block((x+k*(w/2+.272),y,z),(.31,.125,h+.037),pine)
        for j in range(5):block((x+k*(w/2+.272),y-.065,z-h*.353+j*h*.177),(.26,.073,.068),'42807B')
def cottage(col,high):
    h=5.612 if high else 3.27
    block((0,0,h*.5),(7.86,6.99,h),col)
    for i in range(int(h/.265)):
        block((0,-3.501,i*.265+.098),(7.849,.061,.262),tint(col,rand(.91,1.032)),cut=.014)
    block((0,0,.232),(8,7.162,.515),'746875')
    roof(0,0,h,7.86,6.99,2.53,col)
    block((2.295,1.39,h+1.23),(.713,.842,3.466),'B85840')
    block((2.295,1.39,h+2.937),(.916,1.063,.264),'DB8455')
    for k in (-1,1):
        for t in (-1,1):
            block((k*3.911,3.478*t,h*.5),(.24,.227,h+.046),cream)
        window(k*2.52,-3.56,1.824)
        if high:window(k*2.281,-3.561,4.382)
        for j in range(3):
            y=(j-1)*2.12
            for z in ([1.81,4.248] if high else [1.81]):
                block((k*3.932,y,z),(.148,1.472,1.617),cream)
                block((k*4.021,y,z),(.087,1.293,1.476),glass)
                block((k*4.082,y,z),(.087,.071,1.476),cream)
                block((k*4.082,y,z),(.087,1.293,.077),cream)
    window(0,-3.552,h+.746,.912,.996)
    block((0,-3.555,1.601),(1.626,.166,2.526),cream)
    block((0,-3.656,1.568),(1.371,.17,2.4),'914534')
    block((0,-3.766,2.118),(.849,.07,.756),glass)
    block((0,-3.807,2.118),(.065,.046,.756),cream)
    ovalball((.49,-3.812,1.441),(.084,.082,.084),honey)
    for j in range(3):block((0,-4.88+j*.29,.083+j*.169),(3.44,2.55,.18),stone)
    for k in (-1,1):
        block((k*1.433,-5.24,1.843),(.213,.233,2.777),cream)
        block((k*1.433,-5.24,.816),(.398,.393,.646),pine)
        block((k*1.433,-5.24,2.928),(.365,.396,.211),cream)
        block((k*1.433,-4.55,1.18),(.146,1.46,.136),pine)
        for j in range(5):block((k*1.433,-4.961+j*.242,.812),(.08,.091,.711),cream)
    block((0,-4.701,3.112),(3.836,2.532,.286),pine,(-9,0,0))
    block((0,-6.005,3.317),(3.946,.135,.174),cream)
def chapel():
    block((0,0,1.913),(5.09,5.722,3.826),stone)
    roof(0,0,3.819,5.09,5.722,2.242,'96859B')
    block((0,-2.36,5.19),(1.383,1.513,2.504),stone)
    for k in (-1,1):block((k*.578,-2.568,7.027),(.192,.953,1.458),'AD9CAB')
    roof(0,-2.59,7.668,1.609,1.519,1.21,stone)
    block((0,-2.58,9.246),(.104,.12,1.119),bronze)
    block((0,-2.58,9.441),(.621,.12,.099),bronze)
    s.body([(6.592,.361,.358,-2.66,0),(6.732,.271,.265,-2.66,0),(7.105,.171,.179,-2.66,0),(7.204,.063,.068,-2.66,0)],honey)
    for i in range(-1,2):
        x=i*1.59;z=1.588 if i==0 else 1.994
        block((x,-2.899,z),(.927,.119,1.978),honey)
        ovalball((x,-2.899,z+1),(.461,.062,.589),honey)
        block((x,-2.987,z+.203),(.069,.083,2.524),bronze)
        for j in range(3):block((x,-2.98,z+j*.56-.31),(.932,.073,.079),bronze)

def mower():
    lacquer='C9352D'
    block((0,0,.229),(1.114,1.076,.224),lacquer,cut=.064)
    block((0,-.483,.153),(1.081,.21,.122),steel)
    s.body([(.322,.51,.485,0,0,'771C32'),(.385,.423,.416,0,0),(.493,.364,.382,0,0)],lacquer,12,.63)
    s.body([(.482,.312,.31,0,0,ink),(.557,.309,.303,0,0,'455462'),(.592,.261,.266,0,0)],steel,12)
    oval(s,0,0,.616,.218,.221,.042,honey)
    for i in range(-2,3):block((0,i*.058,.663),(.299,.021,.015),steel,cut=.004)
    for k in (-1,1):
        for j in (-1,1):
            x=k*.542;y=j*.363
            ovalball((x,y,.193),(.193,.207,.098),ink,12,6,(0,90,0),.78)
            ovalball((x+k*.086,y,.193),(.119,.119,.029),'DE7432',10,4,(0,90,0))
            ovalball((x+k*.106,y,.193),(.059,.059,.027),cream,8,4,(0,90,0))
        tube(s,[(k*.425,.231,.262),(k*.411,.509,.452),(k*.369,.884,1.139),(k*.356,1,1.232)],.036,steel,8,(1,0,0))
        ovalball((k*.309,-.529,.278),(.122,.032,.055),honey,8,4,(-8,0,0),.57)
    tube(s,[(-.407,1,1.227),(.407,1,1.227)],.063,wood,9)
    tube(s,[(-.334,.878,1.095),(.334,.878,1.095)],.021,steel,7)
    block((0,-.543,.235),(.314,.057,.127),bronze)
    for k in (-1,1):ovalball((k*.039,-.574,.247),(.023,.016,.049),cream,6,3,(0,k*46,0))
def letterbox():
    pole(0,0,0,.067,1.235,pine)
    block((0,0,1.193),(.416,.782,.319),'DE842F')
    ovalball((0,0,1.346),(.211,.395,.216),honey,12,6,(0,0,0),.51)
    block((0,-.414,1.284),(.261,.033,.049),steel)
    block((.233,-.107,1.448),(.035,.058,.489),steel)
    block((.234,-.204,1.654),(.055,.242,.106),'DD3636')
def spark():
    ovalball((0,0,0),(.309,.309,.309),'FFDD37',14,8)
    for i in range(10):
        a=tau*i/10
        s.sweep([(r*sin(a),0,r*cos(a),w,w,c) for r,w,c in [(.263,.04,'FF9B1C'),(.331,.063,'FFBE22'),(.432,.006,'FFEE83')]],honey,6)
    for k in (-1,1):ovalball((.078,k*.236,.139),(.055,.035,.092),ivory,8,4,(k*-28,27,0))
def kernel():
    ovalball((0,0,0),(.114,.129,.111),'B1E225',12,6)
    ovalball((.053,-.024,.088),(.032,.039,.017),ivory,7,4,(0,24,0))
def road():
    block((0,0,-.106),(4,6.17,.196),'514E61',cut=.001)
    for k in (-1,1):
        block((0,k*.105,-.003),(4,.094,.009),'E9B652',cut=.001)
        block((0,k*2.965,-.002),(4,.064,.008),'F4E6C7',cut=.001)
        for i in range(4):
            x=i-1.5
            block((x,k*3.71,-.028),(.999,1.236,.119),'CAB7B0',cut=.014)
            block((x,k*3.106,-.023),(.999,.164,.118),'F0D8B9',cut=.014)
def grass():
    for _ in range(68):
        x=rand(-1.36,1.36);y=rand(-1.18,1.18)
        for j in range(3):
            a=rand(0,tau);h=rand(.029,.1);d=rand(.021,.067)
            s.loft([[(x+r*sin(a+t)+u*d*cos(a),y+r*cos(a+t)+u*d*sin(a),z) for t in (0,2.1,4.2)] for r,u,z in [(.016,0,-.008),(.002,1,h)]],lambda i,j:'65A02F' if not j else 'ABE751')
def turf(col):
    block((0,0,-.057),(2.8,2.45,.113),col,cut=.003)
def stairs():
    for j in range(6):
        block((0,.348*j,.125*j+.046),(2.45,.369,.156),pick(['BCAB9C','B1A2A2','A69192']))
def wall():
    for j in range(3):
        for i in range(3):
            block(((i-1)*.84+(j%2)*.215,0,.165+j*.316),(.835,.54,.316),pick(['72697D','82768B','98899C']),cut=.042)
    block((0,0,1.002),(2.527,.605,.155),'9AA459')
def stonepath():
    for j in range(2):
        for i in range(3):
            block(((i-1)*.412+rand(-.026,.026),j*.374,.011),(.406,.369,.057),pick(['CDAD96','D7BEA8','BFAFA1']),(0,0,rand(-4,4)))
def rock():
    ovalball((0,0,.297),(.749,.594,.521),'736983',8,5,(6,17,-28),.64)
    ovalball((.451,-.214,.157),(.393,.297,.274),'96899B',7,4,(4,-13,28),.62)
def mount():
    ovalball((0,0,-.19),(5.7,5.1,1.32),'528149',16,7)
def save(name,draw):
    global s
    s=Sculpt();draw()
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(s.v,[],s.faces);mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    assert all(e.is_manifold for e in bm.edges)
    bm.to_mesh(mesh);bm.free();mesh.update()
    for poly in mesh.polygons:poly.use_smooth=True
    attr=mesh.color_attributes.new(name='Daybreak',type='FLOAT_COLOR',domain='POINT')
    for v in mesh.vertices:
        attr.data[v.index].color=(*tint(s.c[v.index],.862+.126*v.normal.z+rand(-.019,.019)),1.)
    mesh.materials.append(mat)
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active=obj
    obj.select_set(True)
    bpy.ops.export_scene.fbx(filepath=str(FOLDER/(name+'.fbx')),use_selection=True,
        axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',
        bake_space_transform=True,use_triangles=True,colors_type='SRGB',bake_anim=False)
    return obj

if __name__=='__main__':
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.unit_settings.system='METRIC'
    mat=bpy.data.materials.new('Orchard')
    if not mat.node_tree:mat.use_nodes=True
    nodes=mat.node_tree.nodes
    color=nodes.new("ShaderNodeVertexColor");color.layer_name="Daybreak"
    mat.node_tree.links.new(color.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
    assets=dict(Oak=tree,Linden=lambda:tree(True),Cypress=cypress,Hedge=bush,Marigolds=lambda:border(0),
        Lavender=lambda:border(1),Daisies=lambda:border(2),Picket=fence,Ironwork=rail,Gatepost=lambda:pier(True),
        Column=lambda:pier(False),Memorial=lambda:slab(0),Cross=lambda:slab(1),OldStone=lambda:slab(2),
        Porch=lambda:cottage('388D94',True),Cottage=lambda:cottage('DC7254',False),Villa=lambda:cottage('D8A045',True),
        Chapel=chapel,Mower=mower,Mailbox=letterbox,Sun=spark,Seed=kernel,Road=road,Tufts=grass,
        Lawn=lambda:turf('649E35'),Stripe=lambda:turf('80B33B'),Meadow=lambda:turf('619B47'),
        Steps=stairs,Wall=wall,Pavers=stonepath,Granite=rock,Hill=mount)
    for i,(name,fn) in enumerate(assets.items()):
        obj=save(name,fn)
        obj.location=((i%6-2.5)*12,(i//6-2.5)*13,0)
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                space=area.spaces.active
                space.shading.type='SOLID';space.shading.color_type='VERTEX';space.overlay.show_overlays=False
                space.region_3d.view_distance=76
                space.region_3d.view_rotation=Euler((radians(41),0,radians(13))).to_quaternion()
                space.region_3d.view_perspective='ORTHO'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'Neighborhood.blend'),compress=True)
    print('Assets:',len(assets))
