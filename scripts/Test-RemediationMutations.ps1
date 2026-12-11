param(
    [Parameter(Mandatory)][string]$TemporaryRoot,
    [string[]]$MutationGroup,
    [switch]$IncludeCombined
)

$ErrorActionPreference = 'Stop'
function Invoke-Git {
    $output = & git -C $script:repo -c core.quotePath=false @args
    if ($LASTEXITCODE -ne 0) { throw "Git check failed ($LASTEXITCODE)." }
    $output
}

function Assert-PlainPath([string]$Path) {
    for ($node = $Path; $node; $node = [IO.Path]::GetDirectoryName($node)) {
        $item = Get-Item -LiteralPath $node -Force -ErrorAction SilentlyContinue
        if ($item -and ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Reparse point refused: $node"
        }
    }
}

function Get-ChildPath([string]$Parent, [string]$Relative) {
    if ([IO.Path]::IsPathRooted($Relative) -or $Relative -match '(^|[/\\])\.\.?([/\\]|$)|:') {
        throw "Unsafe relative path: $Relative"
    }
    $path = [IO.Path]::GetFullPath((Join-Path $Parent $Relative))
    if (!$path.StartsWith($Parent.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)) {
        throw "Path outside its parent: $path"
    }
    Assert-PlainPath $path
    $path
}

function Get-RepositorySnapshot {
    Invoke-Git fsck --full --no-dangling | Out-Null
    $hashes = [ordered]@{}
    foreach ($file in @(Invoke-Git ls-files --cached --others --exclude-standard | Sort-Object -Unique)) {
        $path = Get-ChildPath $repo $file
        $hashes[$file] = if (Test-Path -LiteralPath $path -PathType Leaf) {
            (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
        } else { $null }
    }
    [ordered]@{
        head = Invoke-Git rev-parse HEAD
        index = @(Invoke-Git ls-files --stage)
        status = @(Invoke-Git status --porcelain=v1 --untracked-files=all)
        files = $hashes
    }
}

function Copy-Snapshot([string]$Name) {
    $copy = Get-ChildPath $root $Name
    if (Test-Path -LiteralPath $copy) { throw "Copy already exists: $copy" }
    [IO.Directory]::CreateDirectory($copy) | Out-Null
    foreach ($file in $before.files.Keys) {
        if (!$before.files[$file]) { continue }
        $source = Get-ChildPath $repo $file
        $target = Get-ChildPath $copy $file
        [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target)) | Out-Null
        Assert-PlainPath $target
        [IO.File]::Copy($source, $target)
        if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $before.files[$file]) {
            throw "Source changed during copy: $file"
        }
    }
    $copy
}

function Replace-InCopy($copy, $file, $old, $new) {
    $path = Get-ChildPath $copy $file
    $content = [IO.File]::ReadAllText($path)
    if ($content.Contains("`r`n")) {
        $old = $old -replace '(?<!\r)\n', "`r`n"
        $new = $new -replace '(?<!\r)\n', "`r`n"
    }
    $count = [regex]::Matches($content, [regex]::Escape($old)).Count
    if ($count -eq 0 -or $old -ceq $new) { throw "Mutation anchor missing or unchanged in $file" }
    $changed = $content.Replace($old, $new)
    [IO.File]::WriteAllText($path, $changed)
    if ([IO.File]::ReadAllText($path) -cne $changed) { throw "Mutation verification failed in $file" }
    [ordered]@{ file = $file; replacements = $count }
}

