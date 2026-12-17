function Get-SkillDir {
   Join-Path $PSScriptRoot "../plugins/unity-game-architecture/skills/unity-game-architecture"
}

function Find-UnityEditor([string]$UnityProject) {
   $versionFile = Join-Path $UnityProject "ProjectSettings/ProjectVersion.txt"
   $version = (Get-Content $versionFile | Where-Object { $_ -match '^m_EditorVersion:' }) -replace '^m_EditorVersion:\s*', ''
   foreach ($candidate in @(
         "C:/Program Files/Unity/Hub/Editor/$version/Editor",
         "D:/Program Files/Unity/Hub/Editor/$version/Editor",
         "$env:ProgramFiles/Unity/Hub/Editor/$version/Editor")) {
      if (Test-Path (Join-Path $candidate "Data/Managed/UnityEngine")) { return $candidate }
   }
   throw "Unity $version not found in the default Hub folders. Pass -UnityEditor '<...>/Editor'."
}

function Find-Csc {
   $sdks = & dotnet --list-sdks
   foreach ($line in ($sdks | Sort-Object -Descending)) {
      if ($line -match '^(\S+)\s+\[(.+)\]$') {
         $csc = Join-Path $matches[2] "$($matches[1])/Roslyn/bincore/csc.dll"
         if (Test-Path $csc) { return $csc }
      }
   }
   throw "csc.dll not found. Install the .NET SDK or pass -Csc."
}

function Find-First([string[]]$Roots, [string]$Name) {
   foreach ($root in $Roots) {
      if (-not (Test-Path $root)) { continue }
      $hit = Get-ChildItem $root -Recurse -File -Filter $Name -ErrorAction SilentlyContinue | Select-Object -First 1
      if ($hit) { return $hit.FullName }
   }
   return $null
}
