"""Night review pair. Run blender --background --factory-startup --python ArtSource/NightPair.py"""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *

def oyster(s, center, width, depth, height, tilt, roll):
    # Offset the ridged underside from the crown. Each ridge fans outward
    # from the same foot, with a colour transition along the rolled lip.
    n=36
    loops=[]
    sections=[
        (.09,0,'FFF4B0'),(.26,.26,'FFE897'),(.47,.52,'FFCB73'),
        (.75,.743,'FFAB53'),(.944,.756,'FF863D'),
        (1,.77,'FF863D'),(1.005,.84,'FFBA71'),(.95,.92,'FF6828'),
        (.77,1.00,'FA471D'),(.5,1.024,'E7411E'),(.19,1.013,'D63A20')]
    q=Euler((radians(tilt),radians(roll),0)).to_matrix()
    for j,(r,z,_) in enumerate(sections):
        ring=[]
        for i in range(n):
            a=tau*i/n
            lip=(.045*cos(3*a+.36)+.026*sin(5*a))*(r**2)
            ridge=(i%2)*.037 if j in (1,2,3,4) else 0
            x=width*(r+lip)*sin(a)
            y=depth*(-(r+lip)*cos(a)+.21*z)
            h=height*(z+lip+ridge+.28*cos(a)*r)+.086*cos(2*a)*r*r
            ring.append(V(center)+q@V((x,y,h)))
        loops.append(ring)
    s.loft(loops,lambda i,j:tint(sections[j][2],.43 if j in (1,2,3,4) and i%2 else 1),'fan')

def spore(s):
    s.joint("Root",(0,0,0),(0,0,.2))
    s.joint("Stem",(0,0,.11),(0,0,.59),"Root")
    s.joint("Fan",(0,.05,.6),(0,.1,1.01),"Stem")
    s.joint("Sling",(0,-.238,.484),(0,-.49,.484),"Stem")
    basal(s,'32783F','BED948',.637)
    s.skin(lambda j:"Root" if j==0 else {"Root":.42,"Stem":.58} if j==1 else "Stem")
    s.body([(.045,.193,.18,0,0,'448861'),(.17,.285,.255,0,0,'83C76E'),
            (.32,.306,.267,0,0,'B3DD8B'),(.503,.305,.278,-.016,0),
            (.615,.305,.278,-.018,0),(.72,.29,.269,.0,0,'A0D195'),
            (.824,.175,.164,.057,0,'DDDC8E')],'CDF6A5',20,.79)
    s.skin("Stem")
    face(s,0,-.264,.644,.942,'138482',1.12)
    for k in (-1,1):
        for x,y,z in [(.208,-.236,.479),(.244,-.209,.508),(.249,-.20,.465)]:
            s.orb((x*k,y,z),(.014,.013,.012),'78B956',6,3)
    s.skin("Fan")
    # Three oyster shelves that climb backwards, giving the plant a crest in profile.
    oyster(s,(.072,-.029,.674),.54,.401,.296,11,8)
    oyster(s,(-.111,.044,.712),.565,.462,.421,19,-13)
    oyster(s,(.004,.137,.752),.51,.515,.607,20,7)
    s.skin("Sling")
    for k in (-1,1):
        s.orb((k*.303,-.137,.491),(.059,.085,.084),'B55325',10,5)
        s.orb((k*.337,-.165,.493),(.036,.073,.069),'FFB958',9,4)
        s.orb((k*.359,-.173,.496),(.026,.046,.048),'C77331',8,4)
    bowl=[]
    for j in range(13):
        a=j/12*2-1
        span=max(.025,1-a*a)
        pc=V((.331*a,-.152-.26*span**.72,.359+.145*a*a))
        bowl.append([pc+V((0,-.159*span**.57*cos(tau*i/12),span**.69*(.064*sin(tau*i/12)+.089*cos(tau*i/12)**2))) for i in range(12)])
    s.loft(bowl,lambda i,j:'C8EB43' if i in (0,6) else '719A29' if i<6 else '48933C','spoon')
    for i in range(3):
        x=(i-1)*.134
        center=(x,-.441+.046*abs(i-1),.501)
        name='Pearl'+str(i)
        s.joint(name,center,(x,center[1],.58),'Sling')
        s.skin(name)
        s.orb(center,(.073,.072,.076),'51FFE0',10,6)
        s.orb((x-.017,center[1]-.061,.538),(.019,.011,.016),'F8FFEE',6,4)

