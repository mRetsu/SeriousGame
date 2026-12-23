# Baut den Web-Playtest lokal und legt ihn auf den Branch web-build, den Render ausliefert.
#
#   powershell -ExecutionPolicy Bypass -File Tools\web\build_local.ps1             bauen und veroeffentlichen
#   powershell -ExecutionPolicy Bypass -File Tools\web\build_local.ps1 -NoPublish  nur bauen
#   powershell -ExecutionPolicy Bypass -File Tools\web\build_local.ps1 -NoPull     ohne neuen Stand von develop
#
# Braucht Unity in der Version des Projekts mit Web-Modul. Der Klon muss auf die Playtest-Kopie zeigen.
param([switch]$NoPublish, [switch]$NoPull)
$ErrorActionPreference = 'Stop'
Set-Location (Resolve-Path "$PSScriptRoot\..\..")
$total = [Diagnostics.Stopwatch]::StartNew()

function Invoke-Git {
    $out = & git @args
    if ($LASTEXITCODE -ne 0) { throw "git $($args[0]) ist fehlgeschlagen." }
    $out
}

if ((Invoke-Git remote get-url origin) -match 'Nirco420') { throw 'Dieser Klon zeigt auf das Team-Repo. Abbruch.' }
if (Invoke-Git status --porcelain --untracked-files=no) { throw 'Es gibt Aenderungen, die nicht committet sind. Erst committen oder verwerfen.' }
# Nach einem Abbruch bleibt die Sperrdatei liegen. Nur wenn Unity sie wirklich offen haelt, laesst sie sich nicht loeschen.
if (Test-Path Temp\UnityLockfile) {
    try { Remove-Item Temp\UnityLockfile -Force } catch { throw 'Das Projekt ist noch in Unity offen. Erst schliessen.' }
}
if (-not $NoPull) { Invoke-Git pull -q --ff-only origin develop }

# Stand von web-build vor dem Bau. Schreibt in der Zwischenzeit jemand anderes, wird nichts ueberschrieben.
$before = ((Invoke-Git ls-remote origin refs/heads/web-build) -split '\s')[0]
$version = (Select-String -Path ProjectSettings\ProjectVersion.txt -Pattern 'm_EditorVersion: (\S+)').Matches[0].Groups[1].Value
$unity = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
if (-not (Test-Path $unity)) { throw "Unity $version fehlt: $unity" }
$stamp = '{0:dd.MM.yyyy HH:mm} ({1})' -f (Get-Date), (Invoke-Git rev-parse --short=7 HEAD)

try {
    # Gleiche Regeln wie strip_editor_usings.py, hier ohne Python.
    $latin1 = [Text.Encoding]::GetEncoding(28591)
    $bom = $latin1.GetString([byte[]](0xEF, 0xBB, 0xBF))
    $using = "^(?:$bom)?\s*using\s+(UnityEditor|NUnit|Unity\.Android)\b[^;(]*;"
    foreach ($file in Get-ChildItem Assets\_Project -Recurse -Filter *.cs) {
        if ($file.FullName -match '\\(Editor|Tests)\\') { continue }
        $depth = 0; $removed = 0
        $kept = foreach ($line in [regex]::Split($latin1.GetString([IO.File]::ReadAllBytes($file.FullName)), '(?<=\n)')) {
            $word = $line.Trim()
            if ($word.StartsWith('#if')) { $depth++ } elseif ($word.StartsWith('#endif')) { $depth-- }
            if ($depth -eq 0 -and $line -cmatch $using) { $removed++ } else { $line }
        }
        if ($removed) {
            [IO.File]::WriteAllBytes($file.FullName, $latin1.GetBytes(-join $kept))
            Write-Host "$($file.Name): $removed Editor-Import(e) entfernt"
        }
    }

    New-Item -ItemType Directory -Force Logs | Out-Null
    $env:PLAYTEST_VERSION = $stamp
    Write-Host "Baue $stamp, Log in Logs\web-playtest.log"
    $p = Start-Process $unity -PassThru -ArgumentList '-batchmode', '-nographics', '-quit', '-projectPath', '.', '-buildTarget', 'WebGL',
        '-executeMethod', 'WebPlaytestBuild.Build', '-logFile', 'Logs\web-playtest.log'
    $null = $p.Handle
    $p.WaitForExit()
    if ($p.ExitCode -ne 0 -or -not (Test-Path Builds\web\index.html)) {
        Select-String -Path Logs\web-playtest.log -Pattern 'error CS|Error building|Build failed|Exception:|Shader error|No valid Unity' |
            Select-Object -ExpandProperty Line -Unique | Select-Object -First 40 | Write-Host
        throw "Unity-Build fehlgeschlagen (Code $($p.ExitCode))."
    }
}
finally {
    # Der Baum war vor dem Bau sauber, zurueckgesetzt wird also nur, was dieser Lauf geaendert hat.
    & git checkout -q -- .
}

Copy-Item Tools\web\render.yaml Builds\web\render.yaml
New-Item -ItemType File -Force Builds\web\.nojekyll | Out-Null
Write-Host ('Build fertig nach {0:mm\:ss} Minuten: Builds\web' -f $total.Elapsed)
if ($NoPublish) { return }

# Ein einzelner Commit ohne Vorgeschichte, damit das Repo durch die Builds nicht waechst.
$env:GIT_INDEX_FILE = Join-Path (Get-Location) '.git\web-build.index'
try {
    Remove-Item $env:GIT_INDEX_FILE -ErrorAction SilentlyContinue
    Invoke-Git -c core.autocrlf=false -c core.safecrlf=false --work-tree=Builds/web add -A -f .
    $tree = Invoke-Git write-tree
}
finally {
    Remove-Item $env:GIT_INDEX_FILE -ErrorAction SilentlyContinue
    Remove-Item Env:GIT_INDEX_FILE
}
$commit = Invoke-Git commit-tree $tree -m "Web-Playtest $stamp"
Invoke-Git push -q "--force-with-lease=refs/heads/web-build:$before" origin "${commit}:refs/heads/web-build"
Write-Host ('Veroeffentlicht nach {0:mm\:ss} Minuten: {1}' -f $total.Elapsed, $stamp)
