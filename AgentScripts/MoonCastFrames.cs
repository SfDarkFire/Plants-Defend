using System;
using System.IO;
using System.Threading.Tasks;
using Daybreak;
using UnityEngine;
using Object=UnityEngine.Object;

// Run from the Pipeline in the playing review scene. No changes to the Game view size.
public static class MoonCastFrames
{
    static readonly string[] Names={"01-Group","02-Sides","03-Fuse","04-Burst","05-Charge","06-Cast","07-Shelter","08-Nectar","09-Slope","10-Whistle","11-Bite","12-Fall","13-Wilt","14-Landing"};
    static readonly float[] Seconds={.82f,4.76f,6.31f,7.53f,9.76f,12.05f,14.61f,17.62f,
        21.39f,23.12f,24.77f,26.88f,29.03f,18.42f};

    public static Task<string> Probe()=>Capture("Temp/MoonCast",960,540,0,Names.Length);
    public static Task<string> Stills()=>Capture("Docs/Screenshots/Stage-6/MoonCast",1920,1080,0,Names.Length);
    public static Task<string> Strip(float start,float step,int count)=>
        Capture("Temp/MoonCheck",800,450,0,count,true,start,step);

    static async Task<string> Capture(string folder,int width,int height,int first,int count,
        bool strip=false,float startTime=0,float step=0)
    {
        var scene=Object.FindAnyObjectByType<MoonRoofCastReview>();
        if(!Application.isPlaying || !scene)throw new InvalidOperationException("Run MoonRoofCastReview");
        var cam=scene.eye;
        float start=scene.Seconds;
        bool paused=scene.Paused;
        var target=cam.targetTexture;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            Directory.CreateDirectory(folder);
            cam.targetTexture=rt;
            for(int i=first;i<first+count;i++)
            {
                float t=strip?startTime+i*step:Seconds[i];
                scene.Hold(t);
                // The GPU skins each renderer once per player frame.
                await Awaitable.NextFrameAsync();
                await Awaitable.NextFrameAsync();
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                string path=Path.Combine(folder,(strip?i.ToString("D3"):Names[i])+".png");
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
        }
        finally
        {
            cam.targetTexture=target;
            RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);
            Object.Destroy(image);
            scene.Hold(start);
            if(!paused)scene.Resume();
        }
        return count+" frames in "+folder+" at "+start;
    }
}
