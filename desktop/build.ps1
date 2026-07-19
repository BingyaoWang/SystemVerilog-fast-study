$ErrorActionPreference = 'Stop'

$projectRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$sourceFile = Join-Path $PSScriptRoot 'SVSprint.cs'
$manifestFile = Join-Path $PSScriptRoot 'app.manifest'
$releaseDir = Join-Path $projectRoot 'output\SVSprint'
$exeFile = Join-Path $releaseDir 'SVSprint.exe'
$compiler = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'Windows .NET Framework C# compiler was not found.'
}

New-Item -ItemType Directory -Force -Path $releaseDir | Out-Null

& $compiler /nologo /target:winexe /optimize+ /platform:anycpu /codepage:65001 `
    "/win32manifest:$manifestFile" "/out:$exeFile" `
    /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll /reference:System.Runtime.Serialization.dll `
    $sourceFile

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

$toolSource = Join-Path $projectRoot 'vendor\iverilog'
$toolTarget = Join-Path $releaseDir 'tools\iverilog'
if (-not (Test-Path -LiteralPath (Join-Path $toolSource 'bin\iverilog.exe'))) {
    throw 'vendor\iverilog is incomplete.'
}

New-Item -ItemType Directory -Force -Path $toolTarget | Out-Null
foreach ($folder in @('bin', 'lib', 'include', 'share')) {
    Copy-Item -LiteralPath (Join-Path $toolSource $folder) -Destination $toolTarget -Recurse -Force
}

$resourceSource = Join-Path $PSScriptRoot 'resources'
$resourceTarget = Join-Path $releaseDir 'resources'
New-Item -ItemType Directory -Force -Path $resourceTarget | Out-Null
Copy-Item -Path (Join-Path $resourceSource '*') -Destination $resourceTarget -Recurse -Force

$packageFiles = Join-Path $PSScriptRoot 'packaging'
Copy-Item -LiteralPath (Join-Path $packageFiles 'README.txt') -Destination $releaseDir -Force
New-Item -ItemType Directory -Force -Path (Join-Path $releaseDir 'third_party') | Out-Null
Copy-Item -LiteralPath (Join-Path $packageFiles 'THIRD-PARTY-NOTICES.txt') -Destination (Join-Path $releaseDir 'third_party') -Force

$sourceArchive = Join-Path $projectRoot 'vendor\source\Icarus-Verilog-source-2693dd32b.tar.gz'
$copyingFile = Join-Path $projectRoot 'vendor\source\Icarus-Verilog-COPYING.txt'
if (Test-Path -LiteralPath $sourceArchive) {
    Copy-Item -LiteralPath $sourceArchive -Destination (Join-Path $releaseDir 'third_party') -Force
}
if (Test-Path -LiteralPath $copyingFile) {
    Copy-Item -LiteralPath $copyingFile -Destination (Join-Path $releaseDir 'third_party') -Force
}

Write-Host "Built: $exeFile"
