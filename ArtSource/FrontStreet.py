"""Blender background authoring for the front street. See BuildGarden.Street.
One metre per Blender unit. The front door faces -Y, exported as Unity +Z.
"""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
import Neighborhood as n
from Neighborhood import (bpy, BASE, block, bar, pole, ovalball, flower, tube,
                          tint, rand, pick, cream, honey, steel, glass, pine,
                          Euler, radians, sin, cos, pi, tau, atan2)

chalk='FFF1CE'
jade='236469'
lagoon='3C9293'
umber='653948'
rust='BC4E32'
gold='E89D44'
brick='A84135'
roof_dark='6E3542'
frame='193E4D'
sides=(-1,1)
span=5*2.8
run=5*2.45
eave=6.96
lip=.54
depth=3*run-2*lip

def box(x,y,z,w,d,h,c,cut=.022):
    block((x,y,z),(w,d,h),c,cut=cut)

def roundlight(x,y,z,r,c):
    n.s.loft([[(x+r*sin(tau*i/28),v,z+r*cos(tau*i/28)) for i in range(28)]
              for v in (y-.042,y+.042)],c)

def sash(x,y,z,w,h):
    box(x,y,z,w+.22,.15,h+.2,frame)
    box(x,y-.05,z,w+.144,.136,h+.133,chalk)
    box(x,y-.135,z,w,.062,h,glass,.009)
    box(x,y-.183,z,.058,.068,h,cream)
    box(x,y-.19,z+h*.137,w+.04,.07,.08,cream)
    for k in sides:
        box(x+k*w*.25,y-.18,z+h*.321,.039,.045,.36*h,cream)
    box(x,y-.098,z-h*.5-.065,w+.31,.288,.137,cream)
    box(x,y-.07,z+h*.5+.092,w+.296,.245,.11,chalk)

def flowerbox(x,y,z,w):
    box(x,y,z,w,.412,.267,'855040')
    box(x,y,z+.118,w+.074,.449,.089,'D78C4F')
    for k in sides:
        box(x+k*w*.34,y,z-.21,.116,.346,.235,jade)
    for i in range(9):
        cx=x+w*(i-4)/9
        ovalball((cx,y,z+.18),(.216,.229,rand(.124,.223)),pick(['4F983D','83B939','22604B']),6,4)
        flower(cx,y-.164,z+rand(.256,.412),pick(['FF7650','FFC434','FFF0C8']),.103)

def bay(x):
    box(x,-.417,1.874,3.54,.892,2.822,'306C75')
    box(x,-.485,.451,3.74,1.03,.944,'887678')
    box(x,-.482,.819,3.88,1.15,.231,cream)
    for i in range(3):
        sash(x+(i-1)*1.107,-.911,1.991,.908,1.81)
    for k in sides:
        box(x+1.745*k,-.922,2.02,.148,.156,2.215,chalk)
    box(x,-.528,3.15,3.993,1.246,.173,cream)
    block((x,-.532,3.385),(4.044,1.405,.22),pine,(16,0,0))
    for j in range(9):
        block((x+(j-4)*.459,-.532,3.497),(.045,1.412,.051),'57A593',(16,0,0))
    flowerbox(x,-1.154,1,2.78)
    for k in sides:
        sash(x+k*.717,0,5.12,1.209,1.898)
        a=x+1.721*k
        box(a,-.12,5.125,.48,.14,2.023,frame)
        for i in range(9):
            block((a,-.215,4.282+.206*i),(.395,.095,.135),jade,(12,0,0))
    box(x,-.139,4.065,3.074,.391,.139,cream)
    box(x,-.133,6.25,3.207,.428,.14,cream)
    for k in sides:
        bar((x+1.26*k,-.073,3.79),(x+1.26*k,-.275,4.052),.115,jade)