def toss(name,pose,clip,t,w,smooth):
    if clip=='Idle':
        pose("Stem",2.5*sin(w),3*sin(w),shift=(0,0,.016*sin(w)))
        pose("Fan",-2*sin(w-.4),-4.1*sin(w-.5),4*sin(w))
        pose("Sling",4*sin(w+.36))
    elif clip=='Attack':
        load=smooth(0,.14,t)-smooth(.14,.28,t)
        snap=0
        for i in range(3):
            start=.20+.21*i
            snap+=sin(pi*smooth(start-.085,start+.115,t))
            amount=1-.997*(smooth(start-.05,start,t)-smooth(.78,.98,t))
            pose("Pearl"+str(i),scale=(amount,)*3)
        pose("Stem",9*load-7*snap,shift=(0,.041*snap,-.036*load))
        pose("Sling",23*load-28*snap)
        pose("Fan",-6*load+11*snap,-3*snap)
    else:
        tilt=smooth(.08,.78,t)
        pose("Stem",32*tilt,60*tilt,shift=(0,0,-.14*tilt))
        pose("Fan",26*tilt)
        pose("Root",scale=(1-.98*smooth(.6,1,t),)*3)

# Keep the approved facial construction and gait, tailor the coat and hands to the new rig.
class NightTailor(Sculpt):
    foundation=True
    def loft(self,loops,pigment,label='form'):
        if self.foundation:
            if self.bone not in ('Head','Jaw','Wrist_R','Shoe_R','Shoe_L'): return
            z=min(p[2] for ring in loops for p in ring)
            if (self.bone=='Head' and (z>=1.918 or label=='leaves')): return
            if str(self.bone).startswith('Shoe') and label=='orb': return
            if self.bone=='Head':
                loops=[[(p[0]*.967,p[1],1.647+(p[2]-1.647)*1.02) for p in ring] for ring in loops]
            m=len(loops[0])
            indices=[round(k*m/max(4,round(m*.78))) for k in range(max(4,round(m*.78)))]
            loops=[[ring[i] for i in indices] for ring in loops]
            if callable(pigment):
                old=pigment
                pigment=lambda i,j:old(indices[i],j)
        super().loft(loops,pigment,label)

