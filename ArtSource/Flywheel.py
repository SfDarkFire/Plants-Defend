"""Flywheel, the night roof boss. Author from project root with Blender 5.3 -b --factory-startup."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from Foundry import *
from FlywheelMotion import pose,CLIPS,arch

teal='176574'
light='328390'
sea='0F4658'
ink='102032'
iron='393644'
tire='232131'
coal='191623'
steel='AEADB0'
nickel='E0C8A6'
seal='612B1B'
gold='E99631'
honey='FFBE58'
bronze='A3501D'
bone='FFE3B5'
red='EF5222'
orange='FC7032'
amber='FF8B0C'
front=rot(90)
sides=[(-1,'R'),(1,'L')]

def bolts(s,M,radius,n,r,start=0,c=honey):
    for i in range(n):
        a=tau*i/n+radians(start)
        s.bolt(M@tr((radius*cos(a),radius*sin(a),0))@rot(0,0,i*360/n),r,c,6)

def chest(s):
    s.use('Root')
    # Ground datum below the eaves. Load bearing piston and slewing race.
    s.lathe(Matrix.Identity(4),[(0,2.38),(1.2,2.38), (1.38,1.8),(7.7,1.78),
         (7.84,2.73),(8,2.89),(8.44,2.96)],ink,48)
    for i in range(6):
        s.drum(tr((0,0,6.1+i*.36)),.23,1.93,iron,44,.04,metal)
    s.use('Body')
    s.lathe(Matrix.Identity(4),[(-5.04,2.29),(-4.99,2.93,bronze),(-4.93,3.04,gold),
        (-4.78,3.07),(-4.66,3.09),(-4.55,3.25,light),(-3.77,3.28),(-3.52,3.1)],sea,56)
    s.ring(tr((0,0,-4.65)),.095,2.89,3.25,ink,56)
    for i in range(18):
        M=rot(0,0,i*20)
        s.box(M@tr((0,-3.22,-4.14))@front,(1.02,.85,.138),teal,.15,.045)
        s.bolt(M@tr((0,-3.3,-4.31))@front,.084)
    # Continuous convex breastplate with a recessed circular engine well.
    p=[(-3.07,.15,sea),(-3.04,2.04,sea),(-2.51,3.18,teal),(-1.7,4.02,teal),
       (-.83,4.46,teal),(.00,4.59,light),(.83,4.54,teal),(1.6,4.34,teal),(2.14,4.06,teal),
       (2.53,3.72,teal),(2.68,3.44,light),(2.71,3.33,teal),(2.68,3.22,sea),
       (2.61,3.17,ink),(1.78,3.17,ink),(1.72,2.95,iron),(1.71,.19,ink)]
    def shape(u,v,a):
        return signed(u,a),signed(v,a)
    def signed(v,a):return copysign(abs(v)**a,v)
    rings=[]
    for i,(z,r,c) in enumerate(p):
        a=.775 if i<9 else (.863 if i==9 else (.947 if i==10 else 1))
        rings.append([(r*u*1.04,r*v*(.945 if i<11 else 1),z) for u,v in
            [shape(x,y,a) for x,y in circle(80)]])
    s.grid(rings,lambda i,j:p[j][2],local=front)
    # Project trim onto the actual cast shell, including its non-circular sections.
    hull=BVHTree.FromPolygons([front@V(p) for row in rings for p in row],
        [(i+80*j,(i+1)%80+80*j,(i+1)%80+80*(j+1),i+80*(j+1))
             for i in range(80) for j in range(len(rings)-1)])
    def seat(x,z,h=0):
        pos,normal,_,_=hull.ray_cast(V((x,-6,z)),Y)
        if pos is None:raise ValueError((x,z))
        if normal.y>0:normal=-normal
        return pos+h*normal,normal
    s.ring(tr((0,-2.62,0))@front,.19,3.045,3.27,'572E1C',80,.054)
    s.ring(tr((0,-2.79,0))@front,.05,3.123,3.247,light,80,.021)
    for k,b in sides:
        # Vent slots and drawn brass cheeks follow the surface into the shoulder.
        for j in range(3):
            def line(d):
                out=[]
                for l in range(19):
                    u=l/9-1
                    x=2.49+.098*j+u*(.467+.059*j)
                    z=3.102-.292*j-.16*u-.014*u*u
                    out.append(seat(x*k,z,d)[0])
                return out
            s.tube(line(.016),.132,'3D8D91',12)
            s.tube(line(.069),.102,coal,12,rubber)
        cheeks=[]
        for i in range(21):
            t=i/20
            z=2.409-3.98*t
            x=3.53+.631*sin(t*pi*.885)
            cheeks.append(seat(k*x,z,-.022)[0])
        s.tube(cheeks,.248,bone,16)
        for i in [3,11,18]:
            s.bolt(tr(cheeks[i])@axis((k*.652,-1,.29-.04*i))@tr((0,0,.222)),.122,bronze)
        for x,z in [(3.49,1.32),(3.68,-1.27),(3.25,-2.27)]:
            pos,n=seat(k*x,z)
            s.bolt(tr(pos)@axis(n),.191)
        # Trunnions, stationary gasket and shoulder bearing.
        M=tr((k*3.48,0,1.14))@rot(0,90*k)
        s.lathe(M,[(-.21,2.18),(-.08,2.34,bone),(.17,2.41,bone),(.29,2.35,bone),
            (.33,2.18,bronze),(.34,2.06,ink),(.44,1.91)],sea,48)
        bolts(s,M@tr((0,0,.28)),2.24,14,.113)
        s.ball((k*4.48,0,1.28),1.87,tire,36,23,rubber)
        for j in range(5):
            s.ring(M@tr((0,0,.33+j*.28)),.15,.85,1.95-.079*j,iron,44,.042)
        # Layered gaiters and a brass inspection plug emerge when the guard tears off.
        for j in range(6):
            offset=.527+j*.351
            r=1.99-.896*(offset/2.39)**1.92
            s.lathe(M@tr((0,0,offset)),[(-.173,r-.23),(-.11,r-.044),(-.055,r),
                (.036,r,'59484A'),(.082,r-.039),(.152,r-.232)],'332E39',48,rubber)
        m=tr((4.702*k,-1.69,1.984))@rot(72,0,k*17)
        s.drum(m,.149,.567,tire,36,.068,rubber)
        s.ring(m@tr((0,0,.122)),.115,.312,.468,bronze,36,.038)
        s.drum(m@tr((0,0,.143)),.11,.314,iron,32,.022,metal)
        s.bolt(m@tr((0,0,.241)),.234)
        # Stranded pneumatic hoses feed the shoulder pivot below the cover.
        for h in range(2):
            pts=[]
            for j in range(24):
                t=j/23
                pts.append((k*(4.091+1.013*t+.213*h),-.81+.217*h+.46*t,
                       2.946+.523*sin(pi*t)-.213*t-.125*h))
            s.tube(pts,.104,[seal,iron][h],12)
            for i in [2,17]:
                s.drum(along(pts[i],pts[i+1]),.127,.137,gold,16,.014,metal)
    # Collar slants down into the shell, with an independent neck.
    s.lathe(Matrix.Identity(4),[(3.75,2.11,teal),(4.13,1.9,light),(4.18,1.77,ink),
        (4.17,1.77),(4.49,1.72,gold),(4.71,1.52,honey),(4.76,1.27,bronze),
        (4.75,1.18,ink),(5.23,1.16),(5.58,1.066,iron)],iron,56)
    for i in range(12):
        M=rot(0,0,30*i)@tr((0,-1.704,4.536))@rot(78)
        s.bolt(M,.121)
    s.drum(tr((0,0,4.85)),.147,1.235,'675558',32,.012,metal)

def engine(s):
    # The armoured bezel and spinning wheel detach together. Coils remain.
    s.use('Body')
    M=tr((0,-1.77,0))@front
    s.drum(M,.29,3.14,coal,64,.079)
    for r,z,c in [(2.94,.305,bronze),(2.49,.43,gold),(2.03,.47,seal),(1.43,.57,honey)]:
        s.ring(M@tr((0,0,z)),.16,r-.093,r,c,72,.032)
    for i in range(32):
        F=M@rot(0,0,360*i/32)
        s.box(F@tr((0,2.37,.52)),(.41,1.13,.37),'814017',.085,.045,metal)
        for j in (-1,0,1):
            s.box(F@tr((j*.126,2.31,.707)),(.076,.847,.105),'FF770C',.034,.024,polish,reactor)
        if i%4==0:
            s.box(F@tr((0,2.66,.794)),(.29,.64,.192),iron,.11,.056)
            s.bolt(F@tr((0,2.76,.89)),.102)
    s.drum(M@tr((0,0,.41)),.35,1.925,'FF8A00',64,.074,metal,reactor)
    s.ring(M@tr((0,0,.754)),.094,1.48,1.846,'FF6506',64,.018,metal,reactor)
    s.ring(M@tr((0,0,.81)),.13,1.294,1.415,honey,64,.029)
    s.ball(M@tr((0,0,.856)),(1.261,1.261,.273),'FFB516',48,14,polish,reactor)
    s.ring(M@tr((0,0,1.065)),.077,.706,.778,'FFF494',52,.021,polish,reactor)
    s.ball(M@tr((0,0,1.11)),(.624,.624,.146),'FFF290',40,14,polish,reactor)
    s.use('Faceplate')
    s.ring(front,.312,2.734,3.154,gold,80,.076)
    s.ring(front@tr((0,0,.3)),.064,3.006,3.102,honey,80,.019)
    s.ring(front@tr((0,0,.16)),.159,2.67,2.784,bronze,80,.023)
    bolts(s,front@tr((0,0,.323)),2.93,12,.135,0,honey)
    # Bright annular furnace behind the six radiused spokes.
    s.ring(front@tr((0,0,-.055)),.098,1.15,2.626,'592510',80,.032)
    for j in range(7):
        r=1.475+j*.114
        s.ring(front@tr((0,0,.03)),.03,r,r+.118,['832403','DA4403','FF9409','FFBF17','FF9700','D64B01','923407'][j],64,.009,metal,reactor)
    s.use('Rotor')
    s.ring(front@tr((0,0,.028)),.26,2.509,2.641,'C67628',72,.033)
    for i in range(6):
        L=front@rot(0,0,i*60)
        # Flared roots, chamfered sides.
        s.grid([[(w*x,r,d+z) for x,z in [(-.8,-.157),(.8,-.157),(1,-.117),(1,.089),
            (.87,.144),(-.87,.144),(-1,.089),(-1,-.117)]] for r,w,d in
            [(.62,.589,.315),(1.02,.37,.31),(1.34,.318,.272),(2.16,.313,.193),
             (2.41,.4,.173),(2.577,.555,.166)]],
            lambda i,j:[bronze,bronze,bronze,honey,gold,gold,honey,bronze][i],metal,local=L)
    s.lathe(front,[(.033,.904),(.404,.986),(.476,.924,honey),(.514,.859),
       (.532,.72,bronze),(.545,.669,iron),(.585,.634,seal),(.636,.587,honey),
       (.676,.517,gold)],gold,56,metal)
    s.bolt(front@tr((0,0,.655)),.449,'EE9B32',8)
    bolts(s,front@tr((0,0,.513)),.805,6,.062,30)
    # Normally hidden, jagged break edge and braided wires show when the cover falls.
    s.use('Rupture')
    for i in range(12):
        A=front@rot(0,0,i*30+6)
        d=2.48 if i%3==0 else 2.76
        s.grid([[(x,y,h) for x,y in [(-.61,3.15),(-.44,2.92),(-.36,d),(.046,d+.215),
           (.18,d-.068),(.505,2.91),(.67,3.15),(.41,3.31),(-.38,3.32)]] for h in [-.056,.126]],
           lambda a,j:steel if not j else teal,local=A)
        if i%3==0:
            pts=[A@V((x,y,z)) for x,y,z in [(-.16,3.14,.0),(-.42,2.67,.33),(-.1,2.13,.522),
                  (.46,1.929,.46),(.76,2.04,.18)]]
            s.tube(pts,.095,'B93B19',10)

    # Small rotating governor remains visible under the broken face.
    s.use('Governor')
    s.ring(front@tr((0,0,.013)),.118,.809,1.022,'9F3916',56,.028)
    s.ring(front@tr((0,0,.102)),.064,.87,.954,'FF9409',56,.017,metal,reactor)
    for i in range(8):
        A=front@rot(0,0,45*i)
        s.box(A@tr((0,1.132,.084))@rot(0,0,25),(.142,.556,.172),bronze,.05,.028,metal)
        s.bolt(A@tr((0,1.098,.161)),.072,nickel,6)
    s.use('Rupture')
    # Heat exchanger with paired wrapped leads. The free ends kick on rupture.
    for i in range(16):
        F=front@rot(0,0,22.5*i)
        s.box(F@tr((0,1.627,-.116)),(.218,.468,.303),bronze,.066,.059,metal)
        s.bolt(F@tr((0,1.719,.029)),.082,nickel,6)
        for j in range(4):
            t=tau*(4*i+j+.5)/64
            M=front@rot(0,0,degrees(t))@tr((0,2.473,-.195))
            s.box(M,(.121,.58,.118),'9A4315',.037,.028,metal)
    for k,b in sides:
        s.use('Lead'+b)
        path=[(2.475,-.091,1.996),(2.47,-.219,1.804),(2.25,-.417,1.464),
              (2.18,-.483,1.123),(2.29,-.541,.87),(2.655,-.485,.788),(2.853,-.325,.662)]
        pts=[]
        for i in range(len(path)-1):
            a,c=V(path[i]),V(path[i+1])
            v=(c-V(path[max(0,i-1)]))*.5
            w=(V(path[min(len(path)-1,i+2)])-a)*.5
            for j in range(9):
                t=j/9
                p=a.lerp(c,t*t*(3-2*t))+t*(1-t)*((1-t)*v-t*w)
                pts.append(V((k*p.x,p.y,p.z)))
        s.tube(pts,.107,'A83117' if k<0 else '303445',12)
        for i in [1,5,39,43,48]:
            s.drum(along(pts[i],pts[i+1]),.068,.137,bronze if i==43 else honey,18,.006,metal)
        for j in range(5):
            a=j*tau/5
            s.tube([pts[-1],pts[-1]+V((k*.066,-.016,.063*cos(a))),
                     pts[-1]+V((k*(.187+.037*j),.137*sin(a),.143*cos(a)-.132))],
                     .022,'FDA73C',6,metal,reactor)

def cab(s):
    s.use('Head')
    # Cast shell, visor mount and recessed binocular panel.
    s.box(tr((0,.074,.189))@front,(3.47,3.193,2.797),teal,.462,.232,sub=8)
    s.box(tr((0,.275,.212))@front,(3.523,3.12,.117),bronze,.435,.047,metal,sub=6)
    s.box(tr((0,-.116,1.533)),(3.256,2.184,.553),light,.506,.19,sub=7)
    s.drum(tr((0,.041,1.778)),.116,.645,seal,36)
    s.drum(tr((0,.041,1.854)),.1,.612,honey,40,.039,metal)
    s.drum(tr((0,.041,1.928)),.074,.527,gold,40,.023,metal)
    for k,b in sides:
        m=tr((k*1.704,-.236,-.157))@rot(0,k*90)
        s.drum(m,.185,.723,iron,40,.062)
        s.drum(m@tr((0,0,.116)),.172,.683,bronze,40,.061,metal)
        s.ring(m@tr((0,0,.26)),.13,.492,.611,honey,40,.036)
        s.drum(m@tr((0,0,.28)),.172,.439,gold,32,.058,metal)
        s.bolt(m@tr((0,0,.425)),.232)
        s.tube([(k*1.728,-.113,.33),(k*1.756,.28,.761),(k*1.738,1.174,.821),
                (k*1.55,1.319,.82)],.046,'E1A44E',8,metal)
        for j in range(3):
            s.box(tr((k*1.727,.761,-.266-j*.196))@rot(0,90*k),(1.016,.115,.092),sea,.052,.021)
    s.box(tr((0,-1.354,.334))@front,(3.256,1.769,.426),sea,.382,.11,sub=8)
    s.box(tr((0,-1.568,.335))@front,(3.155,1.653,.189),'101C29',.363,.062,rubber,sub=8)
    for x,z,r in [(-.584,.475,.568),(.958,.274,.296)]:
        M=tr((x,-1.62,z))@front
        s.drum(M,.157,r*1.279,coal,40,.069)
        s.ring(M@tr((0,0,.083)),.241,.955*r,1.17*r,'B3601D',48,.052)
        s.ring(M@tr((0,0,.269)),.096,.918*r,1.024*r,honey,48,.029)
        s.lathe(M,[(.18,r),(.331,r*.946,'CB5107'),(.379,r*.875,'FF9308'),(.44,r*.643,'FFBC20'),
            (.466,r*.412,'FFD95A'),(.47,r*.169,'FFF496')],amber,48,polish,lamp)
        # Refractor grid follows the curvature of each lamp.
        for j in (-1,0,1):
            for h in [0,90]:
                F=M@rot(0,0,h)
                pts=[]
                for l in range(-6,7):
                    xx=.489*j; yy=l*.15*sqrt(1-xx*xx)
                    pts.append(F@V((xx*r,yy*r,.479-.144*(xx*xx+yy*yy)**1.89)))
                s.tube(pts,.008 if r>.5 else .005,'AC5B22',6,metal)
        s.ring(M@tr((0,0,.46)),.013,.351*r,.389*r,'FFCF52',40,.003,polish,lamp)
    s.use('Visor')
    # A sweeping overhanging truck visor. Underside is burnt umber.
    rings=[]
    for i in range(33):
        x=i/16-1
        z=1.05-.523*x*x-.089*x
        rings.append([(x*w,y+.48*x*x,z+h) for w,y,h in [
            (1.718,-1.08,.634),(1.916,-1.773,.54),(2.074,-2.448,.237),
            (2.185,-2.89,.014),(2.185,-2.931,-.079),(2.154,-2.872,-.148),
            (2.046,-2.446,.042),(1.875,-1.775,.31),(1.663,-1.08,.412)]])
    s.grid(rings,lambda i,j:[bone,'FFF2C8',bone,'FFD294',nickel,'BC7432','965222','7D4223',bronze][i])
    for k,b in sides:
        s.bolt(tr((k*1.668,-2.073,1.035-k*.071))@rot(30),.079)
    s.use('Jaw')
    s.box(front,(3.081,1.157,.634),nickel,.319,.105,metal,sub=7)
    s.box(tr((0,-.309,.014))@front,(2.826,.881,.168),coal,.24,.051,rubber,sub=7)
    for i in (-1,0,1):
        rings=[]
        for j in range(23):
            x=j/11-1
            r=.089-.034*x**8
            rings.append([(x*(1.383-abs(i)*.041),-.398+.082*x*x+.142*u,i*.251+.174*(1-x*x)-.084+r*v)
                          for u,v in circle(12)])
        s.grid(rings,'D1B89C',metal)
    for x in (-1.382,1.382):
        s.bolt(tr((x,-.289,-.334))@front,.063,bronze)
    s.use('Head')
    s.drum(tr((1.222,.215,1.629)),.309,.179,'B66529',20)
    s.drum(tr((1.222,.215,1.894)),.119,.135,honey,20)
    s.use('Aerial')
    s.tube([(0,0,0),(0,0,.452),(.045,0,.621),(.542,0,1.083)],.064,'68402B',12,metal)
    s.ball((.542,0,1.083),.227,'FF3216',22,14,polish,beacon)
    s.ball((.5,-.203,1.158),.047,'FFECC8',10,7,polish,beacon)

def stacks(s):
    s.use('Body')
    # Unequal-height open exhausts with rolled bronze ends.
    for i,(x,h) in enumerate([(-2.66,8.29),(-3.746,6.86)]):
        y=1.216+i*.316
        s.drum(tr((x,y,1.773)),h-2.388,.443,'42383A',36,.053,metal)
        for z,r,c in [(2.803,.635,bronze),(2.95,.602,honey),(3.55,.528,gold),
                      (h-1.159,.544,gold),(h-.851,.526,bronze)]:
            s.drum(tr((x,y,z)),.177,r,c,28,.044,metal)
        for a in range(0,360,60):
            M=tr((x,y,h-1.026))@rot(0,0,a)@tr((0,-.525,0))@front
            s.bolt(M,.071)
        pts=[(x-.809*(1-cos(a)),y+.125*(1-cos(a)),h-.877+.907*sin(a)) for a in
             [j*pi/2.21/13 for j in range(14)]]
        s.tube(pts,.422,'685957',28,metal)
        end=V(pts[-1])
        pipe=along(end,end+V((-1,.219,.189)),Y)
        s.lathe(pipe,[(-.09,.432),(-.057,.487),(.039,.556,gold),(.132,.502,bronze),
             (.391,.531,bronze),(.49,.588,gold),(.56,.612,honey),(.633,.591,gold),
             (.65,.396,seal),(.61,.373,coal),(.081,.36,ink)],gold,36,metal)
        s.drum(pipe@tr((0,0,.093)),.017,.381,coal,32,.004,rubber)

def fender(s,k,b):
    s.use('Fender'+b)
    # Double skinned swept wheel arch. Raised crown, return lip and broad cream racing stripe.
    us=[-1,-.988,-.96,-.88,-.75,-.64,-.51,-.398,-.308,-.299,-.212,-.116,
        -.018,.086,.173,.181,.26,.38,.48,.59,.72,.83,.92,.968,.992,1]
    aa=[-.481,-.46,-.419]+[-.377+j*.135 for j in range(30)]+[3.59,3.63,3.66]
    def pt(u,a,t):return arch(k,u,a,t)
    rings=[]
    for u in us:
        rr=-.056*max(0,(abs(u)-.954)/.046)
        outer=[pt(u,a,rr+(-.081 if j in (0,len(aa)-1) else 0)) for j,a in enumerate(aa)]
        inner=[pt(u,a,-.26) for a in reversed(aa)]
        rings.append(outer+inner)
    def colours(i,j):
        if i>=len(aa):return '693421' if i in (len(aa),2*len(aa)-1) else '442526'
        if abs(us[j])>.978:return orange if abs(us[j])<1 else 'BE3817'
        if -.3<=us[j]<=.174:return bone
        if i==0:return 'BF3717'
        return red
    s.grid(rings,colours)
    # Dark edge welt, raised golden front bolt and upper corner bolt.
    for u in (-.966,.966):
        s.tube([pt(u,a,.005) for a in aa[2:-2]],.025,'FF9151',7)
    s.tube([pt(u,-.457,-.037) for u in us],.052,'C04020',10)
    for u in (-.646,.755):
        a=-.139 if u<0 else .19
        F=tr(pt(u,a,-.04))@rot(89,0,k*u*24)@Matrix.Scale(1.132 if u<0 else .627,4)
        s.drum(F,.115,.389,seal,32,.034)
        if u<0:
            s.ring(F@tr((0,0,.101)),.034,.294,.427,bronze,32,.008)
            continue
        s.bolt(F@tr((0,0,.101)),.341,gold,6)
        s.drum(F@tr((0,0,.36)),.032,.201,'FFB752',20,.012,metal)
    # Separate pin, washer and shank become visible a moment before the arch flies away.
    s.use('Latch'+b)
    s.lathe(Matrix.Identity(4),[(-.769,.129),(-.703,.172),(.115,.172),
            (.12,.381,bronze),(.171,.389,honey),(.176,.322)],steel,28,metal)
    s.tube([(.17*cos(t),.17*sin(t),-.688+.0128*t) for t in (i*.314159 for i in range(158))],
        .024,bronze,6,metal)
    s.bolt(tr((0,0,.169)),.377,gold,6)
    s.drum(tr((0,0,.464)),.034,.212,'FFB752',20,.012,metal)
    s.drum(tr((0,0,.481)),.029,.11,'B46620',6,.009,metal)

def arm(s,k,b):
    s.use('Upper'+b)
    # Cream upper sleeve, recessed trim, roll-up gaiter and elbow.
    s.lathe(Matrix.Identity(4),[(0,1.17),(.97,1.34),(1.12,1.374,steel),(1.229,1.369,seal),
        (1.235,1.364,bronze),(1.306,1.389,bone),(1.53,1.383,bone),(2.536,1.287,'E7B780'),
        (2.57,1.29,bone),(2.681,1.293,bone),(2.724,1.204,bronze),(2.778,1.13,ink),
        (3.29,1.115,coal),(3.77,.89,ink)],iron,40)
    for i in range(10):
        M=rot(0,0,36*i)
        s.bolt(M@tr((0,-1.317,1.677))@front,.11,bronze)
        s.bolt(M@tr((0,-1.269,2.438))@front,.109,bronze)
        if i%2==0:
            s.tube([M@V((0,-1.373,1.368)),M@V((0,-1.281,2.609))],.018,'A5784F',7)
    for i in range(4):
        s.drum(tr((0,0,2.808+i*.285)),.224,1.187-.033*i,'4D4348',36,.087,rubber)
    s.use('Elbow'+b)
    s.ball((0,0,0),1.122,ink,30,17,metal)
    s.lathe(Matrix.Identity(4),[(.12,.849),(.49,.981),(.832,1.081),(.907,1.1,gold),
               (1.04,1.074,bronze),(1.163,.973,steel)],iron,36,metal)
    s.use('Slides'+b)
    # Three nested ram segments. The central polished shaft length is driven by the elbow solution.
    for j in range(3):
        F=tr((0,0,.025+j*.31));rr=.856-j*.139
        s.drum(F,.366,rr,['8C8782','E3C694','887873'][j],32,.025,polish)
        s.ring(F@tr((0,0,.304)),.044,rr-.122,rr+.062,bronze,32,.011)
    s.use('Cuff'+b)
    s.lathe(Matrix.Identity(4),[(-2.678,.704),(-2.587,.975,bronze),(-2.419,1.211,bone),
       (-2.28,1.286,bone),(-2.138,1.373,light),(-1.819,1.438,teal),(-.555,1.509,teal),
       (-.42,1.529,light),(-.282,1.483,sea),(-.272,1.359,ink),(-.105,1.288,iron),(.05,1.128,coal)],teal,48)
    s.ring(tr((0,0,-.578)),.069,1.377,1.534,bronze,52)
    for i in range(8):
        M=rot(0,0,i*45)
        s.bolt(M@tr((0,-1.473,-.83))@front,.111)
        if not i%2:
            s.box(M@tr((0,-1.409,-1.758))@rot(93),(.641,1.157,.128),bone,.119,.05)
            s.bolt(M@tr((0,-1.489,-1.439))@front,.093)
    # Recessed cuff band and a pair of fluted brass locks set the wrist apart from the ram.
    s.ring(tr((0,0,-1.912)),.08,1.36,1.442,bronze,44,.021)
    for k0 in (-1,1):
        m=tr((k0*1.382,0,-1.325))@rot(0,90*k0)
        s.drum(m,.146,.342,seal,26,.057,metal)
        s.ring(m@tr((0,0,.127)),.098,.213,.308,gold,26,.034)
        s.bolt(m@tr((0,0,.171)),.151,nickel,6)
    s.use('Palm'+b)
    s.ball((0,0,-.088),(1.067,1.019,.662),iron,26,15,metal)
    s.lathe(Matrix.Identity(4),[(-.186,.938),(.072,1.07,sea),(.332,1.154,teal),
          (.6,1.095,light),(.682,1.071,gold),(.716,.944,bronze),(.707,.873,coal)],teal,36)
    for i in range(8):
        M=rot(0,0,i*45)
        s.bolt(M@tr((0,-1.122,.432))@front,.086)
    s.drum(tr((0,0,.643)),.129,.774,iron,40,.023,metal)
    s.ring(tr((0,0,.744)),.066,.455,.66,bronze,36,.024)
    s.drum(tr((0,0,.781)),.064,.469,coal,32,.018,rubber)
    for i in range(-2,3):
        s.box(tr((0,.143*i,.842)),(.725-.045*i*i,.086,.055),iron,.039,.019,rubber)
    for i in range(3):
        for j,length in enumerate((.9,.796,.589)):
            s.use('Digit'+b+str(i)+str(j))
            s.drum(tr((0,-.311,0))@rot(-90),.622,.308,'402E2B',20,.042,metal)
            for sign in (-1,1):
                M=tr((0,sign*.282,0))@rot(-90*sign)
                s.drum(M,.076,.248,bronze,16,.035,metal)
                s.drum(M@tr((0,0,.067)),.042,.157,honey,16,.018,polish)
            if j<2:
                s.box(tr((0,0,.494*length)),(.667,.662,length*.963),gold,.123,.093,metal)
                s.box(tr((0,0,.512*length)),(.679,.523,length*.694),'F7A239',.126,.03,metal)
                s.bolt(tr((0,0,.53*length))@rot(0,90),.069)
            else:
                s.box(tr((0,0,.191)),(.594,.649,.555),honey,.166,.057,metal)
                s.box(tr((0,0,.401)),(.561,.623,.544),'312B35',.189,.109,rubber,sub=6)
                for q in range(-2,3):
                    s.box(tr((q*.078,0,.664)),(.039,.381,.021),'564851',.018,.008,rubber,sub=2)


def cargo(s):
    # Integrated throwing prop. Origin is the centre of mass, axle height is -.65.
    s.use('Cargo')
    yellow='FFAA14';lemon='FFCE41';blue='1A3D56'
    s.box(tr((0,0,-.676)),(3.43,5.988,.639),tire,.571,.176,rubber)
    s.box(tr((0,0,-.018)),(4.028,6.212,1.752),yellow,.776,.396,sub=9)
    s.box(tr((0,-1.882,.609)),(2.691,2.4,.829),lemon,.536,.338,sub=7)
    s.box(tr((0,.408,1.175)),(3.494,3.514,1.966),bone,.618,.453,sub=9)
    # Bowed glass and narrow frames.
    for k in (-1,1):
        m=tr((0,1.733*k+.408,1.403))@rot(-k*73)
        s.box(m,(2.928,1.12,.154),nickel,.279,.057,metal)
        s.box(m@tr((0,0,.068)),(2.782,1.017,.157),blue,.23,.053,polish,glass)
        for j in (-1,1):
            m=tr((1.723*k,.408+j*.719,1.374))@rot(0,k*81)
            s.box(m,(1.104,1.313,.126),steel,.225,.053,metal)
            s.box(m@tr((0,0,.068)),(1.029,1.214,.132),blue,.21,.046,polish,glass)
        s.tube([(k*1.637,-.89,1.042),(k*2.087,-1.169,1.193)],.061,steel)
        s.ball((k*2.064,-1.191,1.199),(.232,.173,.153),nickel,16,8,metal)
        s.box(tr((2.005*k,.378,.405)),(.154,.518,.128),steel,.065,.037,metal)
        for j in (-1,1):
            s.use('Tyre'+('R' if k<0 else 'L')+('F' if j<0 else 'B'))
            M=rot(0,k*90)
            s.lathe(M,[(-.33,.593),(-.28,.738),(-.142,.816),(.213,.816),(.314,.732),
                      (.329,.601),(.31,.44)],tire,36,rubber)
            s.ring(M@tr((0,0,.283)),.061,.521,.627,nickel,36)
            s.drum(M@tr((0,0,.298)),.079,.485,steel,28,.038,metal)
            s.ball(M@tr((0,0,.385)),(.272,.272,.098),nickel,20,10,polish)
            bolts(s,M@tr((0,0,.378)),.356,6,.06)
            for i in range(24):
                tread=M@rot(0,0,i*15)@tr((0,.802,0))@rot(90,17)
                s.box(tread,(.083,.315,.056),'312E38',.039,.014,rubber,sub=2)
            s.use('Cargo')
            M=tr((k*1.751,j*1.952,-.637))@rot(0,k*90)
            pts=[M@V((-k*.988*sin(a),.988*cos(a),.015)) for a in [-.11+q*.17 for q in range(21)]]
            s.tube(pts,.274,yellow,14)
            s.tube([p+k*.262*X for p in pts],.04,lemon,7)
        M=tr((k*1.308,-3.004,.532))@front
        s.drum(M,.141,.434,bronze,28)
        s.ring(M@tr((0,0,.136)),.106,.329,.423,steel,36)
        s.ball(M@tr((0,0,.22)),(.329,.329,.131),'FFE59B',20,10,polish,lamp)
        s.ball((k*1.31,-3.087,-.136),(.153,.12,.143),orange,14,9,polish,beacon)
        s.ball((k*1.451,2.981,.23),(.288,.177,.16),red,16,9,polish,beacon)
        s.box(tr((0,k*3.114,-.59)),(3.824,.438,.374),steel,.182,.103,metal)
        s.box(tr((.94*k,-3.21,-.57)),(.237,.426,.698),nickel,.11,.08,metal)
    s.box(tr((0,-3.159,-.198))@front,(1.858,1.07,.23),nickel,.402,.101,metal)
    s.box(tr((0,-3.265,-.156))@front,(1.735,.889,.176),ink,.387,.072)
    for i in range(4):
        s.box(tr((0,-3.366,.102-.16*i)),(1.58,.116,.061),steel,.05,.024,polish)
    s.box(tr((0,-3.399,-.613))@front,(1.11,.445,.13),bone,.067,.041)
    for x in (-.43,.43):
        s.bolt(tr((x,-3.469,-.613))@front,.06,steel,6)
    # A stamped six-tooth mark on the bumper echoes the boss wheel.
    M=tr((0,-3.464,-.613))@front
    s.ring(M,.025,.077,.138,sea,24,.009)
    for i in range(6):
        s.box(M@rot(0,0,60*i)@tr((0,.14,.012)),(.072,.086,.024),sea,.017,.007)
    for x in [-.87,.42]:
        s.tube([(x,-1.47,1.156),(x+.44,-1.404,1.307),(x+.814,-1.389,1.357)],.021,iron,8,metal)
    s.tube([(0,-3.176,.464),(0,-3.101,.784),(0,-2.841,.971),(0,-2.131,1.043)],.033,nickel,8)

def build():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.unit_settings.system='METRIC'
    scene.render.fps=30
    rest=pose('Bind',0)
    s=Shop(rest)
    chest(s)
    engine(s)
    cab(s)
    stacks(s)
    for k,b in sides:
        fender(s,k,b)
        arm(s,k,b)
    cargo(s)
    obj=s.bake(scene)
    armature=bind(scene,s,obj)
    keyframes(armature,rest,CLIPS,pose)
    output(scene,armature,"Flywheel")

if __name__=='__main__':build()
