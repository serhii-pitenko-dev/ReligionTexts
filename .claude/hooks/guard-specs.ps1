# PreToolUse (Edit|Write|MultiEdit): block changes to an approved specs/<feature>/spec.md.
# Requires PowerShell 7 (pwsh).
# A spec is approved when its front matter contains "status: approved".
# Exit 2 blocks the tool call; stderr is returned to the model. An error in this script also blocks.

$ErrorActionPreference = 'Stop'
trap { [Console]::Error.WriteLine("guard-specs failed, the edit is blocked: $_"); exit 2 }

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$path = $payload.tool_input.file_path
if (-not $path) { exit 0 }

# Resolve relative paths and ".." segments before matching.
$base = if ($payload.cwd) { $payload.cwd } else { (Get-Location).Path }
$path = [System.IO.Path]::GetFullPath($path, $base)
$normalized = $path -replace '\\', '/'
if ($normalized -notmatch '/specs/[^/]+/spec\.md$') { exit 0 }
if (-not (Test-Path -LiteralPath $path)) { exit 0 }

$head = Get-Content -LiteralPath $path -TotalCount 20 -Encoding UTF8
if ($head -match '^\s*status:\s*["'']?approved\b') {
    [Console]::Error.WriteLine("Blocked: $path is approved and read-only. Do not change the spec to fit the code. If a requirement is wrong or unclear, stop and report it; the user decides whether to reopen the spec (set status back to draft).")
    exit 2
}
exit 0
