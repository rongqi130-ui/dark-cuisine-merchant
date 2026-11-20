param()
$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot)
$framework=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319'
$harmony=(Join-Path $env:DARK_CUISINE_MANAGED '0Harmony.dll')
$roslyn='C:/Program Files/dotnet/sdk/10.0.402/Roslyn/bincore/csc.dll'
$testSources=@(Get-ChildItem -LiteralPath $PSScriptRoot -Filter *.cs | ForEach-Object {$_.FullName})
dotnet $roslyn /noconfig /nologo /target:exe /nostdlib+ ('/out:'+(Join-Path $PSScriptRoot 'HarmonyTests.exe')) ('/reference:'+(Join-Path $framework 'mscorlib.dll')) ('/reference:'+(Join-Path $framework 'System.dll')) ('/reference:'+(Join-Path $framework 'System.Core.dll')) ('/reference:'+$harmony) (Join-Path $workspace 'Source/DarkCuisineTransaction.cs') (Join-Path $workspace 'Source/DarkCuisineBetrayalProps.cs') $testSources
if($LASTEXITCODE -ne 0){throw 'Test compilation failed'}
Copy-Item -LiteralPath $harmony -Destination (Join-Path $PSScriptRoot '0Harmony.dll') -Force
& (Join-Path $PSScriptRoot 'HarmonyTests.exe')
if($LASTEXITCODE -ne 0){throw 'Harmony test failed'}


