# Regression history

## Conversion

- The previous strict upper bound rejected 4294967295 and 0xFFFFFFFF while accepting the equivalent SteamID64. Keep the inclusive maximum in both directions.
- Direct zero and the encoded base once produced different validation results. Reject both at the input boundary and retain zero in the conversion API.

## Migration and UI

- Old WinForms files left inside an SDK WPF project caused missing Form, drawing, event and override errors. Inspect compile items and directory boundaries first. Adding WinForms dependencies would conceal a mixed source tree.
- The MSTest host once raised “The URI prefix is not recognized” before either style assertion ran. Use Application.LoadComponent with a relative assembly-qualified component URI derived from the actual MainWindow assembly. Exercise the compiled resources without launching App.
- Theme selection survives lost focus through IsChecked. Empty results use IsEnabled to prevent a caret. The synthetic None row is identified by index. Earlier WinForms focus behavior is obsolete.
- Palette-specific validation thickness and weight made errors look different across themes. Keep shared geometry and typography. Check both palettes, rounded corners and all caption edges at fractional scaling.
- A solution build cannot verify visual quality or test discovery. Check the TRX and inspect the running window separately.

## Persistence risks to investigate only when in scope

- Relative configuration paths depend on the working directory. Fallback may reach LocalApplicationData. Confine fixtures before writing.
- The provider writes directly and falls back to defaults on read failures. Preserve existing files when investigating malformed XML or interrupted writes. An empty StringCollection currently reads back as defaults.
- ACL checks are approximate. Avoid changing machine permissions. Hash-based directory suffixes may vary with the module identity across builds.

## Releases

- Both editions use identical project names. Qualify the source root in every CI stage and publish the application project alone. Inspect the archive for test binaries and local settings. Historical screenshots and installer payloads require independent version checks.
