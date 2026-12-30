"""Blender 5.3. Rebuild only the gallery cast. Pass -- measure or -- Spore ... to select."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
sys.path[:0]=[str(here.parent),str(here.parent/'Daylight')]
import NightPair as pair
import NightCast as night
from NightCast import *
import Daylight as studio
import Characters as base

base.BASE=here
base.OUT=here.parents[1]/'Assets/Art/Moonlight/Models'
base.OUT.mkdir(exist_ok=True,parents=True)
herbs=['Mooncap','Spore','Inkcap','Shieldcap','Floatbud']
crew=['Lamplighter','Sleepwalker','Bellringer']
sides=studio.sides

def face(s,x,y,z,b=1,iris=teal,angry=0,mouth=.009):
    studio.eye_face(s,x,y,z,b,iris,angry,mouth)
    if hero in ('Mooncap','Inkcap','Floatbud'):
        parent=s.bone
        for k,side in sides:
            s.skin('Eye'+side+parent)
            for j in range(2):
                tube(s,[(x+k*.19*b,y-.015,z+.035*b),(x+k*.224*b,y-.003,z+(.044+j*.029)*b),
                    (x+k*.254*b,y+.006,z+(.071+j*.037)*b)],.007,ink,5)
        s.skin(parent)
pair.face=night.face=face

class Nocturne(studio.Carve):
    def __init__(self):
        studio.hero=hero
        super().__init__()
        self.plant=hero in herbs
        self.costume=not self.plant
        self.foundation=hero=='Lamplighter'
        self.skeleton_only=False
        self.extra=False
        self.fans=0
        self.attachment=False

    def loft(self,loops,pigment,label='form'):
        if self.skeleton_only:return
        bone=self.bone
        points=[V(p) for row in loops for p in row]
        x,y,z=sum(points,V())/len(points)
        side='L' if x>0 else 'R'
        if self.foundation:
            if bone not in ('Head','Jaw','Wrist_R','Shoe_R','Shoe_L'):return
            if bone=='Head' and (min(v.z for v in points)>=1.918 or label=='leaves'):return
            if bone=='Head':
                loops=[[(p[0]*.967,p[1],1.647+(p[2]-1.647)*1.02) for p in row] for row in loops]
        if not self.extra:
            if label=='fan':
                self.skin('Frill'+str(self.fans))
                self.fans+=1
            if hero=='Mooncap':
                if bone=='Stem' and label=='leaves':self.skin('Fin'+side)
                if bone=='Cap' and label=='leaves':self.skin('Leaf')
                if bone=='Drop':self.attachment=True
            if hero=='Inkcap' and bone=='Cap' and z>1.17 and label=='tube' and len(loops)>10:self.skin('Hoop')
            if hero=='Sleepwalker' and bone=='Head' and self.parts and self.parts[-1][2][0]=='Tassel':
                self.attachment=True
            if hero=='Lamplighter' and bone=='Lantern' and label=='body' and len(loops)==4:
                self.attachment=True
            if bone=='Head' and not self.attachment and y<-.35:
                if label=='orb' and 1.77<z<1.856:self.skin('Blink'+side)
                if label=='tube' and 1.835<z<1.939:self.skin('Brow'+side)
                if label=='whiskers' or (label=='tube' and y<-.51 and 1.604<z<1.68):self.skin('Curl'+side)
            if hero=='Sleepwalker' and self.attachment and bone=='Back':self.skin('Pillow')
            if hero=='Bellringer' and bone=='Jaw' and label=='body':self.skin('Beard')
        if label=='bark':
            # Leave clearance behind the centre shelf while it closes over the face.
            for row in loops[-2:]:
                for i,pt in enumerate(row):
                    p=V(pt)
                    p.z=.848+(p.z-.848)*.43
                    p.x*=.88
                    row[i]=p
        # Roll the front of the cap up to show the lamellae. The ridges and new
        # edge piping below refer to these same points, including on tilted fans.
        if label in ('moon','fan','shelf','ink'):
            for j,row in enumerate(loops):
                for i,pt in enumerate(row):
                    a=tau*i/len(row)
                    p=V(pt)
                    r=sin(pi*j/(len(loops)-1))
                    if label=='fan':
                        p.z+=r*(.031+.057*max(0,cos(a))**2)+.037*(self.fans-1)
                        p.x+=.057*(1 if self.fans==2 else -1)*r
                    if label=='moon':
                        p.z+=r*(.033*cos(4*a)+.038*max(0,cos(a)))
                    if label=='ink':
                        p.z+=r*.018*sin(5*a+1.25)
                    row[i]=p
        if hero=='Sleepwalker' and self.attachment and bone=='Head':
            # Cover the gold irises completely while the pillow is equipped.
            for row in loops:
                for i,pt in enumerate(row):
                    p=V(pt)
                    if label=='orb':
                        p.z=1.799+(p.z-z)*1.157
                        p.y-=.016
                        p.x=x+(p.x-x)*1.045
                    else:
                        p.z-=.026
                        p.y-=.024
                    row[i]=p
        if hero=='Inkcap' and str(bone).startswith('Ink') and label=='body':
            for j,row in enumerate(loops):
                for i,pt in enumerate(row):
                    p=V(pt)
                    if j<4:
                        p.x=x+(p.x-x)*1.061
                        p.y=y+(p.y-y)*1.061
                    row[i]=p
        self.armour=self.attachment
        super().loft(loops,pigment,label)
        rings,cc,weights,l,q,g=self.parts[-1]
        for j,row in enumerate(cc):
            for i,c in enumerate(row):
                p=rings[j][i]
                a=tau*i/len(row)
                if label in ('fan','moon','shelf','ink') and 1<=j<4:
                    # Light transmitted through thin scalloped gills.
                    warmth=(1.61,1.32,1.08) if label!='ink' else (1.36,1.1,1.37)
                    row[i]=tuple(v*k*(1.16 if i%2==0 else .96) for v,k in zip(c,warmth))
                if hero=='Shieldcap' and (label=='bark' or (label=='tube' and p.z<.37 and len(row)>=8)):
                    row[i]=tint(c,.93+.21*cos(3*a+.47*j)+.12*sin(7*a+.14*j))
                if label=='fan' and j in (1,2,3):
                    row[i]=blend(row[i],'FFCF89',.43 if i%2==0 else .19)
                if label=='bell':
                    patina=.5+.5*sin(a*7+j*.39)*cos(a*9-j*.92)
                    row[i]=blend(c,'AD6029',.62*patina**2) if 2<=j<10 else c
                if hero=='Sleepwalker' and label=='flannel' and i%4==3:
                    row[i]=tint(c,1.36)
                if label=='body' and bone=='Stem' and hero in herbs:
                    row[i]=tint(c,1+.055*cos(8*a+.33*j))
                if hero in crew and bone=='Head' and label=='body' and 1.48<p.z<1.98:
                    row[i]=tint(c,1.11+.18*cos(a))
        self.skin(bone)

    def complete(self):
        # The day pipeline refines curved sections before emitting triangles. Keep
        # detached items contiguous, then close the planting well without a cap.
        self.parts.sort(key=lambda p:p[-1])
        total=self.finish()
        if hero=='Floatbud':
            # The torus is emitted last. Replace its end caps with the inner lip.
            last=self.faces.pop()
            first=self.faces.pop()[::-1]
            for i in range(len(first)):
                j=(i+1)%len(first)
                self.faces.append((last[i],last[j],first[j],first[i]))
            self.stats['float']+=4
            total+=4
        return total

def oval_edge(s,p,r,col,n=10):
    s.orb(p,(r,r*.83,r),col,n,4)

def luster(s,origin,scale=1):
    x,y,z=origin
    for u,v,r in [(0,0,.014),(.021,.017,.007)]:
        s.orb((x+u*scale,y,z+v*scale),(r*scale,r*.64*scale,r*scale),'FFFFEC',6,3)

def water(s):
    s.joint("Root",(0,0,0),(0,0,.1))
    s.joint("Stem",(0,0,.105),(0,0,.35),"Root")
    s.skin('Root')
    # One grooved pad, lobed at the front. Veins follow the relief of its top surface.
    def pad(a,r,h):
        d=.76*r*(1+.029*cos(a*8)-.215*max(0,cos(a))**200)
        return d*sin(a),-d*cos(a),h+(.014*cos(a*8)+.016)*r*r
    rings=[(.22,0,'39612A'),(.73,.003,'517D2E'),(.97,.016,'7CAF38'),(1,.044,'C7E758'),
        (.99,.055,'ADC73D'),(.79,.079,'59842B'),(.3,.088,'75A239')]
    s.loft([[pad(tau*i/64,r,h) for i in range(64)] for r,h,c in rings],
        lambda i,j:tint(rings[j][2],1.31 if i%4==0 else .96),'pad')
    for i in range(16):
        a=tau*(i+.33)/16
        tube(s,[pad(a+.015*j,r,h) for j,(r,h) in enumerate([(.53,.086),(.79,.079),(.96,.059)])],
             .006,'BCDB58',4,(cos(a),sin(a),0))
    s.skin('Stem')
    face(s,0,-.637,.326,.75,'097973',0,.038)
    for k,b in sides:
        s.pin('Wave'+b,(.108*k,-.6,.137),'Stem')
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.071,-.64,.148,.029,.015),
            (.215,-.61,.173,.06,.035),(.367,-.541,.233,.091,.045),(.501,-.39,.267,.082,.041),
            (.575,-.287,.306,.045,.02),(.605,-.246,.351,.004,.004)]],(-.32*k,.36,.91),'46782C','CBDE4E')
        s.skin('Stem')
        oval_edge(s,(k*.117,-.677,.139),.027,copper,8)
    s.orb((0,-.644,.137),(.151,.049,.043),brass,12,6,p=.56)
    s.pin('Bloom',(.356,.347,.341),'Stem')
    for i in range(6):
        a=tau*i/6
        s.leaf([(.34+r*cos(a),.34+r*sin(a),z,w,h) for r,z,w,h in
            [(0,.366,.022,.015),(.121,.461,.107,.041),(.224,.483,.064,.036),(.322,.529,.005,.004)]],
            (-sin(a),cos(a),0),'457933','B1DA54',7)
    for i in range(12):
        a=tau*i/12
        h=1+.38*(i%2)
        s.pin('Petal'+str(i),(.34,.34,.411),'Bloom')
        s.leaf([(.34+r*cos(a),.34+r*sin(a),.41+z*h,w,d) for r,z,w,d in
            [(0,0,.013,.02),(.071,.061,.084,.036),(.123,.127,.087,.033),
            (.154,.182,.044,.023),(.161,.226,.006,.003)]],(-sin(a),cos(a),0),
            'DA1746' if i%2 else 'FA245C','FFBDA5',7)
    s.skin('Bloom')
    for i in range(7):
        a=tau*i/7
        p=(.34+.058*cos(a),.34+.058*sin(a),.702+.026*sin(3*a))
        tube(s,[(.34,.34,.484),p],.009,brass,5)
        oval_edge(s,p,.025,'FFCC35',6)
    s.skin('Stem')
    for i in range(12):
        a=tau*i/12
        if not i:continue
        for j in range(3):
            u=a+(j-1)*.063
            z=.318+.038*sin(i*3+j*2)
            r=.637-.21*(z-.31)
            oval_edge(s,(r*sin(u),-r*cos(u),z),.012 if j else .018,'70E5BF',6)
    profile=[(.364,.396,'87F0B0'),(.405,.442,'60E0BE'),(.518,.44,'35CFBD'),(.59,.401,'26B7B6'),
             (.644,.327,'199396'),(.656,.25,'157E7D'),(.611,.162,'106B61'),(.548,.114,'174D46'),
             (.379,.112,'1E5B47'),(.337,.17,'194F35'),(.337,.33,'306E37'),(.34,.393,'8DC844')]
    def torus(a,r,z):
        bump=(.5-.5*cos(12*a))**2
        return (r-.034*bump)*sin(a),-(r-.034*bump)*cos(a),z-.022*bump
    s.loft([[torus(tau*i/72,r,z) for i in range(72)] for r,z,c in profile],
        lambda i,j:tint(profile[j][2],.79 if i%6==3 else 1),'float')


def trace(s,row,col,r=.008,n=5):
    tube(s,[tuple(p) for p in row],r,col,n,(0,0,1))

def mushrooms(s):
    if hero=='Floatbud':
        water(s)
        return
    {'Spore':spore,'Mooncap':mooncap,'Inkcap':inkcap,'Shieldcap':shieldcap}[hero](s)
    s.extra=True
    s.attachment=False
    panels=[(v,l,w[0]) for v,c,w,l,q,g in s.parts if l in ('fan','moon','shelf','ink')]
    for index,(v,l,b) in enumerate(panels):
        # Contour the rolled rim, underside and surface of each shelf with different pigments.
        s.skin(b)
        row={'fan':6,'moon':6,'shelf':4,'ink':6}[l]
        outside={'fan':'FFAB63','moon':'95FFE9','shelf':'FFE4A6','ink':'FF8AFF'}[l]
        trace(s,v[row]+[v[row][0]],outside,.008 if l!='moon' else .012)
        if l!='shelf':
            # Taper from the foot to the rim and use the exact fold direction.
            for i in range(0,len(v[0]),2):
                path=[]
                for j in range(0,row):
                    p=v[j][i]
                    h=.01*(1.18 if j==2 else .32 if j in (0,row-1) else .81)
                    path.append((p.x,p.y,p.z+(.004 if j in (0,row-1) else -.001),h,h*1.25))
                s.sweep(path,'FFC575' if l=='moon' else 'FFDFAC' if l=='fan' else 'DC8CCB',
                    5,tuple(v[2][(i+1)%len(v[0])]-v[2][i]))
        else:
            for j in (7,9):
                trace(s,v[j]+[v[j][0]],'FFA74C' if j==7 else 'D95722',.009,4)
    if hero=='Mooncap':
        for k,b in sides:
            s.pin('Fin'+b,(.219*k,.01,.34),'Stem')
            trace(s,[(.24*k,-.004,.34),(.317*k,-.017,.375),(.398*k,-.046,.373),(.48*k,-.025,.35)],'99B83C',.006)
        s.pin('Leaf',(0,0,1.399),'Cap')
        tube(s,[(0,-.013,1.412),(.105,-.027,1.49),(.212,-.016,1.48),(.288,-.005,1.499),(.319,.001,1.562)],.008,'DEF170',5)
        s.skin('Cap')
        rows=panels[0][0]
        for j in range(17):
            i=(3*j+1)%52
            if abs(sin(tau*i/52))>.8:continue
            p=rows[8+j%3][i]
            oval_edge(s,p,.012+.004*(j%3),'43C6BE',6)
        for k,b in sides:
            for j in range(4):
                z=1.025+.047*j
                x=.469+.018*sin(j*.8)
                y=-[.198,.161,.136,.096][j]
                oval_edge(s,(k*x,y,z),.012,'6DDBCD',6)
            tube(s,[(k*.285*cos(pi*i/20),-.012,.975+.419*sin(pi*i/20)) for i in range(11)],.005,'FFDA77',5)
        s.attachment=True
        s.skin('Drop')
        luster(s,(-.033,-.126,1.114))
        trace(s,[(-.097,-.071,1.061),(-.057,-.091,1.047),(.009,-.092,1.039),(.074,-.07,1.054)],'FFEB75',.008)
    elif hero=='Spore':
        for i,p in enumerate([(.072,-.029,.674),(-.111,.044,.712),(.004,.137,.752)]):
            s.pin('Frill'+str(i),p,'Fan')
            v=panels[i][0]
            for j in range(1,36,6):
                a=[r[j] for r in v[7:10]]
                tube(s,a,.007,'FF9460',5,(0,1,0))
            s.skin('Pearl'+str(i))
            x=(i-1)*.134
            luster(s,(x+.017,-.507+.046*abs(i-1),.491),.65)
        s.skin('Sling')
        for k,b in sides:
            oval_edge(s,(k*.373,-.179,.494),.021,'FFC874',7)
            trace(s,[(k*x,y,z) for x,y,z in [(0,-.571,.446),(.144,-.52,.451),
                  (.252,-.387,.47),(.303,-.255,.49),(.329,-.17,.496)]],'E0F36D',.011)
            tube(s,[(k*x,y,z) for x,y,z in [(0,-.476,.318),(.103,-.454,.338),(.219,-.355,.402),
                  (.292,-.239,.468)]],.008,'A3C046',6)
    elif hero=='Inkcap':
        s.pin('Hoop',(.249,0,1.312),'Cap')
        ring(s,(.258,-.017,1.264),.068,.008,brass,13)
        s.skin('Cap')
        v=panels[0][0]
        for j in range(0,40,5):
            path=[r[j].copy() for r in v[7:13]]
            tube(s,path,.007,'A344AC',5,(1,0,0))
            p=v[9+j%3][(j+2)%40]
            oval_edge(s,p,.017,'F19CFC',6)
        for j,(a,h) in enumerate([(0,.098),(-.76,.154),(.77,.126),(-1.21,.246),(1.36,.222),(2.74,.146)]):
            s.skin('Ink'+str(j))
            luster(s,(.548*sin(a)+.008,-.501*cos(a)-.048,.737+.112*cos(a)+.045*cos(3*a+.26)-.76*h),.7)
    else:
        s.skin('Stem')
        # Continue the grain around the buttress roots, right down to the toes.
        for j in range(9):
            a=tau*(j+.48)/9
            start=.248 if cos(a)>.69 else .415
            for sign in (-1,1):
                path=[]
                for radius,z,offset in [(.273,start,.027),(.36,.234,.046),(.465,.213,.052),
                                         (.56,.149,.046),(.599,.078,.037),(.601,.016,.029)]:
                    path.append((radius*sin(a)+offset*sign*cos(a),-radius*cos(a)+offset*sign*sin(a),z))
                tube(s,path,.008,'E89547' if sign==1 else '773718',5,(cos(a),sin(a),0))
        # Wide forked furrows and amber highlights break up the bark.
        for j in range(11):
            a=tau*(j+1)/12
            if cos(a)>.72:continue
            tube(s,[(r*sin(a+.055*cos(z*11+j)),-r*.87*cos(a)+y,z) for r,z,y in
                [(.362,.155,.01),(.326,.284,.01),(.292,.46,0),(.302,.576,.01),(.31,.665,.026)]],
                .012,'603126',5,(cos(a),sin(a),0))
        for i,(x,y,z) in enumerate([(-.285,.033,1.294),(-.109,.064,1.34),(.026,.05,1.348),(.336,.052,.333),(-.342,.04,.371)]):
            s.pin('Moss'+str(i),(x,y,z),'Shelf0' if z>1 else 'Stem')
            for j in range(4):
                a=tau*j/4+.68*i
                s.leaf([(x+r*sin(a),y-r*cos(a),z+h,w,d) for r,h,w,d in
                    [(0,0,.013,.012),(.053,.038,.038,.017),(.11,.01,.012,.007)]],
                    (cos(a),sin(a),0),'60862C','BDD746',6)


def nightshift(s):
    {'Lamplighter':lamplighter,'Sleepwalker':sleepwalker,'Bellringer':bellringer}[hero](s)
    s.extra=True
    s.attachment=False
    if hero=='Sleepwalker':s.pin('Pillow',(0,-.45,1.09),'Back')
    if hero=='Bellringer':s.pin('Beard',(0,-.413,1.49),'Jaw')
    for k,b in sides:
        s.pin('Blink'+b,(k*.11,-.441,1.815 if hero=='Lamplighter' else 1.785),'Head')
        s.pin('Brow'+b,(k*.109,-.442,1.882),'Head')
        if hero=='Lamplighter':s.pin('Curl'+b,(k*.058,-.456,1.66),'Head')




        s.skin('Blink'+b)
        x,y,z=(.101,-.489,1.825) if hero=='Lamplighter' else (.096,-.47,1.787)
        s.orb((k*x-.004,y,z+.01),(.006,.004,.008),'FFFFC9',6,3)
        s.skin('Head')
        for j in range(3):
            s.orb((k*(.158+.019*j),-.363+.009*j,1.692+.027*(j%2)),(.012,.009,.014),'709E76',6,3)
        s.skin('Shoe_'+b)
        if hero!='Sleepwalker':
            x=k*(.157 if hero=='Lamplighter' else .193)
            for i in range(4):
                y=-.181+.114*i
                s.body([(-.004,.137,.037,y,x),(.024,.146,.039,y,x)],'202838',6,.58)
        if hero=='Lamplighter':
            s.skin('Curl'+b)
            tube(s,[(k*x,y,z) for x,y,z in [(.048,-.514,1.686),(.109,-.534,1.655),(.166,-.541,1.617),
                  (.211,-.534,1.589),(.258,-.525,1.604),(.269,-.499,1.654)]],.008,'55B9AE',5)
            s.skin('Head')
            s.sweep([(x*k,y,z,w,w*.82) for x,y,z,w in [(.077,-.378,1.963,.046),(.179,-.36,1.944,.056),
                (.26,-.321,1.968,.034),(.325,-.285,1.949,.024),(.365,-.291,1.911,.004)]],'245357',8)
            tube(s,[(x*k,y,z) for x,y,z in [(.11,-.42,1.963),(.171,-.411,1.953),(.237,-.363,1.974),
                  (.289,-.334,1.973),(.322,-.315,1.957)]],.007,'5AB4A8',5)
            s.skin('Pelvis')
            for j in range(2):
                oval_edge(s,(k*.078,[-.162,-.202][j],[.743,.612][j]),.023,brass,7)
            s.skin('Back')
            tube(s,[(k*x,y,z) for x,y,z in [(.039,-.24,1.301),(.101,-.222,1.346),
                  (.163,-.181,1.423),(.199,-.163,1.503)]],.012,brass,6)
            s.skin('Knee_'+b)
            oval_edge(s,(k*.23,-.064,.283),.021,brass,6)
        elif hero=='Sleepwalker':
            # Group the coral slipper tufts in clumps around the seam.
            for j in range(10):
                a=tau*j/10
                s.orb((k*.18+.141*cos(a),-.077+.196*sin(a),.161+.024*sin(a*3)),
                      (.051,.049,.044),'FFAD74' if j%3==0 else 'F77C60',6,4)
            oval(s,k*.179,-.057,.042,.174,.241,.015,'E3664A',14)
            s.skin('Wrist_'+b)
            for i in range(3):
                s.orb((k*.144,-.708,1.052+.053*(i-1)),(.022,.008,.016),'BFD6A4',6,3)
            s.skin('Head')
            tube(s,[(k*x,y,z) for x,y,z in [(.294,-.237,1.779),(.321,-.247,1.759),
                   (.326,-.25,1.727),(.302,-.256,1.708),(.285,-.247,1.732)]],.011,'BFDAAC',6)
        else:
            s.skin('Beard')
            tube(s,[(k*.114,-.482,1.477),(k*.124,-.487,1.434),
                   (k*.13,-.473,1.392),(k*.135,-.449,1.37)],.009,'487977',5)
            s.skin('Head')
            s.sweep([(x*k,y,z,w,w) for x,y,z,w in [(.098,-.308,1.984,.046),(.203,-.293,2.013,.064),
               (.298,-.199,2.027,.041),(.323,-.163,2.104,.006)]],'3A7472',7)
            s.skin('Back')
            for j in range(4):
                x=.274+j*.005
                z=.877-j*.091
                tube(s,[(k*x,-.252,z),(k*x,-.248,z+.042)],.006,'CE924D',5,(1,0,0))
            trace(s,[(k*x,y,z) for x,y,z in [(.184,-.295,.788),(.182,-.294,.732),(.129,-.302,.684),
                  (.035,-.306,.668),(0,-.309,.664)]],'E4AE64',.008)
            s.orb((.336*k,.483,2.19),(.052,.085,.084),copper,8,5,p=.36)
            oval_edge(s,(.336*k,.394,2.19),.024,brass,7)
            s.skin('Shoe_'+b)
            for i in range(3):
                oval_edge(s,(k*.193+.096*(i-1),-.27+.013*abs(i-1),.115),.019,'BA7949',6)
    if hero=='Lamplighter':
        s.skin('Head')
        for k,b in sides:
            tube(s,[(k*x,y,z) for x,y,z in [(.049,-.621,1.958),(.155,-.602,1.96),
                  (.244,-.554,1.965),(.305,-.459,1.989)]],.008,'ECAB4C',6)
        oval(s,-.022,-.227,2.24,.381,.318,.012,brass,22)
        ring(s,(0,-.53,2.127),.091,.011,copper,15)
        s.skin('Pelvis')
        oval(s,0,.036,.549,.306,.267,.016,brass,16)
        tube(s,[(.023,-.157,.868),(.032,-.165,.741),(.046,-.205,.639),(.061,-.225,.554)],.012,'BE8137',6)
        s.skin('Lantern')
        for z,r,hue in [(1.029,.168,copper),(.799,.129,copper),(.973,.145,brass),(.863,.119,brass)]:
            oval(s,.67,-.595,z,r,r,.009,hue,16)
        for i in range(8):
            a=tau*i/8
            oval_edge(s,(.67+.157*sin(a),-.595-.157*cos(a),1.052),.016,shine,6)
        s.pin('Pendant',(.67,-.595,.702),'Lantern')
        s.body([(.604,.006,.006,-.595,.67),(.646,.033,.033,-.595,.67,brass),
                (.694,.012,.012,-.595,.67)],copper,9)
        s.attachment=True
        s.skin('Lantern')
        for i in range(4):
            a=tau*(i+.22)/4
            tube(s,[(.67+r*sin(a),-.595-r*cos(a),z) for r,z in [(.114,.879),(.128,.932),(.136,.969)]],
                 .009,'D1FFF3',5,(cos(a),sin(a),0))
    if hero=='Sleepwalker':
        s.skin('Head')
        for z in (1.932,1.989):
            trace(s,[(.301*sin(a),-.16-.262*cos(a),z) for a in [tau*i/20 for i in range(21)]],'B28CCE',.012)
        oval(s,0,-.16,1.979,.303,.265,.012,'ECBEDD',19)
        s.pin('Fringe',(-.615,-.052,1.266),'Tassel')
        for i in range(8):
            a=tau*i/8
            tube(s,[(-.615+r*sin(a),-.052-r*cos(a),z) for r,z in [(.017,1.255),(.062,1.18),(.079,1.11),(.088,1.039)]],
                .014,'CE9CD0' if i%2==0 else '76508A',5,(cos(a),sin(a),0))
        s.attachment=True
        s.skin('Pillow')
        for k,b in sides:
            for d in (-1,1):
                tube(s,[(k*x,-.459,1.091+d*z) for x,z in [(0,.322),(.171,.313),(.31,.292),(.365,.338)]],
                     .011,'E9B880',5)
                tube(s,[(k*x,-.46,1.091+d*z) for x,z in [(.36,0),(.351,.17),(.324,.26),(.365,.338)]],
                     .011,'E9B880',5,(1,0,0))
        for x,z,size in [(-.076,1.237,.036),(-.193,1.29,.019),(.046,1.052,.029),(.211,1.196,.021)]:
            for a in (0,pi/2):
                tube(s,[(x+d*size*cos(a),-.633,z+d*size*sin(a)) for d in (-1,1)],.008,'EDB445',5,(0,1,0))
        for j in range(7):
            oval_edge(s,(-.229+j*.076,-.57,.832+.015*sin(j)),.008,'E6BC84',5)
    if hero=='Bellringer':
        s.skin('Bell')
        for z,r,col in [(1.481,.513,copper),(1.6,.472,'C38237'),(1.748,.346,'D4923A'),(2.03,.285,brass)]:
            trace(s,[(r*sin(a),.48-r*cos(a),z) for a in [tau*i/20 for i in range(21)]],col,.014,6)
        for i in range(12):
            a=tau*i/12
            oval_edge(s,(.393*sin(a),.48-.393*cos(a),1.66),.021,brass,6)
            path=[(r*sin(a+u),.48-r*cos(a+u),z) for r,u,z in
                 [(.323,-.161,1.813),(.297,0,1.91),(.323,.161,1.813)]]
            trace(s,path,'B1743F',.009)
        s.skin('Back')
        for k,b in sides:
            for i in range(3):
                x=k*(.194+i*.034)
                tube(s,[(x,-.263,.536),(x-.014*k,-.261,.57+.043*(i%2))],.006,'CE924D',5,(1,0,0))
            s.skin('Arm_'+b)
            s.sweep([(x*k,y,z,w,h) for x,y,z,w,h in [(.436,-.062,1.193,.132,.132),
                (.444,-.059,1.176,.147,.147),(.452,-.058,1.159,.143,.143)]],'E98245',10,(0,1,0))
            s.skin('Back')
        s.skin('Wrist_R')
        for j in range(6):
            a=tau*j/6
            tube(s,[(-.546+.107*cos(a),-.487+.22*u+.104*sin(a),.674-u+.022*sin(a))
                for u in (-.089,.091)],.009,'3B605F',5,(1,0,0))
        s.pin('Lock',(.091,-.321,2.029),'Head')
        s.sweep([(x,y,z,r,h) for x,y,z,r,h in [(.127,-.364,2.014,.054,.04),
            (.041,-.389,2.074,.095,.064),(-.102,-.383,2.081,.066,.059),
            (-.163,-.403,2.025,.046,.039),(-.181,-.414,1.96,.008,.007)]],'397172',8)

def breathe(rig,pose,clip,t,w,ease):
    def peak(a,b,c):return ease(a,b,t)-ease(b,c,t)
    idle=clip=='Idle'
    attack=clip=='Attack'
    dying=clip=='Death'
    wave=sin(w) if idle else 0
    lift=sin(2*w+.318) if idle else 0
    pull=peak(0,.239,.416) if attack else 0
    snap=peak(.247,.465,.731) if attack else 0
    echo=peak(.57,.742,1) if attack else 0
    wilt=ease(.09,.801,t) if dying else 0
    blink=peak(.391,.43,.475) if idle else .46*pull+.979*wilt
    for bone in rig.pose.bones:
        if bone.name.startswith('Eye'):
            pose(bone.name,scale=(1+.06*blink,1-.951*blink,1))
    if hero=='Spore':
        if not attack:pair.toss(hero,pose,clip,t,w,ease)
        load=peak(0,.123,.241) if attack else 0
        kick=0
        for i in range(3):
            a=.21+i*.219
            blast=peak(a-.092,a,a+.114) if attack else 0
            kick+=blast
            if attack:
                release=peak(a-.07,a+.021,a+.106)
                size=1-.999*(ease(a-.016,a+.034,t)-ease(.77+.038*i,.901+.039*i,t))
                pose('Pearl'+str(i),shift=(0,-.213*release,.088*release),scale=(size,)*3)
            else:pose('Pearl'+str(i),shift=(0,0,.009*sin(w*2+.8*i)) if idle else (0,0,0))
            delay=.021*i
            ripple=sum(peak(u-.018+delay,u+.091+delay,u+.195+delay) for u in (.21,.429,.648)) if attack else 0
            pose('Frill'+str(i),4*wave+4*load-11*ripple+11*wilt,3*lift+(i-1)*7*ripple,2*wave)
        if attack:
            pose('Sling',22*load-31*kick+7*echo)
            pose('Stem',9*load-7*kick+3*echo,shift=(0,.044*kick,-.031*load))
            pose('Fan',-7*load+9*kick)
        return
    night.motion(hero,pose,clip,t,w,ease)
    if hero=='Mooncap':
        for k,b in sides:pose('Fin'+b,6*lift,-k*(10*wave-22*pull+32*snap-9*echo-27*wilt))
        pose('Leaf',8*lift-22*snap+13*echo,9*wave-19*pull+9*echo,7*wave)
        bulge=1+.168*pull-.81*snap+.081*echo+.032*lift
        pose('Drop',6*lift-11*pull+9*snap,9*wave+13*echo,scale=(bulge,bulge+.07*pull,bulge))
    if hero=='Inkcap':
        pose('Hoop',14*wave+22*pull-38*snap+16*echo,11*lift-12*snap)
        for i in range(6):
            lag=.015*i
            cast=peak(.241+lag,.441+lag,.724+lag) if attack else 0
            shift=sin(w+i*1.268) if idle else 0
            drop=1+.113*shift-.21*pull+.61*cast-.16*echo+.19*wilt
            pose('Ink'+str(i),8*shift+15*pull-37*cast+12*echo,6*lift,scale=(drop**-.49,drop,drop**-.49))
    if hero=='Shieldcap':
        for j in range(5):pose('Moss'+str(j),4*lift+17*snap-7*echo,(j-2)*(2*wave+7*pull))
        for i,(dx,dy,dz) in enumerate([(0,-.196,-.275),(.049,-.229,-.262),(-.066,-.281,-.36)]):
            lag=.044*i
            close=ease(.02+lag,.249+lag,t)-ease(.69-lag,.96-lag,t) if attack else 0
            bounce=peak(.24+lag,.32+lag,.427+lag) if attack else 0
            pose('Shelf'+str(i),29*close-4*bounce+1.6*wave+9*wilt,(i-1)*(4*close+2*wave),3*(i-1)*close,
                shift=(dx*close,dy*close,dz*close+.026*bounce+.007*lift))
    if hero=='Floatbud':
        for k,b in sides:pose('Wave'+b,3*lift,-k*(5*wave+23*snap-7*echo-12*pull))
        for i in range(12):
            a=tau*i/12
            breathe=sin(w+a) if idle else 0
            angle=7*breathe+11*pull-27*snap+5*echo+21*wilt
            pose('Petal'+str(i),angle*sin(a),-angle*cos(a),3*lift)


def act(rig,pose,clip,t,w,ease):
    def peak(a,b,c):return ease(a,b,t)-ease(b,c,t)
    heavy=hero=='Bellringer'
    sleepy=hero=='Sleepwalker'
    walk=clip in ('Walk','Dash')
    idle=clip=='Idle'
    attack=clip=='Attack'
    dash=clip=='Dash'
    death=clip=='Death'
    wave=sin(w) if walk or idle else 0
    lift=sin(2*w-.45) if walk else sin(w-.54) if idle else 0
    look=peak(.11,.357,.661)-.61*peak(.566,.78,.994) if idle else 0
    pull=peak(0,.202,.377) if attack else 0
    lunge=peak(.207,.486,.939) if attack else 0
    snap=peak(.43,.578,.741) if attack else 0
    fall=ease(.081,.827,t) if death else 0
    jolt=peak(.682,.826,.997) if death else 0
    trail=.37*wave+.73*lift-.79*pull+1.23*lunge-1.42*snap+2.01*jolt
    blink=peak(.421,.456,.504) if idle else .46*snap+.96*fall
    if walk:
        studio.toe_clearance(rig,t)
        pose('Back',(4.2 if heavy else 2.4)+2.36*lift,3*wave,(4.9 if heavy else 7.4)*cos(w))
        pose('Head',-3+2.4*sin(2*w+.73),-3*wave,-4*cos(w))
        for k,b in sides:
            pose('Arm_'+b,k*cos(w)*(15 if heavy else 27),-k*6)
            pose('Elbow_'+b,-11+k*8*cos(w-.37))
            pose('Wrist_'+b,8*k*sin(w-.4))
    if idle:
        pose('Back',2.52*wave,1.66*lift,-4*look)
        pose('Head',-2*lift-3*look,-4+4*wave,(10 if heavy else 17)*look)
    if attack:
        pose('Back',-14*pull+32*lunge+3*snap,2*pull-4*lunge,-7*pull+6*lunge)
        pose('Head',8*pull-12*lunge+10*snap,4*pull,-5*lunge)
    gape=3+3*lift if idle or walk else 25*(ease(.1,.354,t)-ease(.461,.556,t))+7*snap if attack else 9*sin(pi*t)
    pose('Jaw',gape)
    for k,b in sides:
        pose('Blink'+b,scale=(1,1-.963*blink,1))
        pose('Brow'+b,0,k*(6*pull-7*lunge+4*blink),shift=(0,0,.009*trail+.008*k*look))
    if hero=='Lamplighter':
        # The bail follows the wrist but the body follows gravity in rig space.
        if idle:
            pose('Arm_L',4*lift-9*look,-2*look)
            pose('Elbow_L',-8*look+3*wave)
        pair.hook_pose(rig,pose,clip,t,w,ease)
        pose('Pendant',-13*trail,7*wave+5*snap,12*lift)
        for k,b in sides:pose('Curl'+b,3*trail,k*(gape*.19-6*trail+4*fall),3*trail)
    elif sleepy:
        night.drowsy(rig,pose,clip,t,w,ease)
        if not dash and not death:
            pose('Back',1.8*wave+3*lift-9*pull+21*lunge,-3*wave,2.4*wave)
            pose('Head',4+4.3*lift+7*look-13*lunge+14*snap,-7+3.1*wave,2.6*lift)
            hug=.38*wave+pull-.45*lunge
            pose('Pillow',3*hug,-2*lift,shift=(0,.009*hug,.016*hug),
                 scale=(1+.024*hug,1-.017*hug,1-.065*hug))
            for k,b in sides:
                pose('Arm_'+b,-2*hug)
                pose('Wrist_'+b,-6*hug,0,k*3.6*hug)
        if dash:
            pose('Back',15+3.5*lift,5*wave,14*cos(w))
            pose('Head',-15+4*sin(2*w+.43),-4*wave,-10*cos(w))
            for k,b in sides:
                pose('Arm_'+b,38*k*cos(w),-k*14)
                pose('Elbow_'+b,-13+6*k*wave,0,-k*24)
        pose('Tassel',12*trail+8*wave,6*lift+13*fall,9*wave)
        pose('Fringe',8*lift-15*trail,8*wave+11*jolt,8*trail)
    else:
        night.toll(rig,pose,clip,t,w,ease)
        if attack:
            strike=ease(.195,.48,t)-ease(.532,.969,t)
            ringback=sin((t-.48)*tau*4)*ease(.46,.51,t)*(1-ease(.5,.99,t))
            pose('Head',4*pull+9*strike-5*ringback,-9*strike,17*strike)
            pose('Bell',-3*strike+3*ringback,9*ringback)
            pose('Clapper',7*strike-9*ringback,-26*ringback)
            pose('Wrist_R',-9*pull+7*ringback)
            pose('Elbow_L',-9*pull-19*strike)
        elif walk:
            pose('Bell',4*lift,3*wave)
            pose('Clapper',11*sin(2*w-.91),9*sin(w-.89))
        pose('Lock',10*trail-6*pull,-8*lift)
        pose('Beard',6*trail-8*snap,5*wave)

def settle(scene,rig,obj):
    if hero in crew:studio.gallery_fall(scene,rig,obj)
    root=rig.pose.bones['Root']
    up=root.bone.matrix_local.to_quaternion().inverted() @ V((0,0,1))
    for clip in bpy.data.actions:
        if hero in crew and clip.name=="Death":continue
        rig.animation_data.action=clip
        keys=[]
        meshes=[o for o in scene.objects if o.type=='MESH' and not (hero=='Sleepwalker' and o.name=='Plates')]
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
    split=cut if name in ('Mooncap','Lamplighter','Sleepwalker') else None
    if name in herbs:
        j=herbs.index(name)
        breathe.clips={'Idle':(116,81,98,113,102)[j],'Attack':(43,37,29,39,34)[j],'Death':32}
        deliver(name,sculpt,Nocturne,plant_motion=lambda *args:None,pose_hook=breathe,finish=split,post_animate=settle)
    else:
        j=crew.index(name)
        act.clips={'Idle':(96,114,106)[j],'Walk':(29,31,32)[j],'Attack':(32,34,41)[j],'Death':39}
        deliver(name,sculpt,Nocturne,finish=split,pose_hook=act,dash_frames=17 if name=='Sleepwalker' else 0,post_animate=settle)

def sculpt(s):
    if hero in herbs:mushrooms(s)
    else:nightshift(s)
    return s.complete()

def cut(obj):
    separate(obj)
    bpy.data.objects['Plates'].name={'Mooncap':'Dew','Lamplighter':'Glass','Sleepwalker':'Plates'}[hero]

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for hero in [n for n in herbs+crew if n in args] or herbs+crew:
        if 'measure' in args:print(hero,sculpt(Nocturne()),flush=True)
        else:make(hero)
