using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Daybreak;
using UnityEngine;
using Object=UnityEngine.Object;

public static class FlywheelFrames
{
    static readonly string[] names={"01-Idle","02-Rise","03-Left","04-Throw","05-Contact",
        "06-First","07-Right","08-Second","09-Core","10-Shutdown","11-Profile","12-Pickup"};
    static readonly float[] moments={.6f,2.1f,2.94f,3.92f,5.026f,.865f,3.318f,.824f,2.27f,1.396f,1.73f,1.38f};
    static readonly int[] ids={1,0,2,3,3,5,6,7,9,11,1,2};
    public static Task<string> Perimeter()=>Draw("Temp/Fly-Roof",848,478,0,9,4);
    static readonly int[] view={1,1,1,1,3,3,1,2,9};
    static readonly float[] sec={.97f,1.96f,1.5f,.88f,2.7f,4.87f,.62f,3.8f,1.12f};
    public static Task<string> Details()=>Draw("Temp/Fly-Detail",848,478,0,9,3);
    static readonly int[] study={1,1,1,2,2,3,3,9,11};
    static readonly float[] pose={.6f,.68f,.01f,2.65f,3.54f,2.52f,3.215f,2.97f,1.96f};
    // Observe normal playback without sampling or changing its speed.
    public static async Task<string> Watch()
    {
        var scene=Object.FindAnyObjectByType<FlywheelReview>();
        if(!Application.isPlaying || !scene || scene.Paused)throw new InvalidOperationException("Run the review");
        float start=Time.time;
        int n=0,wraps=0;
        float previous=scene.Seconds,gap=0;
        string action=scene.Action;
        string result=action;
        while(Time.time-start<scene.Period+.1f)
        {
            await Awaitable.NextFrameAsync();
            if(scene.Seconds<previous)wraps++;
            if(action!=scene.Action)
            {
                if(n>0 && gap<1.90f)throw new Exception(action+" ended early, gap "+gap);
                n++;
                action=scene.Action;
                result+=" "+action;
            }
            gap=scene.GapTime;
            previous=scene.Seconds;
        }
        if(wraps!=1 || n<scene.Starts.Count)throw new Exception(result);
        return (Time.time-start).ToString("F2")+" s, "+n+" transitions, "+wraps+" wrap. "+result;
    }

    public static Task<string> Probe()=>Draw("Temp/Fly-Probe",1000,562,0,names.Length,0);
    public static Task<string> Stills()=>Draw("Docs/Screenshots/Stage-6/Flywheel",1920,1080,0,names.Length,0);
    public static Task<string> Strip(int action,int count)=>Draw("Temp/Fly-Check",720,404,0,count,1,action);
    public static Task<string> Sequence(int first,int count)=>Draw("Temp/Fly-Film",864,486,first,count,2);

    // Real-time excerpts, each cut starts on a frame of the matching imported take.
    static readonly int[] takes={0,1,2,3,4,5,6,7,9,10,11};
    static readonly int[] frames={39,21,63,82,20,26,33,26,42,38,60};
    static readonly float[] offsets={.48f,.2f,.69f,1.26f,.05f,0,2.15f,0,0,2.01f,0};
    static int Cut(int frame,out int local)
    {
        for(int i=0;i<frames.Length;i++)
        {
            if(frame<frames[i]){local=frame;return i;}
            frame-=frames[i];
        }
        throw new ArgumentOutOfRangeException(nameof(frame));
    }

