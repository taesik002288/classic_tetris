$ErrorActionPreference='Stop'
$c="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$d=Join-Path $PSScriptRoot 'dist';New-Item -ItemType Directory -Force $d|Out-Null
& $c /nologo /target:winexe /optimize+ /platform:x64 /out:"$d\ClassicTetris.exe" /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "$PSScriptRoot\Tetris.cs"
if($LASTEXITCODE-ne 0){throw 'build failed'}
