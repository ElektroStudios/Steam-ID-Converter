# Apply the WPF changes

Extract the source files in this ZIP over the root of the supplied main snapshot, preserving the folder structure. Remove the following legacy WinForms files from that snapshot.

- `Source/Steam ID Converter/Helpers/ControlBorderPainter.vb`
- `Source/Steam ID Converter/My Project/Application.Designer.vb`
- `Source/Steam ID Converter/My Project/Application.myapp`
- `Source/Steam ID Converter/My Project/Resources.Designer.vb`
- `Source/Steam ID Converter/My Project/Resources.resx`
- `Source/Steam ID Converter/Resources/theme-switch.png`
- `Source/Steam ID Converter/UI/Form1.Designer.vb`
- `Source/Steam ID Converter/UI/Form1.resx`
- `Source/Steam ID Converter/UI/Form1.vb`
- `Source/Steam ID Converter/Win32/Constants.vb`
- `Source/Steam ID Converter/Win32/NativeMethods.vb`

Open `Source/Steam ID Converter.sln` in Visual Studio with the .NET desktop development workload and the .NET 8 SDK. Set **Steam ID Converter** as the startup project and press F5.

An existing `user.config` uses the same format and lookup rules. Keep the same working directory if you rely on a portable configuration.
