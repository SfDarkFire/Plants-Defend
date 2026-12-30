"""Blender 5.3 gallery versions only. Pass -- measure or a subset of actor names."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path[:0]=[str(here.parent),str(here.parent/'Daylight')]
import Characters as base
import PoolPair as pair
import PoolPlants as garden
import PoolCrew as pool
from DayCast import *
import Daylight as studio
from GalleryFall import fall

base.BASE=here
base.OUT=here.parents[1]/'Assets/Art/Poolside/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
herbs=['Arrowleaf','Bladderwort','Pitcher','Thunderpear','Physalis']
crew=['Oarsman','Diver','Skimmer']
sides=studio.sides
brass='FFC451'
bronze='B35D28'

def face(s,x,y,z,b=1,iris=teal,angry=0,mouth=.009):
    studio.eye_face(s,x,y,z,b,iris,angry,mouth)
    if hero in ('Pitcher','Bladderwort'):
        original=s.bone
        for k,side in sides:
            s.skin('Eye'+side+original)
            for i in range(2):
                tube(s,[(x+k*.184*b,y-.012,z+.04*b),(x+k*.216*b,y+.006,z+(.057+i*.018)*b),
                    (x+k*.244*b,y+.017,z+(.064+i*.028)*b)],.007,ink,5)
        s.skin(original)
garden.face=face

def glint(s,p,r,c='FFFFEF'):
    s.orb(p,(r,.82*r,r),c,6,3)

def wire(s,points,r,c,n=5,axis=(0,0,1)):
    tube(s,points,r,c,n,axis)

def rim(s,center,r,wire,col,n=18):
    x,y,z=center
    tube(s,[(x+r*sin(tau*i/n),y,z+r*cos(tau*i/n)) for i in range(n+1)],wire,col,5)

def tilt(p):
    pivot=V((0,-.196,2.01))
    return Euler((-.082,-.137,.035)).to_matrix()@(V(p)-pivot)+pivot+V((0,0,.026))

def corolla(j):
    # Roll each lobe over its own lip. The front petal stands higher to clear the eyes.
    a=tau*j/7
    profile=[(.12,.595,.058,.035),(.269,.771,.133,.067),(.391,.918,.211,.078),
        (.507,.978,.235,.085),(.609,.95,.214,.081),(.665,.871,.186,.069),
        (.642,.802,.13,.049),(.592,.797,.079,.031),(.569,.839,.029,.019)]
    loops=[]
    for u,(r,z,width,thick) in enumerate(profile):
        dr,dh=(V(profile[min(8,u+1)][:2])-V(profile[max(0,u-1)][:2]))
        slope=atan2(dh,dr)
        ring=[]
        for i in range(12):
            b=tau*i/12
            lateral=width*sin(b)
            h=thick*(cos(b)-.37*sin(b)**2)
            dist=(r-h*sin(slope))*(.82 if j==0 else .96 if j in (1,6) else 1.05)
            height=z+h*cos(slope)+(.077 if j==0 else .017 if j in (1,6) else .042)
            ring.append(V((dist*sin(a)+lateral*cos(a),-dist*cos(a)+lateral*sin(a),height)))
        loops.append(ring)
    return loops

class PoolSculpt(studio.Carve):
    def __init__(self):
        studio.hero=hero
        super().__init__()
        self.plant=hero in herbs
        self.costume=not self.plant
        self.foundation=self.costume
        self.petal=-1
        self.extra=False
    def loft(self,loops,pigment,label='form'):
        bone=self.bone
        points=[V(p) for row in loops for p in row]
        x,y,z=sum(points,V())/len(points)
        side='L' if x>0 else 'R'
        if self.foundation:
            if hero=='Diver' or bone not in ('Head','Jaw'):return
            low=min(v.z for v in points)
            if low>=1.918 or label=='leaves':return
            if hero=='Skimmer':
                if label=='whiskers' or (label=='tube' and (1.58<low<1.649 or (low>1.693 and max(v.z for v in points)<1.86))):return
            loops=[[(p[0]*.936,p[1],1.548+(p[2]-1.548)*1.045) for p in row] for row in loops]
        if not self.extra:
            # Original builders apply transforms to streamed vertices. This version
            # retains section rings until the curve and triangle pass has run.
            if hero=='Arrowleaf':
                if bone=='Dart':loops=[[V(p)+V((.347,-1.03,.583)) for p in row] for row in loops]
                if bone=='Hood' and label=='orb' and .85<z<.97:self.skin('Eye'+side)
                if bone=='Stem' and label=='leaves' and abs(x)>.383:self.skin('Wing'+side)
            if hero=='Pitcher' and bone=='Nectar':
                q=Euler((0,0,pi*5/16)).to_matrix()
                loops=[[q@V(p) for p in row] for row in loops]
            if hero=='Bladderwort':
                if label=='flutes':
                    self.petal+=1
                    self.skin('Petal'+str(self.petal))
                    loops=corolla(self.petal)
                    colors=['A0153B','CE1A46','EF3256','FC475E','FF7567','FF9976','FFAC88','EC3C51','A11C3C']
                    pigment=lambda i,j:blend(colors[j],'FFE6BC',.24 if i==0 else .1 if i in (1,11) else 0)
                if label=='orb' and .84<z<.922 and self.petal>=0:return
                if bone=='Pearl':self.armour=True
                if label=='tube' and z>.94 and abs(x)>.22:self.skin('Curl'+side)
                if abs(x)>.465 and z>1.14:self.skin('Curl'+side)
            if hero=='Thunderpear' and bone=='Spark':self.armour=True
            if hero=='Physalis':
                if label=='orb' and y<-.572 and z>1.08:self.armour=True
                if label=='leaves' and z>1:self.skin('Sepal'+side)
                if bone=='Crown' and label=='tube' and y>.16 and z>1.32:self.skin('Vine')
            if hero=='Oarsman' and label=='body' and z>2.065:loops=[[tilt(p) for p in row] for row in loops]
            if hero=='Skimmer' and bone=='Head' and label=='orb' and z>1.91 and y<-.429:self.skin('Brow'+side)
            if hero=='Diver' and bone=='Head' and label=='orb' and 1.84<z<1.85:self.skin('Brow'+side)
            if hero=='Skimmer' and bone=='Wrist_L' and label=='tube' and len(loops[0])==3:self.armour=True
            if self.costume and bone=='Head':
                if label=='orb' and y<-.37 and 1.76<z<1.84:self.skin('Blink'+side)
                if label=='tube' and y<-.385 and 1.845<z<1.93:self.skin('Brow'+side)
                if hero=='Oarsman' and (label=='whiskers' or (label=='tube' and y<-.51 and 1.604<z<1.68)):self.skin('Curl'+side)
                if hero=='Skimmer' and label=='tube' and z>2.1:self.skin('Lock')
        super().loft(loops,pigment,label)
        self.skin(bone)
        v,cc,weights,l,q,g=self.parts[-1]
        # Run the rear strap straight from the back to the gunwale. The old
        # intermediate ring rose above both ends when the sailor bent forward.
        if hero=='Oarsman' and label=='tube' and callable(bone) and len(v)==8 and weights[0]=='Pelvis':
            del v[6],cc[6],weights[6]
        if label=='bolt':self.parts[-1]=v,cc,weights,l,0,g
        for j,row in enumerate(cc):
            for i,c in enumerate(row):
                a=tau*i/len(row)
                if l=='flutes':row[i]=tint(c,.94+.15*cos(3*a)+.19*sin(a)**6)
                if l=='hull' and j<8:row[i]=tint(c,1+.11*sin(5*a+j*.9))
                if hero=='Diver' and bone=='Head' and l=='body' and z>1.5:
                    row[i]=blend(c,'328C81',.59*max(0,sin(a*7+j*.51)*cos(3*a-.99*j))**2)
    def complete(self):
        self.parts.sort(key=lambda p:p[-1])
        return self.finish()

def sculpt(s):
    fn={'Arrowleaf':pair.arrowleaf,'Bladderwort':garden.bloom,'Pitcher':garden.pitcher,
        'Thunderpear':garden.thunderpear,'Physalis':garden.physalis,'Oarsman':pair.oarsman,
        'Diver':pool.diver,'Skimmer':pool.skimmer}[hero]
    fn(s)
    s.extra=True
    s.armour=False
    if hero in herbs:
        petals(s)
        foliage(s)
    else:outfit(s)
    return s.complete()


def foliage(s):
    # Follow the ridges of the sculpt itself, including the animated leaves.
    for v,c,w,l,q,g in list(s.parts):
        if l!='leaves' or len(v)<4 or max(p.z for row in v for p in row)<.193:continue
        if any(not isinstance(b,str) or b!=w[0] for b in w):continue
        if w[0] in ('Hood','Bow'):continue
        s.skin(w[0])
        s.armour=False
        vein=[row[0] for row in v]
        col='FFCA51' if w[0].startswith('Sepal') else '69B697' if hero=='Thunderpear' else 'CFDF62'
        s.sweep([(*p,.009-.005*i/len(v),.008-.004*i/len(v)) for i,p in enumerate(vein)],col,5,(0,0,1))
        if max(p.z for p in vein)<.28:continue
        for k,b in sides:
            for j in (1,2):
                ridge=v[j][0]
                end=v[j+1][k*2]
                mid=v[j][k].lerp(v[j+1][k],.48)
                wire(s,[ridge,mid,end],.005,col,4)
        if w[0].startswith('Wing') or w[0]=='Stalk':
            p=v[2][1]+V((0,0,.008))
            glint(s,p,.022,'72F3E2')
            glint(s,p+V((0,-.013,.018)),.009)

def petals(s):
    if hero=='Arrowleaf':
        hood=next(v for v,c,w,l,q,g in s.parts if l=='mantle')
        s.skin('Hood')
        wire(s,hood[2]+[hood[2][0]],.012,'BFDD47',6)
        for k,b in sides:
            s.pin('Eye'+b,(.153*k,-.369,.91),'Hood')
            glint(s,(.138*k,-.442,.884),.009)
            s.pin('Wing'+b,(.072*k,.09,.289),'Stem')
            s.skin('Bow')
            wire(s,[(.396,-.667+y,.583+z*k) for y,z in
                [(0,.019),(.008,.113),(.074,.21),(.166,.272),(.23,.252)]],.008,'E6FC62',6,(1,0,0))
            s.sweep([(.347+x,-.495,.583+.266*k,r,r) for x,r in
                [(-.046,.028),(-.029,.041),(.034,.04),(.053,.022)]],bronze,9)
            glint(s,(.396,-.502,.583+.266*k),.023,brass)
            s.skin('Dart')
            wire(s,[(.347+.044*k,-.824,.585),(.347+.066*k,-.862,.584),(.347,-1.025,.583)],.006,'B6FFFA',6,(0,0,1))
            s.skin('Root')
            for j in range(2):
                x=k*(.341+.044*j)
                glint(s,(x,-.32+.152*j,.281),.022,'72F3E2')
        s.skin('Hood')
        s.leaf([(-.002,-.54,1.103,.01,.01),(-.069,-.537,1.142,.04,.019),
                 (-.144,-.499,1.171,.051,.023),(-.223,-.417,1.195,.006,.003)],
                 (0,.28,.96),'95341F','FFC544',9)
        s.skin('Pull')
        for j in range(4):oval(s,.347,-.232,.547+.024*j,.069,.069,.007,'8FB82C',10)
    elif hero=='Bladderwort':
        lobes=[v for v,c,w,l,q,g in s.parts if l=='flutes']
        for i,v in enumerate(lobes):
            a=tau*i/7
            center=sum(v[0],V())/len(v[0])
            s.pin('Petal'+str(i),center,'Crown')
            for j in (4,6,8):
                wire(s,[row[j] for row in v[1:6]],.008,'F95D66' if j!=6 else 'FF997D',5,(cos(a),sin(a),0))
            for j,l in [(1,3),(10,4),(1,5),(11,5),(0,4),(6,2),(5,3),(7,3)]:
                glint(s,v[l][j],.021 if j%2 else .017,'BF2545')
        for k,b in sides:
            s.pin('Curl'+b,(.113*k,.034,.769),'Crown')
            for j in (0,1):oval(s,k*.495,.032,1.169+.026*j,.083,.086,.009,brass,12)
            s.skin('Crown')
            for j in range(3):glint(s,(k*(.209+.032*j),-.361+.021*j,.514+.025*(j%2)),.012,'FD6356')
            s.skin('Stalk')
            tube(s,[(k*x,-.23,z) for x,z in [(.272,.216),(.426,.345),(.576,.399),
                (.706,.332),(.771,.233),(.749,.162)]],.01,'A5D953',5)
        s.skin('Pearl')
        for k,b in sides:
            glint(s,(k*.226,-.169,1.366),.026)
            glint(s,(k*.187,-.175,1.408),.014,'DAFFFF')
    elif hero=='Pitcher':
        cup=next(v for v,c,w,l,q,g in s.parts if l=='cup')
        s.skin('Crown')
        for j,c in [(8,'E1EF56'),(6,'FFA56D')]:
            wire(s,cup[j]+[cup[j][0]],.012,c,6)
        for i in range(0,32,3):
            glint(s,cup[5][i],.014,'FFB571')
        for k,b in sides:
            for j in range(3):
                glint(s,(k*(.167+.026*j),-.451+.011*j,.541+.016*(j%2)),.012,'FF984D')
        s.skin('Lid')
        for k,b in sides:
            for j in range(3):
                a=.12+.14*j
                wire(s,[(a-.083,.03,1.482-.029*j),(a+.043,.02+.12*k,1.493-.041*j),
                       (a+.144,-.013+.227*k,1.462-.063*j)],.009,'B0D74C',5)
        rim(s,(-.147,.038,1.397),.056,.017,bronze)
        s.skin('Crown')
        # A visible pool of nectar sits below the handle, inside the pouring lip.
        s.orb((0,0,.901),(.273,.269,.029),'8C3039',19,4)
        s.pin('Bloom',(0,-.441,.216),'Root')
        for i in range(5):
            a=tau*(i+.5)/5
            s.orb((.102*sin(a),-.441,.216+.09*cos(a)),(.037,.017,.05),'FFD67B',7,4,(0,a*180/pi,0))
        s.skin('Nectar')
        glint(s,(.676,-.464,.919),.014)
    elif hero=='Thunderpear':
        for k,b in sides:
            s.skin('Left' if k<0 else 'Right')
            for j in range(3):
                t=.283+j*.096
                wire(s,[(k*(t-.018),-.013,1.463-j*.076),(k*(t+.039),-.017,1.442-j*.076),
                       (k*(t+.086),-.017,1.43-j*.076)],.007,'59DDA8',5)
            rim(s,(.295*k,-.022,1.503),.111,.014,bronze)
            for j in (0,1):
                glint(s,(k*(.246+.025*j),-.095,1.547-.019*j),.014)
            s.pin('Leaf'+b,(.091*k,-.19,.119),'Root')
            s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.055,-.192,.119,.022,.021),
                   (.184,-.371,.151,.117,.038),(.289,-.518,.198,.116,.039),(.447,-.521,.162,.055,.027),
                   (.514,-.559,.104,.006,.006)]],(.74*k,-.54,.12),'105654','38B694',9)
        s.skin('Crown')
        for i in range(10):
            a=tau*i/10
            glint(s,(.141*sin(a),.032-.127*cos(a),1.172),.016,'FFE173')
        # Bicolour freckles track the ridges of the pear, below and outside the eyes.
        for k,b in sides:
            for x,y,z in [(.22,-.386,.491),(.257,-.379,.53),(.314,-.34,.494),
                          (.151,-.239,.901),(.12,-.228,.955),(.169,-.212,.932)]:
                glint(s,(k*x,y,z),.015,'E57711')
        s.armour=True
        s.skin('Spark')
        for k in (-1,1):
            wire(s,[(.273*k,-.002,1.508),(.146*k,-.012,1.529),(.083*k,.001,1.502),
                 (.012*k,-.005,1.576)],.008,'1ECBCD',6)
    else:
        s.pin('Vine',(-.319,.219,1.01),'Crown')
        for k,b in sides:
            s.pin('Sepal'+b,(.09*k,.31,.944),'Crown')
            wire(s,[(k*x,y,z) for x,y,z in [(.218,.135,.991),(.334,-.027,1.001),
                (.466,-.273,1.092),(.584,-.447,1.244),(.726,-.436,1.358)]],.009,'FFCC66',6,(1,0,0))
        s.skin('Crown')
        for r,y,col in [(.275,-.533,'FFC342'),(.223,-.588,'FFAA37'),(.204,-.593,'FCDE63')]:
            rim(s,(0,y,1.206),r,.012,col,24)
        husk=next(v for v,c,w,l,q,g in s.parts if l=='papery husk')
        for i in range(0,40,5):
            for k in (-1,1):
                wire(s,[husk[2][i],husk[3][(i+k)%40],husk[4][(i+2*k)%40]],.007,'FFBD4A',5,(1,0,0))
            glint(s,(.246*sin(i*tau/40),-.562,1.206+.246*cos(i*tau/40)),.018,brass)
        s.armour=True
        s.skin('Crown')
        glint(s,(.034,-.693,1.236),.019,'FFFCE6')


def outfit(s):
    diver=hero=='Diver'
    for k,b in sides:
        s.pin('Blink'+b,(.10*k,-.6,1.785) if diver else (.11*k,-.439,1.82),'Head')
        s.pin('Brow'+b,(k*.104,-.556 if diver else -.457,1.864),'Head')
        if hero=='Oarsman':s.pin('Curl'+b,(k*.055,-.456,1.66),'Head')
    if hero=='Oarsman':
        s.skin('Pelvis')
        hull=next(v for v,c,w,l,q,g in s.parts if l=='hull')
        for j,c in [(3,'753729'),(7,'EC9549'),(11,'FFC950')]:
            ring=[(p.x*1.009,(p.y-.065)*1.009+.065,p.z) for p in hull[j]]
            wire(s,ring+[ring[0]],.01,c)
        for i in [3,7,13,17]:
            tube(s,[(hull[j][i].x*1.019,hull[j][i].y*1.019,hull[j][i].z) for j in (1,4,8,11)],.013,bronze)
        s.skin('Head')
        for k,b in sides:
            s.skin('Curl'+b)
            s.sweep([(x*k,y,z,w,w) for x,y,z,w in [(.109,-.548,1.601,.021),
                (.198,-.523,1.56,.024),(.247,-.511,1.582,.016),(.238,-.507,1.623,.004)]],'549797',6)
        s.skin('Head')
        for z,r,c in [(2.002,.398,'FEE391'),(2.059,.292,'FF9C42'),(2.194,.277,'BE7127')]:
            wire(s,[tilt((r*sin(i*tau/20),-.196-.897*r*cos(i*tau/20),z)) for i in range(21)],.009,c)
        for k,b in sides:
            s.pin('Ribbon'+b,tilt((.073*k,.052,2.1)),'Head')
            s.sweep([(*tilt((x*k,y,z)),u,v) for x,y,z,u,v in [(.031,.035,2.109,.025,.02),
                (.085,.14,2.081,.051,.016),(.107,.213,2.029,.056,.013),(.154,.307,2.004,.041,.009)]],'CC3427',6)
            s.skin('Brow'+b)
            tube(s,[(x*k,y,z) for x,y,z in [(.026,-.463,1.885),(.109,-.49,1.924),(.177,-.459,1.934)]],.009,'377273')
        s.skin('Back')
        for k,b in sides:
            for j in range(3):glint(s,(k*(.188-.012*j),-.311+.029*j,1.149+.036*j),.009,'FFD884')
        s.skin('Wrist_R')
        for i in range(5):oval(s,-.566,-.281,.794+.031*i,.036,.035,.01,'FFC86D',8)
        for k,b in sides:
            tube(s,[(-.566+k*x,-.302,z) for x,z in [(0,.048),(.049,.162),(0,.283)]],.008,'FFE9A8',5)
        glint(s,(-.566,-.31,.158),.023)
        return
    s.skin('Back')
    for k,b in sides:
        for i in range(3):glint(s,(k*(.139+i*.014),-.197-i*.022,1.027+i*.051),.009,'FFDA91')
        s.skin('Arm_'+b)
        s.sweep([(.336*k,-.061,1.132,.112,.115),(.346*k,-.062,1.11,.13,.119),
            (.367*k,-.06,1.068,.127,.121),(.374*k,-.06,1.058,.113,.108)],
            'FFBD37' if diver else '95C6CE',10)
        s.skin('Shoe_'+b)
        oval(s,.158*k,-.026,.061,.148,.23,.012,'ECAD49' if diver else 'FEB347',12)
        for j in range(3):glint(s,(.158*k+.065*(j-1),-.196+.02*abs(j-1),.137),.016,'B88642' if diver else 'FFBC53')
        s.skin('Wrist_'+b)
        x,y,z=(.462,-.392,1.105) if k>0 and not diver else (.429*k,-.199,.754)
        for j in range(3):
            s.orb((x+k*.031,y-.078,z-.1+.045*j),(.059,.034,.027),'397E79' if diver else 'FF8532',6,3,p=.71)
        s.skin('Back')
    if diver:
        s.skin('Head')
        rim(s,(0,-.537,1.727),.257,.009,'FFB450',24)
        for k,b in sides:
            wire(s,[(k*x,y,z) for x,y,z in [(.085,-.157,2.169),(.198,-.181,2.119),(.285,-.168,2.044),(.33,-.168,1.914)]],.014,brass,6,(0,1,0))
            for i in range(6):
                a=tau*i/6
                glint(s,(k*.415,-.168+.142*sin(a),1.757+.141*cos(a)),.015,'F5BE67')
        s.skin('Back')
        for i in range(4):oval(s,0,.373+.031*sin(i*.88),1.346+.048*i,.058,.06,.012,'596862',9)
        for i in range(9):
            a=tau*i/9
            glint(s,(.328*sin(a),-.104-.273*cos(a),1.346),.023,'FFE088')
        rim(s,(0,-.298,1.102),.093,.014,bronze,14)
        s.orb((0,-.294,1.102),(.081,.012,.08),'FFEBAB',12,4)
        for i in range(7):
            a=(i-3)*.57
            glint(s,(.065*sin(a),-.31,1.102+.067*cos(a)),.008,'374B4F' if i<5 else 'DE4127')
        s.pin('Needle',(0,-.322,1.102),'Back')
        tube(s,[(0,-.32,1.096),(.035,-.32,1.145)],.009,'AC3823',6)
        glint(s,(0,-.33,1.102),.016,bronze)
    else:
        s.pin('Lock',(0,-.224,2.073),'Head')
        for j in range(3):
            x=.076*(j-1)
            tube(s,[(x-.052,-.323,2.087),(x-.029,-.311,2.168),(x+.062,-.25,2.227),(x+.121,-.196,2.258)],.012,'3D958E',6)
        s.skin('Head')
        wire(s,[(.286*sin(t),-.394-.188*cos(t),2.047) for t in [(j-8)*.19 for j in range(17)]],.009,'FFC24A')
        s.skin('Back')
        tube(s,[(-.126,-.237,1.145),(-.109,-.229,1.018),(0,-.227,.984),(.115,-.229,1.018),(.126,-.237,1.145)],.009,'B4CE9F')
        wire(s,[(-.124,-.237,1.14),(0,-.248,1.126),(.124,-.237,1.14)],.011,'60ADB1')
        for k,b in sides:
            for j in range(3):glint(s,((.108-.018*j)*k,-.24,1.066-.013*j),.008,brass)
        s.skin('Wrist_L')
        for i in range(5):oval(s,.474,-.445,.516+i*.032,.034,.034,.008,brass,8)
        for i in range(16):
            a=tau*i/16
            glint(s,(.474+.238*signed(sin(a),.49),-.475,1.706+.352*signed(cos(a),.49)),.013,'FFE382')
        s.armour=True
        for x,y,z in [(.42,-.393,1.833),(.571,-.384,1.654)]:
            for k in (-1,1):
                s.orb((x+k*.031,y-.021,z+.024),(.036,.012,.064),'FE9726',6,3,(0,27*k,0))


def sway(rig,pose,clip,t,w,ease):
    attack=clip=='Attack'
    pull=ease(.03,.33,t)-ease(.34,.51,t) if attack else 0
    snap=ease(.33,.48,t)-ease(.5,.83,t) if attack else 0
    pulse=sin(w-.69)+.23*sin(2*w+.2)
    blink=ease(.636,.657,t)-ease(.666,.709,t) if clip=='Idle' else .42*pull
    if clip=='Death':blink=ease(.08,.51,t)
    for bone in rig.pose.bones:
        if bone.name.startswith('Eye'):pose(bone.name,scale=(1,1-.962*blink,1))
    if hero=='Arrowleaf':
        for k,b in sides:pose('Wing'+b,6*pulse+20*pull-17*snap,k*3*sin(w),k*(4*sin(w)+14*snap))
        if attack:
            release=ease(.41,.5,t)-ease(.54,.65,t)
            pose('Bow',8*pull-9*snap,2*pull,shift=(0,-.142*pull+.026*snap,0))
            pose('Tip',-11*pull+19*snap+3*sin(3*w)*snap)
            pose('Dart',shift=(0,-.62*release,0),scale=(1-.999*(ease(.445,.498,t)-ease(.751,.985,t)),)*3)
    elif hero=='Bladderwort':
        for j in range(7):
            a=tau*j/7
            extent=(3*sin(w+.72*j)+12*pull-16*snap)*(.31 if j==0 else 1)
            pose('Petal'+str(j),-extent*cos(a),-extent*sin(a))
        for k,b in sides:pose('Curl'+b,6*sin(w-.9),k*(5*pulse+17*pull-21*snap))
        if attack:pose('Pearl',0,8*pulse,shift=(0,-.24*snap,.137*pull),
            scale=(1+.122*pull-.995*(ease(.37,.54,t)-ease(.68,.995,t)),)*3)
    elif hero=='Pitcher':
        pose('Bloom',9*pulse,5*sin(w),16*sin(w))
        pose('Lid',5*pulse+17*snap,9*sin(w-.61)-39*pull+18*snap,4*sin(w))
        if clip=='Idle':pose('Nectar',shift=(0,0,-.016*sin(2*w)),scale=(1,1+.126*sin(2*w),1))
    elif hero=='Thunderpear':
        for k,b in sides:pose('Leaf'+b,4*pulse,k*(7*sin(w-.7)+15*pull-23*snap))
        if attack:
            pose('Spark',0,18*sin(5*w)*snap,scale=(1+.76*snap,1.08+.31*sin(w*7),1+snap))
            pose('Crown',-7*pull+6*snap,7*snap*sin(w*6),9*sin(w))
    else:
        for k,b in sides:pose('Sepal'+b,4*pulse,k*(4*sin(w)+15*pull-27*snap))
        pose('Vine',4*sin(w),-6*pulse+31*pull-22*snap,7*sin(w))

special={'Oarsman':pair.stroke,'Diver':pool.dive,'Skimmer':pool.sweep_net}
def act(rig,pose,clip,t,w,ease):
    if clip=='Death':return
    special[hero](rig,pose,clip,t,w,ease)
    crush=ease(.09,.32,t)-ease(.35,.52,t) if clip=='Attack' else 0
    drive=ease(.33,.51,t)-ease(.54,.98,t) if clip=='Attack' else 0
    bob=sin(2*w-.84) if clip=='Walk' else sin(w-.94)
    close=ease(.66,.683,t)-ease(.701,.738,t) if clip=='Idle' else .44*drive
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.952*close,1))
        pose('Brow'+b,0,k*(6*bob+17*crush),shift=(0,0,.013*bob-.017*drive))
    if clip=='Idle':
        pose('Head',2*sin(w-.6),3*sin(w),10*sin(w+.58))
        pose('Jaw',6+4*bob)
    if clip=='Attack':
        pose('Head',-11*crush+16*drive,3*sin(w),-9*crush+6*drive)
        pose('Jaw',7+26*crush+17*drive-11*sin(2*w)*drive)
    if hero=='Oarsman':
        for k,b in sides:
            pose('Ribbon'+b,-12*bob+6*sin(3*w),k*13*sin(w),k*14*drive)
            pose('Curl'+b,3*bob,k*(9*bob+12*crush-11*drive))
        if clip=='Idle':
            pose('Wrist_R',1+3*sin(w),-2+2*cos(w))
            pose('Arm_L',4*sin(w),-5)
        if clip=='Row':
            pose('Back',9*sin(w-.28),-7+2*sin(w),12*cos(w+.13))
            pose('Head',-7*sin(w-.67),6,-11*cos(w-.3))
            pose('Wrist_R',17-34*cos(w),8+54*max(0,-sin(w))**1.25,8*sin(2*w))
            pose('Arm_L',-8*sin(w),-12+6*cos(w))
    elif hero=='Diver':
        pose('Needle',0,13*sin(3*w)+26*drive+4*sin(6*w))
        if clip=='Walk':
            pose('Back',4+3*bob,6*sin(w),-7*cos(w))
            pose('Head',-3*bob,-4*sin(w-.53),6*cos(w-.32))
        if clip in ('Dive','Swim','Surface'):
            u=1 if clip=='Swim' else ease(0,1,t) if clip=='Dive' else 1-ease(0,1,t)
            phase=w if clip=='Swim' else 0
            for k,b in sides:
                pose('Wrist_'+b,19*k*cos(phase-.55)*u,0,k*11*sin(phase)*u)
                pose('Shoe_'+b,(19+12*k*sin(phase-.62))*u)
    else:
        hit=sin(pi*ease(.32,.68,t)) if clip=='Catch' else 0
        pose('Lock',12*bob-25*hit+22*crush-18*drive,7*sin(w-.68))
        if clip=='Idle':
            pose('Arm_L',-3,-9+2*sin(w))
            pose('Wrist_L',-5+4*bob,19+3*cos(w))
            pose('Elbow_L',-5+3*sin(w),2)
        elif clip=='Walk':
            pose('Wrist_L',-6*cos(w),16+4*sin(w))
        if clip=='Catch':
            pose('Back',5*sin(w)-12*hit,7*hit,-11*sin(pi*t))
            pose('Arm_R',14*hit,-4*hit)
            pose('Wrist_L',30*sin(pi*t)+26*hit,-26*sin(pi*t),8*sin(w))

def settle(scene,rig,obj):
    if hero in crew:fall(scene,rig,obj)
    root=rig.pose.bones['Root']
    up=root.bone.matrix_local.to_quaternion().inverted() @ V((0,0,1))
    for clip in bpy.data.actions:
        if hero in crew and clip.name=="Death":continue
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
        sway.clips={'Idle':(91,111,125,83,106)[j],'Attack':(32,42,38,33,45)[j],'Death':34}
        highlight=garden.highlight if name in ('Bladderwort','Thunderpear','Physalis') else None
        deliver(name,sculpt,PoolSculpt,plant_motion=pair.shoot if name=='Arrowleaf' else garden.dance,
            pose_hook=sway,finish=highlight,post_animate=settle)
    else:
        j=crew.index(name)
        act.clips=dict(special[name].clips,Idle=(101,115,92)[j],Walk=(29,36,31)[j],Attack=(34,39,33)[j])
        deliver(name,sculpt,PoolSculpt,finish=separate if name=='Skimmer' else None,pose_hook=act,post_animate=settle)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in herbs+crew if n in args] or herbs+crew:
        if 'measure' in args:print(hero,sculpt(PoolSculpt()),flush=True)
        else:make(hero)
