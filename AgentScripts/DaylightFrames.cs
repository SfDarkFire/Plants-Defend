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
    static readonly string[] Stars={"01-Flowers","02-Crew","03-Sparkcone","04-Pomegranate","05-Starleaf","06-Parasol","07-Lungwort","08-Riveter","09-Signalman","10-Gallery","11-Burst","12-Fruit","13-Charge","14-Double","15-Open","16-Honey","17-Plate","18-Press","19-Whistle","20-Knees","21-Landing","22-Pack"};
    public static Task<string> StarProbe()=>Capture("Temp/Starlight",960,540,true,stars:true);
    public static Task<string> StarStills()=>Capture("Docs/Screenshots/Stage-6/Starlight",1920,1080,false,stars:true);
    static readonly string[] Roof={"01-Flowers","02-Crew","03-Rowan","04-ResinPine","05-Houseleek","06-Thistle","07-Firepoppy","08-Roofer","09-Sweep","10-Stovemaker","11-Gallery","12-Volley","13-Resin","14-Recover","15-Bur","16-Pod","17-Shatter","18-Slide","19-Furnace","20-Slam","21-Knees","22-Landing"};
    public static Task<string> RoofProbe()=>Capture("Temp/Sunroof",960,540,true,roof:true);
    public static Task<string> RoofStills()=>Capture("Docs/Screenshots/Stage-5/Sunroof",1920,1080,false,roof:true);
    static readonly string[] Mist={"01-Flowers","02-Crew","03-Sundew","04-Cattail","05-Windflower","06-Hazel","07-Rootpot","08-MistBrewer","09-Bobber","10-Organist","11-Gallery","12-Dew","13-Wind","14-Boiler","15-Prepare","16-Dash","17-Heal","18-Knees","19-Landing","20-Sling"};
    public static Task<string> MistProbe()=>Capture("Temp/Mistlight",960,540,true,mist:true);
    public static Task<string> MistStills()=>Capture("Docs/Screenshots/Stage-4/Mistlight",1920,1080,false,mist:true);
    public static Task<string> PoolProbe()=>Capture("Temp/Poolside",960,540,true,false,true);
    public static Task<string> PoolStills()=>Capture("Docs/Screenshots/Stage-3/Poolside",1920,1080,false,false,true);
    public static Task<string> MoonProbe()=>Capture("Temp/Moonlight",960,540,true,true);
    public static Task<string> MoonStills()=>Capture("Docs/Screenshots/Stage-2/Moonlight",1920,1080,false,true);
    public static Task<string> Probe()=>Capture("Temp/Daylight",960,540,true);
    public static Task<string> Stills()=>Capture("Docs/Screenshots/Stage-1/Daylight",1920,1080,false);

    static async Task<string> Capture(string folder,int width,int height,bool portraits,bool night=false,bool pool=false,bool mist=false,bool roof=false,bool stars=false)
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
                Shot((stars?Stars:roof?Roof:mist?Mist:pool?Pool:night?Moon:Names)[shot],point+Vector3.up*y,new Vector3(side,rise,DaylightReview.IsPlant(start)?-distance:distance),angle);
                Isolate(null);
            }
            for(int i=0;i<scene.cast.Length;i++)
                scene.cast[i].Sample(ActorSkin.Idle,(i*.18f+.07f)%.52f);
            await Awaitable.NextFrameAsync();
            await Awaitable.NextFrameAsync();
            if(stars)
            {
                async Task Sync()
                {
                    await Awaitable.NextFrameAsync();
                    await Awaitable.NextFrameAsync();
                }
                void Sample(int i,string clip,float t)=>scene.cast[i].Sample(Animator.StringToHash("Base Layer."+clip),t);
                Row(0,44,48,.81f,7.23f,1.29f,0,49);
                Row(1,49,50,1.074f,4.45f,.34f,.13f,39);
                Row(2,44,44,.758f,2.77f,.31f,-.5f,37);
                Row(3,45,45,.935f,3.51f,.33f,-.6f,37);
                Row(4,46,46,.926f,3.32f,.31f,.55f,37);
                Row(5,47,47,.774f,2.87f,.62f,.35f,37);
                Row(6,48,48,.746f,2.91f,.24f,-.62f,37);
                Row(7,49,49,1.062f,3.67f,.28f,1.53f,37);
                Row(8,50,50,1.074f,3.68f,.24f,1.36f,37);
                Row(21,49,49,1.062f,-3.04f,.51f,-2.36f,37);
                Shot(Stars[9],new Vector3(6.75f,.6f,0),new Vector3(-1,27,-29),65);
                if(portraits)
                {
                    for(int i=44;i<=50;i++)
                    {
                        var actor=scene.cast[i];
                        Isolate(actor);
                        bool p=DaylightReview.IsPlant(i);
                        float h=i==45 || i==46?.933f:p?.796f:1.074f;
                        Shot(actor.name+"Side",actor.transform.position+Vector3.up*h,
                            new Vector3(p?3.11f:3.72f,.28f,p?-.39f:.46f),39);
                    }
                    Isolate(null);
                }
                Sample(44,"Burst",.694f);
                Sample(45,"Attack",.563f);
                Sample(46,"Charge",.49f);
                Sample(47,"Open",.691f);
                Sample(48,"Attack",.672f);
                Sample(49,"Rivet1",.432f);
                Sample(50,"Whistle",.552f);
                await Sync();
                Row(10,44,44,.86f,3.17f,.57f,1.21f,39);
                Row(11,45,45,1.31f,3.68f,.27f,3.27f,39);
                Row(12,46,46,1.04f,3.59f,.24f,-.74f,38);
                Row(14,47,47,.862f,3.48f,1.05f,-.74f,39);
                Row(15,48,48,.76f,2.87f,.24f,-.91f,38);
                Row(16,49,49,1.111f,3.71f,.44f,-1.34f,37);
                Row(18,50,50,1.213f,3.91f,.24f,.93f,39);
                Sample(46,"Charge",.774f);
                Sample(49,"Rivet3",.69f);
                await Sync();
                Row(13,46,46,1.287f,3.77f,.31f,2.97f,39);
                Row(17,49,49,1.076f,3.35f,.86f,1.89f,37);
                if(portraits)
                {
                    Isolate(scene.cast[50]);
                    Shot("WhistleProfile",scene.cast[50].transform.position+new Vector3(0,1.475f,.237f),
                        new Vector3(-1.85f,.12f,.64f),32);
                    Isolate(null);
                }
                foreach(int f in new[]{18,54})
                {
                    for(int i=49;i<=50;i++)scene.cast[i].Sample(ActorSkin.Death,f/54f);
                    await Sync();
                    Row(f==18?19:20,49,50,f==18?.84f:.31f,5.27f,f==18?.84f:2.48f,-.92f,40);
                    if(portraits)
                        for(int i=49;i<=50;i++)
                        {
                            var actor=scene.cast[i];
                            Isolate(actor);
                            Shot(actor.name+f,actor.transform.position+new Vector3(0,f==18?.85f:.47f,.62f),
                                 new Vector3(3.55f,.39f,.21f),36);
                        }
                    Isolate(null);
                }
                return folder;
            }
            if(roof)
            {
                async Task Sync()
                {
                    await Awaitable.NextFrameAsync();
                    await Awaitable.NextFrameAsync();
                }
                Row(0,36,40,.76f,7.23f,1.3f,0,49);
                Row(1,41,43,1.99f,8.99f,.75f,.2f,37);
                Row(2,36,36,.833f,2.95f,.27f,-.77f,39);
                Row(3,37,37,.79f,2.85f,.31f,-.87f,39);
                Row(4,38,38,.376f,2.37f,.55f,.5f,33);
                Row(5,39,39,.876f,3.24f,.27f,-.63f,38);
                Row(6,40,40,.81f,2.86f,.29f,.31f,39);
                Row(7,41,41,1.056f,3.69f,.31f,1.28f,37);
                Row(8,42,42,1.119f,3.8f,.34f,1.08f,37);
                Row(9,43,43,2.11f,7.26f,.39f,2.33f,37);
                Shot(Roof[10],new Vector3(0,.7f,0),new Vector3(-1,23,-25),64);
                if(portraits)
                {
                    for(int i=36;i<=43;i++)
                    {
                        var actor=scene.cast[i];
                        Isolate(actor);
                        float scale=i==43?1.85f:i==38?.54f:i<41?.81f:1;
                        Shot(actor.name+"Side",actor.transform.position+Vector3.up*(i==38?.36f:1.04f*scale),
                            new Vector3(3.72f,.28f,i<41?-.49f:.46f)*scale,41);
                    }
                    Isolate(null);
                }
                void Sample(int i,string clip,float t)=>scene.cast[i].Sample(Animator.StringToHash("Base Layer."+clip),t);
                Sample(36,"Attack",.315f);
                Sample(37,"Attack",.56f);
                Sample(38,"Recover",.485f);
                Sample(39,"Attack",.323f);
                Sample(40,"Attack",.545f);
                Sample(41,"Shatter",.465f);
                Sample(42,"Slide",.37f);
                Sample(43,"Attack",.486f);
                await Sync();
                Row(11,36,36,1.18f,3.04f,.28f,2.73f,38);
                Row(12,37,37,1.158f,3.05f,.31f,-2.61f,38);
                Row(13,38,38,.383f,2.18f,.82f,-.58f,36);
                Row(14,39,39,.844f,2.954f,.38f,1.87f,39);
                Row(15,40,40,1.12f,3.21f,.31f,2.46f,39);
                Row(16,41,41,1.056f,3.73f,.29f,1.91f,37);
                Row(17,42,42,1,3.61f,.41f,2.38f,36);
                Row(18,43,43,2.12f,7.51f,.72f,-2.55f,39);
                Sample(43,"Attack",.726f);
                await Sync();
                Row(19,43,43,1.87f,7.13f,.73f,3.28f,38);
                foreach(int f in new[]{18,54})
                {
                    for(int i=41;i<=43;i++)scene.cast[i].Sample(ActorSkin.Death,f/54f);
                    await Sync();
                    Row(f==18?20:21,41,43,f==18?1.58f:.98f,10.26f,2.84f,-1.06f,40);
                    var giant=scene.cast[43];
                    Isolate(giant);
                    Shot(f==18?"23-StovemakerKnees":"24-StovemakerFall",
                        giant.transform.position+new Vector3(0,f==18?1.54f:.91f,1.08f),
                        new Vector3(5.96f,.96f,1.7f),36);
                    if(portraits)
                        for(int i=41;i<=43;i++)
                        {
                            var actor=scene.cast[i];
                            Isolate(actor);
                            float scale=i==43?1.77f:1;
                            Shot(actor.name+f,actor.transform.position+new Vector3(0,f==18?.86f:.48f,.64f)*scale,
                                 new Vector3(3.55f,.39f,.21f)*scale,36);
                        }
                    Isolate(null);
                }
                return folder;
            }
            if(mist)
            {
                async Task Sync()
                {
                    await Awaitable.NextFrameAsync();
                    await Awaitable.NextFrameAsync();
                }
                scene.cast[18].plates.enabled=true;
                scene.cast[27].plates.enabled=true;
                Row(0,28,32,.74f,7.26f,1.28f,0,49);
                Row(1,33,35,1.12f,6.32f,.59f,0,40);
                Row(2,28,28,.76f,2.77f,.31f,-.79f,39);
                Row(3,29,29,.766f,2.91f,.34f,.4f,39);
                Row(4,30,30,.85f,3.19f,.25f,-.62f,39);
                Row(5,31,31,.691f,2.69f,.37f,.95f,38);
                Row(6,32,32,.297f,2.22f,.794f,.21f,34);
                Row(7,33,33,1.126f,3.8f,.28f,-1.31f,37);
                Row(8,34,34,1.119f,3.84f,.22f,1.4f,37);
                Row(9,35,35,1.108f,3.83f,.21f,1.66f,37);
                Shot(Mist[10],new Vector3(6.75f,.6f,0),new Vector3(-1.86f,18.42f,-20.4f),60);
                if(portraits)
                    for(int i=28;i<=35;i++)
                    {
                        var actor=scene.cast[i];
                        Isolate(actor);
                        bool p=i<33;
                        Shot(actor.name+"Side",actor.transform.position+Vector3.up*(i==32?.31f:p?.796f:1.174f),
                            new Vector3(p?2.64f:3.58f,.26f,p?-.34f:.32f),43);
                    }
                Isolate(null);
                for(int i=28;i<33;i++)scene.cast[i].Sample(ActorSkin.Attack,i==28?.394f:.496f);
                scene.cast[33].Sample(Animator.StringToHash("Base Layer.Vent"),.52f);
                scene.cast[34].Sample(Animator.StringToHash("Base Layer.Prepare"),.816f);
                scene.cast[35].Sample(Animator.StringToHash("Base Layer.Heal"),.418f);
                await Sync();
                Row(11,28,29,.802f,4.14f,.54f,-.32f,39);
                Row(12,30,32,.807f,5.48f,.88f,.28f,42);
                Row(13,33,33,1.158f,-1.81f,.66f,-3.88f,40);
                Row(14,34,34,1.09f,3.19f,.48f,2.75f,39);
                Row(16,35,35,1.095f,2.79f,.58f,-3.03f,39);
                scene.cast[34].Sample(ActorSkin.Dash,.246f);
                scene.cast[31].Sample(ActorSkin.Attack,.409f);
                await Sync();
                Row(15,34,34,1.07f,1.071f,.38f,3.9f,38);
                Row(19,31,31,.75f,1.784f,.337f,2.36f,39);
                foreach(int f in new[]{18,54})
                {
                    for(int i=33;i<=35;i++)scene.cast[i].Sample(ActorSkin.Death,f/54f);
                    await Sync();
                    Row(f==18?17:18,33,35,f==18?.77f:.51f,6.67f,1.63f,.68f,39);
                    if(portraits)
                        for(int i=33;i<=35;i++)
                        {
                            var actor=scene.cast[i];
                            Isolate(actor);
                            Shot(actor.name+f,actor.transform.position+new Vector3(0,f==18?.83f:.45f,.61f),
                                new Vector3(3.55f,.39f,.21f),36);
                        }
                    Isolate(null);
                }
                return folder;
            }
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
            if(stars)scene.Stars();else if(roof)scene.Roof();else if(mist)scene.Mist();else if(pool)scene.Pool();else if(night)scene.Night();else scene.Home();
            scene.Select(0);
            scene.Paused=false;
        }
        return folder;
    }
}
