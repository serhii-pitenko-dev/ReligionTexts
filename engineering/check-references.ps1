# Checks the projects under backend/, frontend/ and tests/ against the tables below: which projects exist, their direct
# ProjectReference items, and the packages that Domain and Application must not have.
# Requires PowerShell 7 (pwsh). Reads the .csproj files as XML; needs no build.
# Prints one line per violation. Exit code 0: no violations, 1: violations or the check could not run.
# A new project is added to the table deliberately; a sixth production project needs an owner decision (D-085).
# The table lists what is allowed; a listed reference does not have to exist.
# Not checked here, the build fails without them: the "web" alias of the Api's reference to Web, and the contracts that
# Web compiles as linked files of Application (D-086).

$ErrorActionPreference = 'Stop'

$allowed = @{
    'ReligiousTexts.Domain'           = @()
    'ReligiousTexts.Application'      = @('ReligiousTexts.Domain')
    'ReligiousTexts.Infrastructure'   = @('ReligiousTexts.Application', 'ReligiousTexts.Domain')
    'ReligiousTexts.Api'              = @('ReligiousTexts.Application', 'ReligiousTexts.Infrastructure', 'ReligiousTexts.Web')
    'ReligiousTexts.Web'              = @()
    'ReligiousTexts.UnitTests'        = @('ReligiousTexts.Domain', 'ReligiousTexts.Application')
    'ReligiousTexts.IntegrationTests' = @('ReligiousTexts.Domain', 'ReligiousTexts.Application', 'ReligiousTexts.Infrastructure', 'ReligiousTexts.Api')
}

$required = @(
    'ReligiousTexts.Domain'
    'ReligiousTexts.Application'
    'ReligiousTexts.Infrastructure'
    'ReligiousTexts.Api'
    'ReligiousTexts.Web'
)

# Application uses the provider-independent EF Core only; the database provider belongs to Infrastructure (D-081).
$databaseProvider = '^(Npgsql|EFCore\.NamingConventions|Dapper|Microsoft\.Data\.|System\.Data\.|Microsoft\.EntityFrameworkCore\.(Relational|Design|Tools|SqlServer|Sqlite|InMemory|Cosmos))'

$root = Split-Path -Parent $PSScriptRoot
$folders = 'backend', 'frontend', 'tests' | ForEach-Object { Join-Path $root $_ }
$projects = Get-ChildItem -Path $folders -Recurse -File -Filter '*.csproj' | Sort-Object FullName

function Get-Items([xml]$xml, [string]$item) {
    foreach ($node in $xml.SelectNodes("//*[local-name()='$item']/@Include")) {
        # One Include can list several items separated by semicolons.
        $node.Value.Split(';', [StringSplitOptions]'RemoveEmptyEntries, TrimEntries')
    }
}

$violations = @(
    foreach ($name in $required) {
        if ($name -notin $projects.BaseName) {
            "${name}: required project is missing"
        }
    }

    foreach ($project in $projects) {
        $name = $project.BaseName
        if (-not $allowed.ContainsKey($name)) {
            "${name}: project is not in the allowed table"
            continue
        }

        $xml = [xml](Get-Content -LiteralPath $project.FullName -Raw)
        foreach ($path in Get-Items $xml 'ProjectReference') {
            $reference = [System.IO.Path]::GetFileNameWithoutExtension($path.Replace('\', '/'))
            if ($reference -notin $allowed[$name]) {
                "${name}: unexpected reference to $reference"
            }
        }

        foreach ($package in Get-Items $xml 'PackageReference') {
            if ($name -eq 'ReligiousTexts.Domain') {
                "${name}: must have no packages, found $package"
            }
            elseif ($name -eq 'ReligiousTexts.Application' -and $package -match $databaseProvider) {
                "${name}: must have no database provider, found $package"
            }
        }
    }
)

if ($violations) {
    $violations
    exit 1
}
exit 0
