"""The first two roof actors. Run in Blender 5.3 with -b --factory-startup."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from PoolPlants import rig
from MistPair import Frame
from MistCrew import foundation, toe_clearance, sides

def rowan(s):
    rig(s,.31)
    basal(s,'206233','ABD933',.587)
    s.skin('Stalk')
    tube(s,[(0,.04,.08),(0,.03,.365)],.112,'679425',8)
    # A lit cheek band and a red cap, continuous across the front of the fruit.
    s.skin('Crown')
    s.body([(z,r,r*.936,-.058,0,c) for z,r,c in [
        (.118,.141,'B32323'),(.174,.249,'F04427'),(.241,.319,'FF6A37'),(.321,.362,'FFB35A'),
        (.394,.373,'FFD481'),(.491,.373,'FF8846'),(.572,.358,'FF4637'),(.671,.301,'F3262D'),
        (.759,.187,'DD1522'),(.779,.098,'AE181C'),(.745,.041,'8D1E1F')]],'E72B29',20)
    face(s,0,-.394,.472,1.05,'00ADBA',1,.022)
    for k,b in sides:
        for x,z in [(.219,.36),(.264,.389),(.272,.325),(.192,.32)]:
            y=-.058-.935*sqrt(.37**2-x*x-(z-.42)**2)
            s.orb((x*k,y-.005,z),(.016,.01,.015),'B3321B',6,3,(0,0,k*36))
    # Green twin sprout, five-pointed calyx.
    for j in range(5):
        a=tau*j/5
        s.leaf([(r*sin(a),-.058-r*cos(a),z,w,h) for r,z,w,h in [
            (.016,.792,.016,.006),(.088,.799,.064,.021),(.18,.767,.057,.018),
            (.235,.736,.004,.004)]],(cos(a),sin(a),0),'852310','FF8A28',7)
    s.joint('Sprig',(0,-.058,.768),(0,-.058,.947),'Crown')
    s.skin('Sprig')
    tube(s,[(0,-.06,.767),(0,-.078,.899)],.021,'467B26',7)
    for k,b in sides:
        s.leaf([(k*x,-.08+d,z,w,h) for x,d,z,w,h in [
            (0,0,.849,.005,.009),(.079,0,.941,.065,.028),(.159,.019,.976,.087,.033),
            (.219,.037,.976,.066,.015),(.263,.054,.992,.005,.003)]],
            (.23*k,-.64,-.75),'36721A','B7DF25',8)
    # Compound pinnate foliage has a separate flexible joint each side.
    for k,b in sides:
        key='Frond_'+b
        s.joint(key,(.148*k,.049,.17),(.633*k,.092,.464),'Stalk')
        s.skin(key)
        tube(s,[(x*k,.093,z) for x,z in [(.127,.151),(.399,.276),(.546,.423),(.672,.596)]],
             .019,'9C5522',6)
        for j,(x,z) in enumerate([(.348,.272),(.451,.348),(.546,.433),(.623,.535)]):
            for d in (1,-1) if j<3 else (0,):
                ex,ez={1:(.013,.216),-1:(.203,.021),0:(.109,.155)}[d]
                s.leaf([((x+ex*u)*k,.08-.03*sin(pi*u),z+ez*u+sin(pi*u)*.015,v,h)
                    for u,v,h in [(0,.011,.007),(.3,.057,.023),(.59,.069,.032),(.845,.045,.02),(1,.006,.003)]],
                    (k*ez,.039,-ex),'216838','B7D630' if d>=0 else '87C92C',6)
    # A spring arm with two flexible sections. The leaf spoon and its three
    # individually socketed berries rotate together until their release frames.
    s.joint('Spring',(0,.217,.253),(-.366,.477,.934),'Stalk')
    s.joint('Arch',(-.366,.477,.934),(-.318,.371,1.216),'Spring')
    s.joint('Spoon',(-.318,.371,1.216),(0,-.041,1.205),'Arch')
    s.skin(lambda j: 'Spring' if j<4 else {'Spring':.5,'Arch':.5} if j==4 else 'Arch' if j<8 else 'Spoon')
    s.sweep([(x,y,z,r,r,c) for x,y,z,r,c in [
        (0,.187,.178,.095,'315421'),(-.137,.327,.4,.083,'4D882A'),
        (-.202,.377,.622,.058,'649524'),(-.298,.43,.824,.053,'86B42A'),
        (-.366,.477,.934,.055,'73A522'),(-.405,.494,1.041,.051,'5D9726'),
        (-.403,.473,1.152,.046,'669D22'),(-.318,.394,1.216,.042,'9ED134'),
        (-.191,.302,1.236,.041,'9FD632'),(-.048,.178,1.179,.053,'709826'),
        (0,.038,1.161,.098,'5A8D27')]],'519920',10,(1,0,0))
    s.skin('Spring')
    s.sweep([(-.289-.53*t,.425+.42*t,.81+t,r,r,c) for t,r,c in [
        (-.064,.067,'91351A'),(-.055,.084,'FF9831'),(-.034,.085,'FFD076'),
        (-.021,.078,'AF4E12'),(.033,.077,'E87921'),(.043,.085,'FF9D29'),
        (.055,.082,'FFC056'),(.069,.065,'8F3415')]],'DE7229',12,(1,0,0))
    s.skin('Spoon')
    for j in range(7):
        a=tau*j/7
        s.leaf([(sin(a)*r,.01-cos(a)*r,z-.044*max(0,cos(a))*r/.4,w,h)
               for r,z,w,h in [(.012,1.175,.04,.011),(.112,1.178,.12,.028),
               (.268,1.234,.163,.043),(.358,1.329,.148,.037),(.413,1.366,.089,.026),
               (.447,1.337,.009,.006)]],(cos(a),sin(a),0),'327820','D0E736',9)
    for i,(x,y,z) in enumerate([(0,.104,1.56),(-.144,-.042,1.38),(.144,-.042,1.38)]):
        key='Berry'+str(i)
        s.joint(key,(x,y,z),(x,y,z+.092),'Spoon')
        s.skin(key)
        s.orb((x,y,z),(.146,.146,.146),'FD1822',11,7)
        s.orb((x-.063,y-.111,z+.071),(.035,.012,.02),'FFD19E',7,4,(-30,18,-22))
        for j in range(5):
            a=tau*j/5
            s.sweep([(x+sin(a)*u,y-.079-cos(a)*u*.816,z+.118-cos(a)*u*.578,r,r*.46) for u,r in
                [(0,.018),(.021,.017),(.054,.003)]],'5B211D',5,(0,-.58,.816))

def volley(name,pose,clip,t,w,smooth):
    idle=clip=='Idle'
    sag=smooth(.03,.81,t) if clip=='Death' else 0
    rest=sin(w) if idle else 0
    draw=snap=0
    for i,frame in enumerate((12,21,30)):
        u=42*t-frame
        if clip=='Attack':
            draw+=smooth(-7,-3,u)-smooth(-3,.5,u)
            snap+=smooth(-2,1.4,u)-smooth(1.4,5,u)
        gone=(smooth(-.91,0,u)-smooth(37+i,41+.5*i,42*t)) if clip=='Attack' else sag
        pose('Berry'+str(i),scale=(1-.999*gone,)*3)
    pose('Stalk',2*rest-3*draw+4*snap+21*sag,1.8*rest+31*sag,shift=(0,0,.015*rest-.018*draw))
    pose('Crown',-2*rest-5*draw+2*snap+22*sag,0,5*rest)
    pose('Sprig',7*rest+14*draw-13*snap)
    for k,b in sides:
        pose('Frond_'+b,-11*draw+18*snap,k*(6*rest-8*draw+19*sag))
    pose('Spring',3*rest-26*draw+20*snap,23*sag)
    pose('Arch',-rest+11*draw+10*snap,17*sag)
    pose('Spoon',-2*rest+6*draw-24*snap-28*sag)
    if clip=='Death':pose('Root',scale=(1-.985*smooth(.52,1,t),)*3)
volley.clips={'Attack':42}

# The two forearms, closed hands and frame move together with the upper torso.
# Each ceramic scale has its own pivot so the shield can wear down in thirds.
def roofer(s):
    foundation(s,True)
    jeans='263C56'; denim='365771'; ochre='EBA035'; brass='E89531'
    gold='FFD163'; glove='773923'; leather='9B5426'; hair='1E3B52'
    s.skin('Pelvis')
    s.body([(.64,.264,.217,.078,0,jeans),(.703,.309,.251,.051,0),(.883,.321,.26,.055,0),
            (.982,.287,.241,.05,0)],denim,12,.813)
    s.body([(.783,.323,.269,.048,0,glove),(.794,.332,.277,.049,0,brass),
            (.872,.331,.274,.049,0,glove),(.886,.317,.259,.049,0,leather)],glove,12,.8)
    s.skin('Back')
    s.body([(.833,.29,.238,.041,0,jeans),(.956,.32,.271,.006,0,denim),
        (1.092,.321,.258,-.022,0,denim),(1.142,.314,.254,-.034,0,jeans),
        (1.153,.304,.246,-.035,0),(1.314,.322,.205,-.061,0),(1.379,.192,.144,-.082,0)],ochre,12,.83)
    for k,b in sides:
        s.skin('Pelvis')
        s.orb((.305*k,.027,.75),(.088,.152,.135),glove,8,4,p=.42)
        s.orb((.337*k,.023,.8),(.069,.145,.05),leather,8,4,p=.51)
        s.orb((.402*k,.026,.79),(.012,.025,.025),gold,6,3)
        s.skin('Head')
        # Swept moustache and long curls below the brim.
        s.sweep([(x*k,y,z,r,h,c) for x,y,z,r,h,c in [
            (.004,-.457,1.59,.046,.039,hair),(.055,-.478,1.591,.067,.067,'2F5561'),
            (.134,-.44,1.553,.061,.072,hair),(.205,-.397,1.542,.051,.056,'36545C'),
            (.254,-.362,1.569,.044,.036,hair),(.274,-.352,1.623,.009,.006,'488490')]],hair,8)
        s.skin('Back')
        s.sweep([(x*k,y,z,.063,.029,c) for x,y,z,c in [
            (.188,.184,1.021,jeans),(.183,.123,1.278,denim),(.201,-.033,1.379,jeans),
            (.204,-.182,1.347,denim),(.168,-.278,1.217,jeans),(.159,-.283,1.106,denim)]],
            denim,7,(1,0,0))
        s.orb((k*.169,-.294,1.19),(.039,.02,.035),brass,7,3)
        s.skin('Arm_'+b)
        s.sweep([(k*x,y,z,r,r,c) for x,y,z,r,c in [
            (.246,-.081,1.311,.088,'FFC14D'),(.32,-.051,1.278,.141,ochre),(.368,-.057,1.149,.135,'C36421'),
            (.378,-.067,1.136,.152,'FFE0A0'),(.389,-.092,1.068,.15,'FFF2BD'),
            (.397,-.111,1.045,.113,'C98339')]],ochre,10,(1,0,0))
        s.skin('Elbow_'+b)
        s.sweep([(k*x,y,z,r,r,c) for x,y,z,r,c in [
            (.386,-.075,1.11,.079,'71937D'),(.405,-.099,1.034,.112,'90A986'),
            (.419,-.179,.985,.124,'B6CC94'),(.413,-.298,.981,.111,'BBCA89'),
            (.394,-.374,.998,.084,'73927B')]],'A4BD8A',9,(1,0,0))
        s.skin('Wrist_'+b)
        s.sweep([(k*.408,y,.997,r,r,c) for y,r,c in [
            (-.321,.122,glove),(-.346,.128,leather),(-.362,.113,glove),
            (-.388,.102,leather),(-.434,.085,glove)]],glove,9,(1,0,0))
    s.skin('Head')
    # Six-panel cap, dipped bill, brass button and folded carpenter's rule.
    s.body([(1.851,.233,.195,-.202,0,'092E34'),(1.877,.269,.231,-.193,0,'136262'),
           (1.942,.277,.243,-.189,0,'208880'),(2.027,.239,.21,-.162,0,'258D81'),
           (2.081,.136,.112,-.139,0,'43AC93'),(2.099,.044,.047,-.125,0,'227C7A')],teal,14)
    s.orb((0,-.331,1.866),(.281,.228,.029),'0F5A60',13,4,(6,0,0))
    s.orb((0,-.127,2.1),(.048,.046,.022),brass,8,4)
    for k,b in sides:
        tube(s,[(.054*k,-.238,2.088),(.12*k,-.35,2.028),(.149*k,-.399,1.946),(.144*k,-.395,1.887)],.012,'65B6A1',5,(1,0,0))
    s.orb((.264,-.173,1.844),(.027,.051,.175),gold,8,4,(-27,0,-12),.41)
    for i in range(5):
        tube(s,[(.29,-.246+i*.017,1.963-i*.026),(.289,-.21+i*.017,1.979-i*.026)],.006,leather,4,(1,0,0))
    s.joint('Shield',(0,-.477,.993),(0,-.477,1.299),'Back')
    s.skin('Shield')
    for k,b in sides:
        tube(s,[(k*.261,-.566,1.231),(k*.374,-.529,1.231),(k*.388,-.526,1.194),
            (k*.388,-.526,.803),(k*.373,-.529,.764),(k*.267,-.566,.764)],.032,brass,8,(0,1,0))
        tube(s,[(k*.282,-.577,.506),(k*.282,-.577,1.44)],.031,glove,7)
        s.orb((.396*k,-.505,1.003),(.1,.108,.122),glove,8,4,p=.66)
        for j in range(3):
            s.orb((.359*k,-.593,1.068-.071*j),(.088,.049,.043),leather,7,4,(0,-5*k,0),.64)
        s.orb((.321*k,-.515,1.094),(.054,.045,.089),'B97133',7,4,(12,-36*k,0))
    # Three arched, overlapping tiles. Faceted turquoise fastener on each.
    for i in range(3):
        z=.686+i*.307
        y=-.625-.009*i
        key='Tile'+str(i)
        s.joint(key,(0,y,z),(0,y,z+.142),'Shield')
        s.skin(key)
        def band(bottom,top,depth):
            return [[(.318*u,y-.101*(1-u*u)+v,z+.066*(1-u*u)+w) for v,w in
                [(0,bottom),(.042,bottom+.014),(.052,top),(-depth+.008,top),
                 (-depth,bottom+.036),(-depth+.01,bottom+.006)]] for u in [(j-3)/3 for j in range(7)]]
        s.loft(band(-.207,.128,.03),lambda j,a:['9E3620','7C2C20','CF7034','FA9243',
            ['D34F28','E06837','D84B23'][i],'EB6024'][j],'shingles')
        s.loft(band(-.217,-.182,.041),lambda j,a:['91351B',glove,brass,'FFAC4B','F57B2C','BD451B'][j],'rims')
        for d,r,c in [(-.141,.061,gold),(-.158,.048,'11D8CD')]:
            s.orb((0,y+d,z+.049),(r,.02,r),c,6,3,(0,45,0),.5)

def defend(rig,pose,clip,t,w,smooth):
    # Both hands keep the side handles. Forearms are skinned to the elbows.
    walking=clip=='Walk'
    idle=clip=='Idle'
    if walking:toe_clearance(rig,t)
    for k,b in sides:
        pose('Arm_'+b)
        pose('Elbow_'+b)
        pose('Wrist_'+b)
    if walking:
        pose('Back',2+sin(2*w),1.6*sin(w),3*cos(w))
        pose('Head',-3+2*sin(2*w+.8),-4*sin(w),-3*cos(w))
    if clip=='Attack':
        load=smooth(.03,.24,t)-smooth(.24,.48,t)
        hit=smooth(.24,.48,t)-smooth(.54,.97,t)
        pose('Back',-10*load+27*hit,shift=(0,-.156*hit,0))
        pose('Head',9*load+12*hit,shift=(0,-.067*hit,.054*hit))
        pose('Shield',-14*hit,shift=(0,.03*hit,-.067*hit))
        pose('Jaw',31*(smooth(.12,.39,t)-smooth(.42,.55,t)))
    if clip=='Brace' or clip=='Shatter':
        # The ribs recoil, not the feet. Break off the lowest tile first.
        pulse=0
        for i in range(3 if clip=='Shatter' else 1):
            u=t*(3 if clip=='Shatter' else 1)-i
            pulse+=smooth(0,.15,u)-smooth(.15,.83,u)
            if clip=='Shatter':
                fall=smooth(.04,.77,u)
                gone=smooth(.54,.82,u)
                d=(-1)**i
                pose('Tile'+str(i),-69*fall,83*d*fall,26*d*fall,
                    (.34*d*fall,-.413*fall,-(.369+.288*i)*fall**2),(1-.998*gone,)*3)
        pose('Back',-9*pulse,1.8*pulse)
        pose('Head',13*pulse,-6*pulse)
        pose('Jaw',19*pulse)
        pose('Shield',5*pulse,shift=(0,.04*pulse,0))
    if clip=='Death':
        fall=smooth(.06,.815,t)
        pose('Root',-85*fall+4*sin(clamp((t-.815)/.185)*pi),shift=(0,0,.255*fall))
        pose('Shield',-4*fall,10*fall)
defend.clips={'Brace':15,'Shatter':45}

if __name__=='__main__':
    deliver('Rowan',rowan,plant_motion=volley)
    deliver('Roofer',roofer,Frame,pose_hook=defend)
