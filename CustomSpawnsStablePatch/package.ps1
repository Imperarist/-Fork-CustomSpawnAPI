# Builds the Stable Patch module into MOD_PACKAGE\CustomSpawnsStablePatch, ready to copy into Modules\ or to
# upload. The build runs against a throwaway game folder so that the Custom Spawns project it references is
# not deployed over the Custom Spawns module installed in the real game.
param(
    [string]$Configuration = "Release",
    [string]$Output = (Join-Path $PSScriptRoot "..\MOD_PACKAGE")
)
$ErrorActionPreference = "Stop"

$stage = Join-Path ([System.IO.Path]::GetTempPath()) ("CustomSpawnsStablePatch-" + [guid]::NewGuid())
New-Item -ItemType Directory -Force $stage | Out-Null
try {
    dotnet build (Join-Path $PSScriptRoot "CustomSpawnsStablePatch.csproj") -c $Configuration "-p:GameFolder=$stage"
    if ($LASTEXITCODE -ne 0) { throw "build failed" }

    $module = Join-Path $stage "Modules\CustomSpawnsStablePatch"
    if (-not (Test-Path (Join-Path $module "SubModule.xml"))) { throw "module was not staged at $module" }

    $target = Join-Path $Output "CustomSpawnsStablePatch"
    if (Test-Path $target) { Remove-Item -Recurse -Force $target }
    New-Item -ItemType Directory -Force $Output | Out-Null
    Copy-Item -Recurse $module $target
    Get-ChildItem -Recurse $target -Filter *.pdb | Remove-Item
    Write-Host "Packaged to $target"
}
finally {
    Remove-Item -Recurse -Force $stage -ErrorAction SilentlyContinue
}