$groups = [ordered]@{
    '01-mine' = 'MineShowsOnlyOwnRegistrations'
    '02-antiforgery' = 'AdminMutationsWithoutAntiforgery'
    '03-admin-list' = 'AdminRowsAreOrdered'
    '03-admin-id-tie' = 'AdminRowsAreOrdered'
    '03-admin-size' = 'AdminRowsAreOrdered'
    '04-cookie' = 'LoginCookieIsSecureAndHttpOnly'
    '05-password' = 'AccountFormRejectsLongEmailAndPasswordWithoutDigit'
    '06-category-fk' = 'CategoryForeignKeyRaceReturnsControlledResponse'
    '07-registration-index' = 'SqlUniqueIndexViolationAtInsertReturnsDuplicate'
    '08-cancelled-warning' = 'Publish_OwnedFutureDraft_UpdatesStateAndPublicDiscovery'
    '10-category-edit' = 'CategoryDeletedBetweenEditReadAndSave'
    '11-log-sql-number' = 'Production_MissingSqlDatabaseReturnsCorrelatedError'
    '12-event-edit-fk' = 'EventEditWithConcurrentCategoryRemoval'
    '13-admin-confirm-status' = 'AdministratorCannotConfirmCancellationOfFutureDraft'
    '14-title-limit' = 'EventFormEnforcesLengthBoundary'
    '15-location-limit' = 'EventFormEnforcesLengthBoundary'
    '16-description-limit' = 'EventFormEnforcesLengthBoundary'
    '17-login-limit' = 'LoginRejectsEmailBeyondIdentityLimit'
    '18-bootstrap-exclusive' = 'BootstrapHoldsExclusiveSqlLock'
    '19-bootstrap-environment' = 'BootstrapCommandRefusesDevelopment'
    '20-password-verification' = 'UnknownAccountStillPerformsPasswordHashVerification'
    '21-hsts' = 'Production_LogsBoundedMetadata'
}
$runs = @(if ($MutationGroup) { $MutationGroup } else { $groups.Keys })
foreach ($requested in $runs) {
    if (!$groups.Contains($requested)) { throw "Unknown mutation group: $requested" }
}
if ($IncludeCombined) { $runs += '09-combined' }
function Invoke-Mutation($copy, $group) {
    $app = 'src/CampusEvents'
    switch ($group) {
        '01-mine' {
            Replace-InCopy $copy "$app/Controllers/RegistrationsController.cs" 'registration.UserId == currentUser.Id).OrderBy' 'true).OrderBy'
        }
        '02-antiforgery' {
            foreach ($controller in 'AdminUsersController', 'AdminCategoriesController') {
                Replace-InCopy $copy "$app/Controllers/$controller.cs" '[ValidateAntiForgeryToken]' ''
            }
        }
        '03-admin-list' {
            Replace-InCopy $copy "$app/Controllers/AdminController.cs" '.OrderBy(item => item.StartDateTime)' '.OrderByDescending(item => item.StartDateTime)'
        }
        '03-admin-id-tie' {
            Replace-InCopy $copy "$app/Controllers/AdminController.cs" '.ThenBy(item => item.Id)' '.ThenByDescending(item => item.Id)'
        }
        '03-admin-size' {
            $old = 'Response.StatusCode = StatusCodes.Status400BadRequest;' + "`n`t`t`treturn View(`"BadRequest`", new ErrorPageViewModel`n`t`t`t{`n`t`t`t`tTitle = `"Invalid Page Size`","
            Replace-InCopy $copy "$app/Controllers/AdminController.cs" $old ($old.Replace('Status400BadRequest', 'Status200OK'))
        }
        '04-cookie' {
            Replace-InCopy $copy "$app/Program.cs" 'options.Cookie.HttpOnly = true;' 'options.Cookie.HttpOnly = false;'
            Replace-InCopy $copy "$app/Program.cs" 'CookieSecurePolicy.Always' 'CookieSecurePolicy.None'
        }
        '05-password' {
            Replace-InCopy $copy "$app/Program.cs" 'options.Password.RequireDigit = true;' 'options.Password.RequireDigit = false;'
        }
        '06-category-fk' {
            Replace-InCopy $copy "$app/Controllers/AdminCategoriesController.cs" 'when (IsEventCategoryReferenceViolation(exception))' 'when (!IsEventCategoryReferenceViolation(exception))'
        }
        '07-registration-index' {
            Replace-InCopy $copy "$app/Services/RegistrationService.cs" 'when (IsUniqueRegistrationViolation(exception))' 'when (!IsUniqueRegistrationViolation(exception))'
        }
        '08-cancelled-warning' {
            Replace-InCopy $copy "$app/Views/Events/Details.cshtml" 'This Event has been cancelled.' 'Event update.'
        }
        '10-category-edit' {
            $old = '(DbUpdateConcurrencyException)' + "`n`t`t{`n`t`t`treturn NotFound();"
            Replace-InCopy $copy "$app/Controllers/AdminCategoriesController.cs" $old ($old.Replace('(DbUpdateConcurrencyException)', '(DbUpdateConcurrencyException) when (id < 0)'))
        }
        '11-log-sql-number' {
            Replace-InCopy $copy "$app/Controllers/HomeController.cs" '(cause as SqlException)?.Number' '(int?)null'
        }
        '12-event-edit-fk' {
            $old = 'try { await _context.SaveChangesAsync(); }' + "`n`t`tcatch (DbUpdateException error) when (IsMissingCategory(error))"
            Replace-InCopy $copy "$app/Controllers/EventsController.cs" $old ($old.Replace('when (IsMissingCategory(error))', 'when (!IsMissingCategory(error))'))
        }
        '13-admin-confirm-status' {
            Replace-InCopy $copy "$app/Controllers/AdminController.cs" 'item.Status != EventStatus.Published || item.StartDateTime' 'item.StartDateTime'
        }
        { $_ -in '14-title-limit','15-location-limit','16-description-limit' } {
            $field = @{ '14-title-limit' = 'Title'; '15-location-limit' = 'Location'; '16-description-limit' = 'Description' }[$group]
            $limit = if ($field -eq 'Description') { 4000 } else { 200 }
            $file = "$app/ViewModels/EventInputModel.cs"
            $old = "[StringLength($limit)]`n`tpublic string $field"
            Replace-InCopy $copy $file $old "public string $field"
        }
        '17-login-limit' {
            Replace-InCopy $copy "$app/ViewModels/LoginViewModel.cs" '[StringLength(256)]' ''
        }
        '18-bootstrap-exclusive' {
            Replace-InCopy $copy "$app/Data/ProductionBootstrap.cs" "@LockMode = N'Exclusive'" "@LockMode = N'Shared'"
        }
        '19-bootstrap-environment' {
            Replace-InCopy $copy "$app/Program.cs" 'if (!app.Environment.IsProduction()) throw new InvalidOperationException("Bootstrap requires Production.");' ''
        }
        '20-password-verification' {
            Replace-InCopy $copy "$app/Controllers/AccountController.cs" '_ = _userManager.PasswordHasher.VerifyHashedPassword(TimingUser, TimingHash.Value, model.Password);' '_ = TimingHash.Value;'
        }
        '21-hsts' {
            Replace-InCopy $copy "$app/Program.cs" 'app.UseHsts();' ''
        }
    }
}

