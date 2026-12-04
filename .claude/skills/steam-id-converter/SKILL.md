---
name: steam-id-converter
description: Maintain the VB.NET WPF edition of Steam ID Converter on .NET 8 for Windows. Use for code, UI, review, tests, settings, documentation, CI and releases. Windows Forms is archived.
---

# Steam ID Converter

Read the [coding standards](references/coding-standards.md), [repository map](references/repository-and-standards.md) and [regression history](references/lessons-and-regressions.md) before editing. Read all references for a full audit. For a focused task, also load the applicable guides below.

- [Conversion and parsing](references/conversion-and-parser.md)
- [Presets and settings](references/presets-and-settings.md)
- [WPF layout and interaction](references/wpf-ui.md)
- [Tests and verification](references/testing-and-verification.md)
- [Delivery and release](references/delivery-and-release.md)

## Workflow

1. Confirm the checkout, requested scope and existing edits. Resolve application and test paths under `Source/WPF (new)/` only. Leave `Source/Windows Forms (legacy)/` untouched.
2. Inspect callers and tests. Keep conversion and persistence independent of WPF. Preserve public contracts and user settings. Reproduce reported defects when possible and identify unverified hypotheses.
3. Make the smallest coherent change. Cover behavior changes with regression tests against production code. Keep test data local to each fixture.
4. Check the diff, links and relevant release paths. Run applicable checks unless the user requests static review. Report what actually ran, failures and remaining Windows checks. Follow the requested delivery format.
