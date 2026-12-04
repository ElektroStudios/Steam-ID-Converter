# Repository map

The maintained solution is `Source/WPF (new)/Steam ID Converter.sln`. Its two SDK projects have empty root namespaces, `Option Strict On`, `Option Explicit On` and `Option Infer Off`. Both target `net8.0-windows`. Check project files for current package versions.

## Steam ID Converter

- `Steam ID Converter.vbproj` builds a WPF WinExe. `SteamIDConverter.App` starts via `Application.xaml` and `Application.xaml.vb`. Preserve the startup URI, application icon and manifest.
- `UI/MainWindow.xaml` owns layout. Its code-behind coordinates input, commands, clipboard, feedback and settings. `UI/Themes/Controls.xaml` holds shared styles. The Light and Dark dictionaries supply matching brush keys.
- `Helpers/SteamUtil.vb` performs offline unsigned conversion. `SteamIdParser.vb` implements input policy and `SteamIdParseResult.vb` exposes formatted values. `PresetParser.vb` parses ordered name/value rows.
- `Helpers/FlexibleSettingsProvider.vb` handles XML and paths. `SettingsProvider_Init.vb` configures MySettings. Preserve the generator relationship between `My Project/Settings.settings` and `Settings.Designer.vb` and the defaults in `App.config`.

## Steam ID Converter.Tests

The MSTest project references the sibling application. Helper tests cover numeric logic, presets and persistence. UI tests load compiled production styles. Inspect the solution and ProjectReference before moving paths.

## Archived code

`Source/Windows Forms (legacy)/` contains another solution with the same names. It is historical reference only. Never run recursive solution discovery or copy the old Form1, application framework, designer resources or native border painter into WPF. SDK default globs can compile stray VB files even when the project file looks correct.
