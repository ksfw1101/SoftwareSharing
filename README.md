# 目录跳转（File Directory Jump）

一个轻量的 Windows 桌面工具，可把常用文件夹和文件添加为按钮，点击即可快速打开，无需逐层浏览目录。

## 功能

- 添加文件夹或文件，也可以从文件资源管理器直接拖入。
- 点击文件夹按钮可在资源管理器中打开文件夹；点击文件按钮会打开其所在目录并选中该文件。
- 支持重命名、更换路径和删除按钮。
- 提供简体中文 / English 界面，以及浅色 / 深色主题。
- 按钮和界面设置保存在程序旁的 `buttons.dat` 与 `settings.dat`。

## 运行

在 Windows 上运行仓库根目录中的 `目录跳转.exe`。

## 从源码构建

项目使用 C# Windows Forms。`src/build.ps1` 调用 Windows .NET Framework 自带的 C# 编译器，并将生成的 `目录跳转.exe` 写入仓库根目录：

```powershell
powershell -ExecutionPolicy Bypass -File .\src\build.ps1
```

## 界面预览

![主界面（浅色）](src/preview-main-light.png)

![主界面（深色）](src/preview-main-dark.png)

![设置界面](src/preview-settings.png)

## 配置文件

`buttons.dat` 和 `settings.dat` 是运行时生成的本机配置文件，不纳入版本控制。首次运行时会使用默认设置，按钮列表为空。
