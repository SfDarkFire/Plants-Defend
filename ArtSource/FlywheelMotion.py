"""Flywheel animation. Absolute-space two-link IK with telescopic forearms.
Clip times, pickup and release frames are shared with FlywheelReview in Unity.
"""
from Foundry import *

CLIPS={'Idle':120,'Wake':108,'DeployL':168,'DeployR':168,'Hurl':207,
       'Recoil':48,'BreakR':81,'BreakL':81,'Breach':102,'Shutdown':135}
GROUND=10.678
DISTANCE=30.25
ROLL=8.575
H=11.94
def ease(t,a,b):
    v=clip((t-a)/(b-a))
    return v*v*(3-2*v)
def pulse(t,a,b,c):return ease(t,a,b)-ease(t,b,c)
def window(t,a,b,c,d):return ease(t,a,b)-ease(t,c,d)
def curve(t,nodes):
    # Non-uniform Hermite interpolation with zero endpoint velocities.
    if t<=nodes[0][0]:return V(nodes[0][1:])
    if t>=nodes[-1][0]:return V(nodes[-1][1:])
    j=next(i for i,v in enumerate(nodes) if v[0]>t)
    a,b=nodes[j-1],nodes[j]
    dt=b[0]-a[0];u=(t-a[0])/dt
    def vel(i):
        if i==0 or i==len(nodes)-1:return V((0,0,0))
        first,last=nodes[i-1],nodes[i+1]
        return (V(last[1:])-V(first[1:]))/(last[0]-first[0])
    return V(a[1:]).lerp(V(b[1:]),u*u*(3-2*u))+dt*u*(1-u)*((1-u)*vel(j-1)-u*vel(j))
def scaled(s):return Matrix.Scale(max(.0001,s),4)

def arch(k,u,a,t):
    # Shared contact profile for the removable guard and its sprung locking pin.
    x=u*2.013
    a+=(.208-.576*u*u+.224*u+.23*abs(u)**13)*max(0,1-(a+.481)/1.827)**2
    rr=2.421-.551*u*u-.028*u
    roll=.683*u-.049*u*u
    return V((k*(x+.094*sin(a)), -(rr+t)*cos(a),.423-roll+(rr+t)*sin(a)))

def toss(f):
    # Grasp, wind up, release from the palm, then first contact with two lanes at frame 148.
    lifting=[(32,-13.02,-4.86,1.52),(52,-12.33,-5.43,8.17),(74,-11.87,-4.51,15.05),
             (88,-11.61,-3.86,15.73),(97,-10.89,-4.79,16.38),(105,-8.11,-8.15,16.74)]
    start=V(lifting[-1][1:]);end=V((-4.2,ROLL-DISTANCE,GROUND+1.455))
    if f<105:
        p=curve(f,lifting)
        # Match the tip velocity to the initial ballistic trajectory.
        if f>97:
            tangent=(end-start)/43+Z*(.5*9.81*43/900)
            p+=tangent*(f-105)*ease(f,97,105)
        q=curve(f,[(32,0,0,8),(58,13,-12,11),(86,-9,16,17),(105,-9,17,14)])
    elif f<148:
        t=(f-105)/43
        p=start.lerp(end,t)+Z*(.5*9.81*t*(1-t)*(43/30)**2)
        q=V((-9*(1-t)+29*sin(pi*t),17*(1-t)-23*sin(pi*t),14*(1-t)+10*sin(pi*t)))
    else:
        u=clip((f-148)/11)
        slide=clip((f-150)/48)
        over=clip((f-175)/28)
        p=end+V((-11.68*slide*slide,-.192*sin(pi*u)-1.784*slide,
                  .539*4*u*(1-u)+.133*pulse(f,159,162,165)-10.88*over*over))
        q=V((sin(tau*u)*5,-sin(pi*u)*4-134*over**1.4,-61*slide*slide))
    return tr(p)@rot(*q)

