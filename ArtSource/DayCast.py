"""Blender background authoring for the daytime garden. Run from the project root."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from Characters import *

def tube(s,pts,r,c,n=7,axis=(0,-1,0)):
    s.sweep([(*p,r,r) for p in pts],c,n,axis)
def oval(s,x,y,z,rx,ry,r,c,n=14):
    s.body([(z-r,rx*.97,ry*.97,y,x),(z,rx,ry,y,x),(z+r,rx*.97,ry*.97,y,x)],c,n)
def face(s,x,y,z,b=1,iris=teal,angry=0,mouth=.009):
    for k in (-1,1):
        def ball(dx,dy,dz,w,d,h,col,n=9,m=5):
            s.orb((x+k*dx*b,y+dy*b,z+dz*b),(w*b,d*b,h*b),col,n,m,(-6,k*angry*10,14*k))
        ball(.128,.012,0,.099,.042,.111,ink)
        ball(.128,0,-.009,.095,.044,.101,ivory)
        ball(.113,-.03,-.014,.069,.037,.089,iris)
        ball(.106,-.054,-.001,.051,.023,.072,ink,8,4)
        ball(.089,-.077,.032,.02,.012,.023,'FFFFFF',6,4)
        s.sweep([(x+k*u*b,y+d*b,z+(v+angry*a)*b,r*b,r*b) for u,d,v,a,r in
            [(.035,-.028,.138,-.062,.009),(.112,-.023,.166,-.044,.021),(.196,.025,.146,.014,.017),(.24,.062,.109,.074,.004)]],dark,6)
    tube(s,[(x+dx*b,y-mouth*b,z+(dz-.014*angry)*b) for dx,dz in [(-.059,-.119),(-.035,-.136),(0,-.14),(.035,-.136),(.059,-.119)]],b*.011,'6F3131',6)
def basal(s,col='54812E',end='B8CF44',r=.59):
    s.skin('Root')
    s.body([(0,.19,.19,0,0),(.034,.32,.31,0,0),(.15,.16,.15,0,0)],col)
    for i in range(10):
        a=tau*i/10; sn,cs=sin(a),cos(a)
        R=r*(1-.18*(i%2))
        s.leaf([(sn*R*t,cs*R*t,z+.134*t*(i%2),w,h) for t,z,w,h in
            [(0,.048,.045,.02),(.31,.117,.127,.045),(.6,.159,.178,.057),(.78,.12,.126,.041),(1,.013,.008,.006)]],
            (cs,-sn,0),col,end)
def stem(s,top,rad=.08,col='7DAB3A'):
    s.skin("Stalk")
    s.sweep([(x,0,h*top,rad*w,rad*w) for x,h,w in [(0,.08,1.65),(.081,.28,1),(.058,.43,1),(-.038,.57,.91),(-.058,.76,.79),(0,1.04,1.36)]],col,10)
    for k in (-1,1):
        s.leaf([(k*x,.03,z*top+(k-1)*.025,w,h) for x,z,w,h in
            [(0,.51,.015,.013),(.14,.69,.045,.025),(.325,.697,.166,.064),(.47,.58,.149,.063),(.56,.39,.02,.01)]],
            (0,.82,.4*k),'48863C','B9D844')
def halo(s):
    basal(s)
    stem(s,.912,.056,'809938')
    s.skin("Crown")
    profile=[(.825,.067,'D26B0F'),(.867,.212,'FF9E0C'),(.96,.314,'FFBE13'),(1.09,.391,'FFDC23'),(1.22,.409,'FFF05D'),(1.342,.363,'FFDA39'),(1.451,.234,'FFB324'),(1.554,.107,'F69A21'),(1.637,.044,'DF7516')]
    s.body([(z,r,r*.9,0,0,c) for z,r,c in profile],'FFD241',24)
    for i in range(12):
        a=(i+.5)*tau/12
        if i not in (0,11):
            s.sweep([(r*sin(a),-.90*r*cos(a),z,.015,.019,c) for z,r,c in profile[1:-1] for c in [blend('D9630C','FFBF2F',clamp(1-abs(z-1.16)*3))]],'ED981B',5,(cos(a),sin(a),0))
    for k in (-1,1):
        s.leaf([(k*x,.01,z,w,h) for x,z,w,h in [(0,.826,.04,.031),(.164,.894,.133,.05),(.369,.934,.174,.075),(.461,1.07,.135,.052),(.49,1.204,.06,.021),(.567,1.21,.007,.006)]],(0,1,0),'9F4215','FFA530')
        tube(s,[(k*x,0,z) for x,z in [(0,1.699),(.115,1.676),(.247,1.605),(.326,1.51),(.349,1.436),(.327,1.379),(.275,1.38),(.257,1.423),(.286,1.455),(.315,1.44)]],.018,copper,7)
        s.orb((k*.274,-.258,1.095),(.04,.019,.018),'FF792B',8,4,(0,0,k*40))
    s.leaf([(0,0,.775,.021,.018),(0,-.158,.84,.042,.025),(0,-.271,.955,.067,.039),(0,-.332,1.034,.006,.005)],(1,0,0),'B35115','FFA023')
    for z in (1.626,1.666):oval(s,0,0,z,.075,.075,.02,copper,10)
    face(s,0,-.343,1.211,.97,'158270')
    s.skin('Tip')
    s.leaf([(0,0,1.674,.01,.01),(.052,0,1.772,.086,.038),(.146,.004,1.84,.088,.03),(.222,.008,1.921,.004,.004)],(.73,0,-.68),'478139','C0DA44')
    tube(s,[(0,-.023,1.683),(.079,-.048,1.791),(.174,-.029,1.865)],.008,'DAE767',5)

def guard(s):
    basal(s,'244D45','69AC61',.74);s.skin('Crown')
    s.body([(.089,.302,.23,0,0,'713A29'),(.179,.518,.35,0,0),(.408,.552,.395,0,0,'BD6438'),(.762,.512,.38,0,0,'E89C57'),(.926,.344,.29,0,0)],'A5532C',16,.73)
    face(s,0,-.375,.575,1.25,'4FB99F',1,.016)
    for k in (-1,1):
        s.orb((k*.446,-.233,.4),(.106,.092,.21),'E4803D',10,5,(0,k*17,k*28))
        for j in range(3):s.orb((k*(.325+j*.041),-.368+j*.014,.431+.049*(j%2)),(.018,.012,.029),'FFBE69',6,4)
    s.skin('Tip')
    s.body([(.769,.565,.43,0,0,'275A43'),(.839,.605,.47,0,0,'A3C14B'),(.924,.571,.429,0,0), (1.074,.44,.348,0,0),(1.181,.277,.221,0,0),(1.209,.09,.08,0,0)],'60923D',16,.82)
    for j in range(9):
        a=tau*j/9
        s.sweep([(r*sin(a),-r*.76*cos(a),z,w,w,c) for r,z,w,c in [(.42,.938,.102,'5A8638'),(.53,1.018,.084,'A6BC46'),(.635,1.124,.004,'FFDF6F')]],'A8CA46',7,(cos(a),sin(a),0))
    tube(s,[(0,0,1.15),(.022,.032,1.281),(.089,.047,1.341)],.051,'824530')
    s.leaf([(0,0,1.259,.018,.01),(-.124,-.026,1.342,.092,.033),(-.247,-.019,1.363,.062,.026),(-.36,0,1.301,.006,.005)],(0,.64,.76),'3D8D41','D1E344')

def bell(s):
    basal(s,'194B67','70D4CB');stem(s,.72,.066,'309C88');s.skin('Crown')
    s.body([(.603,.222,.21,0,0,'245891'),(.644,.424,.36,0,0,'C4FFFF'),(.712,.398,.333,0,0),(.83,.364,.326,0,0),(.999,.406,.364,0,0,'69E3ED'),(1.205,.327,.313,0,0), (1.37,.158,.15,0,0),(1.4,.039,.037,0,0)],'418ECC',18)
    for j in range(9):
        a=j*tau/9
        x,y=.346*sin(a),-.288*cos(a)
        s.body([(.452,.008,.008,y,x),(.578,.072,.062,y,x,'CDFFFF'),(.678,.058,.06,y,x)],'63CBDC',6)
    face(s,0,-.326,.969,1.075,'237EC6',mouth=.002)
    s.skin('Tip')
    for k in (-1,1):
        for j in range(3):
            s.leaf([(k*r,.008+(j-1)*r*.82,z,w,h) for r,z,w,h in [(0,1.37,.018,.015),(.148,1.422,.129,.054),(.286,1.36,.097,.045),(.366,1.205,.007,.005)]],(0,1,0),'1E6E84','47D6D5')
    tube(s,[(0,0,1.36),(.056,0,1.496),(.167,0,1.546),(.274,0,1.513),(.307,0,1.449)],.026,'1E827F')
    s.orb((.31,0,1.411),(.065,.065,.09),'C6FBFF')

def ember(s):
    basal(s,'722D40','F8AE38');stem(s,.57,.082,'579540');s.skin('Crown')
    s.body([(.406,.078,.073,.06,0),(.46,.228,.185,0,0),(.62,.346,.28,0,0,'FF5534'),(.85,.393,.35,0,0,'F54632'),(1.05,.34,.312,.04,.031),(1.2,.244,.21,.068,.12,'DD2436'),(1.338,.125,.121,.11,.258),(1.479,.025,.023,.163,.311,'FF9625')],'BF2A33',16)
    face(s,0,-.309,.863,.995,'F7A51F',1,-.005)
    for k in (-1,1):
        for j in range(3):
            s.orb((k*(.219+j*.039),-.232+.027*j,.71+.037*j),(.025,.022,.035),'FFBB28',7,4,(0,0,k*39))
    s.skin('Tip')
    for j in range(5):
        d=j-2;h=.605-.056*abs(d)
        s.leaf([(d*.089-.23*t,.055+d*.081,1.08+t*h,w,dz) for t,w,dz in [(0,.106,.058),(.43,.168,.085),(.72,.096,.06),(1,.006,.003)]],(.83,-.44,.08),'C93228' if j%2 else 'F5621B','FFDB39')
def thorn(s):
    basal(s,'174339','75CA77',.825)
    s.skin('Crown')
    s.orb((0,0,.427),(.429,.377,.34),'A23F85',14,8)
    for i in range(12):
        a=tau*(i+.5)/12
        h=.55+.23*(i%2)
        if cos(a)>.63:h=.249
        s.leaf([(sin(a)*r,-cos(a)*r,z+h*t,w,q) for r,z,t,w,q in [(.109,.13,0,.04,.02),(.367,.151,.22,.188,.09),(.571,.186,.52,.153,.082),(.669,.204,.802,.07,.041),(.707,.226,1,.005,.004)]],(cos(a),sin(a),0),'256463','83DC91')
    face(s,0,-.345,.478,.877,'95CA58',.9)
    s.skin('Tip')
    for i in range(8):
        a=tau*i/8
        s.sweep([(r*sin(a),r*cos(a),z,w,w,c) for r,z,w,c in [(.192,.635,.083,'752556'),(.267,.724,.102,'AE4781'),(.367,.931,.004,'FFAD9E')]],'ED5A7E',7,(cos(a),-sin(a),0))
    s.body([(.715,.14,.14,0,0),(.82,.139,.139,0,0,'F96977'),(1.038,.009,.009,0,0,'FFCE77')],'A53060',9)
def twins(s):
    basal(s,'315851','A0C548')
    for k in (-1,1):
        s.skin('Stalk')
        z=1.029+.092*k
        s.sweep([(0,0,.068,.112,.105),(.093*k,0,.388,.082,.08),(.248*k,0,.58,.067,.067),(.328*k,0,z-.17,.078,.076)],'58973B',9)
        s.leaf([(.127*k,0,.419,.03,.021),(.39*k,0,.564,.153,.083),(.548*k,0,.556,.128,.047),(.696*k,0,.417,.007,.004)],(0,1,0),'367544','99DA47')
        s.skin('Crown' if k<0 else 'Tip')
        x=k*.332
        s.orb((x,0,z),(.323,.313,.317),'8658C0' if k<0 else 'D85387',14,8)
        oval(s,x,0,z-.265,.187,.178,.026,copper)
        face(s,x,-.272,z,.785,'267B8F',.83 if k<0 else .03,.015)
        tube(s,[(x,0,z+.254),(x,.028,z+.376),(.235*k,.057,z+.489)],.036,'4F7627')
        s.leaf([(x,0,z+.35,.02,.016),(.49*k,0,z+.479,.092,.057),(.619*k,0,z+.456,.066,.029),(.719*k,0,z+.359,.004,.004)],(0,.63,.77),'318567','D6E64C')

plants=dict(Halo=(halo,.826,1.643),Bastion=(guard,.131,.825),Chime=(bell,.639,1.34),
            Ember=(ember,.45,1.115),Thorn=(thorn,.166,.642),Duet=(twins,.712,.914))
def plant(s,name):
    draw,base,tip=plants[name]
    s.joint("Root",(0,0,0),(0,0,.075))
    s.joint("Stalk",(0,0,.071),(0,0,base),"Root")
    s.joint("Crown",(-.325 if name=='Duet' else 0,0,base),(0,0,tip),"Stalk")
    s.joint("Tip",(.325 if name=='Duet' else 0,0,tip),(0,0,tip+.22),"Stalk" if name=='Duet' else "Crown")
    draw(s)
def motion(name,pose,clip,t,w,smooth):
    sway=1 if name not in ('Bastion','Thorn') else .31
    if clip=='Idle':
        pose('Stalk',1.8*sin(w),sway*4*sin(w),shift=(0,0,.019*sin(w)))
        pose('Crown',-3*sin(w),-2*sin(w),5*sin(w))
        pose('Tip',7*sin(w+.7),5*sin(2*w),-5*sin(w))
    elif clip=='Attack':
        load=sin(pi*smooth(0,.48,t));snap=sin(pi*smooth(.2,1,t))
        if name=='Halo':
            pose('Stalk',shift=(0,0,.11*snap-.046*load))
            pose('Crown',-11*snap,scale=(1+.115*snap,)*3)
            pose('Tip',-29*snap,14*load)
        elif name in ('Bastion','Thorn'):
            pose('Crown',11*load-9*snap,scale=(1+.045*load,1+.06*snap,1-.207*load))
            pose('Tip',15*load,0,22*snap,scale=(1+.19*snap,)*3)
        else:
            pose('Stalk',-16*load+9*snap,shift=(0,0,-.061*load))
            pose('Crown',16*load-14*snap,0,6*snap)
            pose('Tip',25*snap-12*load,-7*snap)
    else:
        wilt=smooth(.08,.77,t)
        pose('Stalk',21*wilt,48*wilt,shift=(0,0,-.114*wilt*sway))
        pose('Crown',17*wilt,-22*wilt)
        pose('Root',scale=(1-.96*smooth(.5,1,t),)*3)

# Reuse the approved skeleton and simplify small forms to reserve space for equipment.
class Tailor(Sculpt):
    tailoring=True
    split=0
    kind=''
    def loft(self,loops,pigment,label='form'):
        if self.tailoring:
            if label=='leaves' and self.bone=='Head': return
            if label=='orb' and self.bone=='Head' and min(p[2] for loop in loops for p in loop)>1.99: return
            if self.kind=='Apiarist' and str(self.bone).startswith('Wrist'): return
            if self.kind=='Courier' and str(self.bone).startswith('Shoe') and label=='orb': return
            old=len(loops[0]); n=max(4,round(old*.735))
            m=len(loops)
            ix=[round(i*old/n)%old for i in range(n)]
            iz=list(range(m))
            if m>=5 and label in ('orb','body'): iz.pop(m//2-1)
            if label=='orb' and m==2:return
            loops=[[loops[j][i] for i in ix] for j in iz]
            def palette(i,j):
                c=pigment(ix[i],iz[j]) if callable(pigment) else pigment
                return colors[self.kind].get(c,c)
            super().loft(loops,palette,label)
        else: super().loft(loops,pigment,label)
colors={'Rivets':{},'Courier':{'693E65':'294C74','D6983F':'67B9DF','A55E77':'4081A5','885577':'336593'},
        'Apiarist':{'693E65':'9D5726','D6983F':'FFEBA9','A55E77':'EEA836','885577':'BB7438'},
        'Potter':{'693E65':'315E54','D6983F':'BC5339','A55E77':'608E6F','885577':'346961'}}
gold='EFAF29';iron='325663';rim='65868C';rust='BC572C';clay='D47747'
def rivets(s):
    s.skin('Head')
    s.body([(1.93,.386,.333,-.217,0,ink),(1.964,.39,.348,-.215,0,gold),(2.014,.365,.333,-.207,0,gold),
        (2.062,.353,.305,-.192,0),(2.158,.249,.227,-.196,0),(2.225,.083,.086,-.213,0)],iron,14)
    tube(s,[(0,y,z) for y,z in [(-.548,1.98),(-.49,2.095),(-.369,2.197),(-.201,2.236),(-.059,2.186),(.087,2.068),(.135,1.993)]],.031,gold,6,(1,0,0))
    s.orb((-.17,-.534,2.01),(.052,.031,.052),copper,7,4)
    s.leaf([(-.17,-.528,2.04,.01,.01),(-.241,-.49,2.132,.059,.03),(-.317,-.452,2.16,.007,.004)],(.64,0,-.77),'679635','C5DF58',6)
    s.skin('Back')
    # A bucket-shaped cuirass, with the warning stripe slanted across the entire plate.
    loops=[]
    for z,rx,ry,y,skew in [(.782,.228,.201,.066,0),(.828,.279,.258,.047,0),(.932,.296,.278,.008,.066),
        (.941,.296,.28,.006,.066),(1.022,.31,.294,-.015,.066),(1.03,.311,.297,-.016,.066),
        (1.198,.348,.331,-.056,0),(1.231,.333,.319,-.061,0)]:
        loops.append([(rx*sin(i*tau/12),y-ry*cos(i*tau/12),z+skew*sin(i*tau/12)) for i in range(12)])
    s.loft(loops,lambda i,j:[rust,iron,iron,gold,gold,iron,iron,rim][j])
    for k in (-1,1):
        tube(s,[(k*.172,y,z) for y,z in [(-.346,1.168),(-.354,1.276),(-.27,1.368),(-.134,1.38),(.061,1.27)]],.035,copper,6,(1,0,0))
        s.orb((k*.157,-.195,.87),(.034,.032,.035),peach,6,3)
        s.skin('Arm_L' if k==1 else 'Arm_R')
        for h in (0,.107):
            s.body([(1.166+h,.182,.198,-.094,k*(.354-h*.3),rust),(1.199+h,.18,.196,-.094,k*(.354-h*.3)),
                (1.32+h,.128,.154,-.091,k*(.292-h*.3)),(1.34+h,.06,.073,-.077,k*.269,rim)],iron,8)
        s.orb((k*.323,-.262,1.348),(.038,.025,.038),copper,6,4)
        s.skin('Back')

def courier(s):
    s.skin('Head')
    s.body([(1.969,.363,.338,-.21,0,'772D44'),(2.033,.371,.342,-.21,0,'FFE39C'),(2.073,.367,.331,-.219,0),
            (2.18,.326,.305,-.165,0),(2.225,.188,.19,-.133,0)],'C33839',12)
    s.orb((0,-.489,1.976),(.343,.234,.041),'E3473A',12,4,(-6,0,0))
    s.orb((0,-.553,2.101),(.085,.028,.08),gold,9,4)
    s.orb((0,-.578,2.101),(.044,.014,.042),ivory,7,3)
    s.skin("Back")
    oval(s,0,-.131,1.39,.197,.193,.055,'BC2336')
    for k in (-1,1):
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.079,-.065,1.386,.052,.03),(.262,.136,1.376,.104,.041),(.362,.385,1.41,.071,.036),(.512,.643,1.344,.037,.014)]],(0,0,1),'D13931','FF783E')
    tube(s,[(-.178,-.114,1.385),(-.125,-.262,1.234),(.076,-.294,1.093),(.247,-.19,.942),(.283,.01,.876)],.05,'7F4536',7,(0,0,1))
    s.skin("Pelvis")
    s.orb((.291,.159,.798),(.137,.224,.205),'8F482F',10,5,(0,0,11),.41)
    s.orb((.308,.155,.884),(.138,.233,.126),'BB7241',10,5,(0,0,11),.41)
    s.orb((.421,.169,.914),(.04,.139,.081),ivory,8,4,(0,0,11),.35)
    tube(s,[(.475,.045,.969),(.456,.169,.874),(.434,.288,.972)],.011,'D67036',5,(1,0,0))
    for k in (-1,1):
        s.skin('Shoe_L' if k==1 else 'Shoe_R')
        s.orb((k*.159,-.037,.101),(.165,.24,.086),'D54238',10,4,(0,0,0),.68)
        oval(s,k*.157,-.029,.056,.17,.242,.017,ivory,9)
def apiarist(s):
    s.skin('Head')
    s.body([(1.982,.307,.302,-.21,0),(2.107,.354,.316,-.19,0,'975124'),(2.236,.274,.25,-.17,0),
            (2.275,.076,.081,-.17,0)],'F1B348',12)
    oval(s,0,-.21,2.019,.518,.502,.041,'F9CB68')
    oval(s,0,-.19,2.108,.364,.326,.032,'704126')
    oval(s,0,-.218,1.469,.407,.46,.025,'A35922')
    for j in range(10):
        a=tau*(j+.5)/10
        tube(s,[(sin(a)*r,-.219-cos(a)*r,z) for r,z in [(.471,2.013),(.443,1.746),(.422,1.466)]],.009,'835533',4)
    s.skin("Back")
    for j in range(4):
        r=.308-.046*j;z=1.023+j*.135
        s.orb((0,.332,z),(r,.226,.139),'E79E29' if j%2==0 else '884025',9,4)
    for k in (-1,1):
        tube(s,[(k*.145,-.245,1.113),(k*.154,-.212,1.315),(k*.168,-.087,1.391),(k*.156,.215,1.256)],.045,'D18B22',6,(1,0,0))
        s.skin('Wrist_L' if k==1 else 'Wrist_R')
        s.orb((k*.411,-.255,.653),(.099,.094,.155),'ECAB30',8,5,(-29,0,0))
        s.orb((k*.338,-.31,.655),(.05,.052,.082),'E79529',7,4,(-27,k*22,0))
        s.skin('Back')
    s.orb((0,-.275,1.157),(.14,.059,.138),'FFCB48',6,4)
    s.orb((0,-.33,1.157),(.084,.029,.085),'904521',6,3)
def potter(s):
    s.skin('Head')
    s.body([(1.949,.375,.345,-.211,0,'853D2E'),(2.033,.361,.337,-.208,0),
        (2.294,.282,.258,-.195,0),(2.38,.239,.237,-.195,0,'A9462C')],clay,12,.87)
    oval(s,0,-.212,2.008,.416,.366,.058,'EF8651',12)
    oval(s,0,-.202,2.246,.307,.289,.027,'FFD694',12)
    for j in range(5):
        a=j*tau/5
        s.leaf([(r*sin(a),-.2+r*cos(a),z,w,h) for r,z,w,h in [(0,2.339,.02,.018),(.185,2.527,.129,.058),(.319,2.541,.099,.037),(.424,2.478,.006,.004)]],(cos(a),-sin(a),0),'256552','97DC4B',6)
    s.skin('Back')
    s.body([(.779,.255,.241,.077,0),(.872,.31,.289,.02,0),(1.153,.366,.337,-.051,0)],'9E4836',12)
    oval(s,0,-.045,1.165,.401,.367,.057,clay)
    oval(s,0,.025,.895,.336,.315,.029,'F9BB61')
    for k in (-1,1):
        s.skin('Arm_L' if k==1 else 'Arm_R')
        for j in range(2):
            z=1.083+j*.144;x=k*(.371-.045*j)
            s.body([(z,.192,.204,-.081,x,'F9B380'),(z+.046,.194,.211,-.081,x),(z+.212,.129,.133,-.088,x-k*.067)],clay,9)
        s.skin('Elbow_L' if k==1 else 'Elbow_R')
        oval(s,k*.386,-.144,.859,.125,.129,.071,'D99052',8)

def enemy(s,kind):
    s.kind=kind
    gardener(s)
    s.tailoring=False
    s.split=len(s.v)
    {'Rivets':rivets,'Courier':courier,'Apiarist':apiarist,'Potter':potter}[kind](s)
    if kind in ('Rivets','Potter'): Tailor.split=s.split

def separate(obj):
    # Keep both renderers bound to the same skeleton so the armour can break mid-step.
    bm=bmesh.new();bm.from_mesh(obj.data)
    layers=obj.copy();layers.data=obj.data.copy()
    bpy.context.scene.collection.objects.link(layers)
    layers.name="Plates"
    for mesh,gear in [(layers.data,True),(obj.data,False)]:
        bm.clear();bm.from_mesh(mesh)
        bm.verts.index_update()
        bmesh.ops.delete(bm,geom=[v for v in bm.verts if (v.index<Tailor.split)==gear],context='VERTS')
        bm.to_mesh(mesh);mesh.update()
    bm.free()

if __name__=='__main__':
    chosen=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for name in chosen or [*plants,*colors]:
        if name in plants:deliver(name,lambda s:plant(s,name),plant_motion=motion)
        else:deliver(name,lambda s:enemy(s,name),Tailor,finish=separate if name in ('Rivets','Potter') else None)
