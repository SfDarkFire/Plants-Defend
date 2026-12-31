using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class HilltopPlay
    {
        Keyboard keyboard;
        HilltopMenu menu;

        [UnitySetUp]
        public IEnumerator Open()
        {
            Assert.AreEqual("Assets/Scenes/Hilltop.unity",SceneUtility.GetScenePathByBuildIndex(0));
            yield return SceneManager.LoadSceneAsync("Hilltop");
            yield return null;
            menu=Object.FindAnyObjectByType<HilltopMenu>();
            Assert.IsNotNull(menu);
            Assert.AreEqual(1,Object.FindObjectsByType<EventSystem>().Length);
            keyboard=InputSystem.AddDevice<Keyboard>();
        }

        [TearDown]
        public void RemoveKeyboard()
        {
            if (keyboard!=null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        }

        IEnumerator Tap(Key key)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
            yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;
        }

        [UnityTest]
        public IEnumerator MovementIsBoundedAndExitCanBeCancelled()
        {
            var eye=menu.eye.transform;
            Assert.IsFalse(menu.hint.activeSelf);
            yield return Tap(Key.W);
            Assert.Greater(eye.position.z,0);
            menu.Walk(Vector2.up,30);
            menu.Walk(Vector2.right,30);
            Assert.GreaterOrEqual(menu.stone.InverseTransformPoint(eye.position).z,1.51f);
            menu.Walk(Vector2.down,30);
            menu.Walk(Vector2.left,30);
            Assert.GreaterOrEqual(eye.position.x,-2.51f);
            Assert.GreaterOrEqual(eye.position.z,-3.01f);
            eye.SetPositionAndRotation(new Vector3(0,1.68f,0),Quaternion.Euler(0,180,0));
            yield return null;
            Assert.IsFalse(menu.hint.activeSelf);
            eye.LookAt(menu.exit.bounds.center);
            yield return null;
            Assert.AreSame(menu.exit,menu.Hovered);
            Assert.IsTrue(menu.hint.activeSelf);
            Assert.AreEqual("Выйти из игры",menu.action.text);
            yield return Tap(Key.E);
            Assert.IsTrue(menu.confirmation.activeSelf);
            Assert.IsFalse(menu.hint.activeSelf);
            var held=eye.position;
            yield return Tap(Key.W);
            Assert.AreEqual(held,eye.position);
            yield return Tap(Key.Escape);
            Assert.IsFalse(menu.confirmation.activeSelf);
            Assert.IsTrue(menu.reticle.activeSelf);
        }

        [UnityTest]
        public IEnumerator PlayFromStoneThenReturnThroughMap()
        {
            menu.eye.transform.LookAt(menu.adventure.bounds.center);
            yield return null;
            Assert.AreSame(menu.adventure,menu.Hovered);
            Assert.AreEqual("Выбрать уровень",menu.action.text);
            yield return Tap(Key.E);
            for (int i=0;i<600 && menu;i++) yield return null;
            var game=Object.FindAnyObjectByType<YardGame>();
            Assert.IsNotNull(game);
            var day=game.hud.day;
            Assert.IsTrue(game.hud.title.activeSelf);
            day.helpButton.onClick.Invoke();
            yield return Tap(Key.Escape);
            Assert.IsFalse(day.controls.activeSelf);
            Assert.IsTrue(game.hud.title.activeSelf);
            day.dayTab.onClick.Invoke();
            day.levels[0].onClick.Invoke();
            Assert.AreEqual(ScreenState.Loadout,game.State);
            game.hud.deploy.onClick.Invoke();
            Assert.AreEqual(ScreenState.Playing,game.State);
            float start=game.Round.TimeInWave;
            yield return new WaitForSecondsRealtime(.26f);
            Assert.Greater(game.Round.TimeInWave,start);
            yield return Tap(Key.Escape);
            Assert.AreEqual(ScreenState.Pause,game.State);
            game.hud.leave.onClick.Invoke();
            Assert.IsTrue(day.hilltop.gameObject.activeInHierarchy);
            day.hilltop.onClick.Invoke();
            yield return null;
            yield return null;
            Assert.IsNotNull(Object.FindAnyObjectByType<HilltopMenu>());
            Assert.AreEqual(1,Object.FindObjectsByType<EventSystem>().Length);
        }
    }
}
