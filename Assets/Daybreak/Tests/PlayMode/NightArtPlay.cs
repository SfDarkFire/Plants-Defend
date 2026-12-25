#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class NightArtPlay
    {
        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/NightPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        [UnityTest]
        public IEnumerator NightActorsAnimateOnTheGround()
        {
            var review=Object.FindAnyObjectByType<NightPairReview>();
            float start=review.Seconds;
            yield return new WaitForSeconds(.14f);
            Assert.Greater(review.Seconds,start);
            review.Hold(0);
            var mesh=new Mesh();
            try
            {
                foreach(var actor in new[]{review.keeper,review.shooter})
                {
                    var r=actor.GetComponentsInChildren<SkinnedMeshRenderer>().Single(p=>p!=review.glass);
                    var a=actor.animator;
                    foreach(var c in a.runtimeAnimatorController.animationClips)
                    {
                        a.Play("Base Layer."+c.name,0,0);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var before=mesh.vertices;
                        if(c.name=="Idle")
                        {
                            var h=before.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                            Assert.That(h.Min(),Is.InRange(-.03f,.03f),actor.name);
                            Assert.That(h.Max(),actor==review.keeper ? Is.InRange(2.1f,2.5f) :
                                Is.InRange(1.15f,1.6f),actor.name);
                            if(actor==review.keeper)
                            {
                                var weights=r.sharedMesh.boneWeights;
                                var bones=r.bones;
                                for(int i=0;i<h.Length;i++)
                                    if(h[i]>1.7f)
                                        Assert.AreEqual("Head",bones[weights[i].boneIndex0].name,"Loose head ornament "+i);
                            }
                        }
                        a.Play("Base Layer."+c.name,0,c.name=="Death"?.75f:.31f);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var after=mesh.vertices;
                        Assert.Greater(before.Select((v,i)=>(v-after[i]).sqrMagnitude).Max(),.00003f,actor.name+" "+c.name);
                        Assert.AreEqual(Vector3.zero,a.transform.localPosition);
                    }
                }
            }
            finally { Object.Destroy(mesh); }
        }

        static T Load<T>(string path) where T : Object =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<T>("Assets/"+path);

        [UnityTest]
        public IEnumerator NightCastClipsStayGrounded()
        {
            var mesh=new Mesh();
            try
            {
                foreach(string id in new[]{"Mooncap","Inkcap","Shieldcap","Floatbud","Sleepwalker","Bellringer"})
                {
                    var prefab=Load<GameObject>("Art/"+id+"Actor.prefab");
                    var skin=Object.Instantiate(prefab,new Vector3(0,0,15),Quaternion.identity).GetComponent<ActorSkin>();
                    var animator=skin.animator;
                    animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    var body=skin.GetComponentsInChildren<SkinnedMeshRenderer>()
                        .Single(r=>r!=skin.plates && r!=skin.lantern);
                    yield return null;
                    animator.speed=0;
                    foreach(var clip in animator.runtimeAnimatorController.animationClips)
                    {
                        string label=id+" "+clip.name;
                        Vector3[] start=null;
                        float displacement=0;
                        foreach(var time in new[]{0f,.23f,.48f,.78f,.98f})
                        {
                            animator.Play("Base Layer."+clip.name,0,time);
                            animator.Update(0);
                            body.BakeMesh(mesh);
                            var vertices=mesh.vertices;
                            start??=vertices;
                            float min=float.PositiveInfinity,max=float.NegativeInfinity;
                            for(int i=0;i<vertices.Length;i++)
                            {
                                float y=body.transform.TransformPoint(vertices[i]).y;
                                min=Mathf.Min(y,min);
                                max=Mathf.Max(y,max);
                                displacement=Mathf.Max(displacement,(vertices[i]-start[i]).sqrMagnitude);
                            }
                            Assert.That(min,Is.InRange(-.03f,.03f),label+" at "+time);
                            if(clip.name=="Idle")
                            {
                                var range=id=="Floatbud" ? Is.InRange(.53f,.82f) :
                                    skin.animator.HasState(0,ActorSkin.Walk) ? Is.InRange(2.1f,2.55f) : Is.InRange(1.16f,1.76f);
                                Assert.That(max,range,label);
                            }
                            Assert.AreEqual(Vector3.zero,animator.transform.localPosition,label);
                        }
                        Assert.Greater(displacement,.000025f,label);
                    }
                    Object.Destroy(skin.gameObject);
                    yield return null;
                }
            }
            finally { Object.Destroy(mesh); }
        }

        [UnityTest]
        public IEnumerator WakingAndReusingSleepwalker()
        {
            var prefab=Load<GameObject>("Art/SleepwalkerActor.prefab");
            var skin=Object.Instantiate(prefab,new Vector3(0,0,15),Quaternion.identity).GetComponent<ActorSkin>();
            skin.Play(ActorSkin.Walk);
            yield return null;
            Assert.True(skin.plates.enabled);
            skin.plates.enabled=false;
            int dash=Animator.StringToHash("Base Layer.Dash");
            skin.Play(dash);
            yield return null;
            yield return null;
            var state=skin.animator.GetCurrentAnimatorStateInfo(0);
            Assert.AreEqual(dash,state.fullPathHash);
            Assert.False(skin.plates.enabled);
            yield return new WaitForSeconds(.1f);
            Assert.Greater(skin.animator.GetCurrentAnimatorStateInfo(0).normalizedTime,state.normalizedTime);
            skin.gameObject.SetActive(false);
            skin.gameObject.SetActive(true);
            skin.Play(ActorSkin.Walk);
            yield return null;
            yield return null;
            Assert.True(skin.plates.enabled);
            Assert.AreEqual(ActorSkin.Walk,skin.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            Object.Destroy(skin.gameObject);
        }

        [UnityTest]
        public IEnumerator MooncapChargesAndGrowsOnTheBoard()
        {
            var plant=Load<PlantType>("Daybreak/Data/Night/Mooncap.asset");
            var level=Object.Instantiate(Load<YardLevel>("Daybreak/Data/Campaign/Day01.asset"));
            var root=new GameObject("Mooncap planting test");
            try
            {
                level.skyPeriod=0;
                var battle=new Battle(level);
                var view=new YardView(level,root.transform);
                Assert.True(battle.Sow(plant,2,2));
                var p=battle.grid[2,2];
                p.age=1;
                p.timer=.24f;
                view.Draw(battle);
                yield return null;
                var model=root.GetComponentInChildren<ActorSkin>();
                Assert.That(model.transform.localScale.x,Is.EqualTo(.6f).Within(.001f));
                Assert.Greater(model.transform.forward.z,.99f);
                var block=new MaterialPropertyBlock();
                model.lantern.GetPropertyBlock(block);
                Assert.Greater(block.GetFloat("_Harvest"),.8f);
                p.age=49.95f;
                battle.Step(.1f,Vector3.one*100);
                view.Draw(battle);
                yield return null;
                Assert.AreEqual(Vector3.one,model.transform.localScale);
                battle.Step(.17f,Vector3.one*100);
                view.Draw(battle);
                yield return null;
                Assert.AreEqual(30,battle.drops.Single().value);
                model.lantern.GetPropertyBlock(block);
                Assert.Zero(block.GetFloat("_Harvest"));
                view.Reset();
                Assert.False(model.gameObject.activeSelf);
            }
            finally
            {
                Object.Destroy(root);
                Object.Destroy(level);
            }
        }

        [UnityTest]
        public IEnumerator ThreeSporesExtinguishLampOnFirstImpact()
        {
            var review=Object.FindAnyObjectByType<NightPairReview>();
            review.Hold(9.49f);
            yield return null;
            Assert.AreEqual(3,review.pearls.Count(p=>p.gameObject.activeSelf));
            Assert.Greater(review.flame.intensity,0);
            review.Hold(9.72f);
            yield return null;
            Assert.AreEqual(2,review.pearls.Count(p=>p.gameObject.activeSelf));
            Assert.AreEqual(0,review.flame.intensity);
            var block=new MaterialPropertyBlock();
            review.glass.GetPropertyBlock(block);
            Assert.AreEqual(0,block.GetFloat("_Glow"));
            review.Hold(0);
            yield return null;
            Assert.Greater(review.flame.intensity,0);
            Assert.False(review.pearls.Any(p=>p.gameObject.activeSelf));
        }
    }
}
#endif
