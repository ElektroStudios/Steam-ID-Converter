---
name: steam-id-converter
description: Maintain Steam ID Converter, the VB.NET .NET 8 Windows WinForms application for offline SteamID32/64 conversion. Use for code changes, review, debugging, parser/preset contracts, settings, native painting, tests, documentation and release work.
---

# Steam ID Converter engineering protocol

## Required reading
Read [coding standards](references/coding-standards.md) in full for every task. Read [repository baseline](references/repository-and-standards.md) and [historical lessons](references/lessons-and-regressions.md) before editing. Load the relevant references below; read all of them for a full review or cross-cutting change.

- [Conversion and parser](references/conversion-and-parser.md): exact integer ranges, zero policy, formats, parsing and value equality.
- [Presets and settings](references/presets-and-settings.md): parsing, configuration schema, path resolution, flags, ACL and isolation.
- [UI and native painting](references/ui-and-native-painting.md): Form1, theme, subclassing, native signatures and resource ownership.
- [Testing and verification](references/testing-and-verification.md): suite contracts, fixtures, Windows verification and limits.
- [Delivery and release](references/delivery-and-release.md): version, CI, changed-only delivery and Git boundaries.

## Execution protocol
1. Inspect actual source, callers, project files, tests, relevant history and current worktree. Treat historical conversation as evidence, not a replacement for current source. Distinguish confirmed behavior, proposed fix and unverified candidate.
2. Define scope, protect existing public API and application semantics. Do not broaden numeric format support, change preset defaults or move settings silently. Preserve strict VB conventions and actual net8/MSTest versions. Do not import code or rules from unrelated projects.
3. Fix at source, add meaningful regression tests for changed behavior. Keep pure logic independent of UI; isolate state and disk writes. For native changes verify ABI and owner-thread lifecycle. Never touch real user.config or external windows during ordinary tests.
4. Review diff for unrelated edits, disposal, numeric boundaries, culture, settings migration, designer integrity and regressions. Use actual build/tests when authorized and feasible; preserve static-only restrictions. Report exact verification limits; do not fabricate results or weaken tests to hide defects.
5. Follow delivery/version rules. Never stage private notes, commit or publish without authorization. Keep project skill technical content identical between local provider copies.
