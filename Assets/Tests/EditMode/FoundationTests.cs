using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


namespace ChessTests
{
    public class FoundationTests
    {
        private class TestHandler : IHandler
        {
            public int priority { get; }
            public readonly string name;

            public TestHandler(string name, int priority)
            {
                this.name = name;
                this.priority = priority;
            }
        }

        private class TestEvent : IEventParam { }

        [Test]
        public void HandlerManager_OrdersByPriorityAndKeepsSameTypeHandlers()
        {
            var handlers = new HandlerManager<TestHandler>();
            handlers.add(new TestHandler("a", 0));
            handlers.add(new TestHandler("b", -1));
            handlers.add(new TestHandler("c", 0));

            CollectionAssert.AreEqual(new[] { "b", "a", "c" }, handlers.Select(x => x.name).ToArray());
        }

        [Test]
        public void EventManager_HandlersMayUnregisterWhileBeingNotified()
        {
            var events = new EventManager();
            var calls = new List<string>();
            Action<TestEvent> once = null;
            once = _ => { calls.Add("once"); events.unregister(once); };
            events.register(once);
            events.register<TestEvent>(_ => calls.Add("always"));

            events.notify(new TestEvent());
            events.notify(new TestEvent());

            CollectionAssert.AreEqual(new[] { "once", "always", "always" }, calls);
        }

        [Test]
        public void ActionManager_AFailingActionDoesNotStopTheQueue()
        {
            var actions = new ActionManager();
            bool ran = false;
            actions.enqueue(() => throw new InvalidOperationException("boom"));
            actions.enqueue(() => { ran = true; return Task.CompletedTask; });

            LogAssert.Expect(LogType.Exception, new Regex("boom"));
            Task task = actions.run();

            Assert.IsTrue(task.IsCompleted);
            Assert.IsTrue(ran);
            Assert.IsFalse(actions.is_running);
        }

        [Test]
        public void ActionManager_RunWhileRunningReturnsTheRunningTask()
        {
            // Used to throw, which froze the turn when "End Turn" was clicked during an animation.
            var actions = new ActionManager();
            var animation = new TaskCompletionSource<bool>();
            actions.enqueue(() => animation.Task);

            Task first = actions.run();
            Task second = actions.run();

            Assert.IsTrue(actions.is_running);
            Assert.AreSame(first, second);
            animation.SetResult(true);
        }
    }
}
