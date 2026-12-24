# Preflight checks for the architect workflow. Prints one line per check: OK / WARN / FAIL.
# Requires PowerShell 7 (pwsh).
# stages/preflight.md says what to do with each result. Exit code: 0 no FAIL, 2 at least one FAIL, 1 the script itself failed (also PowerShell's own code for an unhandled error).
# Does not look at the running site or its database, and starts nothing.

$ErrorActionPreference = 'Continue'
$script:failed = $false
trap { Write-Output "preflight: script error: $_"; exit 1 }

function Write-Check([string]$name, [string]$result, [string]$detail) {
    if ($result -eq 'FAIL') { $script:failed = $true }
    Write-Output ("{0}: {1}{2}" -f $name, $result, $(if ($detail) { " ($detail)" } else { '' }))
}

$root = git rev-parse --show-toplevel 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Check 'git' 'FAIL' 'not a git repository'
    exit 2
}
Set-Location -LiteralPath $root

# git
$changes = git status --porcelain
if ($LASTEXITCODE -ne 0) { Write-Check 'git' 'FAIL' 'git status failed' }
elseif ($changes) { Write-Check 'git' 'FAIL' 'uncommitted changes' }
else { Write-Check 'git' 'OK' ('branch ' + (git rev-parse --abbrev-ref HEAD)) }

# spec: approved on main, and the same version on this feature branch
$branch = git rev-parse --abbrev-ref HEAD
if ($branch -notmatch '^feature/(\d{4}-.+)$') { Write-Check 'spec' 'FAIL' "branch $branch is not a feature branch" }
else {
    $spec = "specs/$($Matches[1])/spec.md"
    $onMain = git show "main:$spec" 2>$null
    if ($LASTEXITCODE -ne 0) { Write-Check 'spec' 'FAIL' "$spec is not on main" }
    elseif (-not (@($onMain | Select-Object -First 20) -match '^\s*status:\s*["'']?approved\b')) { Write-Check 'spec' 'FAIL' "$spec is not approved on main" }
    else {
        git diff --quiet main HEAD -- $spec
        if ($LASTEXITCODE -eq 0) { Write-Check 'spec' 'OK' 'approved, same as on main' }
        else { Write-Check 'spec' 'FAIL' "$spec differs from main" }
    }
}

# sdk: `dotnet --version` fails when no installed SDK satisfies global.json
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Check 'sdk' 'FAIL' 'dotnet not found'
    exit 2
}
$sdk = (dotnet --version 2>&1 | Out-String).Trim()
if ($LASTEXITCODE -eq 0) { Write-Check 'sdk' 'OK' $sdk } else { Write-Check 'sdk' 'FAIL' $sdk }

# docker: the integration tests start their own containers
$dockerOk = $false
if (Get-Command docker -ErrorAction SilentlyContinue) {
    docker info --format '{{.ServerVersion}}' *> $null
    $dockerOk = $LASTEXITCODE -eq 0
}
if ($dockerOk) { Write-Check 'docker' 'OK' '' } else { Write-Check 'docker' 'FAIL' 'daemon not reachable' }

# web access (for research)
try {
    $null = Invoke-WebRequest -Uri 'https://learn.microsoft.com' -Method Head -TimeoutSec 10
    Write-Check 'web' 'OK' ''
} catch { Write-Check 'web' 'WARN' 'no internet access' }

# build
$solution = Get-ChildItem -Path (Join-Path $root '*') -File -Include *.sln, *.slnx | Select-Object -First 1
$buildOk = $false
if (-not $solution) { Write-Check 'build' 'FAIL' 'no solution' }
else {
    dotnet build $solution.FullName -nologo -v q *> $null
    $buildOk = $LASTEXITCODE -eq 0
    if ($buildOk) { Write-Check 'build' 'OK' $solution.Name } else { Write-Check 'build' 'FAIL' "$($solution.Name) does not build" }
}

# references (needs no build)
$checker = Join-Path $root 'engineering/check-references.ps1'
if (-not (Test-Path -LiteralPath $checker)) { Write-Check 'references' 'FAIL' 'no reference checker' }
else {
    $refOut = (pwsh -NoProfile -File $checker 2>&1 | Out-String).Trim()
    if ($LASTEXITCODE -eq 0) { Write-Check 'references' 'OK' '' }
    else { Write-Check 'references' 'FAIL' (($refOut -split '\r?\n') -join '; ') }
}

# unit-tests baseline: tests/**/*.UnitTests.csproj only
$unitProjects = @(Get-ChildItem -Path (Join-Path $root 'tests') -Recurse -Filter '*.UnitTests.csproj' -ErrorAction SilentlyContinue)
if (-not $unitProjects) { Write-Check 'unit-tests' 'FAIL' 'no unit test projects' }
elseif (-not $buildOk) { Write-Check 'unit-tests' 'FAIL' 'not run: build failed' }
else {
    $total = 0; $problems = @()
    foreach ($p in $unitProjects) {
        $out = dotnet test --project $p.FullName --no-build 2>&1 | Out-String
        $code = $LASTEXITCODE
        $m = [regex]::Matches($out, '(?im)^\s*total:\s*(\d+)')
        $count = if ($m.Count -gt 0) { [int]$m[$m.Count - 1].Groups[1].Value } else { 0 }
        $total += $count
        if ($code -ne 0) {
            $problems += "$($p.BaseName): exit code $code"
            $out -split '\r?\n' | Where-Object { $_ -match '^\s*failed\s+\S' } | Select-Object -First 20 | ForEach-Object { $problems += $_.Trim() }
        }
        elseif ($count -eq 0) { $problems += "$($p.BaseName): no tests counted" }
    }
    if ($problems) { Write-Check 'unit-tests' 'FAIL' ($problems -join '; ') }
    else { Write-Check 'unit-tests' 'OK' "baseline green: $total tests in $($unitProjects.Count) project(s)" }
}

exit ($script:failed ? 2 : 0)
