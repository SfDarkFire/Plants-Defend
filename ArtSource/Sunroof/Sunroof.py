"""Blender 5.3. Day roof gallery. Run with -- measure or a list of character names."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path[:0]=[str(here.parent),str(here.parent/'Daylight')]
import Characters as base
from DayCast import *
import RoofPair as pair
import RoofPlants as garden
import RoofCrew as crew
import Daylight as studio
from GalleryFall import fall

base.BASE=here
base.OUT=here.parents[1]/'Assets/Art/Sunroof/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
herbs='Rowan ResinPine Houseleek Thistle Firepoppy'.split()
town='Roofer Sweep Stovemaker'.split()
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
    # Fit the mouth to the cheek section rather than the eye plane.
    if hero=='Houseleek':
        z+=.032
        b=.846
        mouth=.017
    elif hero=='Firepoppy':
        z+=.084
        y-=.047
        mouth=.002
    elif hero=='ResinPine':
        z+=.018
        mouth=.022
    studio.eye_face(s,x,y,z,b,iris,angry,mouth)

pair.face=garden.face=face

class Ridge(studio.Carve):
    """Keep the original proportions, replacing rigid assemblies with hinged groups."""
    def __init__(self):
        studio.hero=hero
        super().__init__()
        self.plant=hero in herbs
        self.costume=not self.plant
        self.bones_only=self.extra=self.dressed=False
        self.petals=0
    def loft(self,loops,pigment,label='form'):
        if self.bones_only:return
        if self.extra:return super().loft(loops,pigment,label)
        old=self.bone
        if hero=='Sweep' and not self.dressed:
            # Tailcoat recolours just the walker's base layer.
            if str(old).startswith('Shoe'):return
            if str(old).split('_')[0] in ('Arm','Elbow','Knee','Thigh'):
                palette={'Arm':['562D4C','683F5B','562D4C','282332'],
                         'Thigh':['282332','433745','282332','282332'],
                         'Knee':['BF3528','FF5432','BF3528','282332','503F46','282332','282332'],
                         'Elbow':['562D4C','673351','562D4C','282332','633550']}
                pigment=lambda i,j:palette[old.split('_')[0]][j]
        pts=[V(p) for row in loops for p in row]
        x,y,z=sum(pts,V())/len(pts)
        k,side=(1,'L') if x>0 else (-1,'R')
        if hero=='Firepoppy' and old=='Crown':
            if label=='orb' and len(loops[0])==15:
                loops=[[V(p)+V((0,-.045,.078)) for p in row] for row in loops]
            if label=='form' and self.petals==0:
                # The lower petal cups the chin, above the basal rosette.
                loops=[[(x,y,z+.142*j/5) for x,y,z in row] for j,row in enumerate(loops)]
            if label=='form' and self.petals in (1,6):
                loops=[[(x*1.12,y+.043*j/5,z+.02*j/5) for x,y,z in row] for j,row in enumerate(loops)]
        if hero=='Thistle' and old=='Plume' and label=='leaves':
            loops=[[(x*1.08,y*1.08,z+.063*(j/4)**2) for x,y,z in row] for j,row in enumerate(loops)]
        if old=='Head':
            if hero=='Stovemaker':
                if label=='orb' and y<-.788 and 3.17<z<3.22:self.pin('Blink'+side,(.16*k,-.8,3.193),old)
                if label=='tube' and len(loops)==4 and z>3.25:self.pin('Brow'+side,(.16*k,-.8,3.3),old)
            else:
                if label=='orb' and 1.718<z<1.764 and y<-.33:self.pin('Blink'+side,(.102*k,-.38,1.741),old)
                if label=='tube' and len(loops)==4 and 1.777<z<1.85 and y<-.307:self.pin('Brow'+side,(.086*k,-.4,1.827),old)
                if hero=='Roofer' and label=='tube' and len(loops)==6 and y<-.38:self.pin('Curl'+side,(k*.023,-.46,1.59),old)
        if hero=='Stovemaker':
            if label=='form' and str(old).startswith('Arm'):
                # Tight colour transitions at each warp and weft stripe.
                def sample(row,f):
                    i=int(f)
                    return V(row[i]).lerp(V(row[(i+1)%10]),f-i)
                dense=[[sample(row,i+d) for i in range(10) for d in (.0,.84)] for row in loops]
                loops=[]
                for prev,nxt in zip(dense,dense[1:]):
                    loops.extend([prev,[a.lerp(b,.8) for a,b in zip(prev,nxt)]])
                loops.append(dense[-1])
                pigment=lambda i,j:('8F231F','DB492B','FF9360')[(i//2)%2+(j//2)%2]
            if old=='Grille':loops=[[V(p)+V((0,-.041,0)) for p in row] for row in loops]
            if old=='Jaw' and label=='tube' and len(loops) in (7,2) and z<2.8:
                self.pin('Plait'+side,(.32*k,-.63,2.95),'Jaw')
        if hero=='ResinPine' and old=='Crown':
            if label=='leaves':self.pin('Bough'+side,(k*.09,0,.61),old)
            if abs(x)>.264 and y<-.29 and z<.38:self.pin('Sap'+side,(k*.3,-.316,.362),old)
        if hero=='Houseleek' and old=='Crown' and label=='tube' and len(loops)==6 and len(loops[0])==9:
            self.pin('Rosette' if z<.383 else 'Heart',(0,0,.23),old)
        if hero=='Firepoppy' and old=='Crown' and label=='form' and len(loops)==6:
            self.pin('Petal'+str(self.petals),sum(pts[:12],V())/12,old)
            self.petals+=1
        super().loft(loops,pigment,label)
        self.skin(old)

def ribs(s):
    # Fine raised midribs; each one follows its blade through the opening motion.
    for v,c,w,label,*_ in list(s.parts):
        if not isinstance(w[0],str):continue
        s.skin(w[0])
        if label=='leaves' and len(v)>=4:
            if w[0].startswith('Frond'):
                mid=[sum(row,V())/len(row) for row in v]
                tube(s,[(p.x,p.y-.027,p.z) for p in mid[1:]],.006,'DBED73',4,(0,1,0))
                continue
            if (v[-1][0]-v[0][0]).length<.19:continue
            pts=[row[0] for row in v[1:]]
            color='F893EF' if w[0]=='Plume' else 'B3D14C' if hero!='ResinPine' else '8DC577'
            tube(s,pts,.006,color,4,(1,.37,.03))
        elif w[0].startswith(('Rosette','Guard','Heart')) and len(v)==6:
            for i in [2,7]:
                pts=[row[i] for row in v[2:]]
                tube(s,pts,.008,'FFCD59' if pts[-1].z>.586 else 'EC9486',4,(0,0,1))
        elif w[0].startswith('Petal'):
            tube(s,[v[-1][i] for i in range(-3,4)],.012,'FFAE51',5,(0,0,1))
            for i in (-2,0,2):
                tube(s,[row[i] for row in v[1:]],.008,'FE752B',4,(1,0,.4))

def rowan(s):
    for j,(x,y,z) in enumerate([(0,.104,1.56),(-.144,-.042,1.38),(.144,-.042,1.38)]):
        s.skin('Berry'+str(j))
        for i in range(5):
            a=tau*i/5
            s.sweep([(x+sin(a)*r,y-cos(a)*r,z+h,w,w*.6) for r,h,w in
                [(0,.143,.014),(.03,.151,.02),(.062,.135,.003)]],'852023',5,(cos(a),sin(a),0))
        bead(s,(x+.061,y-.121,z+.065),.018,'FFDED1')
        bead(s,(x+.031,y-.133,z+.057),.008,'FFCC98')
    # Arch a second, smaller set of leaflets behind the berries.
    for k,b in sides:
        s.skin('Frond_'+b)
        for i in range(3):
            s.leaf([(k*(.252+.109*i+r),.131-.077*r,.229+.079*i+z,w,h) for r,z,w,h in
                 [(0,0,.006,.003),(.019,.094,.049,.024),(.005,.195,.055,.026),
                  (-.028,.24,.028,.012),(-.053,.268,.003,.003)]],
                 (1,-.12*k,0),'227634','A5D631',7)
    s.skin('Spring')
    for j in range(8):
        a=tau*j/8
        bead(s,(-.289+.073*sin(a),.425-.078*cos(a),.81+.035*sin(a)+.03*cos(a)),.016,gold)

def resin(s):
    # Suspended twig, amber meniscus, and the hanging drop from the pitching cup.
    # Upturned secondary whorls leave the amber cheeks uncovered.
    for j in range(13):
        a=tau*(j+.5)/13
        s.skin('Bough'+('L' if sin(a)>0 else 'R'))
        s.leaf([(r*sin(a),-r*cos(a),z+.146*max(cos(a),0)**3,w,h) for r,z,w,h in
            [(.041,.655,.025,.02),(.144,.588,.074,.037),(.314,.526,.104,.045),
             (.477,.472,.086,.031),(.572,.499,.038,.019),(.597,.543,.006,.004)]],
            (cos(a),sin(a),0),'103D42','80C461',6)
    s.skin('Shot')
    tube(s,[(-.095,-.157,1.26),(.018,-.179,1.327),(.09,-.129,1.417)],.011,'88521D',5)
    for i in range(4):
        for k,b in sides:
            x=-.067+.034*i
            tube(s,[(x,-.172,1.273+.028*i),(x+.046*k,-.174+.004*i,1.352+.024*i)],.009,'AC7816',4)
    for x,y,z,r in [(-.08,-.143,1.413,.025),(-.04,-.11,1.467,.013),(.11,-.16,1.314,.018)]:
        bead(s,(x,y,z),r,'FFF5AF')
    s.pin('Drip',(.328,-.114,1.236),'Sling')
    tube(s,[(.274,-.11,1.244),(.342,-.11,1.243),(.362,-.115,1.223),(.369,-.114,1.143)],.018,'FFAD16',6)
    garden.drop(s,.369,-.114,1.061,.193)

def thistle(s):
    s.skin('Shot')
    for j in range(9):
        a=tau*j/9
        s.sweep([(r*sin(a),-r*cos(a),z,w,w,c) for r,z,w,c in
           [(.116,1.56,.026,'89376D'),(.186,1.609,.029,'EC86D2'),(.235,1.659,.004,'FFF5B7')]],
           'A6539E',5,(cos(a),sin(a),0))
    s.skin('Plume')
    for j in range(7):
        a=tau*j/7
        s.sweep([(sin(a)*r,-cos(a)*r,z,w,h,c) for r,z,w,h,c in
            [(.074,.676,.038,.025,'B624B5'),(.095,.848,.067,.039,'EF61CE'),
             (.154,.942,.041,.018,'FFACEF'),(.198,.943,.004,.004,'FFD3EC')]],
            'AA379A',6,(cos(a),sin(a),0))

def houseleek(s):
    s.skin('Crown')
    for k,b in sides:
        for i in range(3):
            bead(s,(k*(.193+.013*i),-.54+.011*i,.183+.02*(i%2)),.011,'629446')
    s.pin('Bud',(0,0,.46),'Crown')
    for j in range(9):
        a=tau*j/9
        tube(s,[(0,0,.483),(.082*sin(a),-.082*cos(a),.64),(.067*sin(a),-.067*cos(a),.69+.02*(j%2))],.011,'ED8329',5,(1,0,0))
        bead(s,(.067*sin(a),-.067*cos(a),.69+.02*(j%2)),.031,'FFE66D')
    s.orb((0,0,.665),(.067,.067,.106),'FFAA30',9,5)

def poppy(s):
    # Anthers scatter outwards in a fan independently of the corolla.
    s.pin('Pollen',(0,-.18,.573),'Crown')
    for i in range(-5,6):
        a=i*.247
        x=.287*sin(a)
        z=.532+.233*cos(a)
        tube(s,[(x*.44,-.202,.562),(x*.76,-.28,z-.039),(x,-.258,z)],.009,'FFA434',5)
        s.orb((x,-.258,z),(.024,.024,.034),'FFE56D',6,3,(0,42*sin(a),0))
    s.skin('Shot')
    for j in range(9):
        a=tau*j/9
        bead(s,(.188*sin(a),-.188*cos(a),1.346),.026,'FFB53A')

def roofer(s):
    # Fired terracotta lips, hairline cracks, glazed edging and independent studs.
    for j in range(3):
        s.skin('Tile'+str(j))
        def surface(u,h,d):
            return (.318*u,-.625-.009*j-.101*(1-u*u)-d,.686+j*.307+.066*(1-u*u)+h)
        for k,b in sides:
            for u,d,col in [(.94,.032,'FFB35F'),(.837,.031,'AD4120')]:
                tube(s,[surface(k*u,z,d) for z in (-.175,-.082,.095)],.008,col,5)
            bead(s,surface(k*.715,-.104,.032),.019,'FA8C46')
        tube(s,[surface(u/6,-.18,.042) for u in range(-6,7)],.009,'FFD277',5,(0,0,1))
        k=(-1)**j
        tube(s,[surface(u*k,h,.032) for u,h in [(.56,-.174),(.568,-.129),(.42,-.084),(.47,-.027)]],.006,'912C20',4)
    for k,b in sides:
        s.skin('Head')
        for a in [k*1.615,k*2.52]:
            tube(s,[(r*sin(a),y-d*cos(a),z) for z,y,r,d in
                 [(1.882,-.193,.269,.23),(1.942,-.189,.278,.244),(2.027,-.162,.24,.211),
                  (2.081,-.139,.137,.113),(2.098,-.125,.042,.047)]],.009,'54B09B',5)
        s.skin('Shoe_'+b)
        for j in range(3):
            y=-.213+.043*j
            tube(s,[(.15*k+u,y,.151+.018*j-.014*(u!=0)) for u in (-.078,0,.078)],.011,'C78B47',5)
        s.skin('Curl'+b)
        tube(s,[(x*k,y,z) for x,y,z in [(.025,-.507,1.614),(.056,-.543,1.617),
             (.135,-.507,1.568),(.208,-.452,1.551),(.253,-.402,1.576),(.273,-.36,1.618)]],.01,'498399',5)
        s.skin('Pelvis')
        for j in range(4):
            bead(s,(.364*k,-.078+.062*j,.835),.012,'FFCB74')
    s.skin('Back')
    s.orb((0,-.103,1.364),(.179,.14,.088),'FFC653',10,4)
    s.skin('Pelvis')
    # Side loop with a short hammer and a wrapped grip.
    tube(s,[(-.39,.108,.526),(-.39,.124,.926)],.032,'A85325',7)
    s.orb((-.39,.121,.912),(.055,.122,.043),'576176',8,4,(4,0,0),.43)
    s.orb((-.39,.004,.909),(.066,.037,.052),'ACC4BD',8,3,p=.44)
    for i in range(3):
        tube(s,[(-.39,.107,.554+i*.026),(-.39,.108,.566+i*.026)],.036,'F0A84D',7)

def sweep(s):
    s.skin('Brush')
    # Split the ends of the broad bristle masses into wire bundles.
    for i in range(33):
        a=tau*(i+.33)/33
        s.sweep([(-.471+r*sin(a+q),y,1.592+r*cos(a+q),w,d,c) for r,y,q,w,d,c in
           [(.045,.17,0,.012,.017,'231D29'),(.196,.134,.017,.017,.021,'533C41'),
            (.312-.007*(i%4),.153,.063,.003,.003,'AA8464' if i%4==0 else '6E5B57')]],
            '472734',4,(0,1,0))
    s.orb((-.471,.13,1.592),(.073,.064,.073),'CF8C42',9,4)
    bead(s,(-.471,.073,1.592),.035,gold)
    s.skin('Head')
    for j in range(4):
        x=-.16+.026*j
        for k,b in sides:
            z=2.103+.009*j+.041*k
            tube(s,[(x,-.372,z-.014),(x+.012,-.378,z+.012)],.006,'F9BC76',5)
    ring(s,[(-.031+.171*sin(tau*i/18),-.178-.156*cos(tau*i/18),2.013) for i in range(18)],.009,'FF7554')
    s.skin('Back')
    for k,b in sides:
        tube(s,[(k*.105,-.162,.758),(k*.069,-.143,.902),(0,-.132,1.118),
            (-k*.122,-.153,1.241)],.008,'AF5860',5)
        for j in range(4):
            bead(s,(k*.134,-.102,.813+j*.067),.016,'D9924A')
        s.skin('Shoe_'+b)
        tube(s,[(.15*k,-.201,.092),(.15*k,-.175,.124),(.15*k,-.097,.161),(.15*k,-.056,.168)],
            .01,'DB9344',5,(1,0,0))
        for j in range(3):
            tube(s,[(.15*k-.054,-.157+.034*j,.124+.018*j),(.15*k+.054,-.157+.034*j,.124+.018*j)],
               .01,'EFB565',5)
        s.skin('Back')
    # Brass scarf slide, outlined on the front of the knot.
    s.skin('Back')
    ring(s,[(.077*sin(tau*i/4),-.241,1.179+.078*cos(tau*i/4)) for i in range(4)],.015,gold,6,(0,1,0))
    s.orb((0,-.246,1.178),(.037,.022,.037),'D4512D',6,3)
    s.pin('Knot',(.129,-.11,1.327),'Back')
    s.orb((.146,-.113,1.327),(.083,.067,.067),'FC5438',9,4)
    tube(s,[(.17,-.174,1.304),(.212,-.159,1.337),(.259,-.142,1.386),(.294,-.09,1.407)],.021,'FF8763',6)

def stove(s):
    for k,b in sides:
        s.skin('Plait'+b)
        for j in range(2):
            tube(s,[(x*k,y,z+.016*j) for x,y,z in [(.33,-.78,2.964),(.272,-.898,2.79),
                 (.244,-.937,2.658),(.249,-.942,2.579),(.31,-.961,2.464),
                 (.291,-.984,2.331),(.348,-.938,2.224)]],.015,'3B596C',5)
        bead(s,(.293*k,-.99,2.506),.038,gold)
        s.skin('Blink'+b)
        bead(s,(k*.126,-.89,3.226),.017,'FFF3BC')
        s.skin('Back')
        for i in range(3):
            bead(s,(k*(.593+.015*i),-.65-.025*i,2.261-.072*i),.03,gilt)
        s.skin('Shoe_'+b)
        x=k*.433
        for i in range(-2,3):
            s.orb((x+.116*i,-.583+.016*i*i,.066),(.039,.025,.06),'251D25',5,3,p=.41)
        s.skin('Wrist_'+b)
        for j in [-1,0,1]:
            tube(s,[(k*1.14+.181*j+q,-.756,1.247+.034*j*j) for q in (-.045,0,.045)],.012,'FF9547',5)
    s.skin('Head')
    for j in range(24):
        a=tau*j/24
        tube(s,[(r*sin(a),y-r*cos(a),z) for z,r,y in [(3.327,.47,-.35),
            (3.368,.507,-.34),(3.459,.509,-.329),(3.498,.47,-.317)]],.017,'EB4E33' if j%2 else 'A82E27',5)
        if j%3==0:
            tube(s,[(r*sin(a),y-r*cos(a),z) for z,r,y in [(3.501,.429,-.312),
                (3.647,.404,-.278),(3.786,.259,-.25),(3.838,.092,-.243)]],.015,'992223',5)
    s.skin('Back')
    for j in range(14):
        a=tau*j/14
        s.orb((sin(a)*.937,-cos(a)*.674,1.116),(.045,.044,.043),'E49B43',5,3)
    s.skin('Grille')
    curl(s,0,-.99,1.63,.367,.014,'E7812B')
    s.pin('Lockbolt',(.51,-.965,1.63),'Grille')
    s.orb((.51,-1.009,1.63),(.079,.029,.079),'743423',9,4)
    tube(s,[(.465,-1.041,1.585),(.555,-1.041,1.675)],.018,gilt,6)
    for i in range(4):
        x=(i-1.5)*.177
        s.pin('Flame'+str(i),(x,-.849,1.436),'Embers')
        s.sweep([(x+dx,-.861,z,w,.015,c) for dx,z,w,c in
             [(0,1.422,.039,'CD2721'),(.019,1.529,.089,'FFB81F'),(-.026,1.655,.062,'FFF965'),
              (.013,1.765,.037,'FFA317'),(.069,1.816+.054*(i%2),.006,'FB4222')]],'FF9222',6,(1,0,0))
    for j in range(3):
        s.pin('Puff'+str(j),(-.736,.387,3.627),'Chimney')
        for x,y,z,r in [(0,0,0,.156),(.148,0,-.021,.135),(-.099,-.064,.081,.132)]:
            s.orb((x-.736,.387+y,3.627+z),(r,r*.87,r),['758099','9BA5B7','BDD0D5'][j],7,4)

def sculpt(s):
    {'Rowan':pair.rowan,'ResinPine':garden.resin,'Houseleek':garden.houseleek,'Thistle':garden.thistle,
     'Firepoppy':garden.poppy,'Roofer':pair.roofer,'Sweep':crew.sweep,'Stovemaker':crew.stovemaker}[hero](s)
    s.extra=True
    if hero in herbs:ribs(s)
    {'Rowan':rowan,'ResinPine':resin,'Houseleek':houseleek,'Thistle':thistle,
     'Firepoppy':poppy,'Roofer':roofer,'Sweep':sweep,'Stovemaker':stove}[hero](s)
    return s.finish()

def bloom(rig,pose,clip,t,w,ease):
    idle=clip=='Idle'
    attack=clip=='Attack'
    sag=ease(.03,.78,t) if clip=='Death' else 0
    pulse=ease(.304,.525,t)-ease(.525,.737,t) if attack else 0
    draw=ease(.03,.31,t)-ease(.31,.525,t) if attack else 0
    delay=ease(.54,.727,t)-ease(.727,.977,t) if attack else 0
    shut=ease(.63,.655,t)-ease(.666,.697,t) if idle else sag+.73*pulse
    for k,b in sides:
        pose('Eye'+b+'Crown',scale=(1,1-.963*shut,1))
    if hero=='Rowan':
        if attack:
            for i,f in enumerate((12,21,30)):
                u=42*t-f
                toss=ease(-1.28,3,u)
                gone=ease(1.33,3,u)-ease(36+i,40+i,t*42)
                pose('Berry'+str(i),-115*toss*(1-ease(3,5,u)),shift=(0,-.766*toss*(1-ease(3,5,u)),
                     .64*sin(toss*pi*.66)*(1-ease(3,5,u))),scale=(1-.999*gone,)*3)
            flick=sin(tau*(42*t-12)/9)*sin(pi*t)**2
            pose('Sprig',18*flick-12*pulse,9*flick)
    elif hero=='Houseleek':
        grow=sin(pi*t)**2 if clip=='Recover' else 0
        pose('Heart',4*sin(w),z=18*grow-6*draw,scale=(1+.09*grow,)*3)
        pose('Rosette',-3*sin(w),z=-13*grow+7*draw)
        pose('Bud',9*sin(2*w),z=35*grow,shift=(0,0,.088*grow-.072*draw+.013*sin(w)))
    else:
        if attack:
            u=ease(.456,.684,t)
            tossed=u*(1-ease(.684,.759,t))
            gone=ease(.569,.68,t)-ease(.766,.986,t)
            factor=(1-.999*gone)
            stretch=.18*draw-.26*pulse if hero=='ResinPine' else 0
            spin=-146 if hero=='Thistle' else -66
            pose('Shot',spin*tossed,0,45*tossed,(0,-.923*tossed,.827*sin(tossed*pi*.597)),
                 (factor*(1+stretch*.44),factor*(1-stretch),factor*(1+stretch*.44)))
        if hero=='ResinPine':
            pose('Drip',11*sin(2*w)+23*draw-32*pulse,scale=(1,1+.18*sin(w)+.23*pulse,1))
            for k,b in sides:
                pose('Bough'+b,4*sin(w)+8*pulse,k*(3*sin(w)-6*draw+13*pulse-6*delay))
                pose('Sap'+b,11*sin(2*w)+19*pulse,k*8*sin(w))
        if hero=='Thistle' and attack:
            pose('Plume',27*draw-31*pulse+17*delay,7*sin(w))
        if hero=='Firepoppy':
            pose('Pollen',7*sin(w)+19*draw-24*pulse+12*delay,3*sin(2*w))
            for i in range(7):
                a=tau*i/7
                fan=4*sin(w+a)+10*draw-17*pulse+8*delay-24*sag
                pose('Petal'+str(i),fan*cos(a),fan*sin(a),3*sin(2*w+a))

special={'Roofer':pair.defend,'Sweep':crew.coast,'Stovemaker':crew.hammer}

def act(rig,pose,clip,t,w,ease):
    if clip=='Death':return
    special[hero](rig,pose,clip,t,w,ease)
    idle=clip=='Idle'
    strike=clip=='Attack'
    walk=clip=='Walk'
    shut=ease(.357,.389,t)-ease(.402,.447,t) if idle else 0
    load=ease(0,.348,t)-ease(.412,.59,t) if strike else 0
    hit=ease(.39,.556,t)-ease(.595,.956,t) if strike else 0
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.963*shut,1))
        pose('Brow'+b,-6*load,k*(5*sin(w)+4*shut+8*hit),shift=(0,0,.012*sin(w)-.013*hit))
    if hero=='Roofer':
        knock=sin(w*3 if clip=='Shatter' else w)
        for k,b in sides:
            pose('Curl'+b,4*sin(w*2)+11*hit,k*(9*knock-8*load))
        if idle:
            pose('Head',-3+3*cos(w),4*sin(w),12*sin(w)*cos(w))
            pose('Shield',2*sin(w),shift=(0,.008*sin(w),.017*cos(w)))
        elif walk:pose('Shield',1.8*sin(w*2),0,-2*cos(w))
    elif hero=='Sweep':
        skate=clip=='Slide'
        wind=sin(2*w) if skate or walk else sin(w)
        pose('Brush',6*wind+13*hit-12*load,(13 if skate else 7)*sin(w),4*sin(2*w))
        pose('Scarf',(29 if skate else 8)+12*wind-17*hit+14*load,13*cos(w),9*sin(2*w))
        pose('Knot',6*wind,7*cos(w))
        pose('Tails',(31 if skate else 8)+8*sin(w*2)+15*hit-9*load,9*sin(w))
        if idle:pose('Head',-7+6*sin(2*w),7*sin(w),13*sin(w))
    else:
        slam=ease(.56,.723,t)-ease(.749,.93,t) if strike else 0
        recoil=ease(.72,.807,t)-ease(.807,1,t) if strike else 0
        pose('Lockbolt',0,-81*(ease(.1,.26,t)-ease(.842,.97,t)) if strike else 0)
        for k,b in sides:
            pose('Plait'+b,6*sin(2*w)-17*load-22*slam+19*recoil,k*5*sin(w))
            if strike:pose('Wrist_'+b,-17*load+23*slam-11*recoil)
        for i in range(4):
            flame=sin(5*w+i*1.63)
            pose('Flame'+str(i),0,8*flame,scale=(1,1+.262*flame+.19*load,1))
        for i in range(3):
            u=(t*(2 if idle or strike else 1)+i/3)%1
            r=.004+sin(u*pi)**.7*(1+.274*load)
            pose('Puff'+str(i),0,18*sin(w+i),shift=(-.633*u*u+.058*sin(w+i)*u,.044*sin(w+i),.532*u),scale=(r,)*3)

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
        bloom.clips={'Idle':(105,119,124,91,111)[j],'Attack':(42,43,35,39,47)[j],'Death':34}
        motion={'Rowan':pair.volley,'Houseleek':garden.rosette}.get(name,garden.launch)
        deliver(name,sculpt,Ridge,plant_motion=motion,pose_hook=bloom,post_animate=settle)
    else:
        j=town.index(name)
        act.clips=dict(special[name].clips,Idle=(112,93,126)[j],Walk=(34,27,60)[j],Attack=(37,29,78)[j])
        if name=='Roofer':act.clips['Brace']=22
        deliver(name,sculpt,Ridge,pose_hook=act,post_animate=settle)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in herbs+town if n in args] or herbs+town:
        if 'measure' in args:print(hero,sculpt(Ridge()),flush=True)
        else:make(hero)
