param(
    [string]$LogName = 'build-android.log'
)

# One-shot Android (APK) build for 放学后的密室：校园逃脱.
# Requires the Tuanjie "Android Support" module and an Android SDK/NDK/JDK.
# Tool paths can be overridden with env vars: SCHOOL_ANDROID_SDK / SCHOOL_ANDROID_NDK / SCHOOL_ANDROID_JDK / SCHOOL_ANDROID_GRADLE.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$shadow = Join-Path $root '.tools\shadow-project'
$exe = 'C:\Program Files\Tuanjie\Hub\Editor\2022.3.62t21\Editor\Tuanjie.exe'
$log = Join-Path $root ('logs\' + $LogName)

$sdk = if ($env:SCHOOL_ANDROID_SDK) { $env:SCHOOL_ANDROID_SDK } else { 'D:\App\AS' }
$ndk = if ($env:SCHOOL_ANDROID_NDK) { $env:SCHOOL_ANDROID_NDK } else { 'D:\App\AS\ndk\23.1.7779620' }
$jdk = if ($env:SCHOOL_ANDROID_JDK) { $env:SCHOOL_ANDROID_JDK } else { 'D:\App\AS\jdk-17' }
$gradle = if ($env:SCHOOL_ANDROID_GRADLE) { $env:SCHOOL_ANDROID_GRADLE } else { 'D:\App\AS\gradle-8.11.1-all\gradle-8.11.1' }

Get-Process SchoolEscape -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill() }

Copy-Item (Join-Path $root 'UnityProject\Assets\*') (Join-Path $shadow 'Assets') -Recurse -Force
$env:HTTP_PROXY = $null; $env:http_proxy = $null
$env:HTTPS_PROXY = $null; $env:https_proxy = $null
$env:ALL_PROXY = $null; $env:all_proxy = $null
$env:NO_PROXY = $null; $env:no_proxy = $null

$env:ANDROID_SDK_ROOT = $sdk
$env:ANDROID_HOME = $sdk
$env:ANDROID_NDK_ROOT = $ndk
$env:ANDROID_NDK_HOME = $ndk
$env:JAVA_HOME = $jdk
$env:SCHOOL_ANDROID_GRADLE = $gradle

if (Test-Path $log) { Remove-Item $log -Force }

& $exe -batchmode -quit -projectPath $shadow -executeMethod SchoolEscape.EditorTools.BuildTools.BuildAndroid -logFile $log | Out-Null
$code = $LASTEXITCODE
Write-Output "Tuanjie exit code: $code"

Select-String -Path $log -Pattern 'error CS\d+|\[SchoolEscape\]|BuildFailed|Fatal Error|Exception|Error building|Gradle|NDK|SDK' -Encoding UTF8 |
    Select-Object -Last 40 | ForEach-Object { $_.Line }

$built = Join-Path $shadow 'BuildAndroid\SchoolEscape.apk'
if (Test-Path $built) {
    $dst = Join-Path $root 'BuildAndroid'
    New-Item -ItemType Directory -Path $dst -Force | Out-Null
    Copy-Item $built (Join-Path $dst 'SchoolEscape.apk') -Force
    $mb = (Get-Item (Join-Path $dst 'SchoolEscape.apk')).Length / 1MB
    Write-Output ('APK copied to workspace BuildAndroid\SchoolEscape.apk, {0:N1} MB' -f $mb)
} else {
    Write-Output 'Build did not produce SchoolEscape.apk'
}
