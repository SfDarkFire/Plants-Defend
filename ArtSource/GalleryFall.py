"""Two impacts for the gallery's garden rigs. +Z is up, -Y points along the lane."""
from math import radians, pi, sin, cos
from mathutils import Vector, Quaternion
import bpy

FRAMES=54
FIRST=18
SECOND=43

def ease(a,b,x):
    u=max(0,min(1,(x-a)/(b-a)))
    return u*u*(3-2*u)

def rotation(x=0,y=0,z=0):
    return Quaternion((1,0,0),radians(x)) @ Quaternion((0,1,0),radians(y)) @ Quaternion((0,0,1),radians(z))

def fall(scene,rig,obj):
    """Replace only the exhibition rig's Death action. Sample actual geometry, including props."""
    name=obj.name
    bones=rig.pose.bones
    rest={b.name:b.bone.matrix_local.to_quaternion() for b in bones}
    action=bpy.data.actions['Death']
    rig.animation_data.action=None
    bpy.data.actions.remove(action)
    action=bpy.data.actions.new(name='Death')
    action.use_fake_user=True
    rig.animation_data.action=action
    meshes=[o for o in scene.objects if o.type=='MESH' and not (name=='Sleepwalker' and o.name=='Plates')]
    boat=name=='Oarsman'
    face=-1 if name in ('Gardener','Courier','Sleepwalker','Diver','Skimmer') else 1
    basis={}

    def pose(bone,x=0,y=0,z=0,absolute=False):
        if bone not in rest:return
        b=bones[bone]
        parent=basis.get(b.parent.name if b.parent else '',Quaternion())
        q=rotation(x,y,z)
        local=parent.inverted() @ q if absolute else q
        basis[bone]=parent @ local
        b.rotation_quaternion=rest[bone].inverted() @ local @ rest[bone]

    def key(b,frame):
        for prop in ('location','rotation_quaternion','scale'):
            b.keyframe_insert(data_path=prop,frame=frame,group=b.name)

    for b in bones:
        b.rotation_mode='QUATERNION'
        b.rotation_quaternion=Quaternion()
        b.location=(0,0,0)
        b.scale=(1,1,1)

    for f in range(FRAMES+1):
        # The hips descend first. Keep both shins planted during the second pivot.
        brace=ease(0,5,f)-ease(5,14,f)
        drop=ease(3,FIRST,f)
        fold=ease(3,FIRST,f)
        hit=ease(15,19,f)-ease(20,25,f)
        breathe=ease(18,25,f)-ease(25,34,f)
        tip=ease(24,SECOND,f)
        reach=ease(17,34,f)
        impact=ease(39,43,f)-ease(43,47,f)
        recoil=ease(43,47,f)-ease(47,54,f)
        shut=ease(4,12,f)
        pose('Root')
        # Absolute pitches derived from the bind pose, including its initial knee flex.
        # Fit the shin to the floor when a rigid hood or carried bell
        # arrests the torso a little earlier than the other costumes.
        finish={'Lamplighter':51.7,'Bellringer':52.5,'Bobber':51.7,'Stovemaker':1,'Roofer':10,'Sweep':53,
                'Riveter':26,'Signalman':49}.get(name,59)
        thigh=-14*brace+18*drop-9*hit+finish*tip
        shin=9*brace+95*fold
        if name=='Stovemaker':shin+=10*fold
        # The heavy apron and shield prop the chest up. Rock from knees
        # onto the toes as the torso settles on the rigid equipment.
        if name=='Roofer':shin-=32.75*ease(25,35,f)+19*tip*(1-tip)
        if name=='Stovemaker':shin-=49*ease(31,43,f)
        if name=='Riveter':shin-=27*ease(28,38,f)
        shoe=154*ease(8,19,f)
        waist={'Oarsman':5,'Lamplighter':-2,'Sleepwalker':32,'Bellringer':18,
               'MistBrewer':26,'Bobber':16,'Organist':21,'Roofer':6,'Sweep':24,'Stovemaker':6,
               'Riveter':8,'Signalman':24}.get(name,49)
        hips=4*brace+5*drop+waist*tip
        if name=='Bellringer':
            hips-=10*hit
            thigh+=10*hit
        pitch={'Oarsman':78,'Lamplighter':80,'Bellringer':89,'Diver':70,'Skimmer':77,'Sleepwalker':87,
               'Apiarist':68,'Potter':72,'MistBrewer':88.2,'Bobber':89.35,'Organist':81.6,
               'Roofer':74,'Sweep':85,'Stovemaker':79,'Riveter':78,'Signalman':86}.get(name,74)
        spine=-7*brace+10*drop+9*hit-5*breathe+(pitch-10)*tip-3*recoil
        pose('Pelvis',hips)
        pose('Back',spine,face*(2*brace+3*breathe),0,True)
        turn=25 if name=='Diver' else 62 if name!='Potter' else 51
        nod=7*brace+7*drop+10*hit-6*tip-5*recoil
        pose('Head',spine+nod,5*face*breathe,face*(7*brace+turn*ease(25,42,f)),True)
        pose('Jaw',12*brace+9*hit+6*drop-4*tip+4*recoil)
        for k,side in ((1,'L'),(-1,'R')):
            pose('Thigh_'+side,thigh,absolute=True)
            pose('Knee_'+side,shin,absolute=True)
            pose('Shoe_'+side,shoe,absolute=True)
            pose('Blink'+side)
            if 'Blink'+side in rest:bones['Blink'+side].scale=(1,1-.963*shut,1)
            pose('Brow'+side,0,6*k*shut)
            pose('Ribbon'+side,12*hit-9*impact+6*recoil,k*9*reach)
            pose('Curl'+side,4*hit+7*impact,k*(7*hit-11*impact+6*recoil))
            # Hands reach ahead, elbows give way, then forearms settle outside the face.
            spread=14*brace+16*drop+(18+3*k*face)*tip
            upper=7*brace-14*drop-32*reach+22*tip+4*ease(44,54,f)-6*recoil
            fore=-7*brace-18*drop-36*reach+7*tip
            wrist=fore-3*reach+9*impact
            if name=='Riveter':
                # The gauntlets are modelled on the press. Fold both elbows with it.
                pose('Arm_'+side)
                pose('Elbow_'+side,-8*hit+14*tip)
                pose('Wrist_'+side)
                continue
            if name=='Signalman' and k<0:
                spread+=19*drop
                wrist=-11*drop+49*tip
                fore=-27*drop+28*tip
            if name=='Roofer':
                # Both gloved hands stay on the handles throughout the two impacts.
                pose('Arm_'+side)
                pose('Elbow_'+side)
                pose('Wrist_'+side)
                continue
            if name=='Stovemaker':
                spread+=5*drop
                upper+=24*tip
                fore+=39*tip
                wrist=fore+6*impact
                pose('Plait'+side,-12*hit+22*tip+9*recoil,k*12*tip)
            if name=='Sleepwalker':
                upper+=52*tip
                fore+=58*reach
                wrist=fore
            if name=='Lamplighter' and k>0:
                fore=25*drop+74*tip
                wrist=-38*drop-47*tip
                spread+=9*drop
            if name=='Skimmer' and k>0:
                fore=12*drop-7*tip
                wrist=65*drop+25*tip
                spread+=9*drop
            if name=='Bellringer' and k<0:
                upper-=39*tip+5*ease(44,54,f)
                wrist=-28*drop+27*tip
            if boat:
                spread+=20*drop
                if k<0:
                    wrist=-82*ease(0,14,f)+17*tip
                    upper+=35*tip
                    fore=-18*drop+34*tip
                else:
                    upper+=65*tip
                    fore=7*drop+37*tip
                    wrist=15*tip
            if name=='Organist' and k>0:
                # The hand is a child of the crank, which stays with the case.
                pose('Arm_L',0,-38*tip)
                pose('Elbow_L',-8*tip)
                pose('Wrist_L')
                continue
            pose('Arm_'+side,upper,-k*spread,0,True)
            pose('Elbow_'+side,fore,-k*.68*spread,k*(8*drop+11*tip),True)
            pose('Wrist_'+side,wrist,0,k*11*tip,True)
            pose('Tail'+side,14*brace-16*hit+9*impact+16*tip,k*7*recoil)
            pose('Whisker'+side,6*hit-9*impact,7*k*recoil)
            pose('Flipper'+side,-12*hit+7*recoil)
        if name=='Roofer':
            pose('Shield',-12*hit+16*tip-3*recoil)
            bones['Shield'].location=rest['Shield'].inverted() @ Vector((0,.114*tip,.085*hit+.098*reach))
        if name=='Riveter':
            pose('Press',-8*hit+14*tip)
            pose('Punch',-8*hit+7*recoil)
            for i in range(5):bones['Glint'+str(i)].scale=(.001,)*3
        if name=='Signalman':
            pose('Paddle',12*hit-9*recoil,-57*reach-31*tip)
            pose('Whistle',-16*hit+8*impact,17*tip)
            pose('Cap',-8*hit+13*impact-4*recoil,-17*tip)
            for k,side in ((1,'L'),(-1,'R')):pose('Lock'+side,8*hit-13*impact,8*k*recoil)
        if name=='Sweep':
            pose('Brush',-16*hit+12*breathe,18*tip-7*recoil)
            pose('Scarf',22*hit-16*breathe+33*tip+16*impact,18*tip)
            pose('Tails',11*drop+32*tip-14*recoil)
        if name=='Stovemaker':
            pose('Grille',z=-18*hit)
            bones['Embers'].scale=(1-.998*tip,)*3
            for i in range(3):bones['Puff'+str(i)].scale=(.001,)*3
        if name=='MistBrewer':
            pose('Copper',8*hit-6*breathe+6*impact-4*recoil)
            pose('Lid',-24*hit-41*impact+6*recoil)
            pose('Needle',33*hit-65*impact+17*recoil)
            pose('Valve',0,64*impact)
            for i in range(2):bones['Vapour'+str(i)].scale=(.001,)*3
        if name=='Bobber':
            pose('Float',-4*hit+7*recoil)
            pose('Rod',-18*hit+9*breathe-41*tip+7*recoil)
            pose('Feather',24*hit-4*impact)
        if name=='Organist':
            # The instrument swings out on its straps. The crank and hand travel with it.
            pose('Case',-5*drop-4*tip,-8*tip,29*tip)
            bones['Case'].location=rest['Case'].inverted() @ Vector((.378*tip,.298*tip,.049*tip))
            pose('Crank',12*hit-31*tip+7*recoil)
            pose('Wrist_L',-12*hit+31*tip-7*recoil)
        if 'Pillow' in rest:
            pose('Pillow',0,0,0)
            bones['Pillow'].scale=(1-.999*ease(0,12,f),)*3
            bones['Pillow'].location=rest['Pillow'].inverted() @ Vector((0,.41*ease(0,12,f),0))
        pose('Lantern',-75*ease(6,22,f)-14*tip,4*hit,0,True)
        pose('Pendant',-15*hit+18*impact-9*recoil)
        pose('Satchel',9*brace-8*drop+17*hit+9*impact)
        pose('Hive',6*hit+5*impact)
        pose('Sprout',-11*hit+22*impact-16*recoil)
        pose('Tassel',-22*hit+19*breathe-18*impact+11*recoil)
        pose('Fringe',14*hit-7*impact)
        pose('Bell',8*hit-6*breathe-23*tip+5*recoil)
        pose('Clapper',22*hit-11*breathe-33*tip+14*recoil)
        pose('Lock',-18*hit+23*impact-14*recoil)
        pose('Beard',8*hit+6*impact)
        # Forward movement comes from rotating over the ankle and then both knees.
        # Remove horizontal sliding at the knee while the torso falls.
        knee=bones['Knee_L'].bone.head_local
        hip=bones['Thigh_L'].bone.head_local
        root=bones['Root']
        pelvis=bones['Pelvis'].bone.head_local
        knee_y=(pelvis+rotation(hips)@(hip-pelvis)+rotation(thigh)@(knee-hip)).y
        offset=knee.y-.318*drop-.017*hit-knee_y
        root.location=rest['Root'].inverted() @ Vector((0,offset,0))
        bpy.context.view_layer.update()
        deps=bpy.context.evaluated_depsgraph_get()
        floor=min(v.co.z for m in meshes for v in m.evaluated_get(deps).data.vertices)
        root.location+=rest['Root'].inverted() @ Vector((0,0,-floor))
        for b in bones:key(b,f+1)
    rig.animation_data.action=bpy.data.actions['Idle']
    scene.frame_set(1)
