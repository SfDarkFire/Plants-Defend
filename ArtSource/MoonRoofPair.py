"""Moonlit roof pair. Blender 5.3, background factory startup, from project root."""
from pathlib import Path
import sys
sys.path.insert(0, str(Path(__file__).parent))
from DayCast import *
from PoolPlants import rig
from MistPair import Frame
from MistCrew import toe_clearance, sides

def pomegranate(s):
    rig(s,.34)
    basal(s,'126834','9CD930',.643)
    s.skin('Stalk')
    tube(s,[(0,.04,.067),(0,0,.41)],.139,'589524')
    # Arching basal blades wrap the flower without obscuring its eyes.
    for k,b in sides:
        s.joint('Blade_'+b,(.108*k,-.045,.088),(.45*k,-.246,.221),'Stalk')
        s.skin('Blade_'+b)
        for j in (0,1):
            s.leaf([(k*x*(1+.07*j),y+.32*j,z+.06*j,w,h) for x,y,z,w,h in [
                (.024,-.223,.086,.058,.027),(.187,-.31,.172,.158,.057),
                (.354,-.34,.291,.212,.077),(.507,-.333,.296,.183,.062),
                (.634,-.305,.198,.126,.041),(.703,-.288,.085,.007,.006)]],
                (.19*k,.91,.28),'237E18','C7EA36',8)
    s.skin('Crown')
    s.body([(z,r,r*.973,-.098,0,c) for z,r,c in [
        (.143,.15,'EB6826'),(.202,.267,'FFAE38'),(.328,.349,'FFD96C'),
        (.446,.37,'FFE394'),(.538,.351,'FFCF61'),(.638,.302,'FF9D37'),
        (.718,.229,'FE5924'),(.793,.139,'EA2627'),(.844,.038,'BD1729')]],'FFCB66',20)
    face(s,0,-.441,.454,1.035,'079B6A',1,.008)
    for k,b in sides:
        for i,(x,z) in enumerate([(.23,.369),(.252,.401),(.202,.334)]):
            y=-.098-.97*sqrt(.367**2-x*x-(z-.442)**2)
            s.orb((x*k,y-.003,z),(.016,.01,.015),'EA7225',6,3,(0,0,k*36))
    # Scarlet petals around the cheeks and flame-shaped tips above the eyes.
    for i in range(-3,4):
        a=i*.684
        fl=abs(i)/3
        s.leaf([(r*sin(a),-.069+r*cos(a),z-h*fl,w,d) for r,z,h,w,d in [
            (.157,.22,.02,.068,.023),(.341,.412,.097,.192,.076),
            (.414,.648,.173,.169,.069),(.345,.806,.209,.10,.045),
            (.271,.908,.184,.009,.009)]],(cos(a),-sin(a),0),'AE0C29','FF6137',7)
    s.leaf([(0,y,z,w,h) for y,z,w,h in [(-.298,.667,.125,.032),(-.273,.766,.139,.048),
        (-.187,.859,.067,.039),(-.119,.934,.007,.006)]],(1,0,0),'EC2D25','FF673D',9)
    # Both limbs of the sling share the same hinge so they cannot shear apart.
    s.joint('Fork',(0,.217,.217),(0,.337,.852),'Stalk')
    s.joint('Sling',(0,.337,.852),(0,.06,1.214),'Fork')
    s.joint('Shot',(0,.056,1.43),(0,.056,1.612),'Sling')
    for k,b in sides:
        path=[(.124,.201,.172,.094),(.299,.283,.384,.091),(.501,.291,.649,.082),
              (.613,.263,.844,.077),(.624,.191,1.074,.089),(.57,.118,1.229,.088),(.482,.081,1.306,.083),(.397,.066,1.30,.074)]
        s.skin(lambda j:'Fork' if j<3 else {'Fork':.5,'Sling':.5} if j==3 else 'Sling')
        s.sweep([(x*k,y,z,r,r,c) for (x,y,z,r),c in zip(path,
                 ['1E5D25','519220','80B929','9FD024','78BC22','62A321','96CD25','85BE19'],strict=True)],'649623',10)
        braid=[]
        for i in range(13):
            j=min(i//2,5)
            x,y,z,r=V(path[j]).lerp(V(path[j+1]),i/2-j)
            a=i*1.17
            braid.append(((x+r*.82*cos(a))*k,y+r*.82*sin(a),z,.035,.035))
        s.skin(lambda j:'Fork' if j<6 else {'Fork':.5,'Sling':.5} if j<=6 else 'Sling')
        s.sweep(braid,'ACD92C',5)
        s.skin('Sling')
        s.orb((k*.486,.075,1.308),(.088,.108,.095),'6DA620',7,4)
        for ang in (0,1):
            s.leaf([(k*(.57+x),.106-.072*x,z+ang*x*.86,w,h) for x,z,w,h in [
                (0,1.18,.026,.008),(.076,1.247,.079,.025),(.145,1.253,.084,.03),
                (.229,1.188,.005,.004)]],(.15,-.6,.79),'40891C','B3DE2B',6)
    # A deep scalloped cradle. The rim rises toward both forks.
    rings=[(.032,.972,.0,'246517'),(.229,1.012,.045,'388A17'),(.359,1.088,.096,'74BE24'),
           (.476,1.182,.16,'ABE329'),(.529,1.232,.177,'DEEE39'),(.511,1.254,.178,'B3D42C'),
           (.448,1.219,.15,'719F19'),(.279,1.119,.041,'4B7D18'),(.021,1.067,0,'408C13')]
    aa=[tau*i/20 for i in range(20)]
    s.loft([[(r*sin(a),.056-r*.896*cos(a),z+d*sin(a)**2) for a in aa] for r,z,d,c in rings],
           lambda i,j:tint(rings[j][3],1.13 if i%4==0 else .97),'sling')
    s.skin('Shot')
    s.body([(1.43+z,r,r,.056,0,c) for z,r,c in [
        (-.351,.09,'8F0E28'),(-.301,.226,'B90B25'),(-.197,.325,'D31329'),(-.057,.363,'DE1428'),
        (.076,.351,'F41C38'),(.192,.291,'FD3941'),(.266,.18,'E62930'),(.299,.086,'B8122C')]],'DB122C',24)
    s.body([(1.708,.103,.103,.056,0,'BD0C24'),(1.759,.072,.072,.056,0),
            (1.796,.094,.094,.056,0),(1.803,.066,.066,.056,0,'901A23')],'FF5B20',12)
    for i in range(6):
        a=tau*i/6
        s.leaf([(r*sin(a),.056-r*cos(a),z,w,h) for r,z,w,h in [
            (.058,1.727,.031,.013),(.08,1.783,.046,.017),(.11,1.827,.037,.014),
            (.152,1.847,.009,.005)]],(cos(a),sin(a),0),'D62C15','FF9825',7)
    # Split skin and a curved inset of ruby arils. Coordinates in fruit-local polar space.
    def patch(a,z,r):
        return (sin(a)*r,.056-cos(a)*r,1.43+z)
    seam=[(-.166,.35,.024,.316),(-.103,.415,.173,.354),(-.02,.542,.247,.362),
          (.066,.708,.256,.351),(.141,.796,.189,.322),(.214,.925,.055,.262)]
    for extra,off,c in [(.062,.005,'FFAB58'),(0,.015,'820627')]:
        s.loft([[patch(a+(w+extra)*cos(t),z,r+off+.018*sin(t)) for t in aa[::3]]
                for z,a,w,r in seam],c,'split')
    for z,a,w,r in seam[1:-1]:
        for da in (-.11,.105):
            x,y,h=patch(a+da,z,r+.029)
            s.orb((x,y,h),(.039,.032,.048),'FF143F',6,4,(0,15,(a+da)*57))
            s.orb((x+.012,y-.024,h+.022),(.012,.009,.012),'FFA6B7',5,3)
    s.orb((-.172,-.216,1.586),(.046,.013,.022),'FF9290',8,3,(-32,14,-33))

def hurl(name,pose,clip,t,w,smooth):
    breathe=sin(w) if clip=='Idle' else 0
    pull=snap=gone=0
    if clip=='Attack':
        f=48*t
        pull=smooth(0,14,f)-smooth(14,22,f)
        snap=smooth(17,24,f)-smooth(24,37,f)
        gone=smooth(21,22,f)-smooth(36,47,f)
    fall=smooth(.03,.81,t) if clip=='Death' else 0
    pose('Stalk',2*breathe-6*pull+6*snap,25*fall,shift=(0,0,.015*breathe-.046*pull))
    pose('Crown',-2*breathe+4*pull-6*snap+45*fall,0,5*breathe)
    for k,b in sides:
        pose('Blade_'+b,3*breathe-6*pull,k*(8*pull-12*snap+23*fall))
    pose('Fork',1.8*breathe-27*pull+21*snap+18*fall)
    pose('Sling',-3*breathe+14*pull-26*snap+26*fall)
    pose('Shot',scale=(1-.999*max(gone,fall),)*3)
    if clip=='Death':pose('Root',scale=(1-.988*smooth(.52,1,t),)*3)
hurl.clips={'Attack':48}

steel='415A70'
brass='F3A137'
gold='FFDC77'
jean='293E5E'
skin='ACBF89'
cuff='B35926'
hide='75371F'

def riveter(s):
    s.bones_only=True
    gardener(s)
    s.bones_only=False
    s.skin('Pelvis')
    s.body([(.623,.256,.181,.074,0),(.684,.304,.243,.047,0),(.907,.293,.255,.033,0)],jean,10,.73)
    s.skin('Back')
    s.body([(.803,.287,.24,.046,0),(.949,.321,.28,.009,0),(1.136,.334,.244,-.022,0,steel),
            (1.31,.324,.214,-.068,0),(1.39,.19,.124,-.082,0)],jean,12,.79)
    tube(s,[(0,-.071,1.254),(0,-.181,1.553)],.114,skin,9,(1,0,0))
    # Tabbed bib in front, with narrow shoulder straps and a rolled hem.
    s.body([(.664,.269,.047,-.207,0,hide),(.686,.289,.055,-.206,0,cuff),
            (.784,.278,.047,-.226,0),(.97,.264,.063,-.243,0),
            (1.184,.195,.037,-.266,0),(1.226,.189,.044,-.252,0,cuff)],'A04D24',10,.43)
    for k,b in sides:
        x=.15*k
        s.skin('Thigh_'+b)
        s.body([(.442,.124,.136,-.056,x),(.509,.126,.143,-.052,x),(.73,.137,.171,.061,x)],jean,8,.75)
        s.skin('Knee_'+b)
        s.body([(.12,.099,.12,.046,x),(.325,.125,.133,.003,x),
                (.336,.146,.155,-.008,x,steel),(.399,.143,.152,-.036,x,steel),
                (.421,.129,.135,-.04,x),(.524,.13,.137,-.052,x)],jean,8,.77)
        s.skin('Shoe_'+b)
        s.body([(0,.132,.209,-.078,x,'301D23'),(.053,.141,.217,-.078,x,'251D20'),
                (.074,.137,.212,-.077,x,cuff),(.124,.139,.206,-.071,x,'60301D'),
                (.171,.125,.178,-.057,x,'874128'),(.269,.113,.108,.02,x)],'472729',9,.61)
        s.orb((x,-.168,.171),(.092,.044,.024),cuff,6,3,(29,0,0),.45)
        s.skin('Back')
        s.sweep([(x*k,y,z,.048,.024,c) for x,y,z,c in [(.219,.251,1.078,hide),(.234,.119,1.309,cuff),
                (.221,-.066,1.392,hide),(.196,-.22,1.324,cuff),(.149,-.298,1.197,hide)]],hide,6,(1,0,0))
        s.orb((.154*k,-.316,1.196),(.032,.016,.03),brass,6,3)
        s.skin('Arm_'+b)
        s.sweep([(k*x,y,z,r,r,c) for x,y,z,r,c in [
            (.227,-.055,1.314,.083,steel),(.328,-.051,1.272,.154,'405B79'),
            (.373,-.054,1.14,.135,jean),(.385,-.079,1.129,.151,steel),
            (.392,-.089,1.051,.15,'698198'),(.397,-.098,1.031,.109,jean)]],jean,9,(1,0,0))
        s.skin('Elbow_'+b)
        s.sweep([(k*x,y,z,r,r,c) for x,y,z,r,c in [(.384,-.066,1.087,.084,'69845E'),
            (.392,-.117,1.003,.126,skin),(.371,-.234,.982,.123,'C5CD95'),
            (.307,-.351,.969,.091,'7F916D')]],skin,8,(1,0,0))
        s.skin('Wrist_'+b)
        s.sweep([(k*x,y,.974,r,r,c) for x,y,r,c in [(.344,-.27,.131,hide),
            (.327,-.299,.147,cuff),(.295,-.344,.127,hide),(.258,-.401,.092,cuff)]],cuff,8,(1,0,0))
    # Rolled lip and brass corner studs on the apron pocket.
    s.skin('Back')
    s.body([(.706,.132,.022,-.264,0,hide),(.765,.168,.026,-.269,0),
            (.832,.167,.031,-.282,0,cuff)],'AC5924',8,.55)
    for k,b in sides:
        s.skin('Back')
        for x,y,z in [(.142,-.31,.811),(.237,-.251,.714)]:
            s.orb((k*x,y,z),(.021,.017,.021),brass,6,3)
        s.skin('Shoe_'+b)
        x=k*.15
        s.orb((x,-.177,.188),(.041,.027,.02),brass,6,3,(29,0,0),.5)
        for j in (-1,0,1):
            s.orb((x+j*.078,-.269,.043),(.022,.021,.012),'B16C34',6,3)
    # Both hands and the crimping press travel on a common axis.
    s.joint('Press',(0,-.102,1.001),(0,-.502,.976),'Back')
    s.joint('Punch',(0,-.531,1.124),(0,-.531,1.218),'Press')
    s.skin('Press')
    for k,b in sides:
        s.orb((k*.201,-.48,.962),(.133,.118,.123),hide,8,4,p=.65)
        for j in range(3):
            s.orb((k*.167,-.566,1.019-j*.062),(.084,.049,.036),cuff,6,3,p=.60)
        s.orb((k*.171,-.453,1.063),(.055,.058,.081),'D98139',6,4,(26,-k*24,0))
    # C-shaped cast frame with a cool steel anvil and a sliding piston.
    for x,z,w,h in [(-.107,1.009,.042,.154),(.0,1.145,.139,.042),(.0,.884,.139,.047)]:
        s.orb((x,-.536,z),(w,.072,h),brass,8,4,p=.33)
    s.orb((-.106,-.613,1.098),(.019,.011,.021),gold,6,3)
    s.body([(.915,.046,.046,-.541,.048),(.976,.049,.049,-.541,.048),
            (.989,.076,.076,-.541,.048,'ADC4CD'),(1.014,.055,.055,-.541,.048,'EEF1DB')],steel,9)
    s.skin('Punch')
    s.body([(1.058,.057,.057,-.541,.048,'BFCBCC'),(1.089,.04,.04,-.541,.048),
            (1.223,.034,.034,-.541,.048), (1.234,.081,.081,-.541,.048,brass),
            (1.276,.082,.082,-.541,.048,gold)],'663F2B',9)
    # Pack and individually removable plates. Each face has an enamel inset and brass border.
    s.skin('Back')
    s.orb((0,.273,1.133),(.337,.102,.35),hide,9,5,p=.4)
    for i in range(3):
        y=.326+i*.081
        z=1.367-i*.063
        key='Plate'+str(i)
        s.joint(key,(0,y,z),(0,y,z+.23),'Back')
        s.skin(key)
        corners=[(-.344,-.195),(-.346,.223),(-.287,.285),(0,.317),(.287,.285),
                 (.346,.223),(.344,-.195),(.268,-.267),(-.268,-.267)]
        s.loft([[(x*u,y+v-.53*x*x,z+h*u) for x,h in corners] for u,v in
            [(.83,-.032),(1,-.027),(1,.024),(.978,.036),(.902,.037),(.879,.029),(.81,.031)]],
            lambda j,a:['0F6564',brass,'9D4F1F',gold,brass,'1A676D','17888D'][a],'enamel')
        for k,b in sides:
            for h in (.197,-.178):
                s.orb((.249*k,y+.006,z+h),(.026,.017,.026),gold,5,3)
    s.skin('Head')
    s.body([(1.439,.173,.173,-.22,0,'799168'),(1.595,.241,.205,-.227,0),
        (1.71,.245,.21,-.205,0),(1.83,.24,.19,-.192,0),(1.955,.18,.156,-.177,0)],skin,12,.8)
    s.orb((0,-.407,1.546),(.15,.038,.058),'391F24',8,4)
    s.skin('Jaw')
    s.orb((0,-.322,1.454),(.191,.145,.105),'98AD83',10,5,p=.6)
    s.orb((.095,-.451,1.554),(.036,.024,.052),ivory,7,4,(0,-8,0),.62)
    s.skin('Head')
    for k,b in sides:
        s.orb((.235*k,-.207,1.646),(.065,.067,.088),skin,7,4,(0,18*k,0))
        s.orb((.251*k,-.26,1.655),(.03,.017,.046),'607762',6,3)
        for x,y,z,r,h,d,c in [(.105,-.395,1.723,.093,.042,.099,'506254'),
             (.103,-.41,1.721,.076,.045,.086,'FFC927'),(.086,-.452,1.713,.02,.012,.033,'34262A')]:
            s.orb((x*k,y,z),(r,h,d),c,8,4,(2,-10*k,16*k))
        s.sweep([(k*x,y,z,r,h) for x,y,z,r,h in [(.009,-.429,1.833,.029,.03),
                (.055,-.448,1.826,.058,.052),(.183,-.404,1.765,.051,.056),(.231,-.336,1.76,.013,.024)]],jean,7)
        for j in (0,1):
            s.sweep([(x*k,y+j*.073,z-j*.069,r,r) for x,y,z,r in
                [(.163,-.213,1.887,.062),(.232,-.213,1.819,.085),(.282,-.141,1.782,.057),
                 (.301,-.083,1.848,.009)]],jean if j else steel,6)
    s.body([(1.572,.03,.044,-.49,0),(1.637,.073,.085,-.472,0),
            (1.718,.043,.063,-.44,0),(1.792,.025,.026,-.397,0)],'C4CC91',9)
    # Rolled brick-orange watch cap, brass goggles with blue reflections.
    s.body([(1.825,.237,.213,-.188,0,'803921'),(1.886,.273,.245,-.177,0),
        (2.016,.246,.22,-.167,0,'FC7127'),(2.107,.197,.16,-.134,-.026,'E75A18'),
        (2.147,.044,.062,-.105,-.046)],'C9491E',16)
    s.body([(1.834,.257,.231,-.186,0,'A93918'),(1.859,.286,.247,-.186,0),
        (1.955,.286,.246,-.178,0,'FF832D'),(1.976,.247,.22,-.161,0,'C84916')],'EA571C',16)
    oval(s,0,-.187,1.874,.293,.249,.027,hide,14)
    tube(s,[(-.09,-.46,1.902),(0,-.483,1.928),(.09,-.46,1.902)],.023,brass,6,(0,0,1))
    for k,b in sides:
        for dy,r,col in [(0,.124,'5F301E'),(-.036,.112,brass),(-.056,.088,'132736')]:
            s.orb((k*.131,-.421+dy,1.936),(r,.036,r),col,10,4,(-17,0,k*19),.87)
        s.orb((k*.131-.019,-.512,1.963),(.043,.008,.016),'61BABC',6,3,(-10,-32,k*19))
        # A soft curl behind each ear.
        s.sweep([(x*k,y,z,r,r) for x,y,z,r in [(.206,-.137,1.794,.05),(.249,-.081,1.727,.078),
                (.225,.013,1.694,.072),(.196,.061,1.73,.014)]],jean,6)
        for j in range(3):
            a=.936+j*.209
            tube(s,[(k*sin(a)*.286,-.185-.246*cos(a),1.904),
                    (k*sin(a)*.285,-.177-.246*cos(a),1.955)],.009,'C24612',4)

def work(rig,pose,clip,t,w,smooth):
    walking=clip=='Walk'
    if walking:toe_clearance(rig,t)
    for k,b in sides:
        pose('Arm_'+b)
        pose('Elbow_'+b)
        pose('Wrist_'+b)
    if walking or clip=='Idle':
        pose('Press',3*sin(w*2) if walking else 2*sin(w))
        if walking:
            pose('Back',3+1.6*sin(2*w),1.5*sin(w),3*cos(w))
            pose('Head',-3+2*sin(2*w+.8),-4*sin(w),-3*cos(w))
    if clip=='Attack':
        load=smooth(.03,.24,t)-smooth(.24,.48,t)
        hit=smooth(.24,.48,t)-smooth(.54,.97,t)
        pose('Back',-11*load+23*hit,shift=(0,-.14*hit,0))
        pose('Head',11*load-27*hit,shift=(0,-.165*hit,.016*hit))
        pose('Press',10*hit,shift=(0,.028*hit,-.038*hit))
        pose('Jaw',46*(smooth(.12,.36,t)-smooth(.47,.59,t)))
    if clip.startswith('Rivet'):
        current=3-int(clip[-1])
        for i in range(current+1,3):pose('Plate'+str(i),scale=(.001,)*3)
        reach=smooth(.27,.58,t)-smooth(.72,.99,t)
        strike=smooth(.58,.65,t)-smooth(.665,.77,t)
        pose('Back',8*reach-5*strike,shift=(0,-.059*reach,0))
        pose('Head',-7*reach+8*strike,0,-15*sin(pi*t)**2)
        for k,b in sides:
            pose('Elbow_'+b,-11*reach,shift=(0,-.055*reach,0))
        pose('Press',-11*reach+3*strike,shift=(0,-.062*reach,0))
        pose('Punch',shift=(0,0,-.052*strike))
        # The powered tool draws a spare around the shoulder, then sets it on the next coat.
        u=smooth(.06,.573,t)
        y=.326+current*.081
        z=1.367-current*.063
        pose('Plate'+str(current),0,-20*sin(pi*u),-83*sin(pi*u),
             (.722*sin(pi*u),(-.724-y)*u,.218*sin(pi*u)+(1.096-z)*u),
             (1-.999*smooth(.65,.674,t),)*3)
    if clip=='Death':
        fall=smooth(.061,.82,t)
        pose('Root',-86*fall)
        pose('Back',-8*fall)
        pose('Head',-9*fall,7*fall)
        pose('Press',-31*fall)
        for k,b in sides:pose('Elbow_'+b,-31*fall)
work.clips={'Rivet1':45,'Rivet2':45,'Rivet3':45}

def ground_fall(scene,rig,obj):
    # The support point moves from the heels to the pack. Bake it on every frame.
    rig.animation_data.action=bpy.data.actions['Death']
    root=rig.pose.bones['Root']
    basis=root.bone.matrix_local.to_quaternion().inverted()
    for frame in range(1,35):
        scene.frame_set(frame)
        deps=bpy.context.evaluated_depsgraph_get()
        lowest=min(v.co.z for v in obj.evaluated_get(deps).data.vertices)
        root.location+=basis @ V((0,0,-lowest))
        root.keyframe_insert(data_path='location',frame=frame,group=root.name)
    rig.animation_data.action=bpy.data.actions['Idle']

if __name__=='__main__':
    deliver('Pomegranate',pomegranate,plant_motion=hurl)
    deliver('Riveter',riveter,Frame,pose_hook=work,post_animate=ground_fall)
