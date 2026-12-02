# Repository and engineering baseline

## Verified snapshot
- Repository: https://github.com/ElektroStudios/Steam-ID-Converter ; main at `3fed4dc8784ddb17b0b21859d44a7f77ee1d73b3` (43 commit messages/bodies examined). Uploaded snapshot matches all 29 compared source/project/configuration/documentation/CI Git blob hashes after CRLF-to-LF normalization. Local clone was blocked by DNS; remote history/tree obtained read-only through GitHub. No build or test run in this skill preparation.
- Version 1.3.3, solution `Source/Steam ID Converter.sln`. Both projects are SDK-style `net8.0-windows` with `UseWindowsForms=true`, empty RootNamespace. App is WinExe, StartupObject Sub Main, MyType WindowsForms, VB application framework. Tests are non-packable and reference the real app. Do not create a second source implementation just for tests.
- App has no explicit PackageReference; test packages Microsoft.NET.Test.Sdk 18.11.0, MSTest.TestAdapter and MSTest.TestFramework 4.5.2. No packages.config or direct System.Resources.Extensions reference. Do not add a resource serializer dependency to fix an unrelated problem. Sonar uses dotnet build (not a legacy net48 resource override).
- App project relies on default VB compiler options; handwritten files explicitly use Strict On, Explicit On, Infer Off; tests declare all three project-wide. All 20 inspected VB files use UTF-8 BOM and CRLF. SDK automatically includes new .vb files. No explicit PlatformTarget in app project: inspect real output if making architecture claims.
- Preserve generated `My Project/Application.Designer.vb`, `Resources.Designer.vb`, `Settings.Designer.vb`, .myapp, .settings and resx relationships. Use `SettingsProvider_Init.vb` partial MySettings for provider initialization. Form1.Designer.vb is designer-owned; modify only when explicitly necessary and authorized.

## Responsibility map
- `Helpers/SteamUtil.vb`: unsigned account ID conversion and public range constants; no network or installed Steam required for these methods despite historical generic remarks.
- `Helpers/SteamIdParser.vb`, `SteamIdParseResult.vb`: input parsing and immutable value representation, independent of controls. `PresetParser.vb`: structural parsing of stored name/value pairs.
- `UI/Form1.vb`: event-driven UI, preset binding, error state, four output fields, theme selection and fixed repository link. Designer and resources define layout.
- `Helpers/FlexibleSettingsProvider.vb`: reusable SettingsProvider and SettingsDirectoryNameFlags; `SettingsProvider_Init.vb`, `My Project/Settings.settings`, `App.config`: persistence binding and defaults. Preserve existing public surface unless change requested.
- `Helpers/ControlBorderPainter.vb`: NativeWindow subclassing and GDI painting; `Win32/NativeMethods.vb`, `Constants.vb`: native declarations. They are local code, not a dependency on another DevCase repository.
- Tests in `Source/Steam ID Converter.Tests/Helpers/`: SteamUtil, SteamIdParser, SteamIdParseResult, PresetParser and FlexibleSettingsProvider. No current Form1, ControlBorderPainter or native ABI test classes in this snapshot.
- `Docs/CHANGELOG.md` records user-visible fixes and source-code improvements. `README.md` documents the current utility. Keep artifact/release instructions grounded in actual repository configuration.

Apply the full `coding-standards.md`; net48-specific prohibitions do not apply to this net8 project. Preserve documented TryParse false results, optional settings, native lifecycle guards and deliberate fallback contracts rather than replacing them with indiscriminate exceptions.
