param([string]$SdkArchive)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root 'dist'
$tmp = Join-Path ([IO.Path]::GetTempPath()) ('physics-build-' + [guid]::NewGuid().ToString('N'))
$stage = Join-Path $tmp 'payload'
$version = '1.0.3650.58'
$hash = '911A472128C82AC8BAA0C486C23342CC9DD6E7DC50D754E676726642CA065C60'
New-Item -ItemType Directory -Force -Path $stage,"$stage\site",$build | Out-Null
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Drawing
try {
    if (!$SdkArchive) {
        $SdkArchive = Join-Path $tmp 'webview.zip'
        $url = "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg"
        Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $SdkArchive
    }
    if ((Get-FileHash -LiteralPath $SdkArchive).Hash -ne $hash) { throw 'Unexpected WebView2 SDK package' }
    [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path $SdkArchive).Path,"$tmp\sdk")
    $lib = "$tmp\sdk\lib\net462"
    Copy-Item "$lib\Microsoft.Web.WebView2.Core.dll","$lib\Microsoft.Web.WebView2.WinForms.dll","$tmp\sdk\runtimes\win-x64\native\WebView2Loader.dll","$tmp\sdk\LICENSE.txt","$tmp\sdk\NOTICE.txt" -Destination $stage
    Copy-Item "$root\pk" -Recurse -Destination "$stage\site"
    $sums = @()
    foreach ($edition in @('Solid','Map')) {
    $page=$edition.ToLowerInvariant()
    if ($edition -eq 'Map') {
        Remove-Item -LiteralPath "$stage\site\solid.html"
        Copy-Item "$root\pic" -Recurse -Destination "$stage\site"
    }
    Copy-Item "$root\$page.html" -Destination "$stage\site"
    $count = if ($edition -eq 'Map') {44} else {37}
    if ((Get-ChildItem "$stage\site" -File -Recurse).Count -ne $count) { throw 'Check site contents' }
    [IO.Compression.ZipFile]::CreateFromDirectory($stage,"$tmp\$page.zip")
    $img = [Drawing.Bitmap]::new(128,128)
    $g = [Drawing.Graphics]::FromImage($img)
    $g.SmoothingMode = 'AntiAlias'
    $back = if ($edition -eq 'Map') {'#16486A'} else {'#663F70'}
    $g.Clear([Drawing.ColorTranslator]::FromHtml($back))
    $pen = [Drawing.Pen]::new([Drawing.Color]::Ivory,5)
    $g.TranslateTransform(64,64)
    foreach ($angle in @(0,60,60)) {
        $g.RotateTransform($angle)
        $g.DrawEllipse($pen,-56,-20,112,40)
    }
    $g.FillEllipse([Drawing.Brushes]::Gold,-10,-10,20,20)
    $pen.Dispose()
    $g.Dispose()
    $ico = [Drawing.Icon]::FromHandle($img.GetHicon())
    $stream = [IO.File]::Create("$tmp\map.ico")
    $ico.Save($stream)
    $stream.Dispose()
    $ico.Dispose()
    $img.Dispose()
    $exe = "$build\Physics-$edition-windows-x64.exe"
    $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    & $csc /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ "/define:$($edition.ToUpperInvariant())" "/win32icon:$tmp\map.ico" "/out:$exe" "/resource:$tmp\$page.zip,Atlas.zip" /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/r:$stage\Microsoft.Web.WebView2.Core.dll" "/r:$stage\Microsoft.Web.WebView2.WinForms.dll" "$PSScriptRoot\Atlas.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed' }
    $digest = (Get-FileHash $exe).Hash.ToLowerInvariant()
    $sums += "$digest  Physics-$edition-windows-x64.exe"
    Write-Output "$exe $digest"
    }
    Set-Content -Encoding ASCII -Path "$build\SHA256SUMS.txt" -Value $sums
} finally {
    if ((Split-Path $tmp -Leaf) -match '^physics-build-[a-f0-9]{32}$' -and (Split-Path $tmp -Parent) -eq ([IO.Path]::GetTempPath().TrimEnd('\'))) {
        Remove-Item -LiteralPath $tmp -Force -Recurse
    }
}
