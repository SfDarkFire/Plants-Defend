"""Blender 5.3. Night pool gallery. Run with -- measure or a list of character names."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path[:0]=[str(here.parent),str(here.parent/'Daylight')]
import Characters as base
from DayCast import *
import MistPair as pair
import MistPlants as garden
import MistCrew as crew
import Daylight as studio
from GalleryFall import fall

base.BASE=here
base.OUT=here.parents[1]/'Assets/Art/Mistlight/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
herbs='Sundew Cattail Windflower Hazel Rootpot'.split()
town='MistBrewer Bobber Organist'.split()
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

def expression(s,y,z,b=1,stern=0,whistle=False,lip=0):
    parent=s.bone
    if hero=='Rootpot':b=.742;z+=.033;y-=.018
    if whistle:
        # Keep the round whistling mouth independent of the petal wheel.
        s.hide_smile=True
    studio.eye_face(s,0,y,z,b,'139786' if whistle else '197647',stern,.014-lip/b)
    s.hide_smile=False
    for k,side in sides:
        if whistle or hero=='Cattail':
            s.skin('Eye'+side+parent)
            for i in (0,1):
                tube(s,[(k*b*.199,y,z+.035*b),(k*b*.224,y+.019,z+(.052+.02*i)*b),
                    (k*b*.263,y+.028,z+(.065+.042*i)*b)],.008,'532436',5)
        s.skin(parent)
        if not whistle and hero!='Rootpot':
            for j in range(3):
                x=(.203+j*.032)*k*b
                bead(s,(x,y+.043+.018*j+lip,z-.076+.018*(j%2)),.012,'BF5223')
    if whistle:
        s.pin('Pout',(0,y-.006,z-.102),'Crown')
        s.orb((0,y-.008,z-.103),(.046,.037,.046),'FF8231',10,5)
        s.orb((0,y-.042,z-.102),(.026,.013,.024),'753322',8,4)
        s.skin(parent)
garden.smile=expression

def petal(a):
    # Turn outwards from a broad, curved fan into a rolled tip. Radial cross
    # sections keep all six petals overlapping at their roots as the wheel flexes.
    rings=[]
    path=[(.092,-.46,.39,.029,.031),(.184,-.23,.54,-.007,.043),
        (.265,-.11,.568,-.029,.048),(.392,.041,.568,-.047,.062),
        (.508,.174,.521,-.045,.066),(.613,.247,.421,-.02,.054),
        (.684,.244,.319,-.011,.032),(.732,.133,.206,-.04,.024),
        (.748,.011,.13,-.062,.018),(.746,-.084,.069,-.08,.011),
        (.719,-.211,.008,-.099,.003)]
    for j,(r,b,width,y,d) in enumerate(path):
        row=[]
        for i in range(12):
            q=tau*i/12
            arc=sin(q)
            th=a+b+arc*width
            rad=r+.045*arc*sin(pi*j/10)
            Y=y-d*cos(q)+.045*arc**2+.089*arc*sin(pi*j/10)
            row.append(V((sin(th)*rad,Y,.969+cos(th)*rad)))
        rings.append(row)
    return rings

class Lagoon(studio.Carve):
    def __init__(self):
        studio.hero=hero
        super().__init__()
        self.plant=hero in herbs
        self.costume=not self.plant
        self.extra=self.hide_smile=False
        self.blade=-1
    def loft(self,loops,pigment,label='form'):
        if getattr(self,'bones_only',False):return
        if self.hide_smile and label=='tube' and callable(pigment) and pigment(0,0)=='632B26':return
        original=self.bone
        previous=self.armour
        pts=[V(p) for row in loops for p in row]
        x,y,z=sum(pts,V())/len(pts)
        side='L' if x>0 else 'R'
        if not self.extra:
            if hero=='Rootpot' and original=='Bowl':
                if label=='body':
                    loops=[[(p[0],p[1],p[2]+.065*clamp((p[2]-.16)*5)) for p in row] for row in loops]
                if label=='orb' and z>.43:loops=[[V(p)+V((0,0,.065)) for p in row] for row in loops]
            if hero=='Windflower' and original=='Rotor' and label=='tube':
                if len(loops)==5:return
                if len(loops)==8:
                    self.blade+=1
                    self.skin('Petal'+str(self.blade))
                    loops=petal(self.blade*tau/6)
                    colors=['A83778','FFE17F','FFF1D6','F5C3DE','DA81D7','BD43C4','AB31AB','93299C','7B1F8C','63267D','562583']
                    pigment=lambda i,j:blend(colors[j],'7B1F86',.45*max(0,-cos(i*pi/6)))
                    label='blade'
            if hero=='Sundew':
                if callable(original) and label=='tube' and len(loops)==11:
                    offsets=[0,-.153,-.252,-.258,-.216,-.131,-.029,.055,.076,.084,.085]
                    loops=[[V(p)+V((offsets[j],0,.102*sin(j*pi/10))) for p in row] for j,row in enumerate(loops)]
                if original in ('Spoon','Dew'):loops=[[V(p)+V((.085,0,0)) for p in row] for row in loops]
                if original=='Heart' and label=='orb' and y<-.291 and .56<z<.66:self.skin('Eye'+side)
                if original=='Heart' and label=='leaves':self.skin('Wing'+side)
                if original=='Dew' or (str(original).startswith('Frond') and label=='orb'):self.armour=True
            if hero=='Cattail':
                if original=='Crown' and label=='body':
                    # The bristly part of the spike grows above the smoother cheeks.
                    outline=[(.374,.071,'723714'),(.428,.196,'AE4822'),(.5,.263,'D85F2A'),
                        (.671,.301,'FF9948'),(.832,.288,'FF9740'),(.947,.278,'BE541F'),
                        (1.087,.271,'A94619'),(1.261,.265,'AD4D1B'),(1.384,.227,'C35D23'),
                        (1.442,.159,'DA7828'),(1.467,.061,'E78A3C')]
                    def sample(i,j):
                        z,r,c=outline[j]
                        a=tau*i/28
                        r+=.004*cos(i*2.83+j*3) if j>=5 else 0
                        return V((r*signed(sin(a),.89),-.9*r*signed(cos(a),.89),z))
                    loops=[[sample(i,j) for i in range(28)] for j in range(len(outline))]
                    pigment=lambda i,j:outline[j][2]
                if original=='Crown' and label=='orb' and z>1.3:loops=[[V(p)+V((0,0,.156)) for p in row] for row in loops]
                if original=='Crown' and label=='leaves':
                    loops=[[V(p)+V((0,0,.087)) for p in row] for row in loops]
                    self.skin('Tuft')
                if original=='Stalk' and label=='leaves':self.skin('Reed'+side)
            if hero=='Rootpot':
                if original=='Bowl' and label=='leaves':self.skin('Leaf'+side)
                if label=='orb' and .431<z<.434:return
            if hero=='Hazel' and label=='shell' and original=='Nut':self.armour=True
            if original=='Head':
                if label=='orb' and 1.718<z<1.764 and y<-.33:self.skin('Blink'+side)
                if label=='tube' and len(loops)==4 and 1.777<z<1.85 and y<-.307:self.skin('Brow'+side)
                if hero=='Organist' and label=='tube' and 1.5<z<1.633:self.skin('Whisker'+side)
                if hero=='Bobber' and label=='leaves':self.skin('Feather')
            if hero=='Bobber' and original=='Signal':self.armour=True
            if hero=='MistBrewer' and original=='Spout':self.armour=True
            if hero=='Organist':
                if original=='Back' and (label=='leaves' or (label=='tube' and z<.72)):
                    self.skin('Tail'+side)
                if original=='Case' and label=='body' and z>1.04:
                    self.skin('Pipe'+str(round(x/.079)+3))
                if original=='Case' and label=='orb' and y<-.568:self.armour=True
        super().loft(loops,pigment,label)
        v,cc,weights,l,q,g=self.parts[-1]
        if label in ('tile','star'):self.parts[-1]=v,cc,weights,l,0,g
        for j,row in enumerate(cc):
            for i,c in enumerate(row):
                a=tau*i/len(row)
                if label=='blade':row[i]=tint(c,1+.11*cos(a*3+j*.26))
                if hero=='MistBrewer' and original=='Copper' and l=='body':
                    row[i]=blend(c,'279486',.64*max(0,cos(5*a+j*.41)*sin(2*a-j*.72))**2)
                if hero=='Cattail' and l=='body' and original=='Crown' and j>4:
                    row[i]=tint(c,1+.125*cos(a*8+j*4.68))
                if hero=='Rootpot' and l=='body':row[i]=tint(c,1+.071*sin(14*a+.74*j))
        self.skin(original)
        self.armour=previous

def leaves(s):
    for v,c,w,l,q,g in list(s.parts):
        if l!='leaves' or len(v)<4 or w[0]=='Tuft':continue
        s.skin(w[0])
        color='68DDB6' if hero=='Sundew' else 'C9DB5C'
        if w[0] in ('WingL','WingR'):color='FF976E'
        if hero=='Hazel' and len(v)==6:color='90C13D'
        points=[row[0] for row in v]
        s.sweep([(*p,.009-i*.0009,.008-i*.0008) for i,p in enumerate(points)],color,5,(0,0,1))
        if hero=='Hazel' or len(v)<5:continue
        for k,b in sides:
            for j in [1,2]:
                tube(s,[v[j][0],v[j][k].lerp(v[j+1][k],.62),v[j+1][k*2]],.005,color,4,(0,0,1))

def dew(s):
    for k,b in sides:
        s.pin('Eye'+b,(.148*k,-.316,.602),'Heart')
        for j in range(2):
            tube(s,[(.207*k,-.339,.65),(.244*k,-.323,.67+.021*j),(.264*k,-.312,.71+.021*j)],.008,'591B37',6)
        s.pin('Wing'+b,(.084*k,.071,.273),'Heart')
        s.skin('Frond_'+b)
        tube(s,[(x*k,y,z) for x,y,z in [(.311,-.026,.498),(.481,-.054,.704),
            (.572,-.054,.863),(.55,-.024,.975),(.471,.02,1.075),(.418,.029,1.042)]],.013,'FF8C86',6)
        for i,(x,z) in enumerate([(.717,.657),(.784,.814),(.789,.961),(.745,1.088),(.567,1.188),(.432,1.197)]):
            bead(s,(x*k-.013,-.064,z+.018),.012,'E9FFFF')
            oval(s,x*k,-.024,z-.027,.039,.037,.007,'50C5B1',7)
        s.skin('Heart')
        s.sweep([(x*k,y,z,w,w) for x,y,z,w in [(.012,-.194,.795,.017),(.105,-.161,.869,.036),
            (.193,-.114,.889,.041),(.296,-.064,.854,.036),(.355,-.073,.765,.011)]],'FF6872',7)
        for j in range(6):
            a=.57*j
            bead(s,((.161+.042*j)*k,-.189+.034*j,.757+.055*sin(a)),.009,'CF1A56')
    # The spoon pivot and the centre of its dewdrop follow the asymmetric stem.
    h,t,p=s.skeleton['Dew']
    s.joint('Dew',V(h)+V((.085,0,0)),V(t)+V((.085,0,0)),p)
    s.skin('Spoon')
    oval(s,.085,-.346,1.218,.244,.22,.009,'FFDD99',22)
    s.skin('Dew')
    s.orb((.172,-.502,1.327),(.023,.011,.036),'A1FFFC',7,4,(0,24,0))
    s.orb((.028,-.516,1.381),(.04,.01,.025),'FAFFFF',9,4)

def reed(s):
    s.pin('Tuft',(.165,-.077,1.179),'Crown')
    for j in range(7):
        a=.72*j-.81
        tube(s,[(.167,-.067,1.184),(.266,-.084+.018*j,1.226+.049*sin(a)),(.385+.039*cos(a),-.123+.025*j,1.262+.121*sin(a))],.007,'FFF0BB',5)
    s.skin('Crown')
    spike=next(v for v,c,w,l,q,g in s.parts if l=='body' and w[0]=='Crown')
    for j in range(4,10):
        for i in range(0,28,2):
            u=(i+j)%28
            a=tau*u/28
            if j==4 and cos(a)>.31:continue
            p=spike[j][u].lerp(spike[j+1][u],.39+.22*sin(4*i+j))
            normal=V((sin(a),-cos(a),.35))
            q=p+normal*.011
            tip=q+normal*.004+V((.004,0,.026+.019*cos(8*i-3*j)))
            s.sweep([(*(p-normal*.009),.012,.011),(*q,.011,.008),(*tip,.001,.002)],
                'E99748' if (i+j*7)%4 else 'B44816',4,(cos(a),sin(a),0))
    for k,b in sides:
        s.pin('Reed'+b,(k*.065,.012,.09),'Stalk')
    for v,c,w,l,q,g in list(s.parts):
        if l!='bell':continue
        s.skin(w[0])
        ring(s,v[8],.011,'FFDF8B',5,(1,0,0))
        ring(s,v[4],.009,'F1BE3A',5,(1,0,0))
        for i in range(0,16,2):
            tube(s,[r[i] for r in v[4:8]],.006,'BCDA62',5,(0,0,1))
            tube(s,[r[i] for r in v[9:13]],.006,'FFCF6A',5,(0,0,1))
        for i in range(1,16,4):bead(s,v[8][i],.02,'FFAE45')


def fan(s):
    for j,(v,c,w,l,q,g) in enumerate([part for part in s.parts if part[3]=='blade']):
        a=j*tau/6
        s.pin('Petal'+str(j),(.11*sin(a),.04,.969+.11*cos(a)),'Rotor')
        for k in (-1,0,1):
            s.sweep([(*(row[k]+V((0,-.005,0))),r,r) for row,r in zip(v[1:9],
                [.006,.009,.011,.009,.006,.004,.002,.001])],teal if k==0 else 'EEBCCC',5,(0,1,0))
        for i in [2,3,4]:
            tube(s,[v[i][0]+V((0,-.004,0)),v[i][1].lerp(v[i+1][1],.54),v[i+1][2]],.004,'FDE1ED',5,(0,1,0))
        for i in [2,3,5]:bead(s,v[i][-2],.013,'FFF6A4')
    s.skin('Rotor')
    curl(s,0,-.12,.969,.232,.023,'F5AE23')
    for j in range(18):
        a=tau*j/18
        bead(s,(.307*sin(a),-.2,.969+.307*cos(a)),.013,'FFF2A2')

def catapult(s):
    for v,c,w,l,q,g in list(s.parts):
        if l!='shell':continue
        s.skin(w[0])
        s.armour=g
        for i in range(0,28,2):
            end=2 if w[0]=='Nut' or 3<i<25 else 5
            s.sweep([(*r[i],.006,.007) for r in v[end:]],'FFD083' if end==5 else 'EB8231',4,(0,1,0))
        s.armour=False
    s.skin('Bough')
    for j in range(3):oval(s,0,.446,.769+.024*j,.079,.077,.009,umber if j==1 else gold,12)
    s.skin('Crown')
    for i in range(14):
        a=tau*i/14
        r=.237 if i%2 else .214
        s.sweep([(r*sin(a),-.078-.866*r*cos(a),.716-.014*(i%2),.016,.009),
            (.116*sin(a),-.078-.101*cos(a),.763,.032,.016),(.011*sin(a),-.078-.009*cos(a),.811,.006,.003)],
            'FFBD67',5,(cos(a),sin(a),0))
    for k,b in sides:
        s.skin('Sling')
        tube(s,[(x*k,y,z) for x,y,z in [(0,.382,.826),(.085,.329,.916),(.25,.181,.965),(.316,.067,1.049)]],.008,'F99C44',5)
        s.pin('Bud'+b,(.239*k,.207,.96),'Sling')
        s.leaf([(k*x,y,z,w,d) for x,y,z,w,d in [(.22,.235,.957,.043,.012),
            (.326,.265,1.008,.092,.032),(.438,.231,1.088,.058,.019),(.463,.189,1.153,.004,.005)]],
            (.5*k,1,-.38),'447539','BEDB45',8)
        s.skin('Crown')
        for j in (0,1,2):bead(s,((.21+.047*j)*k,-.423+.032*j,.377+.021*(j%2)),.013,'A74A22')

def pot(s):
    s.skin('Bowl')
    # Faceted turquoise lozenges sit in individual gold bezels along the lip.
    for j in range(18):
        a=tau*j/18
        def tile(u,v,r):
            angle=a+u
            return V((r*sin(angle),-.936*r*cos(angle),.498+v))
        outer=[tile(u,v,.699) for u,v in [(0,.041),(.15,0),(0,-.041),(-.15,0)]]
        inner=[tile(u,v,.718) for u,v in [(0,.031),(.123,0),(0,-.031),(-.123,0)]]
        s.loft([outer,inner,[p.lerp(tile(0,0,.732),.84) for p in inner]],
            lambda i,j:('F6A522','088A7C','4AE8CC')[j],'tile')
        bead(s,tile(.171,0,.698),.013,'FFE196')
    for z,col in [(.384,'EF9C2D'),(.484,'FFDA7C')]:
        ring(s,[(.694*sin(i*tau/36),-.651*cos(i*tau/36),z+.065) for i in range(36)],.007,col,5)
    for i in range(20):
        a=tau*i/20
        r=.381 if i%2 else .271
        s.orb((r*sin(a),-.935*r*cos(a),.51+.007*sin(3*a)),(.077,.062,.025),
            '804332' if i%3 else '9A5730',7,4,(0,5,a*180/pi),.7)
    for j in range(9):
        a=tau*j/9
        s.orb((.114*sin(a),.124*cos(a),.509),(.072,.081,.017),'743728' if j%2 else '542727',7,4)
    for k,b in sides:
        s.pin('Leaf'+b,(k*.489,.084,.144),'Bowl')
        for j in (0,1):
            s.skin('Tendril_'+b+str(j))
            a=.736+j*1.487
            def p(d,x,z):return (k*(sin(a)*d+cos(a)*x),-cos(a)*d+sin(a)*x,z)
            tube(s,[p(u,v,z) for u,v,z in [(.531,0,.208),(.601,-.01,.196),(.663,-.027,.133),
                (.728,-.016,.1),(.776,.047,.083),(.843,.098,.074),(.884,.05,.101)]],.009,'FEA864',6,(0,0,1))
            s.pin('Tip'+b+str(j),p(.721,-.021,.067),'Tendril_'+b+str(j))
            s.sweep([(*p(u,v,z),r,r) for u,v,z,r in [(.727,-.02,.049,.034),(.83,-.06,.04,.021),
                (.883,-.054,.049,.014),(.901,-.028,.076,.004)]],'CA773F',7,(0,0,1))
            bead(s,p(.889,-.05,.052),.016,'FFE091')

def masks(s):
    brewer=hero=='MistBrewer'
    # A scalloped hairline under each hat closes the silhouette from behind.
    s.skin('Head')
    for j in range(7):
        a=(j-3)*.338
        x,y=.202*sin(a),-.206+.182*cos(a)
        z=1.756-.027*cos(a*3)
        s.sweep([(x*.8,y-.036,z+.141,.05,.058),(x,y,z+.064,.076,.067),
            (x*1.12,y+.013,z-.024,.062,.047),(x*1.12+.038,y+.02,z-.067,.011,.018)],
            '315569' if j%2 else '264354',7)
    for k,b in sides:
        s.pin('Blink'+b,(k*(.116 if brewer else .102),-.416 if brewer else -.38,1.741),'Head')
        s.pin('Brow'+b,(k*.086,-.429 if brewer else -.402,1.827),'Head')
        s.skin('Head')
        for j in range(2):
            y=(.414 if brewer else .379)-.013*j
            tube(s,[(k*.106,-y,1.638-.021*j),(k*.158,-y+.027,1.634-.023*j),
                (k*.204,-y+.073,1.657-.019*j)],.008,'71916F',5)
        for j in (0,1):
            bead(s,(k*(.164+j*.024),-.363+.021*j-(.044 if brewer else .0),1.69-.018*j),.01,'476968')
        s.skin('Blink'+b)
        x,y=(.088,-.492) if brewer else (.079,-.452)
        bead(s,(k*x,y,1.757),.011,'FFFCE3')
        if hero=='Organist':
            s.pin('Whisker'+b,(k*.194,-.251,1.624),'Head')
            tube(s,[(k*x,y,z) for x,y,z in [(.192,-.319,1.637),(.207,-.336,1.58),(.273,-.341,1.55),(.343,-.313,1.58)]],.012,'3A657C',6)
        if hero!='Bobber':
            s.skin('Shoe_'+b)
            for j in range(3):bead(s,(k*.152+.059*(j-1),-.249+.029*abs(j-1),.093),.015,gilt)
    if hero=='MistBrewer':still(s)
    elif hero=='Bobber':fishing(s)
    else:instrument(s)

def still(s):
    for k,b in sides:
        s.skin('Head')
        for j in range(6):
            a=tau*j/6
            bead(s,((.138+.098*sin(a))*k,-.405+.039*cos(a),1.983+.092*cos(a)),.011,'FFCB68')
        s.orb((k*.106,-.44,1.975),(.014,.007,.033),'5FD3C7',7,4,(-27,37,0))
        s.skin('Back')
        tube(s,[(k*x,y,z) for x,y,z in [(.014,-.264,1.259),(.145,-.304,1.342),
            (.259,-.203,1.455),(.231,-.059,1.517),(.053,-.036,1.52)]],.013,'C87756',6)
        for j in range(5):bead(s,(k*.247,-.223+.009*abs(j-2),1.104+.034*j),.009,'FFC86A')
        s.skin('Knee_'+b)
        oval(s,k*.15,-.021,.39,.122,.127,.013,'9F5629',11)
        for i in range(3):
            bead(s,(k*.15+.043*(i-1),-.146+.016*abs(i-1),.385),.011,'F4AF54')
        s.skin('Elbow_'+b)
        s.sweep([(.403*k,-.152,.921,.146,.142),(.411*k,-.168,.9,.153,.151),
            (.414*k,-.181,.885,.145,.143)],'B06D67',9,(1,0,0))
        s.skin('Wrist_'+b)
        for i in range(3):s.orb((k*.432+.038*(i-1),-.317,.654),(.024,.024,.051),'FFA827',7,3)
    s.skin('Copper')
    for j in range(14):
        a=tau*j/14
        bead(s,(.392*sin(a),.399-.317*cos(a),1.195),.022,'FFD274')
    for z,r in [(.948,.303),(1.15,.38),(1.235,.374),(1.444,.293)]:
        oval(s,0,.399,z,r,r*.81,.009,'FF9834',18)
    for i in range(9):
        a=(i-4)*.478
        bead(s,(.398,.357-.072*sin(a),1.327+.069*cos(a)),.008,'7C3920' if i<7 else 'EC3531')
    bead(s,(.406,.357,1.327),.018,umber)
    for j in range(4):oval(s,.444,.306+j*.014,1.695-.023*j,.064,.068,.011,umber if j%2 else gold,10)
    s.skin('Lid')
    oval(s,0,.399,1.548,.238,.197,.012,'FFAB41')
    s.pin('Valve',(-.283,.38,1.382),'Copper')
    tube(s,[(-.23,.38,1.37),(-.35,.38,1.475),(-.384,.38,1.534)],.032,'F2A233',7)
    curl(s,-.387,.38,1.553,.083,.018,'A93635')
    for i in range(3):
        a=tau*i/3
        tube(s,[(-.387,.38,1.553),(-.387+.082*sin(a),.38,1.553+.082*cos(a))],.011,gold,5)
    # A thin wisp at rest opens into two curls as the pressure rises.
    for i in range(2):
        s.pin('Vapour'+str(i),(.568,.116,2.025),'Spout')
        s.armour=True
        s.sweep([(.569+.067*t+.086*sin(t*7+i*.79)*min(t*6,1),.114-.023*i+.037*sin(t*4),2.02+.341*t,
            r,r,c) for t,r,c in [(0,.024,'FFDB89'),(.15,.038,'BD94FF'),(.26,.044,'DFBEFF'),
                (.42,.036,'A577DD'),(.58,.035,'A784F8'),(.74,.023,'A687EC'),(.9,.021,'DFC6FF'),(1,.004,'B1B8FF')]],
                'C4A5FF',8)
        s.armour=False

def fishing(s):
    s.pin('Feather',(.134,-.348,2.007),'Head')
    for i in range(4):
        tube(s,[(.128,-.357,2.006),(.192,-.384,2.041+.029*i),(.301-.021*i,-.368,2.073+.057*i)],.007,'FF9B38',5)
    s.skin('Head')
    for j in range(3):
        oval(s,.049,-.165,1.877+.012*j,.333,.316,.005,'FBD571' if j!=1 else 'BE7626',20)
    for i in range(24):
        a=tau*i/24
        tube(s,[(.049+r*sin(a+dt),-.165-.947*r*cos(a+dt),z) for r,z,dt in
            [(.243,1.978,0),(.215,2.053,.052),(.148,2.107,.11)]],.006,'CE8232',5)
    for k,b in sides:
        s.skin('Back')
        for j in range(3):bead(s,(k*.16,-.214,1.223+j*.042),.012,'FFE68A')
        s.skin('Arm_'+b)
        oval(s,k*.334,-.057,1.075,.102,.107,.025,'296372',10)
        s.skin('Knee_'+b)
        oval(s,k*.15,.006,.326,.089,.092,.012,'678297',10)
        s.skin('Shoe_'+b)
        s.pin('Flipper'+b,(k*.15,-.149,.074),'Shoe_'+b)
        s.sweep([(k*.15,y,z,w,h) for y,z,w,h in [(-.174,.069,.083,.026),
            (-.285,.051,.129,.027),(-.38,.038,.145,.027),(-.41,.039,.126,.016)]],'139888',9,(1,0,0))
        for i in (-1,0,1):tube(s,[(k*.15+i*x,y,z) for x,y,z in [(.021,-.177,.095),
            (.049,-.27,.077),(.081,-.402,.054)]],.009,'56DFB3',5)
    s.skin('Back')
    for i in range(5):oval(s,0,-.099,1.295+.017*i,.138,.139,.009,'3C707C',12)
    s.skin('Float')
    for j in range(18):
        a=tau*j/18
        bead(s,(.389*sin(a),-.365*cos(a),.833),.018,'FFDA75')
        if j%2==0:
            tube(s,[(r*sin(a),-.94*r*cos(a),z) for r,z in [(.383,.888),(.349,.992),(.267,1.093)]],.007,'FFAA55',5)
    for z in (.796,.873):oval(s,0,0,z,.391,.369,.008,gold,20)
    s.skin('Rod')
    for i in range(5):oval(s,-.323-.004*i,.067,1.334+i*.018,.042,.042,.008,'E28222',10)
    s.skin('Signal')
    s.armour=True
    for z in (1.951,2.026):oval(s,-.445-(z-1.981)*.19,.067,z,.071,.071,.006,'FFCD54',12)
    bead(s,(-.476,.067,2.141),.022,'FFEA6A')


def instrument(s):
    s.skin('Head')
    for j in range(12):
        a=tau*j/12
        bead(s,(-.031+.211*sin(a),-.165-.192*cos(a),1.937),.012,'FFCB54')
    for k,b in sides:
        s.orb((k*.106-.042,-.303,2.053),(.018,.014,.026),gold,6,3,(0,29*k,0))
    s.skin('Tassel')
    for i in range(5):
        a=tau*i/5
        tube(s,[(-.281,-.201,2.035),(-.295+.045*sin(a),-.201+.044*cos(a),1.971),
            (-.303+.058*sin(a),-.199+.06*cos(a),1.882+.009*sin(a))],.012,'FFCE67',5)
    for k,b in sides:
        s.pin('Tail'+b,(.164*k,.103,1.119),'Back')
        tube(s,[(k*x,y,z) for x,y,z in [(.272,.221,.9),(.288,.299,.711),(.316,.384,.515)]],.008,'CEA255',6)
        s.skin('Back')
        for j in range(2):
            wire=[(k*x,y,z-.076*j) for x,y,z in [(.239,-.33,1.258),(.23,-.323,1.21),
                (.26,-.306,1.138)]]
            tube(s,wire,.009,'FFDA88',5)
        s.skin('Case')
        tube(s,[(.154*k,-.568,.78),(.214*k,-.563,.797),(.244*k,-.56,.84),
            (.212*k,-.564,.867),(.19*k,-.572,.836)],.009,'FFD079',5)
        for i in (0,1,2):
            bead(s,((.091+.05*i)*k,-.573,.921-.014*i),.011,'FFDC82')
        for j in range(3):bead(s,(k*(.077+.095*j),-.527,.714),.025,gilt)
    s.skin('Case')
    curl(s,0,-.583,.86,.04,.011,'E9A338')
    bead(s,(0,-.591,.86),.022,teal)
    for i in range(7):
        x=(i-3)*.079
        top=1.288-abs(i-3)*.052
        s.pin('Pipe'+str(i),(x,-.415,1.028),'Case')
        oval(s,x,-.415,top-.026,.039,.039,.009,'E29139',10)
        oval(s,x,-.415,top,.04,.04,.006,'FFEE97',10)
    s.skin('Crank')
    for i in range(3):s.orb((.373+i*.011,-.374,.87),(.008,.047,.046),gilt if i==1 else gold,8,4)
    s.skin('Elbow_R')
    for j in range(2):
        oval(s,-.45,-.143,.813+.032*j,.121,.121,.011,'E69A36',12)
    tube(s,[(-.411,-.245,.849),(-.459,-.225,.899),(-.502,-.219,.881),(-.486,-.23,.857)],.013,'FFD064',5)
    s.skin('Wrist_R')
    for j in (0,1):
        tube(s,[(-.444-.03*j,-.263,.72),(-.464-.032*j,-.231,.737),(-.452-.03*j,-.198,.732)],.006,umber,5)

def sculpt(s):
    draw={'Sundew':pair.sundew,'Cattail':garden.cattail,'Windflower':garden.windflower,
        'Hazel':garden.hazel,'Rootpot':garden.rootpot,'MistBrewer':pair.brewer,'Bobber':crew.bobber,
        'Organist':crew.organist}
    draw[hero](s)
    s.extra=True
    if hero in herbs:
        leaves(s)
        {'Sundew':dew,'Cattail':reed,'Windflower':fan,'Hazel':catapult,'Rootpot':pot}[hero](s)
    else:masks(s)
    s.parts.sort(key=lambda part:part[-1])
    return s.finish()

def flourish(rig,pose,clip,t,w,ease):
    attack=clip=='Attack'
    fade=ease(.03,.81,t) if clip=='Death' else 0
    hold=ease(.0,.32,t)-ease(.33,.51,t) if attack else 0
    fire=ease(.31,.53,t)-ease(.54,.91,t) if attack else 0
    follow=ease(.48,.69,t)-ease(.7,1,t) if attack else 0
    blink=ease(.687,.711,t)-ease(.725,.761,t) if clip=='Idle' else .51*hold+.99*fade
    for b in rig.pose.bones:
        if b.name.startswith('Eye'):pose(b.name,scale=(1,1-.963*blink,1))
    if hero=='Sundew':
        for k,b in sides:
            pose('Wing'+b,6*sin(w-.36)+11*hold,k*(5*sin(w)+19*fire-12*follow))
            pose('Frond_'+b,5*cos(w)+17*follow-8*hold+21*fade,
                 k*(6*sin(w-.7)-15*hold+18*fire-8*follow+44*fade))
        if attack:
            shoot=ease(.43,.58,t)-ease(.58,.68,t)
            size=1+.104*hold-.996*(ease(.477,.576,t)-ease(.763,1,t))
            pose('Dew',shift=(0,-.396*shoot,.137*shoot),scale=(size,)*3)
            pose('Spoon',19*hold-34*fire+18*follow)
    if hero=='Cattail':
        for k,b in sides:
            pose('Reed'+b,3*sin(w-.73),k*(6*sin(w-.51)-8*hold+9*fire-4*follow))
            pulse=fire*(1+.061*sin(3*w))
            pose('Horn_'+b,0,k*(5*sin(w-.5)+17*hold-16*pulse+37*fade),k*(23*hold-27*pulse),
                scale=(1+.14*pulse,1+.12*fire,1+.14*pulse))
        pose('Tuft',8*sin(w),19*hold-14*fire+9*sin(w-.63)+11*follow,9*fire)
    if hero=='Windflower':
        speed=sin(pi*t)**2 if attack else 0
        pose('Pout',scale=(1+.32*speed,1+.23*fire,1+.64*fire))
        spin=720*ease(.08,.95,t)-16*hold+9*follow if attack else 118*fade if fade else 21*sin(w)
        pose('Rotor',0,spin)
        for j in range(6):
            a=tau*j/6
            lift=5*sin(w-.89+a)+18*speed-9*hold+6*follow
            pose('Petal'+str(j),lift*cos(a),-6*speed,lift*sin(a))
    if hero=='Hazel':
        for k,b in sides:pose('Bud'+b,9*sin(w-.75)-14*hold+18*follow,k*8*fire)
        if attack:
            arc=ease(.34,.55,t)-ease(.58,.72,t)
            pose('Nut',-127*arc,shift=(0,-.66*arc,.36*arc),scale=(1-.997*(ease(.45,.55,t)-ease(.8,.997,t)),)*3)
            pose('Sling',17*hold-29*fire+13*follow)
            pose('Bough',-34*hold+51*fire-11*follow)
    if hero=='Rootpot':
        pose('Bowl',0,1.7*sin(w),2.1*sin(w),scale=(1+.036*hold,1-.124*hold+.037*fire-.53*fade,1+.036*hold))
        for k,b in sides:
            pose('Leaf'+b,5*sin(w),k*(7*cos(w-.4)+27*hold-22*fire+14*follow))
            for j in range(2):pose('Tip'+b+str(j),0,k*4*cos(w-j),k*(8*sin(w+j)+17*hold-9*follow))

special={'MistBrewer':pair.boil,'Bobber':crew.swim,'Organist':crew.grind}
def perform(rig,pose,clip,t,w,ease):
    if clip=='Death':return
    special[hero](rig,pose,clip,t,w,ease)
    idle=clip=='Idle'
    attack=clip=='Attack'
    brace=ease(0,.27,t)-ease(.28,.5,t) if attack else 0
    bite=ease(.27,.49,t)-ease(.52,.98,t) if attack else 0
    breath=sin(w-.53)
    blink=ease(.36,.389,t)-ease(.4,.45,t) if idle else .46*bite
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.95*blink,1))
        pose('Brow'+b,0,k*(5*breath+14*brace-10*bite),shift=(0,0,.012*breath-.014*bite))
    if idle:
        pose('Back',3*breath,1.8*sin(w),3*sin(w+.1))
        pose('Head',-3*sin(w-.94),-3*cos(w),11*sin(w-.72))
        pose('Jaw',6+5*breath)
    if attack:
        pose('Head',-14*brace+15*bite,-4*bite,6*sin(w))
        pose('Jaw',6+26*brace+11*bite-6*sin(3*w)*bite)
    if hero=='MistBrewer':
        jet=ease(.28,.47,t)-ease(.7,.97,t) if clip=='Vent' else 0
        pose('Valve',0,22*sin(w)+145*jet)
        pose('Spout',-3*breath+13*jet*sin(5*w))
        if clip=='Vent':
            pose('Head',3*sin(w)-12*jet,7*jet,23*jet)
            pose('Copper',8*jet+3*sin(6*w)*jet,6*sin(5*w)*jet)
        for i in range(2):
            steam=.458+.067*sin(2*w+i) if idle and i==0 else .001
            size=steam+jet*(1.15-.42*i+.12*sin(4*w+i))
            pose('Vapour'+str(i),11*jet*sin(3*w),(-21+36*i)*jet+9*sin(2*w),scale=(size,)*3)
    if hero=='Bobber':
        surge=clip=='Dash'
        ready=clip=='Prepare'
        pose('Feather',7*sin(w)+14*brace,9*breath+(27 if surge else 0))
        if ready:
            dip=ease(.01,.78,t)
            pose('Float',-4*dip,3*sin(w)*dip,shift=(0,0,-.063*dip))
            pose('Signal',scale=(1+.53*dip*(.55-.45*cos(3*w)),)*3)
            pose('Head',19*dip,3*sin(w),2*sin(w))
        if surge:pose('Rod',-27+6*sin(2*w),7*cos(w))
        for k,b in sides:
            kick=(18 if surge else 11)*k*sin(w-.69) if clip in ('Swim','Dash') else 0
            pose('Flipper'+b,kick+5*brace)
    if hero=='Organist':
        turn=clip=='Heal'
        for j in range(7):
            h=max(0,cos(2*w-j*tau/7))**3 if turn else 0
            pose('Pipe'+str(j),shift=(0,0,.037*h))
        if turn:
            angle=360*t+6*sin(w)
            pose('Crank',angle)
            pose('Wrist_L',-angle)
            pose('Head',-10*breath,-6*cos(w),11*sin(w))
            pose('Arm_R',-36-16*sin(w),21+12*cos(w))
        for k,b in sides:
            pose('Tail'+b,6*sin(w-.36)+6*brace+15*bite,k*(5*breath+5*brace))
            pose('Whisker'+b,4*breath,k*(4*breath+8*brace-7*bite))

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
        flourish.clips={'Idle':(103,117,127,99,86)[j],'Attack':(37,34,49,39,32)[j],'Death':34}
        deliver(name,sculpt,Lagoon,plant_motion=pair.flick if name=='Sundew' else garden.motion,
                pose_hook=flourish,post_animate=settle)
    else:
        j=town.index(name)
        perform.clips=dict(special[name].clips,Idle=(113,94,105)[j],Walk=(34,27,32)[j],Attack=(37,29,33)[j])
        perform.clips.update(({'Vent':51},{'Prepare':32,'Dash':20},{'Heal':42})[j])
        deliver(name,sculpt,Lagoon,pose_hook=perform,post_animate=settle)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in herbs+town if n in args] or herbs+town:
        if 'measure' in args:print(hero,sculpt(Lagoon()),flush=True)
        else:make(hero)
