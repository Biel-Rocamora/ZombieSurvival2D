param(
    [ValidateSet('All', 'Windows', 'Web')]
    [string]$Target = 'All'
)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$languageUnity = 'C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe'
if (-not (Test-Path -LiteralPath $languageUnity)) { throw "No se encuentra Unity: $languageUnity" }
New-Item -ItemType Directory -Force -Path 'Logs' | Out-Null

$languageProjectLock = Join-Path $PSScriptRoot 'Temp\UnityLockfile'
function Test-LanguageProjectAvailable {
    if (-not (Test-Path -LiteralPath $languageProjectLock)) { return }
    try {
        $languageProbe = [System.IO.File]::Open($languageProjectLock, [System.IO.FileMode]::Open, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
        $languageProbe.Dispose()
    } catch {
        throw 'El proyecto esta abierto en otra instancia de Unity o sigue compilando. Espera a que termine la primera compilacion, o cierra el editor si lo abriste manualmente. No borres UnityLockfile.'
    }
}
Test-LanguageProjectAvailable
New-Item -ItemType Directory -Force -Path 'Builds' | Out-Null
try {
    $languageScriptLock = [System.IO.File]::Open((Join-Path $PSScriptRoot 'Builds\.language-build.lock'), [System.IO.FileMode]::OpenOrCreate, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
} catch { throw 'Ya hay otro Build-Idiomas.ps1 en ejecucion. Espera a que termine.' }
try {
foreach ($languageBuild in @(
    @{ Name = 'Windows'; Target = 'Win64'; Method = 'BuildWindows'; Log = 'language-windows-build'; Zip = 'Builds\ZombieSurvival2D-Online-Windows.zip' },
    @{ Name = 'Web'; Target = 'WebGL'; Method = 'BuildWeb'; Log = 'language-web-build'; Zip = 'Builds\ZombieSurvival2D-Web-itch.zip' }
) | Where-Object { $Target -eq 'All' -or $_.Name -eq $Target }) {
    Test-LanguageProjectAvailable
    $languageLog = Join-Path $PSScriptRoot ('Logs\' + $languageBuild.Log + '-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.log')
    $languageArguments = '-batchmode -quit -buildTarget ' + $languageBuild.Target + ' -projectPath "' + $PSScriptRoot + '" -executeMethod ZombieSurvival.Editor.LanguageValidation.' + $languageBuild.Method + ' -logFile "' + $languageLog + '"'
    Write-Host ('Validando idiomas y compilando ' + $languageBuild.Target + '...')
    Write-Host ('Registro: ' + $languageLog)
    Write-Host ('La consola no muestra el progreso interno de Unity. Puedes consultarlo desde otra ventana con: Get-Content -LiteralPath "' + $languageLog + '" -Tail 15 -Wait')
    $languageStarted = Get-Date
    $languageProcess = Start-Process -FilePath $languageUnity -ArgumentList $languageArguments -WindowStyle Hidden -PassThru -Wait
    if ($languageProcess.ExitCode -ne 0) {
        Get-Content -LiteralPath $languageLog -Tail 18
        throw ('Unity ha fallado (' + $languageProcess.ExitCode + '). Consulta ' + $languageLog + '. El codigo de salida por si solo no identifica la causa.')
    }
    $languageArchive = Get-Item -LiteralPath $languageBuild.Zip
    if ($languageArchive.LastWriteTime -lt $languageStarted) { throw ('El ZIP no se ha actualizado: ' + $languageArchive.FullName) }
    Write-Host ('ZIP actualizado: ' + $languageArchive.FullName)
    Get-FileHash -LiteralPath $languageArchive.FullName -Algorithm SHA256
}
Write-Host ('Compilacion completada: ' + $Target + '. La version publica de itch.io se actualiza por separado.')
} finally { $languageScriptLock.Dispose() }
