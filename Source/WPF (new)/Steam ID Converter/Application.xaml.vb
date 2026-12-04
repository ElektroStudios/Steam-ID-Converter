#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Windows

#End Region

#Region " App "

Namespace SteamIDConverter

    ''' <summary>
    ''' Loads the saved appearance before creating the converter window.
    ''' </summary>
    Partial Public NotInheritable Class App
        Inherits Application

        ''' <summary>
        ''' Initializes a new instance of the <see cref="App"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

        ''' <summary>
        ''' Applies the saved appearance before the startup window is displayed.
        ''' </summary>
        ''' <param name="e">The application startup data.</param>
        Protected Overrides Sub OnStartup(e As StartupEventArgs)
            Me.ApplyTheme(My.Settings.UseDarkTheme)
            MyBase.OnStartup(e)
        End Sub

        ''' <summary>
        ''' Replaces the palette used by dynamic brush resources.
        ''' </summary>
        ''' <param name="useDarkTheme">Whether to use the dark palette.</param>
        Friend Sub ApplyTheme(useDarkTheme As Boolean)
            Dim themeName As String = If(useDarkTheme, "Dark", "Light")
            Dim palette As New ResourceDictionary With {
                .Source = New Uri($"UI/Themes/{themeName}.xaml", UriKind.Relative)
            }

            Me.Resources.MergedDictionaries(0) = palette
        End Sub

    End Class

End Namespace

#End Region
