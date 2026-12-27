#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Daybreak.MistCastReview;

namespace Daybreak.Tests
{
    public sealed class MistCastPlay
    {
        MistCastReview stage;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/MistCastReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            stage=Object.FindAnyObjectByType<MistCastReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close()=>Object.Destroy(baked);

        [UnityTest]
        public IEnumerator GroundContactScaleAndAllClipsDeform()
        {
            stage.Hold(0);
            float[] heights={1.45f,1.74f,1.38f,.50f,2.2f,2.15f};
            int count=0;
            for(int index=0;index<stage.Cast.Length;index++)
            {
                var actor=stage.Cast[index];
                var r=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                {
                    int state=Animator.StringToHash("Base Layer."+clip.name);
                    Assert.True(actor.animator.HasState(0,state),clip.name);
                    actor.Sample(state,0);
                    r.BakeMesh(baked);
                    var rest=baked.vertices;
                    if(clip.name=="Idle")
                    {
                        var y=rest.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                        Assert.That(y.Min(),Is.EqualTo(0).Within(.01f),actor.name);
                        Assert.That(y.Max(),Is.EqualTo(heights[index]).Within(.09f),actor.name);
                    }
                    if(clip.name=="Walk")
                    {
                        for(int f=0;f<=56;f++)
                        {
                            actor.Sample(state,f/56f);
                            r.BakeMesh(baked);
                            float sole=baked.vertices.Min(v=>r.transform.TransformPoint(v).y);
                            Assert.That(sole,Is.InRange(-.005f,.009f),actor.name+" frame "+f);
                        }
                    }
                    actor.Sample(state,.42f);
                    r.BakeMesh(baked);
                    var pose=baked.vertices;
                    Assert.True(pose.Where((v,i)=>(v-rest[i]).sqrMagnitude>.000025f).Any(),actor.name+" "+clip.name);
                    if(clip.isLooping)
                    {
                        actor.Sample(state,.9999f);
                        r.BakeMesh(baked);
                        Assert.Less(baked.vertices.Select((v,i)=>Vector3.Distance(v,rest[i])).Max(),.01f,actor.name+" "+clip.name);
                    }
                    count++;
                }
            }
            Assert.AreEqual(28,count);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SoilStaysLevelAndTheNutLeavesItsCup()
        {
            float start=stage.Seconds;
            yield return new WaitForSeconds(.16f);
            Assert.Greater(stage.Seconds,start);
            for(int f=0;f<=21;f++)
            {
                stage.Hold(8+f/30f);
                Assert.Less(Vector3.Distance(stage.Socket.position,stage.windflower.transform.position),.001f);
                Assert.That(stage.Socket.position.y,Is.EqualTo(Soil).Within(.003f));
            }
            stage.Hold(8.30f);
            var release=stage.Nut.position;
            stage.Hold(8.48f);
            yield return null;
            Assert.Greater(stage.Nut.position.z,release.z+.5f);
            Assert.Greater(stage.Nut.position.y,release.y+.39f);
            stage.Hold(8.64f);
            Assert.Less(stage.Nut.position.y,release.y);
            stage.Hold(0);
            Assert.That(stage.Nut.position.y,Is.InRange(1.09f,1.32f));
        }

        [UnityTest]
        public IEnumerator CrankTurnsAndGloveKeepsItsGrip()
        {
            var bones=stage.organist.GetComponentInChildren<SkinnedMeshRenderer>().bones;
            var box=bones.Single(b=>b.name=="Case");
            var crank=bones.Single(b=>b.name=="Crank");
            var palm=bones.Single(b=>b.name=="Wrist_L");
            stage.Hold(12);
            var orientation=Quaternion.Inverse(box.rotation)*palm.rotation;
            for(int i=0;i<=36;i++)
            {
                stage.Hold(12+i/30f);
                var offset=Quaternion.Inverse(box.rotation)*(palm.position-crank.position);
                float a=i*Mathf.PI/18;
                var expected=new Vector3(-.116f,.128f*Mathf.Cos(a),.128f*Mathf.Sin(a));
                Assert.Less(Vector3.Distance(offset,expected),.003f,"Frame "+i);
                Assert.Less(Quaternion.Angle(orientation,Quaternion.Inverse(box.rotation)*palm.rotation),.1f);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator BothPropsClearAllNineStepsAndTheLanding()
        {
            CheckSteps(stage.organist,Lawn,"Case");
            CheckSteps(stage.bobber,Canal,"Float");
            yield return null;
        }

        void CheckSteps(ActorSkin skin,float lane,string bone)
        {
            // Moving a single bone identifies the vertices it influences, without requiring
            // Read/Write mesh data in a player. The next sample restores the bind offset.
            stage.Hold(0);
            var r=skin.GetComponentInChildren<SkinnedMeshRenderer>();
            var part=r.bones.Single(b=>b.name==bone);
            r.BakeMesh(baked);
            var rest=baked.vertices;
            Vector3 position=part.position;
            part.position+=Vector3.up;
            r.BakeMesh(baked);
            part.position=position;
            var shifted=baked.vertices;
            var gear=Enumerable.Range(0,rest.Length).Where(i=>(shifted[i]-rest[i]).sqrMagnitude>.00001f).ToArray();
            Assert.Greater(gear.Length,300);
            float minimum=float.PositiveInfinity;
            for(int frame=0;frame<=Mathf.CeilToInt(FenceRoute.Ground*30);frame++)
            {
                float t=frame/30f;
                stage.Hold(Ladder+t);
                Assert.Less(Vector3.Distance(skin.transform.position,FenceRoute.Position(lane,t)),.001f);
                r.BakeMesh(baked);
                var vertices=baked.vertices;
                foreach(int i in gear)
                {
                    var p=r.transform.TransformPoint(vertices[i]);
                    float d=Mathf.Abs(p.z-FenceRoute.FenceZ);
                    // PoolDeck.py uses 0.188 m treads on 0.24 m centres on each side.
                    int step=Mathf.RoundToInt((3-d)/.24f);
                    float h=d<=.6f?FenceRoute.Height:0;
                    if(step>=1 && step<=9 && Mathf.Abs(d-(3-step*.24f))<.094f)h=.27f*step;
                    minimum=Mathf.Min(minimum,p.y-h);
                }
            }
            Assert.Greater(minimum,.035f,bone);
        }

        [UnityTest]
        public IEnumerator FloatSinksBeaconFlashesThenSwimmerDashesAndBites()
        {
            var a=stage.bobber;
            var ring=a.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name=="Float");
            stage.Hold(Pool+1.5f);
            float y=ring.position.y;
            stage.Hold(Pool+2.25f);
            Assert.Less(ring.position.y,y-.08f);
            Assert.True(stage.Beacon.enabled);
            Assert.Greater(stage.Beacon.intensity,1);
            Assert.Less(Vector3.Distance(stage.Signal.position,stage.Beacon.transform.position),.22f);
            float z=a.transform.position.z;
            stage.Hold(Pool+2.9f);
            Assert.False(stage.Beacon.enabled);
            Assert.IsTrue(a.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Dash"));
            Assert.Less(a.transform.position.z,z-1);
            Assert.That(a.transform.position.x,Is.EqualTo(Canal).Within(.001f));
            stage.Hold(Pool+3.45f);
            Assert.IsTrue(a.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Attack"));
            stage.Hold(Duration);
            Assert.IsFalse(stage.Beacon.enabled);
            Assert.That(stage.Seconds,Is.EqualTo(0));
            yield return null;
        }
    }
}
#endif
