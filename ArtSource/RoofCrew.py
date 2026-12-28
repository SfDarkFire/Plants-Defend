"""Roof crew. Generate in an isolated background Blender process."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from MistPair import Frame
from MistCrew import foundation, toe_clearance, arm, sides, hair, lock, skin, gold, brass, boot

soot='282332'
plum='562D4C'
rust='BF3528'
red='FF5432'
iron='282A35'
copper='C66726'

class Tailcoat(Frame):
    # Reuse the light walker's skeleton and expression, tailoring its sleeves and breeches.
    def loft(self,loops,pigment,label='form'):
        if getattr(self,'dressed',False) or self.bones_only:
            return super().loft(loops,pigment,label)
        part=self.bone.split('_')[0]
        if part=='Shoe':return
        if part in ('Arm','Elbow','Knee','Thigh'):
            palette={'Arm':[plum,'683F5B',plum,soot],'Thigh':[soot,'433745',soot,soot],
                     'Knee':[rust,red,rust,soot,'503F46',soot,soot],
                     'Elbow':[plum,'673351',plum,soot,'633550']}
            pigment=lambda i,j:palette[part][j]
        super().loft(loops,pigment,label)

def sweep(s):
    foundation(s,False)
    for k,b in sides:arm(s,k,b,False)
    s.dressed=True
    for k,b in sides:
        x=.15*k
        s.skin('Shoe_'+b)
        s.body([(.044,.094,.169,-.041,x,'321C25'),(.072,.103,.182,-.034,x),
               (.134,.105,.168,-.034,x),(.166,.079,.081,.041,x),
               (.212,.082,.084,.048,x,'453441'),(.227,.085,.089,.048,x)],soot,9,.62)
        # Curled brass runners. The long flat section starts at ground level.
        s.sweep([(x,y,z,.048,r,c) for y,z,r,c in [(.151,.04,.031,brass),(.104,.025,.025,gold),
                 (-.172,.025,.025,brass),(-.234,.043,.027,gold),(-.276,.082,.026,brass),
                 (-.279,.146,.02,gold),(-.249,.191,.011,'FFDC70')]],brass,7,(1,0,0))
        s.orb((x,-.049,.168),(.041,.019,.027),gold,6,3,(28,0,0),.48)
        s.skin('Elbow_'+b)
        s.orb((k*.409,-.199,.811),(.029,.023,.032),gold,5,2,p=.46)
        s.skin('Thigh_'+b)
        if k<0:s.orb((x,-.119,.61),(.041,.014,.063),'AD733E',7,3,(-19,-11,0),.39)
    s.skin('Pelvis')
    s.orb((0,.042,.766),(.191,.126,.112),soot,9,5,p=.7)
    s.skin('Back')
    s.body([(.71,.207,.142,.042,0),(.828,.183,.127,.039,0),(.982,.142,.124,.016,0),
            (1.187,.173,.158,-.043,0),(1.282,.197,.157,-.063,0),(1.329,.109,.115,-.098,0)],plum,10)
    s.body([(.714,.039,.037,-.102,0),(.797,.111,.056,-.086,0),(.953,.083,.061,-.092,0),
            (1.19,.079,.049,-.182,0),(1.302,.122,.061,-.16,0)],'CF994F',8,.6)
    for k,b in sides:
        for j in range(3):
            s.orb((.134*k,-.091-j*j*.012,.83+.118*j),(.026,.023,.027),gold,6,3)
        s.sweep([(x*k,y,z,w,.03) for x,y,z,w in [(.17,-.135,1.314,.062),
                 (.136,-.212,1.253,.058),(.039,-.214,1.118,.041),(.008,-.15,1.008,.007)]],
                 '89506A',7,(1,0,0))
    tube(s,[(-.201,.041,.849),(.161,-.215,1.234),(.207,-.136,1.319)],.037,'743F2B',7)
    s.orb((.086,-.191,1.141),(.059,.021,.071),gold,8,4,(-21,45,0),.43)
    s.joint('Tails',(0,.112,.944),(0,.22,.547),'Back')
    s.skin('Tails')
    for k,b in sides:
        s.sweep([(k*x,y,z,w,d) for x,y,z,w,d in [(.078,.06,.979,.081,.077),
               (.112,.148,.749,.103,.06),(.153,.206,.518,.095,.037),(.202,.231,.346,.012,.009)]],plum,7,(1,0,0))
    s.skin('Back')
    oval(s,0,-.139,1.333,.196,.163,.077,rust,11)
    oval(s,0,-.149,1.374,.173,.161,.043,red,11)
    s.joint('Scarf',(.131,-.065,1.333),(.438,.151,1.221),'Back')
    s.skin('Scarf')
    for j in range(2):
        s.sweep([(x,y,z-j*d,w,.026) for x,y,z,w,d in [(.116,-.081,1.35,.037,0),
            (.229,.029,1.407,.062,.047),(.348,.135,1.401,.062,.091),(.454,.242,1.326,.051,.16),
            (.557,.316,1.359,.006,.113)]],red if j==0 else rust,7,(0,0,1))
    # A battered stovepipe hat, a felt band and a hand-sewn patch.
    s.skin('Head')
    s.body([(1.826,.253,.22,-.18,0),(1.922,.212,.193,-.16,0),(2,.127,.129,-.15,0)],hair,10)
    s.body([(z,r,r*.91,-.165+x*.4,x,c) for z,r,x,c in [
        (1.905,.28,0,soot),(1.932,.316,0,'513642'),(1.957,.239,-.009,soot),
        (1.964,.168,-.013,rust),(2.012,.171,-.028,red),(2.024,.164,-.03,soot),
        (2.189,.192,-.084,'392B39'),(2.218,.17,-.086,soot)]],soot,12)
    s.orb((-.112,-.351,2.104),(.058,.016,.063),'B17B45',8,3,(4,-19,-13),.44)
    for j in (-1,1):
        tube(s,[(-.161,-.369,2.101+.038*j),(-.084,-.379,2.126+.038*j)],.009,soot,5)
    # Shoulder-mounted chimney brush, fanned bundles around a brass ferrule.
    s.joint('Brush',(0,.177,1.17),(-.512,.264,1.603),'Back')
    s.skin('Brush')
    tube(s,[(.284,.23,.658),(-.492,.248,1.638)],.041,'663222',8)
    s.orb((-.471,.24,1.592),(.236,.104,.243),'201C28',10,5)
    for j in range(22):
        a=tau*j/22
        s.sweep([(-.471+sin(a)*r,.249+z,1.592+cos(a)*r,w,d) for r,z,w,d in
                 [(.087,0,.026,.067),(.176,0,.031,.083),(.297-j%3*.02,-.023,.014,.054)]],
                 ['403541','261D2B','4E4247'][j%3],5,(0,1,0))
    s.orb((-.471,.122,1.592),(.084,.048,.084),brass,8,4)
    s.orb((-.471,.077,1.592),(.042,.023,.042),gold,7,3)

def coast(rig,pose,clip,t,w,ease):
    if clip=='Walk':toe_clearance(rig,t)
    skate=clip=='Slide'
    wind=sin(w) if clip in ('Slide','Idle','Walk') else sin(pi*t)
    pose('Tails',26+7*wind if skate else 7*wind)
    pose('Scarf',31+13*sin(w*2) if skate else 11*wind,9*wind,5*wind)
    pose('Brush',3*wind,6*wind)
    if not skate:return
    sink=.115+.021*wind
    pose('Pelvis',shift=(0,.053,-sink))
    pose('Back',24+3*wind,5*wind)
    pose('Head',-23,3*wind,-7*wind)
    for k,b in sides:
        # Both brass runners remain parallel to the slope at the same height.
        upper=-20-3*wind-9*k
        dz=.596-sink-.119*sin(radians(upper))-.258*cos(radians(upper))
        lower=acos(dz/sqrt(.097**2+.338**2))-atan2(.097,.338)
        pose('Thigh_'+b,upper)
        pose('Knee_'+b,lower*180/pi-upper)
        pose('Shoe_'+b,-lower*180/pi)
        pose('Arm_'+b,15*k,-k*(42+9*wind))
        pose('Elbow_'+b,-21*k)
coast.clips={'Slide':30}

def furnace(s):
    # Recessed firebox and a grille carried by a vertical hinge, not by the flame.
    def disc(profiles):
        s.loft([[(sin(tau*i/16)*r,y,1.63+cos(tau*i/16)*r) for i in range(16)] for r,y,c in profiles],
            lambda i,j:profiles[j][2])
    s.skin('Back')
    disc([(.46,-.603,iron),(.508,-.718,boot),(.494,-.804,brass),(.403,-.816,'FFC458'),(.38,-.788,rust)])
    s.joint('Embers',(0,-.799,1.63),(0,-.799,1.95),'Back')
    s.skin('Embers')
    disc([(.34,-.77,'892014'),(.38,-.809,'FF4817'),(.244,-.825,'FF9B10'),(.085,-.841,'FFE55C')])
    for j in range(5):
        x=(j-2)*.116
        s.sweep([(x,-.816,1.47,.079,.032,'ED3305'),(x,-.842,1.611,.069,.021,'FFAA00'),
            (x+.04,-.846,1.728+.123*cos(j*3),.011,.008,'FFFF94')],'FFB011',6)
    tube(s,[(-.501,-.857,1.403),(-.501,-.857,1.843)],.072,copper,8)
    s.joint('Grille',(-.501,-.857,1.403),(-.501,-.857,1.843),'Back')
    s.skin('Grille')
    front=len(s.v)
    # Hollow brass rim.
    loops=[[(sin(tau*i/16)*r,y,1.63+cos(tau*i/16)*r) for r,y in
           [(.381,-.857),(.465,-.852),(.49,-.891),(.454,-.929),(.382,-.929),(.364,-.902)]] for i in range(17)]
    s.loft(loops,lambda i,j:[brass,boot,copper,gold,brass,copper][i])
    for x in (-.202,0,.202):
        h=sqrt(.396**2-x*x)
        tube(s,[(x,-.887,1.63-h),(x,-.904,1.63+h)],.044,iron,7)
    for j in range(8):
        a=tau*j/8
        s.orb((.426*sin(a),-.935,1.63+.426*cos(a)),(.032,.026,.032),gold,6,3)
    s.orb((.505,-.903,1.63),(.137,.068,.064),brass,7,3,p=.53)

    # Leave clearance between the closed bars and the hot coals.
    for j in range(front,len(s.v)):
        x,y,z=s.v[j]
        s.v[j]=(x,y-.041,z)

def stoker_head(s):
    s.joint('Head',(0,-.23,2.627),(0,-.339,3.54),'Back')
    s.joint('Jaw',(0,-.55,3.02),(0,-.632,2.82),'Head')
    s.skin('Head')
    s.orb((0,-.299,3.031),(.47,.463,.494),hair,12,6)
    s.orb((0,-.483,3.115),(.361,.321,.414),skin,11,6,p=.8)
    s.skin('Jaw')
    s.orb((0,-.71,2.936),(.326,.169,.193),hair,9,5)
    s.orb((0,-.793,2.972),(.236,.103,.097),'431D1D',8,4)
    for k,b in sides:
        s.skin('Head')
        s.orb((k*.377,-.543,3.108),(.098,.112,.156),skin,7,4,(0,24*k,0))
        s.orb((k*.382,-.624,3.133),(.049,.039,.096),'587465',6,3)
        s.orb((k*.162,-.764,3.184),(.133,.088,.127),'466460',8,4,(0,-15*k,12*k))
        s.orb((k*.157,-.798,3.193),(.098,.086,.099),'FFCB32',8,4)
        s.orb((k*.147,-.876,3.192),(.027,.02,.048),'48222A',6,3)
        s.sweep([(x*k,y,z,w,d) for x,y,z,w,d in [(.016,-.83,3.378,.037,.039),
             (.088,-.862,3.302,.083,.086),(.244,-.792,3.263,.084,.093),(.361,-.689,3.307,.028,.031)]],lock,7)
        s.skin('Jaw')
        s.orb((k*.077,-.897,2.991),(.061,.053,.08),ivory,7,4,(0,7*k,0),.5)
        s.sweep([(x*k,y,z,w,w,c) for x,y,z,w,c in [(.317,-.542,3.084,.091,hair),
            (.326,-.657,2.919,.177,lock),(.193,-.732,2.721,.201,hair),
            (.248,-.841,2.569,.112,lock),(.312,-.884,2.455,.069,hair),
            (.273,-.936,2.289,.057,lock),(.347,-.936,2.21,.009,hair)]],lock,8,(1,0,0))
        tube(s,[(k*.258,-.862,2.564),(k*.308,-.884,2.451)],.119,brass,9)
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in [(.013,-.798,2.973,.029),(.189,-.809,2.887,.082),
            (.288,-.846,2.814,.069),(.311,-.85,2.737,.015)]],skin,7)
    s.skin('Head')
    s.body([(3.004,.068,.069,-.899,0),(3.081,.107,.116,-.867,0),
            (3.17,.071,.091,-.823,0),(3.28,.04,.031,-.774,0)],'C3D399',8)
    # Rib-knit cap with a thick folded hem.
    profile=[(3.314,.428,-.364),(3.358,.504,-.34),(3.495,.497,-.326),
             (3.511,.435,-.309),(3.656,.397,-.277),(3.796,.251,-.251),(3.845,.092,-.243)]
    s.loft([[(sin(tau*i/24)*r,y-cos(tau*i/24)*r,z-.026*(i%2)) for i in range(24)] for z,r,y in profile],
        lambda i,j:tint(['8B2826','EA512D','D1432D','922024','CD3622','E64527','A62E21'][j],.56 if i%2 else 1))

def stoker_limbs(s,k,b):
    x=.476*k
    leg,knee,shoe='Thigh_'+b,'Knee_'+b,'Shoe_'+b
    s.joint(leg,(x,.04,1.11),(x,-.097,.724),'Pelvis')
    s.joint(knee,(x,-.097,.724),(x,.044,.291),leg)
    s.joint(shoe,(x,.044,.291),(x,-.34,.116),knee)
    s.skin(leg)
    tube(s,[(x,.031,1.11),(x,-.096,.697)],.273,soot,8)
    s.skin(knee)
    s.body([(.288,.236,.227,.044,x),(.497,.289,.294,0,x,'645055'),
         (.572,.318,.316,-.023,x,'43353F'),(.827,.283,.302,-.067,x)],soot,9,.71)
    s.skin(shoe)
    s.body([(0,.329,.464,-.116,x,boot),(.094,.345,.479,-.116,x,'402825'),
           (.126,.327,.456,-.125,x,'6D4025'),(.213,.32,.443,-.13,x),
           (.299,.293,.386,-.101,x),(.427,.248,.273,.002,x)],'472D2C',10,.57)
    s.orb((x,-.426,.22),(.292,.184,.146),copper,8,4,p=.68)
    for dx in [-.166,0,.166]:
        s.orb((x+dx,-.603,.202),(.033,.023,.032),gold,5,2,p=.46)
    # Broad plaid sleeves. Ceramic fingers ride the wrist, independent of the cuff.
    arm,elbow,fist='Arm_'+b,'Elbow_'+b,'Wrist_'+b
    s.joint(arm,(.76*k,0,2.476),(1.095*k,-.045,1.885),'Back')
    s.joint(elbow,(1.095*k,-.045,1.885),(1.14*k,-.352,1.378),arm)
    s.joint(fist,(1.14*k,-.352,1.378),(1.14*k,-.487,.934),elbow)
    s.skin(arm)
    profile=[(.706,2.763,.118),(.806,2.683,.287),(.924,2.558,.351),
             (1.004,2.374,.342),(1.077,2.206,.318),(1.077,2.102,.367),(1.093,1.961,.346),(1.1,1.899,.257)]
    s.loft([[(k*x+sin(tau*i/10)*r,r*-cos(tau*i/10)-.03,z+.29*k*r*sin(tau*i/10))
        for i in range(10)] for x,z,r in profile],
        lambda i,j:['8F2525','D4422D','F88343'][(i%2)+(j%2)])
    s.skin(elbow)
    s.sweep([(1.09*k,-.048,2.035,.243,.243),(1.096*k,-.102,1.81,.267,.277),
        (1.14*k,-.348,1.32,.194,.207)],skin,9,(1,0,0))
    x=1.14*k
    s.sweep([(x,y,z,r,r,c) for y,z,r,c in [(-.204,1.65,.298,rust),(-.292,1.503,.321,red),
         (-.309,1.501,.346,boot),(-.369,1.36,.346,boot),(-.39,1.301,.281,copper)]],boot,9,(1,0,0))
    for j in [-1,0,1]:
        s.orb((x+j*.209,-.615+j*j*.069,1.519),(.051,.046,.054),gold,5,2,p=.46)
    s.skin(fist)
    s.orb((x,-.427,1.173),(.296,.316,.291),'8F2B20',8,4,p=.64)
    for j in [-1,0,1]:
        for n in range(2):
            s.orb((x+.181*j,-.629+.081*n,1.202-.211*n+.034*j*j),(.089,.138,.117),
                'DF4F2C' if n==0 else rust,6,3,(21,k*5,0),.52)
    s.orb((x-k*.241,-.577,1.205),(.124,.147,.194),'E56433',7,4,(-16,k*36,0),.66)

def stovemaker(s):
    s.joint('Root',(0,0,0),(0,0,.33))
    s.joint('Pelvis',(0,.04,1.11),(0,0,1.28),'Root')
    s.joint('Back',(0,0,1.28),(0,-.156,2.52),'Pelvis')
    s.skin('Pelvis')
    s.orb((0,.042,.998),(.772,.55,.346),soot,10,5)
    s.skin('Back')
    s.body([(z,r,d,0,0,c) for z,r,d,c in [
        (.842,.83,.563,boot),(.92,.923,.631,iron),(1.074,.96,.674,'494048'),
        (1.128,.924,.667,copper),(1.15,.924,.661,iron),(1.613,1,.764,'393440'),
        (2.065,.934,.726,iron),(2.398,.836,.601,'434045'),(2.69,.583,.504,iron),
        (2.797,.373,.395,boot)]],iron,14,.86)
    for k,b in sides:
        s.skin('Back')
        s.sweep([(x*k,y,z,w,.049) for x,y,z,w in [(.57,.389,2.523,.115),
             (.544,.035,2.773,.121),(.536,-.413,2.641,.12),(.59,-.593,2.331,.122),
             (.628,-.65,2.075,.095)]],'814126',7,(1,0,0))
        s.orb((.584*k,-.619,2.39),(.146,.059,.146),gold,8,4,(-21,0,0),.43)
        s.orb((.584*k,-.647,2.404),(.09,.048,.097),boot,7,3,(-21,0,0),.46)
        for j in range(3):
            s.orb((k*(.166+.247*j),-.659+.046*j*j,1.024),(.046,.044,.046),brass,5,2,p=.46)
        stoker_limbs(s,k,b)
    stoker_head(s)
    furnace(s)
    s.joint('Chimney',(-.736,.387,3.546),(-.736,.387,3.784),'Back')
    s.skin('Chimney')
    s.sweep([(x,.387,z,r,r,c) for x,z,r,c in [(-.29,2.44,.197,boot),(-.46,2.695,.212,copper),
        (-.657,2.823,.189,brass),(-.736,3.006,.189,copper),(-.736,3.139,.189,boot),
        (-.736,3.165,.212,brass),(-.736,3.209,.233,gold),(-.736,3.234,.161,boot),
        (-.736,3.389,.161,soot),(-.736,3.409,.281,copper),(-.736,3.458,.289,gold),
        (-.736,3.607,.143,copper),(-.736,3.636,.083,brass)]],brass,10)
    for j in range(6):
        a=tau*j/6
        tube(s,[(-.736+sin(a)*.177,.387-cos(a)*.177,z) for z in [3.211,3.417]],.034,copper,5)

def hammer(rig,pose,clip,t,w,ease):
    walk=clip=='Walk'
    idle=clip=='Idle'
    charge=smash=door=0
    if clip=='Attack':
        charge=ease(.03,.468,t)-ease(.563,.708,t)
        smash=ease(.548,.718,t)-ease(.761,1,t)
        door=ease(.133,.41,t)-ease(.575,.686,t)
    if clip=='Death':
        fall=ease(.095,.79,t)
        pose('Root',-89*fall+4*sin(clamp((t-.8)*5)*pi),shift=(0,0,.793*fall))
        pose('Grille',z=-58*fall)
        pose('Embers',scale=(1-.985*fall,)*3)
        return
    pose('Grille',z=-116*door)
    pose('Embers',shift=(0,-.136*door,0),scale=(1+.166*door,)*3)
    roll=sin(w) if walk else 0
    breath=sin(w) if idle else 0
    squat=.176*smash+.045*charge
    pelvis=1.11-squat-(.056-.063*roll**2 if walk else 0)
    pose('Pelvis',shift=(.054*roll,0,pelvis-1.11))
    pose('Back',1.8*breath+2.2*sin(2*w)*walk-10*charge+27*smash,4*roll,4*cos(w)*walk)
    pose('Head',-2*breath+7*charge-9*smash,-4*roll,-5*cos(w)*walk+5*breath)
    pose('Jaw',4+3*breath+16*charge)
    for k,b in sides:
        # Fixed foot through stance. Two-link inverse kinematics for the squat and slow step.
        phase=(t+(.5 if k<0 else 0))%1
        swing=clamp(2*phase-1)
        ankle=.044+(.557*(phase*2-.5 if phase<.5 else .5-ease(0,1,swing)) if walk else 0)
        lift=.143*sin(pi*swing)**2 if walk else 0
        y=ankle-.04; z=pelvis-.291-lift
        u=sqrt(.137**2+.386**2); v=sqrt(.141**2+.433**2); d=sqrt(y*y+z*z)
        theta=atan2(y,z)-acos(min(1,(d*d+u*u-v*v)/(2*d*u)))
        phi=atan2(y-u*sin(theta),z-u*cos(theta))
        a=(theta+atan2(.137,.386))*180/pi
        total=(phi-atan2(.141,.433))*180/pi
        pose('Thigh_'+b,a)
        pose('Knee_'+b,total-a)
        pose('Shoe_'+b,-total)
        pose('Arm_'+b,12*k*cos(w)*walk-121*charge-45*smash,k*(12*smash-8*charge),-k*22*smash)
        pose('Elbow_'+b,3*breath-21*charge+9*smash)
        pose('Wrist_'+b,-14*charge+11*smash)
hammer.clips={'Walk':60,'Attack':78,'Death':54}

if __name__=='__main__':
    deliver('Sweep',sweep,Tailcoat,pose_hook=coast)
    deliver('Stovemaker',stovemaker,pose_hook=hammer)
