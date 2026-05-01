using System;
using System.Collections.Generic;
using System.Text;

namespace doticworks;

public static partial class MsTestWrapper {
    /*
    实现此函数, 其封装一次dotnet test的cmd调用. 在doticworks.mcp.mstest\doticworks.mcp.mstest\Tools\MsTestWrapper.aigen.cs输出你编写的代码, 不要修改此文件
    函数内容: 
    1. 生成一个临时文件名.使用c#API生成
    2. 启动一个powershell进程, 其中的命令模板如=dotnet test "D:\#\products\doticworks.mcp.mstest\tester\tester.csproj" --filter "FullyQualifiedName=tester.TesteeClass.TestMethod1" -l "trx;LogFileName=$trx";
    但是其中的csproj路径, filter路径, trx文件路径需要改成从函数参数传入的. 
    3. 实时读取cmd的std输出, 每读到一个linebreak, 就将本行内容输出到onProgress委托
    4. 同时await cmd执行完成
    5. cmd执行完成后, 读取trx文件的trx内容, 作为函数的返回值.
    6. 释放上面所用到的资源
    以下内容为辅助理解:
    总体实现的功能类似以下命令, 但是使用c#做了实时性改造.
$trx=(New-TemporaryFile).FullName;
dotnet test --filter "FullyQualifiedName=tempTestProject1.Test1.TestMethod1" -l "trx;
LogFileName=$trx";Get-Content $trx;Remove-Item $trx -Force
    当编写完成: 
    1. 在doticworks.mcp.mstest\tester\.agent\, tester项目下的agent文件夹可供你自由编写测试代码和运行迭代
    2. 在doticworks.mcp.mstest\testee\TesteeClass.cs, testee项目也是一个mstest项目, 可作为你的测试用例, 你可以使用其来测试所编写函数的正确性. 
    */
    public static partial Task<string> BuildandTest(string TestCsProjFullPath, string FullyQualifiedNameFilter, Action<string> onProgress);
}

