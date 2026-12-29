using System;
using System.IO;
using System.Threading.Tasks;
using Daybreak;
using UnityEngine;
using Object=UnityEngine.Object;

// Run from the Pipeline in the playing review scene. No changes to the Game view size.
public static class MoonRoofFrames
{
    static readonly string[] Names={"01-Pair","02-Profile","03-Walk","04-Draw","05-Flight",
        "06-Press","07-Armour","08-Bite","09-Fall"};
    static float[] Seconds=>MoonRoofPairReview.Poses;

    public static Task<string> Stills()=>Capture("Docs/Screenshots/Stage-6",1920,1080,0,Seconds.Length);
    public static Task<string> Sequence(int first,int count)=>Capture("Temp/MoonRoofFrames",832,468,first,count);

    static async Task<string> Capture(string folder,int width,int height,int first,int count)
    {
        var scene=Object.FindAnyObjectByType<MoonRoofPairReview>();
        if(!Application.isPlaying || !scene)throw new InvalidOperationException("Start MoonRoofPairReview");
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
                bool still=width==1920;
                float t=still?Seconds[i]:i/15f;
                scene.Hold(t);
                // The GPU skins each renderer once per player frame.
                await Awaitable.NextFrameAsync();
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                string path=Path.Combine(folder,(still?Names[i]:i.ToString("D3"))+".png");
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