def pose(clipname,t):
    f=t*CLIPS.get(clipname,1)
    idle=clipname=='Idle'
    rest=clipname=='Bind'
    start=clipname=='Wake'
    deploy=clipname.startswith('Deploy')
    side=1 if clipname.endswith('L') else -1
    throw=clipname=='Hurl'
    broken=clipname.startswith('Break')
    breach=clipname=='Breach'
    down=clipname=='Shutdown'
    hurt=clipname=='Recoil'
    w=tau*t
    action=sin(pi*t)**2
    breathe=sin(w) if idle else 0
    glance=sin(w)*sin(w/2)**2 if idle else 0
    recoil=pulse(f,2,8,26)-.34*pulse(f,16,28,44) if hurt else 0
    shock=(pulse(f,4,13,39)-.32*pulse(f,28,43,59)) if broken or breach else 0
    hit=recoil+shock
    sink=(1-ease(f,9,65)) if start else 0
    startle=pulse(f,45,65,101) if start else 0
    fail=ease(f,45,115) if down else 0
    shudder=sin(f*.78)*pulse(f,2,24,65) if down else 0
    sag=ease(f,14,65) if down else 0
    # The emergency brake catches, slips and catches again before the final sag.
    if down:
        fail=.24*ease(f,46,64)+.76*ease(f,71,114)-.047*pulse(f,61,72,81)
        shudder+=.37*sin(.59*f)*pulse(f,58,66,79)
    # Deliberate anticipation followed by a much faster return.
    lean=pulse(f,1,39,75) if deploy else 0
    look=pulse(f,0,27,64) if deploy else 0
    extend=window(f,71,103,116,157) if deploy else 0
    lift=pulse(f,44,74,108) if deploy else 0
    scoop=pulse(f,3,31,66) if throw else 0
    wind=window(f,40,78,87,107) if throw else 0
    launch=pulse(f,88,111,155) if throw else 0
    watch=window(f,96,124,159,193) if throw else 0
    if start:fail=sink
    yaw=side*(15*lean-6*extend)+3*glance-21*scoop-19*wind+19*launch
    roll=side*(14*lean-4*lift+7*extend)-16*scoop-9*wind+8*launch+5*shudder
    roll+=side*6*shock if broken else 0
    pitch=6*lean+9*extend-5*lift+4*scoop-8*wind+13*launch-12*hit+18*sag-4*startle
    if broken:pitch+=2.2*sin((f-13)*.41)*pulse(f,14,26,47)
    if deploy:pitch+=1.8*pulse(f,98,107,117)-1.4*pulse(f,111,118,129)
    dx=side*(1.71*lean+.46*extend)-1.9*scoop-1.11*wind+.51*launch+.27*shudder
    drop=1.64*lean+.523*extend+1.71*scoop+.41*launch+.48*hit-.34*lift-.58*startle
    drop+=11.51*fail+.72*sag
    body=tr((dx,.47*hit+.42*wind-.65*extend+2.75*fail,H-drop+.113*breathe))
    body=body@rot(pitch,roll,yaw)
    # Tilt about the swivel above the collar. The gaze leads the lifting arm.
    chin=13+15*look+6*extend-4*lift+14*scoop-19*wind+10*watch
    chin+=2.2*breathe-12*hit+22*sag+4*shudder+19*sink
    gaze=side*(26*look+13*lift+5*extend)-18*scoop-17*wind-23*launch-11*watch+18*glance
    # Search for a target, track the release, then return to the centred pose.
    if start:gaze+=-14*pulse(f,39,58,77)+9*pulse(f,67,81,101)
    if down:gaze+=17*pulse(f,5,21,39)-29*pulse(f,29,53,112)
    if throw:chin+=4.3*exp(-.108*abs(f-149))*sin(.53*(f-148))*window(f,143,148,166,185)
    head=body@tr((0,-.331,5.69))@rot(chin,-roll*.54+3*glance,gaze)@tr((0,0,.828))@scaled(1.086)
    jaw=.056*breathe+.039*action+.225*hit+.219*sag+.19*launch+.113*startle
    antenna=2.7*sin(w*2)*(1 if idle else action)+13*hit+9*shudder-8*lift-13*launch
    result={}
    def setbone(name,parent,A):
        result[name]=(parent,A)
        return A
    setbone('Root',None,Matrix.Identity(4))
    setbone('Body','Root',body)
    setbone('Head','Body',head)
    # A sprung brow. The weight lifts on impact, then the driver narrows his eyes.
    brow=-9*hit+4*launch+2.7*look-4*wind+2.5*glance+8*sag-5*startle
    if hurt or broken or breach:brow+=4.4*pulse(f,13,22,44)
    hinge=tr((0,-1.138,1.437))
    setbone('Visor','Head',head@hinge@rot(brow)@hinge.inverted())
    setbone('Jaw','Head',head@tr((0,-1.39,-.859-jaw))@rot(10*jaw))
    setbone('LampBig','Head',head@tr((-.584,-2.14,.475)))
    setbone('LampSmall','Head',head@tr((.958,-2.14,.274)))
    setbone('ExhaustHi','Body',body@tr((-3.98,1.44,8.448)))
    setbone('ExhaustLo','Body',body@tr((-5.066,1.768,7.018)))
    setbone('CoreLight','Body',body@tr((0,-3.38,0)))
    antenna+=4.5*sin(f*.48)*pulse(f,8,18,53) if broken or breach or hurt else 0
    antenna+=6*sin((f-110)*.44)*pulse(f,110,117,146) if throw else 0
    aerial=setbone('Aerial','Head',head@tr((1.222,.215,1.966))@rot(antenna,antenna*.73,0))
    setbone('Beacon','Aerial',aerial@tr((.542,0,1.083)))
    pop=clip((f-16)/55) if breach else 0
    shield=body@tr((3.45*pop,-2.886-4.39*pop,2.4*pop-14.092*pop**2))@rot(-137*pop,98*pop,82*pop)
    cover=1-ease(pop,.82,.962)
    setbone('Faceplate','Body',shield@scaled(cover))
    # Whole revolutions leave a seamless keyed start/end orientation.
    turns=round(CLIPS.get(clipname,0)/72)
    # Ease the governor into rest at each intermission. Add torque on the wind-up.
    spin=360*turns*(t-.63*sin(w)/tau)+42*launch-37*wind+23*lift
    if start:spin=360*turns*ease(f,17,106)
    if down:spin=360*(1-(1-min(1,t*1.95))**3)
    setbone('Rotor','Faceplate',shield@scaled(cover)@tr((0,-.117,0))@rot(0,-spin,0))
    bracket=body@tr((0,-2.857,0))
    ruptured=setbone('Rupture','Body',bracket@scaled(1 if rest or down else ease(pop,0,.108)))
    # These are children of the shell. They stay attached after the wheel is ejected.
    for k,b in [(-1,'R'),(1,'L')]:
        shake=(21*sin((f-16)*.531)*window(f,16,19,23,71) if breach else 0)
        shake+=6*breathe+6*lean+9*lift-8*launch+11*shudder
        pivot=tr((k*2.42,-.036,1.94))
        setbone('Lead'+b,'Rupture',ruptured@pivot@rot(.51*shake,k*shake)@pivot.inverted())
    # Exposed copper governor turns independently of the ejected protective wheel.
    vent=360*(t-.76*sin(w)/tau)*round(CLIPS.get(clipname,0)/39)
    if down:vent=360*(1-(1-min(1,t*1.912))**2)
    setbone('Governor','Rupture',ruptured@rot(0,vent))
    car=toss(f) if throw else tr((-13.02,-4.86,1.52))
    show=1 if rest else window(f,2,7,196,202) if throw else 0
    setbone('Cargo','Root',car@scaled(show))
    for k,b in [(-1,'R'),(1,'L')]:
        for j,c in [(-1,'F'),(1,'B')]:
            squash=.186*pulse(f,147.2,149,152)+.114*pulse(f,157,159,162) if throw else 0
            turn=clip((f-148)/50) if throw else 0
            rollwheel=275*turn*turn+86*(ease(f,35,147) if throw else 0)
            wheel=car@scaled(show)@tr((k*1.751,j*1.952,-.637+squash))
            steer=-23*window(f,148,168,180,197) if throw and j==-1 else 0
            setbone('Tyre'+b+c,'Cargo',wheel@rot(rollwheel,0,steer))
    for k,b in [(-1,'R'),(1,'L')]:
        shoulder=body@V((k*4.68,0,1.44))
        # Shoulder plating stays on the chassis and exposes the dark bearing underneath.
        fly=clip((f-10)/54) if broken and side==k else 0
        arc=V((k*(.986+6.85*fly),-.39-3.85*fly,3.8*fly-17.118*fly**2))
        shrug=.136*breathe+.61*hit+(.61*lift if k==side else 0)+(.725*wind if k==-1 else 0)
        mount=body@tr((k*5.623,-.017,1.654+shrug))
        armour=mount@tr(arc-V((k*.986,-.39,0)))
        setbone('Fender'+b,'Body',armour@rot(119*fly,k*(115*fly-7*shrug),-k*107*fly)
                @scaled(1-ease(fly,.916,.998)))
        pin=clip((f-7)/40) if broken and side==k else 0
        base=arch(k,-.646,-.139,-.04)
        offset=V((k*8.674*pin,-6.228*pin,5.42*pin-19.09*pin*pin))
        setbone('Latch'+b,'Body',mount@tr(base+offset)@rot(-274*pin,k*223*pin,99*pin)
                @rot(89,0,-k*.646*24)@scaled(1-ease(pin,.943,.998)))
        grip=V((2.963*k,-5.893,H-1.416))
        direction=V((-.928*k,-.391,.046)).normalized()
        amount=.486
        grip+=V((.075*k*breathe,-.158*breathe,.149*breathe+.114*k*glance))
        amount+=.107*breathe
        guide=V((-.323*k,-.446,.796))
        holding=throw and k<0
        if deploy and side==k:
            dest=V((k*2.8,16.1-DISTANCE,GROUND-3.85*(3.616/12.25)+2.04))
            low=V((9.46*k,-1.65,2.06))
            grip=curve(f,[(0,*grip),(14,k*7.61,-4.75,10.36),(27,k*9.34,-2.41,5.71),
                         (36,*low),(44,*low),(61,k*9.51,-3.15,10.16),(77,k*7.36,-7.46,15.65),
                         (93,k*3.47,-13.1,13.43),(104,*dest),(115,*dest),
                         (128,k*3.54,-12.11,14.427),(147,k*7.144,-6.513,12.165),(168,*grip)])
            grab=window(f,1,32,122,166)
            direction=direction.lerp(V((-.174*k,-.129,-1)),grab).normalized()
            amount+=.478*window(f,31,42,106,114)-.274*pulse(f,7,25,32)-.333*pulse(f,114,124,145)
        elif holding:
            # One finger across the roof and two under the chassis. Lock the palm in
            # car space until release. A separate path follows through from that frame.
            before=grip.copy()
            socket=V((1.177,.266,.305))
            grip=grip.lerp(car@socket,ease(f,1,29))
            if f>105:
                edge=toss(105)@socket
                grip=curve(f,[(105,*edge),(110,-5.15,-9.644,16.58),(117,-4.78,-10.882,15.413),
                             (130,-6.121,-10.379,12.67),(157,-7.86,-7.182,10.457),(190,*before)])
            amount-=.531*window(f,102,112,129,169)
        else:
            grip+=V((k*(2.94*lean+2.78*scoop+2.247*launch+1.99*extend),
                      1.878*lean+.641*scoop-.19*extend,-1.28*lean-.72*scoop+.191*wind-.81*extend))
            if idle:
                grip+=V((k*.17*sin(2*w),.288*k*glance,.21*k*glance))
        grip+=V((k*(1.256*hit+1.646*sag+.57*shudder),1.277*hit+.758*sag+3.26*fail,
                  -.602*hit+.76*startle-2.533*sag-7.11*fail))
        amount+=.246*hit-.24*sag
        if start:
            # Prime the two claw assemblies in succession.
            delay=6*k
            amount+=.414*pulse(f,44+delay,57+delay,71+delay)
            grip+=V((k*.66,-.32,.624))*pulse(f,51+delay,69+delay,93+delay)
        if down:
            grip+=V((.47*k,-.734,.96))*pulse(f,9,24,49)
            amount+=.51*pulse(f,7,24,42)-.31*pulse(f,39,56,86)
        direction=direction.lerp(V((-.34*k,-.531,-.853)),.81*sag+.71*sink).normalized()
        hand=axis(direction,guide)@rot(0,0,180+k*(53-17*(grab if deploy and side==k else 0)))
        if holding:
            reachcar=window(f,1,24,105,126)
            carry=toss(min(105,f)).to_quaternion()@rot(0,-90,0).to_quaternion()@rot(0,0,180).to_quaternion()
            ready=axis(V((-.11,-1,.19)),V((0,0,-1))).to_quaternion()
            openhand=hand.to_quaternion().slerp(ready,window(f,0,13,132,174))
            hand=openhand.slerp(carry,reachcar).to_matrix().to_4x4()
            direction=hand.to_3x3()@Z
        wrist=grip-direction*2.507
        # The elbow stays on its outward pole even when reaching below the eaves.
        line=wrist-shoulder
        d=line.length;line.normalize()
        pole=V((k*1.1,.435,-.77))
        if holding:pole=pole.lerp(Z,window(f,3,28,106,141))
        normal=(pole-line*line.dot(pole)).normalized()
        upper=3.669
        lower=max(4.348,d-upper+.258)
        reach=max(-upper+.008,min(upper-.008,(upper**2+d*d-lower**2)/max(.002,2*d)))
        elbow=shoulder+reach*line+sqrt(upper**2-reach**2)*normal
        lower=(wrist-elbow).length
        up=along(shoulder,elbow,Y)
        low=along(elbow,wrist,guide)
        setbone('Upper'+b,'Body',up)
        setbone('Elbow'+b,'Upper'+b,low)
        slide=low@tr((0,0,.633))
        setbone('Slides'+b,'Elbow'+b,slide@Matrix.Diagonal((1,1,max(.4,lower-2.976),1)))
        setbone('Cuff'+b,'Elbow'+b,low@tr((0,0,lower)))
        setbone('Palm'+b,'Cuff'+b,tr(wrist)@hand)
        setbone('Hook'+b,'Palm'+b,tr(grip)@hand)
        for i in range(3):
            # One opposing thumb and two independently sprung fingers.
            sign=-1 if i==0 else 1
            base=tr(wrist)@hand@tr((sign*.678,[0,-.447,.447][i],.621))
            a=amount+.046*action*sin(2*w+i)*(1-amount)
            if i>0:
                spread=1-(grab if deploy and side==k else reachcar if holding else 0)
                a-=.322*k*(2*i-3)*spread
            if i==2:a+=.049*(1-a)+.083*k*glance
            if idle:a+=.172*pulse(f,26+i*7,33+i*7,51+i*7)*(.75+.25*k)
            angles=(39-17*a,13-32*a,-12-42*a)
            if holding:
                close=window(f,19,32,104,111)
                wide=(75,64,15) if i==0 else (49,30,-21) if f<95 else (59,43,-5)
                shut=(62,45,6) if i==0 else (41,25,-20)
                angles=[v+reachcar*(u+close*(w-u)-v) for v,u,w in zip(angles,wide,shut)]
                if i>0:
                    # Fold the lower pads up to clear the road before lifting the chassis.
                    tuck=window(f,18,26,32,37)
                    angles[1]-=5*tuck
                    angles[2]-=10*tuck
            parent='Palm'+b
            for j,(theta,length) in enumerate(zip(angles,(.9,.796,.589))):
                M=base@rot(0,sign*theta,0)
                key='Digit'+b+str(i)+str(j)
                setbone(key,parent,M);parent=key
                base=tr(M@V((0,0,length)))@hand
    return result
