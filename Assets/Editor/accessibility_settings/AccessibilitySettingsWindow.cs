using System;
using UnityEditor;
using UnityEngine;

namespace UnityAccess
{
    /// <summary>Keyboard and NVDA accessible controls for Unity Access display preferences.</summary>
    public sealed class AccessibilitySettingsWindow : EditorWindow
    {
        private const string Source = nameof(AccessibilitySettingsWindow);
        private const string EditName = "UnityAccessAccessibilityValue";
        private const int FirstColorRow = 5;
        private const int LastColorRow = 16;
        private const int RestoreThemeRow = 17;
        private const int RestoreAllRow = 18;
        private const int RestoreFontRow = 19;
        private const int RowCount = 20;
        private static readonly string[] ColorNames = { "Background colour", "Text colour", "Focus highlight colour", "Focus highlight colour when high contrast is off" };
        private static readonly string[] ComponentNames = { "red", "green", "blue" };
        private Vector2 scroll;
        private Vector2 previewScroll;
        private int selectedRow;
        private int themeChoice;
        private bool choosingTheme;
        private bool editing;
        private bool focusEdit;
        private string status = string.Empty;

        [MenuItem("Unity Access/Accessibility Settings", false, 22)]
        public static void Open()
        {
            try
            {
                AccessibilitySettingsWindow window = GetWindow<AccessibilitySettingsWindow>();
                window.titleContent = new GUIContent("Accessibility Settings");
                window.minSize = new Vector2(480, 380);
                window.Show();
                window.Focus();
                window.Announce("Accessibility Settings. Up and Down navigate; Enter activates or edits; Escape cancels.");
            }
            catch (Exception exception) { PluginErrorLog.Write(Source, exception); }
        }

        private void OnGUI()
        {
            try
            {
                AccessibleEditorStyles.DrawWindowBackground(position);
                HandleKeyboard(Event.current);
                DrawWindow();
            }
            catch (Exception exception)
            {
                PluginErrorLog.Write(Source, exception);
                Announce("Accessibility Settings encountered an error. See debug.txt.");
            }
        }