def rosette():
    for j,(r,c) in enumerate([(1.07,jade),(.982,chalk),(.884,gold),(.809,glass)]):
        roundlight(0,-.142-.056*j,5.498,r,c)
    for i in range(12):
        a=i*tau/12
        bar((0,-.372,5.498),(.827*sin(a),-.372,5.498+.827*cos(a)),.044,cream)
    roundlight(0,-.431,5.498,.391,cream)
    roundlight(0,-.489,5.498,.32,'FFBC3A')
    for k in sides:
        tube(n.s,[(k*x,-.23,z) for x,z in [(.851,4.551),(1.144,4.487),(1.55,4.63),
             (1.817,4.972),(1.788,5.313),(1.54,5.444),(1.386,5.293),(1.452,5.152)]],.044,cream)
        for i in range(3):
            ovalball((k*(1.025+.337*i),-.236,4.628+.131*i),(.11,.07,.223),
                     'A1C74E',7,4,(0,-k*31,0))

def doorway():
    box(0,-.081,1.827,3.03,.245,2.667,chalk)
    for k in sides:
        x=k*1.155
        box(x,-.216,1.874,.443,.096,2.197,frame)
        for j in range(4):
            box(x,-.266,1.147+j*.499,.338,.064,.412,glass)
            box(x,-.307,1.147+j*.499,.126,.041,.126,gold,.013)
    box(0,-.188,1.836,1.791,.167,2.657,umber)
    box(0,-.26,1.812,1.624,.13,2.614,brick)
    for k in sides:
        box(.339*k,-.343,1.042,.536,.052,.654,umber)
        box(.339*k,-.385,1.042,.472,.082,.577,'C65431')
    for j,(r,c) in enumerate([(.605,umber),(.566,gold),(.491,glass)]):
        roundlight(0,-.336-.045*j,2.335,r,c)
    for k in sides:
        bar((k*.344,-.489,1.991),(-k*.344,-.489,2.679),.044,gold)
    box(0,-.364,1.539,.607,.071,.151,gold)
    box(0,-.415,1.539,.504,.043,.059,umber)
    box(.633,-.381,1.479,.143,.073,.301,steel)
    ovalball((.633,-.477,1.546),(.1,.133,.107),honey)
    box(0,-.885,.578,1.633,.846,.022,'B37645')
    box(0,-.885,.593,1.492,.724,.015,'E0AD68')
    for k in sides:
        x=k*1.778
        box(x,-.113,2.275,.194,.151,.412,jade)
        bar((x,0,2.595),(x,-.474,2.595),.075,steel)
        lantern(x,-.422,2.342,.74)

def lantern(x,y,z,scale):
    prof=[(-.54,.053,steel),(-.406,.173,gold),(-.373,.247,frame),(-.29,.194,steel),
          (-.235,.159,'FFB436'),(.171,.236,'FFF598'),(.207,.321,frame),
          (.292,.282,jade),(.47,.092,frame),(.521,.062,gold)]
    n.s.body([(z+h*scale,r*scale,r*scale,y,x,c) for h,r,c in prof],steel,8)
    for i in range(4):
        a=tau*(i+.5)/4
        bar((x+.167*scale*sin(a),y+.167*scale*cos(a),z-.297*scale),
            (x+.247*scale*sin(a),y+.247*scale*cos(a),z+.234*scale),.032*scale,frame)

def portico():
    box(0,-1.257,.247,5.015,2.52,.553,'887882')
    for i in range(10):
        box(0,-.123-i*.246,.524,5.094,.243,.072,'B87950')
    for i in range(3):
        y=-3.533+i*.392
        box(0,y,-.021+.087*i,4.379,.465,.246+.174*i,'8E7069')
        box(0,y,.112+.176*i,4.532,.491,.107,'DAC0A2')
    box(0,-2.509,.502,3.796,.277,.101,'E5CEAB')
    for k in sides:
        x=2.14*k
        box(x,-2.083,.894,.597,.618,.809,jade)
        box(x,-2.083,1.265,.626,.655,.128,cream)
        n.s.body([(1.283,.241,.247,-2.083,x),(3.189,.167,.172,-2.083,x)],chalk,8,.35)
        for h,w,c in [(1.409,.502,cream),(2.948,.415,gold),(3.075,.474,jade),(3.2,.556,cream)]:
            box(x,-2.083,h,w,w,.107,c)
        bar((x,-2.083,2.617),(x-k*.748,-2.083,3.257),.134,cream)
        box(x,-.977,1.337,.18,1.79,.138,cream)
        for j in range(6):
            box(x,-.157-.296*j,.915,.082,.081,.812,cream)
        block((x,-3,.913),(.147,1.556,.154),jade,(24,0,0))
        for j in range(4):
            box(x,-3.562+j*.336,.304+.143*j,.112,.12,.622,cream)
        box(x,-3.562,.298,.29,.29,.73,jade)
        box(x,-3.562,.654,.341,.341,.091,chalk)
    box(0,-1.328,3.297,5.367,2.693,.233,jade)
    n.s.loft([[(-2.659,y,3.369),(2.659,y,3.369),(0,y,4.366)] for y in (-2.647,0)],lagoon)
    for i in range(4):
        box(0,-2.667,3.472+i*.183,4.573-i*.962,.063,.151,'4A9994')
    for k in sides:
        angle=atan2(1,2.67)
        block((1.39*k,-1.387,3.923),(3.046,2.857,.145),rust,(0,k*angle*180/pi,0))
        bar((0,-2.857,4.47),(k*2.902,-2.857,3.385),.17,chalk)
        for j in range(6):
            bar((0,-.105-j*.489,4.497),(2.824*k,-.105-j*.489,3.437),.083,'E78546')
    box(0,-2.681,3.339,5.411,.193,.193,cream)
    for i in range(-3,4):
        a=i*.378
        ovalball((.424*sin(a),-2.741,3.407+.424*cos(a)),(.09,.048,.246),
                 'FFDF7A',7,4,(0,57.296*a,0))
    roundlight(0,-2.823,3.531,.155,'FF9D35')

