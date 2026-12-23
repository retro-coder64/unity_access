using UnityEditor;
using UnityEngine;

namespace UnityAccess
{
    /// <summary>Draws consistently styled buttons and text boxes for accessible editor windows.</summary>
    public static class AccessibleControls
    {
        public static bool Button(string label, bool isSelected)
        {
            Rect row = EditorGUILayout.GetControlRect(false, AccessibleEditorStyles.RowHeight);
            return Button(row, label, isSelected);
        }

        public static bool Button(Rect row, string label, bool isSelected, GUIStyle style = null)
        {
            AccessibleEditorStyles.DrawBackground(row);
            AccessibleEditorStyles.DrawSelection(row, isSelected);
            bool clicked = GUI.Button(row, label, style ?? AccessibleEditorStyles.ButtonStyle);
            AccessibleEditorStyles.DrawFocus(row, isSelected);
            return clicked;
        }

        /// <summary>Draws a checkbox with a stable keyboard selection outline.</summary>
        public static bool Checkbox(Rect row, string label, bool value, bool isSelected)
        {
            AccessibleEditorStyles.DrawBackground(row);
            bool updated = GUI.Toggle(row, value, label, AccessibleEditorStyles.ToggleStyle);
            AccessibleEditorStyles.DrawFocus(row, isSelected);
            return updated;
        }

        public static string TextBox(Rect row, string controlName, string label, string value, bool focus)
        {
            AccessibleEditorStyles.DrawBackground(row);
            GUI.SetNextControlName(controlName);
            string updatedValue = EditorGUI.TextField(row, label, value ?? string.Empty, AccessibleEditorStyles.TextStyle);
            if (focus)
            {
                EditorGUI.FocusTextInControl(controlName);
            }

            AccessibleEditorStyles.DrawFocus(row, GUI.GetNameOfFocusedControl() == controlName);
            return updatedValue;
        }

        /// <summary>Draws a labelled integer field and reports a committed change.</summary>
        public static int NumericField(Rect row, string controlName, string label, int value, bool focus, out bool changed)
        {
            AccessibleEditorStyles.DrawBackground(row);
            GUI.SetNextControlName(controlName);
            EditorGUI.BeginChangeCheck();
            int updated = EditorGUI.DelayedIntField(row, new GUIContent(label), value, AccessibleEditorStyles.NumberStyle);
            changed = EditorGUI.EndChangeCheck();
            if (focus && GUI.GetNameOfFocusedControl() != controlName)
            {
                EditorGUI.FocusTextInControl(controlName);
            }

            AccessibleEditorStyles.DrawFocus(row, focus || GUI.GetNameOfFocusedControl() == controlName);
            return updated;
        }

        public static string ToolbarSearch(string controlName, string label, string value, bool focus)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUI.SetNextControlName(controlName);
            string updatedValue = EditorGUILayout.TextField(new GUIContent(label), value ?? string.Empty,
                AccessibleEditorStyles.SearchStyle, GUILayout.ExpandWidth(true));
            EditorGUILayout.EndHorizontal();
            if (focus)
            {
                GUI.FocusControl(controlName);
            }

            return updatedValue;
        }
    }
}
