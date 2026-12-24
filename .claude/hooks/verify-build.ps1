# SubagentStop (implementer): run dotnet build, the project reference checker (engineering/check-references.ps1) and the unit tests (tests/**/*.UnitTests.csproj, the same set as the preflight baseline).
# Requires PowerShell 7 (pwsh).
# Red: a JSON block decision on stdout keeps the implementer running and returns the errors to it. Not exit 2: Claude Code
# ignores exit 2 of a SubagentStop hook when stderr contains "No such file" or "can't open", which build output can contain.
# A missing solution, checker or unit test project, no discovered test and an error of this script count as red.
# stop_hook_active is not used to skip: it is already true on the second stop, which would let a red build through.
# Failures are counted per implementer run (agent_id). After $MaxBlocks of them the hook lets it stop, with a visible
# "STILL RED" message. .review/verify-build.failed exists from the start of a check until a check is green, so a red
# result, a crash and a timeout stay marked; the architect runs the checks itself (stages/implement.md).
# Integration tests are not run here: they need Docker and belong to the tester.

$ErrorActionPreference = 'Stop'
$MaxBlocks = 3

function Stop-Red([string]$what, [string]$details) {
    $blocks = if ($script:counterFile -and (Test-Path -LiteralPath $script:counterFile)) { [int](Get-Content -LiteralPath $script:counterFile -Raw) } else { 0 }
    if ($script:marker) { Set-Content -LiteralPath $script:marker -Value "RED: $what" }
    if ($blocks -ge $MaxBlocks) {
        # A resumed implementer gets its checks again; the marker stays.
        Remove-Item -LiteralPath $script:counterFile -ErrorAction SilentlyContinue
        @{ systemMessage = "verify-build: STILL RED after $MaxBlocks returned checks ($what). The implementer was allowed to stop, the round is failed." } | ConvertTo-Json -Compress
        exit 0
    }
    if ($script:counterFile) { Set-Content -LiteralPath $script:counterFile -Value ($blocks + 1) }
    $tail = ($details -split '\r?\n' | Select-Object -Last 60) -join "`n"
    if ($tail.Length -gt 8000) { $tail = $tail.Substring($tail.Length - 8000) }
    @{ decision = 'block'; reason = "verify-build: $what (check $($blocks + 1) of $MaxBlocks). Fix it before reporting done. If you cannot, begin your report with BUILD RED.`n$tail" } | ConvertTo-Json -Compress
    exit 0
}

trap { Stop-Red "the hook itself failed: $_" $_.ScriptStackTrace }

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
if ($payload.agent_type -and $payload.agent_type -ne 'implementer') { exit 0 }

$runId = if ($payload.agent_id) { $payload.agent_id } else { $payload.session_id }
$counterDir = Join-Path ([System.IO.Path]::GetTempPath()) 'claude-verify-build'
New-Item -ItemType Directory -Force -Path $counterDir | Out-Null
$counterFile = Join-Path $counterDir (("$runId" -replace '[^\w-]', '_') + '.count')

$root = if ($env:CLAUDE_PROJECT_DIR) { $env:CLAUDE_PROJECT_DIR } else { $payload.cwd }
Set-Location -LiteralPath $root
New-Item -ItemType Directory -Force -Path (Join-Path $root '.review') | Out-Null
$marker = Join-Path $root '.review/verify-build.failed'
Set-Content -LiteralPath $marker -Value 'RED: the check did not finish'

function Invoke-Step([string]$name, [string]$command, [string[]]$arguments) {
    $output = & $command @arguments 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) { Stop-Red "'$name' failed with exit code $LASTEXITCODE" $output }
}

$solutions = @(Get-ChildItem -Path (Join-Path $root '*') -File -Include *.sln, *.slnx)
if ($solutions.Count -ne 1) { Stop-Red "expected one solution in the repository root, found $($solutions.Count)" '' }
$checker = Join-Path $root 'engineering/check-references.ps1'
if (-not (Test-Path -LiteralPath $checker)) { Stop-Red 'engineering/check-references.ps1 is missing' '' }
$unitProjects = @(Get-ChildItem -Path (Join-Path $root 'tests') -Recurse -Filter '*.UnitTests.csproj' -ErrorAction SilentlyContinue)
if (-not $unitProjects) { Stop-Red 'no unit test project (tests/**/*.UnitTests.csproj)' '' }

Invoke-Step 'dotnet build' 'dotnet' @('build', $solutions[0].FullName, '-nologo', '-v', 'q')
Invoke-Step 'check-references' 'pwsh' @('-NoProfile', '-File', $checker)
foreach ($p in $unitProjects) {
    # Exit code 8: no test was discovered.
    Invoke-Step "dotnet test $($p.BaseName)" 'dotnet' @('test', '--project', $p.FullName, '--no-build')
}

Remove-Item -LiteralPath $counterFile, $marker -ErrorAction SilentlyContinue
exit 0