def house():
    box(0,depth/2,3.456,13.43,depth,6.972,lagoon)
    box(0,depth/2,.287,13.531,depth+.111,.647,'786C74')
    for i in range(26):
        box(0,-.013,.661+.242*i,13.447,.103,.241,
            tint('348488' if i<13 else '509F99',rand(.91,1.05)),.013)
    for h,w,c in [(.597,.164,cream),(3.616,.213,jade),(3.769,.098,cream),
                  (6.49,.162,jade),(6.722,.269,chalk)]:
        box(0,depth/2,h,13.794,depth+.39,w,c)
    for k in sides:
        for i in range(12):
            y=(i+.5)*depth/12
            for z in [1.961,5.121]:
                box(k*6.737,y,z,.117,1.586,1.925,cream)
                box(k*6.812,y,z,.076,1.36,1.661,glass)
                box(k*6.871,y,z,.064,.072,1.704,cream)
                box(k*6.877,y,z+.118,.083,1.41,.076,cream)
            box(k*6.73,i*depth/12,3.538,.18,.183,6.544,jade)
        for y in (0,depth):
            box(k*6.628,y,3.516,.253,.269,6.674,cream)
        for i in range(9):
            box(k*(.377+i*.76),-.312,6.796,.143,.526,.193,jade)
        bay(4.427*k)
        tube(n.s,[(k*x,y,z) for x,y,z in [(6.452,-.604,6.809),(6.452,-.604,6.557),
            (6.452,-.236,6.282),(6.452,-.212,.412),(6.452,-.409,.203),(6.452,-.625,.203)]],.084,jade,10,(1,0,0))
        for z in (.533,3.412,6.165):
            pole(6.452*k,-.223,z,.121,.106,gold,10)
    # Back windows face the rear garden.
    for i in range(-3,4):
        for z in [1.95,5.12]:
            box(i*1.871,depth+.054,z,1.442,.135,1.89,chalk)
            box(i*1.871,depth+.124,z,1.266,.072,1.712,glass)
            box(i*1.871,depth+.178,z,.071,.061,1.754,cream)
            box(i*1.871,depth+.178,z+.127,1.307,.073,.064,cream)
    rosette()
    doorway()
    portico()
    # The stack runs up the outside wall, clear of the future roof grid.
    for i in range(19):
        x=7.295 if i<11 else 7.535 if i==11 else 7.86
        box(x,2.978,.247+i*.525,1.247,1.447,.526,pick(['9E3F37','BC5135','A44A37']))
    for h,c in [(8.839,'CC6B3B'),(9.934,cream),(10.119,umber)]:
        box(7.86,2.978,h,1.47,1.68,.189,c)
    for k in sides:
        pole(7.86,2.978+.36*k,10.156,.267,.596,rust)
        pole(7.86,2.978+.36*k,10.638,.322,.16,umber)

