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
    static readonly string[] Moon={"01-Mushrooms","02-NightShift","03-Crescent","04-Canopy","05-Lotus","06-Lantern","07-Pillow","08-Bronze","09-Volley","10-Guard","11-Dash","12-Toll","13-Gallery"};
    static readonly string[] Pool={"01-Shore","02-Crew","03-Arrowleaf","04-Bladderwort","05-Pitcher","06-Thunderpear","07-Physalis","08-Oarsman","09-Diver","10-Skimmer","11-Gallery","12-Shot","13-Spark","14-Row","15-Swim","16-Catch","17-Knees","18-Landing",
        "19-DayKnees","20-DayLanding","21-NightKnees","22-NightLanding","23-ProfileKnees","24-ProfileLanding"};
    public static Task<string> PoolProbe()=>Capture("Temp/Poolside",960,540,true,false,true);
    public static Task<string> PoolStills()=>Capture("Docs/Screenshots/Stage-3/Poolside",1920,1080,false,false,true);
    public static Task<string> MoonProbe()=>Capture("Temp/Moonlight",960,540,true,true);
    public static Task<string> MoonStills()=>Capture("Docs/Screenshots/Stage-2/Moonlight",1920,1080,false,true);
    public static Task<string> Probe()=>Capture("Temp/Daylight",960,540,true);
    public static Task<string> Stills()=>Capture("Docs/Screenshots/Stage-1/Daylight",1920,1080,false);

    static async Task<string> Capture(string folder,int width,int height,bool portraits,bool night=false,bool pool=false)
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
                Shot((pool?Pool:night?Moon:Names)[shot],point+Vector3.up*y,new Vector3(side,rise,DaylightReview.IsPlant(start)?-distance:distance),angle);
                Isolate(null);
            }
            for(int i=0;i<scene.cast.Length;i++)
                scene.cast[i].Sample(ActorSkin.Idle,(i*.18f+.07f)%.52f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            if(pool)
            {
                scene.cast[18].plates.enabled=true;
                scene.cast[27].plates.enabled=true;
                Row(0,20,24,.81f,6.83f,1.05f,0,51);
                Row(1,25,27,1.18f,6.37f,.54f,0,40);
                for(int i=20;i<=27;i++)
                {
                    bool flower=i<25;
                    Row(i-18,i,i,flower?.806f:1.168f,flower?3.09f:4.09f,flower?.32f:.27f,
                        i==20?-.91f:i==25?1.12f:i==26?-1.27f:i==27?-1.26f:.42f,flower?41:38);
                }
                Shot(Pool[10],new Vector3(0,.69f,0),new Vector3(-1.42f,14.55f,-15.58f),61);
                async Task RenderPose()
                {
                    await Awaitable.NextFrameAsync();
                    await Awaitable.NextFrameAsync();
                }
                for(int i=20;i<25;i++)scene.cast[i].Sample(ActorSkin.Attack,i==20?.36f:.454f);
                scene.cast[25].Sample(Animator.StringToHash("Base Layer.Row"),.78f);
                scene.cast[26].Sample(Animator.StringToHash("Base Layer.Swim"),.26f);
                scene.cast[27].Sample(Animator.StringToHash("Base Layer.Catch"),.48f);
                await RenderPose();
                Row(11,20,21,.85f,3.92f,.56f,-.52f);
                Row(12,22,24,.83f,5.11f,.72f,.28f,43);
                Row(13,25,25,1.12f,2.77f,.59f,3.23f,39);
                Row(14,26,26,.76f,1.56f,.76f,-3.48f,37);
                Row(15,27,27,1.19f,3.2f,.34f,3.02f,39);
                scene.Select(4);
                foreach(int f in new[]{18,54})
                {
                    foreach(var actor in scene.cast)
                        if(actor.animator.HasState(0,ActorSkin.Walk))actor.Sample(ActorSkin.Death,f/54f);
                    await RenderPose();
                    Row(f==18?16:17,25,27,f==18?.78f:.44f,6.08f,1.65f,1.21f,39);
                    Row(f==18?18:19,7,11,f==18?.79f:.52f,8.84f,2.27f,.46f,48);
                    Row(f==18?20:21,17,19,f==18?.83f:.5f,7.05f,1.72f,.68f,39);
                    Isolate(scene.cast[7]);
                    Shot(Pool[f==18?22:23],scene.cast[7].transform.position+new Vector3(0,f==18?.79f:.52f,.61f),
                        new Vector3(3.55f,.39f,.21f),36);
                    Isolate(null);
                    if(portraits)
                        foreach(var actor in scene.cast)
                        {
                            if(!actor.animator.HasState(0,ActorSkin.Walk))continue;
                            Isolate(actor);
                            Shot(actor.name+f,actor.transform.position+new Vector3(0,f==18?.79f:.42f,.64f),
                                new Vector3(3.55f,.39f,.21f),36);
                        }
                    Isolate(null);
                }
                return folder;
            }
            if(night)
            {
                scene.cast[18].plates.enabled=true;
                scene.lamplighter.Lamp(true);
                Row(0,12,16,.79f,6.81f,1.09f,0,52);
                Row(1,17,19,1.18f,5.82f,.47f,0,40);
                Row(2,12,13,.825f,3.37f,.37f,.09f);
                Row(3,14,15,.762f,3.16f,.56f,-.21f);
                Row(4,16,16,.299f,2.26f,.855f,.34f,35);
                Row(5,17,17,1.163f,3.92f,.27f,-1.1f,38);
                Row(6,18,18,1.201f,3.91f,.14f,1.17f,38);
                Row(7,19,19,1.19f,3.83f,.32f,-1.67f,38);
                Shot(Moon[12],new Vector3(5.77f,.72f,0),new Vector3(-1.45f,11.38f,-11.8f),56);
                if(portraits)
                    for(int i=12;i<DaylightReview.PoolStart;i++)
                    {
                        var actor=scene.cast[i];
                        bool plant=DaylightReview.IsPlant(i);
                        Isolate(actor);
                        var aim=actor.transform.position+Vector3.up*(i==16?.41f:plant?.796f:1.174f);
                        Shot(actor.name+"Side",aim,new Vector3(i==16?1.82f:plant?2.45f:3.58f,.26f,plant?-.34f:.32f),43);
                        Isolate(null);
                    }
                scene.cast[12].Sample(ActorSkin.Attack,.185f);
                scene.cast[13].Sample(ActorSkin.Attack,.412f);
                scene.cast[14].Sample(ActorSkin.Attack,.474f);
                scene.cast[15].Sample(ActorSkin.Attack,.493f);
                scene.cast[18].plates.enabled=false;
                scene.cast[18].Sample(ActorSkin.Dash,.172f);
                scene.cast[19].Sample(ActorSkin.Attack,.483f);
                await Awaitable.NextFrameAsync();
                await Awaitable.NextFrameAsync();
                Row(8,12,13,.849f,3.58f,.44f,.56f);
                Row(9,14,15,.694f,3.37f,.37f,.18f);
                Row(10,18,18,1.123f,2.77f,.3f,2.98f,39);
                Row(11,19,19,1.183f,-1.82f,.47f,-3.69f,38);
                return folder;
            }
            Row(0,0,6,.79f,6.99f,1.19f,0,66);
            Row(1,7,11,1.22f,6.93f,.83f,0,51);
            Row(2,0,1,.904f,3.46f,.49f,.23f);
            Row(3,2,4,.855f,4.82f,.7f,.23f,43);
            Row(4,5,6,.76f,3.59f,.78f,.21f);
            Row(5,7,8,1.15f,3.92f,.27f,.05f,38);
            Row(6,9,9,1.12f,3.37f,.36f,1.95f,38f);
            Isolate(null);
            Row(7,10,11,1.312f,4.36f,.25f,0,40);
            for(int i=0;i<DaylightReview.DayCount;i++)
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
            for(int i=0;i<DaylightReview.DayCount;i++)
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
            if(pool)scene.Pool();else if(night)scene.Night();else scene.Home();
            scene.Select(0);
            scene.Paused=false;
        }
        return folder;
    }
}
