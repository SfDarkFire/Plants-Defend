"""Freestanding yard props, metres. Run from the project root in background Blender."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
import Neighborhood as n
from Neighborhood import block, bar, pole, ovalball, flower, wood, plank, edge, cream, steel
from PoolDeck import parasol
from DayCast import *

brass='D98732'
metal='AFD1D8'
green='0A785B'
def rails():
    # Mounts on top of the coping; the rungs turn down into the basin.
    for k in (-1,1):
        x=k*.319
        pole(x,0,.07,.092,.043,steel)
        pole(x,0,.113,.067,.039,metal)
        tube(n.s,[(x,y,h) for y,h in [(0,.135),(.011,.592),(.049,.697),(.131,.778),
             (.215,.801),(.326,.796),(.409,.736),(.463,.626),(.474,.466),(.474,-.88)]],.039,metal,10,(1,0,0))
    for j in range(4):
        block((0,.477,.121-.305*j),(.653,.155,.052),'81B1B6')
        for d in (-1,0,1):block((0,.477+.045*d,.15-.305*j),(.541,.02,.012),steel)

def deck():
    for j in range(8):
        block((0,(j-3.5)*.323,-.058),(2.796,.319,.156),[plank,'BD7241','ED9B55'][j%3],cut=.008)
        for k in (-1,1):pole(k*1.314,(j-3.5)*.323,.018,.016,.005,'71524B',5)

def reel():
    for k in (-1,1):
        for d in (-1,1):bar((.415*k,.318*d,.041),(.415*k,0,.695),.087,wood)
        block((.414*k,0,.057),(.142,.756,.097),brass)
        n.s.sweep([(.371*k,0,.708,.465,.465),(.428*k,0,.708,.467,.467),(.451*k,0,.708,.437,.437)],'ED8834',16)
        n.s.sweep([(.44*k,0,.708,.341,.341),(.464*k,0,.708,.353,.353)],'AD5328',16)
        n.s.sweep([(.455*k,0,.708,.112,.112),(.536*k,0,.708,.112,.112)],steel,10)
    for j in range(9):
        x=.08*(j-4)
        tube(n.s,[(x,.354*sin(tau*i/20),.708+.354*cos(tau*i/20)) for i in range(21)],.046,
             green if j%2 else '12A36A',7,(1,0,0))
    bar((.534,0,.708),(.534,.136,.942),.061,brass)
    bar((.517,.136,.942),(.678,.136,.942),.071,wood)
    tube(n.s,[(-.252,-.357,.692),(-.26,-.429,.416),(-.18,-.453,.218),
              (.019,-.479,.208),(.149,-.46,.337),(.214,-.428,.714)],.041,green,8,(1,0,0))
    pole(.214,-.428,.674,.069,.178,brass)
    pole(.214,-.428,.806,.089,.059,steel)

def pot():
    n.s.body([(0,.24,.24,0,0,wood),(.061,.26,.26,0,0),(.483,.356,.356,0,0),
         (.497,.401,.401,0,0),(.56,.409,.409,0,0,'FFAE79'),(.607,.397,.397,0,0),
         (.613,.339,.339,0,0,wood),(.566,.302,.302,0,0,'603733')],'CA5933',14)
    for i in range(11):
        a=tau*i/11
        n.s.leaf([(r*sin(a),r*cos(a),z,w,h) for r,z,w,h in [(.028,.512,.027,.02),(.269,.807,.145,.05),
             (.42,.808,.133,.036),(.528,.657,.004,.004)]],(cos(a),-sin(a),0),'126344','99D141',6)
    for j in range(7):
        a=j*tau/6
        r=.235 if j<6 else 0
        x=r*sin(a);y=r*cos(a);h=.952+.203*(j==6)+.041*sin(3.43*j)
        pole(x,y,.579,.019,h-.577,green,6)
        c=['FF549A','976DDF','F289CD'][j%3]
        ovalball((x,y,h),(.195,.194,.182),c,8,4)
        for i in range(9):
            b=i*2.39
            ovalball((x+.145*cos(b),y+.146*sin(b),h+.12*sin(b*3)),(.097,.091,.088),
                     blend(c,'FFDFED',i*.047),6,3)

def trellis():
    for k in (-1,1):
        block((.429*k,0,1.215),(.083,.103,2.426),'E29954')
    for j in range(6):
        block((0,0,.401+j*.376),(.92,.094,.069),edge)
    for k in (-1,1):
        def bud(j):
            return k*(.283+.147*sin(j*.99)),-.142,.111+j*.157
        tube(n.s,[bud(i) for i in range(16)],.029,green,6)
        for i in range(15):
            x,y,z=bud(i)
            for d in (-1,1):
                ovalball((x+.085*d,y,z+.064),(.071,.064,.149),['258C46','65A832'][(i+d//2)%2],6,3,(12,47*d,0))
            if i%2:flower(x,y-.067,z,cream if i%4==1 else 'FF7780',.134)

def sconce():
    block((0,0,1.291),(.198,.211,2.631),wood)
    block((0,0,2.601),(.384,.369,.135),edge)
    pole(0,0,2.661,.109,.174,steel)
    n.s.body([(2.746,.164,.164,0,0,steel),(2.801,.157,.157,0,0),(3.113,.202,.202,0,0,'FFEF91'),
              (3.128,.223,.223,0,0,steel)],'FFBE37',8,.69)
    for k in (-1,1):
        for d in (-1,1):bar((k*.106,d*.106,2.758),(k*.148,d*.148,3.126),.031,steel)
    n.s.body([(3.124,.303,.303,0,0),(3.172,.295,.295,0,0),(3.375,.054,.054,0,0)],steel,8,.67)
    ovalball((0,0,3.376),(.07,.07,.089),brass,7,4)

def apple():
    # Fruit and branch clusters share the same attachment points.
    n.s.sweep([(x,.034,z,r,r) for x,z,r in [(0,-.076,.469),(.149,.69,.34),(.061,1.52,.288),
             (-.164,2.37,.253),(-.119,3.397,.192),(.165,4.522,.113)]],'85452E',10)
    for i in range(9):
        a=i*tau/9
        z=3.51+.327*(i%3)
        def point(r,h):return r*sin(a),r*cos(a),h
        n.s.sweep([(*point(r,h),w,w) for r,h,w in [(.038,1.704,.154),(.521,2.566,.138),
                   (1.262,z-.324,.116),(1.991,z,.066)]],'85452E',7,(cos(a),-sin(a),0))
        for j in range(3):
            ovalball(point(1.922-.208*j,z+.52+j*.567),(1.214,1.171,1.014),['2D7035','5B9733','87B836'][j],8,5)
        for j in range(3):
            b=a+.155*(j-1)
            x=(1.705+.388*j)*sin(b);y=(1.705+.388*j)*cos(b);h=z-.555+.066*j
            pole(x,y,h,.025,.507,wood,5)
            n.s.body([(h-.122,.064,.058,y,x),(h-.014,.141,.129,y,x),(h+.073,.135,.138,y,x),
                     (h+.121,.081,.083,y,x,'FF872B'),(h+.092,.032,.029,y,x)],'EA3728',8)
            ovalball((x+.066,y,h+.161),(.127,.049,.043),'84C331',6,3,(0,-21,0))
    ovalball((0,0,5.571),(1.712,1.61,1.277),'90BC36',10,6)

def lounge():
    parasol(.588)
    block((-.88,0,.265),(.54,.56,.52),wood)
    block((-.88,0,.536),(.585,.585,.075),edge)
    for i in range(3):
        h=.644+.121*i
        block((-.88,0,h),(.426,.398,.129),['4AABE0','FFF9CE','FF764B'][i],cut=.036)
        for d in (-1,1):block((-.88+.145*d,0,h),(.026,.404,.131),cream)

if __name__=='__main__':
    bpy.ops.wm.read_factory_settings(use_empty=True)
    n.scene=bpy.context.scene
    n.scene.unit_settings.system='METRIC'
    n.mat=bpy.data.materials.new('Orchard')
    if not n.mat.node_tree:n.mat.use_nodes=True
    nodes=n.mat.node_tree.nodes
    color=nodes.new("ShaderNodeVertexColor");color.layer_name="Daybreak"
    n.mat.node_tree.links.new(color.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
    assets=dict(SwimSteps=rails,CedarDeck=deck,HoseReel=reel,Hydrangea=pot,RoseTrellis=trellis,
                PoolLamp=sconce,AppleTree=apple,SunLounger=lounge)
    for i,(name,fn) in enumerate(assets.items()):
        obj=n.save(name,fn)
        obj.location=((i%4-1.5)*3.76,(i//4-.5)*4,0)
        assert all(p.area>1e-8 for p in obj.data.polygons),name
        print(name,len(obj.data.loop_triangles))
    for area in bpy.context.screen.areas:
        if area.type=='VIEW_3D':
            space=area.spaces.active
            space.shading.type='SOLID';space.shading.color_type='VERTEX';space.overlay.show_overlays=False
            space.region_3d.view_distance=21
            space.region_3d.view_location=(0,0,2)
            space.region_3d.view_rotation=Euler((radians(59),0,radians(13))).to_quaternion()
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'PoolGarden.blend'),compress=True)
