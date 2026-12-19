# DDJ-SX Fix und Mapping fuer Rekordbox 7
# Stellt die mitgelieferte Rekordbox-Abbildung wieder her.
# Treiber und Firmware werden nur von den offiziellen Pioneer-Seiten geoeffnet.

param(
    [switch]$SkipDriverPrompt,
    [switch]$SkipFirmwarePrompt
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$Log = Join-Path $Root "setup-log.txt"
$DriverPage = "https://support.alphatheta.com/en-US/articles/22976875955609?product=4416570097177"
$FirmwarePage = "https://support.alphatheta.com/en-US/articles/22976696032025"
$InstagramPage = "https://www.instagram.com/ravescanner/"
$Author = "Daniel Airich"

function Write-Log([string]$Text) {
    $line = "{0} {1}" -f (Get-Date -Format "yyyy-MM-dd HH:mm:ss"), $Text
    Add-Content -Path $Log -Value $line -Encoding UTF8
    Write-Host $Text
}

function Test-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($id)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Find-Rekordbox {
    $candidates = @(
        "C:\Program Files\rekordbox\rekordbox 7.3.0\rekordbox.exe",
        "C:\Program Files\Pioneer\rekordbox 7\rekordbox.exe"
    )
    foreach ($path in $candidates) {
        if (Test-Path $path) { return $path }
    }
    $found = Get-ChildItem "C:\Program Files\rekordbox" -Recurse -Filter "rekordbox.exe" -ErrorAction SilentlyContinue |
        Select-Object -First 1
    if ($found) { return $found.FullName }
    return $null
}

function Find-FactoryMapping([string]$RekordboxExe, [string]$Name) {
    $roots = @()
    if ($RekordboxExe) {
        $roots += (Split-Path -Parent $RekordboxExe)
    }
    $roots += "C:\Program Files\rekordbox\rekordbox 7.3.0"
    foreach ($root in $roots) {
        $path = Join-Path $root "MidiMappings\$Name"
        if (Test-Path $path) { return $path }
    }
    $found = Get-ChildItem "C:\Program Files\rekordbox" -Recurse -Filter $Name -ErrorAction SilentlyContinue |
        Select-Object -First 1
    if ($found) { return $found.FullName }
    return $null
}

function Test-DriverInstalled {
    $asio = Get-ItemProperty "HKLM:\SOFTWARE\ASIO\Pioneer DDJ_SX ASIO" -ErrorAction SilentlyContinue
    $device = Get-PnpDevice -PresentOnly -ErrorAction SilentlyContinue |
        Where-Object { $_.FriendlyName -eq "PIONEER DDJ-SX" -and $_.Status -eq "OK" }
    return [bool]($asio -or $device)
}

Write-Host ""
Write-Host "DDJ-SX Fix und Mapping fuer Rekordbox"
Write-Host "====================================="
Write-Host "By $Author"
Write-Host "Instagram: @ravescanner"
Write-Host $InstagramPage
Write-Host "Treiber: $DriverPage"
Write-Host "Firmware: $FirmwarePage"
Write-Host ""

if (-not (Test-Admin)) {
    Write-Host "Setup startet mit Administratorrechten neu."
    $argList = "-NoProfile -ExecutionPolicy Bypass -File `"$($MyInvocation.MyCommand.Path)`""
    if ($SkipDriverPrompt) { $argList += " -SkipDriverPrompt" }
    if ($SkipFirmwarePrompt) { $argList += " -SkipFirmwarePrompt" }
    Start-Process powershell.exe -Verb RunAs -ArgumentList $argList | Out-Null
    exit 0
}

Write-Log "Setup gestartet"

$rb = Find-Rekordbox
if (-not $rb) {
    throw "Rekordbox 7 wurde nicht gefunden. Bitte Rekordbox zuerst installieren."
}
Write-Log "Rekordbox gefunden: $rb"

$mapSrc = Find-FactoryMapping $rb "PIONEER DDJ-SX.midi.csv"
$mapSrc2 = Find-FactoryMapping $rb "PIONEER DDJ-SX 2IN2OUT.midi.csv"
if (-not $mapSrc) {
    throw "Die Rekordbox-Abbildung PIONEER DDJ-SX.midi.csv wurde nicht gefunden."
}
Write-Log "Werksabbildung: $mapSrc"

if ($SkipDriverPrompt) {
    Write-Log "Treiberpruefung uebersprungen"
} elseif (Test-DriverInstalled) {
    Write-Log "DDJ-SX Treiber ist vorhanden"
} else {
    Write-Log "DDJ-SX Treiber fehlt"
    Write-Host "Der offizielle Windows-Treiber 1.100 fehlt."
    Write-Host "Die Pioneer-Seite wird geoeffnet. Treiber laden, entpacken und installieren."
    Start-Process $DriverPage
    Read-Host "Enter druecken, wenn der Treiber installiert ist"
}

$mapDir = Join-Path $env:APPDATA "Pioneer\rekordbox6\MidiMappings"
New-Item -ItemType Directory -Force -Path $mapDir | Out-Null
$mapDst = Join-Path $mapDir "PIONEER DDJ-SX.midi.csv"
if (Test-Path $mapDst) {
    $backup = Join-Path $mapDir ("PIONEER DDJ-SX.midi.csv.bak-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
    Copy-Item $mapDst $backup -Force
    Write-Log "Alte Abbildung gesichert: $backup"
}
Copy-Item $mapSrc $mapDst -Force
if ($mapSrc2) {
    Copy-Item $mapSrc2 (Join-Path $mapDir "PIONEER DDJ-SX 2IN2OUT.midi.csv") -Force
}
$bytes = (Get-Item $mapDst).Length
Write-Log "Abbildung geschrieben: $mapDst ($bytes Bytes)"
if ($bytes -lt 1000) {
    throw "Abbildung ist zu klein. Setup abgebrochen."
}

if (-not $SkipFirmwarePrompt) {
    Write-Host ""
    Write-Host "Firmware: Der letzte offizielle Stand ist 1.07."
    Write-Host "Ein Update ist nur noetig, wenn das Geraet aelter als 1.07 ist."
    Write-Host "Update-Modus: USB trennen, linkes SHIFT+SYNC halten, einschalten."
    $answer = Read-Host "Offizielle Firmware-Seite jetzt oeffnen? (j/N)"
    if ($answer -match "^[jJyY]") {
        Start-Process $FirmwarePage
        Write-Log "Firmware-Seite geoeffnet"
    } else {
        Write-Log "Firmware-Seite nicht geoeffnet"
    }
}

Write-Host ""
Write-Host "Einrichtung fertig."
Write-Host "1. Rekordbox mit Core, Creative oder Professional oeffnen und diesen Computer aktivieren."
Write-Host "2. PERFORMANCE waehlen."
Write-Host "3. Audio auf Pioneer DDJ_SX ASIO stellen."
Write-Host "4. KEY LOCK am linken Deck muss fuer Rekordbox leuchten."
Write-Host "5. Rekordbox neu starten und PLAY auf Deck 1 druecken."
Write-Host ""
Write-Host "By $Author"
Write-Host "Instagram: @ravescanner"
Write-Host $InstagramPage
$openInstagram = Read-Host "Instagram jetzt oeffnen? (j/N)"
if ($openInstagram -match "^[jJyY]") {
    Start-Process $InstagramPage
}
Write-Log "Setup beendet"
Read-Host "Enter zum Schliessen"
