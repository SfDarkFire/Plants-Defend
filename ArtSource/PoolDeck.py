"""Backyard construction kit. Blender metres, Y axis points away from the pool."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from PoolPair import *
import Neighborhood as n
from Neighborhood import block, bar, pole, ovalball, wood, plank, edge, cream, steel

def boards():
    # Opaque backing between bevels. Adjacent modules share one post.
    block((0,0,1.255),(2.8,.147,2.61),wood)
    for i in range(10):
        x=(i-4.5)*.28
        block((x,0,1.274),(.279,.172,2.61),['D68242','EB9D55','E09247'][i%3])
    for h in (.28,2.312):
        block((0,0,h),(2.8,.242,.14),'B96234')
    block((1.36,0,1.29),(.203,.292,2.64),'BC6736')
    block((1.36,0,2.553),(.256,.341,.118),edge)
    block((0,0,2.61),(2.8,.416,.132),'FFBD62')

def landing():
    for k in (-1,1):
        for d in (-1,1):
            bar((.414*k,.108*d,2.104),(.414*k,.546*d,2.606),.113,wood)
        block((.414*k,0,2.55),(.134,1.16,.169),wood)
    for j in range(5):
        block((0,(j-2)*.24,2.651),(1.267,.237,.098),edge if j%2==0 else plank)

def ladder():
    for k in (-1,1):
        bar((.515*k,.018,.014),(.515*k,2.396,2.681),.123,wood,.144)
        bar((.518*k,-.004,.088),(.518*k,2.349,2.728),.096,'FFBF67',.055)
        for j in (1,9):
            ovalball((.516*k,j*.24-.057,j*.27+.024),(.036,.024,.036),steel,7,4,(48,0,0))
    for j in range(1,10):
        block((0,j*.24,j*.27-.042),(1.118,.188,.084),['E89543','FFBD6A'][j%2],cut=.015)

def coping():
    for j in range(4):
        block((0,(j-1.5)*.6125,-.015),(.352,.611,.172),['FDD5A3','FFE3B5'][j%2],cut=.011)
    block((0,0,.071),(.174,.174,.012),'115CB6',(0,0,45),.002)

def parasol(offset=0):
    first=len(n.s.v)
    pole(0,0,0,.206,.109,steel)
    pole(0,0,.045,.04,2.747,wood)
    ovalball((0,0,2.746),(.095,.095,.113),gold)
    for j in range(12):
        c='FFF4CF' if j%2==0 else 'FF9329'
        loops=[]
        for r,z in [(.04,2.724),(.69,2.624),(1.234,2.33),(1.38,2.175),(1.39,2.034)]:
            ring=[]
            for i,h in [(0,0),(1,0),(2,0),(2,-.024),(1,-.024),(0,-.024)]:
                a=(j+i*.5)*tau/12
                ring.append((r*cos(a),r*sin(a),z+h+(.077 if i==1 and z>2.1 else -.07 if i==1 else 0)*r*.6))
            loops.append(ring)
        n.s.loft(loops,c)
    for i in range(first,len(n.s.v)):
        n.s.v[i]=V(n.s.v[i])+V((offset,0,0))
    for k in (-1,1):
        x=k*.374
        for d in (-1,1):
            bar((x,.68*d,0),(x,-.418*d,.548),.068,wood)
        bar((x,-.806,.412),(x,.341,.412),.074,edge)
        bar((x,.31,.412),(x,.838,1.184),.074,edge)
    for j in range(6):
        x=(j-2.5)*.115
        col=['FF6742','FFE4B9'][j%2]
        block((x,-.241,.471),(.115,1.1,.101),col)
        block((x,.558,.82),(.115,.87,.104),col,(56,0,0))

def export():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    n.scene=bpy.context.scene
    n.scene.unit_settings.system='METRIC'
    n.mat=bpy.data.materials.new('Orchard')
    if not n.mat.node_tree:n.mat.use_nodes=True
    nodes=n.mat.node_tree.nodes
    color=nodes.new("ShaderNodeVertexColor");color.layer_name="Daybreak"
    n.mat.node_tree.links.new(color.outputs["Color"],nodes["Principled BSDF"].inputs["Base Color"])
    for name,draw,loc in [('PoolBoards',boards,(0,0,0)),('PoolLanding',landing,(0,0,0)),
                          ('PoolLadder',ladder,(0,-3,0)),('PoolCoping',coping,(-2,-3,0)),
                          ('Parasol',parasol,(2.57,-1,0)),('WaterDart',lambda:dart(n.s),(-1,-2,.68))]:
        obj=n.save(name,draw)
        obj.location=loc
        assert all(p.area>1e-8 for p in obj.data.polygons),name
        print(name,len(obj.data.loop_triangles))
    obj=bpy.data.objects['PoolLadder'].copy()
    n.scene.collection.objects.link(obj)
    obj.location=(0,3,0)
    obj.rotation_euler.z=pi
    for area in bpy.context.screen.areas:
        if area.type=='VIEW_3D':
            space=area.spaces.active
            space.shading.type='SOLID';space.shading.color_type='VERTEX';space.overlay.show_overlays=False
            space.region_3d.view_distance=9
            space.region_3d.view_location=(0,0,1.2)
            space.region_3d.view_rotation=Euler((radians(65),0,radians(28))).to_quaternion()
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(BASE/'PoolDeck.blend'),compress=True)

if __name__=='__main__':export()
