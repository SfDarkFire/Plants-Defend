using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using Daybreak;

// Play Mode only. Use an in-memory profile, so even the final victory cannot save to PlayerPrefs.
public static class MoonBattleFrames
{
    public static async Task<string> Record()
    {
        var g=UnityEngine.Object.FindAnyObjectByType<YardGame>();
        if(!Application.isPlaying || !g || g.State!=ScreenState.Title)throw new Exception("Open campaign title");
        var old=g.Progress;
        var cam=g.eye;
        var canvas=g.hud.title.GetComponentInParent<Canvas>().rootCanvas;
        var mode=canvas.renderMode;
        var original=canvas.worldCamera;
        var dist=canvas.planeDistance;
        var prior=cam.targetTexture;
        var active=RenderTexture.active;
        var clock=Time.timeScale;
        var rng=UnityEngine.Random.state;
        var rt=RenderTexture.GetTemporary(1600,900,24,RenderTextureFormat.ARGB32);
        var tex=new Texture2D(1600,900,TextureFormat.RGB24,false);
        const string folder="Docs/Screenshots/Stage-6/Campaign";
        Directory.CreateDirectory(folder);
        try
        {
            Time.timeScale=0;
            cam.targetTexture=rt;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=cam;
            canvas.planeDistance=cam.nearClipPlane+.05f;
            async Task Frame(string id,float z=-1,float pitch=0,float fov=62)
            {
                float speed=Time.timeScale;
                Time.timeScale=0;
                await Awaitable.NextFrameAsync();
                await Awaitable.NextFrameAsync();
                if(z>=0)
                {
                    cam.transform.SetPositionAndRotation(new Vector3(0,g.level.Surface(z)+1.82f,z),Quaternion.Euler(pitch,0,0));
                    cam.fieldOfView=fov;
                }
                if(id=="08-Impact")
                {
                    var r=g.Round;
                    var goal=r.level.Position(r.CargoLane,r.CargoRow+1)+new Vector3(1.4f,1,0);
                    var from=new Vector3(0,1.82f,goal.z<12?14.8f:6.5f);
                    from.y+=g.level.Surface(from.z);
                    cam.transform.SetPositionAndRotation(from,Quaternion.LookRotation(goal-from));
                    cam.fieldOfView=66;
                }
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,1600,900),0,0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(folder,id+".png"),tex.EncodeToPNG());
                Time.timeScale=speed;
            }
            var progress=new GardenProgress(g.campaign);
            for(int i=0;i<59;i++)progress.Complete(i);
            g.OpenProfile(progress);
            g.Menu();
            await Frame("01-Chapter");
            g.PickLevel(59);
            await Frame("02-Deck");
            g.PickLevel(58);
            g.Begin();
            var b=g.Round;
            void Run(int steps)
            {
                for(int i=0;i<steps;i++)b.Step(1f/60,Vector3.one*99);
            }
            Run(60);
            await Frame("03-Pots",.16f,9,83);
            for(int i=0;i<5;i++)b.Sow(g.Roster[27],i,1);
            Run(60*33);
            await Frame("04-Roof",.45f,-8,67);
            g.Menu();
            UnityEngine.Random.InitState(819);
            g.PickLevel(59);
            g.Begin();
            b=g.Round;
            int stage=0;
            var at=new Vector3(0,0,.24f);
            Time.timeScale=8;
            float next=0;
            while(b.TimeInWave<230 && b.Outcome==Result.Playing)
            {
                if(b.TimeInWave>=next)
                {
                    Build(b,g.Roster);
                    next+=.5f;
                }
                if(b.drops.Count>0)
                {
                    var s=b.drops[0];
                    at=Vector3.MoveTowards(at,new Vector3(b.level.X(s.lane),0,s.z),6.2f*Time.deltaTime);
                }
                g.eye.transform.position=at+Vector3.up*(b.level.Surface(at.z)+1.82f);
                if(stage==0 && b.TimeInWave>7){await Frame("05-Flywheel",12.6f,-6,39);stage++;}
                if(stage==1 && b.Motion.StartsWith("Deploy") && b.MotionTime>3.1f)
                    {await Frame("06-Lift",15,-7,42);stage++;}
                if(stage==2 && b.Warning is >0 and <1.0f)
                    {await Frame("07-Car",13,-9,59);stage++;}
                if(stage==3 && b.Motion=="Hurl" && b.Warning<-.06f)
                    {await Frame("08-Impact",.16f,1,79);stage++;}
                if(stage==4 && b.DamageStage==3 && b.Motion!="Shutdown")
                    {await Frame("09-Core",15,-6,43);stage++;}
                await Awaitable.NextFrameAsync();
            }
            await Awaitable.WaitForSecondsAsync(2);
            await Frame("10-Dawn");
            return $"{stage} milestones, {b.Outcome} {b.Kills}/{b.Total} {b.TimeInWave} s";
        }
        finally
        {
            cam.targetTexture=prior;
            canvas.renderMode=mode;
            canvas.worldCamera=original;
            canvas.planeDistance=dist;
            RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.Destroy(tex);
            g.OpenProfile(old);
            g.Menu();
            UnityEngine.Random.state=rng;
            Time.timeScale=clock;
        }
    }

    static void Build(Battle b,PlantType[] types)
    {
        bool Need(int x,int y,int i)
        {
            if(b.grid[x,y]!=null && !b.grid[x,y].type.Support)return false;
            if(y<5 && b.grid[x,y]==null)b.Sow(types[21],x,y);
            b.Sow(types[i],x,y);
            return true;
        }
        if(b.Warning is >.7f and <=3)
        {
            for(int x=b.CargoLane;x<=b.CargoLane+1;x++)
                if(Need(x,b.CargoRow+1,30))return;
            return;
        }
        foreach(int x in b.LaneOrder)if(Need(x,0,7))return;
        foreach(int x in b.LaneOrder)if(Need(x,6,27))return;
        foreach(int x in b.LaneOrder)if(Need(x,2,27))return;
        foreach(int x in b.LaneOrder)if(Need(x,5,29))return;
    }
}
