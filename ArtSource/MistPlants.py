"""Blender background authoring of the four remaining night pool plants."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *
from PoolPlants import rig,bead

jade='1C7147'
light='B6DB48'
honey='FFAE25'
brass='DA6A1C'
wood='873C1E'
shell='DE662A'
sides=((1,'L'),(-1,'R'))

def smile(s,y,z,b=1,stern=0,whistle=False,lip=0):
    for k in (-1,1):
        def eye(x,d,h,rx,ry,rz,c,n=10,m=5):
            s.orb((k*b*x,y+d*b,z+h*b),(rx*b,ry*b,rz*b),c,n,m,(-6,-k*stern*18,k*15))
        eye(.129,.021,0,.112,.046,.092,'552623')
        eye(.129,.012,-.007,.106,.045,.086,ivory)
        eye(.112,-.018,-.009,.069,.032,.072,'127245' if not whistle else '0D8EA2')
        eye(.103,-.042,0,.046,.021,.054,'0C2831',8,4)
        eye(.091,-.063,.022,.018,.009,.018,'FFFFFF',6,4)
        if whistle:
            for j in range(2):
                tube(s,[(k*b*.2,y,z+.04*b),(k*b*(.258+.012*j),y+.034,z+(.098-.041*j)*b)],.011,'672D32',5)
        else:
            s.sweep([(x*k*b,y+d*b,z+(v+u*stern)*b,r*b,r*b) for x,d,v,u,r in [
                 (.039,-.029,.11,-.074,.01),(.102,-.019,.138,-.062,.026),
                 (.203,.018,.132,.007,.023),(.266,.045,.095,.073,.008)]],'57211A',7)
        for x,d,h in [(.223,.063,-.087),(.248,.08,-.061),(.267,.103,-.097)]:
            if not whistle: eye(x,d,h,.014,.013,.012,'BC4729',6,3)
    if whistle:
        s.orb((0,y-.012,z-.105*b),(.049,.036,.044),'FF9652',8,5)
        s.orb((0,y-.044,z-.105*b),(.026,.012,.022),'853622',8,4)
    else:
        tube(s,[(x*b,y+lip-.017*b,z+v*b) for x,v in [(-.075,-.115),(-.045,-.13),(0,-.135),(.048,-.13),(.075,-.115)]],.009*b,'62202A',6)

def cattail(s):
    rig(s,.465)
    s.skin('Root')
    # Three reeds braided around an unsinkable heart.
    s.body([(0,.305,.315,0,0),(.066,.5,.5,0,0),(.116,.385,.385,0,0)],jade,14)
    for j in range(3):
        path=[]
        for i in range(37):
            a=tau*i/36
            u=a*4+tau*j/3
            r=.461+.063*sin(u)
            path.append((r*sin(a),r*cos(a),.124+.062*cos(u),.062,.061,blend(jade,light,.53+.4*cos(u))))
        s.sweep(path,jade,6,(0,0,1))
    for x,y,z,r in [(.234,-.351,.215,.062),(-.33,-.314,.229,.05),(.022,-.509,.232,.053),(-.437,.121,.207,.04)]:
        bead(s,x,y,z,r,'35EFE2')
    s.skin('Stalk')
    tube(s,[(0,0,.07),(0,0,.37),(0,0,.52)],.072,'809F30',9)
    for k,_ in sides:
        for i in range(4):
            R=[.56,.84,.78,.62][i]
            H=[1.43,1.197,.628,.386][i]
            sy=.24-i*.079
            s.leaf([(k*x*R,sy*u,z*H+.096*(1-u),w,d) for x,z,u,w,d in
                [(.08,.02,0,.037,.02),(.31,.59,.46,.085,.033),(.617,.892,.7,.073,.028),
                 (.83,.98,.92,.043,.018),(1,.923,1,.005,.003)]],(.24*k,1,.12),jade,light,8)
    s.skin('Crown')
    s.body([(z,r,r*.9,0,0,c) for z,r,c in [
        (.374,.071,wood),(.428,.196,'AE4822'),(.5,.263,'D85F2A'),(.671,.301,'FF9948'),
        (.832,.288,'FF9740'),(.947,.289,'C35D21'),(1.197,.262,'B25524'),
        (1.271,.209,'D2702E'),(1.307,.104,'ED8838')]],wood,18,.89)
    s.orb((0,0,1.308),(.053,.054,.084),wood,9,5)
    smile(s,-.265,.773,.898)
    for i in range(5):
        a=(i-2)*.303
        s.leaf([(.165+t*.289*cos(a+.35),-.132+.035*i+.027*t,1.092+.283*t*sin(a+.35),w,d)
                for t,w,d in [(0,.018,.011),(.5,.057,.032),(.8,.041,.019),(1,.003,.003)]],
                (-.36,.66,.82),'DF9248','FFF9C9',7)
    for k,b in sides:
        name='Horn_'+b
        s.joint(name,(k*.257,0,.723),(k*.772,-.2,.835),'Crown')
        s.skin(name)
        # Paired cross-sections share a normal across the lip. Reversing the
        # sweep tangent on the return path would seal the bell with a twisted cap.
        bell=[(.243,0,.723,.062,.02,wood),(.287,0,.723,.083,.05,honey),
              (.324,0,.725,.076,.08,brass),(.348,0,.732,.055,.18,'577B24'),
              (.463,-.022,.782,.086,.39,'78A132'),(.565,-.083,.837,.135,.78,'A5BD36'),
              (.645,-.19,.876,.196,1.04,'739B34'),(.672,-.236,.892,.216,1.073,'FE7C2C'),
              (.685,-.258,.899,.206,1.073,'FFDC68'),(.686,-.259,.899,.179,1.073,'FFAF28'),
              (.658,-.209,.889,.163,1.055,'F58B13'),(.605,-.132,.857,.103,.971,'CB5B14'),
              (.55,-.08,.82,.055,.87,'662018')]
        rings=[]
        for x,y,z,r,theta,_ in bell:
            axis=V((k*cos(theta),-sin(theta),.19)).normalized()
            a=V((sin(theta),k*cos(theta),0))
            b=axis.cross(a)
            rings.append([V((k*x,y,z))+r*(a*cos(i*tau/16)+b*sin(i*tau/16)) for i in range(16)])
        s.loft(rings,lambda i,j:bell[j][-1],'bell')

def windflower(s):
    rig(s,.746)
    basal(s,jade,light,.664)
    s.skin('Stalk')
    s.sweep([(x,y,z,r,r) for x,y,z,r in [(0,0,.093,.092),(.094,0,.237,.088),(.02,0,.384,.079),
        (-.09,.016,.512,.077),(-.061,.012,.669,.07),(0,.018,.941,.103)]],'9DB82F',9)
    s.skin('Crown')
    s.orb((0,.042,.958),(.229,.185,.217),jade,12,6)
    s.joint('Rotor',(0,0,.969),(0,-.18,.969),'Crown')
    s.skin('Rotor')
    # Each curled blade has a broad ivory surface and an inlaid aquamarine vein.
    for i in range(6):
        a=tau*i/6
        def blade(x,y,z):
            return (cos(a)*x+sin(a)*z,y,.969-sin(a)*x+cos(a)*z)
        path=[(0,.086,.093,.036,'B4569A'),(-.029,.03,.225,.113,'FFE58A'),
              (-.015,-.029,.361,.206,'FFF3DB'),(.039,-.06,.516,.248,'EDABD9'),
              (.152,-.071,.63,.197,'BD5ADE'),(.155,-.042,.717,.138,'9424AE'),
              (.077,-.004,.752,.061,'9A36AE'),(-.043,.041,.731,.006,'6C2288')]
        s.sweep([(*blade(x,y,z),w,.051 if w>.1 else w*.39,c) for x,y,z,w,c in path],jade,12,(1,0,0))
        s.sweep([(*blade(x,y-.046,z),r,r) for x,y,z,r in [(0,.015,.218,.006),(-.044,-.031,.368,.013),
            (.014,-.061,.518,.012),(.136,-.07,.625,.007),(.158,-.037,.675,.003)]],'2DBABC',6)
        for j in (0,1,2):
            th=a+tau*j/18
            def pollen(r,y):return (sin(th)*r,y,.969+cos(th)*r)
            tube(s,[pollen(.2,-.11),pollen(.294,-.164)],.013,brass,5)
            s.orb(pollen(.307,-.169),(.036,.033,.039),honey,7,4)
    s.skin('Crown')
    s.body([(z,r,r*.65,-.157,0,c) for z,r,c in [(.759,.075,'F0872B'),(.792,.174,honey),
        (.884,.242,'FFCF55'),(.99,.253,'FFE188'),(1.074,.228,'FFE787'),(1.146,.167,honey),
        (1.178,.062,brass)]],honey,14)
    smile(s,-.314,.982,.788,0,True)

def husk(s,r,h,z,x=0,y=0):
    # Longitudinal ribs on the shell converge at a pointed, pale crown.
    bands=[(.012,.39,'983314'),(.11,.751,'AC421B'),(.315,.983,'E8752C'),(.53,1,'F19447'),
           (.729,.823,'E27028'),(.854,.536,'B84B19'),(.93,.276,'FFAE45'),(1,.044,'FFE098')]
    def pt(i,j):
        t,c,_=bands[j]
        a=tau*i/28
        f=(.953 if i%2 else 1)*c*r
        return (x+sin(a)*f,y-cos(a)*f*.866,z+t*h)
    s.loft([[pt(i,j) for i in range(28)] for j in range(len(bands))],
           lambda i,j:tint(bands[j][2],.83 if i%2 else 1.095),'shell')

def cup(s,r,z,y):
    # The leaves fold around the nut, with a toothed upper edge.
    for j in range(9):
        a=tau*j/9
        s.leaf([(sin(a+.23*t)*t*r,y-cos(a+.23*t)*t*r,z+r*h*(1-.54*max(0,cos(a)) if r>.5 else 1),w*r,d*r) for t,h,w,d in [
            (.065,0,.063,.029),(.43,.076,.31,.095),(.785,.26,.327,.099),
            (.878,.357,.236,.065),(.954,.367,.214,.048),(1,.482,.017,.007)]],
            (cos(a),sin(a),-.2),'337936','C6D932',7)

def hazel(s):
    rig(s,.35)
    basal(s,'266431','92CE36',.713)
    s.skin('Root')
    cup(s,.682,.083,0)
    s.skin('Stalk')
    tube(s,[(0,.04,.098),(0,.03,.233)],.107,'528837',8)
    s.skin('Crown')
    husk(s,.466,.64,.156,0,-.078)
    smile(s,-.476,.494,1.071,1,lip=.033)
    s.joint('Bough',(0,.238,.327),(0,.424,.898),'Stalk')
    s.joint('Sling',(0,.424,.898),(0,.067,1.058),'Bough')
    s.joint('Nut',(0,.031,1.201),(0,.031,1.341),'Sling')
    s.skin('Bough')
    s.sweep([(0,y,z,r,r,c) for y,z,r,c in [(.226,.211,.116,wood),(.395,.358,.103,'69371F'),
         (.481,.575,.082,'985329'),(.465,.735,.071,'AF5824'),(.425,.898,.061,wood)]],wood,9,(1,0,0))
    oval(s,0,.476,.659,.099,.098,.024,honey,10)
    oval(s,0,.47,.721,.094,.093,.019,brass,10)
    s.skin('Sling')
    for k in (-1,1):
        s.sweep([(k*x,y,z,w,w) for x,y,z,w in [(0,.437,.816,.061),(.084,.381,.928,.054),
             (.258,.22,.964,.041),(.334,.09,1.038,.035),(.34,.056,1.14,.028)]],'A7572C',8)
    tube(s,[(0,.423,.843),(0,.345,.95),(0,.086,1.038)],.056,jade,8,(1,0,0))
    cup(s,.37,1.011,.032)
    s.skin('Nut')
    husk(s,.242,.337,1.035,0,.031)

def rootpot(s):
    s.joint("Root",(0,0,0),(0,0,.112))
    s.joint("Bowl",(0,0,.079),(0,0,.395),"Root")
    s.skin('Bowl')
    s.body([(z,r,r*.936,0,0,c) for z,r,c in [
        (.024,.358,wood),(.065,.491,'A34120'),(.116,.559,shell),(.212,.608,'FF9645'),
        (.281,.641,'FF9B55'),(.352,.649,brass),(.378,.651,wood),(.384,.68,honey),
        (.398,.694,shell),(.466,.694,shell),(.485,.685,honey),(.496,.651,'FFBC51'),
        (.482,.586,'E98233'),(.414,.561,'8A3822'),(.357,.538,'5B2D24')]],shell,30)
    s.body([(.329,.52,.49,0,0),(.422,.574,.536,0,0),(.444,.454,.428,0,0)],'633325',25)
    for i in range(18):
        a=tau*i/18
        s.orb((.691*sin(a),-.648*cos(a),.432),(.101,.018,.042),'19CEAE',8,4,(0,0,i*20),1.25)
        s.orb((.488*sin(a),-.458*cos(a),.439),(.067,.041,.023),'84402B' if i%2 else '743724',6,3,(0,0,i*20))
    smile(s,-.594,.255,.918,.84,lip=.077)
    for k,b in sides:
        s.leaf([(k*x,.08,z,w,d) for x,z,w,d in [(.33,.117,.037,.023),(.59,.208,.18,.065),
             (.758,.296,.113,.053),(.868,.301,.009,.007)]],(0,1,.175),jade,light,9)
        for j in (0,1):
            tag='Tendril_'+b+str(j)
            a=.736+j*1.487
            def point(d,x,z):return (k*(sin(a)*d+cos(a)*x),-cos(a)*d+sin(a)*x,z)
            s.orb(point(.514,0,.142),(.144,.076,.109),'AD4E24',9,4,(0,0,42*k+85*k*j))
            s.joint(tag,point(.484,0,.129),point(.819,.036,.062),'Bowl')
            s.skin(tag)
            s.sweep([(*point(u,v,z),r,r,c) for u,v,z,r,c in [
                (.489,0,.128,.086,'6E351C'),(.576,0,.13,.087,wood),
                (.663,-.027,.073,.064,'A95826'),(.728,-.016,.052,.049,'CA7638'),
                (.776,.047,.045,.039,'A95825'),(.843,.098,.039,.037,'984D22'),
                (.888,.072,.062,.025,'B86226'),(.884,.05,.101,.006,'FFBE52')]],wood,9,(0,0,1))
            s.skin('Bowl')
    # A stable socket independent of the hit reaction.
    s.joint('Soil',(0,0,.444),(0,0,.552),'Root')
    s.skin('Soil')
    s.orb((0,0,.426),(.288,.27,.019),'633425',9,3)

def motion(name,pose,clip,t,w,smooth):
    idle=clip=='Idle'
    attack=clip=='Attack'
    dying=clip=='Death'
    load=(smooth(0,.31,t)-smooth(.31,.53,t)) if attack else 0
    pulse=(smooth(.3,.55,t)-smooth(.56,.91,t)) if attack else 0
    bow=smooth(.04,.77,t) if dying else 0
    if dying: pose('Root',scale=(1-.985*smooth(.52,1,t),)*3)
    if name=='Rootpot':
        pose('Bowl',scale=(1+.04*load,1+.04*load,1-.115*load+.037*pulse-.53*bow))
        for k,b in sides:
            for j in (0,1):
                pose('Tendril_'+b+str(j),0,0,k*(4*sin(w+j) if idle else 22*load-11*pulse-39*bow))
        return
    pose('Stalk',1.8*sin(w) if idle else -4*load+5*pulse+(37 if name=='Windflower' else 13)*bow,2*cos(w) if idle else 12*bow,
         shift=(0,0,.017*sin(w) if idle else -.034*load))
    pose('Crown',-2*sin(w) if idle else 16*bow,2*sin(w) if idle else 12*bow,5*sin(w) if idle else 0)
    if name=='Cattail':
        for k,b in sides:
            pose('Horn_'+b,0,k*(5*sin(w-.4) if idle else 18*load-21*pulse+40*bow),
                 k*(27*load-24*pulse),scale=(1+.13*pulse,)*3)
    if name=='Windflower':
        # The face stays on the stalk while the wreathed rotor turns twice.
        pose('Rotor',0,14*sin(w) if idle else 720*smooth(0,1,t) if attack else 112*bow)
    if name=='Hazel':
        pose('Bough',3*sin(w-.5) if idle else -31*load+49*pulse+20*bow)
        pose('Sling',-2*sin(w) if idle else 13*load-21*pulse)
        gone=(smooth(9/21,10/21,t)-smooth(.79,1,t)) if attack else bow
        pose('Nut',scale=(1-.975*gone,)*3)

if __name__=='__main__':
    for name,fn in [('Cattail',cattail),('Windflower',windflower),('Hazel',hazel),('Rootpot',rootpot)]:
        deliver(name,fn,plant_motion=motion)
