"""Blender background authoring for the two remaining backyard enemies."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from PoolPair import Sailor, stroke
from DayCast import *

skin='9DCF9E'
navy='204553'
sea='2C6473'
blue='5296B3'
orange='EF5A14'
amber='EE9B16'
clay='B9582A'
belt='673728'
brass='F59937'
chrome='FBD66B'

class Crew(Sailor):
    def loft(self,loops,pigment,label='form'):
        if self.foundation:
            if self.diver or self.bone not in ('Head','Jaw') or label=='whiskers':return
            low=min(v[2] for row in loops for v in row)
            if label=='tube' and low>1.58 and low<1.649:return
            if label=='tube' and low>1.693 and max(v[2] for row in loops for v in row)<1.86:return
        super().loft(loops,pigment,label)

def port(s,x,y,z,r,axis,c,steps=12):
    s.sweep([(x+axis[0]*h,y+axis[1]*h,z+axis[2]*h,w,w,p) for h,w,p in c],r,steps,(0,0,1))

def suit(s,diver):
    s.diver=diver
    gardener(s)
    s.foundation=False
    cloth=amber if diver else navy
    glove=sea if diver else orange
    s.skin('Pelvis')
    s.body([(.675,.211,.144,.069,0),(.754,.274,.196,.067,0),(.939,.244,.193,.034,0)],cloth,10,.74)
    s.skin('Back')
    s.body([(.875,.231,.182,.053,0),(.988,.227,.186,.035,0),(1.205,.272,.2,-.038,0),
            (1.317,.277,.189,-.071,0),(1.367,.137,.11,-.103,0)],amber if diver else blue,12,.76)
    s.body([(1.28,.134,.126,-.079,0),(1.52,.121,.121,-.211,0)],skin,8)
    if not diver:
        s.body([(.9,.248,.197,.028,0),(1.133,.268,.209,-.018,0),(1.192,.254,.215,-.04,0,sea)],navy,10,.78)
        s.orb((0,-.213,1.083),(.124,.032,.082),sea,8,4,p=.49)
        s.orb((0,-.237,1.131),(.128,.018,.02),blue,6,3,p=.45)
    s.skin('Pelvis')
    s.body([(.841,.269,.211,.042,0),(.936,.261,.209,.033,0)],belt,12,.77)
    s.orb((0,-.18,.897),(.103,.024,.075),brass,8,4,p=.41)
    s.orb((0,-.202,.896),(.065,.016,.045),belt,7,3,p=.46)
    for k,id in ((1,'L'),(-1,'R')):
        s.skin('Back')
        s.sweep([(k*x,y,z,.023,.042) for x,y,z in [(.178,-.167,.902),(.137,-.226,1.136),
              (.191,-.255,1.3),(.17,-.109,1.375),(.16,.047,1.331),(.154,.151,1.116),(.156,.207,.909)]],
              belt if diver else '183645',6)
        s.orb((k*.157,-.262,1.185),(.057,.025,.052),brass,6,4,(0,11*k,0),.38)
        s.orb((k*.157,-.28,1.185),(.038,.013,.028),belt,6,3,p=.38)
        arm='Arm_'+id;fore='Elbow_'+id;hand='Wrist_'+id
        knee='Knee_'+id;thigh='Thigh_'+id
        raised=k==1 and not diver
        elbow=V((.377*k,-.06,1.016))
        wrist=V((.462,-.392,1.105) if raised else (.429*k,-.199,.754))
        s.joint(arm,(.234*k,-.09,1.298),elbow,'Back')
        s.joint(fore,elbow,wrist,arm)
        s.joint(hand,wrist,wrist+V((0,-.038,-.131)),fore)
        s.skin(arm)
        s.sweep([(.174*k,-.094,1.315,.071,.061),(.257*k,-.087,1.305,.129,.117),
                 (.306*k,-.067,1.203,.123,.119),(.342*k,-.062,1.11,.114,.101),
                 (.364*k,-.06,1.07,.116,.113,'FFD65B' if diver else 'A6D8D6')],amber if diver else blue,8)
        s.skin(lambda j:arm if j==0 else {arm:.4,fore:.6} if j==1 else fore)
        s.sweep([(.334*k,-.061,1.153,.086,.084),(*elbow,.092,.091),(*elbow.lerp(wrist,.54),.081,.075)],
                amber if diver else skin,7)
        s.skin(fore)
        s.sweep([(*elbow.lerp(wrist,t),r,r,c) for t,r,c in [(.34,.095,glove),(.403,.104,glove),
                (.467,.101,'428291' if diver else 'FF913E'),(.546,.087,glove),(.955,.07,glove)]],glove,8,(1,0,0))
        s.skin(hand)
        x,y,z=wrist
        s.orb((x,y-.025,z-.042),(.102,.087,.113),glove,8,5,p=.72)
        for i in (-1,0,1):
            if raised:s.orb((x,y-.096,z-.055+i*.053),(.084,.041,.035),orange,6,3,p=.75)
            else:s.orb((x+.056*i,y-.063,z-.134+.013*abs(i)),(.036,.054,.084),glove,6,4,(-21,0,0))
        s.orb((x-.079*k,y-.092,z-.049),(.036,.043,.063),glove,6,3)
        s.skin(lambda j:knee if j<2 else {knee:.48,thigh:.52} if j==2 else thigh)
        s.body([(.291,.112,.099,.016,k*.151),(.369,.128,.133,0,k*.151),
                (.496,.123,.131,-.049,k*.152),(.652,.122,.128,.017,k*.142),
                (.783,.123,.133,.067,k*.136)],cloth,9,.78)
        if diver:
            s.skin(thigh)
            s.orb((.158*k,-.125,.663),(.099,.041,.083),'FFAE23',7,4,p=.48)
            s.orb((.159*k,-.157,.686),(.022,.015,.022),belt,6,3)
        s.skin(knee)
        s.body([(.149,.101,.112,.051,.151*k),(.316,.127,.134,.003,.151*k),
              (.332,.135,.141,.002,.151*k,brass if diver else ivory),(.362,.131,.139,-.004,.151*k)],'243344' if diver else orange,8,.82)
        s.skin('Shoe_'+id)
        x=k*.158
        s.body([(.002,.144,.226,-.025,x,ink),(.045,.147,.228,-.025,x,'723F27'),
               (.067,.143,.221,-.025,x,brass),(.092,.141,.219,-.024,x),(.153,.131,.191,-.006,x),
               (.192,.112,.149,.017,x),(.222,.103,.119,.039,x)],'253C52' if diver else orange,10,.68)
    s.skin('Head')

def diver(s):
    suit(s,True)
    # Enclosed copper bonnet with pressure collar, side ports and a lifting eye.
    s.skin('Back')
    s.body([(1.248,.242,.195,-.074,0,belt),(1.311,.331,.274,-.091,0),(1.372,.323,.269,-.114,0,brass),
            (1.423,.261,.221,-.121,0)],clay,14)
    s.body([(.763,.159,.124,.301,0,'163B3F'),(.829,.198,.162,.301,0),(1.228,.199,.159,.205,0),
            (1.333,.161,.129,.176,0),(1.376,.051,.061,.159,0,brass)],'258786',12)
    for z in (.854,1.153):
        y=.301-.23*(z-.854)
        s.body([(z,.207,.169,y,0),(z+.066,.208,.169,y-.014,0)],belt,10)
    s.skin(lambda j:'Back' if j<2 else 'Head' if j>4 else {'Back':.46,'Head':.54})
    s.sweep([(0,y,z,r,r) for y,z,r in [(.296,1.233,.053),(.37,1.309,.065),(.404,1.458,.048),
            (.382,1.574,.065),(.33,1.633,.052),(.239,1.681,.063),(.102,1.708,.061)]],ink,8,(1,0,0))
    s.skin('Head')
    s.body([(1.331,.17,.17,-.132,0,belt),(1.421,.298,.256,-.148,0),(1.567,.342,.314,-.168,0),
            (1.882,.339,.312,-.158,0),(2.047,.287,.269,-.142,0),(2.146,.174,.159,-.118,0),
            (2.183,.089,.092,-.11,0,brass)],'B96336',18)
    tube(s,[(.071*sin(i*tau/10),-.11,2.233+.078*cos(i*tau/10)) for i in range(11)],.024,brass,6)
    for k in (-1,1):
        port(s,k*.285,-.168,1.757,clay,(k,0,0),[(0,.152,belt),(.076,.165,clay),(.117,.159,brass),(.123,.127,ink)])
        for j in range(-1,2):
            tube(s,[(k*.413,-.168+.058*j,1.641),(k*.413,-.168+.058*j,1.876)],.011,brass,5,(1,0,0))
        tube(s,[(k*.415,-.297,1.757),(k*.415,-.041,1.757)],.012,brass,6,(1,0,0))
    port(s,0,-.354,1.727,clay,(0,-1,0),[(0,.306,belt),(.131,.313,clay),(.158,.307,brass),
        (.175,.281,'8D492B'),(.177,.253,ink)],20)
    for i in range(10):
        a=i*tau/10
        s.orb((.285*sin(a),-.529,1.727+.284*cos(a)),(.021,.017,.024),chrome,6,3)
    s.orb((0,-.503,1.732),(.225,.078,.238),skin,14,7)
    for k in (-1,1):
        s.orb((.091*k,-.573,1.783),(.086,.033,.081),ink,8,5)
        s.orb((.091*k,-.597,1.785),(.058,.024,.054),'FFCA26',8,4)
        s.orb((.092*k,-.617,1.781),(.013,.009,.021),ink,6,3)
        s.orb((.092*k,-.614,1.842),(.104,.032,.039),sea,8,4,(0,24*k,0))
    s.skin('Jaw')
    s.orb((0,-.581,1.618),(.109,.033,.056),ink,9,4)
    for k in (-1,1):
        s.orb((.038*k,-.611,1.62),(.029,.013,.031),ivory,6,3,p=.56)
    s.skin('Head')
    s.orb((0,-.603,1.712),(.05,.057,.091),'BBDA94',9,5,(-22,0,0))
    for j in range(7):
        a=(j-3)*.286
        s.orb((.199*sin(a),-.19-.21*cos(a),2.067+.023*sin(j*4)),(.035,.019,.027),'347B71',6,3)

def skimmer(s):
    suit(s,False)
    s.skin('Head')
    # Peaked visor below swept, salt-stiff hair. Broad sideburns clear the jaw.
    s.body([(1.919,.244,.203,-.184,0),(2.02,.252,.225,-.193,0),
            (2.117,.221,.209,-.166,0),(2.16,.124,.116,-.151,0)],navy,11)
    for k in (-1,1):
        s.sweep([(x*k,y,z,w,h) for x,y,z,w,h in [(.236,-.253,1.832,.038,.058),(.203,-.335,1.727,.05,.058),
                (.191,-.363,1.607,.062,.063),(.219,-.371,1.501,.057,.044),(.262,-.343,1.459,.006,.007)]],navy,7)
        s.orb((.111*k,-.455,1.939),(.118,.032,.048),navy,8,4,(0,23*k,0),.74)
    for i in range(5):
        h=.04*sin(i*.88)
        s.sweep([(x+(i-2)*.076,-.251+y+.015*i,z+h,r,r) for x,y,z,r in
            [(-.019,0,2.044,.054),(-.021,-.011,2.111,.087),(.045,.012,2.201,.083),
             (.121,.061,2.223,.049),(.147,.101,2.298,.006)]],sea if i%2 else navy,7)
    s.body([(1.971,.251,.237,-.185,0),(2.046,.272,.246,-.194,0),(2.086,.242,.215,-.194,0,brass)],orange,12)
    s.orb((0,-.389,2.038),(.295,.194,.039),orange,14,4,(-3,0,0))
    s.orb((0,-.478,2.028),(.254,.111,.022),'FFAC32',12,3,(-2,0,0))
    s.skin('Pelvis')
    for j in range(2):
        a=.032*j
        tube(s,[(-.241+a+.064*sin(i*tau/10),-.152-a,.78+.109*cos(i*tau/10)) for i in range(11)],.014,'FFCD7B',5)
    # The hoop and hand stay in place if the woven bag tears.
    s.skin('Wrist_L')
    x=.474;y=-.445
    s.body([(z,r,r,y,x,c) for z,r,c in [(.393,.041,orange),(.491,.039,orange),(.51,.024,steel),
            (1.277,.026,steel),(1.282,.041,orange),(1.39,.046,orange)]],steel,8)
    def hoop(w,h):
        return [(x+signed(sin(i*tau/16),.49)*w,y,1.706+signed(cos(i*tau/16),.49)*h) for i in range(17)]
    tube(s,hoop(.239,.352),.032,orange,7)
    tube(s,hoop(.213,.327),.018,navy,6)
    Tailor.split=len(s.v)
    # Actual open diamond mesh. Trim strands to the inner edges of the frame.
    for sign in (-1,1):
        for j in range(-7,8):
            b=.074*j
            low=max(-.211,-.33-b)
            high=min(.211,.33-b)
            if high-low<.026:continue
            def line(u):
                return (x+sign*u,y+.142*max(0,1-(u/.211)**2)*max(0,1-((u+b)/.33)**2),1.706+u+b)
            tube(s,[line(low+(high-low)*i/2) for i in range(3)],.009,'164363',3)
    for a,b,c in [(-.07,.121,honey),(.074,-.068,orange)]:
        s.orb((x+a,y+.053,1.706+b),(.064,.021,.099),c,7,4,(0,32,0))
        tube(s,[(x+a-.042,y+.035,1.629+b),(x+a+.052,y+.035,1.779+b)],.007,ivory,5)

steel='859696'
honey='FFAE25'

def dive(rig,pose,clip,t,w,smooth):
    if clip in ('Climb','Descend'):
        stroke(rig,pose,clip,t,w,smooth)
        pose('Arm_R',-22-20*cos(w),12)
    elif clip in ('Dive','Surface','Swim'):
        amount=1 if clip=='Swim' else smooth(0,1,t) if clip=='Dive' else 1-smooth(0,1,t)
        kick=sin(w) if clip=='Swim' else 0
        # The path controls depth. The pose rotates about the hips.
        pose('Pelvis',59*amount)
        pose('Back',12*amount,6*amount*kick)
        pose('Head',-46*amount,0,4*kick)
        for k,id in ((1,'L'),(-1,'R')):
            pose('Thigh_'+id,(17+22*k*kick)*amount)
            pose('Knee_'+id,(16-13*k*kick)*amount)
            pose('Arm_'+id,(-127+21*k*kick)*amount,-33*k*amount)
            pose('Elbow_'+id,(-22+12*k*kick)*amount)
    elif clip=='Death':
        pose('Root',-81*smooth(.05,.81,t),shift=(0,0,.409*smooth(.16,.71,t)))

def sweep_net(rig,pose,clip,t,w,smooth):
    if clip in ('Climb','Descend'):
        stroke(rig,pose,clip,t,w,smooth)
        pose('Arm_R',-21-19*cos(w),17)
        pose('Arm_L',0,-14)
        pose('Wrist_L',-10 if clip=='Climb' else 10,10)
    elif clip=='Catch':
        guard=smooth(.03,.31,t)-smooth(.72,.99,t)
        hit=sin(pi*smooth(.318,.59,t))
        pose('Back',-7*hit,0,-12*guard)
        pose('Arm_L',-39*guard,-8*guard)
        pose('Elbow_L',10*guard)
        pose('Wrist_L',29*guard+19*hit,-28*guard)
        pose('Head',5*hit,0,12*guard)
    elif clip=='Walk':
        pose('Arm_L',5*cos(w),-5)
        pose('Elbow_L',-4*sin(w))
        pose('Wrist_L',-5*cos(w),3)
    elif clip=='Attack':
        pose('Arm_L',-13*sin(pi*t),-26*sin(pi*t))
        pose('Elbow_L')
        pose('Wrist_L',-11*sin(pi*t))
    elif clip=='Death':
        pose('Root',-85*smooth(.06,.83,t),shift=(0,0,.313*smooth(.16,.74,t)))
        pose('Arm_L',0,-26*t)
        pose('Wrist_L',0,-27*t)

dive.clips={'Climb':24,'Descend':24,'Dive':21,'Swim':36,'Surface':21}
sweep_net.clips={'Climb':24,'Descend':24,'Catch':24}
if __name__=='__main__':
    deliver('Diver',diver,Crew,pose_hook=dive)
    deliver('Skimmer',skimmer,Crew,finish=separate,pose_hook=sweep_net)
