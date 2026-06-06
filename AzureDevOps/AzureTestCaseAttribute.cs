using System;

namespace AutomationFramework.AzureDevOps
{
    [AttributeUsage(AttributeTargets.Method)]
    public class AzureTestCaseAttribute : Attribute
    {
        public int TestCaseId { get; }
        public int TestPointId { get; }

        public AzureTestCaseAttribute(int testCaseId, int testPointId)
        {
            TestCaseId = testCaseId;
            TestPointId = testPointId;
        }
    }
}
