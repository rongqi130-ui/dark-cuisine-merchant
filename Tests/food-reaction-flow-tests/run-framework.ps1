$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot)
$framework=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319'
$harmony=(Join-Path $env:DARK_CUISINE_MANAGED '0Harmony.dll')
dotnet 'C:/Program Files/dotnet/sdk/10.0.402/Roslyn/bincore/csc.dll' /noconfig /nologo /target:exe /nostdlib+ ('/out:'+(Join-Path $PSScriptRoot 'DialogueTests.exe')) ('/reference:'+(Join-Path $framework 'mscorlib.dll')) ('/reference:'+(Join-Path $framework 'System.dll')) ('/reference:'+(Join-Path $framework 'System.Core.dll')) ('/reference:'+$harmony) (Join-Path $workspace 'Source/DarkCuisineWatermelon.cs') (Join-Path $workspace 'Source/DarkCuisineFoodReactions.cs') (Join-Path $workspace 'Source/DarkCuisineCustomerFood.cs') (Join-Path $workspace 'Source/DarkCuisineClassification.cs') (Join-Path $workspace 'Source/DarkCuisineExperiments.cs') (Join-Path $PSScriptRoot 'LaboratoryMetadataSupport.cs') (Join-Path $PSScriptRoot 'Support.cs') (Join-Path $PSScriptRoot 'Program.cs') (Join-Path $workspace 'Source/DarkCuisineInvestigatorReading.cs') (Join-Path $PSScriptRoot 'InvestigatorReadingTests.cs') (Join-Path $PSScriptRoot 'FoodCases.cs') (Join-Path $PSScriptRoot 'LaboratoryReactionTests.cs')
if($LASTEXITCODE -ne 0){throw 'Dialogue test compilation failed'}
Copy-Item -LiteralPath $harmony -Destination (Join-Path $PSScriptRoot '0Harmony.dll') -Force
& (Join-Path $PSScriptRoot 'DialogueTests.exe')
if($LASTEXITCODE -ne 0){throw 'Dialogue test failed'}


