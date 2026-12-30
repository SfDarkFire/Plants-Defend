#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class DaylightPlay
    {
        DaylightReview review;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/DaylightReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<DaylightReview>();
        }

        [UnityTest]
        public IEnumerator InspectBothRowsWhilePosesAreFrozen()
        {
            float t=review.Clock;
            yield return null;
            yield return null;
            Assert.Greater(review.Clock,t);
            review.Paused=true;
            review.Select(2);
            review.Home();
            var camera=review.lens;
            var p=camera.transform.position;
            review.Walk(Vector2.up,1);
            Assert.AreEqual(p+Vector3.forward,camera.transform.position);
            Assert.AreEqual(20,review.cast.Length);
            for(int i=0;i<review.cast.Length;i++)
            {
                review.Inspect(i);
                var actor=review.cast[i];
                Assert.Greater(Vector3.Dot(actor.transform.forward,-camera.transform.forward),.96f);
                var center=camera.WorldToViewportPoint(actor.transform.position+Vector3.up);
                Assert.That(center.x,Is.InRange(.47f,.53f));
                Assert.Greater(center.z,0);
                Assert.AreEqual(DaylightReview.IsPlant(i)?ActorSkin.Idle:ActorSkin.Walk,
                    actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            }
            yield return null;
            Assert.AreEqual(0,review.Clock);
            review.Home();
            review.Select(0);
            review.Paused=false;
        }

        [UnityTest]
        public IEnumerator GalleryRetainsDayPositionsAndShowsTheDash()
        {
            review.Paused=true;
            review.Night();
            Assert.AreEqual(DaylightReview.NightCenter,review.lens.transform.position.x);
            for(int i=0;i<review.cast.Length;i++)
            {
                bool flower=DaylightReview.IsPlant(i);
                float mid=i<12?(flower?3:9):(flower?14:18);
                float shift=i<12?0:DaylightReview.NightCenter;
                Assert.AreEqual(new Vector3(shift+(i-mid)*2.25f,0,flower?4:-4),review.cast[i].transform.position);
            }
            var sleeper=review.cast.Single(c=>c.name=="SleepwalkerActor");
            review.Select(5);
            yield return null;
            Assert.IsFalse(sleeper.plates.enabled);
            Assert.AreEqual(ActorSkin.Dash,sleeper.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            review.Select(1);
            Assert.IsTrue(sleeper.plates.enabled);
            Assert.IsTrue(review.lamplighter.GetComponentInChildren<Light>().enabled);
            review.lamplighter.Lamp(false);
            Assert.IsFalse(review.lamplighter.GetComponentInChildren<Light>().enabled);
        }

        [UnityTest]
        public IEnumerator AllClipsDeformAndFeetStayOnFloor()
        {
            review.Paused=true;
            var mesh=new Mesh();
            try
            {
                foreach(var actor in review.cast)
                {
                    var all=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
                    var body=all.Single(r=>r!=actor.plates && r.name!="Glass" && r.name!="Dew");
                    foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                    {
                        string info=actor.name+" "+clip.name;
                        int state=Animator.StringToHash("Base Layer."+clip.name);
                        actor.Sample(state,0);
                        body.BakeMesh(mesh);
                        var first=mesh.vertices;
                        actor.Sample(state,.42f);
                        body.BakeMesh(mesh);
                        Assert.Greater(mesh.vertices.Select((v,i)=>(v-first[i]).magnitude).Max(),.009f,info);
                        bool enemy=actor.animator.HasState(0,ActorSkin.Walk);
                        int frames=Mathf.RoundToInt(clip.length*clip.frameRate);
                        for(int f=0;f<=frames;f++)
                        {
                            actor.Sample(state,(float)f/frames);
                            float min=float.MaxValue,max=float.MinValue;
                            foreach(var part in all)
                            {
                                part.BakeMesh(mesh);
                                var matrix=part.transform.localToWorldMatrix;
                                foreach(var v in mesh.vertices)
                                {
                                    float y=matrix.MultiplyPoint3x4(v).y;
                                    min=Mathf.Min(min,y);
                                    max=Mathf.Max(max,y);
                                }
                            }
                            Assert.That(min,Is.InRange(-.006f,.006f),info+" frame "+f);
                            if(clip.name=="Idle")Assert.That(max,Is.InRange(enemy?2f:actor.name=="FloatbudActor"?.65f:.89f,enemy?2.8f:2.08f),info);
                        }
                    }
                    yield return null;
                }
            }
            finally { Object.Destroy(mesh); }
        }
    }
}
#endif
