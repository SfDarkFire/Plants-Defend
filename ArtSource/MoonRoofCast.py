"""Remaining characters for the night roof. Run Blender -b --factory-startup --python ArtSource/MoonRoofCast.py."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from PoolPlants import rig
from RoofPlants import radial
from MistPair import Frame
from MistCrew import sides,toe_clearance
from MoonRoofPair import ground_fall

def rosette(s,dark,tip,radius=.675,count=9,rise=.181):
    s.skin('Root')
    s.body([(0,.186,.186,0,0),(.034,.32,.32,0,0),(.187,.142,.142,0,0)],dark,12)
    for i in range(count):
        a=tau*(i+.5)/count
        r=radius*(1-.067*cos(a))
        radial(s,a,[(t*r,z+rise*h,w,d) for t,z,h,w,d in
          [(.015,.047,0,.056,.023),(.27,.088,.1,.132,.066),(.53,.104,.5,.195,.093),
           (.765,.107,1,.153,.072),(.929,.095,.898,.095,.037),(1,.061,.55,.013,.008)]],
           dark,tip,8)

def flicker(s,x,y,z,r,h,c):
    s.body([(z+h*v,r*w,r*w,y,x,col) for v,w,col in
           [(-1,.13,'D8530A'),(-.68,.78,'FD9B14'),(-.15,1,c),(.38,.652,'FFCA2F'),
            (1,.073,'FFF58D')]],c,9)
    s.orb((x-r*.26,y-r*.903,z),(.188*r,.147*r,.27*r),'FFFAD2',6,3)

def sparkcone(s):
    rig(s,.245)
    rosette(s,'0D363C','9CB358',.663,11,.054)
    # Pine needles in two interleaved whorls. Keep the centre grounded as the scales open.
    for i in range(11):
        radial(s,tau*i/11,[(.107,.046,.048,.028),(.341,.127,.069,.056),
               (.548,.167,.063,.029),(.712,.147,.008,.006)],'173D43','749779',6)
    s.skin('Crown')
    s.body([(z,r,r*.936,y,0,c) for z,r,y,c in [(.09,.16,.03,'57172B'),
      (.169,.32,.026,'962834'),(.339,.413,.023,'C64321'),(.582,.416,.03,'FF7311'),
      (.817,.331,.056,'FE7123'),(.973,.239,.04,'FFAB23'),(1.088,.045,.02,'ED4114')]],'A64014',16)
    s.orb((0,-.249,.565),(.389,.248,.291),'FFA750',17,9)
    face(s,0,-.474,.587,.991,'B75810',1.25,.007)
    for k,b in sides:
        for i in range(3):
            s.orb((k*(.219+i*.026),-.448+.017*i,.484+.017*(i%2)),(.014,.009,.017),'BE5426',5,3)
    # Each ring is independently driven. A lighter bevel catches the fuse light.
    for j,(n,r,z,tip,skip) in enumerate([(10,.315,.116,.391,0),(10,.401,.241,.598,1),
            (9,.405,.42,.801,1.05),(8,.344,.625,.978,.86),(7,.227,.793,1.069,0),(5,.117,.928,1.179,0)]):
        key='Scales'+str(j)
        s.joint(key,(0,0,z),(0,0,z+.19),'Crown')
        s.skin(key)
        for i in range(n):
            a=tau*(i+.5*(j%2))/n
            if min(a,tau-a)<skip:continue
            u=.183 if j<4 else .159 if j==4 else .115
            outline=[(.63,.0,.367,.18),(.911,.22,.961,.84),(1.095,.483,1,1),
                     (1.206,.812,.569,.68),(1.259,1,.063,.087)]
            loops=[]
            for d,t,w,h in outline:
                row=[]
                for l in range(6):
                    ang=l*tau/6
                    radius=r*d+h*.081*cos(ang)
                    row.append((radius*sin(a)+u*w*sin(ang)*cos(a),
                              -radius*cos(a)+u*w*sin(ang)*sin(a),z+(tip-z)*t))
                loops.append(row)
            cols=['380F26','62172D','812338','A92B30','FFAE31']
            s.loft(loops,lambda i,j:tint(cols[j],1.27 if i==0 else .7 if i==3 else .91),'scales')
    s.joint('Sprig',(0,.043,1.015),(0,.14,1.283),'Crown')
    s.skin('Sprig')
    for i in range(7):
        a=.37+.188*i
        radial(s,-1.571,[(0,1.019,.022,.021),(.106,1.119,.053,.039),
             (.302*sin(a),1.109+.209*cos(a),.047,.042),(.471*sin(a),1.059+.381*cos(a),.008,.007)],
             '073849','70A393',6)
    s.joint('Fuse',(.015,-.004,1.087),(.112,0,1.339),'Crown')
    s.skin('Fuse')
    path=[(.017,-.02,1.069),(.039,-.019,1.242),(.111,-.024,1.369),
          (.201,-.033,1.419),(.265,-.04,1.399),(.295,-.046,1.334),
          (.255,-.051,1.29),(.204,-.051,1.314)]
    tube(s,path,.021,'FF9614',7)
    s.joint('Ember',path[-1],(.204,-.051,1.383),'Fuse')
    s.skin('Ember')
    flicker(s,*path[-1],.047,.061,'FFF378')

def ignite(name,pose,clip,t,w,ease):
    idle=clip=='Idle'
    burst=clip=='Burst'
    hit=sin(pi*t)**2 if clip=='Attack' else 0
    rest=sin(w) if idle else 0
    pop=ease(.592,.802,t) if burst else 0
    load=(ease(.02,.57,t)-pop) if burst else 0
    tremor=load*sin(w*6)
    wilt=ease(.04,.922,t) if clip=='Death' else 0
    pose('Stalk',-6*hit+1.6*rest,26*wilt,shift=(0,0,.013*rest-.14*load+.18*pop))
    pose('Crown',5*load,4*tremor,scale=(1+.09*load+.37*pop,)*3)
    for i in range(6):
        f=1+.026*rest+.046*tremor+.12*load+.729*pop
        pose('Scales'+str(i),z=(4*rest+12*tremor+57*pop)*(-1)**i,scale=(f,1,f))
    pose('Fuse',12*load,8*rest+28*tremor)
    pose('Sprig',-7*rest+21*load,7*rest+31*hit-32*pop)
    pose('Ember',scale=(1+.24*sin(w*3)+1.2*load+1.19*pop,)*3)
    if burst or wilt:pose('Root',scale=(1-.999*ease(.738 if burst else .43,.896 if burst else 1,t),)*3)
ignite.clips={'Burst':36}

def scallop(s,rows,count,lobes,center):
    # Closed, scalloped corolla. The tips and the darker interior get separate rings.
    loops=[]
    for r,z,depth,c in rows:
        loop=[]
        for i in range(count):
            a=tau*i/count
            u=.5+.5*cos(lobes*a)
            radius=r*(1+.069*u)
            loop.append((center[0]+radius*sin(a),center[1]-radius*cos(a),z+u*depth))
        loops.append(loop)
    s.loft(loops,lambda i,j:tint(rows[j][3],1.085 if i%(count//lobes)==0 else 1),'bell')

def starleaf(s):
    rig(s,.276)
    rosette(s,'064154','59E1BC',.76,8,.153)
    s.skin('Crown')
    s.body([(z,r,r*.936,-.028,0,c) for z,r,c in
      [(.115,.12,'201958'),(.271,.291,'46308A'),(.495,.388,'8651CD'),
       (.721,.321,'763CC7'),(.866,.198,'6538A4'),(.882,.081,'5E3399')]],'8A40D4',16)
    scallop(s,[(.085,.906,.013,'4B1E81'),(.245,.822,.019,'813DD1'),
           (.346,.683,.016,'8D4CD7'),(.402,.525,-.048,'AB68EA'),
           (.463,.431,-.091,'BE8CEE'),(.565,.494,-.109,'EEDFFF'),
           (.549,.463,-.113,'9062D7'),(.41,.364,-.067,'6847CA'),(.134,.49,0,'4B2D95')],
           40,5,(0,-.038))
    face(s,0,-.448,.625,1.044,'0488DB',.84,.029)
    for k,b in sides:
        for i,(x,z) in enumerate([(.238,.562),(.267,.594),(.294,.561),(.329,.599),
                                    (.259,.513),(.185,.493),(.128,.736),(.161,.751),(.298,.551),(.052,.789),(.267,.662)]):
            y=-.043-sqrt(max(.01,(.402+.61*(.521-z))**2-x*x))
            r=.016 if i%2 else .011
            s.orb((x*k,y-.02,z),(r,.91*r,r),'FFF3FF',5,3)
    for i in range(6):
        radial(s,tau*i/6,[(0,.845,.035,.01),(.127,.952,.107,.041),
               (.237,.895,.092,.032),(.312,.882,.01,.004)],'056B74','ABFFD1')
    s.leaf([(0,0,.853,.026,.008),(-.019,0,.972,.068,.047),
            (-.079,0,1.015,.057,.032),(-.111,0,1.054,.01,.007)],(1,.17,0),'1B687B','64EBD0')
    # One curved petiole, two hinges and a weighted bend under the scoop.
    path=[(.0,.236,.214,.097),(-.18,.335,.428,.079),(-.378,.365,.751,.065),
          (-.414,.333,.925,.058),(-.393,.296,1.092,.056),(-.337,.261,1.196,.057),
          (-.234,.23,1.291,.06),(-.051,.174,1.313,.075),(.132,.126,1.291,.075)]
    s.joint('Spring',path[0][:3],path[4][:3],'Stalk')
    s.joint('Sling',path[4][:3],path[-1][:3],'Spring')
    s.joint('Shot',(.154,-.076,1.479),(.154,-.076,1.693),'Sling')
    s.skin(lambda j:'Spring' if j<4 else {'Spring':.5,'Sling':.5} if j==4 else 'Sling')
    s.sweep([(x,y,z,r,r,blend('15175A','525DBB',i/9)) for i,(x,y,z,r) in enumerate(path)],
        '332C83',10,(0,-1,0))
    tube(s,[(x-r*.76,y-r*.61,z) for x,y,z,r in path],.013,'576DDD',5)
    s.skin('Sling')
    # The high rear edge supports the point of the star. The front rim dips to show its face.
    rows=[(.052,1.158,0,'034450'),(.218,1.184,.031,'086E6A'),(.339,1.247,.067,'14857D'),
          (.411,1.347,.142,'46B483'),(.449,1.395,.175,'C2F250'),(.445,1.419,.172,'E8FA88'),
          (.413,1.416,.157,'649B32'),(.311,1.339,.068,'20704D'),(.139,1.279,.023,'13524D')]
    angles=[tau*i/30 for i in range(30)]
    s.loft([[ (.154+r*sin(a),.018-r*.854*cos(a),z+d*(.62-.842*cos(a)+.371*cos(5*a)))
             for a in angles] for r,z,d,c in rows],lambda i,j:tint(rows[j][3],1.25 if i%6==0 else .97),'scoop')
    s.skin('Shot')
    center=V((.154,-.076,1.479))
    def point(r,a,y):
        return center+V((sin(a)*r,y,cos(a)*r))
    def star(a):return .252+.075*cos(5*a)+.014*cos(10*a)
    rings=[(.1,.149,'ED9109'),(.74,.124,'FFCB0F'),(.95,.071,'FFA10D'),
           (1,0,'FFC112'),(.98,-.056,'FF9D0A'),(.867,-.103,'FFC420'),
           (.546,-.138,'FFE846'),(.186,-.154,'FFF08C')]
    s.loft([[point(r*star(a),a,y) for a in angles] for r,y,c in rings],
           lambda i,j:tint(rings[j][2],1.29 if i%6==0 else 1),'star')
    for i in range(5):
        a=tau*(i+.5)/5
        s.orb(point(.074,a,-.147),(.018,.012,.042),'AC4609',6,4,(0,a*180/pi,0))
        a=tau*i/5
        tube(s,[point(.12,a,-.151),point(.192,a,-.135),point(.272,a,-.113)],.011,'FFFEC3',5)
    s.orb(point(.0,0,-.151),(.03,.022,.03),'FFFED1',8,4)

def toss(name,pose,clip,t,w,ease):
    idle=sin(w) if clip=='Idle' else 0
    lift=sin(pi*t)**2 if clip=='Charge' else 0
    fire=clip=='Attack'
    pull=(ease(0,.307,t)-ease(.307,.51,t)) if fire else 0
    snap=(ease(.305,.508,t)-ease(.52,.886,t)) if fire else 0
    settle=(ease(.734,.844,t)-ease(.844,1,t)) if fire else 0
    wilt=ease(.03,.84,t) if clip=='Death' else 0
    pose('Stalk',1.7*idle-6*pull+6*snap,23*wilt,shift=(0,0,.014*idle-.062*pull+.026*lift))
    pose('Crown',2.4*idle+6*pull-9*snap,16*wilt,z=4*idle)
    pose('Spring',3*idle-37*pull+27*snap-6*settle-5*lift,7*pull-4*snap)
    pose('Sling',-1.6*idle+29*pull-47*snap+5*settle,-6*pull+4*snap)
    size=1-.999*(ease(21/42,22/42,t)-ease(.734,.981,t)) if fire else 1+lift*.207
    pose('Shot',y=11*idle+360*ease(0,1,t) if clip=='Charge' else 6*idle,
        shift=(0,-lift*.049,lift*.096),scale=(size,)*3)
    if wilt:pose('Root',scale=(1-.999*ease(.384,1,t),)*3)
toss.clips={'Attack':42,'Charge':48}

def parasol(s):
    rig(s,.17)
    s.skin('Root')
    s.body([(0,.239,.23,.012,0),(.049,.331,.312,0,0),(.221,.231,.222,0,0)],'114142',12)
    s.skin('Crown')
    s.body([(z,r,r*.936,-.063,0,c) for z,r,c in
           [(.047,.213,'4A9029'),(.186,.375,'8AB325'),(.312,.412,'B1CC39'),
            (.466,.38,'D5E761'),(.584,.302,'E2F46C'),(.728,.197,'9CC928'),
            (.764,.058,'6C9F13')]],'97BB43',20)
    face(s,0,-.415,.501,1.04,'9D5611',.93,.029)
    for i in range(7):
        radial(s,tau*i/7,[(0,.699,.044,.031),(.119,.781,.101,.038),
               (.224,.736,.09,.028),(.294,.681,.016,.009)],'34832A','B1DA2F')
    for k,b in sides:
        s.joint('Hull_'+b,(.08*k,-.045,.076),(.341*k,-.183,.221),'Stalk')
        s.skin('Hull_'+b)
        # Interleaved concave guard leaves curl backwards around the cheeks.
        for j in range(2):
            rows=[(.016,-.397,.062,.047,.021),(.167,-.379,.162,.142,.08),
                  (.354,-.287,.239,.209,.081),(.483,-.142,.309,.225,.101),
                  (.528,.02,.397,.183,.068),(.522,.187,.486,.131,.054),
                  (.42,.321,.566,.022,.009)]
            loops=[]
            ridge=[]
            for n,(x,y,z,w,h) in enumerate(rows):
                a=(n/6)*pi*.96
                outward=V((k*sin(a),cos(a)*(2*j-1),0))
                center=V((k*x*(1-.18*j),y*(1-2*j),z-.019*j))
                up=V((0,0,1))
                row=[center+up*w*sin(u)+outward*(h*(cos(u)+.22*max(0,cos(u))**6)-.37*w*sin(u))
                     for u in [tau*i/10 for i in range(10)]]
                loops.append(row)
                ridge.append(row[0])
            s.loft(loops,lambda i,j:tint(blend('03424B','1C9D84',max(0,sin(tau*i/10))),
                      1.24 if i==0 else .87),'hull')
            tube(s,ridge,.013,'5DCDA0',5,(0,0,1))
            for n in (1,3):
                tube(s,[ridge[n],loops[n+1][1],loops[n+2][2]],.009,'43B38B',5,(0,0,1))
    s.joint('Bow',(0,.238,.126),(-.318,.239,.844),'Stalk')
    s.joint('Canopy',(0,.032,1.353),(0,.032,1.557),'Bow')
    s.skin('Bow')
    path=[(-.148,.231,.117,.127),(-.326,.296,.397,.116),(-.38,.29,.716,.11),
          (-.331,.239,.951,.105),(-.229,.171,1.137,.095),(-.114,.111,1.267,.101),
          (.004,.032,1.341,.102)]
    s.sweep([(x,y,z,r,r,blend('295C1D','99BD22',j/6)) for j,(x,y,z,r) in enumerate(path)],
            '567A20',11)
    tube(s,[(x,y-r*.94,z) for x,y,z,r in path],.013,'BBDE27',5)
    s.sweep([(0,.204,.637,.053,.054),(0,.178,.831,.051,.056),(.015,.132,1.147,.044,.046),
             (.025,.055,1.36,.063,.071)],'628C14',8)
    s.skin('Canopy')
    rows=[(.069,1.444,0,'BDDA2B'),(.194,1.431,.012,'63BC3A'),(.447,1.388,.031,'3CA23E'),
          (.699,1.302,.067,'2D9846'),(.842,1.223,.08,'61BA38'),(.873,1.171,.091,'CCEA49'),
          (.869,1.139,.091,'EDFA72'),(.825,1.14,.082,'95C42F'),(.718,1.212,.067,'719622'),
          (.434,1.306,.036,'486E1A'),(.111,1.337,0,'285216')]
    def pt(i,j):
        a=tau*i/50
        r,z,d,c=rows[j]
        return V((r*sin(a),.032-r*cos(a),z+d*cos(10*a)+r*.086*cos(a)))
    s.loft([[pt(i,j) for i in range(50)] for j in range(len(rows))],
           lambda i,j:tint(rows[j][3],1.26 if i%5==0 else .9),'canopy')
    for i in range(0,50,5):
        tube(s,[pt(i,j)+V((0,0,.007)) for j in range(6)],.012,'DBED48',5,(0,0,1))
        for k,b in sides:
            tube(s,[pt(i,2)+V((0,0,.009)),pt(i+k,3)+V((0,0,.006)),
                      pt(i+k*2,4)+V((0,0,.006))],.007,'A7DD46',4,(0,0,1))
    s.joint('Dew',(0,.032,1.438),(0,.032,1.562),'Canopy')
    s.skin('Dew')
    s.body([(1.424,.112,.112,.032,0,'E2FFB8'),(1.452,.144,.144,.032,0,'E6FFEE'),
          (1.496,.136,.136,.032,0,'3EC9B8'),(1.546,.108,.103,.032,0,'147893'),
          (1.578,.063,.071,.032,0,'75F0DA'),(1.584,.033,.036,.032,0,'DBFFF1')],'50CECB',13)
    for x,y,z,r in [(-.047,-.076,1.536,.027),(.035,-.099,1.511,.012)]:
        s.orb((x,y,z),(r,.014,r*.74),'F2FFF6',7,4)

def shelter(name,pose,clip,t,w,ease):
    idle=sin(w) if clip=='Idle' else 0
    hit=(ease(0,.162,t)-ease(.162,.697,t)) if clip=='Attack' else 0
    stretch=clip=='Open'
    wilt=ease(.03,.89,t) if clip=='Death' else 0
    ready=(ease(.02,.21,t)-ease(.21,.41,t)) if stretch else 0
    shield=(ease(.21,.48,t)-ease(.818,1,t)) if stretch else 0
    press=(ease(.6,.65,t)-ease(.65,.847,t)) if stretch else 0
    pose('Stalk',-4*hit,11*wilt,shift=(0,0,.008*idle-.069*hit-.15*press))
    pose('Bow',2.2*idle-8*hit,17*wilt,shift=(0,0,.147*shield-.132*ready))
    pose('Crown',8*hit+4*ready,0,5*idle)
    r=1-.17*ready+.486*shield+.11*press-.31*wilt
    pose('Canopy',-2*idle+6*hit,-26*wilt,scale=(r,1+.28*ready-.26*shield,r))
    pose('Dew',shift=(0,0,.16*(ease(.63,.728,t)-ease(.728,.878,t)) if stretch else 0))
    for k,b in sides:
        pose('Hull_'+b,0,-k*(11*hit+18*press-6*shield+1.6*idle))
    if wilt:pose('Root',scale=(1-.999*ease(.481,1,t),)*3)
shelter.clips={'Open':45}

def lungwort(s):
    rig(s,.274)
    s.skin('Root')
    s.body([(0,.22,.21,0,0),(.066,.31,.267,0,0),(.279,.241,.187,0,0)],'205B25',12)
    # Each pale spot sits just proud of the blade and follows its surface normal.
    for i in range(8):
        a=tau*(i+.5)/8
        across=V((cos(a),sin(a),0))
        out=V((sin(a),-cos(a),0))
        leaf=[(.035,.058,.064,.036),(.193,.149,.153,.083),(.366,.281,.206,.091),
              (.501,.334,.178,.072),(.633,.308,.124,.045),(.721,.186,.011,.008)]
        s.leaf([(r*sin(a),-r*cos(a),z,w,h) for r,z,w,h in leaf],across,'2E7623','A5D833',8)
        for j,k in [(2,-1),(3,1),(4,-1),(4,1)]:
            r,z,span,h=leaf[j]
            n=(out*(leaf[j-1][1]-leaf[j+1][1])+V((0,0,leaf[j+1][0]-leaf[j-1][0]))).normalized()
            center=r*out+across*(span*k*.481)+V((0,0,z))+n*h*.892
            size=.044 if j<4 else .027
            s.orb(center,(size,size,.011),'ECED8D',5,3,
                (n.angle(V((0,0,1)))*180/pi*(1 if j>=4 else -1),0,a*180/pi))
    s.skin('Crown')
    s.body([(z,r,r*.91,-.033,0,c) for z,r,c in
           [(.134,.138,'B55813'),(.223,.326,'D7700F'),(.373,.396,'F89810'),
            (.528,.39,'FFB70F'),(.646,.324,'FFD339'),(.751,.207,'FFBF27'),
            (.863,.11,'F6A710'),(.913,.076,'C47709')]],'FCA914',20)
    face(s,0,-.372,.566,1.095,'02A499',0,.055)
    for i in range(6):
        radial(s,tau*i/6,[(.01,.814,.041,.016),(.119,.968,.079,.041),
               (.176,.974,.065,.028),(.258,.891,.012,.008)],'3E781F','98DE1D')
    # The long and short racemes overlap in front but remain separated in depth.
    for k,b in sides:
        for i in range(2):
            key='Stem'+b+str(i)
            bell='Bell'+b+str(i)
            x=k*(.574-.246*i)
            z=1.173+.108*i
            y=.063-.305*i
            s.joint(key,(0,0,.817),(x,y,z),'Crown')
            s.joint(bell,(x,y,z),(x,y,z-.228),key)
            s.skin(key)
            curve=[(.0,.833,.049),(.11,1.119,.041),(.32,1.276,.039),
                   (.52,1.344,.038),(.78,1.333,.031),(.938,1.279,.028),(1,1.173,.031)]
            s.sweep([(x*u,y*u,h+.108*i*u,r,r,blend('326E24','A1C61F',u))
                     for u,h,r in curve],'88AC1B',7)
            s.skin(bell)
            def p(f):return (x+k*.155*f*f*(1-i*1.175),y-.078*f*f,z-.435*f)
            pts=[(.012,.659,.021,'782B73'),(.124,.752,.039,'A48BEE'),
                 (.177,.819,.066,'E2BBFF'),(.143,.811,.054,'B074E1'),
                 (.108,.708,.012,'9442BA'),(.122,.443,0,'C02E8B'),
                 (.107,.192,0,'FD455B'),(.046,.016,0,'F86023')]
            aa=[tau*j/15 for j in range(15)]
            s.loft([[(p(t)[0]+r*sin(a),p(t)[1]-r*cos(a),p(t)[2]+v*cos(a*5))
                    for a in aa] for r,t,v,c in pts],lambda i,j:pts[j][3],'bells')
            for j in range(3):
                a=tau*j/3
                s.leaf([(x+sin(a)*r,y-cos(a)*r,z+h,w,.014) for r,h,w in
                    [(.002,.009,.023),(.06,-.024,.045),(.123,-.127,.006)]],
                    (cos(a),sin(a),0),'5B8918','B8DC25',5)
            for dx in [-.034,.036]:
                tube(s,[V(p(.68)),V(p(.792))+V((dx*.78,0,0)),V(p(.922))+V((dx,0,0))],
                    .014,'FFD512',5,(1,0,0))
                s.orb(V(p(.925))+V((dx,0,0)),(.029,.033,.059),'FFAF23',6,3)
            for j in range(5):
                a=tau*j/5
                tube(s,[V(p(t))+V((r*sin(a),-r*cos(a),0)) for t,r in
                    [(.227,.111),(.438,.124),(.696,.109)]],.006,'FC74A4',4,(0,0,1))
            if k==1 and i==0:
                center=V(p(.948))-V((0,0,.113))
                s.joint('Nectar',center,center+V((0,0,.109)),bell)
                s.skin('Nectar')
                flicker(s,*center,.069,.119,'FFD317')

def nectar(name,pose,clip,t,w,ease):
    idle=sin(w) if clip=='Idle' else 0
    release=clip=='Attack'
    wilt=ease(.09,.87,t) if clip=='Death' else 0
    nod=sin(pi*t)**2 if release else 0
    pose('Stalk',2*idle-6*nod,-34*wilt,shift=(0,0,.011*idle+.026*nod))
    pose('Crown',-3*idle+9*nod,3*idle+6*nod,z=-4*idle)
    for k,b in sides:
        for i in range(2):
            sway=sin(w+k*.517+i*.89) if clip=='Idle' else 0
            key=b+str(i)
            pose('Stem'+key,3*sway+11*nod,(6*sway+12*nod+26*wilt)*k)
            pose('Bell'+key,7*sway-5*nod,k*(-12*sway-18*nod+10*wilt))
    size=1+.101*idle
    if release:
        size+=.254*ease(.08,.516,t)-1.253*ease(25/46,26/46,t)+.999*ease(.752,1,t)
    pose('Nectar',shift=(0,0,-.026*nod),scale=(size,)*3)
    if wilt:pose('Root',scale=(1-.999*ease(.411,1,t),)*3)
nectar.clips={'Attack':46}

def signalman(s):
    # The standard foot and pelvis rest positions keep the existing walking solution.
    s.bones_only=True
    gardener(s)
    s.bones_only=False
    coat='373451'; cuff='594E69'; leather='7B332E'; sole='42242A'
    gold='FFC35F'; band='C13438'; wine='76192A'; skin='B7C991'; hair='E5DDCF'
    s.skin('Pelvis')
    s.body([(.69,.157,.129,.052,0),(.782,.183,.156,.064,0),(.936,.148,.136,.045,0)],
           'AC5228',12)
    for k,b in sides:
        x=k*.153
        s.skin('Thigh_'+b)
        rows=[(.424,.069,-.052),(.509,.123,-.043),(.594,.149,-.021),(.687,.143,.03),
              (.775,.112,.072),(.861,.103,.059)]
        s.loft([[(x+r*sin(tau*i/20),y-r*cos(tau*i/20)*.962,z) for i in range(20)] for z,r,y in rows],
               lambda i,j:['8F4623','BD6431','F7AF46','E18631'][i%4],'breeches')
        s.body([(.423,.082,.08,-.053,x,'914124'),(.442,.102,.095,-.046,x),
               (.484,.097,.097,-.04,x),(.497,.076,.073,-.04,x,'B45629')],gold,10)
        s.skin('Knee_'+b)
        s.body([(.137,.041,.046,.054,x),(.324,.039,.043,.001,x),
               (.446,.052,.059,-.041,x),(.509,.044,.048,-.048,x)],skin,8)
        s.body([(.142+j*.021,.049+.004*(j==6),.053,.052-.0065*j,x,
                 'D33D30' if k==1 and j%3!=1 else 'FFE4AC') for j in range(7)],ivory,8)
        s.skin('Shoe_'+b)
        s.body([(0,.112,.214,-.054,x),(.024,.121,.226,-.053,x),(.054,.121,.227,-.053,x,'DD9143')],
               sole,10,.66)
        s.body([(.043,.115,.214,-.054,x),(.091,.118,.217,-.058,x,'9D432C'),
               (.131,.109,.191,-.052,x),(.177,.083,.101,.024,x),(.203,.072,.089,.033,x)],
               leather,11,.73)
        for j in range(2):
            tube(s,[(x-.051,-.097+.039*j,.145+.019*j),(x,-.121+.043*j,.153+.02*j),
                    (x+.051,-.097+.039*j,.145+.019*j)],.012,gold,5)
    s.skin('Back')
    s.body([(.801,.206,.167,.05,0),(.856,.192,.172,.051,0),(.999,.158,.143,.021,0),
           (1.162,.19,.162,-.022,0),(1.296,.239,.167,-.079,0),
           (1.349,.192,.146,-.098,0),(1.392,.119,.087,-.116,0)],coat,13,.83)
    s.body([(1.248,.092,.086,-.113,0),(1.329,.087,.093,-.126,0),
            (1.518,.071,.085,-.177,0)],skin,9)
    s.orb((0,-.191,1.204),(.087,.054,.213),wine,8,4)
    for k,b in sides:
        lapel=[(.187,-.065,.822,.028),(.087,-.146,.84,.041),(.048,-.173,1.006,.032),
              (.061,-.224,1.129,.051),(.138,-.208,1.247,.097),(.156,-.177,1.341,.047)]
        s.sweep([(x*k,y,z,w,.043) for x,y,z,w in lapel],cuff,6,(1,0,0))
        tube(s,[(x*k,y-.042,z) for x,y,z,w in lapel],.013,gold,5)
        s.orb((.089*k,-.173,.941),(.023,.026,.027),gold,6,3)
        s.leaf([(k*x,y,z,w,.023) for x,y,z,w in [(.127,-.099,1.393,.025),
            (.107,-.217,1.321,.078),(.053,-.266,1.213,.013)]],(.95*k,.22,.07),band,wine,6)
    # Whistle on a flexible two-strand lanyard.
    s.joint('Whistle',(0,-.246,1.024),(0,-.245,1.138),'Back')
    for k,b in sides:
        s.skin(lambda j:'Back' if j==0 else {'Back':.47,'Whistle':.53} if j==1 else 'Whistle')
        tube(s,[(k*.119,-.196,1.323),(k*.072,-.256,1.186),(k*.014,-.251,1.041)],
             .01,'DB9725',5)
    s.skin('Whistle')
    s.orb((0,-.258,1.008),(.057,.044,.051),gold,9,4,p=.68)
    s.orb((0,-.302,1.018),(.033,.009,.017),'6A372A',6,3,p=.52)
    s.body([(.905,.024,.021,-.251,0),(.923,.028,.025,-.251,0),(.972,.025,.02,-.251,0)],gold,7)
    for k,b in sides:
        s.skin('Arm_'+b)
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in [(.16,-.084,1.295,.077),
                 (.212,-.083,1.292,.102),(.29,-.063,1.197,.084),
                 (.336,-.051,1.052,.085),(.346,-.052,.976,.083)]],coat,9)
        s.skin('Elbow_'+b)
        hold=k==-1
        wrist=(-.435,-.409,1.014) if hold else (.403,-.2,.755)
        s.joint('Wrist_'+b,wrist,V(wrist)+V((0,0,.142 if hold else -.15)),'Elbow_'+b)
        a=V((k*.344,-.052,.998))
        end=V(wrist)
        s.sweep([(*a.lerp(end,t),r,r,col) for t,r,col in
               [(-.14,.073,coat),(.093,.102,coat),(.47,.1,cuff),(.51,.113,gold),
                (.56,.111,cuff),(.794,.125,coat),(.813,.104,wine)]],coat,9,(1,0,0))
        s.orb(a.lerp(end,.626)+V((.098*k,-.036,0)),(.03,.034,.035),gold,6,3)
        tube(s,[a.lerp(end,.64),end],.048,skin,8,(1,0,0))
        s.skin('Wrist_'+b)
        if hold:
            s.orb(wrist,(.077,.071,.097),skin,8,4)
            for i in range(3):
                s.orb((-.443,-.456,.959+.057*i),(.084,.051,.035),skin,7,4,p=.75)
            s.orb((-.365,-.449,1.089),(.046,.044,.074),skin,7,4,(18,-33,0))
        else:
            s.orb((.406,-.222,.696),(.064,.061,.092),skin,7,4)
            for j in range(4):
                x=.358+.032*j
                tube(s,[(x,-.24,.704),(x+.02,-.266,.634),(x+.009,-.296,.562+.015*abs(j-1)),
                    (x,-.341,.59+.015*abs(j-1))],.02,skin,5,(1,0,0))
            s.orb((.351,-.274,.697),(.031,.029,.073),skin,7,3,(-32,14,0))
    s.joint('Paddle',(-.438,-.425,1.021),(-.438,-.425,1.343),'Wrist_R')
    s.skin('Paddle')
    s.body([(z,r,r,-.425,-.438,c) for z,r,c in [(.832,.041,gold),(.851,.055,gold),
            (.883,.041,sole),(1.129,.042,leather),(1.135,.045,gold),(1.173,.039,gold)]],gold,8)
    s.joint('Beacon',(-.438,-.425,1.33),(-.438,-.425,1.51),'Paddle')
    s.skin('Beacon')
    rows=[(.133,.041,leather),(.174,.032,gold),(.191,.021,'CB7124'),(.191,-.021,gold),
          (.173,-.042,'FFBC48'),(.136,-.045,'9F4825'),(.127,-.04,'DC2024'),
          (.108,-.056,'FF3031'),(.057,-.067,'FF5B28'),(.013,-.069,'FF9B38')]
    s.loft([[(-.438+r*cos(tau*i/18),-.425+y,1.33+r*sin(tau*i/18)) for i in range(18)]
            for r,y,c in rows],lambda i,j:rows[j][2],'signal')
    for i in range(6):
        a=tau*i/6
        s.orb((-.438+.157*sin(a),-.469,1.33+.157*cos(a)),(.012,.009,.012),'FFDF8B',5,3)


    # Narrow chin, hooked nose, white locks and a tilted peaked cap.
    s.skin('Head')
    s.body([(1.491,.097,.118,-.223,0,'7F966D'),(1.608,.169,.158,-.207,0),
           (1.695,.205,.191,-.211,0),(1.834,.194,.176,-.189,0),
           (1.937,.137,.144,-.161,0)],skin,12)
    s.orb((0,-.343,1.501),(.092,.061,.092),'341E24',8,4)
    for k,b in sides:
        s.orb((.042*k,-.395,1.537),(.029,.023,.041),ivory,6,3,p=.6)
    s.skin('Jaw')
    s.body([(1.336,.04,.055,-.311,0),(1.394,.074,.081,-.323,0),
           (1.475,.092,.102,-.299,0)],skin,9)
    s.skin('Head')
    for k,b in sides:
        s.orb((k*.204,-.204,1.649),(.057,.065,.09),skin,7,4)
        s.orb((k*.218,-.251,1.647),(.031,.022,.051),'6B815D',6,3)
        for x,y,z,r,d,h,c in [(.102,-.374,1.706,.098,.048,.104,'525547'),
            (.103,-.392,1.706,.076,.044,.089,'FFCC17'),(.071,-.433,1.723,.013,.011,.021,'342333')]:
            s.orb((k*x,y,z),(r,d,h),c,8,4,(3,-k*23,k*16))
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in
                 [(.006,-.421,1.839,.02),(.059,-.425,1.832,.047),
                 (.166,-.38,1.768,.046),(.203,-.348,1.732,.017)]],'254963',7)
        for j in range(4):
            q=.099*j
            s.sweep([(k*(x+.021*(j%2)),y+q,z-.031*j,r,r,c)
                    for x,y,z,r,c in [(.152,-.197,1.87,.064,'8D8694'),
                      (.214,-.189,1.759,.073,hair),(.247,-.155,1.681,.055,'F7EDEA'),
                      (.303,-.13,1.642,.034,'D5CCE0'),(.362,-.147,1.701,.005,hair)]],
                      hair,6)
    s.sweep([(0,y,z,w,d) for y,z,w,d in [(-.361,1.756,.038,.057),(-.443,1.697,.047,.05),
             (-.518,1.633,.071,.069),(-.554,1.555,.056,.055),(-.549,1.503,.026,.032)]],
            'D1D59B',9,(1,0,0))
    s.joint('Cap',(0,-.181,1.829),(0,-.156,2.117),'Head')
    s.skin('Cap')
    cap=[(1.823,.218,-.182,coat),(1.86,.24,-.178,coat),(1.878,.248,-.173,band),
         (1.927,.249,-.169,'AC292E'),(1.949,.25,-.158,'302438'),(2.033,.307,-.162,coat),
         (2.088,.324,-.166,cuff),(2.106,.284,-.162,coat),(2.092,.064,-.164,coat)]
    s.loft([[(r*sin(a),y-r*.887*cos(a),z+.234*r*sin(a)) for a in
            [i*tau/16 for i in range(16)]] for z,r,y,c in cap],lambda i,j:cap[j][3],'cap')
    s.orb((0,-.346,1.872),(.254,.178,.028),coat,12,4,(5,-11,0))
    s.orb((.026,-.426,1.988),(.074,.029,.074),'9A5122',10,4)
    s.orb((.026,-.452,1.988),(.059,.021,.059),gold,9,4)
    for k,b in sides:
        s.orb((k*.221,-.248,1.893+.048*k),(.032,.036,.034),gold,6,3)

def paddle(pose,upper,bend,aim):
    # Solve wrist in the parent frame so the disk keeps facing the viewers.
    def rot(angles):return Euler(tuple(radians(v) for v in angles)).to_matrix()
    pose('Arm_R',*upper)
    pose('Elbow_R',bend)
    wrist=(rot(upper)@rot((bend,0,0))).transposed()@rot(aim)
    pose('Wrist_R',*(a*180/pi for a in wrist.to_euler()))

def grasp(pose,reach,blow):
    # Solve the two rigid links in torso space. Keep the elbow outside the coat.
    shoulder=V((.243,-.082,1.293))
    ab=V((.346,-.052,.996))-shoulder
    bc=V((.403,-.2,.755))-shoulder-ab
    offset=V((.109,-.308,.401))*blow
    pose('Whistle',84*blow,0,0,offset)
    goal=V((0,-.246,1.024))+offset+V((.18,-.072+.035*blow,-.019-.039*blow))
    target=(ab+bc).lerp(goal-shoulder,reach)
    axis=target.normalized()
    initial=(ab+bc).normalized()
    pole=(ab-initial*ab.dot(initial)).normalized().lerp(V((1,.41,-1.3)),reach)
    normal=(pole-axis*pole.dot(axis)).normalized()
    length=min(target.length,ab.length+bc.length-.0001)
    along=(length*length+ab.length_squared-bc.length_squared)/(2*length)
    bend=axis*along+normal*sqrt(max(0,ab.length_squared-along*along))
    upper=ab.rotation_difference(bend)
    lower=bc.rotation_difference(axis*length-bend)
    fingers=V((0,-.078,-.163))
    direction=V((-.154,.031,-.032+.068*blow))
    hand=Quaternion().slerp(fingers.rotation_difference(direction),reach)
    for key,q in [('Arm_L',upper),('Elbow_L',upper.inverted()@lower),('Wrist_L',lower.inverted()@hand)]:
        pose(key,*(a*180/pi for a in q.to_euler()))

def conduct(armature,pose,clip,t,w,ease):
    if clip=='Walk':toe_clearance(armature,t)
    if clip in ('Idle','Walk'):
        step=clip=='Walk'
        pose('Arm_R',4*sin(w),5 if step else 2)
        pose('Elbow_R',-2+4*sin(2*w),-3)
        pose('Wrist_R',2*cos(w),3*sin(w))
        pose('Paddle',-4*sin(w),6*sin(w-.4))
        pose('Cap',2*sin(2*w),3*sin(w))
        pose('Whistle',6*sin(2*w),9*sin(w))
    if clip=='Whistle':
        dip=ease(.01,.19,t)-ease(.19,.42,t)
        lift=ease(.143,.454,t)-ease(.741,.973,t)
        blow=ease(.32,.483,t)-ease(.641,.796,t)
        sway=sin((t-.404)*tau*2.59)*lift
        pose('Back',9*dip-5*lift,6*lift,-7*lift)
        pose('Head',9*blow-6*dip,-4*lift,5*lift)
        paddle(pose,(16*dip-27*lift,46*lift,-48*lift),-57*lift-8*dip,(-7*lift,-33*lift+9*sway,7*lift))
        pose('Paddle',3*lift,6*sway)
        grasp(pose,ease(.016,.313,t)-ease(.799,.99,t),blow)
        pose('Jaw',12*blow)
        pose('Cap',6*dip-5*lift+4*sway)
    if clip=='Attack':
        snap=sin(pi*t)**2
        paddle(pose,(-14*snap,48*snap,-38*snap),6*snap,(-6*snap,-36*snap,-13*snap))
        pose('Cap',9*snap)
    if clip=='Death':
        fall=ease(.055,.833,t)
        pose('Root',-86*fall)
        pose('Arm_R',-33*fall,36*fall)
        pose('Elbow_R',-51*fall)
        pose('Paddle',39*fall,-31*fall)
        pose('Whistle',13*fall,26*fall)
        pose('Cap',-24*fall,22*fall,shift=(.107*fall,0,.071*fall))
conduct.clips={'Whistle':57}

if __name__=='__main__':
    deliver('Sparkcone',sparkcone,plant_motion=ignite)
    deliver('Starleaf',starleaf,plant_motion=toss)
    deliver('Parasol',parasol,plant_motion=shelter)
    deliver('Lungwort',lungwort,plant_motion=nectar)
    deliver('Signalman',signalman,Frame,pose_hook=conduct,post_animate=ground_fall)
