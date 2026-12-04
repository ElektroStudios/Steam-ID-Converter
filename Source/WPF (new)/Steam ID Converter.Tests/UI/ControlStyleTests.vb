#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Windows
Imports System.Windows.Controls

Imports Microsoft.VisualStudio.TestTools.UnitTesting

#End Region

#Region " ControlStyleTests "

Namespace SteamIDConverter.Tests.UI

    ''' <summary>
    ''' Verifies the interaction settings applied by the converter's WPF styles.
    ''' </summary>
    <TestClass>
    Public NotInheritable Class ControlStyleTests

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ControlStyleTests"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

        ''' <summary>
        ''' Checks that the caption actions cannot take focus by mouse or tab navigation.
        ''' </summary>
        <STATestMethod>
        Public Sub CaptionButtons_CannotTakeKeyboardFocus()
            Dim styles As ResourceDictionary = LoadControlStyles()

            For Each key As String In {"MinimizeButton", "CloseButton"}
                Dim button As New Button With {.Style = DirectCast(styles(key), Style)}
                Assert.IsFalse(button.Focusable, key)
                Assert.IsFalse(button.IsTabStop, key)
            Next
        End Sub

        ''' <summary>
        ''' Checks that a result can take focus only while it contains a value.
        ''' </summary>
        <STATestMethod>
        Public Sub ResultField_IsEnabledOnlyWhenPopulated()
            Dim styles As ResourceDictionary = LoadControlStyles()
            Dim result As New TextBox With {.Style = DirectCast(styles("ResultField"), Style)}

            Assert.IsTrue(result.IsReadOnly)
            Assert.IsFalse(result.IsEnabled)

            result.Text = "76561197960265729"
            Assert.IsTrue(result.IsEnabled)

            result.Text = String.Empty
            Assert.IsFalse(result.IsEnabled)
        End Sub

        ''' <summary>
        ''' Loads the production control styles without starting the application or reading user settings.
        ''' </summary>
        ''' <returns>The converter's control styles.</returns>
        Private Shared Function LoadControlStyles() As ResourceDictionary
            Dim assemblyName As String = GetType(MainWindow).Assembly.GetName().Name
            Dim resourceUri As New Uri($"/{assemblyName};component/UI/Themes/Controls.xaml", UriKind.Relative)
            Return DirectCast(Application.LoadComponent(resourceUri), ResourceDictionary)
        End Function

    End Class

End Namespace

#End Region