def roof():
    # Projected 5 x 15 cells. Perimeter flashings lie beyond the 14 m wide play area.
    rise=3.616
    mid=depth*.5
    crest=eave+rise
    def profile(x):
        return [(x,y,h) for y,h in [(-lip,eave-.15),(-lip,eave),(run-lip,crest),
                        (2*run-lip,crest),(3*run-lip,eave),(3*run-lip,eave-.15)]]
    n.s.loft([profile(k*6.996) for k in sides],roof_dark)
    pitch=atan2(rise,run)
    def tile_field(locate,base,gradient):
        # Chamfered, staggered clay shingles. The ridges align across the eaves.
        for j in range(20):
            start=j*run/20
            offset=(j%2)*.5
            for i in range(16+j%2):
                a=max(0,i-offset)*span/16-span/2
                b=min(16,i+1-offset)*span/16-span/2
                def tile(h):
                    return [(x,locate(t+start),base+(start+t)*gradient+h-.053*t)
                        for x,t in [(a+.009,.691),(a+.009,.063),(a+.068,0),
                            (b-.068,0),(b-.009,.063),(b-.009,.691)]]
                c=pick(['C3482D','D3502D','B9482C','CE4A25','BD422C','DE6334'])
                n.s.loft([tile(.012),tile(.116)],lambda i,j:tint(c,.647 if j==0 else 1))

    for k in sides:
        # Cladding and louvres along the two high sides of the attic.
        for i in range(13):
            h=.255*i+.105
            box(7.005*k,mid,eave+h,.078,3*run-2*h*run/rise,.254,
                tint(jade,.91+.08*(i%2)))
        for i in (-1,0,1):
            y=mid+5.15*i
            box(7.066*k,y,eave+1.746,.138,1.474,1.416,cream)
            box(7.131*k,y,eave+1.746,.074,1.223,1.177,frame)
            for m in range(5):
                box(7.19*k,y,eave+1.311+m*.219,.097,1.152,.117,lagoon)
        def pos(t):
            return mid+k*(1.5*run-t)
        tile_field(pos,eave,rise/run)
        for m in sides:
            block((m*7.081,pos(run/2),eave+rise/2-.034),
                  (.21,run/cos(pitch)+.122,.354),cream,(-k*pitch*180/pi,0,0))
        box(k*7.081,mid,crest-.034,.21,run,.354,cream)
        box(0,pos(run),crest+.092,14.4,.336,.242,'9A3D2D')
        box(0,pos(0),eave-.047,14.422,.237,.241,chalk)
        box(0,pos(-.133),eave-.134,14.54,.257,.16,jade)
    # Keep the central surface level under the same overlapping clay shingles.
    tile_field(lambda d:mid-run/2+d,crest,0)
    # Copper inlays divide the five lanes on the two plantable sections.
    for i in range(1,5):
        x=span*(i/5-.5)
        for part in range(2):
            angle=0 if part else pitch
            center=-lip+(part+.5)*run
            h=crest if part else eave+rise*.5
            block((x,center,h+.104),(.043,run/cos(angle),.058),'D38B47',(angle*180/pi,0,0),cut=.006)
            for cell in range(1,5):
                y=-lip+(part+cell/5)*run
                base=crest if part else eave+rise*cell/5
                n.s.loft([[(x+r*sin(a),y+r*cos(a),base+d+r*cos(a)*sin(angle))
                    for a in (0,pi/2,pi,1.5*pi)] for r,d in
                    [(.147,.104),(.147,.153),(.106,.165),(.076,.199),(.013,.218)]],
                    lambda a,j:('8F4525','FFAD55','FFE085','27D3C4','77FDEF')[j])

def bend():
    # Local Blender (-x,-y) becomes (+x,+z). First section matches Road.fbx.
    radius=14
    def strip(lo,hi,base,top,c):
        loops=[]
        for i in range(33):
            a=pi*.5*i/32
            loops.append([(-(radius-r)*sin(a),(radius-r)*cos(a)-radius,z)
                          for r,z in [(lo,base),(hi,base),(hi,top),(lo,top)]])
        n.s.loft(loops,c)
    strip(-3.085,3.085,-.204,-.008,'514E61')
    for k in sides:
        for off,w,z,h,col in [(.105,.094,-.0075,.0015,'E9B652'),(2.965,.064,-.006,.002,'F4E6C7'),
                               (3.71,1.236,-.088,.0315,'CAB7B0'),(3.106,.164,-.082,.036,'F0D8B9')]:
            strip(k*off-w/2,k*off+w/2,z,h,col)

