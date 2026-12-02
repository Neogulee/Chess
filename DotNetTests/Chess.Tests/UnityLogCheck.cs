using System;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine.TestTools;

[assembly: ChessTests.UnityLogCheck]

namespace ChessTests
{
    // Like the Unity Test Runner: a test fails on unexpected error logs or unmet LogAssert.Expect.
    [AttributeUsage(AttributeTargets.Assembly)]
    public class UnityLogCheckAttribute : Attribute, ITestAction
    {
        public ActionTargets Targets => ActionTargets.Test;

        public void BeforeTest(ITest test)
        {
            LogAssert.begin_test();
        }

        public void AfterTest(ITest test)
        {
            var problems = LogAssert.end_test();
            if (problems.Count > 0)
                Assert.Fail(string.Join("\n", problems));
        }
    }
}