function Invoke-Dotnet($copy, $name, [string[]]$arguments) {
    $stdout = Get-ChildPath $copy "$name.stdout.txt"
    $stderr = Get-ChildPath $copy "$name.stderr.txt"
    if ((Test-Path -LiteralPath $stdout) -or (Test-Path -LiteralPath $stderr)) {
        throw "Execution logs already exist: $name"
    }
    if ($arguments -match '[\s"]') { throw 'Native arguments must be single tokens.' }
    $options = @{
        FilePath = (Get-Command dotnet.exe -CommandType Application).Source
        ArgumentList = $arguments
        WorkingDirectory = $copy
        WindowStyle = 'Hidden'
        RedirectStandardOutput = $stdout
        RedirectStandardError = $stderr
        Wait = $true
        PassThru = $true
    }
    $process = Start-Process @options
    try {
        $process.WaitForExit()
        [ordered]@{ exitCode = $process.ExitCode; stdout = $stdout; stderr = $stderr }
    } finally { $process.Dispose() }
}

function Build-Copy($copy) {
    Invoke-Dotnet $copy 'build' @('build', 'CampusEvents.slnx', '-c', 'Debug', '-m:1',
        '--disable-build-servers', '-p:UseSharedCompilation=false')
}

function Run-Tests($copy, $name, $filter) {
    $runId = [Guid]::NewGuid().ToString('N')
    $evidence = "evidence/$name-$runId"
    if (Test-Path -LiteralPath (Get-ChildPath $copy $evidence)) {
        throw 'Test evidence destination already exists.'
    }
    $trx = Get-ChildPath $copy "$evidence/test.trx"
    $selection = if ($filter) { @('--filter', "FullyQualifiedName~$filter") } else { @() }
    $arguments = @('test', 'tests/CampusEvents.Tests/CampusEvents.Tests.csproj', '-c', 'Debug',
        '--no-build', '--no-restore', '--logger', 'trx;LogFileName=test.trx', '--results-directory', $evidence)
    $native = Invoke-Dotnet $copy "$name-$runId" ($arguments + $selection)
    $run = [ordered]@{ native = $native; trx = $null; total = $null; passed = 0; failed = 0; tests = @(); failures = @(); issue = $null }
    if (!(Test-Path -LiteralPath $trx -PathType Leaf)) {
        if (Select-String -LiteralPath @($native.stdout, $native.stderr) -Quiet -Pattern 'No test matches the given testcase filter') {
            $run.total = 0
        } else {
            $run.issue = 'The current test process produced no TRX.'
        }
        return $run
    }
    Assert-PlainPath $trx
    $run.trx = $trx
    try {
        $report = [Xml.XmlDocument]::new()
        $report.XmlResolver = $null
        $report.Load($trx)
        $counters = $report.TestRun.ResultSummary.Counters
        if (!$report.TestRun.id -or !$counters -or !$report.TestRun.Times.finish -or
            $report.TestRun.ResultSummary.outcome -notin @('Passed', 'Completed', 'Failed')) {
            throw 'TRX lacks a completed test run and counters.'
        }
        $rows = @($report.TestRun.Results.UnitTestResult | Where-Object { $_ })
        $failedNames = @($rows | Where-Object outcome -eq Failed | ForEach-Object testName)
        foreach ($info in @($report.TestRun.ResultSummary.RunInfos.RunInfo | Where-Object outcome -in @('Error', 'Aborted'))) {
            if ($info.outcome -ne 'Error' -or [string]$info.Text -notmatch '^\[xUnit\.net [^\]]+\]\s+(.+?)\s+\[FAIL\]\s*$' -or
                $failedNames -cnotcontains $Matches[1]) {
                throw 'TRX reports a test platform error without a corresponding failed test.'
            }
        }
        $total = [int]$counters.total
        $passed = [int]$counters.passed
        $failed = [int]$counters.failed
        if ($total -ne $rows.Count -or $total -ne [int]$counters.executed -or $total -ne ($passed + $failed) -or
            [int]$counters.error -or [int]$counters.aborted -or [int]$counters.timeout -or
            $passed -ne @($rows | Where-Object outcome -eq Passed).Count -or
            $failed -ne @($rows | Where-Object outcome -eq Failed).Count -or
            @($rows | Where-Object { !$_.testName -or !$_.executionId }).Count -gt 0) {
            throw 'TRX rows or outcomes differ from the execution counters.'
        }
        $run.total = $total
        $run.passed = $passed
        $run.failed = $failed
        $run.tests = @($rows | ForEach-Object testName | Sort-Object)
        $diagnostics = [string]$report.TestRun.ResultSummary.Output.StdOut
        $run.failures = @($rows | Where-Object outcome -eq Failed | ForEach-Object {
            [ordered]@{
                test = [string]$_.testName
                message = [string]$_.Output.ErrorInfo.Message
                stack = [string]$_.Output.ErrorInfo.StackTrace
                categoryDeleteForeignKey = Test-CategoryDeleteDiagnostic $diagnostics
            }
        })
    } catch { $run.issue = $_.Exception.Message }
    $run
}

