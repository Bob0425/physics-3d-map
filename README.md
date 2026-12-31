# 物理立体知识地图
Assisted by Claude
[项目主页](https://bob0425.github.io/physics-3d-map/) · [旧版 Windows 下载与校验](https://github.com/Bob0425/physics-3d-map/releases/tag/v1.0.0)

从地图上的一个知识点出发，查看公式成立的条件、推导过程和常见考法，再用对应的题目检验自己。全册含 **6 个板块、75 类考法和 1,745 道练习题**，覆盖力学、振动与波、热学、电磁学、波动光学和近代物理。

| 地图版 | 纯色版 |
| :--- | :--- |
| [![地图版界面](preview/map.jpg)](https://bob0425.github.io/physics-3d-map/map.html) | [![纯色版界面](preview/solid.jpg)](https://bob0425.github.io/physics-3d-map/solid.html) |
| 用山体、海面和道路辨认知识点的位置与联系。 | 用分层色块突出知识结构，减少纹理干扰。 |
| [在线打开地图版](https://bob0425.github.io/physics-3d-map/map.html) · [下载旧版 Windows EXE](https://github.com/Bob0425/physics-3d-map/releases/download/v1.0.0/Physics-Map-windows-x64.exe) | [在线打开纯色版](https://bob0425.github.io/physics-3d-map/solid.html) · [下载旧版 Windows EXE](https://github.com/Bob0425/physics-3d-map/releases/download/v1.0.0/Physics-Solid-windows-x64.exe) |

上册含 **4 个板块、40 类考法和 1,260 道练习题**，覆盖力学、振动与波动、热学和狭义相对论。可在线打开[上册地图版](https://bob0425.github.io/physics-3d-map/upper/map.html)或[上册纯色版](https://bob0425.github.io/physics-3d-map/upper/solid.html)。全册和上册分别保存学习进度。

## 怎样复习一个考点

以变加速运动为例，先看题目给出的加速度是时间、速度还是位置的函数。三种情形分别对应不同的变量分离方式，可以沿着下面的路径复习。

1. 打开[方法总结](https://bob0425.github.io/physics-3d-map/map.html#how)，选择「力学」下的「运动学：求导与积分」，对照各方法的适用条件。需要回看公式来源时，打开[公式推导](https://bob0425.github.io/physics-3d-map/map.html#der)。
2. 点击「练这个考法」进入[专题训练](https://bob0425.github.io/physics-3d-map/map.html#train)。做完再看解析（Assisted by Claude），遇到不熟悉的考点可以标记「不会」。
3. 在[错题与进度](https://bob0425.github.io/physics-3d-map/map.html#log)里找出薄弱环节，到[组题导出](https://bob0425.github.io/physics-3d-map/map.html#paper)选题。选择「导出 Word」可以编辑公式，选择「打印 / 存成 PDF」可以保存打印版。

## 离线使用

**旧版 Windows 10 / 11 x64（v1.0.0）**　任选上表中的一个 EXE 即可。程序内含题库和题图，需要 .NET Framework 4.7.2 或更新版本以及 [Microsoft Edge WebView2 运行时](https://developer.microsoft.com/microsoft-edge/webview2/)。程序未签名，可用 PowerShell 执行 `Get-FileHash .\Physics-*-windows-x64.exe`，与发布页的 `SHA256SUMS.txt` 对照。

**新版离线网页**　在[项目主页](https://bob0425.github.io/physics-3d-map/)选择对应册次和风格的 ZIP，也可在 [downloads](downloads/) 找到四个原始压缩包。完整解压后，用 Chrome、Edge 或 Safari 打开其中的 `index.html`。保留同目录下的 `pk` 题图文件夹以及地图版的 `pic` 纹理文件夹。

**学习记录**　同一浏览器配置下同一册的两个在线版可共用做题记录和已存试卷。两个 EXE 在同一 Windows 账户下共用桌面存档。切换版本前请先关闭原来的页面或窗口，避免同时写入。网页版、桌面版和解压后打开的本地网页之间没有自动同步。清除浏览器站点数据会删除对应的网页记录。

## 从源码运行与构建

下载并完整解压本仓库后，直接打开 `map.html` 或 `solid.html`。也可在仓库根目录执行 `python -m http.server 8000 --bind 127.0.0.1`，浏览器访问 `http://127.0.0.1:8000/` 查看主页。

在具备 .NET Framework 4.x 编译器的 Windows x64 环境中运行以下 PowerShell 命令。构建脚本会下载并校验指定版本的 WebView2 SDK，也可以通过 `-SdkArchive` 传入本地 NuGet 包。

```powershell
.\desktop\build.ps1
Get-ChildItem .\dist\*.exe | ForEach-Object {
    $p = Start-Process -FilePath $_.FullName -ArgumentList '--check' -Wait -PassThru -WindowStyle Hidden
    if ($p.ExitCode -ne 0) { throw $_.Name }
}
```

自检使用临时配置，检查题图、Word 文档生成、地图平移旋转缩放及六个页面的切换。报告在系统临时目录下的 `Physics3DMap-*-check.txt`。
