using doticworks;

namespace tester.agent;

[TestClass]
[DoNotParallelize]
public class MsTestWrapperTests
{
    [TestMethod]
    public async Task BuildandTest_ShouldReturnTrxContent()
    {
        // Arrange
        string testCsProjPath = Path.GetFullPath(Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\testee\testee.csproj"));
        string filter = "testee.TesteeClass.TestMethod1";
        var progressLines = new List<string>();

        // Act
        string trxContent = await MsTestWrapper.BuildandTest(
            testCsProjPath,
            filter,
            line => progressLines.Add(line));

        // Assert
        Assert.IsNotNull(trxContent);
        Assert.IsTrue(trxContent.Contains("<?xml"), "TRX content should be XML");
        Assert.IsTrue(progressLines.Count > 0, "Should have received progress output");
        Assert.IsTrue(progressLines.Any(l => l.Contains("passed") || l.Contains("Test Run") || l.Contains("Passed")),
            "Progress should indicate test run completion");
    }

    [TestMethod]
    public async Task BuildandTest_ProgressOutput_ShouldContainTestResult()
    {
        // Arrange
        string testCsProjPath = Path.GetFullPath(Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\testee\testee.csproj"));
        string filter = "testee.TesteeClass.TestMethod1";
        var progressLines = new List<string>();

        // Act
        string trxContent = await MsTestWrapper.BuildandTest(
            testCsProjPath,
            filter,
            line => progressLines.Add(line));

        // Assert
        Assert.IsNotNull(trxContent);
        Assert.IsTrue(trxContent.Contains("TestMethod1"), "TRX should contain the test method name");
        // Check that onProgress was called with dotnet test output
        bool hasTestRunHeader = progressLines.Any(l => l.Contains("Test run for"));
        Assert.IsTrue(hasTestRunHeader, "Progress should include test run header");
    }
}