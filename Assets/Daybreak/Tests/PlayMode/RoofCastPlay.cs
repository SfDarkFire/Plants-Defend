#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class RoofCastPlay
    {
        RoofCastReview view;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/RoofCastReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            view=Object.FindAnyObjectByType<RoofCastReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close() => Object.Destroy(baked);

        static Transform Joint(ActorSkin skin,string name) =>
            skin.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name==name);

        [UnityTest]
        public IEnumerator AllClipsAreLiveAndLoopsReturnToTheirInitialPoses()
        {
            int count=0;
            float[] heights={1.63f,1.82f,1.61f,.75f,2.22f,3.85f};
            int i=0;
            foreach(var actor in view.launchers.Concat(new[]{view.guard,view.sweep,view.boss}))
            {
                view.Hold(i<4?.9f:6);
                var r=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                {
                    var state=Animator.StringToHash("Base Layer."+clip.name);
                    Assert.True(actor.animator.HasState(0,state));
                    actor.Sample(state,0);
                    r.BakeMesh(baked);
                    var rest=baked.vertices;
                    string id=actor.name+" "+clip.name;
                    if(clip.name=="Idle")
                    {
                        var world=rest.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                        Assert.AreEqual(0,world.Min(),.016f,id);
                        Assert.AreEqual(heights[i],world.Max(),.04f,id);
                    }
                    float Delta()=>baked.vertices.Zip(rest,(a,b)=>(a-b).magnitude).Max();
                    actor.Sample(state,.42f);
                    r.BakeMesh(baked);
                    Assert.Greater(Delta(),.01f,id);
                    if(clip.isLooping)
                    {
                        actor.Sample(state,.9999f);
                        r.BakeMesh(baked);
                        Assert.Less(Delta(),.005f,id);
                    }
                    count++;
                }
                i++;
            }
            Assert.AreEqual(22,count);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CastTravelsThroughCrestAndReturnsToLoadedPoses()
        {
            Assert.IsFalse(view.Paused);
            float start=view.Seconds;
            yield return null;
            yield return null;
            Assert.Greater(view.Seconds,start);
            for(int i=0;i<3;i++)
            {
                float release=RoofCastReview.Volley+.6f+i*.125f;
                view.Hold(release-.08f);
                var socket=Joint(view.launchers[i],"Shot");
                Assert.False(view.shots[i].gameObject.activeSelf);
                Assert.Greater(socket.localScale.x,.95f);
                view.Hold(release+.001f);
                Assert.True(view.shots[i].gameObject.activeSelf);
                Assert.Less(socket.localScale.x,.01f);
                Assert.Less(Vector3.Distance(socket.position,view.shots[i].position),.025f);
                view.Hold(release+.6f);
                Assert.Greater(view.shots[i].position.y,2);
                view.Hold(release+1.31f);
                Assert.False(view.shots[i].gameObject.activeSelf);
                Assert.Greater(socket.localScale.x,.95f);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator BrassRunnersStayOnSlopeAndGuardRegrowsInPlace()
        {
            view.Hold(14.2f);
            var r=view.sweep.GetComponentInChildren<SkinnedMeshRenderer>();
            var weights=r.sharedMesh.boneWeights;
            var ids=new[]{"Shoe_L","Shoe_R"}.Select(name=>System.Array.FindIndex(r.bones,b=>b.name==name)).ToArray();
            Assert.True(ids.All(i=>i>=0));
            float z=0;
            for(int j=0;j<=30;j++)
            {
                view.Hold(14.3f+j/30f);
                Assert.Less(view.sweep.transform.position.z,z);
                z=view.sweep.transform.position.z;
                r.BakeMesh(baked);
                var points=baked.vertices;
                foreach(int id in ids)
                {
                    float min=float.PositiveInfinity;
                    for(int i=0;i<points.Length;i++)
                    {
                        if(weights[i].boneIndex0!=id)continue;
                        var p=r.transform.TransformPoint(points[i]);
                        min=Mathf.Min(min,p.y-RoofPairReview.Surface(p.z));
                    }
                    Assert.AreEqual(0,min,.012f,"Slide "+j+" / "+id);
                }
            }
            view.Hold(16.6f);
            var leaf=Joint(view.guard,"Guard5");
            var root=view.guard.transform.position;
            var rotation=leaf.localRotation;
            view.Hold(17.4f);
            Assert.Greater(Quaternion.Angle(rotation,leaf.localRotation),19);
            Assert.False(view.pots.Any(p=>p.gameObject.activeSelf));
            view.Hold(18.3f);
            Assert.Less(Quaternion.Angle(rotation,leaf.localRotation),.1f);
            Assert.AreEqual(root,view.guard.transform.position);
            yield return null;
        }

        [UnityTest]
        public IEnumerator HammerOpensFireboxBeforeContactAndResets()
        {
            view.Hold(22);
            var door=Joint(view.boss,"Grille");
            var closed=door.localRotation;
            var renderer=view.boss.GetComponentInChildren<SkinnedMeshRenderer>();
            int hinge=System.Array.IndexOf(renderer.bones,door);
            var weights=renderer.sharedMesh.boneWeights;
            // A reversed hinge still reaches the right angle, but the bars disappear into the torso.
            var torso=Joint(view.boss,"Back");
            var forward=torso.InverseTransformDirection(view.boss.transform.forward);
            float DoorTravel()
            {
                renderer.BakeMesh(baked);
                var points=baked.vertices;
                var normal=torso.TransformDirection(forward);
                float reach=0;
                for(int i=0;i<points.Length;i++)
                {
                    if(weights[i].boneIndex0!=hinge)continue;
                    var offset=renderer.transform.TransformPoint(points[i])-door.position;
                    reach=Mathf.Max(reach,Vector3.Dot(normal,offset));
                }
                return reach;
            }
            Assert.Less(DoorTravel(),.2f);
            var wrist=Joint(view.boss,"Wrist_R");
            var fire=Joint(view.boss,"Embers");
            view.Hold(23.28f);
            Assert.Greater(Quaternion.Angle(closed,door.localRotation),105);
            Assert.Greater(DoorTravel(),.9f);
            Assert.Greater(fire.localScale.x,1.1f);
            Assert.Greater(wrist.position.y,3);
            view.Hold(23.88f);
            Assert.Less(Quaternion.Angle(closed,door.localRotation),1);
            Assert.Less(DoorTravel(),.24f);
            Assert.Less(wrist.position.y,1.38f);
            Assert.Less(Mathf.Abs(wrist.position.x),.66f);
            view.Hold(27.79f);
            view.Hold(RoofCastReview.Period+6);
            Assert.AreEqual(6,view.Seconds,.0001f);
            Assert.Less(Quaternion.Angle(closed,door.localRotation),1);
            Assert.AreEqual(1,fire.localScale.x,.001f);
            yield return null;
        }
    }
}
#endif