    static async Task<string> Draw(string folder,int width,int height,int first,int count,int mode,int act=0)
    {
        var scene=Object.FindAnyObjectByType<FlywheelReview>();
        if(!Application.isPlaying || !scene)throw new InvalidOperationException("Start FlywheelReview");
        var cam=scene.eye;
        float start=scene.Seconds;
        bool paused=scene.Paused;
        var target=cam.targetTexture;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        var position=cam.transform.position;
        var rotation=cam.transform.rotation;
        var fov=cam.fieldOfView;
        try
        {
            Directory.CreateDirectory(folder);
            for(int i=first;i<first+count;i++)
            {
                float t=mode==4?scene.Starts[view[i]]+sec[i]:mode==3?scene.Starts[study[i]]+pose[i]:mode==0?scene.Starts[ids[i]]+moments[i]:mode==1?
                    scene.Starts[act]+((act+1<scene.Starts.Count?scene.Starts[act+1]:scene.Period)
                    -scene.Starts[act]-FlywheelReview.Interval)*i/(count-1):i/15f;
                int cut=-1;
                if(mode==2)
                {
                    cut=Cut(i,out int local);
                    t=scene.Starts[takes[cut]]+offsets[cut]+local/15f;
                }
                scene.Hold(t);
                await Awaitable.NextFrameAsync();
                await Awaitable.NextFrameAsync();
                cam.targetTexture=rt;
                cam.transform.SetPositionAndRotation(position,rotation);
                cam.fieldOfView=fov;
                void Look(Vector3 pos,Vector3 aim,float angle)
                {
                    cam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(aim-pos));
                    cam.fieldOfView=angle;
                }
                Vector3 Roof(float x,float z)=>FlywheelReview.OnRoof(new(x,0,z));
                if(mode==0 || mode==2)
                {
                    int shot=mode==0?i:cut switch {0=>0,1=>0,2=>2,3=>3,4=>5,5=>5,6=>6,7=>7,8=>8,9=>2,_=>0};
                    if(shot==1)Look(Roof(-6.34f,11.3f),new(0,6.11f,29.3f),40);
                    if(shot==2)Look(Roof(-2.21f,5.16f),new(.4f,3.431f,26.86f),mode==2?47:44);
                    if(shot==3)Look(Roof(2.94f,-.58f),new(-2,3.12f,19),44);
                    if(shot==4)Look(Roof(4.72f,-1.23f),new(-2.78f,3.13f,15.84f),51);
                    if(shot==5)Look(Roof(-2.51f,4.14f),new(-1.1f,3.42f,28),39);
                    if(shot==6)Look(Roof(3.46f,4.19f),new(-.87f,2.38f,25.9f),45);
                    if(shot==7)Look(Roof(4.54f,8.55f),new(1.38f,4.26f,28),42);
                    if(shot==8)Look(Roof(-1.42f,7.53f),new(0,3.61f,29),mode==0?41:44);
                    if(shot==9)Look(Roof(3.95f,8.38f),new(0,3.586f,29.648f),43);
                    if(shot==10)Look(new(12.47f,5.74f,23.49f),new(0,4.667f,30.25f),65);
                    if(shot==11)Look(new(12.02f,-6.46f,23.34f),new(9.46f,-8.554f,28.6f),61);
                }
                if(mode==3)
                {
                    Vector3 P(string id)=>scene.Joint(id).position;
                    void Detail(string id,Vector3 d,float angle)=>Look(P(id)+d,P(id),angle);
                    if(i==0)Detail("Head",new(2,1,-9),39);
                    if(i==1)Detail("HookR",new(4.5f,4,-7),41);
                    if(i==2)Detail("FenderL",new(6,1,-9),40);
                    if(i==3)Detail("HookL",new(4,-2,-7),45);
                    if(i==4)Detail("HookL",new(-4,2,-6),49);
                    if(i==5)Detail("Cargo",new(-9,6,-6),50);
                    if(i==6)Detail("Cargo",new(-6,4,-9),53);
                    if(i==7)Detail("CoreLight",new(-3,.5f,-8),48);
                    if(i==8)Look(new(6,3,13),P("Head")-Vector3.up*2,42);
                }
                if(mode==4)
                {
                    Vector3 Head()=>scene.Joint("Head").position;
                    Vector3 Foot(float x,float z)=>FlywheelReview.OnRoof(new(x,0,z));
                    if(i==0)Look(Foot(0,-12),Head()-6*Vector3.up,38);
                    if(i==1)Look(Foot(6.6f,12),Head()-4*Vector3.up,49);
                    if(i==2)Look(Foot(-6.6f,12),Head(),26);
                    if(i==3)Look(Foot(5,2),new(23,-5,1),50);
                    if(i==4)Look(Foot(6,0),new(-4,1,14),49);
                    if(i==5)Look(Foot(-4.2f,7),new(-4,2,29),52);
                    if(i==6)Look(Foot(0,0),new(1,-1,-21),49);
                    if(i==7)Look(Foot(2.8f,12),new(2.8f,.42f,16),52);
                    if(i==8)Look(Foot(-5,9),new(0,.68f,29),44);
                }
                scene.RefreshEffects();
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                string path=Path.Combine(folder,(mode==0?names[i]:i.ToString("D4"))+".png");
                File.WriteAllBytes(path,image.EncodeToPNG());
                cam.targetTexture=target;
                RenderTexture.active=active;
            }
        }
        finally
        {
            cam.targetTexture=target;
            cam.transform.SetPositionAndRotation(position,rotation);
            cam.fieldOfView=fov;
            RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);
            Object.Destroy(image);
            scene.Hold(start);
            if(!paused)scene.Resume();
        }
        return count+" frames in "+folder;
    }
}
