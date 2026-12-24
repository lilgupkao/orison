param([switch]$QA,[string]$Out="game.exe")
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$files = Get-ChildItem source\*.cs | Where-Object { $QA -or $_.Name -notlike '*Checks.cs' } | ForEach-Object { $_.FullName }
$symbol = if ($QA) { '/define:QA' } else { '/define:PLAY' }
& $compiler /nologo /target:winexe /optimize+ /platform:x64 "/out:$Out" $symbol /win32icon:source\stillmere.ico /r:System.Drawing.dll /r:System.Windows.Forms.dll $files
if ($LASTEXITCODE -ne 0) { throw "Compile failed" }