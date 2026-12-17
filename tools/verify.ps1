param(
   [Parameter(Mandatory = $true)][string]$UnityProject,
   [ValidateSet("proto", "lite", "morpeh")][string]$Variant = "proto",
   [string]$UnityEditor,
   [string]$Csc,
   [string]$Work = (Join-Path ([IO.Path]::GetTempPath()) "uga-verify")
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")
if (-not $UnityEditor) { $UnityEditor = Find-UnityEditor $UnityProject }
if (-not $Csc) { $Csc = Find-Csc }

$root = "Sample"
$templates = Join-Path (Get-SkillDir) "templates"
$variantDir = Join-Path $templates "ecs/$Variant"
$ecsRefs = Get-Content (Join-Path $variantDir "ecs-refs.json") -Raw | ConvertFrom-Json

$src = Join-Path $Work "src"
$bin = Join-Path $Work "bin"
if (Test-Path $Work) { Remove-Item $Work -Recurse -Force }
New-Item -ItemType Directory -Force $src, $bin | Out-Null

function Expand-Templates([string]$from) {
   $base = (Resolve-Path $from).Path
   Get-ChildItem $base -Recurse -File | Where-Object { $_.Extension -in ".cs", ".asmdef" } | ForEach-Object {
      $relative = $_.FullName.Substring($base.Length).TrimStart("\", "/")
      $target = Join-Path $src ($relative -replace "__ROOT__", $root)
      New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
      $text = [IO.File]::ReadAllText($_.FullName) -replace "__ROOT__", $root
      if ($_.Extension -eq ".asmdef") {
         $list = ($ecsRefs | ForEach-Object { "`"$_`"" }) -join ",`n        "
         $text = $text -replace '"__ECS_REFS__"', $list
      }
      [IO.File]::WriteAllText($target, $text, (New-Object Text.UTF8Encoding $false))
   }
}

Expand-Templates (Join-Path $templates "common")
Expand-Templates $variantDir

$lib = Join-Path $UnityProject "Library"
$scriptAssemblies = Join-Path $lib "ScriptAssemblies"
$packageCache = Join-Path $lib "PackageCache"
$searchRoots = @((Join-Path $UnityProject "Assets"), $packageCache)

$newtonsoftDll = Find-First @($packageCache) "Newtonsoft.Json.dll"
$zenjectUsageDll = Find-First $searchRoots "Zenject-usage.dll"
$nunitDll = Find-First @($packageCache) "nunit.framework.dll"

$data = Join-Path $UnityEditor "Data"
$netstandard = Join-Path $data "NetStandard/ref/2.1.0/netstandard.dll"
$shimDlls = Get-ChildItem (Join-Path $data "NetStandard/compat/2.1.0/shims/netfx") -Filter "*.dll" | ForEach-Object FullName
$engineDlls = Get-ChildItem (Join-Path $data "Managed/UnityEngine") -Filter "UnityEngine*.dll" | ForEach-Object FullName
$editorDlls = @(Get-ChildItem (Join-Path $data "Managed/UnityEngine") -Filter "UnityEditor*.dll" | ForEach-Object FullName)

$asmdefs = @{}
Get-ChildItem $src -Recurse -Filter "*.asmdef" | ForEach-Object {
   $json = Get-Content $_.FullName -Raw | ConvertFrom-Json
   $asmdefs[$json.name] = [pscustomobject]@{ Json = $json; Dir = $_.DirectoryName }
}

function Get-OwnFiles([string]$name) {
   $dir = $asmdefs[$name].Dir
   $nested = $asmdefs.Values | Where-Object { $_.Dir -ne $dir -and $_.Dir.StartsWith($dir + [IO.Path]::DirectorySeparatorChar) } | ForEach-Object Dir
   Get-ChildItem $dir -Recurse -Filter "*.cs" | Where-Object {
      $file = $_.FullName
      -not ($nested | Where-Object { $file.StartsWith($_ + [IO.Path]::DirectorySeparatorChar) })
   } | ForEach-Object FullName
}

$built = @{}
$failed = $false
function Build([string]$name) {
   if ($built.ContainsKey($name)) { return }
   $def = $asmdefs[$name].Json
   $refs = New-Object System.Collections.Generic.List[string]
   $refs.Add($netstandard)
   $shimDlls | ForEach-Object { $refs.Add($_) }
   $engineDlls | ForEach-Object { $refs.Add($_) }
   foreach ($r in $def.references) {
      $external = Join-Path $scriptAssemblies "$r.dll"
      if ($asmdefs.ContainsKey($r)) {
         Build $r
         $refs.Add((Join-Path $bin "$r.dll"))
      } elseif (Test-Path $external) {
         $refs.Add($external)
      } else {
         Write-Host "  '$r' (from $name) not found in $scriptAssemblies — is the package installed and compiled?" -ForegroundColor Yellow
         $script:failed = $true
      }
   }
   if (-not $def.overrideReferences) {
      if ($newtonsoftDll) { $refs.Add($newtonsoftDll) }
      if ($zenjectUsageDll) { $refs.Add($zenjectUsageDll) }
   }
   if ($def.precompiledReferences -contains "nunit.framework.dll" -and $nunitDll) { $refs.Add($nunitDll) }
   if ($def.includePlatforms -contains "Editor") { $editorDlls | ForEach-Object { $refs.Add($_) } }

   $files = @(Get-OwnFiles $name)
   $rsp = Join-Path $Work "$name.rsp"
   $lines = @("-nologo", "-nostdlib+", "-target:library", "-langversion:9.0", "-nowarn:1701,1702,0649,0169,0414", "-out:`"$(Join-Path $bin "$name.dll")`"")
   $lines += $refs | Select-Object -Unique | ForEach-Object { "-r:`"$_`"" }
   $lines += $files | ForEach-Object { "`"$_`"" }
   [IO.File]::WriteAllLines($rsp, $lines)

   $output = & dotnet $Csc "@$rsp" 2>&1
   if ($LASTEXITCODE -ne 0) {
      Write-Host "FAIL $name ($($files.Count) files)" -ForegroundColor Red
      $output | Where-Object { $_ -match "error" } | ForEach-Object { Write-Host "  $_" }
      $script:failed = $true
   } else {
      $warnings = @($output | Where-Object { $_ -match "warning" })
      Write-Host "ok   $name ($($files.Count) files, $($warnings.Count) warnings)" -ForegroundColor Green
      $warnings | ForEach-Object { Write-Host "  $_" -ForegroundColor DarkYellow }
   }
   $built[$name] = $true
}

foreach ($name in $asmdefs.Keys | Sort-Object) { Build $name }
if ($failed) { exit 1 }
Write-Host "All assemblies compiled for variant '$Variant'. Output: $bin"
