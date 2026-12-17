param(
   [Parameter(Mandatory = $true)][string]$UnityProject,
   [string]$UnityEditor,
   [string]$Csc,
   [string]$Work = (Join-Path ([IO.Path]::GetTempPath()) "uga-verify")
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")
if (-not $UnityEditor) { $UnityEditor = Find-UnityEditor $UnityProject }
if (-not $Csc) { $Csc = Find-Csc }

$verifyBin = Join-Path $Work "bin"
if (-not (Test-Path (Join-Path $verifyBin "Sample.Modes.dll"))) {
   throw "Run tools/verify.ps1 -UnityProject '$UnityProject' -Variant proto first."
}

$dotnetRoot = Split-Path (Get-Command dotnet).Source
$runtime = Get-ChildItem (Join-Path $dotnetRoot "shared/Microsoft.NETCore.App") -Directory |
   Sort-Object { [version]($_.Name -replace '-.*$', '') } -Descending | Select-Object -First 1
$major = ([version]($runtime.Name -replace '-.*$', '')).Major
$netRef = Get-ChildItem (Join-Path $dotnetRoot "packs/Microsoft.NETCore.App.Ref") -Directory |
   Where-Object { $_.Name -like "$major.*" } | Sort-Object Name -Descending | Select-Object -First 1
$netRefDir = Join-Path $netRef.FullName "ref/net$major.0"

$out = Join-Path $Work "smoke"
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out | Out-Null

$scriptAssemblies = Join-Path $UnityProject "Library/ScriptAssemblies"
$deps = @(
   (Get-ChildItem $verifyBin -Filter "Sample.*.dll" | Where-Object { $_.Name -notmatch "Editor|Tests" } | ForEach-Object FullName)
   (Join-Path $scriptAssemblies "Zenject.dll")
   (Join-Path $scriptAssemblies "Leopotam.EcsProto.dll")
   (Join-Path $scriptAssemblies "Leopotam.EcsProto.QoL.dll")
   (Join-Path $scriptAssemblies "UniTask.dll")
   (Find-First @((Join-Path $UnityProject "Assets"), (Join-Path $UnityProject "Library/PackageCache")) "Zenject-usage.dll")
   (Join-Path $UnityEditor "Data/Managed/UnityEngine/UnityEngine.CoreModule.dll")
)

$lines = @("-nologo", "-target:exe", "-langversion:latest", "-nowarn:1701,1702", "-out:`"$out/smoke.dll`"")
$lines += Get-ChildItem $netRefDir -Filter "*.dll" | ForEach-Object { "-r:`"$($_.FullName)`"" }
$lines += $deps | ForEach-Object { "-r:`"$_`"" }
$lines += Get-ChildItem (Join-Path $PSScriptRoot "smoke") -Filter "*.cs" | ForEach-Object { "`"$($_.FullName)`"" }
[IO.File]::WriteAllLines("$out/smoke.rsp", $lines)

& dotnet $Csc "@$out/smoke.rsp"
if ($LASTEXITCODE -ne 0) { exit 1 }

$deps | ForEach-Object { Copy-Item $_ $out -Force }
"{`"runtimeOptions`":{`"tfm`":`"net$major.0`",`"framework`":{`"name`":`"Microsoft.NETCore.App`",`"version`":`"$major.0.0`"}}}" |
   Set-Content (Join-Path $out "smoke.runtimeconfig.json")
& dotnet (Join-Path $out "smoke.dll")
exit $LASTEXITCODE
