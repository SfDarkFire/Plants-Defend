using System;
using System.IO;
using System.Threading.Tasks;
using Daybreak;
using UnityEngine;
using Object=UnityEngine.Object;

public static class DaylightFrames
{
    static readonly string[] Names={"01-Plants","02-Town","03-Pods","04-Chime","05-Duet",
        "06-Helmets","07-Courier","08-Potter","09-Volley","10-Stride","11-Lunge","12-Ice"};
    public static Task<string> Probe()=>Capture("Temp/Daylight",960,540,true);
    public static Task<string> Stills()=>Capture("Docs/Screenshots/Stage-1/Daylight",1920,1080,false);

    static async Task<string> Capture(string folder,int width,int height,bool portraits)
    {
        var scene=Object.FindAnyObjectByType<DaylightReview>();
        if(!Application.isPlaying || !scene)throw new InvalidOperationException("Run DaylightReview");
        var cam=scene.lens;
        var target=cam.targetTexture;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            Directory.CreateDirectory(folder);
            scene.Paused=true;
            cam.targetTexture=rt;
            void Shot(string name, Vector3 aim, Vector3 offset, float fov)
            {
                cam.transform.position=aim+offset;
                cam.transform.LookAt(aim);
                cam.fieldOfView=fov;
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
            }
            void Isolate(ActorSkin focus)
            {
                foreach(var actor in scene.cast)
                    foreach(var part in actor.GetComponentsInChildren<SkinnedMeshRenderer>())
                        part.forceRenderingOff=focus && actor!=focus;
            }
            void Row(int shot,int start,int end,float y,float distance,float rise,float side=0,float angle=40)
            {
                for(int i=0;i<scene.cast.Length;i++)
                    foreach(var part in scene.cast[i].GetComponentsInChildren<SkinnedMeshRenderer>())
                        part.forceRenderingOff=i<start || i>end;
                var point=(scene.cast[start].transform.position+scene.cast[end].transform.position)*.5f;
                Shot(Names[shot],point+Vector3.up*y,new Vector3(side,rise,start<7?-distance:distance),angle);
                Isolate(null);
            }
            for(int i=0;i<scene.cast.Length;i++)
                scene.cast[i].Sample(ActorSkin.Idle,(i*.18f+.07f)%.52f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Row(0,0,6,.79f,6.99f,1.19f,0,66);
            Row(1,7,11,1.22f,6.93f,.83f,0,51);
            Row(2,0,1,.904f,3.46f,.49f,.23f);
            Row(3,2,4,.855f,4.82f,.7f,.23f,43);
            Row(4,5,6,.76f,3.59f,.78f,.21f);
            Row(5,7,8,1.15f,3.92f,.27f,.05f,38);
            Row(6,9,9,1.12f,3.37f,.36f,1.95f,38f);
            Isolate(null);
            Row(7,10,11,1.312f,4.36f,.25f,0,40);
            for(int i=0;i<scene.cast.Length;i++)
            {
                var c=scene.cast[i];
                bool plant=i<7;
                float sign=plant?-1:1;
                Vector3 p=c.transform.position+Vector3.up*(plant?.928f:1.239f);
                if(portraits)
                {
                    Shot(c.name,p,new Vector3(.42f,.34f,sign*(plant?2.75f:3.67f)),44);
                    Isolate(c);
                    Shot(c.name+"Side",p,new Vector3(plant?2.67f:3.91f,.28f,sign*.64f),44);
                    Isolate(null);
                }

            }
            await Awaitable.NextFrameAsync();
            for(int i=0;i<scene.cast.Length;i++)
                scene.cast[i].Sample(i<7?ActorSkin.Attack:ActorSkin.Walk,i<7?.37f:.1f+i*.054f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Row(8,0,1,.87f,3.64f,.72f,.66f);
            Row(9,8,10,1.15f,5.21f,.7f,-.59f,41);
            scene.cast[7].Sample(ActorSkin.Attack,.47f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Isolate(scene.cast[7]);
            Shot(Names[10],scene.cast[7].transform.position+new Vector3(0,.962f,.65f),
                new Vector3(3.42f,.315f,2.1f),37);
            Isolate(scene.cast[3]);
            scene.cast[3].Sample(ActorSkin.Attack,.47f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            Row(11,3,3,.75f,2.35f,.2f,1.53f,41);
            Isolate(null);
        }
        finally
        {
            foreach(var part in scene.cast)
                foreach(var r in part.GetComponentsInChildren<SkinnedMeshRenderer>())r.forceRenderingOff=false;
            cam.targetTexture=target;
            RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);
            Object.Destroy(image);
            scene.Home();
            scene.Select(0);
            scene.Paused=false;
        }
        return folder;
    }
}
