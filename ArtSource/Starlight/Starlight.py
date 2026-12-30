"""Blender 5.3. Night roof gallery. Run with -- measure or a list of character names."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path[:0]=[str(here.parent),str(here.parent/'Daylight')]
import Characters as base
from DayCast import *
import MoonRoofPair as pair
import MoonRoofCast as garden
import Daylight as studio
from GalleryFall import fall

base.BASE=here
base.OUT=here.parents[1]/'Assets/Art/Starlight/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
herbs='Sparkcone Pomegranate Starleaf Parasol Lungwort'.split()
town='Riveter Signalman'.split()
sides=studio.sides
gold='FFC855'
teal='59EBCA'
umber='994523'
gilt='E99239'

def bead(s,p,r,c=gold):
    s.orb(p,(r,r,r),c,6,3)

def ring(s,pts,r,c,n=5,axis=(0,0,1)):
    tube(s,pts+[pts[0]],r,c,n,axis)

def curl(s,x,y,z,r,wire,col):
    ring(s,[(x+r*sin(tau*i/12),y,z+r*cos(tau*i/12)) for i in range(12)],wire,col,5,(0,1,0))

def face(s,x,y,z,b,iris,angry,mouth):
    if hero=='Lungwort':mouth=.023
    if hero=='Starleaf':mouth=.012
    if hero=='Parasol':mouth=.033
    if hero=='Pomegranate':mouth=.015
    studio.eye_face(s,x,y,z,b,iris,angry,mouth)
    if hero in ('Lungwort','Starleaf'):
        for k,side in sides:
            s.skin('Eye'+side+'Crown')
            for j in (0,1):
                tube(s,[(.193*k*b,y,z+.046*b),(.22*k*b,y+.018,z+.067*b),
                        ((.247+.009*j)*k*b,y+.032,z+(.08+.032*j)*b)],.008,'2F243B',5)
        s.skin('Crown')

pair.face=garden.face=face

class Nocturne(studio.Carve):
    """Keep campaign proportions. Bind secondary movements before refining each surface."""
    def __init__(self):
        studio.hero=hero
        super().__init__()
        self.bones_only=self.extra=False
        self.plant=hero in herbs
        self.costume=not self.plant
    def loft(self,loops,pigment,label='form'):
        if self.bones_only:return
        if self.extra:return super().loft(loops,pigment,label)
        old=self.bone
        points=[V(p) for row in loops for p in row]
        x,y,z=sum(points,V())/len(points)
        k,b=(1,'L') if x>0 else (-1,'R')
        if old=='Head':
            stout=hero=='Riveter'
            if label=='orb' and y<-.36 and 1.68<z<1.746:
                self.pin('Blink'+b,(k*.103,-.41 if stout else -.392,1.721 if stout else 1.706),old)
            if label=='tube' and len(loops)==4 and y<-.354 and 1.757<z<1.839:
                self.pin('Brow'+b,(k*.099,-.412,1.792),old)
            if label=='tube' and len(loops)==5 and abs(x)>.16:
                self.pin('Lock'+b,(.181*k,-.142,1.799),old)
        if hero=='Pomegranate' and old=='Root' and y<-.22:
            loops=[[(px,py,.68*pz) for px,py,pz in row] for row in loops]
        if hero=='Pomegranate' and old=='Sling' and label=='leaves':
            self.pin('Bud'+b,(.56*k,.118,1.211),old)
        if hero=='Sparkcone' and label=='scales':
            # Rolls at the top of the scale pick up the fuse colour.
            pigment=lambda i,j:tint(['30152A','4D1831','70213C','962434','FFBA35'][j],
                1.29 if i==0 else .7 if i==3 else .94)
        if hero=='Starleaf' and old=='Crown' and label=='leaves':
            self.pin('Calyx',(0,0,.837),old)
        if hero=='Lungwort' and old=='Root' and (label=='leaves' or label=='orb'):
            self.pin('Fan'+b,(.07*k,0,.09),'Root')
        super().loft(loops,pigment,label)
        self.skin(old)

def tip(s,p,d,width,c,shine):
    u=V(d)
    s.sweep([(*(V(p)+u*t),r*width,r*width,col) for t,r,col in
             [(0,.33,c),(.4,1,shine),(1,.053,c)]],c,5,(.13,1,.04))

def bright(s,p,r):
    bead(s,p,r,'FFF7C6')
    bead(s,V(p)+V((r*1.72,.002,r*.79)),.48*r,'FFE6AE')

def cone(s):
    # A thin hot inner lip at the point of each woody scale.
    for v,c,w,label,*_ in list(s.parts):
        if label!='scales':continue
        s.skin(w[0])
        tube(s,[v[2][1],v[3][1],v[4][0],v[3][-1],v[2][-1]],.009,'FF7823',4,(0,0,1))
        tube(s,[v[1][0],v[2][0],v[3][0]],.007,'C04137',4,(0,1,.13))
    s.skin('Sprig')
    for j in range(7):
        a=j*.239
        s.leaf([(r*-cos(a),.045+.106*sin(a)*r*3,1.074+r*sin(a),w,h)
            for r,w,h in [(.019,.007,.006),(.207,.034,.022),(.338,.031,.023),(.444,.004,.004)]],
            (0,1,.5),'145C61','ABCA85',6)
    s.skin('Fuse')
    tube(s,[(.029,-.039,1.115),(.055,-.038,1.243),(.118,-.043,1.368),
        (.197,-.054,1.416),(.251,-.06,1.402)],.007,'FFE45A',5)
    for i in range(7):
        a=tau*i/7
        p=(.222,-.064,1.35)
        s.pin('Spark'+str(i),p,'Fuse')
        tip(s,p,(sin(a)*.092,-.008,cos(a)*.088),.019,'FF661E','FFF86E')

def grenade(s):
    # A small secondary ring of recurved petals, seated below the smile.
    for k,b in sides:
        s.pin('Blush'+b,(k*.155,-.215,.24),'Crown')
        for j in range(2):
            s.leaf([(k*x,y+j*.13,z+.09*j,w,d) for x,y,z,w,d in
                  [(.026,-.337,.155,.019,.012),(.136,-.379,.218,.088,.028),
                   (.27,-.373,.295,.084,.048),(.406,-.304,.356,.072,.036),
                   (.495,-.249,.338,.039,.022),(.532,-.217,.294,.006,.004)]],
                  (-.45*k,.36,1),'9D132B','FF6936',8)
        s.skin('Sling')
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.53,.06,1.235,.01,.004),
               (.593,.015,1.282,.067,.028),(.712,-.033,1.351,.079,.031),
               (.81,-.043,1.336,.04,.019),(.855,-.056,1.285,.004,.002)]],
               (k*.21,-.19,1),'2D7924','AAD635',8)
        tube(s,[(.544*k,.0,1.238),(.521*k,-.025,1.307),(.503*k,-.009,1.396),
              (.569*k,.038,1.459),(.611*k,.064,1.428)],.014,'A4E02E',6)
        s.skin('Bud'+b)
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in
            [(.553,.105,1.224,.01,.007),(.592,-.031,1.343,.083,.029),
             (.637,-.079,1.472,.083,.032),(.669,-.085,1.555,.006,.003)]],
            (k,.12,0),'367316','C3E839',7)
    s.skin('Shot')
    # The cut is edged in pale pith. Bright dots mark the exposed seed cells.
    for sign in (-1,1):
        pts=[]
        for z,a,w,r in [(-.166,.35,.024,.316),(-.103,.415,.173,.354),(-.02,.542,.247,.362),
                         (.066,.708,.256,.351),(.141,.796,.189,.322),(.214,.925,.055,.262)]:
            ang=a+sign*(w+.036)
            pts.append((sin(ang)*(r+.021),.056-cos(ang)*(r+.021),1.43+z))
        tube(s,pts,.009,'FFCE77',5)
    for i in range(4):
        z=1.365+.072*i
        a=.49+.119*i
        r=[.375,.381,.369,.34][i]
        x,y=sin(a)*r,.056-cos(a)*r
        s.orb((x,y,z),(.031,.041,.039),'BC0930',7,4,(0,18,30))
        bead(s,(x+.024,y-.026,z+.012),.013,'FFCEAE')
    for i in range(7):
        a=-1.27+i*.219
        z=.028+.053*sin(i*1.41)
        r=.358-.095*z
        bead(s,(sin(a)*r,.056-cos(a)*r,1.426+z),.008,'FF6757')
    bright(s,(-.138,-.227,1.589),.024)
    s.skin('Sling')
    for j in range(10):
        a=tau*j/10
        tube(s,[(r*sin(a),.056-r*.896*cos(a),z+d*sin(a)**2) for r,z,d in
            [(.099,.988,.014),(.238,1.012,.045),(.365,1.088,.096),(.481,1.182,.16),(.529,1.232,.177)]],.008,'AEDC35',4,(1,.62,0))

def star(s):
    # Bright inner rim and a secondary, movable five-lobed skirt.
    for v,c,w,label,*_ in list(s.parts):
        if label=='bell':
            s.skin('Crown')
            ring(s,v[5],.011,'D0BAFF',4)
        if label=='scoop':
            s.skin('Sling')
            ring(s,v[5],.01,'FBFF89',4)
    for i in range(5):
        a=tau*(i+.5)/5
        s.pin('Flare'+str(i),(.2*sin(a),-.2*cos(a),.505),'Crown')
        s.leaf([(r*sin(a),-.03-r*cos(a),z,w,h) for r,z,w,h in
             [(.19,.57,.062,.015),(.331,.387,.173,.049),(.417,.323,.162,.062),
              (.503,.31,.123,.039),(.566,.339,.067,.027),(.59,.412,.009,.006)]],
             (cos(a),sin(a),0),'4C238A','CBA1FF',8)
    # A second, smaller star forms above the cup while charging.
    s.pin('Twin',(.154,-.076,1.479),'Sling')
    pts=[tau*i/20 for i in range(20)]
    profiles=[(.03,.068,'FFBE10'),(.87,.037,'FFA421'),(1,0,'FFDC23'),(.86,-.038,'FFF072'),(.11,-.073,'FFFFCE')]
    s.loft([[(.154+r*(.178+.081*cos(5*a))*sin(a),-.076+y,1.479+r*(.178+.081*cos(5*a))*cos(a))
            for a in pts] for r,y,c in profiles],lambda i,j:profiles[j][2],'star')
    bead(s,(.154,-.146,1.479),.028,'FFFFD4')
    s.skin('Shot')
    for j in range(5):
        a=tau*j/5
        bead(s,(.154+.163*sin(a),-.212,1.479+.163*cos(a)),.021,'FFFF9B')
    s.skin('Crown')
    for k,b in sides:
        for i in range(4):
            x=.248+i*.022
            z=.489+.04*(i%2)
            y=-.041-sqrt(.426**2-x*x)
            bead(s,(k*x,y,z),.012,'BBF6FF')

def parasol(s):
    # The ribs follow the same scallops on both sides of the stretched membrane.
    v=next(v for v,c,w,l,*_ in s.parts if l=='canopy')
    s.skin('Canopy')
    for j in range(10):
        i=5*j
        tube(s,[v[10][i],v[9][i],v[8][i],v[7][i],v[6][i]],.013,'ABD839',5,(0,0,1))
        a=tau*(j+.5)/10
        p=v[6][i+2].lerp(v[6][i+3],.5)
        s.pin('Pearl'+str(j),p,'Canopy')
        s.sweep([(*(p+V((sin(a)*d,-cos(a)*d,h))),r,r,c) for d,h,r,c in
           [(0,.014,.012,'7ECD61'),(.003,-.017,.014,'5ABF9B'),(.007,-.042,.029,'44BDCF'),
            (.009,-.062,.018,'A2FFE8'),(.009,-.069,.004,'E4FFF0')]],'A7F2CA',6)
        bead(s,p+V((.012,-.024,-.042)),.009,'FEFFF1')
        s.skin('Canopy')
    ring(s,v[6],.009,'E6FF82',4)
    for k,b in sides:
        s.skin('Hull_'+b)
        for j in (0,1):
            s.leaf([(k*x*(1-.114*j),y+.147*j,z+.106*j,w,h) for x,y,z,w,h in
               [(.036,-.372,.058,.04,.019),(.209,-.382,.093,.092,.043),
                (.389,-.312,.164,.099,.056),(.554,-.177,.28,.081,.034),
                (.616,.056,.383,.005,.006)]],(-.31*k,.53,.78),'053D49','4AB281',7)
    # A petal at the seam joins the two halves of the wrap.
    s.skin('Stalk')
    for k,b in sides:
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(-.019,-.332,.042,.022,.008),
            (.108,-.417,.104,.099,.034),(.26,-.39,.186,.101,.034),
            (.382,-.319,.246,.074,.025),(.452,-.241,.338,.009,.005)]],
            (-.44*k,.07,.87),'044157','2D998B',8)
    s.skin('Dew')
    ring(s,[(.142*sin(tau*i/18),.032-.142*cos(tau*i/18),1.467) for i in range(18)],.009,'B3FFFF')
    bright(s,(.067,-.058,1.545),.013)

def lungwort(s):
    # Pale rolled hems and round pollen grains at the four flower mouths.
    for v,c,w,l,*_ in list(s.parts):
        if l!='bells':continue
        s.skin(w[0])
        ring(s,v[2],.009,'F1B3F9',4)
        for j in range(0,15,3):
            tube(s,[v[6][j],v[5][j],v[4][j],v[2][j]],.008,'FF9EC6',4,(1,.3,0))
    for k,b in sides:
        s.pin('Bud'+b,(.026*k,.045,.852),'Crown')
        tube(s,[(.026*k,.045,.852),(.046*k,.128,1.132),(.188*k,.126,1.183),(.225*k,.075,1.124)],
            .019,'80B73B',6)
        s.orb((.225*k,.075,1.081),(.053,.056,.095),'F55F82',8,5,(0,-11*k,0))
        s.skin('Crown')
        for i in range(3):
            bead(s,(k*(.222+.023*i),-.339+.018*i,.469+.022*(i%2)),.013,'E26A1D')
    s.skin('Crown')
    for k,b in sides:
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.025,-.025,.84,.019,.012),
            (.072,-.085,.942,.061,.022),(.099,-.155,1.028,.057,.024),
            (.171,-.161,1.056,.009,.006)]],(1,-.28*k,0),'41792D','CBEA36',7)
    s.skin('Nectar')
    bright(s,(.727,-.067,.649),.012)

def lenses(s):
    for k,b in sides:
        s.skin('Blink'+b)
        if hero=='Riveter':
            bright(s,(.079*k,-.465,1.73),.009)
        else:
            bright(s,(.066*k,-.445,1.732),.008)
        s.skin('Brow'+b)
        y,z=(-.496,1.844) if hero=='Riveter' else (-.464,1.841)
        tube(s,[(.035*k,y+.025,z),(.066*k,y,z-.003),(.14*k,y+.028,z-.047),
             (.194*k,y+.077,z-.071)],.008,'51667B',4)

def riveter(s):
    s.skin('Head')
    for i in range(18):
        a=tau*i/18
        tube(s,[(r*sin(a)+x,y-r*.862*cos(a),z) for r,x,y,z in
             [(.264,0,-.17,1.967),(.247,0,-.167,2.016),(.199,-.026,-.134,2.109),
              (.056,-.046,-.105,2.147)]],.008,'FE8434' if i%2 else '9F3619',5)
        if cos(a)<.46:
            tube(s,[(r*sin(a),y-r*.856*cos(a),z) for r,y,z in
                [(.287,-.178,1.891),(.289,-.181,1.942),(.26,-.167,1.973)]],.011,'FF9244',5)
    for k,b in sides:
        s.skin('Head')
        # Brass bezels and retaining screws around convex blue lenses.
        def rim(a,r):
            return (.131*k+r*sin(a),-.496+.306*r*(sin(a)*k+cos(a)),1.936+r*cos(a))
        ring(s,[rim(tau*j/18,.094) for j in range(18)],.011,gold,5,(0,1,0))
        for j in range(6):bead(s,rim(tau*j/6,.106),.013,'FCB140')
        s.orb((.13*k+.021,-.51,1.938),(.018,.012,.014),'A7E9FF',6,3)
        s.skin('Back')
        ring(s,[(k*x,y,z) for x,y,z in [(.15,-.297,1.232),(.219,-.267,1.249),
            (.232,-.223,1.312),(.17,-.239,1.296)]],.013,'FEBD4F',5,(0,1,0))
        for i in range(5):bead(s,(k*(.255-.008*i),-.263-.01*i,.738+.041*i),.008,'FFC882')
        s.skin('Thigh_'+b)
        s.orb((.282*k,.004,.603),(.054,.128,.094),'28354A',8,4,p=.44)
        s.orb((.298*k,.002,.654),(.051,.125,.043),'456481',7,4,(0,0,0),.55)
        bead(s,(.351*k,.008,.648),.018,gilt)
        s.skin('Shoe_'+b)
        for j in range(3):
            tube(s,[(k*.15+x,-.179+.034*j,.168+.025*j+.009*(x==0)) for x in (-.072,0,.074)],.009,'E29B59',5)
        s.skin('Press')
        for i in range(3):
            tube(s,[(k*x,y,.997-.062*i) for x,y in [(.11,-.591),(.165,-.614),(.223,-.604)]],.005,'E38F4A',4)
        s.skin('Wrist_'+b)
        for i in range(3):bead(s,(k*(.414-.027*i),-.325-.025*i,1.064+.017*i),.016,'F1B44C')
    s.skin('Back')
    for k,b in sides:
        # Doubled-over collar, punch marks along each strap.
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.137,-.122,1.402,.02,.01),
            (.126,-.214,1.353,.062,.025),(.07,-.281,1.301,.061,.026),
            (.142,-.297,1.252,.012,.007)]],(k*.873,-.19,.47),'2D415E','7890AC',7)
        tube(s,[(k*.202,-.234,1.327),(k*.221,-.096,1.39),(k*.24,.084,1.345)],
             .007,'E39B45',4,(1,0,0))
    s.skin('Press')
    tube(s,[(-.102,-.615,1.052),(-.102,-.615,1.104),(-.08,-.615,1.134),(.117,-.615,1.134)],
         .009,'FFF1A4',5)
    for i in range(3):
        s.skin('Plate'+str(i))
        z=1.367-i*.063
        y=.326+i*.081
        ring(s,[(.116*sin(tau*j/4),y+.04,z+.144*cos(tau*j/4)) for j in range(4)],.012,'F7BB4D',6,(0,1,0))
        s.orb((0,y+.045,z),(.049,.021,.051),'57F8DF',7,4)
        for k,b in sides:
            tube(s,[(k*x,y+.037-.53*x*x,z+h) for x,h in [(.05,.178),(.197,.155),(.233,.102),
                 (.251,.046)]],.01,'4FC9BC',4)
    s.skin('Punch')
    for j in range(3):
        s.body([(h,.047,.047,-.541,.048,c) for h,c in [(1.095+j*.03,'6D361E'),
            (1.107+j*.03,'F2B84A')]],'FABC50',8)
    for i in range(5):
        p=(.048,-.617,1.021)
        s.pin('Glint'+str(i),p,'Press')
        a=tau*i/5
        tip(s,p,(sin(a)*.12,-.033,cos(a)*.12),.019,'FF7C15','FFFAB2')

def signal(s):
    s.skin('Cap')
    def edge(a,r,z,y):
        return (r*sin(a),y-r*.887*cos(a),z+.234*r*sin(a))
    for r,z,y,c in [(.321,2.091,-.166,'786E8D'),(.254,1.93,-.169,'F79B37'),(.249,1.872,-.175,'F45C38')]:
        ring(s,[edge(tau*i/24,r,z,y) for i in range(24)],.009,c)
    curl(s,.026,-.472,1.988,.045,.008,'D87325')
    bead(s,(.026,-.48,1.988),.022,'F2662C')
    tube(s,[(.237*sin(a),-.345-.176*cos(a),1.871+.044*sin(a)-.014*cos(a))
         for a in [j*.147 for j in range(-10,11)]],.009,'A08368',5,(0,0,1))
    for k,b in sides:
        s.skin('Cap')
        for j in range(3):
            tube(s,[(k*x+.026,-.431+.022*i,2.007+.234*k*x-.016*j+.009*i)
                    for i,x in enumerate([.067,.107,.136-.011*j])],.007,'EE9B36',5)
        s.skin('Lock'+b)
        for j in range(2):
            s.sweep([(x*k,y+.067*j,z-.032*j,r,r,c) for x,y,z,r,c in
               [(.165,-.126,1.724,.04,'A497AC'),(.229,-.085,1.642,.066,'EDE7E7'),
                (.241,-.102,1.559,.04,'A3B1C3'),(.201,-.168,1.542,.025,'ECF3EE'),
                (.172,-.15,1.58,.005,'F3F4DE')]],'D3D7E1',6)
        s.skin('Arm_'+b)
        s.orb((k*.252,-.075,1.356),(.108,.105,.034),'953039',8,4,(0,k*17,0),.6)
        for j in range(4):
            x=.24+.026*j
            tube(s,[(k*x,-.166,1.351-.009*j),(k*(x+.011),-.169,1.314-.013*j)],
                 .008,gold,5)
        s.skin('Back')
        for x,y,z in [(.101,-.173,.883),(.064,-.208,1.014),(.079,-.251,1.124)]:
            bead(s,(k*x,y,z),.016,'FEB54A')
        s.pin('Tail'+b,(.109*k,.124,.944),'Back')
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.091,.118,1.07,.043,.027),
             (.116,.172,.907,.084,.033),(.17,.206,.761,.092,.041),
             (.221,.223,.62,.045,.02),(.247,.246,.541,.006,.003)]],(k,0,.33),'352641','86455B',8)
        # Roll the lower breeches over each knee. Attach the front seam to
        # the shin so the trouser cuff bends onto the floor when kneeling.
        s.skin('Knee_'+b)
        x=.153*k
        s.orb((x,-.096,.454),(.077,.059,.062),'AC5627',8,5,p=.8)
        s.orb((x,-.143,.451),(.044,.018,.042),'EEA23B',7,4,p=.65)
        bead(s,(x,-.16,.45),.012,'FFDA81')
        s.skin('Shoe_'+b)
        ring(s,[(k*.153+.068*sin(tau*j/10),.043-.086*cos(tau*j/10),.204) for j in range(10)],
            .008,'C15D39')
    s.skin('Whistle')
    tube(s,[(0,-.251,.897),(0,-.251,.918)],.026,'D57D23',7)
    curl(s,0,-.27,1.048,.029,.008,gold)
    s.skin('Paddle')
    tube(s,[(-.438,-.425,.885),(-.438,-.425,.912)],.049,'82452C',8)
    s.skin('Beacon')
    curl(s,-.438,-.474,1.33,.142,.009,'FFDD86')
    s.pin('Lens',(-.438,-.487,1.33),'Beacon')
    s.orb((-.438,-.493,1.33),(.091,.021,.091),'FF6E24',10,5)
    bright(s,(-.465,-.512,1.367),.018)
    for i in range(8):
        a=tau*i/8
        tip(s,(-.438+.033*sin(a),-.512,1.33+.033*cos(a)),(.057*sin(a),-.002,.057*cos(a)),.009,'FFAE26','FFF496')

def sculpt(s):
    {'Sparkcone':garden.sparkcone,'Pomegranate':pair.pomegranate,'Starleaf':garden.starleaf,
     'Parasol':garden.parasol,'Lungwort':garden.lungwort,'Riveter':pair.riveter,'Signalman':garden.signalman}[hero](s)
    s.extra=True
    if hero in town:lenses(s)
    {'Sparkcone':cone,'Pomegranate':grenade,'Starleaf':star,'Parasol':parasol,
        'Lungwort':lungwort,'Riveter':riveter,'Signalman':signal}[hero](s)
    return s.finish()

def bloom(rig,pose,clip,t,w,ease):
    idle=clip=='Idle'
    attack=clip=='Attack'
    rest=sin(w) if idle else 0
    fade=ease(.03,.78,t) if clip=='Death' else 0
    draw=(ease(0,.307,t)-ease(.307,.51,t)) if attack else 0
    snap=(ease(.337,.511,t)-ease(.511,.742,t)) if attack else 0
    recover=(ease(.57,.74,t)-ease(.74,.97,t)) if attack else 0
    shut=ease(.639,.664,t)-ease(.672,.709,t) if idle else fade+.53*snap
    for k,b in sides:pose('Eye'+b+'Crown',scale=(1,1-.963*shut,1))
    if hero=='Sparkcone':
        burst=clip=='Burst'
        pop=ease(.565,.766,t) if burst else 0
        charge=ease(.016,.585,t) if burst else 0
        for i in range(7):
            a=tau*i/7
            # A full cycle disappears at the instant each ember returns to the fuse.
            u=(t*(4 if burst else 3)+i/7)%1
            r=u*(.211+.129*charge)+.303*pop
            size=.001+sin(u*pi)**1.5*(.73+.73*charge)
            pose('Spark'+str(i),y=-23*u,shift=(r*sin(a),-.069*u,r*cos(a)+.082*u),scale=(size,)*3)
        for i in range(6):
            echo=sin(2*w-i*.7)
            f=1+.022*echo+.03*draw+.123*charge+.543*pop
            pose('Scales'+str(i),x=2*echo+6*charge,z=(3*rest+12*charge*sin(6*w)+57*pop)*(-1)**i,scale=(f,1,f))
    elif hero=='Pomegranate':
        for k,b in sides:
            pose('Bud'+b,6*rest-17*draw+26*snap-12*recover,k*(6*rest+9*snap))
            pose('Blush'+b,4*rest+6*draw,k*(7*draw-15*snap+6*recover))
        if attack:
            # Release at the sling's highest angular speed. Hide only after it clears both tips.
            u=ease(.419,.676,t)*(1-ease(.68,.748,t))
            gone=ease(.579,.671,t)-ease(.766,.986,t)
            pose('Shot',-116*u,18*u,23*u,shift=(0,-1.026*u,.836*sin(u*pi*.611)),scale=(1-.999*gone,)*3)
    elif hero=='Starleaf':
        charged=clip=='Charge'
        # Show a normal single shot and a separate charged double in the specials reel.
        time=t
        power=0
        if charged:
            power=ease(.01,.38,t)-ease(.55,.713,t)
            time=max(0,(t-.44)/.56)
            garden.toss(hero,pose,'Attack',time,tau*time,ease)
            pose('Crown',-7*power,0,9*sin(2*w)*power)
            snap=ease(.33,.51,time)-ease(.51,.74,time)
        pose('Calyx',8*rest+17*snap-9*recover,6*rest,22*power)
        for j in range(5):
            a=tau*(j+.5)/5
            n=5*sin(w+a)+12*power+14*snap-25*fade
            pose('Flare'+str(j),n*cos(a),n*sin(a),6*sin(2*w+a))
        u=ease(.461,.693,time)*(1-ease(.696,.745,time)) if attack or charged else 0
        gone=ease(.607,.69,time)-ease(.77,.978,time) if attack or charged else 0
        pose('Shot',-42*u,6*rest+85*power+172*u,shift=(.074*power,-.93*u,.1*power+.76*sin(u*pi*.596)),
             scale=((1-.999*gone)*(1+.12*power),)*3)
        # Keep the second star inside the cup whenever the charged shot is inactive.
        v=ease(.549,.796,time)*(1-ease(.796,.884,time)) if charged else 0
        size=.001+(ease(.126,.368,t)-ease(.716,.798,time) if charged else 0)
        pose('Twin',-14*v,-187*power-167*v,0,(-.454*power-.334*v,-.147*power-1.128*v,
             .24*power+.829*sin(v*pi*.566)),(size,)*3)
    elif hero=='Parasol':
        spread=clip=='Open'
        lift=ease(.218,.498,t)-ease(.829,1,t) if spread else 0
        flick=ease(.59,.66,t)-ease(.671,.874,t) if spread else 0
        for j in range(10):
            a=tau*(j+.5)/10
            delay=.024*cos(a)
            drip=(ease(.623+delay,.937+delay,t) if spread else 0)
            s=.998-.99*(ease(.78,.932,t)-ease(.937,1,t)) if spread else 1+.185*sin(w+a)
            pose('Pearl'+str(j),8*rest+17*flick,7*sin(w+a),
                shift=(.088*drip*sin(a),-.088*drip*cos(a),-.447*drip*(1-ease(.904,.94,t))),scale=(s,)*3)
        pose('Dew',7*rest,shift=(0,0,.135*(ease(.632,.713,t)-ease(.713,.876,t)) if spread else 0),
             scale=(1-.219*lift,1+.33*lift-.47*flick,1-.219*lift))
    elif hero=='Lungwort':
        for k,b in sides:
            pose('Bud'+b,11*sin(2*w)+11*snap,-k*(5*rest-17*draw+13*recover))
            pose('Fan'+b,2*rest-3*draw,k*(3*rest-5*draw+7*snap-3*recover))
        if attack:
            drip=ease(.485,.806,t)*(1-ease(.806,.859,t))
            size=1+.25*draw-.999*(ease(.732,.806,t)-ease(.854,1,t))
            pose('Nectar',shift=(.047*drip,-.126*drip,-.414*drip),
                 scale=(size*.944,size*(1+.321*snap),size*.944))

def act(rig,pose,clip,t,w,ease):
    if clip=='Death':return
    idle=clip=='Idle'
    walk=clip=='Walk'
    attack=clip=='Attack'
    rivet=clip.startswith('Rivet')
    whistle=clip=='Whistle'
    shut=ease(.521,.558,t)-ease(.573,.611,t) if idle else 0
    wind=sin(w*2) if walk else sin(w)
    pulse=(ease(.585,.655,t)-ease(.663,.806,t)) if rivet else 0
    call=(ease(.314,.483,t)-ease(.66,.813,t)) if whistle else 0
    bite=sin(pi*t)**2 if attack else 0
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.968*shut-.67*pulse,1))
        pose('Brow'+b,-6*call,k*(5*wind-5*pulse+8*bite),shift=(0,0,.01*wind+.016*call))
    if hero=='Riveter':
        pair.work(rig,pose,clip,t,w,ease)
        if idle:
            pose('Head',-3+4*sin(2*w),3*wind,10*sin(w)*cos(w))
            pose('Press',3*wind,shift=(0,-.013*wind,.013*sin(2*w)))
            pose('Punch',shift=(0,0,-.026*(ease(.215,.293,t)-ease(.304,.43,t))))
        if walk:pose('Press',3*wind,0,-1.6*cos(w),shift=(0,0,.015*wind))
        for i in range(5):
            a=tau*i/5
            u=ease(.618,.79,t) if rivet else 0
            r=.28*u
            pose('Glint'+str(i),shift=(r*sin(a),-.311*u,r*cos(a)),scale=(.001+.79*sin(pi*u),)*3)
        if rivet:
            # Turn the enamel side outwards as the plate travels around the shoulder.
            # The middle of its path stays outside the sleeve and both hands.
            i=3-int(clip[-1])
            u=ease(.06,.573,t)
            y=.326+i*.081
            z=1.367-i*.063
            pose('Plate'+str(i),-6*sin(pi*u),-14*sin(pi*u),-180*u,
                (.809*sin(pi*u),(-.761-y)*u,.228*sin(pi*u)+(1.096-z)*u),
                (1-.999*ease(.654,.692,t),)*3)
            pose('Jaw',9*pulse)
            pose('Punch',shift=(0,0,-.042*pulse+.013*(ease(.659,.716,t)-ease(.716,.793,t))))
    else:
        # Turn the mouthpiece towards the lips. Carry the grip in the same
        # direction in back space, converting it to the forearm's local axes.
        arm=Quaternion()
        offset=V((-.061,.028,.009))*call
        def follow(bone,x=0,y=0,z=0,shift=(0,0,0),scale=(1,1,1)):
            nonlocal arm
            if bone in ('Arm_L','Elbow_L'):
                arm=arm @ Euler(tuple(radians(a) for a in (x,y,z))).to_quaternion()
            if bone=='Whistle':
                shift=V(shift)+offset
                x+=16*call
            if bone=='Wrist_L':shift=V(shift)+arm.inverted() @ (offset*.69)
            pose(bone,x,y,z,shift,scale)
        garden.conduct(rig,follow if whistle else pose,clip,t,w,ease)
        if idle:pose('Head',-3+3*cos(w),7*wind,-11*sin(w))
        if walk:pose('Cap',3*wind,3*sin(w))
        for k,b in sides:
            pose('Lock'+b,4*wind-8*bite+6*call,k*(4*sin(2*w)+9*call))
            pose('Tail'+b,5+7*wind+18*bite+9*call,k*(6*sin(w)+9*call))
        flash=call*(.5+.5*cos(w*5))
        pose('Lens',0,35*sin(2*w),0,scale=(1+.32*flash,1+.32*flash,1+.42*flash))
        pose('Beacon',scale=(1+.092*flash,)*3)

def settle(scene,rig,obj):
    if hero in town:fall(scene,rig,obj)
    root=rig.pose.bones['Root']
    up=root.bone.matrix_local.to_quaternion().inverted() @ V((0,0,1))
    for clip in bpy.data.actions:
        if hero in town and clip.name=="Death":continue
        rig.animation_data.action=clip
        keys=[]
        meshes=[o for o in scene.objects if o.type=='MESH']
        for f in range(1,int(clip.frame_range[1])+1):
            scene.frame_set(f)
            deps=bpy.context.evaluated_depsgraph_get()
            z=min(v.co.z for o in meshes for v in o.evaluated_get(deps).data.vertices)
            keys.append(root.location.copy()-up*z)
        for f,v in enumerate(keys,1):
            root.location=v
            root.keyframe_insert(data_path='location',frame=f,group='Root')
    rig.animation_data.action=bpy.data.actions['Idle']
    scene.frame_set(1)


def make(name):
    if name in herbs:
        j=herbs.index(name)
        bloom.clips={'Idle':(94,117,129,109,112)[j],'Attack':(30,48,42,37,46)[j],'Death':35}
        if name=='Starleaf':bloom.clips['Charge']=76
        motion=(garden.ignite,pair.hurl,garden.toss,garden.shelter,garden.nectar)[j]
        deliver(name,sculpt,Nocturne,plant_motion=motion,pose_hook=bloom,post_animate=settle)
    else:
        j=town.index(name)
        act.clips=dict((pair.work,garden.conduct)[j].clips,Idle=(113,98)[j],Walk=(34,31)[j],Attack=(37,35)[j])
        deliver(name,sculpt,Nocturne,pose_hook=act,post_animate=settle)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in herbs+town if n in args] or herbs+town:
        if 'measure' in args:print(hero,sculpt(Nocturne()),flush=True)
        else:make(hero)
