using System.Collections;
using NUnit.Framework;
using TableTop.Unity.Core.Updates;
using UnityEngine;
using UnityEngine.TestTools;

namespace TableTop.Unity.Tests.Updates
{
    public sealed class ApplicationUpdateDriverTests
    {
        private GameObject _root;

        private ApplicationUpdateDriver _driver;

        private float _originalTimeScale;

        private sealed class FrameCounter : IFrameUpdate
        {
            public int Count { get; private set; }

            public float LastDeltaTime { get; private set; }

            public void Tick(float deltaTime)
            {
                Count++;
                LastDeltaTime = deltaTime;
            }
        }

        private sealed class UnscaledFrameCounter
            : IUnscaledFrameUpdate
        {
            public int Count { get; private set; }

            public float LastDeltaTime { get; private set; }

            public void TickUnscaled(float deltaTime)
            {
                Count++;
                LastDeltaTime = deltaTime;
            }
        }

        [SetUp]
        public void SetUp()
        {
            _originalTimeScale = Time.timeScale;

            Time.timeScale = 1f;

            _root = new GameObject("TestUpdateDriver");

            _driver = _root.AddComponent<ApplicationUpdateDriver>();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = _originalTimeScale;

            if (_root != null)
                Object.Destroy(_root);

            yield return null;
        }

        [UnityTest]
        public IEnumerator RegisteredService_ReceivesUpdates()
        {
            var counter = new FrameCounter();

            _driver.Register(counter);

            yield return null;
            yield return null;

            Assert.That(counter.Count, Is.GreaterThan(0));
        }

        [UnityTest]
        public IEnumerator UnregisteredService_StopsReceivingUpdates()
        {
            var counter = new FrameCounter();

            _driver.Register(counter);

            yield return null;
            yield return null;

            _driver.Unregister(counter);

            var count = counter.Count;

            yield return null;
            yield return null;

            Assert.That(counter.Count, Is.EqualTo(count));
        }

        [UnityTest]
        public IEnumerator DuplicateRegistration_UpdatesOnlyOncePerFrame()
        {
            var first = new FrameCounter();
            var second = new FrameCounter();

            _driver.Register(first);
            _driver.Register(first);

            _driver.Register(second);

            yield return null;
            yield return null;

            Assert.That(first.Count, Is.GreaterThan(0));
            Assert.That(first.Count, Is.EqualTo(second.Count));
        }

        [UnityTest]
        public IEnumerator UnscaledUpdates_ContinueWhenTimeScaleIsZero()
        {
            var scaled = new FrameCounter();
            var unscaled = new UnscaledFrameCounter();

            _driver.Register(scaled);
            _driver.Register(unscaled);

            Time.timeScale = 0f;

            yield return null;
            yield return null;

            Assert.That(unscaled.Count, Is.GreaterThan(0));

            Assert.That(
                unscaled.LastDeltaTime,
                Is.GreaterThan(0f));

            Assert.That(scaled.LastDeltaTime, Is.EqualTo(0f));
        }

        [UnityTest]
        public IEnumerator Clear_RemovesAllUpdateRegistrations()
        {
            var scaled = new FrameCounter();
            var unscaled = new UnscaledFrameCounter();

            _driver.Register(scaled);
            _driver.Register(unscaled);

            yield return null;
            yield return null;

            _driver.Clear();

            var scaledCount = scaled.Count;
            var unscaledCount = unscaled.Count;

            yield return null;
            yield return null;

            Assert.That(scaled.Count, Is.EqualTo(scaledCount));

            Assert.That(unscaled.Count, Is.EqualTo(unscaledCount));
        }
    }
}