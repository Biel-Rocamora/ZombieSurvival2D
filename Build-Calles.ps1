$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$streetUnity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
if (-not (Test-Path -LiteralPath $streetUnity)) { throw "No se encuentra Unity: $streetUnity" }
New-Item -ItemType Directory -Force -Path 'Logs' | Out-Null
$streetLog = Join-Path $PSScriptRoot 'Logs\street-build.log'
Write-Host 'Cierra este proyecto en Unity antes de continuar. La compilacion puede tardar varios minutos.'
$streetArguments = '-batchmode -quit -projectPath "' + $PSScriptRoot + '" -executeMethod ZombieSurvival.Editor.StreetReleaseBuild.Build -logFile "' + $streetLog + '"'
$streetBuild = Start-Process -FilePath $streetUnity -ArgumentList $streetArguments -WindowStyle Hidden -PassThru -Wait
if ($streetBuild.ExitCode -ne 0) { throw "Unity no pudo compilar. Consulta $streetLog" }
$streetZip = Join-Path $PSScriptRoot 'Builds\ZombieSurvival2D-Calles-Mejoradas-LAN.zip'
if (-not (Test-Path -LiteralPath $streetZip)) { throw "No se ha generado el ZIP. Consulta $streetLog" }
Write-Host "Build lista: $streetZip"
