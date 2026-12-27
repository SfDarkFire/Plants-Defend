"""Blender background authoring of the bobber swimmer and hand-organ player."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from MistPair import Frame,stroke
from DayCast import *

skin='A4C59A'
hair='233F56'
lock='31596B'
gold='FFBE40'
brass='D57727'
coat='772545'
wine='471834'
shirt='296070'
boot='2C2128'
sides=((1,'L'),(-1,'R'))

def foundation(s,player):
    # Keep the existing stride and knee solution, including the shortened stance on ladders.
    s.bones_only=True
    gardener(s)
    s.bones_only=False
    s.skin('Back')
    tube(s,[(0,-.071,1.26),(0,-.185,1.53)],.113 if player else .074,skin,9,(1,0,0))
    s.skin('Head')
    s.body([(1.501,.142,.135,-.226,0,'618273'),(1.622,.211,.174,-.239,0),
            (1.72,.235,.189,-.212,0),(1.834,.228,.186,-.197,0),
            (1.925,.197,.173,-.181,0),(1.967,.107,.116,-.151,0)],skin,12,.87)
    s.orb((0,-.382,1.547),(.122,.047,.079),'301F2A',9,4)
    s.skin('Jaw')
    s.orb((0,-.314,1.476),(.149 if player else .082,.135,.109),skin,9,5,p=.765)
    s.skin('Head')
    for k,b in sides:
        s.orb((.056*k,-.421,1.555),(.036,.024,.044),ivory,7,4,(0,-8*k,0),.55)
        s.orb((.227*k,-.2,1.638),(.055,.058,.096),skin,7,4,(0,21*k,0))
        s.orb((.241*k,-.251,1.652),(.022,.019,.042),'5B7B6B',6,3)
        for x,y,z,r,h,d,c in [(.102,-.377,1.739,.087,.045,.112,'476563'),
                (.102,-.391,1.738,.068,.048,.095,'FFCC36'),(.084,-.436,1.739,.021,.015,.041,'50272A')]:
            s.orb((x*k,y,z),(r,h,d),c,8,5,(2,-10*k,16*k))
        s.orb((k*.079,-.452,1.752),(.009,)*3,'FFFADA',5,3)
        s.sweep([(x*k,y,z,r,w) for x,y,z,r,w in [(.012,-.414,1.872,.022,.021),
            (.058,-.425,1.838,.05,.062),(.157,-.394,1.786,.045,.061),
            (.224,-.327,1.783,.011,.036)]],hair,8)
        for j in (0,1):
            s.sweep([(x*k,y+j*.093,z-.064*j,r,r) for x,y,z,r in
                [(.149,-.199,1.902,.062),(.22,-.191,1.831,.081),(.267,-.104,1.791,.056),
                 (.259,-.012,1.852,.009)]],hair if j else lock,7)
        if player:
            # Upswept sideburns framing the jaw.
            s.sweep([(x*k,y,z,r,r,c) for x,y,z,r,c in [(.171,-.236,1.691,.048,lock),
                (.203,-.249,1.596,.084,hair),(.269,-.26,1.549,.095,lock),(.348,-.256,1.564,.06,hair),
                (.374,-.242,1.63,.036,lock),(.342,-.24,1.691,.009,hair)]],lock,8)
    s.body([(1.582 if not player else 1.614,.027,.039,-.482,0),
        (1.649,.059,.089,-.464,0),(1.731,.046,.069,-.431,0),
        (1.814,.028,.034,-.385,0)],'B7CB99',9)
    for k,b in sides:
        x=.15*k
        s.skin('Thigh_'+b)
        r=.132 if player else .066
        s.body([(.446,.91*r,1.02*r,-.056,x),(.509,r,r,-.055,x),(.72,r,1.27*r,.058,.91*x),
            (.79,r,r,.061,.9*x)],hair,8,.75)
        s.skin('Knee_'+b)
        s.body([(.12,.79*r,.85*r,.047,x),(.235,.91*r,.99*r,.024,x),(.32,.85*r,.96*r,.003,x),
                (.331,1.22*r,1.25*r,-.007,x,hair),(.405,1.25*r,1.25*r,-.031,x,lock),
                (.439,r,1.11*r,-.042,x,hair),(.525,r,r,-.055,x,hair)],hair if player else skin,8,.82)
        s.skin('Shoe_'+b)
        if player:
            s.body([(0,.136,.199,-.073,x,boot),(.049,.139,.204,-.072,x,'0F1921'),
                (.068,.14,.204,-.071,x,'B6772F'),(.085,.136,.197,-.064,x),
                (.155,.134,.18,-.052,x),(.208,.108,.107,.019,x)],boot,9,.62)
            s.orb((x,-.169,.174),(.073,.04,.031),gold,7,3,(29,0,0),.54)
        else:
            s.sweep([(x,y,z,w,h,c) for y,z,w,h,c in [(.151,.073,.085,.064,teal),
                (.057,.091,.092,.081,shirt),(-.088,.079,.088,.065,teal),
                (-.244,.045,.126,.041,'118484'),(-.342,.037,.14,.034,gold),
                (-.364,.034,.128,.024,teal)]],teal,9,(1,0,0))
            for j in (-1,1):
                tube(s,[(x+.034*j,-.099,.129),(x+.062*j,-.248,.082),(x+.081*j,-.34,.057)],.011,'F4D774',5)
            oval(s,x,.047,.147,.097,.083,.012,brass,8)

def arm(s,k,b,player):
    a,e,h='Arm_'+b,'Elbow_'+b,'Wrist_'+b
    shoulder=(.27*k,-.051,1.29) if player else (.169*k,-.082,1.285)
    elbow=(.451*k,-.017,1.002) if player else (.367*k,-.047,1.021)
    hand=(.454*k,-.181,.751) if player else (.439*k,-.146,.746)
    s.joint(a,shoulder,elbow,'Back')
    s.joint(e,elbow,hand,a)
    s.joint(h,hand,(hand[0],hand[1]-.036,.589),e)
    cloth=coat if player else shirt
    colour=ivory if player else skin
    r=.121 if player else .083
    s.skin(a)
    s.sweep([(*shoulder,r,r),(k*.324 if player else k*.236,-.06,1.24,1.1*r,r),
        (elbow[0]*.91,-.054,1.094,r,r),(*elbow,1.13*r,1.13*r)],cloth,8)
    s.skin(e)
    s.sweep([(*elbow,r,r),(elbow[0],-.077,.96,r*1.14,r*1.14,coat if player else lock),
        (hand[0]*.975,-.117,.86,r*.96,r*.96,cloth if player else skin),
        (hand[0],hand[1],.79,r,r,gold if player else skin),(*hand,r*.8,r*.8,colour)],cloth,8)
    s.skin(h)
    s.orb((hand[0],hand[1]-.043,.672),(.084 if player else .062,.075,.119),colour,8,5,(17,0,0),.78)
    s.orb((hand[0]-.059*k,hand[1]-.092,.681),(.037,.045,.072),colour,6,4)
    for j in range(3):
        s.orb((hand[0]+(j-1)*.031,hand[1]-.084,.582+abs(j-1)*.017),
              (.023,.038,.061),colour,6,3,(-5,0,0))

def bobber(s):
    foundation(s,False)
    s.skin('Back')
    s.body([(.931,.148,.116,0,0),(1.087,.153,.151,-.009,0),
            (1.266,.201,.158,-.074,0),(1.319,.153,.132,-.099,0)],shirt,10)
    oval(s,0,-.099,1.333,.137,.129,.054,lock,12)
    for k,b in sides:
        arm(s,k,b,False)
        s.skin('Back')
        s.sweep([(k*x,y,z,.033,.019) for x,y,z in [(.182,-.287,1.036),(.151,-.208,1.194),
            (.147,-.12,1.332),(.151,-.025,1.342),(.162,.11,1.138),(.193,.249,1.03)]],
            'B87932',6,(1,0,0))
        s.orb((k*.164,-.234,1.172),(.042,.023,.047),gold,7,4,p=.42)
    s.joint('Float',(0,0,.842),(0,0,1.134),'Pelvis')
    s.skin('Float')
    s.body([(z,r,r*.94,0,0,c) for z,r,c in [
        (.537,.167,'DFB887'),(.579,.278,'FFECB2'),(.687,.349,'FFF0C9'),
        (.783,.383,'FFF8D6'),(.792,.384,hair),(.875,.387,hair),
        (.886,.385,'ED431E'),(1.007,.337,'FF671F'),(1.094,.264,'FF8422'),
        (1.137,.191,'FFCD42'),(1.119,.155,'9F3218')]],ivory,16)
    for k in (-1,1):
        s.orb((k*.183,-.257,1.027),(.046,.039,.056),brass,7,4)
        s.orb((k*.182,-.286,1.031),(.027,)*3,gold,7,3)
    s.joint('Rod',(-.267,.067,1.032),(-.437,.067,1.884),'Float')
    s.skin('Rod')
    tube(s,[(-.259,.067,1.01),(-.352,.067,1.519),(-.448,.067,1.981)],.016,'764222',7)
    s.sweep([(-.259-x*.19,.067,1.01+x,r,r) for x,r in [(0,.037),(.304,.025),(.325,.039),(.366,.039)]],gold,8)
    s.joint('Signal',(-.448,.067,1.981),(-.481,.067,2.117),'Rod')
    s.skin('Signal')
    s.sweep([(-.448-.2*z,.067,1.981+z,r,r,c) for z,r,c in [(-.175,.028,'BE281D'),
            (-.109,.054,'FF411A'),(-.025,.069,'FF5D21'),(-.021,.069,'FFF7AF'),(.037,.069,'FFFFCB'),
            (.04,.067,'FC4C1A'),(.122,.044,'EB2918'),(.164,.011,'FFA02B')]],brass,10)
    s.skin('Head')
    # A bent straw hat with a rolled brim and feather.
    s.body([(z,r,r*.95,-.165,.049,c) for z,r,c in [(1.854,.294,'9C5520'),(1.865,.325,gold),
        (1.899,.332,'FFE372'),(1.928,.243,'BE6421'),(1.966,.242,'AB5C1F'),
        (1.979,.24,gold), (2.064,.209,'FFCF45'),(2.121,.132,'FFEB83')]],gold,14)
    for i in range(3):
        s.leaf([(.127+t*(.24-i*.041),-.345-.022*t,1.994+t*(.061+.071*i),w,d)
            for t,w,d in [(0,.013,.017),(.52,.04,.016),(.76,.035,.01),(1,.002,.003)]],
            (-.52,.24,.8),'AE3025','FF5C26',7)

def organist(s):
    foundation(s,True)
    s.skin('Pelvis')
    s.body([(.633,.286,.179,.068,0),(.719,.319,.209,.061,0),(.957,.259,.196,.035,0)],hair,10,.64)
    s.skin('Back')
    s.body([(.722,.337,.256,.068,0,wine),(.917,.291,.246,.046,0),
            (1.094,.307,.236,0,0),(1.282,.329,.21,-.064,0),(1.36,.222,.145,-.079,0)],coat,12,.76)
    s.body([(1.194,.126,.089,-.178,0),(1.357,.204,.099,-.175,0)],ivory,8)
    for k,b in sides:
        s.sweep([(k*x,y,z,w,w,c) for x,y,z,w,c in [(.016,-.284,1.298,.033,wine),(.105,-.277,1.319,.061,wine),
                 (.13,-.257,1.327,.049,boot)]],boot,7)
        s.sweep([(k*x,y,z,.056,.031) for x,y,z in [(.258,-.291,1.038),(.241,-.274,1.234),
                 (.249,-.137,1.37),(.252,-.019,1.383),(.235,.173,1.117)]],'85401F',6,(1,0,0))
        s.orb((k*.235,-.294,1.231),(.06,.03,.062),gold,7,4,p=.44)
        s.orb((k*.234,-.312,1.234),(.038,.023,.04),wine,7,3,p=.49)
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.16,.103,1.136,.122,.051),(.194,.243,.914,.15,.046),
               (.237,.32,.719,.161,.043),(.251,.366,.49,.136,.039),(.301,.421,.379,.006,.003)]],
               (1,.08,0),wine,coat,7)
        tube(s,[(.286*k,.174,.924),(.332*k,.264,.731),(.33*k,.349,.447),(.301*k,.42,.377)],.017,gold,5)
    s.orb((0,-.309,1.306),(.043,.024,.044),boot,7,4)
    s.skin("Head")
    s.body([(z,r,r*.91,-.165,x,c) for z,r,x,c in [
        (1.884,.201,-.033,wine),(1.911,.212,-.031,gold),(1.951,.211,-.026,coat),
        (2.107,.171,-.062,coat),(2.121,.171,-.062,gold),(2.143,.161,-.065,coat)]],wine,11)
    s.joint("Tassel",(-.206,-.208,2.127),(-.303,-.197,1.939),"Head")
    s.skin("Tassel")
    s.sweep([(x,-.201,z,r,r,c) for x,z,r,c in [(-.174,2.118,.021,gold),(-.237,2.133,.024,gold),
        (-.269,2.091,.02,gold),(-.281,2.041,.033,brass),(-.295,1.964,.048,gold),
        (-.298,1.934,.054,brass)]],gold,7)
    arm(s,-1,'R',True)
    s.skin("Arm_L")
    elbow=(.455,-.019,1.048)
    s.joint('Arm_L',(.28,-.058,1.279),elbow,'Back')
    s.sweep([(.244,-.039,1.337,.068,.071),(.313,-.042,1.303,.128,.116),
             (.391,-.023,1.172,.119,.122),(*elbow,.128,.136),(.45,-.03,.984,.092,.084)],coat,9)
    # The box is attached to the chest. The crank and its counter-rotating grip
    # are in its local frame, so the fingers stay wrapped through the full turn.
    s.joint('Case',(0,-.217,.871),(0,-.217,1.132),'Back')
    s.skin("Case")
    s.body([(z,x,y,-.374,0,c) for z,x,y,c in [
        (.686,.288,.152,'4C1D22'),(.712,.323,.167,brass),(.741,.331,.17,gold),
        (.753,.312,.163,'7A3722'),(.982,.313,.163,'A34A27'),(.995,.328,.169,gold),
        (1.021,.319,.166,brass),(1.043,.292,.147,'74281E')]],wine,8,.35)
    s.orb((0,-.539,.863),(.271,.025,.119),gold,8,4,p=.3)
    s.orb((0,-.547,.862),(.252,.027,.103),'153454',8,4,p=.31)
    for i in range(4):
        a=tau*i/8
        s.orb((0,-.579,.859),(.013,.011,.084 if i%2==0 else .058),gold,6,3,(0,45*i,0))
    for j in range(7):
        x=(j-3)*.079
        top=1.288-abs(j-3)*.052
        s.body([(1.019,.037,.038,-.415,x,brass),(top-.023,.036,.035,-.415,x,gold),
            (top,.037,.036,-.415,x,'FFE989'),(top-.002,.026,.027,-.415,x,'572C20')],gold,8)
        s.orb((x,-.449,1.075),(.02,.009,.025),boot,6,3,p=.45)
    s.joint('Crank',(.359,-.374,.87),(.491,-.374,.87),'Case')
    s.skin('Crank')
    tube(s,[(.274,-.374,.87),(.372,-.374,.87),(.382,-.374,.998),(.537,-.374,.998)],.023,gold,7,(0,1,0))
    s.orb((.398,-.374,.998),(.039,)*3,brass,7,4)
    wrist=(.482,-.289,1.015)
    s.joint('Elbow_L',elbow,wrist,'Arm_L')
    del s.skeleton['Wrist_L']  # Create after the new parent rather than the inherited elbow.
    s.joint('Wrist_L',(.475,-.374,.998),wrist,'Crank')
    s.skin(lambda j:'Elbow_L' if j==0 else {'Elbow_L':.58,'Wrist_L':.42} if j==1 else 'Wrist_L')
    s.sweep([(*elbow,.11,.11),(.474,-.121,1.03,.105,.106),(.482,-.231,1.02,.107,.116),
             (.482,-.264,1.015,.109,.114,gold),(*wrist,.081,.088,coat)],coat,9,(1,0,0))
    s.skin('Wrist_L')
    s.orb((.473,-.357,1.001),(.087,.098,.101),ivory,9,5,(0,0,0),.78)
    s.orb((.418,-.387,1.032),(.044,.045,.059),ivory,6,3)
    for i in range(3):
        s.orb((.448+i*.029,-.43,.981),(.024,.033,.049),ivory,6,3)
    s.orb((.562,-.374,.998),(.022,.035,.034),brass,7,4)

def toe_clearance(rig,t):
    # The long fins and the dress shoes extend beyond the standard boot.
    # Retain the planted foot and knee solution, easing toe pitch during the swing.
    for k,b in sides:
        phase=(t+(0 if k==1 else .5))%1
        swing=clamp(2*phase-1)
        bone=rig.pose.bones['Shoe_'+b]
        basis=bone.bone.matrix_local.to_quaternion()
        pitch=sin(tau*swing)
        correction=Quaternion((1,0,0),radians((-8 if pitch>0 else -6)*pitch))
        bone.rotation_quaternion=basis.inverted() @ correction @ basis @ bone.rotation_quaternion

def swim(rig,pose,clip,t,w,smooth):
    if clip in ('Climb','Descend'):
        stroke(rig,pose,clip,t,w,smooth)
        for k,b in sides:
            pose('Arm_'+b,-27+k*18*cos(w),-k*11)
            pose('Elbow_'+b,-15)
            if clip=='Climb': pose('Shoe_'+b,-44)
        pose('Float',shift=(0,.021,.063))
    elif clip in ('Swim','Dash','Prepare'):
        fast=clip=='Dash'
        ready=clip=='Prepare'
        dip=smooth(0,.71,t) if ready else 0
        lean=29 if fast else -12*dip
        beat=0 if ready else sin(w)
        pose('Pelvis',shift=(.017*beat,0,.03*beat-.11*dip))
        pose('Float',lean*.47,4*beat)
        pose('Back',lean,3*beat)
        pose('Head',-.71*lean,4*beat)
        pose('Jaw',9 if fast else 5*dip)
        pose('Rod',-29 if fast else 18*dip,6*beat)
        pose('Signal',scale=(1+.63*dip*(.55-.45*cos(w*3)),)*3)
        for k,b in sides:
            pose('Thigh_'+b,(34 if fast else 6)+k*23*beat)
            pose('Knee_'+b,21-k*13*beat)
            pose('Shoe_'+b,24)
            pose('Arm_'+b,(21 if fast else -47)+k*27*beat,-k*(12 if fast else 26))
            pose('Elbow_'+b,-18-14*k*beat)
            pose('Wrist_'+b,12*k*beat)
    elif clip=='Walk':
        toe_clearance(rig,t)
        pose('Rod',5*sin(2*w),6*cos(w))
    elif clip=='Idle':
        pose('Rod',6*sin(w),5*cos(w))
    elif clip=='Death':
        pose('Root',-82*smooth(.05,.81,t),shift=(0,0,.256*smooth(.17,.8,t)))

def grind(rig,pose,clip,t,w,smooth):
    if clip=='Walk': toe_clearance(rig,t)
    pose('Tassel',16*sin(w),4*sin(2*w))
    if clip in ('Climb','Descend'):
        stroke(rig,pose,clip,t,w,smooth)
        pose('Arm_R',-19-19*cos(w),17)
        if clip=='Climb':
            pose('Back',-13,3*sin(w),6*cos(w),shift=(0,.047,.063))
            pose('Head',9)
            pose('Case',shift=(0,.028,.049))
    elif clip=='Heal':
        pose('Back',6*sin(w),4*cos(w),5*sin(w))
        pose('Head',-7*sin(w),-7,10*cos(w))
        pose('Jaw',4+6*sin(2*w))
        pose('Arm_R',-24-11*sin(w),22+9*cos(w))
        pose('Elbow_R',-21+9*cos(w))
        pose('Crank',360*t)
        pose('Wrist_L',-360*t)
    elif clip=='Death':
        pose('Root',-82*smooth(.05,.81,t),shift=(0,0,.414*smooth(.15,.79,t)))
    # This arm always travels with the case. Its cuff follows the orbit of the grip.
    pose('Arm_L')
    pose('Elbow_L')
    if clip!='Heal': pose('Wrist_L')

swim.clips={'Climb':24,'Descend':24,'Swim':36,'Prepare':27,'Dash':18}
grind.clips={'Climb':24,'Descend':24,'Heal':36}
if __name__=='__main__':
    deliver('Bobber',bobber,Frame,pose_hook=swim)
    deliver('Organist',organist,Frame,pose_hook=grind)
