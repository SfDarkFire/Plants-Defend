"""Run in Blender background mode. Rigged aquatic archer and boat carrier for the pool."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *

gold='FFC451'
bronze='CA7028'
aqua='29F9F3'

def dart(s):
    # Faceted water droplet with a refractive, pale core.
    s.sweep([(0,.79,0,.014,.014),(0,.281,0,.019,.019),(0,.183,0,.069,.061,'04C7CF'),
             (0,.153,0,.064,.06,'92FFFD'),(0,0,0,.003,.003,'CEFFFF')],aqua,8,(0,0,1))
    for k in (-1,1):
        tube(s,[(.017*k,.348,.005),(.066*k,.185,.002),(.002*k,.005,.002)],.007,'E4FFFF',4,(0,0,1))

def arrowleaf(s):
    s.joint("Root",(0,0,0),(0,0,.2))
    s.joint("Stem",(0,0,.14),(0,0,.67),"Root")
    s.joint("Hood",(0,0,.647),(0,.07,1.3),"Stem")
    s.joint("Tip",(0,.1,1.18),(0,.285,1.65),"Hood")
    s.joint("Bow",(.22,-.24,.583),(.34,-.621,.583),"Stem")
    s.joint("Pull",(.347,-.24,.583),(.347,-.41,.583),"Bow")
    s.joint("Dart",(.347,-1.03,.583),(.347,-1.18,.583),"Pull")
    for j in range(10):
        a=tau*(j+.5)/10
        r=.772 if j%2==0 else .646
        s.leaf([(r*t*sin(a),r*t*cos(a),z,w,h) for t,z,w,h in
            [(.02,.044,.069,.03),(.384,.185,.203,.072),(.67,.222,.21,.062),
             (.892,.164,.125,.043),(1,.061,.006,.003)]],(cos(a),-sin(a),0),'0B5849','57B957',8)
    s.skin('Stem')
    s.body([(.062,.208,.19,0,0),(.22,.225,.21,0,0),(.489,.107,.116,0,0),(.86,.194,.204,0,0)],'549E33',10)
    for k in (-1,1):
        for j in range(2):
            s.leaf([(k*x,y+j*.34,z+j*.079,w,h) for x,y,z,w,h in
                 [(.025,-.223,.075,.045,.024),(.124,-.178,.341,.133,.079),(.313,-.19,.531,.175,.064),
                  (.474,-.187,.606,.107,.035),(.609,-.183,.61,.006,.003)]],
                 (.35*k,1,-.38),'064638','55B845',8)
    for k in (-1,1):
        for j in range(2):
            s.leaf([(k*x,y+.25*j,z+.28*j,w,h) for x,y,z,w,h in
                [(.086,-.013,.191,.026,.031),(.277,-.016,.402,.176,.066),(.505,-.016,.528,.217,.078),
                 (.734,-.051,.543,.133,.036),(.888,-.111,.494,.005,.004)]],
                (.19*k,1,-.38),'0C5743','8FCA3B' if j else '42B479')
    for j in range(3):
        x=(j-1)*.172; z=.374-.077*abs(j-1);y=-.443+.058*abs(j-1)
        tube(s,[(x*.4,-.17,.085),(x,y,z)],.016,'86BE37',5)
        for i in range(3):
            a=tau*i/3+.28*j
            s.orb((x+.061*sin(a),y,z+.051*cos(a)),(.052,.031,.072),'FFFBE5',7,4,(-21,a*180/pi,0))
        s.orb((x,y-.033,z),(.042,.034,.04),gold,7,4)
    for k in (-1,1):
        s.orb((.554*k,-.191,.558),(.05,.041,.039),'64EDD2',7,4)
        s.orb((.543*k,-.221,.582),(.015,.012,.011),'F6FFFF',6,3)
    s.skin('Hood')
    s.body([(.625,.074,.081,-.074,0,'86B439'),(.704,.246,.243,-.064,0),
            (.817,.36,.33,-.046,0),(.983,.378,.333,-.05,0),
            (1.097,.349,.317,-.035,0),(1.205,.228,.201,.01,0)],'D4ED5A',16,.775)
    for k in (-1,1):
        def eye(x,y,z,w,d,h,c,n=9,m=5):
            s.orb((x*k,y,z),(w,d,h),c,n,m,(-6,-k*24,k*15))
        eye(.153,-.349,.912,.125,.047,.093,ink)
        eye(.153,-.36,.903,.119,.052,.086,ivory)
        eye(.131,-.4,.899,.079,.033,.081,'028B84')
        eye(.119,-.42,.911,.054,.023,.066,ink,8,4)
        eye(.105,-.438,.94,.021,.015,.022,'FFFFFF',6,4)
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in [(.041,-.445,.934,.007),(.11,-.442,.974,.02),(.212,-.401,1.009,.025),(.289,-.345,.999,.008)]],ink,7)
        for x,y,z in [(.216,-.339,.791),(.262,-.304,.799),(.276,-.305,.835)]:
            s.orb((x*k,y,z),(.016,.012,.014),'569336',5,3)
    # Continuous pointed hood. Its turned edge sweeps up over the eyes.
    rings=[(.31,.27,.11,.647,.18,'074538'),(.502,.427,.066,.671,.375,'0B6848'),
           (.582,.555,.025,.729,.374,'9ECD38'),(.574,.544,.024,.774,.356,'51AD35'),
           (.485,.475,.05,1.009,.186,'128453'),(.357,.374,.095,1.23,.09,'139359'),
           (.192,.237,.181,1.467,.032,'37AB45'),(.083,.108,.27,1.595,.01,'72BC37'),
           (.007,.009,.402,1.69,0,'C3E844')]
    def hood(a,j):
        rx,ry,y,z,d,_=rings[j]
        return V((rx*sin(a),y-ry*cos(a),z+d*(max(0,cos(a))**2.5-.16*max(0,cos(7*a)))))
    s.skin(lambda j:'Hood' if j<5 else {'Hood':.6,'Tip':.4} if j==5 else 'Tip')
    s.loft([[hood(tau*i/28,j) for i in range(28)] for j in range(len(rings))],
           lambda i,j:tint(rings[j][-1],.85 if i%4==2 else 1),'mantle')
    s.skin(lambda j:'Hood' if j<2 else {'Hood':.6,'Tip':.4} if j==2 else 'Tip')
    tube(s,[hood(0,j)+V((0,-.007,.006)) for j in range(3,9)],.012,'BFDD3C',6,(1,0,0))
    for k in (-1,1):
        for j in (4,5,6):
            # Keep each branch flush against the same folded surface that deforms beneath it.
            def vein(i):
                weight=clamp(.4*(j-4)+.065*i)
                return {'Hood':1-weight,'Tip':weight}
            s.skin(vein)
            pts=[]
            for i in range(7):
                a=k*tau*i/28
                p=hood(a,j).lerp(hood(a,j+1),.33*sin(i*pi/6))
                p+=V((.004*sin(a),-.004*cos(a),.002))
                r=.009-.001*i
                pts.append((*p,r,r))
            s.sweep(pts,'D0E953',5,(0,0,1))
    s.skin('Hood')
    s.orb((-.089,-.522,1.136),(.138,.042,.041),'E58426',10,4,(0,23,0))
    s.orb((.021,-.557,1.096),(.05,.037,.048),gold,8,5)
    s.orb((.022,-.583,1.099),(.028,.016,.027),bronze,7,4)
    s.skin('Bow')
    s.leaf([(.038,-.131,.434,.049,.051),(.251,-.346,.487,.083,.051),(.348,-.534,.54,.049,.034),(.347,-.661,.583,.041,.039)],(1,0,0),'1D7953','BFD64B',7)
    for k in (-1,1):
        s.skin('Bow')
        s.sweep([(.347,-.667+y,.583+z*k,w,h,c) for y,z,w,h,c in
            [(0,0,.044,.045,'818E22'),(.007,.112,.059,.053,'9FC930'),(.078,.209,.061,.051,'C7E743'),
             (.174,.27,.048,.045,'C0E046'),(.236,.252,.038,.033,'88B831'),(.251,.205,.029,.026,'71AA29'),
             (.216,.184,.023,.018,'A3CC34'),(.19,.209,.007,.006,'CFEC48')]],lime,9,(1,0,0))
        s.skin(lambda j:'Bow' if j==0 else 'Pull')
        tube(s,[(.347,-.495,.583+.266*k),(.347,-.24,.583)],.011,'FFAA36',6,(1,0,0))
        s.skin('Bow')
        s.body([(.583+k*h,r,r,-.667,.347,c) for h,r,c in [(.009,.058,bronze),(.023,.063,gold),(.042,.059,bronze)]],gold,10)
    s.skin('Pull')
    s.orb((.347,-.229,.583),(.066,.065,.062),'B8DB39',10,5)
    first=len(s.v)
    s.skin('Dart')
    dart(s)
    for i in range(first,len(s.v)):
        s.v[i]=V(s.v[i])+V((.347,-1.03,.583))

def shoot(name,pose,clip,t,w,smooth):
    if clip=='Idle':
        pose("Stem",1.3*sin(w),2.3*sin(w),shift=(0,0,.026*sin(w)))
        pose("Hood",-1.7*sin(w),-2*sin(w-.4),5*sin(w))
        pose("Tip",4*sin(w-.68))
    elif clip=='Attack':
        load=smooth(0,.35,t)-smooth(.35,.47,t)
        snap=smooth(.35,.47,t)-smooth(.47,.74,t)
        pose("Stem",-6*load+7*snap,shift=(0,.044*load,-.018*load))
        pose("Hood",7*load-8*snap,0,10*load)
        pose("Tip",9*snap-4*load)
        pose("Bow",6*load-7*snap,shift=(0,-.113*load,0))
        pose("Pull",shift=(0,.178*load-.166*snap,0))
        pose("Dart",scale=(1-.999*(smooth(.428,.476,t)-smooth(.757,.99,t)),)*3)
    else:
        wilt=smooth(.07,.84,t)
        pose("Stem",32*wilt,-51*wilt)
        pose("Hood",38*wilt)
        pose("Root",scale=(1-.988*smooth(.62,1,t),)*3)

class Sailor(Sculpt):
    foundation=True
    def loft(self,loops,pigment,label='form'):
        if self.foundation:
            if self.bone not in ('Head','Jaw'):return
            low=min(p[2] for ring in loops for p in ring)
            if low>=1.918 or label=='leaves':return
            n=len(loops[0]); m=max(5,round(n*.72))
            indices=[round(k*n/m) for k in range(m)]
            if callable(pigment):
                old=pigment
                pigment=lambda i,j:old(indices[i],j)
            loops=[[(row[i][0]*.936,row[i][1],1.548+(row[i][2]-1.548)*1.045) for i in indices] for row in loops]
        super().loft(loops,pigment,label)

def oarsman(s):
    gardener(s)
    s.foundation=False
    skin='A6CEA0'; stripe='15868B'; linen='FFF2C9'; belt='924729'; navy='243955'; red='ED5535'
    s.skin('Head')
    # Tilt the entire boater, with a folded up straw brim and a contrasting ribbon.
    start=len(s.v)
    s.body([(1.977,.367,.336,-.196,0,'CA8233'),(1.991,.398,.358,-.196,0),
            (2.024,.396,.354,-.196,0),(2.03,.29,.26,-.196,0,'DD8834'),
            (2.056,.29,.26,-.196,0,red),(2.124,.288,.253,-.196,0,'BA3426'),
            (2.135,.285,.248,-.196,0),(2.172,.28,.245,-.196,0,'EBA13C'),
            (2.222,.268,.237,-.196,0),(2.238,.233,.21,-.196,0)],'FFD570',16)
    q=Euler((-.082,-.137,.035)).to_matrix();pivot=V((0,-.196,2.01))
    for i in range(start,len(s.v)): s.v[i]=q@(V(s.v[i])-pivot)+pivot+V((0,0,.026))
    for k in (-1,1):
        for j in range(2):
            s.sweep([(x*k,y+j*.128,z-j*.04,w,h) for x,y,z,w,h in [(.15,-.274,1.98,.047,.039),
               (.237,-.254,1.951,.069,.073),(.266,-.215,1.882,.06,.054),
               (.335,-.175,1.85,.035,.038),(.387,-.186,1.9,.005,.006)]],'17485B',6)
        s.sweep([(k*x,y,z,w,w) for x,y,z,w in [(.012,-.441,1.987,.024),(.093,-.479,1.94,.04),
            (.193,-.443,1.901,.036),(.231,-.382,1.896,.008)]],'245769',6)
    s.skin("Back")
    s.body([(1.287,.092,.102,-.087,0),(1.54,.088,.088,-.21,0)],skin,8)
    profile=[(.784,.202,.17,.052),(.941,.201,.166,.018),(1.08,.187,.158,-.009),
             (1.286,.239,.167,-.073),(1.333,.203,.146,-.091),(1.365,.116,.127,-.11)]
    def suit(z,c):
        for (lo,r,d,y),(hi,R,D,Y) in zip(profile,profile[1:]):
            if z<=hi:
                t=(z-lo)/(hi-lo)
                return (z,r+(R-r)*t,d+(D-d)*t,y+(Y-y)*t,0,c)
    rings=[]
    for i in range(8):
        col=stripe if i%2 else linen
        rings.extend([suit(.79+i*.071,col),suit(.86+i*.071,col)])
    s.body(rings+[suit(1.365,linen)],linen,12,.87)
    for k,side in ((1,'L'),(-1,'R')):
        s.skin(lambda j:'Pelvis' if j in (0,7) else {'Back':.69,'Pelvis':.31} if j in (1,6) else 'Back')
        s.sweep([(x*k,y,z,.015,.037) for x,y,z in [(.275,-.48,.961),(.188,-.313,1.156),
            (.155,-.23,1.314),(.152,-.128,1.373),(.152,-.025,1.356),(.156,.097,1.231),(.22,.312,1.098),(.325,.561,.902)]],belt,6)
        s.skin('Pelvis')
        s.orb((.225*k,-.412,1.049),(.054,.018,.04),gold,6,3,(29,0,0),.53)
        thigh='Thigh_'+side; shin='Knee_'+side; boot='Shoe_'+side
        s.skin(lambda j:shin if j<2 else {shin:.47,thigh:.53} if j==2 else thigh)
        s.body([(.296,.078,.079,.003,k*.15),(.371,.074,.08,-.013,k*.15),(.5,.085,.089,-.05,k*.153),
                (.627,.085,.091,.012,k*.149),(.823,.093,.122,.07,k*.129)],navy,8)
        s.skin(shin)
        s.body([(.127,.049,.044,.054,k*.15),(.344,.058,.056,-.004,k*.15)],skin,7)
        s.body([(.278,.098,.099,.009,k*.15),(.298,.107,.108,.009,k*.15),
                (.373,.104,.104,-.015,k*.151,'5F7794')],'465A76',8,.8)
        s.skin(boot)
        x=.154*k
        s.body([(.004,.121,.211,-.025,x,'AF7539'),(.022,.126,.216,-.025,x),
                (.059,.124,.213,-.026,x),(.064,.12,.207,-.028,x,navy),
                (.105,.122,.206,-.024,x,navy),(.135,.105,.163,-.009,x,navy),
                (.174,.083,.103,.039,x,navy),(.186,.079,.089,.036,x)],linen,10,.72)
        for i in (-1,1):
            tube(s,[(x+.066*i,-.096,.154),(x-.065*i,-.145,.136)],.012,linen,5)
        arm='Arm_'+side;fore='Elbow_'+side;hand='Wrist_'+side
        shoulder=(.208*k,-.075,1.294); elbow=(.365*k,-.067,1.094)
        wrist=(.558*k,-.243,.926) if k<0 else (.383,-.39,1)
        s.joint(arm,shoulder,elbow,'Back')
        s.joint(fore,elbow,wrist,arm)
        s.joint(hand,wrist,(wrist[0],wrist[1],wrist[2]-.099),fore)
        s.skin(arm)
        s.sweep([(*V(shoulder).lerp(V(elbow),t),r,r,c) for t,r,c in
           [(-.174,.051,linen),(.1,.092,linen),(.19,.097,stripe),(.42,.091,stripe),
            (.46,.089,linen),(.709,.093,linen),(.756,.1,'E8C994'),(.885,.102,linen)]],linen,8)
        s.skin(fore)
        s.sweep([(*V(elbow).lerp(V(wrist),t),r,r) for t,r in
                [(-.196,.061),(.07,.063),(.333,.068),(.89,.043),(1,.063)]],skin,7)
        s.skin(hand)
        x,y,z=wrist
        s.orb(wrist,(.079,.077,.089),skin,8,4,p=.74)
        for j in range(3):
            s.orb((x,y-.053,z+(j-1)*.042),(.065,.044,.029),skin,6,3,p=.78)
        s.orb((x-.06*k,y-.04,z+.04),(.033,.043,.039),skin,6,3)
    s.skin('Wrist_R')
    x=-.566;y=-.281
    s.body([(.26,.033,.031,y,x),(.45,.034,.029,y,x),(.481,.027,.028,y,x,bronze),
           (1.104,.026,.026,y,x),(1.123,.041,.039,y,x)],'AF572A',7)
    s.orb((x,y,1.116),(.098,.047,.046),'F9AE48',8,4)
    s.body([(z,r,.019,y,x,c) for z,r,c in [(.02,.104,red),(.05,.127,red),(.128,.127,red),
            (.133,.127,linen),(.169,.127,linen),(.174,.127,red),(.20,.127,red),
            (.206,.127,linen),(.24,.124,linen),(.246,.124,red),(.35,.114,red),(.464,.035,'EF8640')]],red,8,.64)
    s.skin('Pelvis')
    # A continuous pinched bow, lapped planks and a hollow gunwale.
    profile=[(.533,.59,'67311C'),(.577,.746,'B5622D'),(.637,.827,'DC843A'),(.641,.806,'824020'),
            (.731,.925,'E89544'),(.74,.906,'874025'),(.827,.983,'FBA147'),(.835,.984,'794125'),
            (.846,1,'10A599'),(.926,1.023,'2FD2BD'),(.935,1.039,'CF6B22'),(.955,1.04,'FFBD54'),
            (.959,.907,'FFCD75'),(.882,.872,'934223'),(.79,.762,'6D3926')]
    def hull(a,r,z):
        return (.476*r*sin(a)*(1-.79*max(0,cos(a))**4),.065-.752*r*cos(a),z+.083*max(0,cos(a))**6)
    s.loft([[hull(i*tau/20,r,z) for i in range(20)] for z,r,c in profile],lambda i,j:profile[j][2],'hull')
    s.sweep([(0,.064-.754*r,z+.083,.031,.023) for z,r,c in profile[::3]],'EB993E',6,(1,0,0))
    for k in (-1,1):
        for i in range(1,10,2):
            s.orb(hull(k*i*tau/20,1.017,.892),(.022,.022,.021),gold,6,3)

def stroke(rig,pose,clip,t,w,smooth):
    # The paddle is rigidly attached to the right fist.
    pose('Arm_L')
    pose('Elbow_L')
    pose('Wrist_L')
    pose('Wrist_R')
    if clip in ('Climb','Descend'):
        for bone in ('Root','Back','Head','Pelvis','Thigh_L','Thigh_R','Knee_L','Knee_R','Jaw'):
            pose(bone)
        direction=1 if clip=='Climb' else -1
        height=.582+.01*cos(w*2)
        pose('Pelvis',shift=(.026*sin(w),0,height-.757))
        pose('Back',10*direction,3*sin(w),6*cos(w))
        pose('Head',-16*direction)
        # One cycle spans two rungs. Solve knee flexion from the planted foot.
        for k,side in ((1,'L'),(-1,'R')):
            u=(t+(0 if k==1 else .5))%1
            swing=clamp(2*u-1)
            offset=2*u-.5-2*smooth(0,1,swing)
            ay=.24*offset-.022
            az=height-.159+.27*direction*offset-.052*sin(pi*swing)**2
            d=sqrt(ay*ay+az*az)
            a=sqrt(.119**2+.258**2); b=sqrt(.097**2+.338**2)
            def angle(a,b,c):
                return acos(max(-1,min(1,(a*a+b*b-c*c)/(2*a*b))))
            thigh=atan2(ay,az)-angle(d,a,b)-atan2(-.119,.258)
            shin=pi-angle(a,b,d)-atan2(.097,.338)+atan2(-.119,.258)
            pose('Thigh_'+side,thigh*180/pi)
            pose('Knee_'+side,shin*180/pi)
            pose('Shoe_'+side,-(thigh+shin)*180/pi)
        pose('Arm_R',2+8*cos(w),18)
        pose('Elbow_R',0,4)
        pose('Arm_L',-21+19*cos(w),-20)
    elif clip=='Row':
        for b in rig.pose.bones:pose(b.name)
        pose('Back',6*sin(w),-6,9*cos(w))
        pose('Head',-5*sin(w),4,-8*cos(w))
        recover=max(0,-sin(w))
        pose('Arm_R',-13*cos(w),11)
        pose('Elbow_R',-17-7*cos(w),5+8*recover)
        pose('Wrist_R',17-26*cos(w),7+53*recover)
        pose('Arm_L',-3*sin(w))
        pose('Jaw',7+6*sin(w))
    elif clip=='Attack':
        reach=smooth(.23,.48,t)-smooth(.56,.99,t)
        pose("Arm_R",-55*reach,11)
        pose("Arm_L",-24*reach,-22*reach)
        pose("Elbow_R",-10*reach)
    elif clip=='Walk':
        pose("Arm_R",6*sin(w),7)
        pose("Elbow_R")
        pose("Arm_L",6*cos(w))
    elif clip=='Idle':
        pose("Arm_R",2*sin(w),3)
        pose("Elbow_R")
    else:
        pose('Root',-82*smooth(.06,.9,t),shift=(0,0,.68*smooth(.22,.85,t)))

stroke.clips={'Climb':24,'Descend':24,'Row':36}

if __name__=="__main__":
    deliver('Arrowleaf',arrowleaf,plant_motion=shoot)
    deliver('Oarsman',oarsman,Sailor,pose_hook=stroke)
