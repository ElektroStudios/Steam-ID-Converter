# WPF layout and interaction

## Window and resources

- Preserve the compact, height-to-content window. The title uses the assembly version without a v prefix. Keep nonzero build and revision components when present.
- Match WindowChrome.CaptionHeight and the visible caption (32 DIPs). Minimize and Close are rectangular, 46 DIPs wide, stretched to both vertical edges. Close reaches the right edge. Preserve transparent hit surfaces, IsHitTestVisibleInChrome, SystemCommands, Focusable=False and IsTabStop=False. Keep the remaining caption draggable. The window allows minimization only.
- Use an opaque main window, Display formatting, ClearType, layout rounding, device pixel snapping and the PerMonitorV2 manifest. Avoid bitmap scaling or effects over text. Preserve rounded fields, popup, panels and appearance choices. Test actual DPI transitions.
- App.ApplyTheme replaces merged dictionary zero. Keep the palette first and Controls.xaml second. Use DynamicResource for changing brushes. Check both palettes for the same keys. Keep geometry and font metrics in shared styles.
- The five text boxes and closed preset selector share FieldBrush and a visible FieldBorderBrush. Only the disabled Steam ID input uses DisabledIdBrush. Keep light panels distinct from fields. Minimize changes fill on hover. Close uses opaque red on hover.
- Only the checked appearance choice keeps the accent outline after focus moves. Verify both directions after hover and keyboard navigation.

## Interaction

- Keep Steam ID visible and enabled only at preset index zero. The closed, unfocused selector handles wheel steps over it without taking focus. Clamp at the ends. Leave focused and expanded behavior to WPF. Returning to None must not force focus into the input.
- Blank input clears results and restores the hint. Invalid nonblank input clears results and shows `Invalid Steam ID format.` with a shared two-DIP outline and semibold hint. A valid value restores all four representations. Clearing errors must restore inherited styling.
- Keep matching text box typography and minimum heights. Align Decimal and Hexadecimal. Empty results contain no placeholder, accept no caret and disable Copy. Populated results stay read-only and selectable. Leave context menus to WPF.
- Each Copy action targets its own value. Success feedback expires after 2.5 seconds. Restart the timer on repeated copies, cancel pending feedback on status changes and detach on close. Preserve accessible names and live announcements. Keep the GitHub link on the left away from Copy.
