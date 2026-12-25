"""Additional night garden cast. Run in Blender background with optional -- Name ..."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from NightPair import *

def rig_plant(s):
    s.joint("Root",(0,0,0),(0,0,.1))
    s.joint("Stem",(0,0,.105),(0,0,.595),"Root")
    s.joint("Cap",(0,0,.595),(0,0,.94),"Stem")

def ring(s,center,r,wire,col,n=14):
    x,y,z=center
    tube(s,[(x+r*cos(tau*j/n),y,z+r*sin(tau*j/n)) for j in range(n+1)],wire,col,6)

def detached(obj):
    separate(obj)
    bpy.data.objects['Plates'].name='Dew'

def bell_body(s,colors,iris,angry=0):
    basal(s,'205840','74C36A' if not angry else '499873',.559)
    s.skin(lambda j:"Root" if not j else {"Root":.4,"Stem":.6} if j==1 else "Stem")
    s.body([(z,r,r*.86,y,0,colors[i]) for i,(z,r,y) in enumerate([
        (.06,.171,0),(.166,.253,.005),(.272,.29,.01),(.365,.271,0),
        (.492,.236,-.02),(.611,.229,-.02),(.717,.268,.0),(.765,.21,.0)])],ivory,20,.89)
    s.skin("Stem")
    face(s,0,-.213,.539,.804,iris,angry,.025)
    for k in (-1,1):
        for x,y,z,r in [(.178,-.18,.418,.016),(.202,-.166,.453,.012),(.219,-.151,.4,.013),(.197,-.18,.37,.009)]:
            s.orb((x*k,y,z),(r,.012,r*1.25),'B07FBA' if angry else 'F48B30',7,4,(0,0,k*36))

def mooncap(s):
    rig_plant(s)
    bell_body(s,['C99550','EDBE76','FFE69D','FFEAB0','FFF4C7','FFE7AE','F7B353','E69738'],'0C9284')
    for k in (-1,1):
        s.leaf([(k*x,.01,z,w,h) for x,z,w,h in [(.23,.341,.025,.02),(.316,.396,.059,.046),
                (.368,.408,.092,.057),(.448,.389,.072,.036),(.517,.33,.007,.006)]],
                (0,.86,k*.61),'68912D','D2DB41')
    s.skin('Cap')
    # Pulled-up ends of a crescent. A rippled enamel border rolls over radial gold gills.
    section=[(.26,.579,'FF9D37'),(.43,.652,'FFBB38'),(.64,.722,'FFDC61'),(.88,.77,'FFA522'),
             (.96,.777,'F38A27'),(1,.795,'42C9AD'),(1.013,.844,'77EFD0'),(.986,.884,'159599'),
             (.929,.921,'076981'),(.845,.948,'064574'),(.698,.962,'082957'),(.48,.965,'115880'),(.19,.963,'103866')]
    loops=[]
    for j,(r,z,col) in enumerate(section):
        nodes=[]
        for i in range(52):
            a=tau*i/52
            x=.572*r*sin(a)
            y=-.462*r*cos(a)
            crest=.108*sin(a)**6+.051*cos(6*a+.24)-.019*cos(3*a)
            h=z+crest*r*r+.081*r*cos(a)+(.016*(i%2) if 1<=j<=4 else 0)
            nodes.append((x,y,h))
        loops.append(nodes)
    s.loft(loops,lambda i,j:tint(section[j][2],.54 if 1<=j<=4 and i%2 else 1),'moon')
    for k in (-1,1):
        s.sweep([(k*x,.02,z,ry,rx,c) for x,z,rx,ry,c in [
            (.442,.937,.118,.24,'103866'),(.466,1.019,.104,.216,'114E70'),
            (.493,1.107,.078,.164,'128B95'),(.494,1.18,.059,.111,'1AA6A3'),
            (.467,1.238,.039,.079,'38C9AC'),(.425,1.272,.027,.049,'67EBC2'),
            (.38,1.264,.009,.012,'BDF5A8')]],navy,14)
        for j in range(2):
            oval(s,.281*k,0,.95+j*.033,.048-j*.01,.05-j*.01,.017,brass if j else copper,10)
        tube(s,[(k*.283*cos(pi*i/20),0,.973+.419*sin(pi*i/20)) for i in range(11)],.014,copper,8)
    ring(s,(0,0,1.387),.033,.013,brass)
    s.leaf([(0,0,1.4,.016,.011),(.087,.012,1.485,.064,.043),(.19,.04,1.489,.093,.052),
            (.278,.037,1.489,.064,.041),(.323,.021,1.535,.039,.023),(.31,.015,1.594,.009,.006)],
            (0,.48,.88),'477930','D5E845',10)
    s.joint("Drop",(0,0,1.375),(0,0,1.108),"Cap")
    s.skin("Drop")
    Tailor.split=len(s.v)
    s.body([(z,r,r,0,0,col) for z,r,col in [(1.003,.028,'FFA329'),(1.025,.082,'FFC635'),
        (1.069,.126,'FFE436'),(1.129,.134,'FFF352'),(1.182,.117,'FFD421'),(1.242,.08,'FFAD17'),
        (1.323,.029,'F89219'),(1.376,.012,'FFAE16')]],shine,18)
    s.orb((-.058,-.104,1.166),(.023,.011,.044),'FFFFCE',9,5,(-29,21,-24))
    s.orb((.037,-.102,1.052),(.044,.018,.019),'FFF69F',8,5,(28,-20,17))

def inkcap(s):
    rig_plant(s)
    bell_body(s,['663864','A76CAA','C494CE','DBB4DB','EED2E6','E1BDDF','A16AA1','A054A5'],'14888D',1.03)
    s.skin('Cap')
    profile=[(.168,.61,0,'98578C'),(.229,.689,0,'E2A3DA'),(.352,.738,0,'D891CE'),(.493,.73,0,'A959AB'),
        (.526,.704,0,'6C236D'),(.551,.706,0,'BA46BD'),(.563,.76,0,'DA6BE5'),(.53,.815,-.01,'80248F'),
        (.444,.897,-.024,'72248B'),(.325,1.003,-.046,'602274'),(.237,1.12,-.05,'7F2C97'),
        (.176,1.237,-.043,'932C9E'),(.123,1.337,-.009,'952FA6'),(.099,1.401,.037,'B551B7')]
    def brim(a):return .112*cos(a)+.045*cos(3*a+.26)
    loops=[]
    for j,(r,z,x,_) in enumerate(profile):
        loops.append([(x+r*sin(a),-.91*r*cos(a),z+brim(a)*min(1,r/.48)**2+(.018*(i%2) if j in (1,2,3) else 0))
            for i,a in enumerate(tau*i/40 for i in range(40))])
    s.loft(loops,lambda i,j:tint(profile[j][3],.48 if j in (1,2,3) and i%2 else 1),'ink')
    s.sweep([(x,0,h,r,r,c) for x,h,r,c in [(-.002,1.334,.11,'912C9B'),(.065,1.405,.093,'A33DA0'),
        (.148,1.447,.075,'AD52BF'),(.218,1.441,.062,'AB47B8'),(.264,1.396,.049,'8B2890'),
        (.266,1.324,.038,'621A79'),(.244,1.294,.025,'48195A')]],'87368B',12)
    ring(s,(.257,0,1.263),.069,.023,copper)
    for i,(a,j,w) in enumerate([(-.32,9,.062),(-.96,9,.04),(.79,9,.04),(.45,8,.028),
            (-.66,11,.041),(.49,10,.025),(1.72,10,.045),(2.75,9,.053),(-2.44,11,.042),(-1.88,8,.044)]):
        r,z,x,c=profile[j]
        s.orb((x+r*sin(a),-.91*r*cos(a),z+brim(a)*min(1,r/.48)**2),
              (w,.018,w*1.34),'D46BE3',9,5,(-33,0,a*180/pi))
    # Viscous beads hang from the brim and stretch on the casting frame.
    for i,(a,length) in enumerate([(0,.098),(-.76,.154),(.77,.126),(-1.21,.246),(1.36,.222),(2.74,.146)]):
        x,y,z=.548*sin(a),-.501*cos(a),.737+brim(a)
        key='Ink'+str(i)
        s.joint(key,(x,y,z),(x,y,z-length),'Cap')
        s.skin(key)
        s.body([(z+dz*length,r,r,y,x,c) for dz,r,c in [(-1,.016,'D962FE'),(-.94,.04,'BC41FC'),
            (-.76,.054,'9231D3'),(-.62,.043,'AA2BC7'),(-.34,.021,'702386'),(-.1,.028,'A333BF'),(.125,.043,'B947C6')]],ink,9)
        s.orb((x-.017,y-.04,z-.758*length),(.012,.008,.021),'FEDBFF',6,3)

def shieldcap(s):
    rig_plant(s)
    bark='844020'
    s.skin(lambda j:"Root" if not j else {"Root":.5,"Stem":.5} if j==1 else "Stem")
    logs=[]
    for z,rx,ry,y in [(0,.376,.345,0),(.14,.377,.328,.016),(.29,.326,.298,.012),
                     (.46,.289,.28,0),(.64,.311,.262,.015),(.84,.338,.22,.123),
                     (1.015,.312,.188,.132),(1.168,.246,.149,.147)]:
        logs.append([(rx*sin(a)+.03*sin(z*5+a*3),y-ry*cos(a),z+.033*(z>.63)*cos(a*3)) for a in [tau*i/22 for i in range(22)]])
    s.loft(logs,lambda i,j:tint('BF713C' if i in (0,1,2,20,21) else bark,.76 if i%2 else 1.28),'bark')
    for i in range(9):
        a=tau*(i+.48)/9
        s.skin(lambda j:('Stem' if j==0 else 'Root'))
        start=.248 if cos(a)>.69 else .415
        s.sweep([(r*sin(a),-r*cos(a),z,w,h) for r,z,w,h in [(.246,start,.046,.045),(.302,.196,.086,.085),
            (.347,.139,.118,.123),(.451,.128,.116,.093),(.537,.086,.092,.073),(.561,.042,.083,.045),(.561,0,.089,.043)]],
            'B26131' if i%2 else '99502C',8,(cos(a),sin(a),0))
    s.skin('Stem')
    face(s,0,-.268,.459,.97,'65AB2D',1.12,.047)
    for k in (-1,1):
        s.sweep([(k*x,y,z,r,r) for x,y,z,r in [(.018,-.302,.526,.02),(.066,-.313,.539,.041),
            (.14,-.28,.581,.046),(.205,-.248,.6,.03),(.245,-.217,.598,.01)]],'8F3D1A',8)
    # Three overlapping polypores slide on independent pivots. Banded growth rings
    # run around their upper surface, with a folded gill pattern underneath.
    for i,(x,y,z,rx,ry,h,bank) in enumerate([(0,.057,1.027,.61,.535,.318,-4),
                (-.249,-.081,.805,.438,.46,.257,8),(.246,-.131,.668,.401,.431,.223,-7)]):
        pivot='Shelf'+str(i)
        s.joint(pivot,(x,y,z),(x,y-.25,z),'Cap')
        s.skin(pivot)
        pattern=[(.183,-.47,'8A461F'),(.416,-.146,'D47931'),(.731,-.012,'FFBE73'),
            (.954,.045,'F2AD6F'),(1,.119,'FFE1A8'),(1,.211,'FFD58A'),(.969,.309,'FFA64B'),
            (.919,.401,'F88533'),(.816,.563,'CC4921'),(.724,.636,'F37028'),
            (.601,.79,'A63A1B'),(.406,.89,'C25225'),(.17,.966,'86361B')]
        q=Euler((radians(7),radians(bank),0)).to_matrix()
        def local(a,r,f):
            wave=.049*cos(4*a+.9*i)*r+.022*sin(6*a)*r+.14*r*cos(a)
            return V((x,y,z))+q@V((rx*r*sin(a),ry*(.23-.13*r-r*cos(a)),h*(f+wave)))
        s.loft([[local(j*tau/28,r,f+(.052 if 1<=n<=3 and j%2 else 0)) for j in range(28)]
                for n,(r,f,c) in enumerate(pattern)],lambda j,n:tint(pattern[n][2],.54 if 1<=n<=3 and j%2 else 1),'shelf')
        for a in ([-.729,.729] if not i else [-.4 if i==1 else .4]):
            p=local(a,.919,.433)
            s.orb(p,(.064,.049,.054),brass,9,5,(-30,0,a*180/pi))
            s.orb(p+V((sin(a),-cos(a),.69))*.024,(.042,.039,.037),'436865',8,4)
    for x,y,z in [(-.291,.135,1.267),(-.084,.124,1.319),(.076,.124,1.334),(.32,.107,.316),(-.34,.045,.367)]:
        s.skin('Shelf0' if z>1 else 'Stem')
        for i in range(5):
            a=tau*i/5
            s.orb((x+.056*sin(a),y+.061*cos(a),z+.038*cos(2*a)),(.064,.065,.061),
                  '94BE33' if i%2 else '638E2C',6,3)

def floatbud(s):
    s.joint("Root",(0,0,0),(0,0,.1))
    s.joint("Stem",(0,0,.105),(0,0,.35),"Root")
    s.skin('Root')
    # Lily leaf with a single V-shaped cleft. The support socket stays open.
    pad=[(.24,0,'39612A'),(.77,.002,'517D2E'),(.987,.019,'7CAF38'),(1,.048,'BCD74B'),
         (.97,.061,'88AB2E'),(.789,.079,'59842B'),(.3,.088,'75A239')]
    def leafpoint(i,r,z):
        a=tau*i/60
        d=.76*r*(1+.029*cos(a*8)-.215*(i==0))
        return d*sin(a),-d*cos(a),z+(.014*cos(a*8)+.016)*r*r
    s.loft([[leafpoint(i,r,z) for i in range(60)] for r,z,c in pad],
           lambda i,j:tint(pad[j][2],1.27 if i%3==0 else 1),'pad')
    s.skin('Stem')
    # Closed annular mesh, no faces spanning the planting hollow.
    loops=[]
    profile=[(.364,.396,'87F0B0'),(.405,.442,'60E0BE'),(.518,.44,'35CFBD'),(.59,.401,'26B7B6'),
             (.644,.327,'199396'),(.656,.25,'157E7D'),(.611,.162,'106B61'),(.548,.114,'174D46'),
             (.379,.112,'1E5B47'),(.337,.17,'194F35'),(.337,.33,'306E37'),(.34,.393,'8DC844')]
    n=72
    for j,(r,z,col) in enumerate(profile):
        loop=[]
        for i in range(n):
            a=tau*i/n
            bump=(.5-.5*cos(12*a))**2
            x=(r-.034*bump)*sin(a)
            y=-(r-.034*bump)*cos(a)
            loop.append((x,y,z-.022*bump))
        loops.append(loop)
    start=len(s.v)
    s.loft(loops,lambda i,j:tint(profile[j][2],.77 if i%6==3 else 1),'float')
    s.faces.pop();s.faces.pop()
    top=start+n*(len(loops)-1)
    for i in range(n):
        k=(i+1)%n
        s.faces.append((top+i,top+k,start+k,start+i))
    s.stats['float']+=4
    face(s,0,-.638,.325,.746,'098379',0,.038)
    for k in (-1,1):
        pts=[(x*k,y,z,w,h) for x,y,z,w,h in [(.081,-.632,.149,.021,.017),
             (.215,-.605,.172,.051,.041),(.367,-.532,.223,.092,.032),
             (.511,-.385,.27,.078,.033),(.602,-.276,.311,.008,.006)]]
        s.leaf(pts,(-.31*k,.36,.91),'65862A','BFCB35')
        tube(s,[(x,y-.041,z) for x,y,z,w,h in pts],.009,'DAE966',6,(0,0,1))
        s.orb((.114*k,-.684,.136),(.022,.016,.022),'F8A52D',8,4)
    s.orb((0,-.633,.136),(.16,.049,.041),brass,12,6,p=.56)
    s.joint("Bloom",(.356,.347,.341),(.356,.347,.631),'Stem')
    s.skin('Bloom')
    for k in (-1,1):
        s.leaf([(.337,.362,.364,.02,.02),(.362+.11*k,.365,.46,.103,.059),
              (.377+.239*k,.364,.498,.087,.033),(.403+.306*k,.334,.523,.006,.005)],
              (.06,.9,.42),'547838','ADD33D')
    for i in range(11):
        a=tau*i/11
        s.leaf([(.34+r*cos(a),.333+r*sin(a),.41+z*(1+.28*(i%2)),w,h)
            for r,z,w,h in [(0,0,.013,.02),(.065,.056,.069,.032),(.108,.113,.078,.024),
            (.147,.18,.05,.021),(.15,.216,.005,.006)]],(-sin(a),cos(a),0),
            'E61B46' if i%2 else 'FA245C','FF98A6')
    for i in range(5):
        a=tau*i/5
        p=(.339+.062*cos(a),.334+.065*sin(a),.684+.038*sin(3*a))
        tube(s,[(.34,.334,.473),p],.012,brass,5)
        s.orb(p,(.022,.022,.025),'FFB72D',7,4)
def motion(name,pose,clip,t,w,smooth):
    sway=sin(w)
    pulse=sin(pi*smooth(.06,.9,t))
    if name=='Floatbud' and clip!='Death':
        dip=pulse if clip=='Attack' else 0
        pose("Stem",1.3*sway,1.8*sway,shift=(0,0,.014*sway-.047*dip))
        pose("Bloom",7*sin(w+.36)-14*dip,9*sway,8*sway,scale=(1+.17*dip,)*3)
        return
    if clip=='Death':
        fall=smooth(.08,.81,t)
        if name=='Floatbud':
            pose("Stem",3*fall,3*fall,shift=(0,0,-.042*fall))
            pose("Bloom",56*fall)
        else:
            droop=18 if name=='Shieldcap' else 28
            pose("Stem",11*fall,-droop*fall,shift=(0,0,.068*fall))
            pose("Cap",13*fall,-21*fall)
        pose("Root",scale=(1-.985*smooth(.47,1,t),)*3)
        return
    if clip=='Idle':
        pose("Stem",1.5*sway,2*sway,shift=(0,0,.013*sway))
        pose("Cap",-2*sin(w-.4),-2*sin(w-.5),3*sway)
        if name=='Mooncap':
            pose('Drop',6*sway,8*sin(w+.7))
        if name=='Inkcap':
            for i in range(6): pose('Ink'+str(i),4*sin(w+i),scale=(1,1+.065*sin(w+i),1))
        return
    wind=smooth(0,.29,t)-smooth(.29,.48,t)
    cast=smooth(.29,.48,t)-smooth(.51,.96,t)
    if name=='Mooncap':
        pose('Stem',-6*wind+5*cast,shift=(0,0,.075*cast-.066*wind))
        pose('Cap',-4*cast,7*wind)
        pose('Drop',-14*cast,scale=(1+.22*wind-.66*cast,)*3)
    elif name=='Shieldcap':
        close=smooth(.04,.31,t)-smooth(.72,.99,t)
        for i,(dx,dy,dz) in enumerate([(0,-.196,-.275),(.049,-.229,-.262),(-.066,-.281,-.36)]):
            pose("Shelf"+str(i),28*close,0,(i-1)*3*close,shift=(dx*close,dy*close,dz*close))
    elif name=='Inkcap':
        pose('Stem',-15*wind+19*cast,shift=(0,0,-.032*wind))
        pose('Cap',-8*wind+10*cast,6*cast)
        for i in range(6):
            pose('Ink'+str(i),15*wind-34*cast,scale=(1-.32*cast,1+.46*cast,1-.32*cast))

class Cut(Sculpt):
    # Reuse the joint positions of the original walk cycle.
    def loft(self, loops, pigment, label='form'):
        if not getattr(self,'skeleton_only',False):
            super().loft(loops,pigment,label)

def patient(s,sleepy):
    s.skeleton_only=True
    gardener(s)
    s.skeleton_only=False
    s.skin('Back')
    s.body([(1.25,.126,.118,-.076,0),(1.524,.147,.147,-.191,0)],skin,8)
    s.skin("Head")
    s.body([(1.43,.152,.117,-.234,0,'749C81'),(1.551,.201,.163,-.245,0),
         (1.703,.277,.189,-.206,0),(1.846,.274,.197,-.188,0),(1.955,.26,.203,-.164,0),
         (2.033,.183,.148,-.161,0),(2.052,.074,.061,-.174,0)],skin,14,.8 if sleepy else .66)
    s.skin("Jaw")
    s.orb((0,-.303,1.494),(.185,.146,.119),skin,9,5,p=.7)
    s.orb((0,-.423,1.556),(.141,.039,.061),dark,9,4,p=.65)
    s.skin("Head")
    for k in (-1,1):
        s.orb((.284*k,-.186,1.734),(.072,.059,.084),skin,8,4)
        s.orb((.305*k,-.229,1.735),(.031,.024,.044),'61927E',6,3)
        s.orb((.053*k,-.461,1.558),(.032,.025,.041),ivory,6,3,(0,7*k,0),.46)
        rot=(0,8*k,10*k)
        s.orb((k*.114,-.392,1.782),(.114,.042,.101),'447060',8,5,rot,.7)
        s.orb((k*.114,-.419,1.786),(.098,.036,.076 if sleepy else .061),ink,8,4,rot)
        s.orb((k*.114,-.438,1.786),(.079,.029,.067 if sleepy else .044),'FFD545',8,4,rot)
        s.orb((k*.099,-.465,1.784),(.014,.007,.026),ink,6,3)
        s.sweep([(x*k,y,z,w,h) for x,y,z,w,h in [(.016,-.421,1.891,.022,.026),
            (.076,-.433,1.892,.046,.039),(.181,-.414,1.861,.043,.039),(.239,-.357,1.833,.016,.018)]],
            '265555',7)
    s.sweep([(0,-.403,1.823,.042,.036),(0,-.445,1.749,.051,.056),(0,-.509,1.693,.079,.082),
             (0,-.577,1.673,.062,.059),(0,-.596,1.678,.019,.016)],'ABD599',9,(1,0,0))

def mitt(s,at,k,side=False):
    x,y,z=at
    s.orb(at,(.099,.071,.106),skin,8,4,p=.61)
    for i in range(3):
        q=(x+k*(i-1)*.056,y-.036,z-.082) if side else (x-k*.043,y-.042,z+.053*(i-1))
        s.orb(q,(.036,.049,.081) if side else (.096,.045,.036),skin,6,3,p=.74)
    s.orb((x-k*.07,y-.018,z+.076),(.049,.04,.055),skin,6,3)

def sleepwalker(s):
    patient(s,True)
    plum='543278'
    lilac='C6A0DB'
    def stripes(profiles,n):
        s.loft([[(x+r*sin(a),y-d*cos(a),z) for a in [tau*i/n for i in range(n)]]
            for z,x,y,r,d in profiles],lambda i,j:plum if i%4 in (0,1) else lilac,'flannel')
    s.skin(lambda j:'Pelvis' if j<3 else {'Pelvis':.44,'Back':.56} if j==3 else 'Back')
    stripes([(.464,0,.074,.201,.163),(.566,0,.068,.313,.272),(.741,0,.046,.389,.326),
        (.936,0,.022,.394,.337),(1.095,0,-.04,.351,.271),(1.24,0,-.062,.297,.21),
        (1.33,0,-.079,.268,.197),(1.413,0,-.102,.158,.146)],32)
    s.skin('Pelvis')
    for z,r in [(.752,.049),(.951,.04)]:
        s.orb((0,-.297,z),(r,.024,r),brass,8,4)
    s.skin('Back')
    oval(s,0,-.108,1.385,.237,.219,.044,plum)
    for k,side in ((1,'L'),(-1,'R')):
        arm,fore,wrist='Arm_'+side,'Elbow_'+side,'Wrist_'+side
        elbow=(k*.439,-.239,1.048)
        hand=(k*.276,-.603,1.048)
        s.joint(arm,(k*.243,-.082,1.293),elbow,'Back')
        s.joint(fore,elbow,hand,arm)
        s.joint(wrist,hand,(k*.129,-.65,1.05),fore)
        s.skin(lambda j:arm if j<3 else {arm:.48,fore:.52} if j==3 else fore)
        s.sweep([(x*k,y,z,w,w,c) for x,y,z,w,c in [(.183,-.093,1.294,.099,plum),
            (.288,-.117,1.271,.133,lilac),(.404,-.165,1.156,.116,plum),
            (.439,-.239,1.048,.118,lilac),(.436,-.33,1.029,.124,plum),
            (.39,-.449,1.036,.116,lilac),(.34,-.53,1.041,.103,plum),
            (.326,-.539,1.041,.129,lilac),(.289,-.586,1.047,.125,lilac)]],lilac,10,(0,1,0))
        s.skin(wrist)
        mitt(s,(k*.233,-.632,1.051),k)
        s.skin(lambda j:'Knee_'+side if j<2 else 'Thigh_'+side)
        stripes([(.208,k*.162,.033,.078,.073),(.36,k*.164,-.004,.124,.121),
                 (.491,k*.153,-.053,.14,.164),(.69,k*.142,.041,.14,.134)],16)
        s.skin('Knee_'+side)
        oval(s,k*.166,0,.339,.129,.15,.036,lilac,10)
        s.body([(.15,.077,.081,.039,k*.158),(.331,.072,.089,.006,k*.164)],skin,8)
        s.skin('Shoe_'+side)
        s.body([(0,.173,.231,-.053,k*.179),(.056,.178,.245,-.051,k*.179),(.121,.161,.21,-.062,k*.179)],'B85238',10)
        s.orb((k*.183,-.071,.124),(.188,.257,.106),'FF8462',10,5)
        for i in range(9):
            a=tau*i/9
            s.orb((k*.182+.129*cos(a),-.104+.165*sin(a),.134+.018*cos(4*a)),(.075,.085,.079),'FF9063',6,3)
    # Long nightcap with a tassel lagging behind the motion of the head.
    s.skin('Head')
    s.body([(1.913,.284,.248,-.161,0,plum),(1.932,.299,.256,-.16,0),
        (1.983,.303,.264,-.159,0),(2.006,.288,.253,-.16,0,plum)],lilac,20)
    s.joint('Tassel',(-.459,-.087,1.965),(-.58,-.06,1.301),'Head')
    s.skin(lambda j:'Head' if j<=8 else {'Head':.4,'Tassel':.6} if j==9 else 'Tassel')
    s.sweep([(x,y,z,r,r,plum if i%2 else lilac) for i,(x,y,z,r) in enumerate([
        (.01,-.156,1.944,.267),(0,-.155,2.016,.26),(-.023,-.15,2.087,.233),
        (-.088,-.147,2.151,.196),(-.172,-.14,2.185,.173),(-.266,-.122,2.179,.157),
        (-.343,-.108,2.135,.145),(-.412,-.096,2.057,.129),(-.469,-.088,1.962,.111),
        (-.513,-.079,1.853,.105),(-.55,-.075,1.735,.095),(-.577,-.068,1.615,.078),
        (-.596,-.061,1.498,.061),(-.607,-.056,1.389,.046),(-.615,-.052,1.296,.026)])],plum,12)
    s.skin('Tassel')
    s.orb((-.615,-.052,1.284),(.056,.049,.053),brass,9,5)
    stripes([(1.055,-.615,-.05,.081,.079),(1.173,-.615,-.05,.067,.067),(1.248,-.615,-.05,.028,.028)],16)
    # Pillow, embroidered crescent and drowsy eyelids disappear together on waking.
    Tailor.split=len(s.v)
    s.skin('Head')
    for k in (-1,1):
        s.orb((k*.113,-.454,1.827),(.106,.033,.078),skin,9,4,(0,5*k,9*k),.53)
        tube(s,[(x*k,y,z) for x,y,z in [(.043,-.468,1.777),(.109,-.486,1.759),(.196,-.446,1.776)]],.013,dark,6)
    s.skin('Back')
    pillow='FFF0C9'
    s.orb((0,-.449,1.091),(.366,.185,.326),pillow,14,9,(-8,-7,0),.55)
    for k in (-1,1):
        for j in (-1,1):
            s.sweep([(.23*k,-.455,1.09+.187*j,.09,.118),(.321*k,-.45,1.091+.278*j,.071,.078),
                     (.375*k,-.449,1.091+.349*j,.018,.024)],pillow,8)
    s.sweep([(.09+.082*cos(a),-.628,1.253+.082*sin(a),.025,.008+.038*sin(i*pi/8))
        for i,a in enumerate([1.197+i*.491 for i in range(9)])],'FFB42C',8)

def drowsy(rig,pose,clip,t,w,smooth):
    if clip=='Death': return
    if clip=='Dash':
        pose("Back",17+2*sin(2*w),3*sin(w),12*cos(w))
        pose("Head",-18,-3,-9*cos(w))
        pose("Jaw",19+6*sin(2*w))
    else:
        pose('Head',5+3*sin(w),-8+2*sin(w),3*cos(w))
    pose("Tassel",11*sin(w-.6),5*sin(w))
    for k,side in ((1,'L'),(-1,'R')):
        dash=clip=='Dash'
        pose("Arm_"+side,31*k*cos(w) if dash else 0,-12*k if dash else 0)
        pose("Elbow_"+side,-14 if dash else 0)
        pose("Wrist_"+side)
def bellringer(s):
    patient(s,False)
    tunic='572F4A'
    apron='815138'
    oxid='418A81'
    soot='23444B'
    # Wind-swept forelock, three locks of beard, no hat.
    s.skin('Head')
    s.body([(1.72,.181,.074,-.028,0),(1.885,.292,.138,-.077,0),
            (2.021,.269,.211,-.151,0),(2.072,.141,.129,-.136,0)],soot,12)
    for k in (-1,1):
        s.sweep([(.146*k,-.316,1.995,.073,.085),(.241*k,-.297,1.955,.068,.074),
              (.257*k,-.284,1.858,.05,.049),(.25*k,-.273,1.801,.012,.014)],'265558',7)
        s.sweep([(x*k,y,z,w,w) for x,y,z,w in [(.059,-.211,1.975,.094),
            (.193,-.243,2.018,.085),(.283,-.192,2.063,.033),(.299,-.143,2.141,.007)]],soot,7)
    s.sweep([(.14,-.329,1.959,.067,.071),(.064,-.302,2.046,.134,.116),
             (-.093,-.31,2.064,.127,.106),(-.176,-.352,2.02,.087,.085),
             (-.236,-.397,1.949,.024,.016)],'2F6261',9)
    s.skin('Jaw')
    for k in (-1,0,1):
        s.body([(1.32+.045*abs(k),.054,.064,-.391,k*.127),
            (1.387,.081,.079,-.4,k*.119),(1.498,.077,.068,-.413,k*.111),
            (1.511,.057,.044,-.405,k*.096)],soot if k else '33575B',7,.64)
    s.skin(lambda j:"Pelvis" if j<2 else "Back")
    s.body([(.491,.332,.248,.041,0),(.729,.331,.267,.043,0),(.91,.351,.251,.013,0),
            (1.204,.364,.26,-.033,0),(1.346,.393,.231,-.053,0),
            (1.395,.263,.173,-.091,0)],tunic,12,.76)
    s.skin('Back')
    s.body([(.456,.374,.076,-.182,0,'693621'),(.498,.362,.084,-.184,0,brass),
            (.536,.354,.085,-.18,0),(.997,.31,.069,-.213,0),
            (1.083,.295,.06,-.218,0)],apron,10,.61)
    s.body([(.94,.367,.325,.013,0),(1.026,.374,.332,.006,0)],'5B3426',12,.82)
    s.orb((0,-.268,.767),(.202,.044,.116),'A16640',9,4,p=.42)
    for k in (-1,1):
        s.skin('Back')
        tube(s,[(.226*k,-.295,1.007),(.293*k,-.289,1.286),(.305*k,-.192,1.419),
            (.324*k,-.047,1.453),(.278*k,.236,1.407),(.174*k,.313,1.09)],.058,leather,7,(1,0,0))
        for x,y,z in [(.276,-.344,1.229),(.245,-.342,1.047),(.141,-.308,.79)]:
            s.orb((k*x,y,z),(.042,.025,.037),brass,6,3,p=.6)
        tube(s,[(x*k,-.358,z) for x,z in [(.221,1.273),(.345,1.246),(.326,1.154),
              (.204,1.182),(.221,1.273)]],.013,shine,6)
        side='L' if k==1 else 'R'
        thigh,shin,boot='Thigh_'+side,'Knee_'+side,'Shoe_'+side
        s.skin(lambda j:shin if j<2 else thigh)
        s.body([(.205,.133,.122,.033,k*.176),(.363,.139,.149,.004,k*.17),
            (.486,.164,.171,-.047,k*.164),(.697,.152,.147,.037,k*.166)],tunic,8,.78)
        s.skin(shin)
        oval(s,k*.174,.016,.32,.153,.151,.044,'75415B',8)
        s.skin(boot)
        s.orb((k*.193,-.178,.152),(.155,.114,.061),'395C5D',9,4,p=.65)
        s.body([(0,.172,.252,-.015,k*.193),(.063,.184,.259,-.012,k*.193,'965734'),
                (.074,.182,.258,-.009,k*.193,brass),(.104,.179,.251,-.005,k*.193),
                (.179,.162,.213,.013,k*.193),(.212,.137,.147,.039,k*.193),
                (.278,.137,.144,.038,k*.193)],soot,10,.58)
        arm,fore,wrist='Arm_'+side,'Elbow_'+side,'Wrist_'+side
        hand=(k*.509,-.18,.784)
        elbow=(k*.491,-.059,1.031)
        s.joint(arm,(k*.334,-.068,1.321),elbow,'Back')
        s.joint(fore,elbow,hand,arm)
        s.joint(wrist,hand,(k*.52,-.216,.633),fore)
        s.skin(arm)
        s.sweep([(x*k,y,z,r,r,c) for x,y,z,r,c in [(.257,-.069,1.297,.113,'A54421'),
            (.357,-.064,1.303,.154,'CA5D28'),(.421,-.062,1.224,.134,'CC6536'),
            (.448,-.057,1.166,.139,'9F4424'),(.467,-.059,1.148,.162,'F6934A'),
            (.486,-.059,1.08,.157,'E9743E')]],leather,9)
        s.skin(lambda j:arm if not j else {arm:.5,fore:.5} if j==1 else fore)
        s.sweep([(.471*k,-.062,1.157,.112,.103),(*elbow,.092,.092),
            (.512*k,-.107,.953,.113,.11),(*hand,.075,.075)],skin,8)
        s.skin(wrist)
        mitt(s,(k*.511,-.21,.738),k,k==1)
    # The hammer travels in a vertical arc beside the shoulder.
    s.skin('Wrist_R')
    tube(s,[(-.513,.048,.795),(-.511,-.525,.665)],.038,'A46A37',8,(1,0,0))
    s.sweep([(-.546,-.487+.22*u,.674-u,r,r,c) for u,r,c in [
        (-.17,.094,leather),(-.159,.111,brass),(-.103,.113,brass),(-.092,.105,soot),
        (.092,.105,soot),(.105,.113,brass),(.161,.112,brass),(.17,.089,leather)]],apron,10,(1,0,0))
    s.skin('Back')
    for k in (-1,1):
        tube(s,[(k*.323,.137,1.008),(k*.398,.25,1.324),(k*.324,.437,2.175)],.053,apron,6,(1,0,0))
    tube(s,[(-.41,.481,2.193),(.41,.481,2.193)],.067,apron,8)
    ring(s,(0,.481,2.24),.076,.023,brass,10)
    pivot=(0,.48,2.194)
    s.joint("Bell",pivot,(0,.48,1.482),'Back')
    s.skin("Bell")
    # Hollow bell, alternating bands of bronze and verdigris at the rim.
    rims=[(.052,2.199,leather),(.174,2.142,brass),(.248,2.081,oxid),(.284,2.027,'236966'),
          (.307,1.846,'428A7B'),(.344,1.748,'3F7567'),(.389,1.684,copper),(.4,1.639,shine),
          (.469,1.592,oxid),(.502,1.538,'216666'),(.513,1.496,brass),(.513,1.459,shine),
          (.465,1.455,'785635'),(.432,1.524,soot),(.293,1.758,'17383B'),(.175,2.038,'132A2D')]
    s.loft([[(r*sin(a),.48-r*cos(a),z) for a in [tau*i/20 for i in range(20)]] for r,z,c in rims],
        lambda i,j:tint(rims[j][2],.54 if (j*7+i*19)%13 in (3,6,7) else 1),'bell')
    s.joint('Clapper',(0,.48,1.999),(0,.48,1.348),'Bell')
    s.skin('Clapper')
    tube(s,[(0,.48,2.047),(0,.48,1.416)],.028,soot,7)
    s.orb((0,.48,1.398),(.095,.092,.102),brass,9,5)

def toll(rig,pose,clip,t,w,smooth):
    if clip=='Death':
        # The bronze rim is the first point to reach the ground.
        fall=smooth(.07,.82,t)
        pose('Root',-81*fall,0,-8*fall,(0,0,.643*fall**3))
        pose('Back',-3*fall)
    if clip=='Attack':
        load=smooth(0,.18,t)-smooth(.18,.36,t)
        hit=smooth(.18,.48,t)-.31*smooth(.48,.58,t)-.69*smooth(.58,1,t)
        kick=sin((t-.48)*tau*4)*smooth(.46,.51,t)*(1-smooth(.5,.99,t))
        pose('Arm_R',-38*load+130*hit)
        pose('Elbow_R')
        pose('Wrist_R')
        pose('Back',-3*load+9*hit,6*hit,-9*hit)
        pose('Arm_L',-34*hit)
        pose('Bell',0,8*kick)
        pose('Clapper',0,-24*kick)
    else:
        pose('Bell',3*sin(w),3*cos(w))
        pose('Clapper',8*cos(w),6*sin(w))

def ground_steps(scene,rig,obj):
    # Sample the soles (or the back prop during a fall) before keying the
    # vertical correction. Collect first so no key can bias the next sample.
    root=rig.pose.bones['Root']
    up=root.bone.matrix_local.to_quaternion().inverted() @ V((0,0,1))
    for clip in bpy.data.actions:
        if clip.name not in ('Walk','Dash','Death'): continue
        rig.animation_data.action=clip
        keys=[]
        for i in range(1,int(clip.frame_range[1])+1):
            scene.frame_set(i)
            mesh=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
            offset=min(v.co.z for v in mesh.vertices)
            keys.append(root.location.copy()-up*offset)
        for frame,value in enumerate(keys,1):
            root.location=value
            root.keyframe_insert(data_path="location",frame=frame,group=root.name)
    rig.animation_data.action=bpy.data.actions["Idle"]

if __name__=="__main__":
    selected=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    plants={'Mooncap':mooncap,'Inkcap':inkcap,'Shieldcap':shieldcap,'Floatbud':floatbud}
    for name in selected or [*plants,'Sleepwalker','Bellringer']:
        if name=='Sleepwalker':
            deliver(name,sleepwalker,Cut,finish=separate,pose_hook=drowsy,dash_frames=16,post_animate=ground_steps)
        elif name=='Bellringer':
            deliver(name,bellringer,Cut,pose_hook=toll,post_animate=ground_steps)
        else:
            deliver(name,plants[name],plant_motion=motion,finish=detached if name=='Mooncap' else None)
