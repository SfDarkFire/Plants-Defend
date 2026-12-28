"""Blender 5.3 • Build the two approved Daybreak sculpts in a clean background session.
Run blender -b --factory-startup --python ArtSource/Characters.py from the project root.
The script writes its own two .blend sources and the FBX exports in Assets/Art/Models.
"""
from pathlib import Path
from math import sin, cos, pi, tau, sqrt, radians, atan2, acos
from collections import Counter
import os, bpy, bmesh, mathutils
from mathutils import Vector as V, Euler, Quaternion
from mathutils.bvhtree import BVHTree

BASE = Path(__file__).resolve().parent
OUT = BASE.parent / "Assets/Art/Models"
OUT.mkdir(exist_ok=True, parents=True)
if not bpy.app.background:
    raise RuntimeError("Run as a separate background job only")
def rgb(s):
    if not isinstance(s,str): return s
    return tuple(((int(s[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4))
def tint(c,m):
    return tuple(min(1,v*m) for v in rgb(c))
def blend(c1,c2,t):
    return tuple(a*(1-t)+b*t for a,b in zip(rgb(c1),rgb(c2)))
def signed(x,p): return abs(x)**p*(1 if x>=0 else -1)
def clamp(t): return min(1,max(0,t))

# Each cross section carries its own pigment and optional bone weights.
class Sculpt:
    def __init__(self):
        self.v=[]; self.c=[]; self.w=[]; self.faces=[]; self.bone='Root'
        self.skeleton={}; self.stats=Counter()
    def joint(self,name,at,end,parent=None):
        self.skeleton[name]=(V(at),V(end),parent)
    def skin(self,name): self.bone=name
    def loft(self, loops, pigment, label='form'):
        n=len(loops[0]); first=len(self.v)
        for j,loop in enumerate(loops):
            for i,pt in enumerate(loop):
                self.v.append(tuple(pt))
                color=pigment(i,j) if callable(pigment) else pigment
                self.c.append(rgb(color))
                self.w.append(self.bone(j) if callable(self.bone) else self.bone)
            if j:
                for i in range(n):
                    a=first+(j-1)*n+i; b=first+(j-1)*n+(i+1)%n
                    self.faces.append((a,b,b+n,a+n))
        top=first+(len(loops)-1)*n
        self.faces += [tuple(reversed(range(first,first+n))), tuple(range(top,top+n))]
        self.stats[label]+=2*n*len(loops)-4
    def body(self,profiles,c,n=10,p=1,label='body'):
        # z, x radius, y radius, center y, center x, optional ring tint
        loops=[]
        for z,rx,ry,y,x,*_ in profiles:
            loops.append([(x+rx*signed(sin(tau*i/n),p),y-ry*signed(cos(tau*i/n),p),z) for i in range(n)])
        self.loft(loops,lambda i,j:profiles[j][5] if len(profiles[j])>5 else c,label)
    def orb(self,center,radii,c,n=10,m=6,rot=(0,0,0),p=1,label='orb'):
        q=Euler(tuple(radians(a) for a in rot)).to_matrix()
        loops=[]
        for j in range(m):
            a=pi*((j+.35)/(m-.3)-.5)
            loops.append([V(center)+q@V((radii[0]*signed(cos(a)*sin(tau*i/n),p),
                    -radii[1]*signed(cos(a)*cos(tau*i/n),p),radii[2]*signed(sin(a),p))) for i in range(n)])
        self.loft(loops,lambda i,j:tint(c,.76+.31*j/(m-1)),label)
    def sweep(self,points,c,n=7,axis=(0,-1,0),label='tube'):
        # x,y,z,radius normal to projection, in-plane radius, optional tint
        loops=[]; prev=V(axis).normalized()
        for j,pt in enumerate(points):
            d=(V(points[min(j+1,len(points)-1)][:3])-V(points[max(0,j-1)][:3])).normalized()
            a=(prev-d*prev.dot(d)).normalized(); prev=a
            b=d.cross(a)
            cen=V(pt[:3])
            loops.append([cen+a*pt[3]*cos(i*tau/n)+b*pt[4]*sin(i*tau/n) for i in range(n)])
        self.loft(loops,lambda i,j:points[j][5] if len(points[j])>5 else c,label)
    def leaf(self,points,width,c,tip,n=8):
        # Curled leaf cross-sections with a folded midrib
        w=V(width).normalized(); loops=[]
        for j,(x,y,z,span,thick) in enumerate(points):
            d=(V(points[min(j+1,len(points)-1)][:3])-V(points[max(0,j-1)][:3])).normalized()
            h=d.cross(w).normalized()
            if h.z<0: h=-h
            loops.append([V((x,y,z))+w*span*sin(tau*i/n)+h*thick*(cos(tau*i/n)+(.45 if i==0 else 0)) for i in range(n)])
        self.loft(loops,lambda i,j:tint(blend(c,tip,(j/(len(points)-1))**1.45),1.2 if i==0 else .7 if 2<i<n-2 else 1),'leaves')

dark='103844'
ivory='FFF6CF'
ink='092434'
copper='C95B2D'
peach='FFB463'
teal='137974'
lime='9ADB52'

def pod(s):
    s.joint("Root",(0,0,0),(0,0,.24))
    s.joint("Stalk",(0,0,.12),(0,0,.65),"Root")
    s.joint("Crown",(0,0,.61),(0,0,1.14),"Stalk")
    s.joint("Lip",(0,-.015,.78),(0,-.48,.76),"Crown")
    s.joint("Kernel",(0,-.42,.74),(0,-.42,.84),"Crown")
    s.joint("Tendril",(0,.05,1.12),(0,.05,1.42),"Crown")
    s.body([(0,.25,.23,0,0),(.055,.34,.29,0,0),(.12,.25,.24,0,0)],'476E2B')
    for i in range(10):
        a=i*tau/10; sn,cs=sin(a),cos(a)
        r=.64 if i%2==0 else .52
        lift=.0 if i%2==0 else .13
        s.leaf([(sn*r*t,cs*r*t,z+lift*t,w,h) for t,z,w,h in
            [(0,.08,.04,.022),(.31,.14,.132,.064),(.57,.187,.178,.065),
             (.77,.143,.14,.043),(.95,.048,.047,.021),(1,.015,.006,.006)]],
             (cs,-sn,0),'367132' if i%2 else '4B832B','BADA43' if i%2 else '91C83A')
    s.skin('Stalk')
    s.body([(.085,.15,.154,0,0,'3A702B'),(.24,.102,.107,.04,0),(.38,.09,.1,.047,0),
            (.51,.137,.116,0,0),(.61,.182,.145,-.046,0,'57832B')],'90BE32',12)
    for k in (-1,1):
        s.leaf([(.055*k,.03,.24,.033,.024),(.21*k,.045,.366,.113,.035),(.34*k,.05,.4,.136,.049),
            (.43*k,.033,.373,.073,.023),(.49*k,0,.325,.005,.006)],(0,1,0),'568831','B7DD39')
    s.skin('Crown')
    for k in (-1,1):
        for j in range(2):
            z=.66+j*.17
            s.leaf([(.134*k,.128,z,.07,.044),(.294*k,.288,z+.082,.167,.091),
                    (.423*k,.481,z+.155,.219,.114),(.516*k,.62,z+.173,.173,.086),
                    (.626*k,.743,z+.134,.084,.052),(.701*k,.82,z+.06,.006,.005)],
                    (.86*k,-.48,0),'075457','57C694' if j else '30A889',10)
    # Upper and lower shells are separate solids. The green lip recedes near each hinge.
    def shell(top):
        N=24
        loops=[]
        if top:
            profile=[(.80,-.050,'0A2937'),(1,0,'87DD74'),(1,.039,'A2E669'),(.955,.08,'158B80'),
                     (.91,.18,'18A7A1'),(.78,.28,'21AFA2'),(.5,.356,'26AE98'),(.17,.39,'348F74')]
        else:
            profile=[(.78,.045,'102833'),(1,0,'69C763'),(1,-.04,'9BE85C'),(.96,-.073,'197F72'),
                     (.88,-.15,'106D65'),(.72,-.216,'135953'),(.42,-.266,'126058'),(.12,-.285,'125449')]
        for r,z,col in profile:
            ring=[]
            for i in range(N):
                a=tau*i/N; f=max(0,cos(a))
                flared=1-abs(z)*2.65
                x=.5*r*sin(a)
                y=r*(-.426*cos(a)-.196*f**3*flared)
                height=.765+z+flared*f**3*(.145 if top else -.102)
                ring.append((x,y,height))
            loops.append(ring)
        s.loft(loops,lambda i,j:profile[j][2],'shell')
    shell(True)
    s.skin("Lip")
    shell(False)
    s.skin("Kernel")
    s.orb((0,-.455,.738),(.179,.154,.128),'B7E427',16,9)
    s.orb((-.052,-.583,.802),(.047,.011,.018),'F8FF97',8,4,(-27,0,0))
    s.skin("Crown")
    # Eyes are tilted inwards with separate enamel glints
    for k in (-1,1):
        rot=(-12,k*14,k*20)
        s.orb((.176*k,-.347,.975),(.133,.083,.167),dark,12,8,rot)
        s.orb((.176*k,-.369,.972),(.117,.079,.145),ivory,14,9,rot)
        s.orb((.145*k,-.434,.968),(.081,.042,.119),'0A3641',12,7,rot)
        s.orb((.145*k,-.458,.982),(.062,.025,.089),'05232D',10,6,rot)
        s.orb((.143*k-.023,-.479,1.032),(.022,.014,.028),'FFFEF4',8,5,rot)
        s.orb((.142*k+.021,-.477,.946),(.011,.009,.012),'ADFAEE',6,4)
        # hinge plates around the seedpod
        s.sweep([(.36*k,0,.78,.09,.09),(.457*k,0,.78,.13,.13),(.521*k,0,.78,.123,.123),
                 (.551*k,0,.78,.09,.09),(.555*k,0,.78,.068,.068)],copper,14)
        s.sweep([(.547*k,0,.78,.072,.072),(.568*k,0,.78,.074,.074),(.58*k,0,.78,.056,.056)],peach,12)
        s.sweep([(.47*k,.018,.8,.046,.039),(.464*k,.045,.95,.046,.034),(.419*k,.07,1.007,.043,.039)],peach,8)
    # Angular integrated leaf visor wraps around the skull
    N=32
    rings=[]
    for j,(r,z) in enumerate([(.79,-.036),(1,0),(.994,.036),(.77,.084),(.53,.131),(.24,.177),(.06,.19)]):
        ring=[]
        for i in range(N):
            a=i*tau/N
            front=max(cos(a),0)
            rise=abs(sin(a))*.16*front**3*3.3
            flap=abs(sin(a))**10
            ring.append((.573*r*sin(a),-.548*r*cos(a)+.045*(1-r),
                       1.017+z+(rise-.085*flap)*r*r+.033*(1-cos(a))))
        rings.append(ring)
    s.loft(rings,lambda i,j:tint(['116963','98D95B','73D47D','23B593','1DA58F','24B692','23836D'][j],.87+.13*cos(i*pi*.5)),'hood')
    s.skin('Tendril')
    curve=[(0,.045,1.17,.085,.081),(.046,.054,1.267,.055,.071),(.084,.05,1.365,.044,.058),
           (.074,.046,1.427,.041,.052),(.026,.043,1.471,.036,.047),(-.052,.038,1.482,.032,.04),
           (-.115,.027,1.441,.029,.035),(-.126,.015,1.389,.024,.031),(-.102,.003,1.349,.018,.023),
           (-.067,0,1.344,.011,.014),(-.043,0,1.371,.004,.005)]
    s.sweep(curve,'5BB84C',10)

def gardener(s):
    cloth='693E65'; trim='A55E77'; shoe='20414B'; ochre='D6983F'
    green='9DC6A4'; shade='729C8D'; hair='204B51'; whisker='339B96'
    s.joint("Root",(0,0,0),(0,0,.2))
    s.joint("Pelvis",(0,.069,.757),(0,.03,.993),"Root")
    s.joint("Back",(0,.03,.957),(0,-.116,1.365),"Pelvis")
    s.joint("Head",(0,-.122,1.359),(0,-.21,1.937),"Back")
    s.joint("Jaw",(0,-.254,1.629),(0,-.316,1.407),"Head")
    s.skin('Pelvis')
    s.body([(.679,.148,.11,.08,0),(.744,.24,.205,.075,0),(.855,.238,.188,.069,0),
            (.946,.185,.139,.032,0),(.992,.179,.146,.017,0)],cloth,12,.84)
    s.skin("Back")
    s.body([(.91,.18,.14,.045,0),(.994,.174,.144,.028,0),(1.149,.182,.153,-.014,0),
            (1.281,.249,.174,-.065,0),(1.341,.224,.141,-.097,0),(1.391,.124,.119,-.107,0)],ochre,12)
    s.body([(1.31,.114,.095,-.103,0,shade),(1.391,.094,.116,-.14,0),
            (1.529,.111,.103,-.211,0)],green,9)
    s.body([(.818,.245,.224,.069,0,'693E65'),(.91,.218,.193,.045,0),
            (1.003,.206,.184,.018,0),(1.118,.2,.198,-.026,0),
            (1.178,.216,.204,-.052,0,'844D72')],cloth,12,.77)
    s.body([(1.157,.217,.207,-.05,0),(1.19,.214,.205,-.054,0)],trim,12,.78)
    # top-stitched front pocket, leaf embroidery
    s.body([(.949,.046,.026,-.174,0),(.978,.111,.034,-.182,0),
            (1.082,.121,.032,-.223,0),(1.108,.118,.032,-.228,0)],'885577',8,.37)
    s.orb((0,-.262,1.094),(.13,.012,.014),trim,8,3,(0,0,0),.55)
    for k in (-1,1):
        s.orb((k*.034,-.24,1.031),(.021,.013,.047),'96C14B',6,4,(-15,40*k,0))
        s.sweep([(k*.153,-.237,1.15,.023,.04),(k*.158,-.213,1.239,.024,.044),
                (k*.156,-.177,1.337,.028,.045),(k*.158,-.093,1.385,.029,.045),
                (k*.157,-.012,1.375,.027,.044),(k*.15,.058,1.306,.023,.043),
                (k*.145,.135,1.12,.025,.048)],cloth,6,(0,0,1))
        s.orb((.151*k,-.249,1.172),(.034,.016,.034),copper,8,4)
        s.orb((.151*k,-.26,1.178),(.025,.013,.023),peach,7,3)
        s.skin('Arm_L' if k==1 else 'Arm_R')
        s.sweep([(.204*k,-.102,1.337,.102,.088),(.254*k,-.11,1.297,.113,.108),
                 (.302*k,-.085,1.174,.089,.092),(.308*k,-.09,1.16,.087,.08)],ochre,9)
        s.sweep([(.29*k,-.09,1.206,.112,.114),(.316*k,-.093,1.158,.106,.1),(.32*k,-.091,1.135,.098,.091)],'F1B95D',9)
        s.skin("Back")
    for k,suffix in ((1,'L'),(-1,'R')):
        arm='Arm_'+suffix; fore='Elbow_'+suffix; hand='Wrist_'+suffix
        leg='Thigh_'+suffix; shin='Knee_'+suffix; boot='Shoe_'+suffix
        s.joint(arm,(k*.243,-.082,1.293),(k*.346,-.052,.996),'Back')
        s.joint(fore,(k*.346,-.052,.996),(k*.403,-.2,.755),arm)
        s.joint(hand,(k*.403,-.2,.755),(k*.421,-.255,.606),fore)
        s.joint(leg,(k*.129,.066,.755),(k*.153,-.053,.497),'Pelvis')
        s.joint(shin,(k*.153,-.053,.497),(k*.151,.044,.159),leg)
        s.joint(boot,(k*.151,.044,.159),(k*.166,-.163,.09),shin)
        # Bind the elbow with soft overlap to avoid a hard crease
        s.skin(lambda j:arm if j<2 else {arm:.49,fore:.51} if j==2 else fore)
        s.sweep([(.287*k,-.09,1.207,.065,.069),(.331*k,-.071,1.058,.053,.058),
            (.345*k,-.05,.994,.055,.064,shade),(.37*k,-.115,.898,.067,.062),
            (.405*k,-.201,.735,.046,.044)],green,8)
        s.skin(hand)
        s.orb((k*.408,-.231,.685),(.072,.062,.105),green,8,5,(-22,0,-12*k))
        for index in range(3):
            off=(index-1)*.042
            z=.519+(index-1)**2*.027
            x=.413+off
            s.sweep([(k*x,-.23,.665,.026,.023),(k*(x+off*.22),-.252,.594,.025,.021),
                     (k*(x+off*.42),-.289,z,.021,.02),(k*(x+off*.42-.012),-.312,z+.005,.011,.014,shade)],green,6)
        s.sweep([(k*.374,-.261,.707,.031,.034),(k*.328,-.302,.654,.032,.029),
                 (k*.329,-.318,.61,.023,.022),(k*.342,-.314,.596,.013,.015)],green,6)
        s.skin(lambda j:leg if j>=4 else {leg:.48,shin:.52} if j==3 else shin)
        s.body([(.217,.086,.084,.027,k*.15),(.315,.106,.108,.003,k*.15),(.412,.105,.112,-.022,k*.154),
                (.499,.117,.127,-.048,k*.153,'805078'),(.575,.114,.119,-.013,k*.15),
                (.72,.107,.136,.069,k*.116),(.816,.084,.101,.064,k*.101)],cloth,10,.81)
        s.skin(shin)
        s.body([(.30,.114,.133,.003,k*.15,'372C4A'),(.32,.138,.141,0,k*.15),
                (.38,.128,.132,-.016,k*.151),(.393,.118,.119,-.018,k*.152,'AC697A')],trim,10,.77)
        if k==1:
            s.skin(lambda j:{shin:.5,leg:.5})
            s.orb((k*.165,-.161,.513),(.063,.021,.06),'BB744B',8,4,(0,-13,0),.34)
            for x in (-1,1):
                for i in (-1,0,1):
                    s.orb((.165+x*.052,-.178,.513+i*.036+x*.012),(.011,.005,.004),ivory,4,2,(0,-14,0))
        s.skin(boot)
        x=k*.155
        s.body([(.004,.158,.232,-.026,x,ink),(.033,.163,.238,-.026,x),
                (.062,.158,.232,-.026,x,'965D37')],'633E2B',12,.69)
        s.body([(.055,.155,.228,-.028,x,'805136'),(.104,.156,.23,-.027,x,'2C5D60'),
            (.148,.142,.209,-.024,x),(.17,.117,.152,.017,x),
            (.22,.096,.11,.042,x),(.27,.119,.119,.029,x),
            (.292,.114,.116,.024,x,'427472')],shoe,12,.80)
        s.body([(.25,.124,.131,.028,x),(.286,.13,.135,.026,x)],'366667',10,.75)
        # Clay on the toe cap just above the welt
        for sign in (-1,1):
            s.orb((x+sign*.058,-.246,.083),(.028,.014,.025),'AE7142',6,3,(0,0,sign*19))
    s.skin('Head')
    # One continuous tapered face with a prominent brow
    s.body([(1.492,.124,.105,-.264,0,shade),(1.558,.167,.15,-.252,0),
            (1.647,.225,.178,-.243,0),(1.73,.241,.179,-.233,0,'99C7A3'),
            (1.865,.249,.192,-.22,0),(1.975,.247,.189,-.195,0),
            (2.024,.171,.141,-.19,0),(2.033,.088,.071,-.182,0)],green,14,.77)
    s.skin('Jaw')
    s.body([(1.383,.074,.065,-.313,0,'7DA989'),(1.411,.106,.099,-.304,0),
            (1.527,.153,.124,-.299,0),(1.566,.169,.138,-.296,0)],green,10,.71)
    s.orb((0,-.428,1.579),(.153,.026,.071),dark,10,5,(0,0,0),.58)
    s.skin('Head')
    for k in (-1,1):
        s.orb((k*.265,-.202,1.751),(.088,.063,.089),green,9,5,(0,k*24,k*15))
        s.orb((k*.289,-.249,1.743),(.044,.018,.048),shade,7,4,(0,k*24,k*16))
        s.orb((k*.069,-.463,1.568),(.029,.021,.04),ivory,6,4,(0,k*9,k*8),.5)
        # recessed eye masks, cadmium-yellow eyeballs, pupils
        rot=(-4,k*8,k*14)
        s.orb((k*.112,-.401,1.808),(.104,.036,.113),shade,10,5,rot,.72)
        s.orb((k*.11,-.419,1.819),(.099,.045,.099),ink,10,6,rot,.76)
        s.orb((k*.11,-.452,1.824),(.069,.034,.065 if k<0 else .058),'FFCD31',10,5,rot,.76)
        s.orb((k*.103,-.484,1.821),(.014,.007,.023),ink,7,3,rot)
        # outer to inner, drooping arched eyebrows
        s.sweep([(k*.235,-.385,1.868,.009,.009),(k*.182,-.439,1.86,.038,.036),
                 (k*.101,-.455,1.897,.041,.045),(k*.054,-.448,1.931,.028,.043),
                 (k*.031,-.427,1.946,.012,.017)],'68A98F',7)
        s.sweep([(k*.024,-.454,1.653,.026,.023),(k*.084,-.472,1.67,.059,.063),
                 (k*.153,-.48,1.64,.061,.071),(k*.198,-.485,1.589,.046,.058),
                 (k*.25,-.496,1.581,.038,.035),(k*.283,-.493,1.615,.024,.023),
                 (k*.28,-.485,1.652,.012,.012),(k*.259,-.479,1.657,.004,.004)],whisker,8,label='whiskers')
        s.sweep([(k*.087,-.519,1.687,.009,.008),(k*.148,-.538,1.655,.01,.011),
                 (k*.188,-.536,1.61,.003,.003)],'65D2B0',5)
        s.sweep([(k*.219,-.29,1.96,.053,.059),(k*.232,-.296,1.859,.056,.048),
                 (k*.223,-.288,1.781,.035,.038),(k*.197,-.32,1.743,.005,.005)],hair,7)
    s.sweep([(0,-.409,1.856,.038,.033),(0,-.469,1.797,.064,.052),
             (0,-.53,1.755,.074,.075),(0,-.591,1.719,.062,.061),
             (0,-.625,1.702,.028,.034)],'ACD4A1',10,(1,0,0))
    s.body([(1.626,.091,.057,-.088,0),(1.809,.232,.112,-.108,0),
            (1.95,.258,.204,-.165,0),(2.01,.248,.202,-.17,0),(2.076,.19,.175,-.175,0),(2.12,.104,.083,-.18,0)],hair,11)
    for k in (-1,1):
        for j in range(3):
            y=-.34+j*.129;z=2.045-.024*j
            s.sweep([(0,y+.024,z,.068,.045),(.124*k,y,z-.016,.104,.082),
                     (.214*k,y-.005,z-.075,.081,.074),(.283*k,y,z-.099,.05,.044),
                     (.346*k,y+.028,z-.061,.006,.007)],'315E64' if j==0 else hair,7)
    s.sweep([(-.133,-.248,2.008,.056,.062),(-.012,-.279,2.087,.097,.057),
             (.115,-.313,2.049,.101,.067),(.21,-.293,2.037,.048,.036),
             (.26,-.26,2.098,.004,.005)],'37696B',7)
    s.leaf([(-.108,-.449,2.05,.016,.014),(-.187,-.42,2.122,.057,.032),
            (-.251,-.34,2.139,.038,.016),(-.307,-.328,2.17,.003,.003)],(.6,0,.79),'609B31','CAEB61',6)
    s.orb((-.13,-.452,2.051),(.046,.025,.046),copper,8,4)
    s.orb((-.13,-.471,2.051),(.029,.013,.029),peach,7,3)

def build(name,draw,sculpt_type=Sculpt):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=sculpt_type(); draw(s)
    print(name,sum(s.stats.values()),s.stats,flush=True)
    scene=bpy.context.scene
    scene.unit_settings.system='METRIC'
    scene.render.fps=30
    mesh=bpy.data.meshes.new(name+' • sculpt')
    mesh.from_pydata(s.v,[],s.faces)
    mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    assert not any(not e.is_manifold for e in bm.edges)
    bm.to_mesh(mesh);bm.free()
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    for f in mesh.polygons: f.use_smooth=True
    # Short-range occlusion in the vertex paint, in linear space
    tree=BVHTree.FromPolygons(s.v,[list(p.vertices) for p in mesh.polygons])
    paint=mesh.color_attributes.new(name="Daybreak",type='FLOAT_COLOR',domain='POINT')
    for v in mesh.vertices:
        normal=v.normal.normalized()
        if normal.length<.05: normal=V((0,0,1))
        tx=normal.orthogonal().normalized()
        ty=normal.cross(tx)
        occ=0.
        for j in range(24):
            r=sqrt((j+.5)/24); a=j*2.39996323
            direction=normal*sqrt(1-r*r)+tx*(cos(a)*r)+ty*(sin(a)*r)
            dist=tree.ray_cast(v.co+normal*.002,direction,.15)[3]
            if dist is not None: occ+=1-dist/.15
        paint.data[v.index].color=(*tint(s.c[v.index],(.97-.55*occ/24)*(.93+.07*normal.z)),1)
    mat=bpy.data.materials.new("Orchard")
    if not mat.node_tree: mat.use_nodes=True
    nodes=mat.node_tree.nodes
    color=nodes.new("ShaderNodeVertexColor");color.layer_name="Daybreak";color.location=(-470,200)
    mat.node_tree.links.new(color.outputs["Color"], nodes["Principled BSDF"].inputs["Base Color"])
    mesh.materials.append(mat)
    armature=bpy.data.armatures.new(name+' Bones')
    rig=bpy.data.objects.new("Rig",armature)
    scene.collection.objects.link(rig)
    rig.show_in_front=False;armature.display_type='STICK'
    bpy.context.view_layer.objects.active=rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    for key,(h,t,parent) in s.skeleton.items():
        b=armature.edit_bones.new(key);b.head=h;b.tail=t
        if parent: b.parent=armature.edit_bones[parent]
    bpy.ops.object.mode_set(mode='OBJECT')
    groups={key:obj.vertex_groups.new(name=key) for key in s.skeleton}
    for i,weights in enumerate(s.w):
        if isinstance(weights,str): weights={weights:1.}
        for tag,w in weights.items():groups[tag].add([i],w,"REPLACE")
    obj.parent=rig
    mod=obj.modifiers.new("Skin","ARMATURE");mod.object=rig
    bpy.context.view_layer.update()
    return scene,rig,obj

def animate(rig,name,plant_motion=None,pose_hook=None,dash_frames=0):
    rig.animation_data_create()
    basis={p.name:p.bone.matrix_local.to_quaternion() for p in rig.pose.bones}
    def pose(bone,x=0,y=0,z=0,shift=(0,0,0),scale=(1,1,1)):
        p=rig.pose.bones[bone]; r=basis[bone]
        p.rotation_mode='QUATERNION'
        p.rotation_quaternion=r.inverted() @ Euler(tuple(radians(v) for v in (x,y,z))).to_quaternion() @ r
        p.location=r.inverted() @ V(shift)
        p.scale=scale
    def smooth(a,b,t):
        x=clamp((t-a)/(b-a))
        return x*x*(3-2*x)
    lengths={'Idle':60,'Attack':21,'Death':30} if name=='Pod' or plant_motion else {'Idle':60,'Walk':28,'Attack':28,'Death':33}
    if plant_motion: lengths.update(getattr(plant_motion,'clips',{}))
    if dash_frames: lengths["Dash"]=dash_frames
    if pose_hook: lengths.update(getattr(pose_hook,'clips',{}))
    for clip,duration in lengths.items():
        a=bpy.data.actions.new(name=clip);a.use_fake_user=True
        rig.animation_data.action=a
        for frame in range(duration+1):
            t=frame/duration; w=t*tau
            for b in basis:pose(b)
            if plant_motion:
                plant_motion(name,pose,clip,t,w,smooth)
            elif name=='Pod':
                if clip=='Idle':
                    pose("Stalk",2*sin(w),3*sin(w),0,(0,0,.026*sin(w)))
                    pose("Crown",-3*sin(w),-2*sin(w),5*sin(w))
                    pose("Lip",2+2*sin(w))
                    pose("Tendril",5*sin(w),6*sin(w*2))
                elif clip=='Attack':
                    recoil=smooth(0,.15,t)-smooth(.15,.55,t)
                    snap=smooth(.14,.29,t)-smooth(.32,.83,t)
                    pose("Stalk",-19*recoil+6*snap,shift=(0,0,-.045*recoil))
                    pose("Crown",12*recoil-13*snap)
                    pose("Lip",24*recoil-6*snap+6*(smooth(.4,.6,t)-smooth(.61,.95,t)))
                    load=1-.992*(smooth(.11,.23,t)-smooth(.57,.98,t))
                    pose("Kernel",scale=(load,load,load))
                    pose("Tendril",-22*recoil+25*snap)
                else:
                    wilt=smooth(.08,.75,t)
                    pose("Stalk",13*wilt,58*wilt,0,(0,0,-.27*wilt))
                    pose("Crown",22*wilt,-17*wilt)
                    pose("Lip",24*wilt)
                    pose("Root",scale=(1-.92*smooth(.6,1,t),)*3)
            elif clip in ('Walk','Dash'):
                bob=sin(w)**2
                height=.691+.062*bob
                pose("Pelvis",shift=(.026*sin(w),0,height-.757))
                pose("Back",3+sin(2*w)*2,2*sin(w),6*cos(w))
                pose("Head",-3+2*sin(2*w+.8),-5*sin(w),-5*cos(w))
                for k,side in ((1,'L'),(-1,'R')):
                    u=(t+(0 if k==1 else .5))%1
                    moving=clamp((u-.5)*2)
                    stride=1.32*(28 if clip=='Dash' else duration)/30*.5
                    ankle=.044+stride*(u*2-.5 if u<.5 else .5-smooth(0,1,moving))
                    lift=.105*sin(pi*moving)**2
                    ay=ankle-.066; az=height-.159-lift
                    length=sqrt(ay*ay+az*az)
                    upper=sqrt(.119**2+.258**2); lower=sqrt(.097**2+.338**2)
                    def angle(a,b,c):
                        return acos(max(-1,min(1,(a*a+b*b-c*c)/(2*a*b))))
                    thigh=atan2(ay,az)-angle(length,upper,lower)-atan2(-.119,.258)
                    knee=pi-angle(upper,lower,length)-atan2(.097,.338)+atan2(-.119,.258)
                    pose('Thigh_'+side,thigh*180/pi)
                    pose('Knee_'+side,knee*180/pi)
                    pose('Shoe_'+side,-(thigh+knee)*180/pi+9*sin(tau*moving))
                    pose('Arm_'+side,24*k*cos(w),-k*5)
                    pose('Elbow_'+side,-8+8*k*cos(w-.4))
                    pose('Wrist_'+side,8*k*sin(w))
                pose('Jaw',3+3*sin(2*w))
            elif clip=='Attack':
                pull=smooth(0,.22,t)-smooth(.22,.45,t)
                reach=smooth(.2,.48,t)-smooth(.56,.99,t)
                pose('Pelvis',shift=(0,0,0))
                pose('Back',-14*pull+38*reach)
                pose('Head',9*pull-9*reach)
                pose('Jaw',27*(smooth(.08,.32,t)-smooth(.46,.52,t)))
                for k,side in ((1,'L'),(-1,'R')):
                    pose('Arm_'+side,-36*pull-(85+8*k)*reach, -6*k)
                    pose('Elbow_'+side,-31*pull-18*reach)
                    pose('Wrist_'+side,18*reach)
            elif clip=='Idle':
                pose('Back',3*sin(w),1.25*sin(w))
                pose('Head',-3*sin(w),-4,9*sin(w))
                pose('Jaw',4+4*sin(w))
                for k,side in ((1,'L'),(-1,'R')):
                    pose('Arm_'+side,-3*sin(w)+k*3)
                    pose('Elbow_'+side,4*sin(w-.4))
            elif clip=='Death':
                fall=smooth(.07,.82,t);bounce=sin(clamp((t-.8)/.2)*pi)
                pose("Root",-88*fall+4*bounce,0,-8*fall,(0,0,.194*fall+.03*bounce))
                pose('Back',-8*fall+13*bounce)
                pose('Head',-5*fall,9*fall)
                for k,side in ((1,'L'),(-1,'R')):
                    pose('Arm_'+side,-54*sin(pi*t),-k*(19*fall+24*sin(pi*t)))
                    pose('Thigh_'+side,-18*fall)
                    pose('Knee_'+side,31*fall)
            if pose_hook:
                pose_hook(rig,pose,clip,t,w,smooth)
            for p in rig.pose.bones:
                for prop in ['location','rotation_quaternion','scale']:
                    p.keyframe_insert(data_path=prop,frame=frame+1,group=p.name)
    rig.animation_data.action=bpy.data.actions["Idle"]

def deliver(name,fn,sculpt_type=Sculpt,plant_motion=None,finish=None,pose_hook=None,dash_frames=0,post_animate=None):
    scene,rig,obj=build(name,fn,sculpt_type)
    if finish: finish(obj)
    animate(rig,name,plant_motion,pose_hook,dash_frames)
    if post_animate: post_animate(scene,rig,obj)
    scene.frame_start=1; scene.frame_end=61
    scene.frame_set(1)
    bpy.context.view_layer.update()
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                space=area.spaces.active
                space.shading.type='SOLID';space.shading.color_type='VERTEX'
                space.overlay.show_overlays=False
                tall='Pelvis' in rig.pose.bones
                space.region_3d.view_location=(0,0,1 if tall else .75)
                space.region_3d.view_distance=3.9 if tall else 3.2
                space.region_3d.view_rotation=Euler((radians(83),0,radians(13))).to_quaternion()
                space.region_3d.view_perspective='ORTHO'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/(name+'.blend')),compress=True)
    bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')),object_types={'ARMATURE','MESH'},
        axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',
        add_leaf_bones=False, use_triangles=True, colors_type='SRGB',bake_anim=True,
        bake_anim_use_nla_strips=False,bake_anim_use_all_actions=True,bake_anim_simplify_factor=0.)
    print(name,len(obj.data.vertices),len(rig.pose.bones),[a.name for a in bpy.data.actions],flush=True)

if __name__=="__main__":
    deliver("Pod",pod)
    deliver("Gardener",gardener)
