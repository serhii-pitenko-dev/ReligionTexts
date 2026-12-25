<#
.SYNOPSIS
    Smoke, coverage and source-fidelity check of a running ReligiousTexts stack (M04 blueprint section 12.1, step 8).

.DESCRIPTION
    Talks to the running API anonymously, as the Reader does, and checks health, the text-version catalogue, the
    tradition catalogue (M07-A: traditions, the work's tradition, localized names and their fallback), provenance,
    rights exposure, the collections (M07-B: the curated collection, its member, the work's collections, localized
    names and their fallback) and error responses. It then reads every published verse of John through the paged reader
    endpoint and compares it, character for character, with an independent extraction from the stored source package: an
    XML DOM walk over the package's USFX file that shares no code with the import adapter.

    The tradition checks expect the curated catalogue to be recorded ('catalogue traditions', then 'catalogue
    associations' after the import), and the collection checks expect 'catalogue collections' after the import, as
    backend/README describes.

    With -Import it also runs the import command once more through Docker Compose and expects "Unchanged" with the
    same revision (repeat imports create nothing; the import adds one import run). The Compose call uses -ComposeProject,
    -ComposeFile and -EnvFile, so an isolated stack's own files, image, password and source store are used; without
    them it uses backend/docker-compose.yml and backend/.env, the live stack's files. Everything else is read-only.

    With -Performance (INF-16; M10, Bridge run 20261129-001) it also measures warm latency, one request at a time: the
    reader page of every readable version (first, middle and last division, as the Reader asks for it) and a fixed set
    of lexical searches (exact, phrase and full text, with scopes, language filters, the preferred language and deep
    pages, across the initial corpus' languages, Ancient Greek witness transcriptions included). Each request is sent
    -PerformanceWarmup times unmeasured (cold start excluded), then -PerformanceRounds times measured, round-robin; the
    time is the client's wall time from the request to the last byte. It checks the p95 of the reader pages against
    -ReaderP95Ms (default 500) and the p95 of the lexical searches against -LexicalP95Ms (default 1500), and that every
    lexical search answers Ok (a stack whose sources allow no text search indexing cannot meet the lexical criterion,
    and the check says so).

    Windows PowerShell 5.1 or PowerShell 7. Exit code 0 when every check passes, 1 otherwise.

.EXAMPLE
    ./scripts/smoke.ps1
    ./scripts/smoke.ps1 -Import
    ./scripts/smoke.ps1 -BaseUrl http://127.0.0.1:18080 -ComposeProject religiontexts-verify -SourceFilesRoot D:\scratch\files `
        -ComposeFile backend\docker-compose.yml, D:\scratch\verify.override.yml -EnvFile D:\scratch\verify.env -Import
    ./scripts/smoke.ps1 -BaseUrl http://127.0.0.1:18697 -SourceFilesRoot D:\scratch\store -Performance
#>
param(
    [string]$BaseUrl = 'http://127.0.0.1:8080',
    [string]$SourceFilesRoot = (Join-Path $PSScriptRoot '..\data\source-files'),
    [string]$ComposeProject = 'religiontexts',
    [string[]]$ComposeFile = @((Join-Path $PSScriptRoot '..\backend\docker-compose.yml')),
    [string]$EnvFile = '',
    [string]$TextVersion = 'synodal-john',
    [string]$BookCode = 'JHN',
    [string]$ImportProfile = 'ebible-russyn-john',
    [string]$WorkKey = 'john',
    [string]$TraditionKey = 'christianity',
    [string]$CollectionKey = 'new-testament',
    [string]$SchemeKey = 'nt-verse',
    [switch]$Import,
    [switch]$Performance,
    [int]$PerformanceWarmup = 5,
    [int]$PerformanceRounds = 20,
    [double]$ReaderP95Ms = 500,
    [double]$LexicalP95Ms = 1500
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3
Add-Type -AssemblyName System.Net.Http, System.IO.Compression, System.IO.Compression.FileSystem

$results = New-Object System.Collections.Generic.List[object]
function Check([string]$Name, [bool]$Ok, [string]$Detail = '') {
    $results.Add([pscustomobject]@{ Ok = $Ok; Name = $Name; Detail = $Detail })
    $mark = if ($Ok) { 'PASS' } else { 'FAIL' }
    if ($Detail) { Write-Host "$mark  $Name  [$Detail]" } else { Write-Host "$mark  $Name" }
}

$http = New-Object System.Net.Http.HttpClient
$http.Timeout = [TimeSpan]::FromSeconds(30)
function Get-Api([string]$Path) {
    $response = $http.GetAsync("$($BaseUrl.TrimEnd('/'))$Path").GetAwaiter().GetResult()
    $bytes = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
    $body = [Text.Encoding]::UTF8.GetString($bytes)
    $json = $null
    if ($response.Content.Headers.ContentType -and $response.Content.Headers.ContentType.MediaType -like '*json') {
        $json = $body | ConvertFrom-Json
    }
    [pscustomobject]@{ Status = [int]$response.StatusCode; Json = $json; Body = $body }
}

# ---------------------------------------------------------------- health and catalogue
$live = Get-Api '/health/live'
Check 'health: /health/live answers 200' ($live.Status -eq 200) $live.Status
$ready = Get-Api '/health/ready'
Check 'health: /health/ready answers 200 Healthy (database reachable, no pending migrations)' ($ready.Status -eq 200 -and $ready.Json.status -eq 'Healthy') "$($ready.Status) $($ready.Body)"

# The Api serves the Blazor app: its shell, the boot script and the shell again for a deep link (client-side route).
$shell = Get-Api '/'
Check 'web: / serves the app shell' ($shell.Status -eq 200 -and $shell.Body -like '*_framework/blazor.webassembly.js*') $shell.Status
$boot = $http.GetAsync("$($BaseUrl.TrimEnd('/'))/_framework/blazor.webassembly.js").GetAwaiter().GetResult()
Check 'web: _framework/blazor.webassembly.js is served' ([int]$boot.StatusCode -eq 200 -and "$($boot.Content.Headers.ContentType)" -like '*javascript*') "$([int]$boot.StatusCode) $($boot.Content.Headers.ContentType)"
$deepLink = Get-Api "/read/$TextVersion/3?page=2"
Check 'web: a deep link serves the app shell' ($deepLink.Status -eq 200 -and $deepLink.Body -like '*_framework/blazor.webassembly.js*') $deepLink.Status

$catalogue = Get-Api '/api/text-versions?lang=en'
$summary = @($catalogue.Json | Where-Object { $_.key -eq $TextVersion })
Check "catalogue: lists $TextVersion" ($catalogue.Status -eq 200 -and $summary.Count -eq 1) "$($catalogue.Status), $(@($catalogue.Json).Count) text version(s)"

$details = Get-Api "/api/text-versions/${TextVersion}?lang=en"
Check 'details: answers 200' ($details.Status -eq 200) $details.Status
$d = $details.Json
$p = $d.provenance
$allowed = @($p.uses | Where-Object { $_.allowed } | ForEach-Object { $_.use }) -join ','
# D-103: LocalStorage and PrivateReading. D-117 (M10, 2026-11-29) adds LexicalIndexing for the local index once its curated
# authorization is recorded. D-121 (M11, 2026-12-08) adds Embeddings for the four Russian Synodal Gospel revisions once
# its curated authorization is recorded (an isolated M11 stand; not live until a release is authorized). No other use (AI
# processing, redistribution) is authorized, so none may be allowed.
Check 'rights: LocalStorage and PrivateReading are allowed; beyond them only LexicalIndexing (D-117) and Embeddings (D-121), no other use' ($allowed -in @('LocalStorage,PrivateReading', 'LocalStorage,PrivateReading,LexicalIndexing', 'LocalStorage,PrivateReading,LexicalIndexing,Embeddings')) $allowed
Check 'details: translation of a ru text with basis Unknown' ($d.summary.kind -eq 'Translation' -and $d.summary.language -eq 'ru' -and $d.translationBasis.kind -eq 'Unknown') "$($d.summary.kind) $($d.summary.language) $($d.translationBasis.kind)"

# ---------------------------------------------------------------- error responses
foreach ($case in @(
        @('/api/text-versions/no-such-text', 404),
        @("/api/text-versions/$TextVersion/reader?division=22", 404),
        @('/api/no-such-endpoint', 404),
        @("/api/text-versions/$TextVersion/reader?division=1&size=0", 400),
        @("/api/text-versions/$TextVersion/reader?division=1&size=101", 400),
        @("/api/text-versions/$TextVersion/reader?division=abc", 400),
        @('/api/text-versions?lang=de', 400))) {
    $r = Get-Api $case[0]
    Check "errors: $($case[0]) answers $($case[1]) problem details" ($r.Status -eq $case[1] -and $r.Body -like '*"status":*') $r.Status
}

# ---------------------------------------------------------------- tradition catalogue (M07-A)
# The names are the owner-approved catalogue records (Curation/Library/catalogue.json); every one is editorial. The
# Cyrillic names are written as \u escapes, so this file stays ASCII for Windows PowerShell 5.1.
$buddhismCyrillic = [regex]::Unescape('\u0411\u0443\u0434\u0434\u0438\u0437\u043c')
$expectedNames = @{
    en = @{ buddhism = 'Buddhism'; christianity = 'Christianity' }
    uk = @{ buddhism = $buddhismCyrillic; christianity = [regex]::Unescape('\u0425\u0440\u0438\u0441\u0442\u0438\u044f\u043d\u0441\u0442\u0432\u043e') }
    ru = @{ buddhism = $buddhismCyrillic; christianity = [regex]::Unescape('\u0425\u0440\u0438\u0441\u0442\u0438\u0430\u043d\u0441\u0442\u0432\u043e') }
}
foreach ($lang in 'en', 'uk', 'ru') {
    $t = Get-Api "/api/traditions?lang=$lang"
    $keys = @($t.Json | ForEach-Object { $_.key }) -join ','
    $names = @($t.Json | Where-Object { $expectedNames[$lang][$_.key] -ceq $_.name.value -and $_.name.language -eq $lang -and $_.name.origin -eq 'Editorial' }).Count
    Check "traditions ($lang): buddhism and christianity, names in $lang, origin Editorial" ($t.Status -eq 200 -and $keys -eq 'buddhism,christianity' -and $names -eq 2) "$($t.Status) [$keys] $names name(s) as expected"
}
$t = Get-Api '/api/traditions'
Check 'traditions: without lang the names fall back to en' ($t.Status -eq 200 -and @($t.Json | Where-Object { $_.name.language -eq 'en' }).Count -eq @($t.Json).Count -and @($t.Json).Count -gt 0) $t.Status

$tradition = Get-Api "/api/traditions/${TraditionKey}?lang=uk"
$work = @($tradition.Json.works | Where-Object { $_.workKey -eq $WorkKey })
Check "tradition ${TraditionKey}: lists $WorkKey with $TextVersion, association Editorial" ($tradition.Status -eq 200 -and $work.Count -eq 1 -and @($work[0].versions | Where-Object { $_.key -eq $TextVersion }).Count -eq 1 -and $work[0].association.origin -eq 'Editorial' -and $tradition.Json.name.language -eq 'uk') "$($tradition.Status), $(@($tradition.Json.works).Count) work(s)"
$others = @(@('buddhism', 'christianity') | Where-Object { $_ -ne $TraditionKey })
foreach ($other in $others) {
    $o = Get-Api "/api/traditions/${other}?lang=en"
    Check "tradition ${other}: answers 200 without $WorkKey" ($o.Status -eq 200 -and @($o.Json.works | Where-Object { $_.workKey -eq $WorkKey }).Count -eq 0) "$($o.Status), $(@($o.Json.works).Count) work(s)"
}
$w = Get-Api "/api/works/${WorkKey}?lang=ru"
Check "work ${WorkKey}: tradition $TraditionKey only, readable version $TextVersion, actual title language" ($w.Status -eq 200 -and (@($w.Json.traditions | ForEach-Object { $_.key }) -join ',') -eq $TraditionKey -and @($w.Json.versions | Where-Object { $_.key -eq $TextVersion }).Count -eq 1 -and $w.Json.title.language -eq 'ru' -and $w.Json.traditions[0].name.language -eq 'ru') "$($w.Status) [$(@($w.Json.traditions | ForEach-Object { $_.key }) -join ',')] title $($w.Json.title.language)"
foreach ($case in @(
        @('/api/traditions/no-such-tradition', 404),
        @('/api/works/no-such-work', 404),
        @('/api/works', 404),
        @('/api/traditions?lang=de', 400),
        @("/api/traditions/${TraditionKey}?lang=de", 400),
        @("/api/works/${WorkKey}?lang=de", 400))) {
    $r = Get-Api $case[0]
    Check "errors: $($case[0]) answers $($case[1]) problem details" ($r.Status -eq $case[1] -and $r.Body -like '*"status":*') $r.Status
}

# ---------------------------------------------------------------- collections (M07-B)
# The curated example (Curation/Library/collections.json): the New Testament as an editorial, explicitly partial
# selection with the work as its only member, at the top of the collection tree. The checks expect 'catalogue
# collections' to have been run after the import.
$expectedCollectionNames = @{
    en = 'New Testament'
    uk = [regex]::Unescape('\u041d\u043e\u0432\u0438\u0439 \u0417\u0430\u043f\u043e\u0432\u0456\u0442')
    ru = [regex]::Unescape('\u041d\u043e\u0432\u044b\u0439 \u0417\u0430\u0432\u0435\u0442')
}
# Since M08 (run 20261116-002) the collection can list more works than John (Matthew, Mark, Luke): the checks hold for the
# live state (John only) and for the first batch alike. The readable-work count must equal the members with a readable version.
$collection = Get-Api "/api/collections/${CollectionKey}?lang=uk"
$members = @($collection.Json.members)
$readableMembers = @($members | Where-Object { $_.kind -eq 'Work' -and @($_.work.versions).Count -gt 0 }).Count
foreach ($lang in 'en', 'uk', 'ru') {
    $c = Get-Api "/api/collections?lang=$lang"
    $entry = @($c.Json | Where-Object { $_.key -eq $CollectionKey })
    Check "collections ($lang): lists $CollectionKey at the top, name in $lang, partial selection, readable works = members with a readable version ($readableMembers)" ($c.Status -eq 200 -and $entry.Count -eq 1 -and $entry[0].name.value -ceq $expectedCollectionNames[$lang] -and $entry[0].name.language -eq $lang -and $entry[0].name.origin -eq 'Editorial' -and $null -eq $entry[0].parentKey -and $entry[0].contents -eq 'PartialSelection' -and $readableMembers -ge 1 -and $entry[0].readableWorkCount -eq $readableMembers) "$($c.Status), $(@($c.Json).Count) collection(s), readable works $($entry[0].readableWorkCount)"
}
$c = Get-Api '/api/collections'
Check 'collections: without lang the names fall back to en' ($c.Status -eq 200 -and @($c.Json | Where-Object { $_.name.language -eq 'en' }).Count -eq @($c.Json).Count -and @($c.Json).Count -gt 0) $c.Status
$positionsInOrder = (@($members | ForEach-Object { $_.position }) -join ',') -eq ((1..$members.Count) -join ',')
$allWorksEditorial = @($members | Where-Object { $_.kind -eq 'Work' -and $_.membership.origin -eq 'Editorial' -and $null -eq $_.collection }).Count -eq $members.Count
Check "collection ${CollectionKey}: direct work members only, positions 1..n, the work $WorkKey at position 1 with $TextVersion, membership Editorial, no ancestors or nested works" ($collection.Status -eq 200 -and $members.Count -ge 1 -and $positionsInOrder -and $allWorksEditorial -and $members[0].kind -eq 'Work' -and $members[0].position -eq 1 -and $members[0].work.workKey -eq $WorkKey -and @($members[0].work.versions | Where-Object { $_.key -eq $TextVersion }).Count -eq 1 -and $members[0].membership.origin -eq 'Editorial' -and $null -eq $members[0].collection -and @($collection.Json.ancestors).Count -eq 0 -and @($collection.Json.nestedWorks).Count -eq 0 -and $collection.Json.contents -eq 'PartialSelection' -and $collection.Json.name.language -eq 'uk') "$($collection.Status), $($members.Count) member(s): $(@($members | ForEach-Object { $_.work.workKey }) -join ',')"
$wc = Get-Api "/api/works/${WorkKey}?lang=en"
Check "work ${WorkKey}: direct member of $CollectionKey at position 1, membership Editorial" ($wc.Status -eq 200 -and (@($wc.Json.collections | ForEach-Object { $_.key }) -join ',') -eq $CollectionKey -and $wc.Json.collections[0].position -eq 1 -and $wc.Json.collections[0].membership.origin -eq 'Editorial') "$($wc.Status) [$(@($wc.Json.collections | ForEach-Object { $_.key }) -join ',')]"
$deepCollection = Get-Api "/collections/$CollectionKey"
Check 'web: a collection deep link serves the app shell' ($deepCollection.Status -eq 200 -and $deepCollection.Body -like '*_framework/blazor.webassembly.js*') $deepCollection.Status
foreach ($case in @(
        @('/api/collections/no-such-collection', 404),
        @('/api/collections?lang=de', 400),
        @("/api/collections/${CollectionKey}?lang=de", 400))) {
    $r = Get-Api $case[0]
    Check "errors: $($case[0]) answers $($case[1]) problem details" ($r.Status -eq $case[1] -and $r.Body -like '*"status":*') $r.Status
}

# ---------------------------------------------------------------- stored package
$sha = $p.fileSha256
$package = Join-Path $SourceFilesRoot ("sha256\{0}\{1}.zip" -f $sha.Substring(0, 2), $sha)
Check 'package: stored file exists' (Test-Path -LiteralPath $package) $package
$stream = [IO.File]::OpenRead($package)
try { $actual = -join ([Security.Cryptography.SHA256]::Create().ComputeHash($stream) | ForEach-Object { $_.ToString('x2') }) } finally { $stream.Dispose() }
Check 'package: SHA-256 of the stored file matches the provenance record' ($actual -eq $sha) $actual
Check 'package: size matches the provenance record' ((Get-Item -LiteralPath $package).Length -eq [long]$p.fileSizeBytes) (Get-Item -LiteralPath $package).Length

# Independent extraction: XML DOM (DTDs prohibited, no resolver), document-order walk of the book's descendants.
# A verse is the character data between <v id="n"/> and the next <ve/>; any element inside a verse is reported.
$zip = [IO.Compression.ZipFile]::OpenRead($package)
try {
    $entries = @($zip.Entries | Where-Object { $_.FullName -like '*_usfx.xml' })
    Check 'package: exactly one USFX file' ($entries.Count -eq 1) (($entries | ForEach-Object { $_.FullName }) -join ', ')
    $settings = New-Object Xml.XmlReaderSettings
    $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
    $settings.XmlResolver = $null
    $doc = New-Object Xml.XmlDocument
    $doc.PreserveWhitespace = $true
    $doc.XmlResolver = $null
    $xmlStream = $entries[0].Open()
    try { $reader = [Xml.XmlReader]::Create($xmlStream, $settings); $doc.Load($reader); $reader.Dispose() } finally { $xmlStream.Dispose() }
} finally { $zip.Dispose() }

$books = @($doc.SelectNodes("//*[local-name()='book' and @id='$BookCode']"))
Check "source: book $BookCode occurs once" ($books.Count -eq 1) $books.Count
$source = New-Object System.Collections.Generic.List[object]
$anomalies = New-Object System.Collections.Generic.List[string]
$chapter = $null
$current = $null
foreach ($node in $books[0].SelectNodes('descendant::node()')) {
    if ($node.NodeType -eq [Xml.XmlNodeType]::Element) {
        switch ($node.LocalName) {
            'c' { $chapter = $node.GetAttribute('id') }
            'v' {
                if ($current) { $anomalies.Add("verse $($current.Chapter):$($current.Label) has no <ve/>") }
                $current = [pscustomobject]@{ Chapter = $chapter; Label = $node.GetAttribute('id'); Text = New-Object Text.StringBuilder }
            }
            've' {
                if ($current) { $source.Add($current); $current = $null } else { $anomalies.Add("<ve/> without <v/> in chapter $chapter") }
            }
            default { if ($current) { $anomalies.Add("<$($node.LocalName)> inside verse $($current.Chapter):$($current.Label)") } }
        }
    }
    elseif ($current -and $node.NodeType -in @([Xml.XmlNodeType]::Text, [Xml.XmlNodeType]::Whitespace, [Xml.XmlNodeType]::SignificantWhitespace, [Xml.XmlNodeType]::CDATA)) {
        # Text nodes are children of the enclosing paragraph, so they belong to the open verse.
        [void]$current.Text.Append($node.Value)
    }
}
Check 'source: no anomalies inside verses' ($anomalies.Count -eq 0) (($anomalies | Select-Object -First 3) -join '; ')
$sourceChapters = @($source | Group-Object Chapter | Sort-Object { [int]$_.Name })

# ---------------------------------------------------------------- coverage
$divisions = @($d.divisions)
Check 'coverage: chapter count equals the source' ($divisions.Count -eq $sourceChapters.Count -and $d.summary.divisionCount -eq $sourceChapters.Count) "api $($divisions.Count), source $($sourceChapters.Count)"
Check 'coverage: verse count equals the source' ($d.summary.segmentCount -eq $source.Count) "api $($d.summary.segmentCount), source $($source.Count)"
$chapterMismatches = @()
for ($i = 0; $i -lt [Math]::Min($divisions.Count, $sourceChapters.Count); $i++) {
    $div = $divisions[$i]
    $src = $sourceChapters[$i]
    if ($div.ordinal -ne $i + 1 -or $div.label -ne $src.Name -or $div.segmentCount -ne $src.Count) {
        $chapterMismatches += "chapter $($i + 1): api label $($div.label) count $($div.segmentCount), source $($src.Name) count $($src.Count)"
    }
}
Check 'coverage: chapter labels and per-chapter verse counts equal the source' ($chapterMismatches.Count -eq 0) (($chapterMismatches | Select-Object -First 3) -join '; ')

# ---------------------------------------------------------------- fidelity: every verse through the paged reader
$published = New-Object System.Collections.Generic.List[object]
$pagingProblems = @()
foreach ($div in $divisions) {
    $after = $div.firstSequence - 1
    do {
        $page = Get-Api ("/api/text-versions/$TextVersion/reader?division={0}&after={1}&size=100&lang=en" -f $div.ordinal, $after)
        if ($page.Status -ne 200) { $pagingProblems += "chapter $($div.ordinal) after $after -> $($page.Status)"; break }
        foreach ($s in $page.Json.segments) { $published.Add([pscustomobject]@{ Chapter = $div.label; Sequence = $s.sequence; Key = $s.key; Label = $s.label; Text = $s.text }) }
        $after = $page.Json.nextAfter
    } while ($page.Json.hasMore)
}
Check 'reader: every chapter pages to its end' ($pagingProblems.Count -eq 0) (($pagingProblems | Select-Object -First 3) -join '; ')

$sequenceGaps = 0
for ($i = 0; $i -lt $published.Count; $i++) { if ($published[$i].Sequence -ne $i + 1) { $sequenceGaps++ } }
Check 'reader: sequence numbers run 1..N without gaps or repeats' ($sequenceGaps -eq 0 -and $published.Count -eq $source.Count) "$($published.Count) verses, $sequenceGaps out of place"

$textMismatches = @()
$keyMismatches = @()
for ($i = 0; $i -lt [Math]::Min($published.Count, $source.Count); $i++) {
    $api = $published[$i]
    $src = $source[$i]
    $expectedText = $src.Text.ToString()
    if ($api.Chapter -ne $src.Chapter -or $api.Label -ne $src.Label -or $api.Key -ne ('{0}.{1}.{2}' -f 'John', $src.Chapter, $src.Label)) {
        $keyMismatches += "#$($i + 1): api $($api.Key) label $($api.Label), source $($src.Chapter):$($src.Label)"
    }
    if (-not [string]::Equals($api.Text, $expectedText, [StringComparison]::Ordinal)) {
        $textMismatches += "$($src.Chapter):$($src.Label)"
    }
}
Check 'fidelity: chapter, verse label and key of every verse equal the source' ($keyMismatches.Count -eq 0) (($keyMismatches | Select-Object -First 3) -join '; ')
Check 'fidelity: text of every verse equals the source character for character' ($textMismatches.Count -eq 0 -and $published.Count -eq $source.Count) $(if ($textMismatches.Count) { "differs: $(($textMismatches | Select-Object -First 10) -join ', ')" } else { "$($published.Count) verses identical" })

# ---------------------------------------------------------------- reference schemes and locators (M07-C)
# The curated scheme (Curation/Library/reference-schemes.json) and the locators derived by 'catalogue schemes', then
# 'catalogue locators', after the import. Every locator is checked against the independent source extraction above: its
# source locator is the USFX book, chapter and verse id, its locus is the work's prefix with the same chapter and verse,
# and the loci in sort-key order are the verses in reading order.
$expectedLevels = @{
    en = 'Book,Chapter,Verse'
    uk = [regex]::Unescape('\u041a\u043d\u0438\u0433\u0430,\u0420\u043e\u0437\u0434\u0456\u043b,\u0412\u0456\u0440\u0448')
    ru = [regex]::Unescape('\u041a\u043d\u0438\u0433\u0430,\u0413\u043b\u0430\u0432\u0430,\u0421\u0442\u0438\u0445')
}
foreach ($lang in 'en', 'uk', 'ru') {
    $rs = Get-Api "/api/reference-schemes?lang=$lang"
    $scheme = @($rs.Json | Where-Object { $_.key -eq $SchemeKey })
    $levels = if ($scheme.Count -eq 1) { @($scheme[0].levels) } else { @() }
    Check "schemes ($lang): $SchemeKey is BookChapterVerse with levels book, chapter, verse named in $lang" ($rs.Status -eq 200 -and $scheme.Count -eq 1 -and $scheme[0].syntax -eq 'BookChapterVerse' -and (@($levels | ForEach-Object { $_.key }) -join ',') -eq 'book,chapter,verse' -and (@($levels | ForEach-Object { $_.name.value }) -join ',') -ceq $expectedLevels[$lang] -and @($levels | Where-Object { $_.name.language -eq $lang -and $_.name.origin -eq 'Editorial' }).Count -eq 3) "$($rs.Status), $(@($rs.Json).Count) scheme(s)"
}
$ws = Get-Api "/api/works/${WorkKey}?lang=en"
Check "work ${WorkKey}: canonical scheme $SchemeKey with prefix John, assignment Editorial" ($ws.Status -eq 200 -and $ws.Json.canonicalScheme.key -eq $SchemeKey -and $ws.Json.canonicalScheme.locusPrefix -eq 'John' -and $ws.Json.canonicalScheme.assignment.origin -eq 'Editorial') $ws.Status
$loc = Get-Api "/api/text-versions/$TextVersion/locators"
$locators = @(if ($loc.Json) { $loc.Json.locators })
Check "locators: default scheme $SchemeKey, UsfxBcv v1, one per verse, digest recorded" ($loc.Status -eq 200 -and $loc.Json.schemeKey -eq $SchemeKey -and $loc.Json.method -eq 'UsfxBcv' -and $loc.Json.methodVersion -eq 1 -and $loc.Json.locatorCount -eq $source.Count -and $locators.Count -eq $source.Count -and $loc.Json.digest -match '^[0-9a-f]{64}$') "$($loc.Status), $($locators.Count) locator(s)"
$locatorMismatches = @()
for ($i = 0; $i -lt [Math]::Min($locators.Count, $source.Count); $i++) {
    $l = $locators[$i]
    $src = $source[$i]
    $expectedLocus = 'John.{0}.{1}' -f $src.Chapter, $src.Label
    if ($l.sourceLocator -cne ('{0}.{1}.{2}' -f $BookCode, $src.Chapter, $src.Label) -or $l.locus -cne $expectedLocus -or $l.segmentKey -cne $expectedLocus -or $l.sequence -ne $i + 1 -or $l.sourceLabel -ne 'usfx-bcv' -or ($i -gt 0 -and $l.sortKey -le $locators[$i - 1].sortKey)) {
        $locatorMismatches += "#$($i + 1): $($l.segmentKey) $($l.sourceLocator) -> $($l.locus)"
    }
}
Check 'locators: source locator, locus and order of every verse equal the source (round trip)' ($locatorMismatches.Count -eq 0 -and $locators.Count -eq $source.Count) $(if ($locatorMismatches.Count) { ($locatorMismatches | Select-Object -First 3) -join '; ' } else { "$($locators.Count) locators" })
$same = Get-Api "/api/text-versions/$TextVersion/locators?scheme=$SchemeKey"
Check 'locators: the explicit scheme gives the same set' ($same.Status -eq 200 -and $same.Json.digest -eq $loc.Json.digest -and @($same.Json.locators).Count -eq $locators.Count) $same.Status
$chapter3 = Get-Api "/api/text-versions/$TextVersion/locators?division=3"
$expected3 = @($source | Where-Object { $_.Chapter -eq '3' }).Count
Check 'locators: division 3 only' ($chapter3.Status -eq 200 -and $chapter3.Json.division -eq 3 -and @($chapter3.Json.locators).Count -eq $expected3 -and @($chapter3.Json.locators | Where-Object { $_.division -ne 3 }).Count -eq 0 -and $chapter3.Json.locatorCount -eq $source.Count) "$($chapter3.Status), $(@($chapter3.Json.locators).Count) of $expected3"
foreach ($case in @(
        @('/api/reference-schemes/no-such-scheme', 404),
        @('/api/reference-schemes?lang=de', 400),
        @("/api/text-versions/$TextVersion/locators?scheme=no-such-scheme", 404),
        @("/api/text-versions/$TextVersion/locators?division=0", 400),
        @("/api/text-versions/$TextVersion/locators?division=999", 404),
        @('/api/text-versions/no-such-version/locators', 404))) {
    $r = Get-Api $case[0]
    Check "errors: $($case[0]) answers $($case[1]) problem details" ($r.Status -eq $case[1] -and $r.Body -like '*"status":*') $r.Status
}

# ---------------------------------------------------------------- optional: INF-16 warm latency
if ($Performance) {
    function Measure-Get([string]$Path) {
        $watch = [Diagnostics.Stopwatch]::StartNew()
        $response = $http.GetAsync("$($BaseUrl.TrimEnd('/'))$Path").GetAwaiter().GetResult()
        $body = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
        $watch.Stop()
        [pscustomobject]@{ Ms = $watch.Elapsed.TotalMilliseconds; Status = [int]$response.StatusCode; Body = $body }
    }
    function Get-Percentile([double[]]$Values, [double]$P) {
        if ($Values.Count -eq 0) { return $null }
        $sorted = @($Values | Sort-Object)
        $index = [Math]::Min($sorted.Count - 1, [Math]::Max(0, [int][Math]::Ceiling($P / 100 * $sorted.Count) - 1))
        [Math]::Round($sorted[$index], 1)
    }

    # Reader pages: every readable version, first, middle and last division, the first page of 30 as the Reader asks.
    $reader = New-Object System.Collections.Generic.List[string]
    foreach ($version in @((Get-Api '/api/text-versions?lang=en').Json)) {
        $details = (Get-Api "/api/text-versions/$($version.key)?lang=en").Json
        $divisions = @($details.divisions)
        foreach ($i in (@(0, [int][Math]::Floor($divisions.Count / 2), ($divisions.Count - 1)) | Select-Object -Unique)) {
            $division = $divisions[$i]
            $reader.Add("/api/text-versions/$($version.key)/reader?division=$($division.ordinal)&after=$($division.firstSequence - 1)&size=30&lang=en")
        }
    }
    # Lexical searches across the initial corpus' languages, modes, scopes, filters, the preferred language and pages.
    $lexical = @(
        'q=love&mode=fulltext&prefer=en', 'q=light%20darkness&mode=fulltext&prefer=en', 'q=the&mode=exact&languages=en&page=5',
        'q=%22In%20the%20beginning%22&mode=phrase', 'q=%D1%81%D0%BB%D0%BE%D0%B2%D0%BE&mode=fulltext&prefer=ru',
        'q=%D0%91%D0%BE%D0%B3&mode=exact&languages=ru,uk&prefer=uk', 'q=mind&mode=fulltext&tradition=buddhism&prefer=en',
        'q=Dhamma&mode=exact&fold=true&work=dhammapada', 'q=%CE%BB%CE%BF%CE%B3%CE%BF%CF%83&mode=exact&prefer=en',
        'q=%CE%BA%CE%B1%CE%B9&mode=fulltext&languages=grc&page=10', 'q=%CE%B5%CE%BD%20%CE%B1%CF%81%CF%87%CE%B7&mode=phrase&work=john',
        'q=Jesus&mode=fulltext&tradition=christianity&prefer=uk&page=2'
    ) | ForEach-Object { "/api/search/text?$_&lang=en&size=20" }

    $all = @($reader) + @($lexical)
    $samples = @{}
    foreach ($path in $all) { $samples[$path] = New-Object System.Collections.Generic.List[double] }
    $status = @{}
    for ($round = 0; $round -lt $PerformanceWarmup; $round++) {
        foreach ($path in $all) {
            $m = Measure-Get $path
            $outcome = $null
            if ($m.Body -match '"outcome":"([A-Za-z]+)"') { $outcome = $Matches[1] }
            $status[$path] = [pscustomobject]@{ Status = $m.Status; Outcome = $outcome }
        }
    }
    for ($round = 0; $round -lt $PerformanceRounds; $round++) {
        foreach ($path in $all) { $samples[$path].Add((Measure-Get $path).Ms) }
    }

    $readerMs = [double[]]@($reader | ForEach-Object { $samples[$_] } | ForEach-Object { $_ })
    $readerFailed = @($reader | Where-Object { $status[$_].Status -ne 200 }).Count
    $readerP95 = Get-Percentile $readerMs 95
    $readerName = "performance: reader pages warm p95 <= $ReaderP95Ms ms ($($reader.Count) pages x $PerformanceRounds rounds after $PerformanceWarmup warm-up, one at a time)"
    $readerDetail = "p50 $(Get-Percentile $readerMs 50) ms, p95 $readerP95 ms, max $(Get-Percentile $readerMs 100) ms; non-200: $readerFailed"
    Check $readerName ($readerFailed -eq 0 -and $readerMs.Count -gt 0 -and $readerP95 -le $ReaderP95Ms) $readerDetail

    $ok = @($lexical | Where-Object { $status[$_].Status -eq 200 -and $status[$_].Outcome -eq 'Ok' })
    $other = @($lexical | Where-Object { -not ($status[$_].Status -eq 200 -and $status[$_].Outcome -eq 'Ok') } | ForEach-Object { "$($status[$_].Status) $($status[$_].Outcome)" })
    Check 'performance: every lexical search answers Ok (text search indexing allowed and built)' ($ok.Count -eq $lexical.Count) "$($ok.Count) of $($lexical.Count) Ok; others: $($other -join ', ')"
    $lexicalMs = [double[]]@($ok | ForEach-Object { $samples[$_] } | ForEach-Object { $_ })
    $lexicalP95 = Get-Percentile $lexicalMs 95
    $lexicalName = "performance: lexical searches warm p95 <= $LexicalP95Ms ms ($($ok.Count) searches x $PerformanceRounds rounds after $PerformanceWarmup warm-up, one at a time)"
    $lexicalDetail = "p50 $(Get-Percentile $lexicalMs 50) ms, p95 $lexicalP95 ms, max $(Get-Percentile $lexicalMs 100) ms"
    Check $lexicalName ($lexicalMs.Count -gt 0 -and $lexicalP95 -le $LexicalP95Ms) $lexicalDetail
}

# ---------------------------------------------------------------- optional: repeat import
if ($Import) {
    $composeArgs = @('compose', '-p', $ComposeProject)
    if ($EnvFile) { $composeArgs += @('--env-file', $EnvFile) }
    foreach ($file in $ComposeFile) { $composeArgs += @('-f', $file) }
    # Compose writes progress to stderr and the command's JSON to stdout. Windows PowerShell 5.1 turns redirected
    # stderr lines into error records, so they are separated here instead of stopping the script.
    $ErrorActionPreference = 'Continue'
    $output = & docker @composeArgs --profile tools run --rm --no-TTY cli import $ImportProfile 2>&1
    $exit = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    $text = ($output | Where-Object { $_ -isnot [Management.Automation.ErrorRecord] } | Out-String)
    $start = $text.IndexOf('{')
    $result = if ($start -ge 0) { $text.Substring($start) | ConvertFrom-Json } else { $null }
    Check 'import: repeat import exits 0 with outcome Unchanged' ($exit -eq 0 -and $result -and $result.outcome -eq 'Unchanged') "exit $exit, outcome $(if ($result) { $result.outcome })"
    Check 'import: repeat import keeps the published revision' ($result -and $result.revisionId -eq $p.revisionId) "$(if ($result) { $result.revisionId }) vs $($p.revisionId)"
    $after = Get-Api "/api/text-versions/${TextVersion}?lang=en"
    Check 'import: verse count unchanged after repeat import' ($after.Json.summary.segmentCount -eq $d.summary.segmentCount) $after.Json.summary.segmentCount
    $afterLocators = Get-Api "/api/text-versions/$TextVersion/locators"
    Check 'import: locators unchanged after repeat import' ($afterLocators.Status -eq 200 -and $afterLocators.Json.digest -eq $loc.Json.digest -and $afterLocators.Json.locatorCount -eq $loc.Json.locatorCount) $afterLocators.Status
}

$failed = @($results | Where-Object { -not $_.Ok }).Count
Write-Host ''
Write-Host "$($results.Count - $failed)/$($results.Count) checks passed"
$http.Dispose()
exit $(if ($failed -eq 0) { 0 } else { 1 })
