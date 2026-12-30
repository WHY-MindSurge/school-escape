param(
    [string]$LogName = 'build.log',
    [switch]$KeepGameRunning
)

# One-shot Windows build for 放学后的密室：校园逃脱.
# Tuanjie's Package Manager inherits proxy env vars; with them set it hangs at
# "Resolving packages". Clear all common casings before launching batchmode.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$shadow = Join-Path $root '.tools\shadow-project'
$exe = 'C:\Program Files\Tuanjie\Hub\Editor\2022.3.62t21\Editor\Tuanjie.exe'
$log = Join-Path $root ('logs\' + $LogName)

if (-not $KeepGameRunning) {
    Get-Process SchoolEscape -ErrorAction SilentlyContinue | ForEach-Object {
        $_.CloseMainWindow() | Out-Null
        Start-Sleep -Milliseconds 700
        if (-not $_.HasExited) { $_.Kill() }
    }
}

Copy-Item (Join-Path $root 'UnityProject\Assets\*') (Join-Path $shadow 'Assets') -Recurse -Force
$env:HTTP_PROXY = $null; $env:http_proxy = $null
$env:HTTPS_PROXY = $null; $env:https_proxy = $null
$env:ALL_PROXY = $null; $env:all_proxy = $null
$env:NO_PROXY = $null; $env:no_proxy = $null

if (Test-Path $log) { Remove-Item $log -Force }
if (Test-Path (Join-Path $shadow 'Build')) { Remove-Item (Join-Path $shadow 'Build') -Recurse -Force }

& $exe -batchmode -quit -projectPath $shadow -executeMethod SchoolEscape.EditorTools.BuildTools.BuildWindows -logFile $log | Out-Null
$code = $LASTEXITCODE
Write-Output "Tuanjie exit code: $code"

Select-String -Path $log -Pattern 'error CS\d+|\[SchoolEscape\]|BuildFailed|Fatal Error|Exception' -Encoding UTF8 |
    Select-Object -Last 12 | ForEach-Object { $_.Line }

$built = Join-Path $shadow 'Build\SchoolEscape.exe'
if (Test-Path $built) {
    $dst = Join-Path $root 'Build'
    if (Test-Path $dst) { Remove-Item $dst -Recurse -Force }
    Copy-Item (Join-Path $shadow 'Build') $dst -Recurse -Force
    $mb = (Get-ChildItem $dst -Recurse -File | Measure-Object Length -Sum).Sum / 1MB
    Write-Output ('Build copied to workspace Build, {0:N1} MB' -f $mb)
} else {
    Write-Output 'Build did not produce SchoolEscape.exe'
}
