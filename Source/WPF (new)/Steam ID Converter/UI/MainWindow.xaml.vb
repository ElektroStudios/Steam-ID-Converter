#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Specialized
Imports System.ComponentModel
Imports System.Configuration
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security
Imports System.Windows
Imports System.Windows.Automation.Peers
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Threading

Imports SteamIDConverter.Helpers

#End Region

#Region " MainWindow "

Namespace SteamIDConverter

    ''' <summary>
    ''' Coordinates preset selection, live conversion, and the window's appearance.
    ''' </summary>
    Partial Public NotInheritable Class MainWindow
        Inherits Window

        ''' <summary>
        ''' The repository opened by the GitHub button.
        ''' </summary>
        Private Const RepositoryUrl As String = "https://github.com/ElektroStudios/Steam-ID-Converter"

        ''' <summary>
        ''' The input instructions shown when there is no validation error.
        ''' </summary>
        Private Const DefaultInputHint As String = "Enter a decimal or hexadecimal (0x) ID"

        ''' <summary>
        ''' Controls how long a successful copy remains visible.
        ''' </summary>
        Private ReadOnly copyStatusTimer As New DispatcherTimer With {.Interval = TimeSpan.FromSeconds(2.5)}

        ''' <summary>
        ''' Initializes a new instance of the <see cref="MainWindow"/> class.
        ''' </summary>
        Public Sub New()
            Me.InitializeComponent()
            AddHandler Me.copyStatusTimer.Tick, AddressOf Me.CopyStatusElapsed
            Dim assemblyVersion As Version = GetType(MainWindow).Assembly.GetName().Version
            Dim versionComponents As Integer = If(assemblyVersion.Revision > 0, 4, If(assemblyVersion.Build > 0, 3, 2))
            Me.Title = $"{Me.Title} {assemblyVersion.ToString(versionComponents)}"
            Me.InputHint.Text = MainWindow.DefaultInputHint

            Me.CommandBindings.Add(New CommandBinding(SystemCommands.MinimizeWindowCommand, AddressOf Me.MinimizeWindow))
            Me.CommandBindings.Add(New CommandBinding(SystemCommands.CloseWindowCommand, AddressOf Me.CloseWindow))

            Me.UpdateThemeSelection()
            AddHandler Me.InputBox.TextChanged, AddressOf Me.InputChanged
            AddHandler Me.PresetBox.SelectionChanged, AddressOf Me.PresetChanged
            AddHandler Me.PresetBox.PreviewMouseWheel, AddressOf MainWindow.PresetMouseWheel
            Me.PresetBox.ItemsSource = LoadPresets()
            Me.PresetBox.SelectedIndex = 0
        End Sub

        ''' <summary>
        ''' Builds the preset list in storage order, with manual entry as the first choice.
        ''' </summary>
        ''' <returns>The presets available for selection.</returns>
        Private Shared Function LoadPresets() As List(Of KeyValuePair(Of String, String))
            Dim presets As New List(Of KeyValuePair(Of String, String)) From {
                New KeyValuePair(Of String, String)("None", String.Empty)
            }

            Dim storedPresets As StringCollection = My.Settings.Presets
            If storedPresets IsNot Nothing Then
                presets.AddRange(PresetParser.ParsePresetLines(storedPresets.Cast(Of String)()))
            End If

            Return presets
        End Function

        ''' <summary>
        ''' Displays the preset and enables manual entry only for the None option.
        ''' </summary>
        ''' <param name="sender">The preset selector.</param>
        ''' <param name="e">The selection change data.</param>
        Private Sub PresetChanged(sender As Object, e As SelectionChangedEventArgs)
            If Me.PresetBox.SelectedIndex < 0 Then
                Return
            End If

            Dim preset As KeyValuePair(Of String, String) =
                DirectCast(Me.PresetBox.SelectedItem, KeyValuePair(Of String, String))

            Me.InputBox.IsEnabled = Me.PresetBox.SelectedIndex = 0
            Me.InputBox.Text = preset.Value
        End Sub

        ''' <summary>
        ''' Moves the selection with the mouse wheel when the preset list is closed and unfocused.
        ''' </summary>
        ''' <param name="sender">The preset selector.</param>
        ''' <param name="e">The mouse wheel movement.</param>
        Private Shared Sub PresetMouseWheel(sender As Object, e As MouseWheelEventArgs)
            Dim selector As ComboBox = DirectCast(sender, ComboBox)
            If selector.IsDropDownOpen OrElse selector.IsKeyboardFocusWithin OrElse
               selector.Items.Count = 0 OrElse e.Delta = 0 Then
                Return
            End If

            Dim stepBy As Integer = If(e.Delta < 0, 1, -1)
            selector.SelectedIndex = Math.Clamp(selector.SelectedIndex + stepBy, 0, selector.Items.Count - 1)
            e.Handled = True
        End Sub

        ''' <summary>
        ''' Replaces all outputs and the input message as the ID changes.
        ''' </summary>
        ''' <param name="sender">The Steam ID input field.</param>
        ''' <param name="e">The text change data.</param>
        Private Sub InputChanged(sender As Object, e As TextChangedEventArgs)
            Dim value As String = Me.InputBox.Text
            Dim result As SteamIdParseResult
            Dim valid As Boolean = SteamIdParser.TryParse(value, result)
            Dim invalid As Boolean = Not valid AndAlso Not String.IsNullOrWhiteSpace(value)

            Me.Decimal32.Text = If(valid, result.SteamID32Decimal, String.Empty)
            Me.Hex32.Text = If(valid, result.SteamID32Hexadecimal, String.Empty)
            Me.Decimal64.Text = If(valid, result.SteamID64Decimal, String.Empty)
            Me.Hex64.Text = If(valid, result.SteamID64Hexadecimal, String.Empty)

            Me.InputBox.Tag = If(invalid, "Invalid", String.Empty)
            If invalid Then
                Me.InputHint.SetResourceReference(TextBlock.ForegroundProperty, "ErrorBrush")
                Me.InputHint.FontWeight = FontWeights.SemiBold
            Else
                Me.InputHint.ClearValue(TextBlock.ForegroundProperty)
                Me.InputHint.ClearValue(TextBlock.FontWeightProperty)
            End If
            SetLiveText(Me.InputHint, If(invalid, "Invalid Steam ID format.", MainWindow.DefaultInputHint))
            Me.SetStatus(String.Empty)
        End Sub

        ''' <summary>
        ''' Persists and applies the selected appearance.
        ''' </summary>
        ''' <param name="sender">The selected appearance option.</param>
        ''' <param name="e">The button click data.</param>
        Private Sub ThemeChanged(sender As Object, e As RoutedEventArgs)
            Dim useDarkTheme As Boolean = ReferenceEquals(sender, Me.DarkMode)
            Dim previousTheme As Boolean = My.Settings.UseDarkTheme
            If useDarkTheme = previousTheme Then
                Return
            End If

            Try
                My.Settings.UseDarkTheme = useDarkTheme
                My.Settings.Save()
            Catch ex As Exception When IsSettingsFailure(ex)
                My.Settings.UseDarkTheme = previousTheme
                Me.UpdateThemeSelection()
                Me.ReportFailure("Could not save appearance.", ex)
                Return
            End Try

            DirectCast(Application.Current, App).ApplyTheme(useDarkTheme)
            Me.SetStatus(String.Empty)
        End Sub

        ''' <summary>
        ''' Synchronizes the appearance selector with the effective preference.
        ''' </summary>
        Private Sub UpdateThemeSelection()
            Dim useDarkTheme As Boolean = My.Settings.UseDarkTheme
            Me.LightMode.IsChecked = Not useDarkTheme
            Me.DarkMode.IsChecked = useDarkTheme
        End Sub

        ''' <summary>
        ''' Copies the complete value associated with the selected result.
        ''' </summary>
        ''' <param name="sender">The result's copy button.</param>
        ''' <param name="e">The button click data.</param>
        Private Sub CopyResult(sender As Object, e As RoutedEventArgs)
            Dim button As Button = DirectCast(sender, Button)

            Try
                Clipboard.SetText(DirectCast(button.Tag, String))
                Me.SetStatus("Copied to clipboard.")
                Me.copyStatusTimer.Start()
            Catch ex As ExternalException
                Me.ReportFailure("Could not copy to clipboard.", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Stops any pending expiry and displays the current status.
        ''' </summary>
        ''' <param name="message">The status text to display.</param>
        Private Sub SetStatus(message As String)
            Me.copyStatusTimer.Stop()
            SetLiveText(Me.StatusText, message)
        End Sub

        ''' <summary>
        ''' Clears the clipboard confirmation when its display interval elapses.
        ''' </summary>
        ''' <param name="sender">The clipboard status timer.</param>
        ''' <param name="e">The timer event data.</param>
        Private Sub CopyStatusElapsed(sender As Object, e As EventArgs)
            Me.SetStatus(String.Empty)
        End Sub

        ''' <summary>
        ''' Opens the repository in the user's default browser.
        ''' </summary>
        ''' <param name="sender">The GitHub button.</param>
        ''' <param name="e">The button click data.</param>
        Private Sub OpenRepository(sender As Object, e As RoutedEventArgs)
            Try
                Using browser As Process = Process.Start(New ProcessStartInfo(RepositoryUrl) With {.UseShellExecute = True})
                End Using
                Me.SetStatus(String.Empty)
            Catch ex As Win32Exception
                Me.ReportFailure("Could not open GitHub.", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Minimizes the window through the system command.
        ''' </summary>
        ''' <param name="sender">The command target.</param>
        ''' <param name="e">The command execution data.</param>
        Private Sub MinimizeWindow(sender As Object, e As ExecutedRoutedEventArgs)
            SystemCommands.MinimizeWindow(Me)
        End Sub

        ''' <summary>
        ''' Closes the window through the system command.
        ''' </summary>
        ''' <param name="sender">The command target.</param>
        ''' <param name="e">The command execution data.</param>
        Private Sub CloseWindow(sender As Object, e As ExecutedRoutedEventArgs)
            SystemCommands.CloseWindow(Me)
        End Sub

        ''' <summary>
        ''' Writes the default user.config on first close so the preset list can be customized.
        ''' </summary>
        ''' <param name="e">The cancellation data for closing the window.</param>
        Protected Overrides Sub OnClosing(e As CancelEventArgs)
            MyBase.OnClosing(e)
            If e.Cancel Then
                Return
            End If

            Try
                If Not File.Exists(FlexibleSettingsProvider.EffectiveConfigFilePath) Then
                    My.Settings.Save()
                End If
            Catch ex As Exception When IsSettingsFailure(ex)
                Debug.WriteLine(ex)
                Dim answer As MessageBoxResult =
                    MessageBox.Show(Me, "Could not create user.config.", Me.Title, MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try
        End Sub

        ''' <summary>
        ''' Releases the timer when the window closes.
        ''' </summary>
        ''' <param name="e">The window close event data.</param>
        Protected Overrides Sub OnClosed(e As EventArgs)
            Me.copyStatusTimer.Stop()
            RemoveHandler Me.copyStatusTimer.Tick, AddressOf Me.CopyStatusElapsed
            MyBase.OnClosed(e)
        End Sub

        ''' <summary>
        ''' Identifies configuration and storage failures that can be reported in the user interface.
        ''' </summary>
        ''' <param name="failure">The exception raised while saving settings.</param>
        ''' <returns>Whether the error is an expected settings failure.</returns>
        Private Shared Function IsSettingsFailure(failure As Exception) As Boolean
            Return TypeOf failure Is ConfigurationErrorsException OrElse TypeOf failure Is IOException OrElse
                   TypeOf failure Is UnauthorizedAccessException OrElse TypeOf failure Is SecurityException OrElse
                   TypeOf failure Is InvalidOperationException
        End Function

        ''' <summary>
        ''' Logs the technical error and displays a concise message in the status area.
        ''' </summary>
        ''' <param name="message">The user-facing error message.</param>
        ''' <param name="failure">The exception associated with the failure.</param>
        Private Sub ReportFailure(message As String, failure As Exception)
            Debug.WriteLine(failure)
            Me.SetStatus(message)
        End Sub

        ''' <summary>
        ''' Displays a message and notifies assistive technology when the text changes.
        ''' </summary>
        ''' <param name="element">The live text element.</param>
        ''' <param name="message">The new message.</param>
        Private Shared Sub SetLiveText(element As TextBlock, message As String)
            If String.Equals(element.Text, message, StringComparison.Ordinal) Then
                Return
            End If

            element.Text = message
            If element.IsLoaded AndAlso AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged) Then
                Dim peer As AutomationPeer = UIElementAutomationPeer.CreatePeerForElement(element)
                peer.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged)
            End If
        End Sub

    End Class

End Namespace

#End Region
