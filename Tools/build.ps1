param(
 [string]$GamePath='F:\SteamLibrary\steamapps\common\Probably Stolen',
 [string]$PackagePath=(Join-Path (Split-Path $PSScriptRoot) '.'),
 [string]$Compiler='C:\Program Files\dotnet\sdk\10.0.402\Roslyn\bincore\csc.dll'
)
$ErrorActionPreference='Stop'
$managed=Join-Path $GamePath 'Probably Stolen_Data\Managed'
if(!(Test-Path -LiteralPath (Join-Path $managed 'Assembly-CSharp.dll'))){throw 'Game managed directory not found'}
if(!(Test-Path -LiteralPath $Compiler)){throw 'Roslyn compiler not found; supply -Compiler with an installed SDK path'}
$arguments=@('/noconfig','/nologo','/target:library','/nostdlib+',('/out:'+(Join-Path $PackagePath 'DarkCuisineMerchant.dll')))
$arguments+=Get-ChildItem -LiteralPath $managed -Filter *.dll | ForEach-Object {'/reference:'+$_.FullName}
$arguments+=Get-ChildItem -LiteralPath (Join-Path $PackagePath 'Source') -Filter *.cs | ForEach-Object {$_.FullName}
& dotnet $Compiler $arguments
if($LASTEXITCODE -ne 0){throw 'DarkCuisineMerchant compilation failed'}
Get-FileHash -LiteralPath (Join-Path $PackagePath 'DarkCuisineMerchant.dll') -Algorithm SHA256

