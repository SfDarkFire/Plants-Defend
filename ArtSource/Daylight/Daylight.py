"""Blender 5.3, background only. New meshes live exclusively under Daylight.
Use -- followed by a subset of names to iterate, or -- measure for the topology report.
"""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
import Characters as base, DayCast as day
from DayCast import *
from MistCrew import toe_clearance
from GalleryFall import fall as gallery_fall

base.BASE=Path(__file__).resolve().parent
base.OUT=base.BASE.parents[1]/'Assets/Art/Daylight/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
botanical=['Halo','Pod','Bastion','Chime','Ember','Thorn','Duet']
town=['Gardener','Rivets','Courier','Apiarist','Potter']
sides=((-1,'R'),(1,'L'))

def vec(p):return V(p[:3])
def curve(a,b,c,d,t):
    return b+((c-a)+((2*a-5*b+4*c-d)+(3*(b-c)+d-a)*t)*t)*(.5*t)

class Carve(Sculpt):
    def __init__(self):
        super().__init__()
        self.parts=[]
        self.armour=False
        self.leaf_index=0
        self.costume=False
        self.details=False
        self.kind=hero
        self.plant=hero in botanical
    def pin(self,name,at,parent):
        if name not in self.skeleton:self.joint(name,at,V(at)+V((0,0,.071)),parent)
        self.skin(name)
    def loft(self,loops,pigment,label='form'):
        # Preserve the ring colour breaks, hierarchy and exact closure of the approved sculpt.
        n=len(loops[0])
        m=len(loops)
        weights=[self.bone(j) if callable(self.bone) else self.bone for j in range(m)]
        palette=colors.get(hero,{}) if not self.costume else {}
        cc=[[rgb(palette.get(c,c)) for c in [(pigment(i,j) if callable(pigment) else pigment) for i in range(n)]] for j in range(m)]
        v=[[V(p) for p in ring] for ring in loops]
        center=sum((q for row in v for q in row),V())/(m*n)
        x,y,z=center
        # The angled first ring of a stem sits inside the rosette. Lock this ring
        # to the root, so a recoiling head cannot drag it under the floor.
        if self.plant and self.bone=='Stalk' and label=='tube' and sum(p.z for p in v[0])/n<.11:
            weights[0]='Root'
            for p in v[0]:p.z=max(.006,p.z)
        if not self.plant and not self.costume:
            if self.bone=='Head':
                if hero!='Gardener' and (label=='leaves' or (label=='orb' and z>2.005)):return
                if hero!='Gardener' and z>1.977 and label=='tube':return
                if label=='whiskers' or (label=='tube' and y<-.522 and 1.61<z<1.665):
                    weights=['Curl'+('L' if x>0 else 'R')]*m
                if label=='orb' and 1.79<z<1.85 and y<-.38:
                    weights=['Blink'+('L' if x>0 else 'R')]*m
                if label=='tube' and 1.875<z<1.93 and y<-.39:
                    weights=['Brow'+('L' if x>0 else 'R')]*m
                if hero=='Gardener' and (label=='leaves' or (label=='orb' and z>2.01)):
                    weights=['Sprout']*m
            if hero=='Apiarist' and str(self.bone).startswith('Wrist'):return
            if hero=='Courier' and str(self.bone).startswith('Shoe') and label=='orb':return
        if not self.details:
            if hero=='Pod' and self.bone=='Crown':
                if label=='orb' and z>.9:weights=['Eye'+('L' if x>0 else 'R')]*m
                if label=='leaves':weights=['Fin'+('L' if x>0 else 'R')]*m
            if hero=='Halo' and self.bone=='Crown' and label=='tube' and m==10:
                weights=['Loop'+('L' if x>0 else 'R')]*m
            if hero=='Chime' and label=='body' and m==3 and self.bone=='Crown':return
            if hero=='Thorn' and self.bone=='Crown' and label=='leaves':
                a=round((atan2(x,-y)/tau*12-.5))%12
                weights=['Blade'+str(a)]*m
            if hero=='Courier' and self.costume:
                if label=='leaves':weights=['Tail'+('L' if x>0 else 'R')]*m
                if self.bone=='Pelvis':weights=['Satchel']*m
            if hero=='Apiarist' and self.costume and self.bone=='Back' and y>.22:weights=['Hive']*m
            if hero=='Potter' and self.costume and label=='leaves':weights=['Sprout']*m
        # Darker undersides, warm tips and a cool reflected-light band on the crown.
        if self.plant and label in ('leaves','body','shell','hood'):
            for j,row in enumerate(cc):
                for i,p in enumerate(v[j]):
                    u=j/(m-1)
                    warm=.11*sin(pi*u)**2
                    side=.06*sin(3*tau*i/n) if label=='leaves' else 0
                    shade=.83+.24*u+.055*cos(tau*i/n)+side
                    r,g,b=row[i]
                    row[i]=(r*(shade+warm),g*shade,b*(shade+.14*(1-u)))
        # Reserve radial tessellation for the silhouette and long, curving profiles.
        diag=max((p-center).length for ring in v for p in ring)
        quality=(1+min(diag,.54)*2)*(1.36 if label in ('whiskers','hood','shell','leaves','body') else 1)
        if label=='crystal':quality=0
        self.parts.append((v,cc,weights,label,quality,self.armour))
    def finish(self):
        # Spend the remaining budget on high-curvature arcs. No decimation at export.
        from heapq import heappush,heappop
        # Refine the profile as well as the circumference. Keep short bevels and metal
        # edges sharp. Insert at the longest spans first, before distributing radial cuts.
        spans=[]
        estimate=sum(2*len(p[0])*len(p[0][0])-4 for p in self.parts)
        for i,(v,c,w,label,importance,gear) in enumerate(self.parts):
            if label in ('crystal','form') or len(v)<3:continue
            for j in range(len(v)-1):
                if w[j]!=w[j+1]:continue
                gap=max((a-b).length for a,b in zip(v[j],v[j+1]))
                if gap<.029:continue
                rank=gap*(1.64 if label in ('leaves','whiskers','hood') else 1)
                if label=='tube' and len(v)>5:rank*=1.32
                spans.append((rank,i,j))
        cuts=[]
        for rank,i,j in sorted(spans,reverse=True):
            cost=2*len(self.parts[i][0][0])
            if estimate+cost>10620:continue
            estimate+=cost
            cuts.append((i,j))
        for i,j in sorted(cuts,reverse=True):
            v,c,w,label,importance,gear=self.parts[i]
            a,b=v[j],v[j+1]
            prev=v[max(0,j-1)]
            following=v[min(len(v)-1,j+2)]
            def mid(p,x,y,q):
                r=(x+y)*.5
                d=curve(p,x,y,q,.5)-r
                # Do not let an uneven profile overshoot its neighbouring bevel.
                limit=(x-y).length*.17
                return r+(d.normalized()*limit if d.length>limit else d)
            v.insert(j+1,[mid(*col) for col in zip(prev,a,b,following)])
            c.insert(j+1,[blend(x,y,.5) for x,y in zip(c[j],c[j+1])])
            w.insert(j+1,w[j])
        sizes=[];q=[];total=0
        for i,(v,c,w,label,importance,gear) in enumerate(self.parts):
            m,n=len(v),len(v[0])
            total+=2*m*n-4
            sizes.append(n)
            if importance:heappush(q,(-importance/n,i))
        print(hero,'detail base',total,flush=True)
        while q and total<12540:
            _,i=heappop(q)
            v,c,w,label,importance,gear=self.parts[i]
            n=len(v[0]);m=len(v)
            step=2 if n%2==0 else 1
            if sizes[i]+step>2*n or total+2*step*m>12560:continue
            sizes[i]+=step;total+=2*step*m
            heappush(q,(-importance/sizes[i],i))
        if total>13000:raise ValueError((hero,total))
        split=0
        for i,(v,c,w,label,quality,gear) in enumerate(self.parts):
            if gear and not split:split=len(self.v)
            n=len(v[0]);count=sizes[i]
            if count!=n:
                vv=[];cc=[]
                for row,pig in zip(v,c):
                    pts=[];col=[]
                    for j in range(count):
                        u=j*n/count;k=int(u);t=u-k
                        pts.append(curve(row[k-1],row[k],row[(k+1)%n],row[(k+2)%n],t))
                        col.append(blend(pig[k],pig[(k+1)%n],t))
                    vv.append(pts);cc.append(col)
                v,c=vv,cc
            self.skin(lambda j:w[j])
            super().loft(v,lambda k,j:c[j][k],label)
        if split:day.Tailor.split=split
        unknown=set(a for a in self.w if isinstance(a,str))-set(self.skeleton)
        if unknown:raise ValueError(unknown)
        return total

    def leaf(self,points,width,c,tip,n=8):
        if not self.plant or self.details:
            return super().leaf(points,width,c,tip,n)
        # Cross-section with a central crease, pale narrow margin and darker underside.
        mid=[];loops=[]
        w=V(width).normalized()
        prev=None
        for j,(x,y,z,span,h) in enumerate(points):
            d=(vec(points[min(j+1,len(points)-1)])-vec(points[max(0,j-1)])).normalized()
            up=d.cross(w).normalized()
            if (prev is None and (up.z<-.01 or (abs(up.z)<.01 and up.y>0))) or (prev is not None and up.dot(prev)<0):up=-up
            prev=up
            a=V((x,y,z))
            mid.append(a+up*h*1.22)
            loops.append([a+w*span*sin(t)+up*h*(cos(t)+.23*cos(t)**7-.32*sin(t)**2)
                          for t in (tau*i/n for i in range(n))])
        def shade(i,j):
            a=tau*i/n
            col=blend(c,tip,(j/(len(points)-1))**1.36)
            return tint(col,.82+.185*cos(a)+.21*abs(sin(a))**10+.33*max(0,cos(a))**18)
        self.loft(loops,shade,'leaves')
        weights=self.parts[-1][2]
        saved=self.bone
        self.skin(weights[0])
        if max(p[3] for p in points)>.079:
            vein=blend(tip,'FFF78E',.19)
            self.sweep([(*p,r,r) for p,r in [(p,.009*(1-.73*j/(len(mid)-1))) for j,p in enumerate(mid)]],vein,5,tuple(w))
            if self.bone=='Root' and self.leaf_index%2==0:
                for k in (-1,1):
                    edge=loops[-2][k*max(1,n//4)]
                    tube(self,[mid[1],mid[2].lerp(loops[2][k],.8),edge],.0037,vein,4,tuple(w))
            self.leaf_index+=1
        self.skin(saved)

def eye_face(s,x,y,z,b=1,iris=teal,angry=0,mouth=.009):
    parent=s.bone
    for k,side in sides:
        a=k*angry*11
        rot=(-7,a,14*k)
        def ball(dx,dy,dz,w,d,h,col,n=10,m=6):
            s.orb((x+k*dx*b,y+dy*b,z+dz*b),(w*b,d*b,h*b),col,n,m,rot)
        # Eyes close on their own centres. Brows follow the main head.
        s.pin('Eye'+side+parent,(x+k*.128*b,y,z),parent)
        ball(.128,.012,0,.103,.045,.112,'1E2737')
        ball(.128,-.002,-.008,.097,.045,.103,'FFF2C4')
        ball(.112,-.028,-.012,.076,.039,.096,iris)
        ball(.111,-.051,-.002,.058,.027,.077,'0E2930',9,5)
        ball(.091,-.074,.039,.022,.011,.025,'FFFFFF',7,4)
        ball(.136,-.076,-.032,.011,.006,.012,'BAFBEA',6,3)
        if hero in ('Halo','Chime','Duet'):
            for j in (0,1):
                tube(s,[(x+k*.191*b,y,z+.065*b),(x+k*.22*b,y+.023*b,z+(.06+j*.02)*b),
                    (x+k*(.244+j*.014)*b,y+.035*b,z+(.071+j*.037)*b)],.008*b,ink,5)
        s.skin(parent)
        s.sweep([(x+k*u*b,y+d*b,z+(v+angry*a)*b,r*b,r*b) for u,d,v,a,r in
            [(.035,-.028,.138,-.062,.009),(.112,-.023,.166,-.044,.021),(.196,.025,.146,.014,.017),(.24,.062,.109,.074,.004)]],
            '9C5320' if hero=='Halo' else dark,7)
    tube(s,[(x+dx*b,y-mouth*b,z+(dz-.014*angry)*b) for dx,dz in [(-.059,-.119),(-.035,-.136),(0,-.14),(.035,-.136),(.059,-.119)]],b*.012,'632B26',6)

day.face=eye_face
def botany(s):
    if hero=='Pod':pod(s)
    else:plant(s,hero)
    s.details=True
    if hero=='Pod':
        for k,b in sides:
            s.pin('Eye'+b,(.176*k,-.369,.972),'Crown')
            s.pin('Fin'+b,(k*.143,.138,.76),'Crown')
            s.skin('Crown')
            for j in range(3):
                x=.261+.037*j
                s.orb((x*k,-.373+.038*j,.872+.017*(j%2)),(.012,.009,.014),'A5E383',6,3)
            for i in range(6):
                a=tau*i/6
                s.orb((k*.548,.1*sin(a),.78+.1*cos(a)),(.014,.017,.017),'FFE393',6,3)
            s.sweep([(.576*k,0,.78,.039,.039),(.587*k,0,.78,.045,.045),(.592*k,0,.78,.029,.029)],'AC4A29',8)
            tube(s,[(.486*k,-.043,.832),(.492*k,-.019,.94),(.448*k,.013,1.016)],.013,'FFE1A8',6)
        for label in ('hood','shell'):
            for v,c,w,l,_,_ in list(s.parts):
                if l!=label:continue
                s.skin(w[0])
                n=len(v[0])
                for i in range(0,n,4):
                    pts=[]
                    for j in range(2,len(v)):
                        p=v[j][i]
                        d=V((p.x,p.y,.39 if l=='hood' else -.19 if w[0]=='Lip' else .17))
                        pts.append(p+d.normalized()*.002)
                    tube(s,pts,.0065,'5DCC9D' if l=='hood' else '389585',5,(1,0,0))
        s.skin('Tendril')
        tube(s,[(.005,-.023,1.217),(.053,-.011,1.282),(.085,-.002,1.365),
                (.069,.001,1.415),(.03,.004,1.453),(-.048,.006,1.468)],.008,'AEDB59',6)
    if hero=='Halo':
        for k,b in sides:
            s.pin('Loop'+b,(0,0,1.69),'Crown')
            s.orb((k*.299,-.008,1.431),(.034,.024,.035),'F4A046')
            s.orb((k*.29,-.03,1.448),(.011,.007,.012),'FFF4BD',6,3)
            tube(s,[(k*x,-.014,z) for x,z in [(.012,1.704),(.12,1.681),(.241,1.615),(.32,1.519),(.344,1.449)]],.006,'FFD18A',6)
        s.skin('Crown')
        for a in [tau*(i+.5)/12 for i in range(12)]:
            if cos(a)>.8:continue
            for j in range(3):
                r,z=[(.361,1.027),(.41,1.207),(.336,1.373)][j]
                s.orb((sin(a)*r,-cos(a)*r*.9,z),(.014,.012,.034),'FFF084',6,4,(0,12,0))
        for k,b in sides:
            for j in range(3):
                s.orb((k*(.197+.026*j),-.323+.021*j,1.076+.037*(j%2)),(.012,.013,.012),'FFF289',6,3)
            tube(s,[(k*x,-h,z) for x,z,h in [(.007,.802,.023),(.154,.879,.145),(.36,.934,.172),(.459,1.07,.138),(.495,1.173,.088)]],.009,'FFD05B',5)
        for j in range(3):oval(s,0,0,1.635+.032*j,.076,.076,.009,'FFBC60',16)
    if hero=='Bastion':
        s.pin('Visor',(0,-.291,.887),'Tip')
        a=[tau*i/32 for i in range(32)]
        rows=[(.531,.405,.761,'244930'),(.598,.456,.776,'456F23'),(.643,.495,.802,'BCD65A'),(.631,.49,.84,'DCF173'),(.58,.467,.866,'689831')]
        s.loft([[(x*sin(u),-y*cos(u)-.092*max(0,cos(u))**6,z+.062*sin(u)**2) for u in a] for x,y,z,c in rows],lambda i,j:rows[j][3])
        s.skin('Tip')
        for i in range(9):
            u=(i+.5)*tau/9
            tube(s,[(sin(u)*r,-cos(u)*r*.78,z) for r,z in [(.535,.936),(.464,1.064),(.302,1.172),(.117,1.21)]],.012,'90B23E',6)
            s.sweep([(r*sin(u),-r*.76*cos(u),z,w,w,c) for r,z,w,c in [(.222,1.14,.097,'4C832C'),(.29,1.213,.068,'9BAE37'),(.324,1.272,.03,'F0CF59'),(.358,1.32,.004,'FFEF91')]],lime,9,(cos(u),sin(u),0))
        s.skin('Crown')
        for i in range(19):
            u=tau*i/19
            if cos(u)>.66:continue
            pts=[(x*signed(sin(u),.73),-y*signed(cos(u),.73),z) for x,y,z in
                 [(.467,.324,.158),(.549,.393,.409),(.531,.389,.604),(.505,.377,.749)]]
            tube(s,pts,.008,'974828',5,(cos(u),sin(u),0))
        for k,b in sides:
            s.orb((.451*k,-.324,.494),(.036,.024,.039),'FFBA5C',7,4)
        oval(s,0,0,.172,.51,.348,.024,'7E3927',24)
    if hero=='Chime':
        s.pin('Skirt',(0,0,.741),'Crown')
        rows=[(.194,.605,.006,'174584'),(.373,.56,.035,'1C598D'),(.463,.545,.066,'77E5FF'),(.493,.578,.066,'ECFFFF'),
              (.474,.618,.061,'E6FDFF'),(.414,.676,.042,'5CE3EC'),(.393,.739,.017,'449BE7'),(.364,.807,0,'387DB4')]
        s.loft([[(r*sin(u),-.889*r*cos(u),z-v*cos(u*9)) for u in [tau*i/54 for i in range(54)]] for r,z,v,c in rows],
            lambda i,j:tint(rows[j][3],1.22 if i%6==0 else .96))
        for i in range(9):
            a=tau*i/9;x=.443*sin(a);y=-.393*cos(a)
            s.pin('Ice'+str(i),(x,y,.502),'Skirt')
            s.body([(z,r,r,y,x,c) for r,z,c in [(.005,.315,'BFFBFF'),(.058,.413,'62B4FF'),(.04,.457,'C6FEFF'),(.017,.512,'EAFDFF')]],'AAFFFF',7,label='crystal')
            s.orb((x-.017,y-.042,.421),(.012,.009,.018),'FFFFFF',5,3)
        s.skin('Crown')
        for i in range(9):
            a=tau*(i+.5)/9
            tube(s,[(r*sin(a),-.92*r*cos(a),z) for r,z in [(.176,1.354),(.327,1.206),(.38,1.085)]],.009,'A5F9F9',5,(cos(a),sin(a),0))
    if hero=='Ember':
        s.pin('Fires',(0,.07,1.128),'Tip')
        for i in range(6):
            a=tau*i/6
            x,y=sin(a)*.144,cos(a)*.153
            s.sweep([(x+dx,y+.061,z+.022*i,w,w*.69,c) for dx,z,w,c in
                [(0,1.087,.078,'AA2123'),(-.124,1.24,.098,'DF3514'),(-.213,1.38,.074,'FF6510'),
                 (-.16,1.499,.066,'FFC416'),(-.148,1.579,.032,'FFF262'),(-.2,1.698,.003,'FFE652')]],'F9651F',9)
        s.skin('Crown')
        for k,b in sides:
            tube(s,[(k*.285,-.177,.98),(k*.304,-.153,1.033),(.044+k*.244,-.137,1.134)],.015,'FF9171',7)
            for j in range(4):
                x=k*(.23+.022*j);y=-.26+j*.025
                s.orb((x,y,.834+j*.031),(.013,.012,.022),'FFD377',7,4)
        for j in range(7):
            a=tau*j/7
            s.leaf([(r*sin(a),-r*cos(a),z,w,h) for r,z,w,h in [(.03,.365,.036,.012),(.17,.395,.101,.047),
                (.295,.464,.134,.056),(.37,.566,.052,.026),(.395,.645,.003,.004)]],(cos(a),sin(a),0),'356E38','CCDB39',10)
    if hero=='Thorn':
        for i in range(12):
            a=tau*(i+.5)/12
            h=.249 if cos(a)>.63 else .55+.23*(i%2)
            s.pin('Blade'+str(i),(.108*sin(a),-.108*cos(a),.132),'Crown')
            s.sweep([(sin(a)*r,-cos(a)*r,z+t*h,w,w*.83,c) for r,z,t,w,c in [
                (.573,.192,.51,.069,'642E69'),(.671,.2,.79,.073,'A0488E'),(.724,.22,1.03,.026,'EA76A8'),(.744,.244,1.12,.004,'FFDD95')]],'CB4D78',8,(cos(a),sin(a),0))
            for k in (-1,1):
                s.orb((sin(a)*.513+.081*k*cos(a),-cos(a)*.513+.081*k*sin(a),.242+.434*h),
                    (.029,.029,.026),'D1EF7B',6,4)
        s.skin('Tip')
        for i in range(8):
            a=tau*i/8
            s.sweep([(sin(a)*r,cos(a)*r,z,w,w,c) for r,z,w,c in [
                (.144,.616,.064,'712D63'),(.254,.707,.081,'B13E72'),(.352,.885,.027,'E96394'),(.376,.961,.003,'FFE093')]],'963565',8,(cos(a),-sin(a),0))
    if hero=='Duet':
        for k,b in sides:
            x=.332*k;z=1.029+.092*k
            parent='Crown' if k<0 else 'Tip'
            s.skin(parent)
            for i in range(9):
                a=tau*i/9
                s.orb((x+.187*sin(a),-.18*cos(a),z-.265),(.017,.018,.021),'FFD887',7,4)
            oval(s,x,0,z-.306,.145,.148,.014,'E58834',18)
            s.orb((x-.142,-.197,z+.177),(.046,.018,.028),'DFB4FE' if k<0 else 'FFB4CC',9,5,(-29,0,-23))
            for j in range(3):
                s.orb((x+k*(.175+.018*j),-.253+j*.014,z-.069+.02*(j%2)),(.011,.01,.014),'FFD899',6,3)
            s.pin('Sepal'+b,(x,0,z+.258),parent)
            for i in range(5):
                a=tau*i/5
                s.leaf([(x+r*sin(a),-r*cos(a),z+h,w,d) for r,h,w,d in
                    [(.01,.297,.02,.01),(.091,.353,.067,.028),(.166,.312,.062,.025),(.202,.254,.006,.003)]],
                    (cos(a),sin(a),0),'2E7459','A5D444',7)
def crew(s):
    gardener(s)
    s.details=True
    for k,b in sides:
        s.pin('Curl'+b,(k*.055,-.456,1.66),'Head')
        for d in (-1,1):
            s.sweep([(x*k,y,z+d*h,r,r) for x,y,z,h,r in [(.05,-.51,1.668,.017,.007),
                    (.106,-.533,1.662,.017,.012),(.161,-.54,1.625,.02,.009),(.202,-.532,1.596,.018,.009),
                    (.249,-.531,1.583,.009,.006),(.277,-.512,1.601,.008,.002)]],
                    '21677A' if d<0 else '55C59E',5,(0,0,1))
        s.pin('Brow'+b,(k*.109,-.455,1.894),'Head')
        tube(s,[(.048*k,-.455,1.945),(.089*k,-.487,1.921),(.161*k,-.478,1.885),(.204*k,-.429,1.873)],.009,'ACD99A',5)
        s.pin('Blink'+b,(k*.11,-.442,1.816),'Head')
        s.orb((.103*k-.006,-.491,1.835),(.006,.005,.009),'FFF4BD',6,3)
        s.skin('Head')
        for x,y,z in [(.159,-.397,1.703),(.189,-.374,1.727),(.202,-.358,1.706)]:
            s.orb((k*x,y-.004,z),(.011,.009,.013),'5B8A77',5,3)
        tube(s,[(k*x,y,z) for x,y,z in [(.265,-.254,1.738),(.289,-.27,1.757),(.301,-.259,1.771),
            (.285,-.253,1.789),(.264,-.261,1.781)]],.011,'B2CA90',5)
        s.skin('Head')
        # Shadows at the nostrils, half-lidded eyes and enamel catches.
        s.orb((k*.038,-.611,1.691),(.014,.007,.008),'629272',6,3,(17,0,9*k))
        s.skin('Blink'+b)
        tube(s,[(k*x,y,z) for x,y,z in [(.048,-.468,1.849),(.099,-.485,1.866),
              (.148,-.472,1.861),(.191,-.444,1.838)]],.011,'254143',6)
        s.skin('Shoe_'+b)
        x=k*.155
        # Thick ridged soles, a stepped welt, mud and a pull tab.
        for j in range(5):
            y=-.214+j*.092
            s.body([(z,r*(.84 if j==0 or j==4 else 1),.033,y,x) for z,r in [
                    (.001,.137),(.014,.153),(.025,.149)]],'172831',6,.44)
        tube(s,[(x,.133,.208),(x,.163,.242),(x,.174,.322),(x,.127,.326),(x,.126,.273)],.017,'77432F',5,(1,0,0))
        if hero!='Courier':
            for j in range(5):
                x0=x+(-.106+.052*j)
                y=-.251+(.032 if abs(j-2)==2 else .007 if j!=2 else 0)
                s.orb((x0,y,.068+.01*(j%3)),(.02+.006*(j%2),.016,.024),'945435',5,3)
        s.skin('Knee_'+b)
        tube(s,[(x+k*.105,-.077,.387),(x+k*.12,-.074,.34),(x+k*.11,-.057,.307)],.007,'D58E5C',5)
        if hero!='Apiarist':
            s.skin('Wrist_'+b)
            for i in range(3):
                off=(i-1)*.042
                s.orb((k*(.413+off*1.41),-.300,.534+.026*abs(i-1)),(.015,.006,.02),'638F76',6,3)
                s.orb((k*(.414+off*1.28),-.269,.589),(.017,.011,.014),'ACCEA0',5,3)
        if hero in ('Gardener','Rivets'):
            s.skin('Back')
            tube(s,[(.154*k,-.245,1.173),(.178*k,-.237,1.194),(.164*k,-.211,1.26),(.13*k,-.205,1.27),
                    (.121*k,-.235,1.21),(.148*k,-.249,1.177)],.013,'E8A257',6)
            s.sweep([(k*x,y,z,r,h) for x,y,z,r,h in [(.145,-.132,1.38,.023,.04),(.101,-.248,1.294,.037,.046),
                (.085,-.25,1.24,.006,.011)]],'FFC36B',7)
            for j in range(4):
                z=.984+j*.03
                tube(s,[(.101*k,-.219-.012*j,z),(.101*k,-.224-.012*j,z+.014)],.004,'FCBD75',4,(1,0,0))
        if hero=='Gardener':
            s.skin('Head')
            for j in range(3):
                y=-.324+.129*j
                s.sweep([(x*k,y+d,z-.016*j,r,h) for x,d,z,r,h in [(.073,0,2.025,.049,.043),
                    (.183,-.038,1.972,.063,.056),(.272,-.041,1.936,.041,.045),(.354,-.039,1.966,.028,.021),
                    (.392,-.015,2.023,.004,.004)]],'275357' if j==1 else '173D48',8)
                tube(s,[(x*k,y-.083,z-.016*j) for x,z in [(.053,2.012),(.157,1.968),(.264,1.928),(.332,1.955)]],.008,'448486',5)
    s.skin('Jaw')
    s.orb((.024,-.389,1.498),(.021,.017,.024),'799E77',6,4)
    if hero=='Gardener':
        s.skin('Head')
        s.sweep([(x,y,z,r,.71*r) for x,y,z,r in [
            (.025,-.323,2.035,.059),(.069,-.312,2.103,.063),(.155,-.288,2.154,.041),
            (.162,-.269,2.206,.031),(.129,-.281,2.241,.02),(.084,-.316,2.234,.003)]],'264C58',9)
        tube(s,[(.06,-.355,2.074),(.139,-.323,2.151),(.156,-.293,2.202),(.129,-.298,2.237)],.007,'4C9A91',5)
        s.pin('Sprout',(-.129,-.437,2.047),'Head')
        tube(s,[(-.139,-.461,2.066),(-.203,-.439,2.115),(-.288,-.363,2.16)],.009,'D1DE71',6)
        for k,b in sides:
            s.skin('Elbow_'+b)
            for i in range(3):
                s.orb((k*(.416-.008*i),-.175+i*.034,.901+i*.044),(.018,.014,.026),'7EB090',6,3)
        s.skin('Back')
        tube(s,[(-.115,-.203,.987),(-.079,-.204,.963),(0,-.213,.945),(.079,-.204,.963),(.115,-.203,.987)],.007,'DC9375',6)
        return
    s.armour=hero in ('Rivets','Potter')
    s.details=False
    s.costume=True
    {'Rivets':rivets,'Potter':potter,'Courier':courier,'Apiarist':apiarist}[hero](s)
    s.details=True
    if hero=='Rivets':
        s.skin('Head')
        s.sweep([(x,y,z,r,h) for x,y,z,r,h in [(0,-.417,2.139,.038,.023),
                (0,-.357,2.208,.04,.055),(0,-.224,2.237,.039,.079),
                (0,-.114,2.193,.035,.057),(0,-.026,2.124,.033,.019)]],'C88525',8,(1,0,0))
        oval(s,0,-.214,1.952,.389,.348,.016,'D98916',23)
        for k,b in sides:
            tube(s,[(k*x,y,z) for x,y,z in [(.205,-.503,1.986),(.191,-.445,2.072),
                 (.123,-.357,2.184),(.029,-.266,2.214)]],.021,gold,6)
            s.skin('Arm_'+b)
            for z in [1.207,1.301]:
                tube(s,[(k*x,y,z+dz) for x,y,dz in [(.253,-.254,.012),(.342,-.289,0),(.454,-.256,-.011),(.502,-.196,-.019)]],.013,'729198',5)
            s.skin('Head')
        s.skin('Back')
        # Project the hammered fasteners and chips onto the actual tapered breastplate.
        rings=next(v for v,c,w,l,_,gear in s.parts if gear and l=='form' and len(v)==8)
        m=len(rings[0])
        facets=[(j*m+i,j*m+(i+1)%m,(j+1)*m+(i+1)%m,(j+1)*m+i)
                for j in range(len(rings)-1) for i in range(m)]
        iron=base.BVHTree.FromPolygons([p for ring in rings for p in ring],facets)
        def panel(a,z):
            axis=V((sin(a),-cos(a),0))
            return iron.ray_cast(V((0,0,z))+axis,-axis,1)[0]
        for i in range(12):
            a=tau*i/12
            for z in (.851,1.176):
                s.orb(panel(a,z),(.023,.023,.023),'CF733D',7,4)
        for j in range(9):
            a=(j-4)*.26
            z=.934+.075*sin(a)+.045*sin(j*4.15)
            s.orb(panel(a,z),(.016,.01,.024 if j%2 else .011),'9C502E',6,3,(0,26,a*180/pi))
        for z,col in ((.809,'C27638'),(1.217,'78968E')):
            tube(s,[panel(tau*i/24,z) for i in range(25)],.011,col,5,(0,0,1))
    if hero=='Courier':
        s.pin('Satchel',(.21,.079,.971),'Pelvis')
        tube(s,[(.427,.006,.923),(.452,.173,.859),(.406,.34,.90)],.02,'5F3126',6,(1,0,0))
        s.orb((.468,.167,.851),(.016,.043,.039),gold,7,4)
        s.orb((.313,-.065,.824),(.122,.032,.093),ivory,8,4,(-12,8,0),.24)
        tube(s,[(.214,-.089,.894),(.328,-.111,.816),(.422,-.084,.874)],.008,'BC7142',5)
        s.orb((.326,-.114,.82),(.025,.011,.026),'D94034',7,3)
        for k,b in sides:
            s.pin('Tail'+b,(k*.102,-.044,1.386),'Back')
            tube(s,[(.263*k,.139,1.44),(.358*k,.389,1.456),(.49*k,.615,1.369)],.013,'FFC769',5,(0,0,1))
            s.skin('Shoe_'+b)
            for j in range(3):
                tube(s,[(.155*k+u,-.191+.049*j+h,.173+.009*j) for u,h in [(-.083,.021),(0,0),(.083,.022)]],.009,ivory,5,(0,0,1))
        s.skin('Head')
        tube(s,[(-.326,-.534,1.959),(-.232,-.65,1.96),(0,-.723,1.948),(.232,-.65,1.96),(.326,-.534,1.959)],.009,'FA924B',6,(0,0,1))
        s.orb((0,-.595,2.102),(.064,.013,.046),ivory,8,4,p=.42)
        tube(s,[(-.059,-.609,2.132),(0,-.614,2.094),(.059,-.609,2.132)],.006,'BC4B32',5)
    if hero=='Apiarist':
        s.pin('Hive',(0,.139,1.127),'Back')
        for z,r in [(1.025,.325),(1.157,.279),(1.284,.216),(1.417,.172)]:
            oval(s,0,.331,z,r,.223,.014,'FAD765',14)
        s.orb((0,.55,1.059),(.072,.027,.053),'4C3034',8,4)
        s.skin('Head')
        # Open the veil over the eyes. Diagonal warp and weft on the sides.
        for d in (-1,1):
            for j in range(8):
                a=tau*(j+1.5)/10
                tube(s,[(r*sin(a+d*v),-.219-r*cos(a+d*v),z) for r,z,v in
                     [(.476,2.013,0),(.453,1.836,.213),(.442,1.641,.421),(.424,1.469,.628)]],.005,'AC7C40',4,(1,0,0))
        s.skin('Back')
        for j in range(6):
            a=tau*j/6
            s.orb((.091*cos(a),-.325,1.154+.091*sin(a)),(.032,.018,.035),'FFE477',6,3)
    if hero=='Potter':
        s.pin('Sprout',(0,-.2,2.339),'Head')
        for k,b in sides:
            s.leaf([(k*x,-.283,z,r,h) for x,z,r,h in [(0,2.35,.034,.02),(.06,2.554,.086,.036),
                   (.179,2.624,.074,.032),(.227,2.629,.005,.004)]],(.8*k,0,-.6),'357F46','BADA4F',9)
        s.skin('Head')
        for z in (2.081,2.18):oval(s,0,-.21,z,.349-(z-2.081)*.34,.329-(z-2.081)*.35,.012,'9C4328',18)
        for i in range(12):
            a=tau*i/12
            s.orb((.336*sin(a),-.206-.306*cos(a),2.13),(.042,.024,.044),'FFE28C',5,3,(0,45,a*180/pi),.4)
        s.skin('Back')
        for i in range(13):
            a=tau*i/13
            path=[(.34*sin(a+u),-.018-.322*cos(a+u),1.032+.053*cos(u*13)) for u in (-.24,0,.24)]
            tube(s,path,.013,'FFCC79',5,(0,0,1))


def grow(rig,pose,clip,t,w,ease):
    index=botanical.index(hero)
    rest=clip=='Idle'
    attack=clip=='Attack'
    death=clip=='Death'
    def crest(a,b,c):return ease(a,b,t)-ease(b,c,t)
    w0=w+index*.8
    wave=sin(w0) if rest else 0
    lift=sin(2*w0+.4) if rest else 0
    load=crest(0,.224,.364) if attack else 0
    snap=crest(.208,.4,.715) if attack else 0
    rebound=crest(.589,.763,.993) if attack else 0
    wilt=ease(.081,.813,t) if death else 0
    freq=1 if hero not in ('Thorn','Bastion') else .31
    if rest:
        pose('Stalk',1.8*wave,3.8*wave*freq,shift=(0,0,.013*wave*freq))
        pose('Crown',-3*wave+1.5*lift,-2*wave,5*sin(w0-.6))
        if hero!='Pod':pose('Tip',7*sin(w0+.7),5*lift,-5*wave)
    if attack and hero!='Pod':
        motion(hero,pose,clip,t,w,ease)
    if death:
        side=1 if index%2 else -1
        pose('Stalk',14*wilt,side*46*wilt*freq,shift=(0,0,-.139*wilt*freq))
        pose('Crown',12*wilt,side*18*wilt,13*wilt)
        if hero!='Pod':pose('Tip',14*wilt,side*21*wilt)
        pose('Root',scale=(1-.999*ease(.434,.97,t),)*3)
    for bone in rig.pose.bones:
        if not bone.name.startswith('Eye'):continue
        shut=crest(.67,.723,.78) if rest else .5*load+.975*wilt
        if hero=='Duet' and bone.name.endswith('Tip') and rest:shut=crest(.53,.59,.65)
        # Eye joints have their local Y axis along world up.
        pose(bone.name,scale=(1+.061*shut,max(.044,1-.963*shut),1))
    if hero=='Halo':
        for k,b in sides:pose('Loop'+b,3*lift,k*(6*wave+11*load-18*snap+7*rebound),2*lift)
    if hero=='Pod':
        if attack:
            pose('Stalk',-14*load+9*snap-3*rebound,shift=(0,.053*load-.043*snap,-.049*load))
            pose('Crown',7*load-12*snap+6*rebound)
            f=1-.999*(ease(.27,.385,t)-ease(.613,.969,t))
            pose('Kernel',shift=(0,-.235*crest(.203,.381,.541),.082*load),scale=(f,)*3)
        pose('Lip',3+1.8*wave+23*load-9*snap+6*rebound+14*wilt)
        pose('Tendril',6*lift-24*load+22*snap-8*rebound,8*wave+21*wilt)
        for k,b in sides:pose('Fin'+b,5*wave+11*load-14*snap,k*(12*load-8*snap+3*lift))
    if hero=='Bastion':
        pose('Visor',-3*wave+13*load-5*snap+4*rebound)
        if attack:
            pose('Crown',-8*load+13*snap,3*snap,scale=(1+.061*load,1+.07*load,1-.218*load))
            pose('Tip',8*load-10*snap+5*rebound,0,7*snap)
    if hero=='Chime':
        pose('Skirt',3*lift+7*load,0,6*wave+12*snap,scale=(1+.192*snap,1-.112*snap,1+.192*snap))
        for i in range(9):
            lag=i*.012
            jolt=crest(.24+lag,.469+lag,.76+lag) if attack else 0
            pose('Ice'+str(i),8*wave+4*lift+31*jolt*cos(i*tau/9)-9*rebound,5*lift+31*jolt*sin(i*tau/9))
    if hero=='Ember':
        pose('Fires',9*lift-22*load+24*snap-7*rebound,9*wave-13*snap,scale=(1,1+.085*lift+.23*snap,1))
    if hero=='Thorn':
        for i in range(12):
            q=crest(.034*(i%2),.289+.064*(i%2),.78+.11*(i%2)) if attack else 0
            a=tau*(i+.5)/12
            angle=2*wave+10*q-6*rebound+14*wilt
            pose('Blade'+str(i),angle*cos(a),angle*sin(a),5*q,scale=(1,1+.24*q,1))
    if hero=='Duet':
        for k,b in sides:
            d=.286 if k==1 else 0
            rec=crest(d,.115+d,.276+d) if attack else 0
            strike=crest(d+.112,d+.248,d+.559) if attack else 0
            pose('Sepal'+b,7*lift-25*rec+19*strike,k*9*wave)
            if not death:
                pose('Crown' if k<0 else 'Tip',-22*rec+16*strike+3*wave,k*(5*wave-2*strike),6*k*lift,
                    shift=(0,.097*rec-.085*strike,.023*lift*k-.045*rec))
grow.clips={'Idle':88,'Attack':30,'Death':33}

def perform(rig,pose,clip,t,w,ease):
    i=town.index(hero)
    weight=(.62,1,.28,.7,.88)[i]
    idle=clip=='Idle'
    walk=clip=='Walk'
    attack=clip=='Attack'
    death=clip=='Death'
    def crest(a,b,c):return ease(a,b,t)-ease(b,c,t)
    pull=crest(0,.224,.438) if attack else 0
    reach=ease(.223,.49,t)-ease(.56,.989,t) if attack else 0
    bite=crest(.427,.561,.717) if attack else 0
    fall=ease(.069,.83,t) if death else 0
    impact=crest(.67,.816,.986) if death else 0
    swing=sin(w) if idle or walk else 0
    bob=sin(w*2-.55) if walk else sin(w-.43) if idle else 0
    trail=.45*swing+(.97 if walk else .32)*bob-1.6*pull+1.6*reach-1.2*bite+2.6*impact
    gape=0
    if idle:
        scan=(crest(.24,.41,.69)-.64*crest(.68,.81,.975))*(1 if i%2 else -1)
        pose('Back',(4.3-2.7*weight)*swing,2.4*sin(w+.45),-4.1*scan)
        pose('Head',-3.8*bob+2.2*sin(2*w),-3+5*scan,15*scan+4*bob)
        gape=4+3.7*sin(w+.46)
    if walk:
        toe_clearance(rig,t)
        pose('Back',7-6*weight+(1.42+weight)*bob,3.8*swing,(9-4*weight)*cos(w))
        pose('Head',-4+3*sin(2*w+.71),-4*sin(w-.4),-6*cos(w))
        gape=5+4*sin(2*w-.96)
    if attack:
        gape=25*(ease(.106,.364,t)-ease(.448,.562,t))+7*crest(.538,.719,.922)
        pose('Back',-(10+6*weight)*pull+31*reach+5*bite,6*reach*(-1)**i,7*pull-9*reach)
        pose('Head',9*pull-14*reach+13*bite,5*pull-5*reach,9*reach)
    if death:
        gape=17*sin(pi*t)+4*fall
        pose('Head',-12*fall+19*impact,9*fall,(-1)**i*13*fall)
    pose('Jaw',gape)
    blink=crest(.528,.562,.607) if idle else .83*bite+fall
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.94*blink,1))
        pose('Brow'+b,0,k*(7*pull-8*reach-9*blink),shift=(0,0,.009*trail+k*.006*swing))
        pose('Curl'+b,2.1*trail,k*(gape*.19-6*trail+4*fall),3*trail)
        if death:
            pose('Elbow_'+b,-33*impact-4*fall)
            pose('Wrist_'+b,-18*fall+22*impact)
            continue
        amplitude=(25,17,40,22,18)[i]
        arm=k*amplitude*cos(w) if walk else -3*bob+k*4 if idle else 0
        wave=-k*7*sin(w-.61) if walk else -3*trail
        # The courier pumps bent elbows, the potter steadies his load, the knight leads with a shoulder.
        flex=(-12,-8,-38,-18,-13)[i]
        brace=0
        if hero=='Potter' and k==1 and not attack:
            brace=crest(.26,.42,.78) if idle else .16+.13*sin(w)
        pose('Arm_'+b,arm-25*pull-(85+10*k)*reach-26*brace,-k*(6+weight*3+13*brace),k*8*reach)
        pose('Elbow_'+b,flex+wave-23*pull-(17+flex)*reach-81*brace)
        pose('Wrist_'+b,-wave-11*pull+21*reach+9*bite,k*(4*bob+18*brace))
        if hero=='Courier':
            pose('Tail'+b,12*trail+7*k*swing,7*k*bob,11*trail)
    if hero=='Courier':
        pose('Satchel',8*trail,4*bob,5*swing,shift=(0,0,.024*trail))
    if hero=='Apiarist':pose('Hive',3*trail,4*swing,shift=(0,0,.011*trail))
    if hero in ('Gardener','Potter'):pose('Sprout',-12*trail,11*swing+6*trail,11*bob)

