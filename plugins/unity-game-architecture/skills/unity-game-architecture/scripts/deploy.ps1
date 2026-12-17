param(
   [Parameter(Mandatory = $true)][string]$Project,
   [Parameter(Mandatory = $true)][string]$Root,
   [Parameter(Mandatory = $true)][ValidateSet("proto", "lite", "morpeh")][string]$Ecs,
   [string]$Target = "Assets/Code",
   [switch]$DryRun
)

$ErrorActionPreference = "Stop"

if ($Root -notmatch '^[A-Z][A-Za-z0-9_]*$') {
   throw "Root '$Root' must be a PascalCase C# identifier without dots, e.g. 'MyGame'."
}
if (-not (Test-Path (Join-Path $Project "ProjectSettings/ProjectVersion.txt"))) {
   throw "'$Project' is not a Unity project: ProjectSettings/ProjectVersion.txt not found."
}

$templates = Join-Path $PSScriptRoot "../templates"
$variantDir = Join-Path $templates "ecs/$Ecs"
$ecsRefs = Get-Content (Join-Path $variantDir "ecs-refs.json") -Raw | ConvertFrom-Json
$destRoot = Join-Path $Project $Target
$utf8 = New-Object Text.UTF8Encoding $false

$plan = @()
foreach ($source in @((Join-Path $templates "common/Code"), (Join-Path $variantDir "Code"))) {
   $base = (Resolve-Path $source).Path
   Get-ChildItem $base -Recurse -File | Where-Object { $_.Extension -in ".cs", ".asmdef" } | ForEach-Object {
      $relative = $_.FullName.Substring($base.Length).TrimStart("\", "/") -replace "__ROOT__", $Root
      $plan += [pscustomobject]@{ Source = $_.FullName; Target = (Join-Path $destRoot $relative); Relative = $relative }
   }
}

$conflicts = @($plan | Where-Object { Test-Path $_.Target })
if ($conflicts.Count -gt 0) {
   Write-Host "Files already exist, nothing was written:" -ForegroundColor Yellow
   $conflicts | ForEach-Object { Write-Host "  $($_.Relative)" }
   exit 2
}

foreach ($item in $plan) {
   if ($DryRun) {
      Write-Host "would write $Target/$($item.Relative)"
      continue
   }

   New-Item -ItemType Directory -Force (Split-Path $item.Target) | Out-Null
   $text = [IO.File]::ReadAllText($item.Source) -replace "__ROOT__", $Root
   if ($item.Target.EndsWith(".asmdef")) {
      $list = ($ecsRefs | ForEach-Object { "`"$_`"" }) -join ",`n        "
      $text = $text -replace '"__ECS_REFS__"', $list
   }
   [IO.File]::WriteAllText($item.Target, $text, $utf8)
}

Write-Host "$($plan.Count) files $(if ($DryRun) { 'planned' } else { 'written' }) to $Target (root '$Root', ECS '$Ecs')."
