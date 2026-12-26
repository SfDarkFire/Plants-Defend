"""Vertex painted daytime pool plants, authored in a separate Blender process."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from DayCast import *

honey='FFAE25'
mint='23FFE9'
brass='BE6323'

def rig(s,z):
    s.joint("Root",(0,0,0),(0,0,.1))
    s.joint("Stalk",(0,0,.084),(0,0,z),"Root")
    s.joint("Crown",(0,0,z),(0,0,z+.31),"Stalk")
    s.skin('Stalk')

def bead(s,x,y,z,r,c):
    s.orb((x,y,z),(r,r,r),c,9,5)
    s.orb((x-.3*r,y-.856*r,z+.42*r),(.26*r,.081*r,.17*r),'FFFFEA',6,3,(-22,0,-13))

def bloom(s):
    rig(s,.584)
    basal(s,'16604B','96DE3C',.71)
    s.skin('Stalk')
    s.body([(.093,.173,.162,0,0),(.251,.314,.267,0,0),(.409,.216,.209,0,0)],'49BC5A',12)
    for k in (-1,1):
        s.sweep([(x*k,-.23,z,w,w) for x,z,w in [(.22,.136,.049),(.43,.279,.085),(.593,.311,.087),
                (.706,.266,.074),(.716,.174,.059),(.663,.161,.038),(.64,.212,.009)]],'60C063',8)
        for j in range(2):
            s.orb((k*(.234+j*.087),-.35,.239+.044*j),(.051,.055,.048),honey,7,4)
    s.skin('Crown')
    s.body([(.254,.149,.158,-.047,0,'C13246'),(.383,.363,.309,-.055,0,'FF7052'),
            (.524,.407,.368,-.051,0,'FFBF8A'),(.684,.393,.365,-.042,0,'FFE1B7'),
            (.789,.297,.243,-.024,0,'FF9872'),(.868,.161,.174,.006,0,'D62252')],'FF906A',16,.84)
    face(s,0,-.418,.601,.976,'058A76',.13)
    # Fluted petals with a pinched base and rolled rim.
    for j in range(7):
        a=tau*j/7
        r=.86 if j==0 else .88 if j in (1,6) else 1
        def p(u,v,z):
            return V((u*sin(a)+v*cos(a),-u*cos(a)+v*sin(a),z))
        loops=[]
        prof=[(.134,.401,.09,.04,'BB1645'),(.347,.666,.186,.059,'E82C4C'),
              (.451,.88,.274,.07,'FF4856'),(.607,.955,.278,.078,'FF7365'),
              (.702,.914,.209,.057,'FFA875'),(.754,.817,.084,.032,'ED3544')]
        for u,z,w,d,c in prof:
            ring=[]
            for i in range(10):
                b=tau*i/10
                f=sin(b)
                ring.append(p(u*r+d*cos(b),w*f,(z-.041*f*f)*(.95 if j in (1,6) else 1)+(.084 if j==0 else .0)))
            loops.append(ring)
        if j==0:
            loops=[[v+V((0,.234*(1-i/5),.178*(1-i/5)+.043)) for v in row] for i,row in enumerate(loops)]
        s.loft(loops,lambda i,k:tint(prof[k][4],.83 if i in (0,5) else 1),'flutes')
        if j in (1,2,5,6):
            for k in (-1,0,1):
                s.orb(p(.545*r,.118*k,.908-(.046 if j in (1,6) else 0)),(.023,.026,.018),'C12046',6,3)
    for k in (-1,1):
        s.sweep([(x*k,.032,z,w,w) for x,z,w in [(.1,.723,.062),(.242,.941,.044),(.466,1.043,.032),
            (.515,1.121,.025),(.495,1.181,.026)]],'D61948',8)
        oval(s,k*.495,.032,1.181,.081,.082,.026,honey,10)
    oval(s,0,.066,.938,.208,.226,.069,'A70C48')
    Tailor.split=len(s.v)
    s.joint('Pearl',(0,.066,.951),(0,.066,1.364),'Crown')
    s.skin('Pearl')
    s.orb((0,.066,1.247),(.353,.349,.347),'87FFF1',20,11)
    s.skin('Crown')
    for k in (-1,1):
        s.orb((k*.495,.032,1.283),(.109,.108,.107),'87FFF1',12,7)

def pitcher(s):
    rig(s,.498)
    basal(s,'194D32','91CD43',.704)
    s.skin(lambda j:'Stalk' if j<2 else 'Crown')
    # One continuous vessel. The outer wall extends to a narrow pouring lip.
    pour=Euler((0,0,pi*5/16)).to_matrix()
    prof=[(.132,.17,'87203C'),(.229,.4,'B02449'),(.402,.494,'DF3152'),(.548,.459,'F84A65'),
          (.732,.381,'E32950'),(.885,.339,'B81B42'),(.953,.381,'E83951'),(.995,.432,'F88647'),
          (1.031,.423,'EAED45'),(1.039,.376,'ABC128'),(.995,.365,'ED5231'),(.877,.267,'A4142E'),
          (.794,.146,'721B33')]
    def lip(a,h,r):
        extension=clamp((h-.799)*5)
        front=max(0,cos(a))
        return pour@V((r*sin(a),-r*cos(a)*.943-.355*front**10*extension,h+.098*front**5*extension))
    s.loft([[lip(tau*i/32,h,r) for i in range(32)] for h,r,c in prof],lambda i,j:prof[j][2],'cup')
    s.skin('Crown')
    s.orb((0,-.392,.572),(.307,.084,.202),'FFE391',16,8,(11,0,0))
    face(s,0,-.473,.596,.97,'087354',-.24)
    for j,(r,z) in enumerate([(.466,.322),(.48,.484),(.391,.717)]):
        for i in range(9):
            a=tau*(i+.33*(j%2))/9
            if cos(a)>.72:continue
            s.orb((r*sin(a),-r*.941*cos(a),z),(.051,.022,.063),'FFAF70',7,4,(0,19,a*180/pi))
    s.sweep([(-.253,.183,.676,.048,.057),(-.415,.136,.922,.063,.068),(-.49,.082,1.217,.063,.054),
             (-.371,.053,1.417,.048,.046),(-.176,.051,1.456,.032,.031),(-.106,.054,1.395,.031,.028)],'66902D',9)
    s.joint("Lid",(-.145,.054,1.374),(.268,.059,1.407),'Crown')
    s.skin("Lid")
    s.leaf([(-.163,.054,1.375,.054,.027),(.035,.036,1.423,.242,.062),(.302,.016,1.39,.337,.075),
            (.537,-.049,1.323,.238,.063),(.742,-.112,1.191,.006,.007)],(0,1,0),'337628','D9E03B',12)
    tube(s,[(-.142,.054,1.388),(.064,.036,1.491),(.3,.015,1.491),(.547,-.057,1.399),(.725,-.104,1.207)],.013,'BAE150',6)
    s.skin('Root')
    for j in range(5):
        a=tau*j/5
        s.orb((.078*sin(a),-.438,.215+.066*cos(a)),(.048,.038,.06),ivory,7,4,(0,a*180/pi,0))
    bead(s,0,-.482,.218,.048,honey)
    s.joint('Nectar',pour@V((0,-.724,1.108)),pour@V((0,-.724,.971)),'Crown')
    begin=len(s.v)
    s.skin('Nectar')
    s.body([(.871,.024,.024,-.771,0,'BFFAFE'),(.906,.082,.077,-.771,0,'41F8D0'),(.961,.078,.073,-.771,0),
            (1.04,.024,.02,-.767,0),(1.113,.016,.018,-.736,0)],'11C19A',12)
    s.orb((-.026,-.837,.939),(.018,.012,.02),'ECFFFB',6,4)
    for i in range(begin,len(s.v)):s.v[i]=pour@V(s.v[i])

def thunderpear(s):
    rig(s,.538)
    basal(s,'064145','269371',.744)
    s.skin(lambda j:'Stalk' if j<2 else 'Crown')
    s.body([(.099,.198,.151,0,0,'B8500B'),(.187,.401,.314,0,0),(.367,.493,.422,0,0),
            (.545,.501,.45,0,0),(.712,.427,.401,0,0,'FFB90A'),(.886,.278,.267,0,0,'FFDA30'),
            (1.102,.182,.172,.028,0,'FFC525'),(1.188,.112,.125,.032,0)],'F7930A',20,.89)
    s.skin('Crown')
    face(s,0,-.431,.631,1.139,'087768',.93,.034)
    for k in (-1,1):
        s.sweep([(k*x,y,z,w,w) for x,y,z,w in [(.021,-.497,.71,.017),(.105,-.482,.764,.043),
            (.236,-.413,.809,.042),(.322,-.312,.816,.006)]],'10464B',7)
        for i in range(7):
            a=.777+.385*i
            for z,r in [(.367,.489),(.555,.493),(.743,.399)]:
                s.orb((k*(r-.014)*sin(a),-(r-.014)*.91*cos(a),z+.015*sin(i*8)),(.032,.025,.024),'D66F09',6,3)
        bead(s,.239*k,-.431,.216,.064,honey)
    for h in (1.161,1.243):
        oval(s,0,.032,h,.141,.129,.033,brass,12)
        oval(s,0,.032,h+.021,.135,.124,.013,'FFD558',12)
    for k,id in ((-1,'Left'),(1,'Right')):
        s.joint(id,(0,.022,1.21),(.31*k,.033,1.478),'Crown')
        s.skin(id)
        tube(s,[(0,.032,1.21),(.048*k,.031,1.355),(.18*k,.024,1.47),(.283*k,.021,1.494)],.039,brass,8)
        # Extruded serrated leaves, with an inset conducting vein.
        outline=[(.25,1.49),(.642,1.405),(.535,1.327),(.765,1.226),(.626,1.205),
                 (.774,.911),(.384,1.144),(.488,1.202),(.235,1.259),(.304,1.335)]
        s.loft([[(x*k,y,h) for x,h in outline] for y in [-.008,.055]],lambda i,j:'0B7466' if j==0 else '11574F','bolt')
        tube(s,[(k*x,-.018,h) for x,h in [(.276,1.469),(.474,1.396),(.395,1.312),(.595,1.248),(.539,1.185),(.729,.966)]],.013,'38FAD4',6)
        bead(s,k*.296,-.003,1.503,.111,mint)
    Tailor.split=len(s.v)
    s.joint("Spark",(0,0,1.526),(0,0,1.772),'Crown')
    s.skin("Spark")
    tube(s,[(-.27,-.015,1.53),(-.151,-.015,1.549),(-.086,-.015,1.533),(.034,-.015,1.616),(.072,-.015,1.548),
            (.164,-.015,1.577),(.281,-.015,1.518)],.019,'9EFFFF',7)

def physalis(s):
    rig(s,.76)
    basal(s,'184920','85BD38',.725)
    s.skin('Stalk')
    s.body([(.059,.176,.151,0,0,'236937'),(.39,.099,.105,.043,0),(.557,.143,.15,-.013,0),
            (.68,.221,.208,-.031,0,'D9E24B'),(.814,.269,.211,.008,0),(.934,.176,.172,0,0)],'98BF2D',14)
    face(s,0,-.224,.697,.71,teal,.4)
    for k in (-1,1):
        s.leaf([(k*x,.056,z,w,h) for x,z,w,h in [(.02,.118,.043,.018),(.21,.325,.159,.056),
                (.455,.437,.193,.067),(.681,.382,.123,.049),(.794,.234,.007,.006)]],(0,1,0),'2C6D28','AADD42',8)
    s.skin('Crown')
    s.sweep([(-x,.22,z,r,r) for x,z,r in [(0,.789,.058),(.339,.975,.041),(.523,1.42,.052),
            (.501,1.625,.048),(.351,1.702,.042),(.247,1.638,.032),(.271,1.539,.022),(.349,1.568,.005)]],'608726',8)
    # Radial lantern pod, pointed at both ends, with raised ribs along the seams.
    prof=[(.68,.012,'CF4810'),(.531,.128,'EE6723'),(.294,.31,'FA4A0C'),(.024,.436,'FF6A16'),
          (-.253,.398,'FF8922'),(-.419,.316,'E24A15'),(-.526,.26,'FF6812')]
    def p(i,y,r):
        a=tau*i/40
        return (sin(a)*r,y,1.206+cos(a)*r)
    s.loft([[p(i,y,r*(1+.132*sin(i*pi/5)**2)) for i in range(40)] for y,r,c in prof],
           lambda i,j:tint(prof[j][2],.79+.41*sin(i*pi/5)**2),'papery husk')
    for j in range(8):
        tube(s,[p(j*5,y,r+.008) for y,r,c in prof],.013,'FFBA28',6,(1,0,0))
    for k in (-1,1):
        s.leaf([(k*x,y,z,w,h) for x,y,z,w,h in [(.077,.316,.947,.036,.021),(.342,.03,.976,.14,.054),
             (.469,-.237,1.09,.194,.073),(.561,-.41,1.251,.11,.041),(.756,-.41,1.368,.005,.003)]],
             (.18*k,.52,.67),'AA2C14','FF9924',9)
    s.sweep([(0,y,1.206,r,r,c) for y,r,c in [(-.446,.263,'7D3419'),(-.49,.288,brass),(-.535,.274,'FFA233'),
            (-.551,.239,'813516'),(-.596,.216,'FFBC3A')]],brass,24,(1,0,0))
    for i in range(4):
        a=i*pi/2
        bead(s,.258*sin(a),-.551,1.206+.258*cos(a),.035,honey)
    Tailor.split=len(s.v)
    s.orb((0,-.576,1.206),(.206,.122,.206),'FFF45A',18,9)
    s.orb((-.057,-.681,1.263),(.047,.018,.036),'FFFFF5',8,4,(-19,0,-21))

def dance(name,pose,clip,t,w,smooth):
    fire=smooth(.03,.33,t)-smooth(.38,.762,t)
    snap=smooth(.28,.473,t)-smooth(.49,.924,t)
    if clip=='Idle':
        pose('Stalk',1.8*sin(w),2.6*sin(w),shift=(0,0,.022*sin(w)))
        pose('Crown',-1.6*sin(w-.4),-2*sin(w-.72),6*sin(w))
        if name=='Bladderwort':pose('Pearl',3*sin(w),4*cos(w),scale=(1+.095*sin(w),)*3)
        if name=='Pitcher':pose('Lid',0,7*sin(w-.8))
        if name=='Thunderpear':
            pose('Left',0,7*sin(w));pose('Right',0,-7*sin(w))
            pose('Spark',0,0,0,scale=(1,1+.45*sin(5*w),1))
    elif clip=='Attack':
        pose('Stalk',-11*fire+15*snap,shift=(0,0,-.055*fire))
        pose('Crown',-4*fire+6*snap,0,5*sin(w))
        if name=='Bladderwort':
            pose('Pearl',-8*fire+25*snap,scale=(1+.113*fire-.994*(smooth(.33,.51,t)-smooth(.69,.98,t)),)*3)
        if name=='Pitcher':
            pose('Lid',0,-34*fire)
            pose('Nectar',shift=(0,0,-.115*snap),scale=(1-.99*(smooth(.36,.52,t)-smooth(.66,.97,t)),)*3)
        if name=='Thunderpear':
            pose('Left',0,24*fire-18*snap);pose('Right',0,-24*fire+18*snap)
            pose('Spark',scale=(1-.4*fire+.49*snap,1.25,1.25))
        if name=='Physalis':pose('Crown',8.5*fire-13*snap,0,26*sin(w))
    else:
        fall=smooth(.1,.77,t)
        pose('Stalk',16*fall,59*fall,shift=(0,0,-.08*fall))
        pose('Crown',19*fall,28*fall)
        pose('Root',scale=(1-.989*smooth(.65,1,t),)*3)

def highlight(obj):
    separate(obj)
    bpy.data.objects['Plates'].name='Highlight'

if __name__=='__main__':
    for name,fn in [('Bladderwort',bloom),('Pitcher',pitcher),('Thunderpear',thunderpear),('Physalis',physalis)]:
        deliver(name,fn,plant_motion=dance,finish=None if fn==pitcher else highlight)
