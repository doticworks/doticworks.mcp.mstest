using System.Diagnostics;
using System.Text;

namespace doticworks;

public static partial class MsTestWrapper {
    public static partial async Task<string> BuildandTest(string TestCsProjFullPath, string FullyQualifiedNameFilter, Action<string> onProgress) {
        // 1. 生成临时文件名
        string tempDir = AppContext.BaseDirectory;
        string trxFilePath = Path.Combine(tempDir, "doticworks.mcpserver.mstest.temp."+Path.GetRandomFileName() + ".trx");

        // 2. 直接启动 dotnet test 进程（不经过 PowerShell，以继承 PATH 环境变量）
        var psi = new ProcessStartInfo {
            FileName = "dotnet",
            Arguments = $"test \"{TestCsProjFullPath}\" --filter \"{FullyQualifiedNameFilter}\" -l \"trx;LogFileName={trxFilePath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = false,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            //StandardErrorEncoding = Encoding.UTF8
        };

        using var process = new Process { StartInfo = psi };
        process.Start();

        // 3. 实时读取 stdout 的每一行，同时将全部输出暂存起来（用于拼接到 TRX 前面）
        var stdoutBuilder = new StringBuilder();
        string line;
        while ((line = await process.StandardOutput.ReadLineAsync()) != null) {
            onProgress?.Invoke(line);
            stdoutBuilder.AppendLine(line);
        }

        // 4. 等待进程执行完成
        await process.WaitForExitAsync();

        // 5. 读取 TRX 文件内容，并在前面拼接 stdout 输出
        string result;
        string stdout = stdoutBuilder.ToString();
        const string OutputSplit="\r\n\r\n";
        if (File.Exists(trxFilePath)) {
            string trxContent = await File.ReadAllTextAsync(trxFilePath, Encoding.UTF8);
            result = string.IsNullOrEmpty(stdout) ? trxContent : stdout + OutputSplit + trxContent;
        } else {
            result = (string.IsNullOrEmpty(stdout) ? "" : stdout)
                   +OutputSplit + $"TRX report file was not generated since compile error.";
        }

        // 6. 删除临时文件
        try {
            if (File.Exists(trxFilePath)) {
                File.Delete(trxFilePath);
            }
        } catch {
            // 忽略清理失败
        }

        return result;
    }
}