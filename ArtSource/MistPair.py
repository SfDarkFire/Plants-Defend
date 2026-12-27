"""Blender background authoring. Night pool: the sundew and the mist brewer."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from PoolPair import stroke

rose='E13264'
pink='FF747D'
mint='23FBE6'
glint='FEFFFF'
plum='672647'
black='192438'
cocoa='65331E'
gold='FFBA47'

def pearl(s,p,r,n=7,m=4):
    x,y,z=p
    s.orb(p,(r,r,r),mint,n,m)
    if r>.09:
        s.orb((x-r*.36,y-r*.799,z+r*.39),(r*.24,r*.087,r*.149),glint,8,4,(-27,18,-22))
        s.orb((x+r*.41,y-r*.838,z+r*.26),(r*.083,)*3,glint,6,3)

def sundew(s):
    s.joint("Root",(0,0,0),(0,0,.131))
    s.joint("Heart",(0,0,.128),(0,0,.632),"Root")
    s.joint("Spring",(0,.13,.406),(0,.319,1.077),"Heart")
    s.joint("Curl",(0,.319,1.077),(0,.04,1.265),"Spring")
    s.joint("Spoon",(0,.04,1.265),(0,-.331,1.146),"Curl")
    s.joint("Dew",(0,-.346,1.336),(0,-.346,1.52),"Spoon")
    s.body([(0,.174,.18,0,0),(.056,.319,.292,0,0),(.219,.251,.275,0,0)],'094036',10)
    # Fanned, strongly ridged leaves overlap at the ground contact.
    for i in range(10):
        a=tau*(i+.5)/10
        x,y=sin(a),cos(a)
        R=.764-.107*(i%2)
        s.leaf([(R*x*t,R*y*t,z+.037*(i%2)*t,b,h) for t,z,b,h in
            [(0,.084,.026,.027),(.34,.191,.19,.075),(.62,.207,.185,.068),(.869,.156,.12,.038),
             (1,.042,.006,.003)]],(y,-x,0),'094638','1FA589' if i%2 else '59D29C',8)
    for k in (-1,1):
        s.leaf([(k*x,y,z,b,d) for x,y,z,b,d in [(.012,-.339,.041,.046,.023),
            (.108,-.426,.174,.127,.065),(.211,-.451,.24,.14,.059),
            (.34,-.465,.238,.082,.041),(.462,-.431,.14,.008,.004)]],
            (.42*k,.58,-.86),'00583D','5BE1B0',8)
    s.skin('Heart')
    # Continuous heart-shaped corolla, with a peach face, red rim and a cleft in the crown.
    bands=[(.29,.106,.166,-.044,'DE4547'),(.36,.223,.253,-.043,'FF7956'),
           (.52,.349,.305,-.036,'FFB669'),(.666,.383,.287,-.019,'FFDC91'),
           (.767,.372,.236,.004,'FFAD75'),(.841,.316,.171,.035,'FF5063'),(.876,.24,.087,.032,'ED2861')]
    def heart(a,j):
        z,w,d,y,c=bands[j]
        return (w*sin(a),y-d*cos(a),z+max(0,j-2)*.034*(abs(sin(a))**.81-.54))
    s.loft([[heart(tau*i/24,j) for i in range(24)] for j in range(len(bands))],
           lambda i,j:blend(bands[j][-1],rose,clamp((.59-cos(tau*i/24))*2.3)),'peach')
    for k,side in ((1,'L'),(-1,'R')):
        # Looping petals create the twin lobes extending above the notch.
        s.sweep([(x*k,y,z,w,h,col) for x,y,z,w,h,col in [
            (.012,.02,.319,.13,.075,'9B1D47'),(.215,.054,.542,.198,.145,rose),
            (.325,.089,.718,.182,.123,'F34251'),(.302,.11,.866,.152,.113,pink),
            (.19,.11,.926,.127,.078,'FC3256'),(.107,.086,.883,.104,.07,rose),
            (.027,.067,.799,.062,.032,plum)]],rose,9)
        for j in (0,1):
            s.leaf([(x*k,y+.23*j,z+.12*j,w,d) for x,y,z,w,d in
                [(.047,.031,.205,.048,.03),(.275,.055,.451,.183,.091),
                 (.503,.066,.552,.198,.078),(.633,.095,.542,.123,.051),
                 (.756,.119,.444,.006,.004)]],(.24*k,1,-.28),'9D1247','FF6766' if j==0 else 'F63166',8)
        # Eye whites follow the compound curvature of the heart.
        def eye(x,y,z,rx,ry,rz,c,n=10,m=5):
            s.orb((k*x,y,z),(rx,ry,rz),c,n,m,(-7,-k*22,k*17))
        eye(.153,-.312,.609,.117,.042,.102,'472031')
        eye(.153,-.32,.599,.109,.045,.089,'FFF8D6')
        eye(.125,-.352,.594,.074,.032,.082,'078578')
        eye(.115,-.377,.606,.051,.02,.06,'022333',9,5)
        eye(.096,-.396,.633,.021,.013,.022,glint,7,4)
        eye(.132,-.394,.58,.008,.007,.008,glint,5,3)
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in [(.039,-.365,.638,.009),(.088,-.357,.664,.024),
                  (.165,-.336,.717,.029),(.232,-.295,.73,.021),(.28,-.255,.694,.006)]],'602337',7)
        for x,y,z in [(.213,-.291,.477),(.253,-.266,.493),(.283,-.23,.527)]:
            s.orb((x*k,y,z),(.018,.014,.017),'C53E36',6,3)
        # Sticky traps flutter independently on the follow-through.
        tag='Frond_'+side
        s.joint(tag,(.194*k,.057,.414),(.552*k,.044,.948),'Heart')
        s.skin(tag)
        s.sweep([(x*k,y,z,w,d,col) for x,y,z,w,d,col in [
            (.164,.042,.297,.036,.041,plum),(.35,.036,.514,.074,.078,'C11C4F'),
            (.482,.036,.687,.101,.092,'F2355D'),(.575,.031,.862,.104,.086,rose),
            (.558,.044,.978,.099,.071,pink),(.472,.064,1.071,.058,.043,'EF315C'),
            (.411,.06,1.045,.038,.03,'CE1B60'),(.426,.02,1.009,.012,.008,'961742')]],rose,9)
        for j,(x,z,u,v) in enumerate([(.516,.67,.717,.657),(.559,.754,.784,.814),(.597,.858,.789,.961),
            (.572,.959,.745,1.088),(.525,1.018,.567,1.188),(.456,1.067,.432,1.197)]):
            s.sweep([(x*k,.036,z,.024,.021),((.5*x+.5*u)*k,.006,(z+v)*.5-.017,.014,.014),
                     (u*k,-.024,v,.022,.021)],'EF3674',5)
            pearl(s,(u*k,-.024,v),.044+.006*(j%2))
        s.skin("Heart")
    tube(s,[(-.086,-.348,.496),(-.048,-.35,.469),(0,-.35,.46),(.048,-.35,.469),(.086,-.348,.496)],.012,'662033',6)
    # Two flexible joints and a stiff rolled lip carry the charge above the face.
    s.skin(lambda j:'Spring' if j<4 else {'Spring':.48,'Curl':.52} if j==4 else 'Curl' if j<=7 else 'Spoon')
    s.sweep([(0,y,z,w,d,c) for y,z,w,d,c in
        [(.105,.351,.117,.109,'A81254'),(.289,.675,.086,.089,'B71157'),
         (.389,.912,.069,.07,'C41761'),(.378,1.115,.061,.061,'D71D62'),
         (.311,1.236,.059,.055,'EB325D'),(.201,1.304,.053,.052,'FD4C69'),
         (.094,1.303,.046,.05,'FC536F'),(.006,1.26,.049,.048,rose),
         (-.107,1.18,.065,.037,rose),(-.235,1.129,.101,.039,pink),
         (-.345,1.128,.134,.043,rose)]],rose,10,(1,0,0))
    s.skin('Spoon')
    s.body([(1.092,.074,.059,-.336,0,'B72139'),(1.13,.185,.157,-.341,0,'EB324B'),
            (1.203,.239,.21,-.345,0,'FF8658'),(1.227,.24,.217,-.346,0,'FFCB76'),
            (1.228,.208,.185,-.346,0,pink),(1.149,.119,.108,-.346,0,'C41C44')],pink,16)
    s.skin('Dew')
    pearl(s,(0,-.346,1.336),.189,16,10)

def flick(name,pose,clip,t,w,smooth):
    if clip=='Idle':
        pose('Heart',1.8*sin(w),2*sin(w),4*sin(w),shift=(0,0,.021*sin(w)))
        pose('Spring',-3*sin(w-.4),-2*sin(w))
        pose('Curl',2.4*sin(w-.64))
        pose('Dew',scale=(1+.045*cos(2*w),)*3)
        for k,b in ((1,'L'),(-1,'R')): pose('Frond_'+b,3*cos(w),k*4*sin(w-.2))
    elif clip=='Attack':
        load=smooth(0,.33,t)-smooth(.33,.51,t)
        snap=smooth(.33,.52,t)-smooth(.52,.81,t)
        follow=smooth(.45,.64,t)-smooth(.64,1,t)
        pose('Heart',-7*load+9*snap,shift=(0,.061*load,-.041*load))
        pose('Spring',-22*load+27*snap-6*follow)
        pose('Curl',9*load-17*snap+6*follow)
        pose('Spoon',19*load-25*snap+15*follow)
        pose('Dew',scale=(1-.977*(smooth(10/21,11/21,t)-smooth(.76,1,t)),)*3)
        for k,b in ((1,'L'),(-1,'R')): pose('Frond_'+b,13*follow,k*(-17*load+10*follow))
    else:
        droop=smooth(.04,.77,t)
        pose('Heart',11*droop,48*droop)
        pose('Spring',57*droop)
        pose('Dew',scale=(1-.986*smooth(.06,.38,t),)*3)
        for k,b in ((1,'L'),(-1,'R')): pose('Frond_'+b,23*droop,42*k*droop)
        pose('Root',scale=(1-.989*smooth(.58,1,t),)*3)


class Frame(Sculpt):
    def loft(self,loops,pigment,label='form'):
        if not getattr(self,'bones_only',False):
            super().loft(loops,pigment,label)

def brewer(s):
    # Reuse the leg lengths and pivots from the common walk and fence cycle.
    s.bones_only=True
    gardener(s)
    s.bones_only=False
    cloth='663655'; cuff='8C5064'; dark='351E39'; teal='215153'; skin='A2C396'
    brass='F29838'; copper='B25827'; leather='784325'
    s.skin('Pelvis')
    s.body([(.633,.302,.233,.056,0,dark),(.661,.305,.236,.056,0,cuff),
            (.72,.296,.229,.056,0),(.96,.248,.197,.025,0)],cloth,12,.76)
    s.skin('Back')
    s.body([(.843,.253,.207,.04,0),(.948,.27,.22,.038,0),(1.054,.29,.238,.012,0),
            (1.223,.299,.23,-.032,0),(1.336,.301,.194,-.068,0),(1.387,.184,.161,-.073,0)],cloth,12,.84)
    s.body([(.81,.298,.243,.052,0),(.83,.303,.246,.05,0),(.935,.285,.237,.034,0)],leather,12,.75)
    s.orb((0,-.209,.876),(.083,.029,.074),gold,8,4,p=.38)
    s.orb((0,-.232,.877),(.058,.016,.047),cocoa,8,4,p=.35)
    s.orb((0,-.113,1.428),(.155,.146,.155),skin,8,4)
    for k,b in ((1,'L'),(-1,'R')):
        # Coat lapel and crossed leather harness.
        s.sweep([(x*k,y,z,w,d) for x,y,z,w,d in [(.016,-.24,1.262,.027,.022),
            (.17,-.239,1.373,.046,.078),(.294,-.106,1.475,.081,.099),
            (.239,.024,1.506,.081,.095),(.015,.051,1.506,.072,.097)]],cuff,7)
        s.sweep([(x*k,y,z,.049,.028) for x,y,z in [(.24,-.151,1.069),(.239,-.203,1.233),
            (.244,-.137,1.349),(.249,-.015,1.39),(.244,.13,1.335),(.218,.195,1.1)]],
            leather,6,(1,0,0))
        s.orb((k*.236,-.227,1.182),(.043,.027,.05),brass,6,3,p=.53)
        s.orb((k*.208,-.139,.794),(.077,.059,.095),leather,8,4,(0,0,31*k),.49)
        s.orb((k*.227,-.191,.813),(.02,)*3,gold,6,3)
        for z in [1.046,1.213]:
            s.orb((k*.077,-.231-(z-1.046)*.215,z),(.041,.032,.049),brass,7,4)
        # Loose breeches cinched into turned-down boot cuffs.
        s.skin('Thigh_'+b)
        x=k*.15
        s.body([(.436,.119,.122,-.056,x),(.497,.146,.157,-.057,x),
                (.6,.138,.161,.014,x),(.775,.126,.126,.062,x*.91)],teal,9,.78)
        s.skin('Knee_'+b)
        s.body([(.131,.091,.092,.043,x),(.309,.096,.107,0,x),(.353,.119,.129,-.014,x,cocoa),
                (.415,.119,.122,-.026,x,leather),(.422,.104,.114,-.025,x,teal),
                (.481,.141,.132,-.052,x,teal),(.526,.125,.129,-.061,x,teal)],'543025',8)
        s.skin('Shoe_'+b)
        s.body([(0,.139,.201,-.047,x,'2F1922'),(.068,.149,.213,-.048,x,'3C2122'),
                (.081,.151,.215,-.048,x,'BB6F32'),(.089,.136,.195,-.046,x),
                (.17,.136,.182,-.034,x),(.216,.11,.095,.028,x)],leather,10,.63)
        arm,fore,wrist='Arm_'+b,'Elbow_'+b,'Wrist_'+b
        elbow=(.378*k,-.045,1.017)
        hand=(.421*k,-.243,.804)
        s.joint(arm,(.27*k,-.059,1.307),elbow,'Back')
        s.joint(fore,elbow,hand,arm)
        s.joint(wrist,hand,(k*.432,-.299,.638),fore)
        s.skin(arm)
        s.sweep([(.277*k,-.057,1.372,.064,.057),(.321*k,-.066,1.311,.121,.121),
                 (.354*k,-.049,1.161,.099,.111),(*elbow,.116,.107),(.38*k,-.059,.976,.093,.092)],cloth,9)
        s.skin(fore)
        s.sweep([(k*x,y,z,r,r,c) for x,y,z,r,c in [(.369,-.028,1.077,.091,cloth),
                (.385,-.082,.989,.113,cloth),(.407,-.153,.921,.146,cuff),(.411,-.184,.882,.143,cloth),
                (.414,-.19,.873,.145,dark),(.417,-.205,.86,.093,'A24A19'),(.421,-.259,.784,.091,brass)]],cloth,9,(1,0,0))
        s.skin(wrist)
        s.orb((k*.431,-.285,.701),(.093,.096,.137),'EA8621',8,5,(13,0,0),.78)
        s.orb((k*.367,-.353,.707),(.056,.05,.083),gold,7,4,(-11,21*k,0))
        for j in range(3):
            s.orb((k*(.396+j*.042),-.359+j*.018,.642-.012*(j%2)),(.028,.037,.061),brass,6,3)
        s.skin('Back')
    for z in [1.046,1.213]:
        y=-.257-(z-1.046)*.215
        tube(s,[(-.075,y,z),(.075,y,z)],.016,gold)
    # Drooping cheeks and separated jaw, swept-back locks under the goggles.
    s.skin('Head')
    s.body([(1.495,.145,.143,-.237,0,'698976'),(1.61,.225,.195,-.242,0),
        (1.705,.266,.212,-.222,0),(1.841,.265,.216,-.209,0),
        (1.943,.226,.199,-.177,0),(1.997,.145,.138,-.165,0)],skin,12,.91)
    s.orb((0,-.4,1.551),(.137,.044,.091),'341F25',9,4)
    s.skin('Jaw')
    s.orb((0,-.328,1.478),(.153,.135,.099),'8BAE86',10,5,p=.79)
    s.skin('Head')
    for k in (-1,1):
        s.orb((k*.065,-.443,1.561),(.036,.025,.048),'FFF3C2',7,4,(0,9*k,0),.47)
        s.orb((k*.268,-.211,1.649),(.059,.055,.091),skin,8,4,(0,k*27,0))
        s.orb((k*.285,-.253,1.662),(.026,.02,.048),'577865',6,3)
        for j in range(3):
            s.sweep([(k*x,y+j*.06,z-j*.087,r,r) for x,y,z,r in
                [(.177,-.168,1.912,.053),(.246,-.147,1.866,.089),(.309,-.09,1.872,.061),
                 (.355,-.031,1.937,.006)]],'214758',7)
        for x,y,z,rx,ry,rz,c in [(.116,-.413,1.735,.095,.045,.112,'365550'),
            (.114,-.425,1.741,.074,.053,.093,'FFCD42'),(.094,-.475,1.746,.024,.016,.043,'462622')]:
            s.orb((k*x,y,z),(rx,ry,rz),c,9,5,(0,-8*k,k*16))
        s.orb((k*.088,-.492,1.759),(.009,)*3,glint,5,3)
        s.sweep([(k*x,y,z,r,h) for x,y,z,r,h in [(.008,-.437,1.877,.026,.034),
            (.054,-.458,1.851,.053,.068),(.161,-.438,1.789,.049,.052),
            (.226,-.393,1.767,.025,.012)]],'193948',8)
        tube(s,[(k*.193,-.352,1.918),(k*.27,-.223,1.819),(k*.211,-.01,1.783)],.038,cocoa,7,(1,0,0))
        s.sweep([(k*(.108+.27*t),-.308-t,1.942+t*.49,r,r,c) for t,r,c in
            [(0,.106,cocoa),(.073,.113,leather),(.087,.114,gold),(.103,.105,brass),
             (.105,.086,cocoa),(.11,.076,'164050'),(.122,.061,'237282')]],cocoa,12,(1,0,0))
        s.orb((k*.117,-.429,2.014),(.03,.017,.012),'B0EBDE',6,3,(-25,20*k,12*k))
    tube(s,[(-.064,-.399,1.976),(.064,-.399,1.976)],.022,brass)
    s.body([(1.598,.031,.046,-.49,0),(1.641,.06,.085,-.489,0),(1.693,.053,.065,-.466,0),
            (1.822,.032,.04,-.422,0)],'B4CD92',9)

    s.joint('Copper',(0,.238,.994),(0,.387,1.516),'Back')
    s.skin('Copper')
    s.body([(z,r,r*.81,.399,0,c) for z,r,c in [(.862,.17,cocoa),(.928,.282,copper),
        (1.054,.354,copper),(1.164,.374,copper),(1.173,.392,gold),(1.215,.39,'B36322'),
        (1.229,.37,gold),(1.367,.339,'E88239'),(1.486,.258,brass),(1.51,.205,cocoa)]],copper,14)
    s.joint('Lid',(0,.559,1.51),(0,.405,1.56),'Copper')
    s.skin('Lid')
    s.body([(z,r,r*.84,.399,0,c) for z,r,c in [(1.501,.229,cocoa),(1.527,.238,gold),
        (1.557,.224,copper),(1.634,.105,brass),(1.646,.051,cocoa),(1.698,.055,gold),
        (1.722,.038,copper)]],copper,10)
    s.skin('Copper')
    # Brass dial on the exposed flank by the outlet.
    s.sweep([(x,.357,1.327,r,r,c) for x,r,c in [(.301,.128,cocoa),(.377,.129,brass),(.39,.119,gold),
        (.391,.102,cocoa),(.395,.089,'FFEAB5')]],brass,12)
    s.joint('Needle',(.397,.357,1.327),(.397,.357,1.401),'Copper')
    s.skin('Needle')
    tube(s,[(.399,.366,1.312),(.4,.324,1.397)],.011,'8E2625',6)
    s.skin('Copper')
    s.sweep([(x,y,z,r,r,c) for x,y,z,r,c in [(.211,.424,1.414,.08,cocoa),(.361,.416,1.512,.071,copper),
        (.429,.359,1.614,.058,brass),(.441,.282,1.722,.052,copper),(.421,.252,1.804,.053,gold),
        (.409,.212,1.9,.062,copper),(.455,.166,1.963,.06,brass),(.518,.135,1.982,.064,copper)]],copper,9)
    s.joint('Spout',(.567,.116,2.023),(.654,.084,2.125),'Copper')
    s.skin('Spout')
    s.sweep([(x,y,z,r,r,c) for x,y,z,r,c in [(.485,.15,1.97,.057,copper),(.544,.129,2.009,.095,brass),
        (.568,.116,2.023,.095,gold),(.569,.115,2.024,.071,cocoa),(.516,.14,1.989,.046,dark)]],copper,10)

def boil(rig,pose,clip,t,w,smooth):
    pose('Needle',7*sin(w*3))
    pose('Lid',1.8*sin(w*4))
    if clip in ('Climb','Descend'):
        stroke(rig,pose,clip,t,w,smooth)
        for k,b in ((1,'L'),(-1,'R')):
            pose('Arm_'+b,-33+19*k*cos(w),-k*9)
            pose('Elbow_'+b,-12+7*k*sin(w))
        if clip=='Descend':
            pose('Back',4,3*sin(w),6*cos(w))
            pose('Head',5)
            pose('Copper',11,shift=(0,0,.03))
    elif clip=='Vent':
        load=smooth(.03,.31,t)-smooth(.31,.43,t)
        jet=smooth(.29,.44,t)-smooth(.64,.99,t)
        pose('Back',16*load-9*jet,-6*jet,7*load)
        pose('Head',-6*load-13*jet,9*jet,16*jet)
        pose('Jaw',18*jet)
        pose('Copper',-6*load+9*jet,4*sin(6*w)*jet)
        pose('Lid',-6*load-22*jet+4*cos(7*w)*jet)
        pose('Needle',-60*load+78*jet+8*sin(9*w)*jet)
        for k,b in ((1,'L'),(-1,'R')):
            pose('Arm_'+b,-12*load-41*jet,-k*(15*load+43*jet))
            pose('Elbow_'+b,-23*load+11*jet)
            pose('Wrist_'+b,-9*jet,19*k*jet)
    elif clip=='Walk':
        pose('Copper',2*sin(2*w),3*cos(w))
    elif clip=='Death':
        fall=smooth(.07,.82,t)
        pose('Root',-81*fall,shift=(0,0,.565*fall))
        pose('Lid',-47*fall)
        pose('Needle',-59*fall)

boil.clips={'Climb':24,'Descend':24,'Vent':42}
if __name__=='__main__':
    deliver('Sundew',sundew,plant_motion=flick)
    deliver('MistBrewer',brewer,Frame,pose_hook=boil)
