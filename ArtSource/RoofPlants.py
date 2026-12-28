"""Sunny roof. Run with Blender in a separate factory-startup background session."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from PoolPlants import rig,bead
from MistCrew import sides

def radial(s,a,shape,c,d,n=7):
    s.leaf([(r*sin(a),-r*cos(a),z,w,h) for r,z,w,h in shape],(cos(a),sin(a),0),c,d,n)

def petiole(s,h,wood=False,thorn=False):
    # The upper hinge counter-rotates to hold the payload level during the wind-up.
    c,d=('76321D','D88B37') if wood else ('375827','A6CA39')
    s.joint('Spring',(0,.22,.21),(-.39,.42,h-.26),'Stalk')
    s.joint('Sling',(-.39,.42,h-.26),(0,0,h),'Spring')
    s.skin(lambda j:'Spring' if j<4 else {'Spring':.5,'Sling':.5} if j==4 else 'Sling')
    pts=[(.03,.12,.19,.096),(-.18,.32,.5,.088),(-.3,.39,.7,.07),
         (-.37,.42,h-.37,.059),(-.39,.42,h-.26,.055),(-.374,.41,h-.16,.052),
         (-.31,.353,h-.064,.048),(-.205,.257,h-.01,.041),(-.118,.137,h,.048),(0,0,h,.067)]
    s.sweep([(x,y,z,r*(1.55 if wood else 1),r*(1.52 if wood else 1),blend(c,d,i*.084))
             for i,(x,y,z,r) in enumerate(pts)],c,10,(1,0,0))
    s.skin('Spring')
    if wood:
        for i in range(4):
            a=i*tau/4+.37
            tube(s,[(x+cos(a+j*.43)*r*1.41,y+sin(a+j*.43)*r*1.41,z)
                 for j,(x,y,z,r) in enumerate(pts[:5])],.021,'AD582B',5)
    else:
        s.body([(h-.29,.069,.069,.42,-.39,'AE5327'),(h-.274,.093,.093,.42,-.39,'FFD662'),
                (h-.24,.094,.094,.42,-.39,'D67227'),(h-.222,.065,.065,.42,-.39,'FFD661')],c,10)
    if thorn:
        for j in [2,3,5,6,7]:
            s.skin('Spring' if j<4 else 'Sling')
            x,y,z,r=pts[j]
            s.sweep([(x,y,z,r*.72,r*.72),(x-.068,y,z+.03,.031,.028),
                     (x-.126,y,z+.103,.003,.003,'FFE7AC')],'ADC14D',6)
    s.skin('Sling')
    for j in range(8):
        a=tau*j/8
        radial(s,a,[(.008,h-.034,.023,.009),(.14,h-.003,.115,.049),
               (.276,h+.056,.125,.043),(.358,h+.12,.103,.025),
               (.41,h+.132+(j%2)*.054,.008,.003)],
               '0D433B' if wood else '245438','77BE65' if wood else 'C1DC53')
    s.joint('Shot',(0,0,h+.213),(0,0,h+.325),'Sling')
    s.skin('Shot')

def drop(s,x,y,z,b):
    s.body([(z+dz*b,w*b,w*.94*b,y,x+dx*b,c) for dz,w,dx,c in [
        (0,.081,0,'DA5413'),(.044,.211,0,'FF8A00'),(.117,.269,0,'FFD62D'),
        (.21,.258,-.012,'FFAF00'),(.311,.159,-.008,'F98A05'),(.437,.056,.054,'FFBF18'),
        (.463,.015,.086,'FFF088')]],'FF9220',13)
    for dx,dy,dz,r in [(-.119,-.166,.275,.052),(-.041,-.137,.345,.017),(.105,-.229,.138,.022)]:
        s.orb((x+dx*b,y+dy*b,z+dz*b),(r*b,.012*b,r*b*.68),'FFFFDF',7,3,(-31,-41,-28))

def resin(s):
    rig(s,.34)
    s.skin('Root')
    tube(s,[(0,0,0),(0,0,.155)],.232,'703523',10)
    for j in range(12):
        radial(s,tau*j/12,[(.044,.18,.052,.025),(.286,.19,.142,.065),
             (.544,.138,.151,.067),(.632,.079,.084,.043),(.653,.052,.013,.008)],'103F38','66A740')
    s.skin('Stalk')
    tube(s,[(0,0,.106),(0,0,.406)],.146,'844524',8)
    s.skin('Crown')
    s.body([(.115,.16,.17,0,0,'97411B'),(.21,.341,.298,-.037,0,'D46C28'),
        (.335,.409,.375,-.049,0,'FFAC4A'),(.467,.39,.36,-.038,0,'FFCA70'),
        (.59,.328,.295,-.024,0),(.701,.17,.19,0,0)],'C35F1C',16)
    face(s,0,-.389,.414,1.017,'D9740A',1,.04)
    for k,b in sides:
        drop(s,.298*k,-.316,.267,.245)
    for layer,(n,rise,fall,radius,clr) in enumerate([(12,.558,.232,.668,'276B55'),
             (12,.706,.391,.619,'408453'),(11,.781,.518,.539,'80B744')]):
        for j in range(n):
            a=tau*(j+.5)/n
            if cos(a)>.58 and layer<2: continue
            lift=max(0,cos(a))**4*.112
            radial(s,a,[(radius*r,rise+(fall-rise)*t+lift*r,w,d) for r,t,w,d in
                  [(.079,0,.025,.02),(.449,.276,.157,.075),(.758,.767,.167,.056),
                  (.941,1,.089,.036),(1.044,.844,.008,.005)]],'0D3B35',clr)
    petiole(s,1.118,wood=True)
    drop(s,0,0,1.166,1)
    tube(s,[(.032,-.249,1.237),(.139,-.159,1.439)],.012,'785124',5)
    for j in range(3):
        for k,b in sides:
            x=.048+j*.026
            s.leaf([(x,-.248+j*.02,1.263+j*.043,.009,.005),
                   (x+k*.049,-.224+j*.025,1.297+j*.042,.02,.008),
                   (x+k*.08,-.194+j*.031,1.335+j*.042,.003,.002)],(.01,.26,1),'245534','75A427',5)

def thistle(s):
    rig(s,.357)
    basal(s,'0B423C','387E63',.687)
    s.skin('Stalk')
    tube(s,[(0,0,.093),(0,0,.408)],.17,'164D39')
    for j in range(9):
        a=(j+.5)*tau/9
        radial(s,a,[(.051,.15,.06,.02),(.273,.222,.197,.07),(.493,.257,.188,.071),
                    (.661,.269,.089,.035),(.725,.218,.019,.011)],'123C35','509056')
        s.sweep([(r*sin(a),-r*cos(a),z,w,w) for r,z,w in [(.633,.28,.044),(.721,.24,.029),(.792,.152,.003)]],
                'FFE4A1',6,(cos(a),sin(a),0))
    s.skin('Crown')
    s.orb((0,-.054,.481),(.363,.347,.307),'693174',15,8)
    face(s,0,-.389,.516,.966,'9ACF1B',1.45,.023)
    for j in range(10):
        a=tau*(j+.5)/10
        if cos(a)>.68:continue
        radial(s,a,[(.085,.319,.026,.009),(.298,.387,.135,.071),
                    (.373,.481,.141,.064),(.389,.551,.096,.035),(.446,.611,.006,.003)],
                    '361743','AE578F')
    s.joint('Plume',(0,0,.654),(0,0,.925),'Crown')
    s.skin('Plume')
    for j in range(15):
        a=tau*j/15*7; u=j/14
        radial(s,a,[(r*(1-.63*u),z+.155*u*t,w,h) for r,z,t,w,h in
               [(.04,.607,0,.035,.012),(.181,.724,.5,.113,.052),
                (.29,.801,.77,.127,.059),(.408,.863,1,.072,.036),(.493,.828,1.29,.004,.004)]],
                '741983','FF89DD' if j%2 else 'FB52BF',6)
    h=1.309
    petiole(s,h,thorn=True)
    s.orb((0,0,h+.197),(.245,.239,.21),'9E339A',12,7)
    for j in range(21):
        a=j*2.39996; b=(j+.2)/15-1
        v=V((sin(a)*sqrt(1-b*b),cos(a)*sqrt(1-b*b),-b))
        s.sweep([(*(V((0,0,h+.197))+v*r),w,w,c) for r,w,c in
           [(.19,.064,'78277C'),(.24,.055,'EB71B7'),(.323,.004,'FFE082')]],'FCE392',6,(0,0,1))

def poppy(s):
    rig(s,.29)
    basal(s,'264B24','9DC93A',.679)
    s.skin('Stalk')
    tube(s,[(0,0,.06),(0,0,.362)],.134,'4D842C')
    s.skin('Crown')
    s.orb((0,-.099,.411),(.304,.283,.259),'3D2433',15,8)
    face(s,0,-.362,.43,.939,'FF9702',1.22,.024)
    # Waved upper hems and a dark basal blotch on each broad, cupped petal.
    for j in range(7):
        a=tau*j/7
        loops=[]
        for r,z,w,h in [(.056,.136,.045,.009),(.242,.236,.192,.03),
                (.354,.432,.245,.044),(.46,.591,.275,.046),
                (.577,.685,.262,.031),(.629,.704,.199,.009)]:
            k=(z-.136)/.568
            ring=[]
            for i in range(12):
                u=sin(tau*i/12)
                d=r+.02*cos(4*u)*k*k+.033*u*u
                level=z+k*(.109-.591*max(0,cos(a))**3+.04*sin(6*u+a)-.058*u*u)
                ring.append((d*sin(a)+u*w*cos(a)-h*sin(a)*cos(i*tau/12),-d*cos(a)+u*w*sin(a)+h*cos(a)*cos(i*tau/12),
                             level+h*cos(i*tau/12)))
            loops.append(ring)
        s.loft(loops,lambda i,k:tint(['691D29','32192D','521928' if i%2 else 'BD1618',
                    'ED2418','FF4024','FF9B42'][k],1 if i%2 else .85))
    for j in range(11):
        a=(j-5)*.352
        x,y,z=.289*sin(a),-.104-.255*cos(a),.681+.055*cos(5*a)
        tube(s,[(x*.48,y*.49,.413),(x,y,z)],.014,'FF8916',5)
        s.orb((x,y,z),(.041,.032,.034),'FFC125',6,3)
    h=1.145
    petiole(s,h)
    s.orb((0,0,h+.191),(.221,.219,.184),'FF8612',12,6)
    for j in range(9):
        a=tau*j/9
        radial(s,a,[(r,h+z,w,d) for r,z,w,d in [(.013,.034,.027,.014),(.181,.089,.061,.041),
              (.239,.188,.068,.036),(.201,.295,.049,.034),(.107,.369,.021,.022)]],'537C22','FCD537')
        radial(s,a,[(.012,h+.406,.01,.006),(.108,h+.392,.066,.028),(.181,h+.361,.052,.017),
               (.192,h+.344,.009,.006)],'352041','954986',6)
    bead(s,0,0,h+.416,.048,'FFC43A')

def launch(name,pose,clip,t,w,ease):
    sway=sin(w) if clip=='Idle' else 0
    sag=ease(.03,.89,t) if clip=='Death' else 0
    pull=snap=reload=0
    if clip=='Attack':
        pull=ease(0,.334,t)-ease(.334,.524,t)
        snap=ease(.354,.534,t)-ease(.534,.784,t)
        reload=ease(.475,.5,t)-ease(.767,.98,t)
    mass={'ResinPine':1.17,'Thistle':.88,'Firepoppy':1}[name]
    pose('Stalk',2*sway-5*pull+4*snap+23*sag,-2*sway+34*sag,shift=(0,0,.017*sway-.035*pull))
    pose('Crown',-2*sway-6*pull+4*snap+21*sag,z=5*sway)
    pose('Spring',2.4*sway-24*mass*pull+20*snap,21*sag)
    pose('Sling',-3*sway+18*pull-23*snap-27*sag)
    pose('Shot',scale=(1-.999*(reload+sag),)*3)
    if name=='Thistle':pose('Plume',7*sway+22*pull-24*snap,4*sway)
    if clip=='Death':pose('Root',scale=(1-.99*ease(.53,1,t),)*3)
launch.clips={'Attack':36}

def houseleek(s):
    rig(s,.283)
    s.skin('Root')
    tube(s,[(0,0,0),(0,0,.197)],.299,'493F29',10)
    for j in range(6):
        a=tau*(j+.5)/6
        s.sweep([(r*sin(a),-r*cos(a),z,w,w,c) for r,z,w,c in
          [(.123,.136,.069,'793525'),(.49,.08,.063,'AB5637'),(.639,.071,.061,'E98653'),
           (.701,.061,.057,'D35637'),(.738,.009,.012,'8D3223')]],'A45636',7,(cos(a),sin(a),0))
    s.skin('Stalk')
    s.orb((0,0,.241),(.457,.409,.231),'518444',12,6)
    s.skin('Crown')
    s.body([(.047,.134,.167,-.238,0,'70A044'),(.096,.264,.296,-.246,0,'B3D766'),
       (.219,.345,.359,-.247,0,'E5F796'),(.312,.333,.33,-.249,0,'ACD76A'),
       (.412,.232,.242,-.246,0,'85BC62'),(.488,.117,.134,-.197,0)],'81A847',16)
    face(s,0,-.569,.242,.904,'23AF52',.56,.043)
    # Concentric, imbricated fleshy leaves. Hinge the outer leaves independently.
    for layer,n in enumerate([10,9,8,7]):
        for j in range(n):
            a=tau*(j+.5*(layer%2))/n
            if layer<3 and cos(a)>.722:continue
            u=layer/3
            if layer==0:
                key='Guard'+str(j)
                s.joint(key,(.19*sin(a),-.19*cos(a),.106),(.44*sin(a),-.44*cos(a),.19),'Stalk')
                s.skin(key)
            else:s.skin('Crown')
            c,d=('B75A18','FFC141') if layer==3 else ('2F683A','98CC7B')
            pts=[(.09,.084,.06,.02,c),(.35,.152,.181,.074,c),(.513,.211,.214,.106,d),
                 (.661,.316,.171,.089,d),(.738,.391,.089,.052,'FFB449' if layer==3 else 'D57C76'),
                 (.778,.456,.009,.006,'FFEE84' if layer==3 else 'CA3E60')]
            s.sweep([(r*sin(a)*(1-.674*u),-r*cos(a)*(1-.674*u),
                   z+.23*u-.081*cos(a),w*(1-.5*u),h,clr) for r,z,w,h,clr in pts],c,9,(cos(a),sin(a),0))
    radial(s,0,[(.134,.416,.047,.015),(.323,.449,.237,.048),
           (.501,.412,.263,.045),(.603,.403,.052,.016)],'418944','B6DB63')

def rosette(name,pose,clip,t,w,ease):
    death=ease(.06,.9,t) if clip=='Death' else 0
    hit=(ease(0,.19,t)-ease(.19,.89,t)) if clip=='Attack' else 0
    grow=sin(pi*t)**2 if clip=='Recover' else 0
    rest=sin(w) if clip=='Idle' else 0
    pose('Stalk',-9*hit+2*rest,27*death,shift=(0,0,.012*rest-.038*hit+.055*grow))
    pose('Crown',5*hit+2*rest,z=6*grow)
    for j in range(2,9):
        a=tau*j/10
        fan=27*hit+29*grow*(.72+.28*cos(w+a))-23*death+2*rest
        pose('Guard'+str(j),-fan*cos(a),-fan*sin(a),scale=(1+grow*.09,)*3)
    if death:pose('Root',scale=(1-.99*ease(.47,1,t),)*3)
rosette.clips={'Recover':48}

if __name__=='__main__':
    for name,draw in [('ResinPine',resin),('Thistle',thistle),('Firepoppy',poppy),('Houseleek',houseleek)]:
        deliver(name,draw,plant_motion=rosette if draw==houseleek else launch)
