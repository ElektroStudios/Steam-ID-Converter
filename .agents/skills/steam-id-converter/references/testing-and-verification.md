# Testing and verification

## Actual suite
- `Source/Steam ID Converter.Tests/Steam ID Converter.Tests.vbproj`: SDK MSTest 4.5.2, Test SDK 18.11.0, net8.0-windows, WindowsForms, project reference. AssemblyInfo declares DoNotParallelize because culture and provider shared configuration are mutated. Keep this unless isolation is demonstrably redesigned.
- Attribute counts in inspected source (not executed/discovered totals): SteamUtilTests 11 TestMethod/30 DataRow; SteamIdParserTests 10/62; SteamIdParseResultTests 8/7; PresetParserTests 9/12; FlexibleSettingsProviderTests 25/18. Total 63 methods, 129 DataRow. Do not add methods and rows to infer runtime total without grouping; count discovery/TRX instead.
- Existing conversion tests include independent known values, inclusive boundaries, round trips, out-of-range ParamName. Parser tests check four equivalent forms, culture independence (es-ES/ar-SA/fa-IR/tr-TR), reset results and invalid values. Result tests cover equality/format. Preset tests cover first separator, empty parts, malformed lines, order and defaults. Provider tests cover path/name/hash flags, defaults/corrupt/missing XML, StringCollection and scalar round trips, overwrite and structure.
- Historical attached conversation reports 131 portable cases passed on Linux from same-source harness and full Release build, but provider tests not run there. This is historical evidence only. No tests were run for this skill. No Form1/ControlBorderPainter/ABI tests currently exist in this snapshot; do not claim coverage from other historical projects.

## Regression strategy
- Test actual production methods and comparers, not copies of logic or self-fulfilling assertions. Use independent expected vectors and real error contracts. Test UInteger.MaxValue, zero policy divergence, base±1/max±1, ULong overflow, leading plus/hex whitespace as actual NumberStyles permits, culture restoration, ByRef failure reset.
- For provider, preserve `TestInitialize`/`TestCleanup` save/restore of BaseDirectoryPath, DirectoryName, DirectoryNameFlags, FileName, HashAlgorithmType, HashLength. GUID-named subdirectory of temp, isolated `test.config`, delete only owned fixture. Test invalid ACL/fallback with a safe injectable boundary or disposable VM, not by altering real ACLs. Confirm resolved path is inside fixture before calling SetPropertyValues. Restore culture/current directory and global state in Finally; no automatic parallelization.
- Construct SettingsProperty with explicit serialization mode after construction if needed; assert actual serialize mode, not merely constructor argument. Include independent hash vectors, odd/max length, invalid algorithm type/length when changing hashing, malformed XML/permission failure separately, empty collection round-trip and preservation on write failure. Do not lock defects into tests simply because current behavior is tested; update expectation with justified fix.
- Future UI tests: isolated STA with owned form/control handles, prevent production settings initialization/save, dispose on same thread. Check error clearing, output enablement, None/custom focus, preset visibility, repeated dark/light, handle recreation, shared parent hook lifetime and GDI count; explicitly classify visual/native tests and run on real Windows. Avoid fake tests that never invoke changed behavior. Do not mutate actual user.config as a test side effect.
- Use MSTest v4-specific assertions (ThrowsExactly, HasCount, IsEmpty, AreSequenceEqual, Contains as appropriate), preserve semantics, document exclusions. Do not introduce xUnit or a redundant wrapper solely to make tests easy. Preserve English docs and namespaces. Tests should exercise application-specific logic, not .NET framework primitives in isolation.

## Windows verification procedure
Run from repository root with .NET 8 Windows Desktop runtime and appropriate SDK installed (honor explicit static-only requests). Build actual solution before testing; use actual exit codes, TRX and test discovery. Example PowerShell 5.1:

```powershell
$solution = Join-Path (Get-Location) 'Source\Steam ID Converter.sln'
$results = Join-Path (Get-Location) ('TestResults' + [Guid]::NewGuid().ToString('N'))
dotnet restore "$solution"
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
dotnet build "$solution" -c Release --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
dotnet test "$solution" -c Release --no-build --results-directory "$results" --logger 'trx;LogFileName=SteamIDConverter.trx'
$testExitCode = $LASTEXITCODE
Get-ChildItem -LiteralPath $results -Filter '*.trx' | ForEach-Object {
    [xml]$trx = Get-Content -LiteralPath $_.FullName -Raw
    $trx.TestRun.ResultSummary.Counters | Format-List
}
if ($testExitCode -ne 0) { throw "Tests failed: $testExitCode" }
```

This procedure is not a result. Verify nonzero discovery and report passed/failed/skipped/inconclusive, build warnings and exact target/environment. A Linux cross-build with EnableWindowsTargeting or a source-linked portable harness is not native execution and must be identified separately. No dependency changes, runtime downloads or test-only production forks merely to claim success. Manual visual verification remains separate. Never run real form or settings persistence in unattended environments without isolation.
