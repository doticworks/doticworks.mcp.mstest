using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
namespace doticworks;

internal class MsTestMcp {
    [McpServerTool]
    [Description("""
        Builds and tests the specified test project (.csproj), filters tests by FullyQualifiedName
        The test report is returned via McpReturn; build results and test errors are streamed in real-time through the tool's progress notifications
        """)]
    public async Task<string> BuildandTest(
        [Description("""Full absolute path to the test project's .csproj file. Example: "D:\#\AgentTemp\SampleProj\SampleProj.csproj" """)] string TestCsProjFullPath,
        [Description("""the FullyQualifiedName of the target test method or class to execute. Example: SampleNameSpace.SampleTestClass.SampleTestMethod or SampleNameSpace.SampleTestClass (Run All Test in Class)""")] string FullyQualifiedNameFilter,
        IProgress<ProgressNotificationValue> prog
        ) {
        if (string.IsNullOrEmpty(TestCsProjFullPath) || !File.Exists(TestCsProjFullPath))
            throw new McpException($"Test project file not found. Path={TestCsProjFullPath}");
        if (string.IsNullOrEmpty(FullyQualifiedNameFilter))
            throw new McpException($"Invalid filter: {nameof(FullyQualifiedNameFilter)} cannot be null or empty.");

        int ClosureCounter = 0;
        void OnProgress(string Msg) {
            ClosureCounter++;
            prog.Report(new() { Message = Msg, Progress = ClosureCounter, Total = -1 });
        }

        string trxContent = await MsTestWrapper.BuildandTest(TestCsProjFullPath, FullyQualifiedNameFilter, OnProgress);
        const int MaxLen = 32768;
        if (trxContent.Length > MaxLen) {
            trxContent = trxContent[..MaxLen] + 
$"\n\nTRX test report truncated due to length limit. Only the first {MaxLen} characters are retained. Please reduce excessive loop output or log partial loop results only.";
        }
        return trxContent;
    }
}