def lamppost():
    prof=[(-.067,.282,frame),(.083,.299,jade),(.143,.209,steel),
          (.49,.163,jade),(.611,.216,frame),(.702,.099,gold),
          (2.916,.072,frame),(2.99,.164,jade),(3.116,.081,gold)]
    n.s.body([(h,r,r,0,0,c) for h,r,c in prof],frame,10)
    lantern(0,0,3.632,1.202)
    for k in sides:
        tube(n.s,[(x*k,0,z) for x,z in [(0,2.791),(.257,2.679),(.428,2.733),(.416,2.875),
             (.292,2.883),(.248,2.843)]],.047,jade)

def footpath():
    for i in range(6):
        box(0,-(i+.5)/6,-.004,1.479,.164,.071,pick(['CAB8A8','D6BFAC','C3B1A5']),.008)

def endpost():
    # Each Picket panel already carries the post at one end only.
    box(0,0,.692,.21,.22,1.44,n.wood)
    box(0,0,1.394,.271,.27,.11,n.edge)
    n.s.body([(1.43,.197,.193,0,0),(1.582,.043,.045,0,0)],n.plank,4)

def chevron():
    pole(0,0,-.045,.066,1.83,'606372')
    box(0,0,1.529,.952,.126,1.259,frame,.049)
    box(0,-.069,1.529,.87,.065,1.178,'FFB833')
    for k in sides:
        block((0,-.112,1.529+k*.196),(.681,.057,.233),steel,(0,-k*39,0))

def ridge():
    # One low-poly grove, repeated with different heights beyond the street.
    for i in range(-2,3):
        x=i*6.1
        h=rand(3.55,6.12)
        ovalball((x,0,-1),(8,6,h),'548243',11,6)
        # A lower layer of saplings breaks up the bare silhouette of the bank.
        for j in range(4):
            a=x+j*1.52-2.37
            b=rand(-2.87,2.87)
            height=rand(1.38,4.16)
            ovalball((a,b,h-.652),(2.68,2.36,height),
                     pick(['1E5B49','347447','479247','749C3A']),7,5)
        for j in range(3):
            a=x+j*1.956-2
            y=rand(-1.6,1.6)
            z=h+rand(1.7,5.2)
            pole(a,y,h-2.71,.406,z-h+2.71,'61463A',6)
            for k in range(3):
                ovalball((a+rand(-1.2,1.2),y+rand(-.84,.84),z+k*.94),
                         (3.254,2.96,2.217),pick(['215447','396343','478243','6D973E']),7,4)

def export():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    n.scene=bpy.context.scene
    n.scene.unit_settings.system='METRIC'
    n.mat=bpy.data.materials.new('Orchard')
    if not n.mat.node_tree: n.mat.use_nodes=True
    nodes=n.mat.node_tree.nodes
    color=nodes.new("ShaderNodeVertexColor")
    color.layer_name='Daybreak'
    n.mat.node_tree.links.new(color.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
    for name,draw,loc in [('Hearth',house,(0,0,0)),('Sunroof',roof,(0,0,0)),
                          ('StreetLamp',lamppost,(9,-3,0)),('Bend',bend,(-17,5,0)),
                          ('Walk',footpath,(9,-6,0)),('Grove',ridge,(0,50,0)),
                          ('Chevron',chevron,(-12,-7,0)),('EndPost',endpost,(12,-7,0))]:
        obj=n.save(name,draw)
        obj.location=loc
        assert all(p.area>1e-8 for p in obj.data.polygons),name
        print(name,len(obj.data.loop_triangles),'triangles')
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                space=area.spaces.active
                space.shading.type='SOLID'
                space.shading.color_type='VERTEX'
                space.overlay.show_overlays=False
                space.region_3d.view_distance=40
                space.region_3d.view_location=(0,8,4)
                space.region_3d.view_rotation=Euler((radians(61),0,radians(28))).to_quaternion()
                space.region_3d.view_perspective='PERSP'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'FrontStreet.blend'),compress=True)

if __name__=='__main__':
    export()