function Test-CategoryDeleteDiagnostic([string]$Output) {
    $Output -match 'Microsoft\.Data\.SqlClient\.SqlException[^\r\n]*DELETE statement conflicted with the REFERENCE constraint "FK_Events_Categories_CategoryId"[\s\S]{0,12000}?CampusEvents\.Controllers\.AdminCategoriesController\.DeleteConfirmed\('
}

function Test-ExpectedFailure($failure, $group) {
    if (!$failure.test.Contains($groups[$group])) { return $false }
    $message = $failure.message
    switch ($group) {
        '01-mine' { $message -match 'Assert\.DoesNotContain(?s:.*)Private enrollment' }
        '02-antiforgery' {
            if ($failure.test -cmatch '\(path: "/AdminCategories/Create"\)$') {
                $message -cmatch '^\s*Assert\.Equal\(\) Failure: Values differ\s+Expected:\s+BadRequest\s+Actual:\s+OK\s*$'
            } else {
                $failure.test -cmatch '\(path: "/(?:AdminUsers/(?:Grant|Remove)Organizer/none|AdminCategories/(?:Edit|DeleteConfirmed)/1)"\)$' -and
                    $message -cmatch '^\s*Assert\.Equal\(\) Failure: Values differ\s+Expected:\s+BadRequest\s+Actual:\s+NotFound\s*$'
            }
        }
        { $_ -in '03-admin-list','03-admin-id-tie','03-admin-size' } {
            $failure.test -ceq 'CampusEvents.Tests.OrganizerEventHttpTests.AdminRowsAreOrderedAndUnsupportedSizeIsBadRequest' -and
                $(switch ($group) {
                    '03-admin-list' { $message -cmatch '\A\s*Admin event start-time order changed\.\s*\z' }
                    '03-admin-id-tie' { $message -cmatch '\A\s*Admin event ID tie-break order changed\.\s*\z' }
                    '03-admin-size' { $message -cmatch '\A\s*Assert\.Equal\(\) Failure: Values differ\s+Expected:\s+BadRequest\s+Actual:\s+OK\s*\z' }
                })
        }
        '04-cookie' { $message -match 'Assert\.Contains(?s:.*); (secure|httponly)' }
        '05-password' {
            $failure.test -cmatch '\(longEmail: False\)$' -and
                $message -cmatch '^\s*Assert\.Equal\(\) Failure: Values differ\s+Expected:\s+OK\s+Actual:\s+(?:Found|Redirect)\s*$'
        }
        '06-category-fk' {
            $failure.test -cmatch '\(deleteWins: False\)$' -and $failure.categoryDeleteForeignKey -and
                $message -cmatch '^\s*Assert\.Equal\(\) Failure: Values differ\s+Expected:\s+(?:Found|Redirect)\s+Actual:\s+InternalServerError\s*$'
        }
        '07-registration-index' { $message -match '(?i)(duplicate key|IX_Registrations_UserId_EventId)' -and $failure.stack -match 'RegistrationService\.TryRegisterAsync' }
        '08-cancelled-warning' { $message -match 'Assert\.Contains(?s:.*)This Event has been cancelled' }
        '10-category-edit' { $message -match 'Expected:\s+NotFound\s+Actual:\s+InternalServerError\s*$' }
        '11-log-sql-number' { $message -ceq 'Correlated SQL diagnostic omitted expected error number 4060.' }
        '12-event-edit-fk' { $message -match 'Expected:\s+OK\s+Actual:\s+InternalServerError\s*$' }
        '13-admin-confirm-status' { $message -match 'Expected:\s+(?:Found|Redirect)\s+Actual:\s+OK\s*$' }
        { $_ -in '14-title-limit','15-location-limit','16-description-limit' } {
            $field = @{ '14-title-limit' = 'Title'; '15-location-limit' = 'Location'; '16-description-limit' = 'Description' }[$group]
            $failure.test -cmatch "\(field: `"$field`"," -and $message -match 'Expected:\s+OK\s+Actual:\s+(?:Found|Redirect)\s*$'
        }
        '17-login-limit' { $message -match 'Expected:\s+OK\s+Actual:\s+InternalServerError\s*$' }
        '18-bootstrap-exclusive' { $message -match 'Expected:\s+0\s+Actual:\s+1\s*$' }
        '19-bootstrap-environment' { $message -match 'Assert\.Contains\(\) Failure(?s:.*)Bootstrap requires Production\.' }
        '20-password-verification' { $message -match 'Expected:\s+1\s+Actual:\s+0\s*$' }
        '21-hsts' { $message -ceq 'Production HTTPS response omitted HSTS.' }
    }
}

$adminOrderingTest = 'CampusEvents.Tests.OrganizerEventHttpTests.AdminRowsAreOrderedAndUnsupportedSizeIsBadRequest'
$statusMismatch = "Assert.Equal() Failure: Values differ`nExpected: BadRequest`nActual:   OK"
$classifierControls = @(
    @{ test = $adminOrderingTest; message = 'Admin event start-time order changed.'; expected = $true }
    @{ test = $adminOrderingTest; message = 'Admin event ID tie-break order changed.'; expected = $false }
    @{ test = $adminOrderingTest; message = $statusMismatch; expected = $false }
    @{ test = $adminOrderingTest; message = "Assert.True() Failure`nExpected: True`nActual: False"; expected = $false }
    @{ test = $adminOrderingTest; message = "Unrelated failure`n$statusMismatch"; expected = $false }
    @{ test = $adminOrderingTest; message = $statusMismatch.Replace('Actual:   OK', 'Actual:   InternalServerError'); expected = $false }
    @{ test = "${adminOrderingTest}Unrelated"; message = $statusMismatch; expected = $false }
)
foreach ($control in $classifierControls) {
    if ((Test-ExpectedFailure $control '03-admin-list') -ne $control.expected) {
        throw "Unexpected admin-list classification: $($control.test): $($control.message)"
    }
}

if ($TemporaryRoot -notmatch '^[A-Za-z]:[\\/]') { throw 'Use an absolute drive path.' }
$repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).ProviderPath
$temp = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\', '/')
$root = [IO.Path]::GetFullPath($TemporaryRoot).TrimEnd('\', '/')
if (!(Test-Path -LiteralPath $temp -PathType Container) -or
    $root -ine (Join-Path $temp ([IO.Path]::GetFileName($root))) -or
    [IO.Path]::GetFileName($root) -notmatch '^cems-mutations-[a-f0-9]{32}$' -or
    $root.StartsWith($repo.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase) -or
    (Test-Path -LiteralPath $root)) {
    throw 'Use a new cems-mutations-<32 hex digits> directory directly below TEMP, outside the repository.'
}
Assert-PlainPath $root
if ((Invoke-Git rev-parse --show-toplevel).Replace('/', '\') -ine $repo) {
    throw 'The script must be located in the project repository.'
}
$before = Get-RepositorySnapshot
$beforeJson = $before | ConvertTo-Json -Depth 8
[IO.Directory]::CreateDirectory($root) | Out-Null
$beforeJson | Set-Content -LiteralPath (Get-ChildPath $root 'repository-before.json') -Encoding UTF8
$priorSql = [Environment]::GetEnvironmentVariable('CEMS_TEST_SQLSERVER', 'Process')
$results = [Collections.Generic.List[object]]::new()
try {
    [Environment]::SetEnvironmentVariable('CEMS_TEST_SQLSERVER',
        'Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True', 'Process')
    $baselineCopy = Copy-Snapshot 'baseline'
    $baselineBuild = Build-Copy $baselineCopy
    foreach ($group in $runs) {
        $record = [ordered]@{ group = $group; status = 'INCONCLUSIVE'; baseline = $null; replacements = @(); mutant = $null; note = $null }
        $results.Add($record)
        try {
            if ($baselineBuild.exitCode -ne 0) { $record.status = 'BASELINE FAILED'; $record.note = 'Baseline build failed.'; continue }
            $filter = $groups[$group]
            $baseline = Run-Tests $baselineCopy $group $filter
            $record.baseline = $baseline
            if ($baseline.issue) { $record.note = $baseline.issue; continue }
            if ($baseline.total -eq 0) { $record.status = 'NO TESTS'; continue }
            if ($baseline.native.exitCode -ne 0 -or $baseline.passed -ne $baseline.total) {
                $record.status = 'BASELINE FAILED'
                continue
            }
            $copy = Copy-Snapshot $group
            $selected = if ($filter) { @($group) } else { @($groups.Keys) }
            foreach ($mutation in $selected) {
                $applied = @(Invoke-Mutation $copy $mutation)
                if ($applied.Count -eq 0) { throw "No edits recorded for $mutation" }
                $record.replacements += [ordered]@{ group = $mutation; edits = $applied }
            }
            $record.build = Build-Copy $copy
            if ($record.build.exitCode -ne 0) { $record.status = 'BUILD FAILED'; continue }
            $run = Run-Tests $copy $group $filter
            $record.mutant = $run
            if ($run.issue) { $record.note = $run.issue; continue }
            if ($run.total -eq 0) { $record.status = 'NO TESTS'; continue }
            if ($run.total -ne $baseline.total -or (Compare-Object $baseline.tests $run.tests -CaseSensitive)) {
                $record.note = 'Executed and discovered tests do not match clean baseline.'
                continue
            }
            if ($run.native.exitCode -eq 0 -and $run.passed -eq $run.total) { $record.status = 'SURVIVED'; continue }
            $attributable = @($run.failures | Where-Object {
                $failure = $_
                @($selected | Where-Object { Test-ExpectedFailure $failure $_ }).Count -gt 0
            }).Count
            if ($run.native.exitCode -eq 1 -and $run.failed -gt 0 -and $attributable -eq $run.failed) {
                $record.status = 'KILLED'
            } else { $record.note = 'One or more failures lack a recognized defect signature.' }
        } catch {
            $record.note = $_.Exception.Message
        }
    }
} finally {
    [Environment]::SetEnvironmentVariable('CEMS_TEST_SQLSERVER', $priorSql, 'Process')
    $afterJson = Get-RepositorySnapshot | ConvertTo-Json -Depth 8
    $afterJson | Set-Content -LiteralPath (Get-ChildPath $root 'repository-after.json') -Encoding UTF8
    $intact = $beforeJson -ceq $afterJson
[ordered]@{ repositoryIntact = $intact; baselineBuild = $baselineBuild; classifierControls = $classifierControls.Count; groups = @($results.ToArray()) } | ConvertTo-Json -Depth 14 |
        Set-Content -LiteralPath (Get-ChildPath $root 'results.json') -Encoding UTF8
    if (!$intact) { throw 'Repository changed during the run. Inspect both snapshots.' }
}
$results | ForEach-Object { '{0}: {1}' -f $_.group, $_.status }