navy='153A56'
edge='235374'
brass='EA9D32'
shine='FFCD63'
leather='793F32'
skin='A4CEA2'
hook='35333A'
def lamplighter(s):
    gardener(s)
    s.foundation=False
    s.skin('Head')
    # Slightly pitched, peaked crown with an enamel peak and a raised brass flame.
    s.body([(1.949,.247,.213,-.201,0,ink),(1.975,.298,.26,-.21,0,brass),
            (2.025,.298,.26,-.21,0),(2.107,.369,.31,-.183,0),
            (2.234,.384,.318,-.23,-.025,edge),(2.247,.38,.315,-.23,-.025,brass),
            (2.266,.333,.274,-.23,-.023),(2.271,.21,.181,-.224,-.023)],navy,14)
    s.orb((0,-.418,1.982),(.312,.218,.032),ink,14,4,(7,0,0))
    s.orb((0,-.499,2.127),(.091,.054,.096),'0B263F',10,5,(15,0,0))
    s.sweep([(.002,-.535,2.073,.014,.022),(-.012,-.549,2.108,.022,.044),
        (.003,-.554,2.148,.023,.032),(.018,-.551,2.173,.017,.017),(.003,-.537,2.21,.004,.004)],brass,7)
    s.sweep([(.0,-.544,2.079,.008,.009),(.0,-.568,2.11,.011,.016),(-.008,-.571,2.14,.003,.004)],shine,6)
    for k in (-1,1):
        s.skin('Head')
        s.orb((k*.275,-.312,2.01),(.021,.027,.029),brass,7,3)
        s.sweep([(k*.11,-.356,1.977,.062,.047),(k*.204,-.33,1.936,.066,.059),
                  (k*.266,-.29,1.911,.061,.054),(k*.319,-.256,1.94,.008,.006)],'255962',7)
        side='L' if k==1 else 'R'
        thigh='Thigh_'+side
        shin='Knee_'+side
        s.skin(lambda j:shin if j<2 else {shin:.47,thigh:.53} if j==2 else thigh)
        s.body([(.192,.059,.059,.027,k*.151),(.317,.063,.071,.003,k*.15),
                (.497,.068,.078,-.05,k*.153),(.599,.074,.078,-.016,k*.15),
                (.779,.088,.096,.07,k*.129)],'16273E',8,.81)
        s.skin(shin)
        s.body([(.255,.12,.134,.02,k*.15),( .306,.124,.13,.018,k*.15),
                (.322,.12,.131,.015,k*.151,brass)],'29495A',8)
    s.skin(lambda j:'Pelvis' if j<3 else {'Back':.6,'Pelvis':.4} if j==3 else 'Back')
    # Long coat, double-breasted with flared hem, weathered welt and high collar.
    s.body([(.535,.304,.265,.035,0,'0E233B'),(.558,.307,.27,.035,0,edge),
        (.697,.265,.219,.055,0),(.875,.208,.18,.042,0),(.982,.175,.162,.026,0),
        (1.185,.201,.174,-.046,0),(1.305,.24,.189,-.087,0),
        (1.35,.203,.146,-.091,0,edge),(1.373,.117,.11,-.114,0)],navy,12,.78)
    s.skin("Back")
    s.body([(1.317,.146,.119,-.107,0),(1.499,.103,.124,-.18,0)],skin,8)
    s.body([(1.296,.119,.133,-.128,0),(1.415,.17,.185,-.103,0),
            (1.497,.216,.213,-.085,0),(1.515,.224,.217,-.082,0,brass)],edge,12,.88)
    for k in (-1,1):
        for z,y in [(1.273,-.247),(1.169,-.207),(1.065,-.16)]:
            s.orb((k*.087,y,z),(.028,.026,.028),brass,6,3)
    s.skin("Pelvis")
    s.body([(.866,.222,.201,.037,0),(.967,.207,.184,.023,0)],leather,12,.78)
    s.orb((0,-.166,.915),(.087,.033,.063),brass,8,4,p=.38)
    s.orb((0,-.193,.916),(.05,.014,.032),leather,7,3,p=.35)
    s.orb((-.218,-.032,.855),(.086,.112,.102),'905033',8,4,p=.53)
    s.orb((-.22,-.045,.902),(.093,.116,.061),'B87444',8,4,p=.43)
    s.orb((-.222,-.164,.887),(.019,.014,.022),brass,6,3)
    for k,side in ((1,'L'),(-1,'R')):
        arm='Arm_'+side
        fore='Elbow_'+side
        wrist='Wrist_'+side
        elbow=(.35,-.087,1.053) if k>0 else (-.346,-.052,.996)
        hand=(.454,-.355,1.24) if k>0 else (-.403,-.2,.755)
        if k>0:
            s.joint(arm,(.213,-.085,1.294),elbow,'Back')
            s.joint(fore,elbow,hand,arm)
            s.joint(wrist,hand,(.498,-.494,1.284),fore)
        s.skin(arm)
        s.sweep([(.176*k,-.087,1.287,.073,.064),(.242*k,-.078,1.28,.102,.097),
                 (.302*k,-.067,1.161,.076,.068),(*elbow,.073,.072)],navy,9,(1,0,0))
        s.skin(fore)
        def ring(t,r,c):
            return (*V(elbow).lerp(V(hand),t),r,r,c)
        s.sweep([ring(-.11,.058,navy),ring(.04,.081,navy),ring(.59,.072,navy),
                 ring(.727,.087,edge),ring(.76,.085,brass),ring(.807,.084,brass),
                 ring(.839,.09,edge),ring(.98,.097,navy)],navy,8,(1,0,0))
    s.skin('Wrist_L')
    s.orb((.48,-.41,1.269),(.088,.089,.092),skin,8,5,p=.78)
    for i in range(3):
        s.orb((.464,-.478,1.224+.045*i),(.061,.047,.03),skin,7,3,(0,10,7),.68)
    s.orb((.427,-.469,1.308),(.036,.054,.04),skin,7,4)
    grip=(.67,-.595,1.271)
    tube(s,[(.454,-.38,1.088),(.486,-.43,1.26),(.511,-.464,1.366),
            (.55,-.499,1.436),(.606,-.548,1.449),(.664,-.59,1.417),
            (.692,-.613,1.346),(.688,-.609,1.295),grip,(.644,-.576,1.30)],.019,hook,7,(1,1,0))
    s.orb((.454,-.38,1.088),(.027,.027,.028),brass,6,3)
    s.joint("Lantern",grip,(grip[0],grip[1],.91),"Wrist_L")
    s.skin("Lantern")
    x,y,z=grip
    tube(s,[(x+.049*cos(j*tau/10),y,1.242+.05*sin(j*tau/10)) for j in range(11)],.012,brass,5)
    def shade(rings):
        s.body([(h,r,r,y,x,col) for h,r,col in rings],copper,8)
    shade([(1.013,.16,hook),(1.028,.168,brass),(1.048,.163,shine),(1.06,.143,leather),
           (1.139,.063,copper),(1.151,.075,brass),(1.168,.069,shine),(1.18,.042,leather),(1.213,.029,brass)])
    shade([(.675,.01,brass),(.713,.038,leather),(.73,.042,copper),(.777,.114,copper),
           (.79,.128,brass),(.812,.121,shine),(.821,.103,leather)])
    for i in range(8):
        a=tau*i/8
        tube(s,[(x+r*sin(a),y-r*cos(a),h) for r,h in [(.106,.806),(.149,1.026)]],.013,'79422E',5)
    NightTailor.glass=len(s.v)
    shade([(.801,.097,'18949E'),(.88,.114,'28FFE2'),(.982,.136,'89FFEF'),(1.026,.144,'10B8CC')])
    for point,weights in zip(s.v,s.w):
        tags=[weights] if isinstance(weights,str) else weights.keys()
        if any(tag.startswith(('Thigh_','Knee_','Shoe_')) for tag in tags):
            assert point[2] < .85, ('Leg influence outside trousers', point)