        private void DrawWindow()
        {
            float rowHeight = AccessibleEditorStyles.RowHeight + 4;
            GUILayout.Label("Accessibility Settings", AccessibleEditorStyles.BoldLabelStyle);
            GUILayout.Label(choosingTheme ? "Choose a theme with Up or Down; Enter applies; Escape cancels." : editing ? "Enter commits the number; Escape leaves the field." : "Up or Down moves; Enter activates; Escape closes.", AccessibleEditorStyles.WrapLabelStyle);
            if (!string.IsNullOrEmpty(status)) GUILayout.Label(status, AccessibleEditorStyles.WrapLabelStyle);
            bool sideBySide = position.width >= 740;
            if (sideBySide) EditorGUILayout.BeginHorizontal();
            if (sideBySide) scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.MinWidth(320));
            else scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(Mathf.Max(100, (position.height - 70) * 0.55f)));
            for (int index = 0; index < RowCount; index++) DrawRow(index, rowHeight);
            EditorGUILayout.EndScrollView();
            if (sideBySide)
            {
                previewScroll = EditorGUILayout.BeginScrollView(previewScroll, GUILayout.Width(290));
                DrawPreview(270);
                EditorGUILayout.EndScrollView();
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                previewScroll = EditorGUILayout.BeginScrollView(previewScroll, GUILayout.Height(Mathf.Max(100, (position.height - 70) * 0.45f)));
                DrawPreview(Mathf.Max(100, position.width - 40));
                EditorGUILayout.EndScrollView();
            }
        }

        private void DrawRow(int index, float height)
        {
            float availableWidth = position.width >= 740 ? position.width - 310 : position.width - 35;
            float textHeight = AccessibleEditorStyles.WrapButtonStyle.CalcHeight(new GUIContent(LabelFor(index)), Mathf.Max(100, availableWidth - 12));
            height = Mathf.Max(height, textHeight + 8);
            Rect row = EditorGUILayout.GetControlRect(false, height);
            if (IsNumericRow(index))
            {
                // The numeric field stays visible and commits directly; a separate edit view can lose IMGUI focus.
                if (Event.current.type == EventType.MouseDown && row.Contains(Event.current.mousePosition))
                {
                    selectedRow = index;
                    editing = true;
                    focusEdit = false;
                    Announce(LabelFor(index));
                }
                bool changed;
                int value = AccessibleControls.NumericField(row, EditName + index, NumericLabelFor(index), NumericValueFor(index),
                    editing && selectedRow == index && focusEdit, out changed);
                AccessibleEditorStyles.DrawFocus(row, index == selectedRow);
                if (focusEdit && GUI.GetNameOfFocusedControl() == EditName + index) focusEdit = false;
                if (changed) ApplyNumber(index, value);
                return;
            }
            if (choosingTheme && index == 1)
            {
                if (AccessibleControls.Button(row, "High contrast theme: " + AccessibilityPreferences.ThemeNames[themeChoice] + ", choose", true, AccessibleEditorStyles.WrapButtonStyle)) CommitTheme();
                // Keep all choices visible while the drop-down is open; arrows and mouse use the same selection.
                for (int option = 0; option < AccessibilityPreferences.ThemeNames.Length; option++)
                {
                    Rect optionRow = EditorGUILayout.GetControlRect(false, AccessibleEditorStyles.RowHeight + 4);
                    if (!AccessibleControls.Button(optionRow, AccessibilityPreferences.ThemeNames[option], option == themeChoice)) continue;
                    themeChoice = option;
                    CommitTheme();
                    break;
                }
                return;
            }
            if (index == 0 || index == 3)
            {
                bool currentValue = index == 0 ? AccessibilityPreferences.HighContrastEnabled : AccessibilityPreferences.FocusHighlightEnabled;
                string label = index == 0 ? "Enable high contrast mode" : "Enable focus highlighting";
                bool updatedValue = AccessibleControls.Checkbox(row, label, currentValue, index == selectedRow);
                if (updatedValue != currentValue)
                {
                    selectedRow = index;
                    Activate();
                }
                return;
            }
            if (AccessibleControls.Button(row, LabelFor(index), index == selectedRow, AccessibleEditorStyles.WrapButtonStyle))
            {
                selectedRow = index;
                Activate();
            }
        }

        private string LabelFor(int index)
        {
            if (index == 0) return "Enable high contrast mode, checkbox, " + (AccessibilityPreferences.HighContrastEnabled ? "checked" : "unchecked");
            if (index == 1) return "High contrast theme, drop-down, " + AccessibilityPreferences.ThemeNames[AccessibilityPreferences.ThemeIndex];
            if (index == 2) return "Font size, " + AccessibilityPreferences.FontSize + " points";
            if (index == 3) return "Enable focus highlighting, checkbox, " + (AccessibilityPreferences.FocusHighlightEnabled ? "checked" : "unchecked");
            if (index == 4) return "Focus highlight thickness, " + AccessibilityPreferences.FocusThickness + " pixels";
            if (index <= LastColorRow)
            {
                int offset = index - FirstColorRow;
                Color32 color = AccessibilityPreferences.GetColor(offset / 3);
                byte component = offset % 3 == 0 ? color.r : offset % 3 == 1 ? color.g : color.b;
                return ColorNames[offset / 3] + ", " + ComponentNames[offset % 3] + ", " + component;
            }
            return index == RestoreThemeRow ? "Restore theme defaults, button" : index == RestoreAllRow ? "Restore all accessibility defaults, button" : "Restore default font size, button";
        }

        private static bool IsNumericRow(int index)
        {
            return index == 2 || index == 4 || (index >= FirstColorRow && index <= LastColorRow);
        }

        private string NumericLabelFor(int index)
        {
            if (index == 2) return "Font size in points";
            if (index == 4) return "Focus highlight thickness in pixels";
            int offset = index - FirstColorRow;
            return ColorNames[offset / 3] + ", " + ComponentNames[offset % 3];
        }

        private int NumericValueFor(int index)
        {
            return index == 2 ? AccessibilityPreferences.FontSize : index == 4 ? AccessibilityPreferences.FocusThickness : ComponentValue(index);
        }

        private void HandleKeyboard(Event keyEvent)
        {
            if (keyEvent == null || keyEvent.type != EventType.KeyDown) return;
            if (editing)
            {
                // Let the delayed numeric field receive Enter so Unity can commit its current text.
                if (AccessibleKeyboard.IsConfirm(keyEvent)) { editing = false; focusEdit = false; return; }
                if (AccessibleKeyboard.IsCancel(keyEvent))
                {
                    editing = false;
                    focusEdit = false;
                    GUI.FocusControl(string.Empty);
                    Announce("Left numeric field. " + LabelFor(selectedRow));
                    keyEvent.Use();
                }
                return;
            }
            int direction;
            if (choosingTheme)
            {
                if (AccessibleKeyboard.TryGetVerticalDirection(keyEvent, out direction))
                {
                    themeChoice = Mathf.Clamp(themeChoice + direction, 0, AccessibilityPreferences.ThemeNames.Length - 1);
                    Announce(AccessibilityPreferences.ThemeNames[themeChoice] + ", " + (themeChoice + 1) + " of " + AccessibilityPreferences.ThemeNames.Length);
                }
                else if (AccessibleKeyboard.IsConfirm(keyEvent)) CommitTheme();
                else if (AccessibleKeyboard.IsCancel(keyEvent)) { choosingTheme = false; Announce("Theme choice cancelled."); }
                else return;
                keyEvent.Use();
                Repaint();
                return;
            }
            if (AccessibleKeyboard.TryGetVerticalDirection(keyEvent, out direction) || keyEvent.keyCode == KeyCode.Tab)
            {
                GUI.FocusControl(string.Empty);
                if (keyEvent.keyCode == KeyCode.Tab) direction = keyEvent.shift ? -1 : 1;
                selectedRow = Mathf.Clamp(selectedRow + direction, 0, RowCount - 1);
                scroll.y = Mathf.Max(0, (selectedRow - 5) * (AccessibleEditorStyles.RowHeight + 4));
                Announce(LabelFor(selectedRow) + ", " + (selectedRow + 1) + " of " + RowCount);
            }
            else if (AccessibleKeyboard.IsConfirm(keyEvent)) Activate();
            else if (AccessibleKeyboard.IsCancel(keyEvent)) Close();
            else return;
            keyEvent.Use();
            Repaint();
        }

        private void Activate()
        {
            if (!IsNumericRow(selectedRow))
            {
                editing = false;
                focusEdit = false;
            }
            if (selectedRow == 0) AccessibilityPreferences.SetHighContrast(!AccessibilityPreferences.HighContrastEnabled);
            else if (selectedRow == 1)
            {
                themeChoice = AccessibilityPreferences.ThemeIndex;
                choosingTheme = true;
                Announce("High contrast theme, drop-down. " + AccessibilityPreferences.ThemeNames[themeChoice]);
                return;
            }
            else if (selectedRow == 3) AccessibilityPreferences.SetFocusEnabled(!AccessibilityPreferences.FocusHighlightEnabled);
            else if (selectedRow == RestoreThemeRow)
            {
                if (AccessibilityPreferences.ThemeIndex != 4 || Confirm("Restore the Custom theme to White on Black?")) AccessibilityPreferences.RestoreTheme();
            }
            else if (selectedRow == RestoreAllRow)
            {
                if (Confirm("Restore all accessibility settings to their defaults?")) AccessibilityPreferences.RestoreAll();
            }
            else if (selectedRow == RestoreFontRow) AccessibilityPreferences.SetFontSize(AccessibilityPreferences.DefaultFontSize);
            else
            {
                editing = true;
                focusEdit = true;
                Announce(NumericLabelFor(selectedRow) + ", numeric field, " + NumericValueFor(selectedRow) + ". Enter commits; Escape leaves the field.");
                return;
            }
            Announce(LabelFor(selectedRow));
            Repaint();
        }

        private byte ComponentValue(int index)
        {
            int offset = index - FirstColorRow;
            Color32 color = AccessibilityPreferences.GetColor(offset / 3);
            return offset % 3 == 0 ? color.r : offset % 3 == 1 ? color.g : color.b;
        }

        private void CommitTheme()
        {
            choosingTheme = false;
            AccessibilityPreferences.SetTheme(themeChoice);
            Announce(LabelFor(1));
        }

        private void ApplyNumber(int index, int value)
        {
            if (index == 2)
            {
                if (!AccessibilityPreferences.SetFontSize(value)) { Announce("Font size must be between 10 and 36. Previous value preserved."); return; }
            }
            else if (index == 4)
            {
                if (!AccessibilityPreferences.SetFocusThickness(value)) { Announce("Focus thickness must be between 1 and 6. Previous value preserved."); return; }
            }
            else
            {
                if (value < 0 || value > 255) { Announce("RGB values must be between 0 and 255. Previous value preserved."); return; }
                int offset = index - FirstColorRow;
                int part = offset / 3;
                Color32 color = AccessibilityPreferences.GetColor(part);
                if (offset % 3 == 0) color.r = (byte)value;
                else if (offset % 3 == 1) color.g = (byte)value;
                else color.b = (byte)value;
                Color32 previous = AccessibilityPreferences.GetColor(part);
                if (color.r == previous.r && color.g == previous.g && color.b == previous.b)
                {
                    Announce(LabelFor(index) + " unchanged.");
                    return;
                }
                if (part < 3 && AccessibilityPreferences.ThemeIndex != 4 && AccessibilityPreferences.CustomThemeHasBeenEdited &&
                    !Confirm("Customising this built-in theme will replace the saved Custom theme. Continue?"))
                {
                    Announce("Colour change cancelled. Previous Custom theme preserved.");
                    return;
                }
                Color32 background = part == 0 ? color : AccessibilityPreferences.Background;
                Color32 text = part == 1 ? color : AccessibilityPreferences.TextColor;
                Color32 focus = part == 2 ? color : AccessibilityPreferences.HighlightColor;
                bool sameText = background.r == text.r && background.g == text.g && background.b == text.b;
                bool sameFocus = background.r == focus.r && background.g == focus.g && background.b == focus.b;
                if (!sameText && !sameFocus && part < 3 && AccessibilityPreferences.Contrast(background, text) < 4.5 &&
                    !Confirm("Text contrast is below 4.5 to 1. Keep this colour?")) return;
                if (!sameText && !sameFocus && part < 3 && AccessibilityPreferences.Contrast(background, focus) < 3 &&
                    !Confirm("Focus contrast is below 3 to 1. Keep this colour?")) return;
                string warning;
                if (!AccessibilityPreferences.SetColor(part, color, out warning))
                {
                    Announce(warning ?? "Invalid colour. Default values restored.");
                    return;
                }
            }
            Announce(LabelFor(index) + " applied.");
        }

        private bool Confirm(string message)
        {
            AccessibleSpeech.Speak(message, Source);
            return EditorUtility.DisplayDialog("Accessibility Settings", message, "Continue", "Cancel");
        }

        private void Announce(string message)
        {
            status = message;
            AccessibleSpeech.Speak(message, Source);
        }

        /// <summary>Draws examples without creating interactive IMGUI controls or changing focus.</summary>
        private void DrawPreview(float width)
        {
            float font = AccessibilityPreferences.FontSize;
            float line = Mathf.Max(25, font + 13);
            float height = 9 * line + 24;
            Rect area = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width));
            int previewTheme = choosingTheme ? themeChoice : AccessibilityPreferences.ThemeIndex;
            Color background = AccessibilityPreferences.GetThemeColor(previewTheme, 0);
            Color foreground = AccessibilityPreferences.GetThemeColor(previewTheme, 1);
            Color focus = AccessibilityPreferences.GetThemeColor(previewTheme, 2);
            EditorGUI.DrawRect(area, background);
            GUIStyle label = new GUIStyle(EditorStyles.label) { fontSize = AccessibilityPreferences.FontSize, normal = { textColor = foreground } };
            string[] examples = { "Theme preview", "Text label", "Button", "Text input: Example", "Checkbox: checked", "Selected list item", "Keyboard focused control", "Disabled control", "Warning: Example warning" };
            for (int index = 0; index < examples.Length; index++)
            {
                Rect row = new Rect(area.x + 7, area.y + 7 + index * line, area.width - 14, line);
                if (index == 5) EditorGUI.DrawRect(row, Color.Lerp(background, foreground, 0.28f));
                if (index == 6) DrawPreviewBorder(row, focus, AccessibilityPreferences.FocusThickness);
                if (index == 2 || index == 3) DrawPreviewBorder(row, foreground, 1);
                label.normal.textColor = index == 7 ? Color.Lerp(background, foreground, 0.55f) : foreground;
                GUI.Label(new Rect(row.x + 5, row.y, row.width - 10, row.height), examples[index], label);
            }
        }

        private static void DrawPreviewBorder(Rect row, Color color, float thickness)
        {
            EditorGUI.DrawRect(new Rect(row.x, row.y, row.width, thickness), color);
            EditorGUI.DrawRect(new Rect(row.x, row.yMax - thickness, row.width, thickness), color);
            EditorGUI.DrawRect(new Rect(row.x, row.y, thickness, row.height), color);
            EditorGUI.DrawRect(new Rect(row.xMax - thickness, row.y, thickness, row.height), color);
        }
    }
}
