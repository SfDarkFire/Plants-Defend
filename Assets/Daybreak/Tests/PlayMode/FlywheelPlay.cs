#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class FlywheelPlay
    {
        FlywheelReview p;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/FlywheelReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            p=Object.FindAnyObjectByType<FlywheelReview>();
            Assert.NotNull(p);
        }

        [UnityTest]
        public IEnumerator EveryClipEndsWithTwoSecondsOfRestAndPlaybackLoops()
        {
            var clips=p.machine.runtimeAnimatorController.animationClips.ToDictionary(c=>c.name);
            Assert.AreEqual(12,p.Sequence.Count);
            Assert.AreEqual(2,FlywheelReview.Interval);
            for(int i=0;i<p.Sequence.Count;i++)
            {
                string name=p.Sequence[i];
                float end=p.Starts[i]+clips[name].length;
                Assert.AreEqual(2,(i+1==p.Starts.Count?p.Period:p.Starts[i+1])-end,.0001f,name);
                p.Hold(end+.05f);
                yield return null;
                var pose=p.Joint("Head").position;
                var arm=p.Joint("PalmL").position;
                Assert.AreEqual(name,p.Action);
                p.Hold(end+1.98f);
                yield return null;
                Assert.AreEqual(1,p.Phase,.001f,name);
                Assert.AreEqual(1.98f,p.GapTime,.001f,name);
                Assert.Less(Vector3.Distance(pose,p.Joint("Head").position),.001f,name);
                Assert.Less(Vector3.Distance(arm,p.Joint("PalmL").position),.001f,name);
            }
            p.Hold(p.Period-.001f);
            p.Resume();
            for(int i=0;i<20 && p.Action=="Shutdown";i++)yield return null;
            Assert.AreEqual("Wake",p.Action);
            float now=p.Seconds;
            yield return null;
            Assert.Greater(p.Seconds,now);
            Assert.AreEqual(0,p.Damage);
            Assert.AreEqual(-FlywheelReview.Ground,p.Joint("Root").position.y,.01f);
        }

        [UnityTest]
        public IEnumerator BothHandsPutTheGuestOnTheSlopeBeforeHeWalks()
        {
            foreach(int i in new[]{2,6,10})
            {
                float start=p.Starts[i];
                p.Hold(start+FlywheelReview.Grab-.06f);
                Assert.False(p.passenger.gameObject.activeSelf);
                p.Hold(start+2.6f);
                yield return null;
                Assert.True(p.passenger.gameObject.activeSelf);
                var guest=p.passenger.transform;
                var hand=p.Joint(i==6?"HookR":"HookL").position;
                Assert.That(Vector3.Distance(hand,guest.position),Is.EqualTo(2.04f).Within(.02f));
                Assert.Greater(guest.position.y,0);
                p.Hold(start+FlywheelReview.Release+.01f);
                yield return null;
                var planted=guest.position;
                Assert.AreEqual(i==6?-2.8f:2.8f,planted.x,.01f);
                Assert.AreEqual(FlywheelReview.Surface(planted.z),planted.y,.02f);
                p.Hold(start+4.8f);
                Assert.Less(guest.position.z,planted.z-1);
                Assert.AreEqual(planted.x,guest.position.x,.01f);
                p.Hold(start+5.59f);
                Assert.False(guest.gameObject.activeSelf);
            }
        }

        [UnityTest]
        public IEnumerator TheCarLeavesTheHandLandsOnTheMarkedTilesAndExits()
        {
            foreach(int i in new[]{3,8})
            {
                var car=p.Joint("Cargo");
                var start=p.Starts[i];
                p.Hold(start+2.8f);
                yield return null;
                Assert.Greater(car.localScale.x,.9f);
                var gap=Vector3.Distance(car.position,p.Joint("PalmR").position);
                Assert.That(gap,Is.InRange(3.5f,4f));
                p.Hold(start+4.41f);
                Assert.Greater(Vector3.Distance(car.position,p.Joint("PalmR").position),6);
                Assert.Greater(car.position.y,3);
                p.Hold(start+FlywheelReview.Impact);
                yield return null;
                Assert.That(car.position.x,Is.EqualTo(-4.2f).Within(.045f));
                Assert.That(car.position.z,Is.EqualTo(8.575f).Within(.045f));
                Assert.That(car.position.y,Is.EqualTo(1.455f).Within(.05f));
                p.Hold(start+6.84f);
                Assert.Less(car.position.x,-7);
                Assert.Less(car.localScale.x,.002f);
            }
        }

        [UnityTest]
        public IEnumerator BrokenPartsStayOffUntilRestartEvenWhenPaused()
        {
            foreach(int i in new[]{1,6,8,10,11,1})
            {
                p.Hold(p.Starts[i]+.67f);
                yield return null;
                yield return null;
                bool Present(string name)=>p.Joint(name).localScale.x>.5f;
                Assert.AreEqual(i<6,Present("FenderR"));
                Assert.AreEqual(i<8,Present("FenderL"));
                Assert.AreEqual(i<6,Present("LatchR"));
                Assert.AreEqual(i<8,Present("LatchL"));
                Assert.AreEqual(i<10,Present("Faceplate"));
                Assert.AreEqual(i>=10,Present("Rupture"));
                Assert.True(Present("PalmL") && Present("PalmR"));
            }
            p.Hold(p.Starts[11]+4.4f);
            Assert.Less(p.Joint("Head").position.y,0);
        }

        [UnityTest]
        public IEnumerator DeformedMeshStaysWithinBoundsAndTheFootOfTheRigIsGrounded()
        {
            var skin=p.machine.GetComponentInChildren<SkinnedMeshRenderer>();
            var sample=new Mesh();
            try
            {
                foreach(int i in new[]{0,1,2,3,4,5,6,7,9,11})
                {
                    for(int j=0;j<3;j++)
                    {
                        float duration=p.Starts.Count>i+1?p.Starts[i+1]-p.Starts[i]:p.Period-p.Starts[i];
                        p.Hold(p.Starts[i]+(.08f+j*.36f)*(duration-FlywheelReview.Interval));
                        yield return null;
                        skin.BakeMesh(sample);
                        var bounds=skin.bounds;
                        var m=skin.transform.localToWorldMatrix;
                        float bottom=float.MaxValue;
                        foreach(var v in sample.vertices)
                        {
                            var point=m.MultiplyPoint3x4(v);
                            if(!bounds.Contains(point))Assert.Fail(p.Action+" outside "+bounds+" at "+point);
                            bottom=Mathf.Min(bottom,point.y);
                        }
                        if(i==1)Assert.AreEqual(-FlywheelReview.Ground,bottom,.025f);
                    }
                }
            }
            finally{Object.Destroy(sample);}
        }

        [UnityTest]
        public IEnumerator ThePlayerCanWalkWhileInspectingAPose()
        {
            p.Hold(p.Starts[1]+1);
            p.Station();
            var pos=p.eye.transform.position;
            var keyboard=InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<12 && p.eye.transform.position.z<=pos.z+.08f;i++)yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
                Assert.Greater(p.eye.transform.position.z,pos.z);
                Assert.Greater(p.eye.transform.position.x,pos.x);
                Assert.True(p.Paused);
                Assert.AreEqual(1,p.LocalTime,.01f);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.R));
                yield return null;
                yield return null;
                Assert.Less(Vector3.Distance(pos,p.eye.transform.position),.005f);
            }
            finally{InputSystem.RemoveDevice(keyboard);}
            var low=FlywheelReview.OnRoof(new Vector3(19,5,-30));
            Assert.Less(low.x,7);
            Assert.Greater(low.z,-FlywheelReview.Deck);
            Assert.AreEqual(FlywheelReview.Surface(low.z)+1.82f,low.y,.01f);
            Assert.Less(FlywheelReview.OnRoof(Vector3.forward*40).z,FlywheelReview.Deck);
        }
    }
}
#endif