def ground(scene,rig,obj):
    if hero in town:gallery_fall(scene,rig,obj)
    # Evaluate the skinned costume too. The pot rim can hit the ground before the shoulders.
    root=rig.pose.bones['Root']
    basis=root.bone.matrix_local.to_quaternion().inverted()
    meshes=[o for o in scene.objects if o.type=='MESH']
    clips=('Death','Attack','Idle') if hero in botanical else ('Walk','Idle','Attack')
    for clip in clips:
        rig.animation_data.action=bpy.data.actions[clip]
        for frame in range(1,int(rig.animation_data.action.frame_range[1])+1):
            scene.frame_set(frame)
            deps=bpy.context.evaluated_depsgraph_get()
            lowest=min(v.co.z for o in meshes for v in o.evaluated_get(deps).data.vertices)
            root.location+=basis@V((0,0,-lowest))
            root.keyframe_insert(data_path='location',frame=frame,group=root.name)
    rig.animation_data.action=bpy.data.actions['Idle']
    scene.frame_set(1)

def sculpt(s):
    if s.plant:botany(s)
    else:crew(s)
    return s.finish()

def build_daylight(hero):
    if hero in botanical:
        grow.clips.update(Idle={'Halo':112,'Ember':66,'Chime':101,'Duet':96}.get(hero,84),
            Attack={'Pod':23,'Halo':39,'Bastion':26,'Thorn':29,'Duet':31}.get(hero,28))
        # Pod retains the hinged jaw and separate kernel; other species use their crown clips.
        deliver(hero,sculpt,Carve,plant_motion=lambda *args:None,pose_hook=grow,post_animate=ground)
    else:
        j=town.index(hero)
        perform.clips=dict(Idle=(97,121,73,109,91)[j],Walk=(28,32,22,29,30)[j],Attack=(29,36,23,32,31)[j],Death=37)
        deliver(hero,sculpt,Carve,finish=separate if hero in ('Rivets','Potter') else None,
            pose_hook=perform,post_animate=ground)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in botanical+town if n in args] or botanical+town:
        if 'measure' in args:print(hero,sculpt(Carve()),flush=True)
        else:build_daylight(hero)
