# 重新编译「目录跳转.exe」（不需要装任何开发工具，系统自带 C# 编译器）
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$src = Split-Path -Parent $MyInvocation.MyCommand.Path
$out = Join-Path (Split-Path -Parent $src) "目录跳转.exe"

& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
    /win32icon:"$src\app.ico" /out:"$out" `
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    "$src\Program.cs"

if ($LASTEXITCODE -eq 0) { Write-Output "编译成功：$out" }
else { Write-Output "编译失败，代码 $LASTEXITCODE" }