def glass(obj):
    Tailor.split=NightTailor.glass
    separate(obj)
    bpy.data.objects['Plates'].name='Glass'

def hook_pose(rig,pose,clip,t,w,smooth):
    # The left hand supports a freely hanging lantern. Counter the chain's tilt
    # in armature space so the lantern swings from its bail instead of the shoulder.
    if clip=='Walk':
        pose("Arm_L",6*cos(w),-4,2*cos(w))
        pose("Elbow_L",3*sin(w))
        swing=12*sin(w-.58)
    elif clip=='Attack':
        reach=smooth(.2,.48,t)-smooth(.56,.99,t)
        pose("Arm_L",-31*reach,-22*reach)
        pose("Elbow_L",4*reach)
        swing=-18*sin(2*pi*t)
    elif clip=='Death':
        pose("Arm_L",-31*sin(pi*t),-22*t)
        swing=19*sin(pi*t)
    else:
        swing=4*sin(w)
    pose("Wrist_L")
    lamp=rig.pose.bones['Lantern']
    delta=Quaternion()
    for b in reversed(lamp.parent_recursive):
        base=b.bone.matrix_local.to_quaternion()
        delta=delta @ base @ b.rotation_quaternion @ base.inverted()
    base=lamp.bone.matrix_local.to_quaternion()
    target=Euler((radians(swing),radians(4*sin(w)),0)).to_quaternion()
    lamp.rotation_quaternion=base.inverted() @ delta.inverted() @ target @ base

if __name__=="__main__":
    deliver('Spore',spore,plant_motion=toss)
    deliver('Lamplighter',lamplighter,NightTailor,finish=glass,pose_hook=hook_pose)
