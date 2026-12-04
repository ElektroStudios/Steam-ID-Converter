# Testing and verification

## Suite

Run the MSTest project under `Source/WPF (new)/Steam ID Converter.Tests`. It references the production WPF project. Keep assembly-level DoNotParallelize because culture and provider configuration are shared. Check actual package references and discovered tests instead of maintaining counts here.

- Helper tests cover conversion, parser equivalence, result formatting, preset parsing and provider behavior.
- `UI/ControlStyleTests.vb` uses STATestMethod and Application.LoadComponent to exercise caption focus and empty/populated read-only results. Keep production resources and a relative component URI. Avoid starting App or accessing real My.Settings in these tests.

## Regression strategy
- Test actual production methods and comparers, not copies of logic or self-fulfilling assertions. Use independent expected vectors and real error contracts. Test UInteger.MaxValue, zero policy divergence, base±1/max±1, ULong overflow, leading plus/hex whitespace as actual NumberStyles permits, culture restoration, ByRef failure reset.
- For provider, preserve `TestInitialize`/`TestCleanup` save/restore of BaseDirectoryPath, DirectoryName, DirectoryNameFlags, FileName, HashAlgorithmType, HashLength. GUID-named subdirectory of temp, isolated `test.config`, delete only owned fixture. Test invalid ACL/fallback with a safe injectable boundary or disposable VM, not by altering real ACLs. Confirm resolved path is inside fixture before calling SetPropertyValues. Restore culture/current directory and global state in Finally; no automatic parallelization.
- Construct SettingsProperty with explicit serialization mode after construction if needed; assert actual serialize mode, not merely constructor argument. Include independent hash vectors, odd/max length, invalid algorithm type/length when changing hashing, malformed XML/permission failure separately, empty collection round-trip and preservation on write failure. Do not lock defects into tests simply because current behavior is tested; update expectation with justified fix.
- For additional WPF tests use owned controls on STA and isolate all settings before constructing MainWindow. Avoid accessing the real clipboard or launching a browser in unattended tests. Check the [interaction guide](wpf-ui.md) manually on Windows at 100%, 110%, 125% and 150%, including moving between monitors, switching themes with invalid input, clicking caption edges, scrolling to None and repeated copies.
- Use MSTest v4-specific assertions (ThrowsExactly, HasCount, IsEmpty, AreSequenceEqual, Contains as appropriate), preserve semantics, document exclusions. Do not introduce xUnit or a redundant wrapper solely to make tests easy. Preserve English docs and namespaces. Tests should exercise application-specific logic, not .NET framework primitives in isolation.

## Windows verification procedure
Run from repository root with .NET 8 Windows Desktop runtime and appropriate SDK installed (honor explicit static-only requests). Build actual solution before testing; use actual exit codes, TRX and test discovery. Example PowerShell 5.1:

```powershell
$solution = Join-Path (Get-Location) 'Source\WPF (new)\Steam ID Converter.sln'
$results = Join-Path (Get-Location) ('TestResults' + [Guid]::NewGuid().ToString('N'))
dotnet restore "$solution"
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
dotnet build "$solution" -c Release --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$testProject = 'Source\WPF (new)\Steam ID Converter.Tests\Steam ID Converter.Tests.vbproj'
dotnet test "$testProject" -c Release --no-build --results-directory "$results" --logger 'trx;LogFileName=SteamIDConverter.trx'
$testExitCode = $LASTEXITCODE
if ($testExitCode -ne 0) { throw "Tests failed: $testExitCode" }
[xml]$trx = Get-Content -LiteralPath (Join-Path $results 'SteamIDConverter.trx') -Raw -ErrorAction Stop
$trx.TestRun.ResultSummary.Counters | Format-List
if ([int]$trx.TestRun.ResultSummary.Counters.executed -lt 1) { throw 'No tests executed.' }

```

This procedure is not a result. Verify nonzero discovery and report passed/failed/skipped/inconclusive, build warnings and exact target/environment. A Linux cross-build with EnableWindowsTargeting or a source-linked portable harness is not native execution and must be identified separately. No dependency changes, runtime downloads or test-only production forks merely to claim success. Manual visual verification remains separate. Never run the application window or settings persistence in unattended environments without isolation.
