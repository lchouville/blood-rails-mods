# Installe BepInEx (IL2CPP) + les mods de la partie dans The Blood Rails. Relancer = mettre a jour les mods.
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$Bepinex = 'https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip'
$Repo    = 'https://github.com/lchouville/blood-rails-mods/archive/refs/heads/main.zip'

$default = 'C:\Program Files (x86)\Steam\steamapps\common\Blood Rails'
$game = Read-Host "Chemin du dossier du jeu (Entree = $default)"
if (-not $game) { $game = $default }
$game = $game.Trim('"')
if (-not (Test-Path (Join-Path $game 'The Blood Rails.exe'))) {
    Write-Host "'The Blood Rails.exe' introuvable dans $game. Steam > clic droit sur le jeu > Gerer > Parcourir les fichiers locaux, puis copier le chemin." -ForegroundColor Red
    exit 1
}
if (Get-Process 'The Blood Rails' -ErrorAction SilentlyContinue) {
    Write-Host 'Fermez le jeu puis relancez.' -ForegroundColor Red; exit 1
}

$tmp = Join-Path $env:TEMP 'brmods'
Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
New-Item $tmp -ItemType Directory | Out-Null

if (-not (Test-Path (Join-Path $game 'BepInEx\core'))) {
    Write-Host 'Installation de BepInEx...'
    Invoke-WebRequest $Bepinex -OutFile "$tmp\bepinex.zip"
    Expand-Archive "$tmp\bepinex.zip" -DestinationPath $game -Force
} else { Write-Host 'BepInEx deja installe.' }

Write-Host 'Telechargement des mods...'
Invoke-WebRequest $Repo -OutFile "$tmp\mods.zip"
Expand-Archive "$tmp\mods.zip" -DestinationPath $tmp -Force
$src = Get-ChildItem $tmp -Directory | Where-Object Name -like 'blood-rails-mods*' | Select-Object -First 1
foreach ($d in 'plugins','config') {
    $to = Join-Path $game "BepInEx\$d"
    New-Item $to -ItemType Directory -Force | Out-Null
    Copy-Item "$($src.FullName)\$d\*" $to -Recurse -Force
}
# DLL Cpp2IL recentes : be.794 ne lit pas les metadonnees v111 du jeu
Copy-Item "$($src.FullName)\bepinex-core-fix\*.dll" (Join-Path $game 'BepInEx\core') -Force
Remove-Item $tmp -Recurse -Force
Write-Host "`nTermine. Le PREMIER lancement du jeu est long (plusieurs minutes, ecran noir possible) : BepInEx prepare les mods. Ne pas le fermer." -ForegroundColor Green
