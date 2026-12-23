using UnityEditor;
using UnityEngine;

namespace UnityAccess
{
    /// <summary>Provides the shared visual language for accessible editor controls.</summary>
    public static class AccessibleEditorStyles
    {
        public static readonly Color SelectionColor = new Color(0.24f, 0.49f, 0.90f, 0.45f);
        private static GUIStyle labelStyle;
        private static GUIStyle boldLabelStyle;
        private static GUIStyle wrapLabelStyle;
        private static GUIStyle buttonStyle;
        private static GUIStyle wrapButtonStyle;
        private static GUIStyle textStyle;
        private static GUIStyle numberStyle;
        private static GUIStyle searchStyle;
        private static GUIStyle toggleStyle;
        private static Texture2D controlBackground;
        private static Texture2D hoverBackground;
        private static Texture2D pressedBackground;
        private static int cachedVersion = -1;

        /// <summary>Height for rows containing the configured font size.</summary>
        public static float RowHeight { get { return Mathf.Max(EditorGUIUtility.singleLineHeight, AccessibilityPreferences.FontSize + 10.0f); } }

        private static void EnsureStyles()
        {
            if (cachedVersion == AccessibilityPreferences.Version && labelStyle != null) return;
            cachedVersion = AccessibilityPreferences.Version;
            labelStyle = new GUIStyle(EditorStyles.label) { fontSize = AccessibilityPreferences.FontSize, wordWrap = false };
            boldLabelStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = AccessibilityPreferences.FontSize, wordWrap = true };
            wrapLabelStyle = new GUIStyle(EditorStyles.label) { fontSize = AccessibilityPreferences.FontSize, wordWrap = true };
            buttonStyle = new GUIStyle(EditorStyles.label) { fontSize = AccessibilityPreferences.FontSize, alignment = TextAnchor.MiddleLeft };
            wrapButtonStyle = new GUIStyle(buttonStyle) { wordWrap = true };
            textStyle = new GUIStyle(EditorStyles.textField) { fontSize = AccessibilityPreferences.FontSize };
            numberStyle = new GUIStyle(EditorStyles.numberField) { fontSize = AccessibilityPreferences.FontSize };
            searchStyle = new GUIStyle(EditorStyles.toolbarSearchField) { fontSize = AccessibilityPreferences.FontSize };
            toggleStyle = new GUIStyle(EditorStyles.toggle) { fontSize = AccessibilityPreferences.FontSize };
            if (controlBackground != null) UnityEngine.Object.DestroyImmediate(controlBackground);
            if (hoverBackground != null) UnityEngine.Object.DestroyImmediate(hoverBackground);
            if (pressedBackground != null) UnityEngine.Object.DestroyImmediate(pressedBackground);
            controlBackground = null;
            hoverBackground = null;
            pressedBackground = null;
            if (!AccessibilityPreferences.HighContrastEnabled) return;
            controlBackground = MakeTexture(AccessibilityPreferences.Background);
            hoverBackground = MakeTexture(Color.Lerp(AccessibilityPreferences.Background, AccessibilityPreferences.TextColor, 0.16f));
            pressedBackground = MakeTexture(Color.Lerp(AccessibilityPreferences.Background, AccessibilityPreferences.TextColor, 0.32f));
            Color color = AccessibilityPreferences.TextColor;
            labelStyle.normal.textColor = color;
            boldLabelStyle.normal.textColor = color;
            wrapLabelStyle.normal.textColor = color;
            buttonStyle.normal.textColor = color;
            wrapButtonStyle.normal.textColor = color;
            wrapButtonStyle.hover.textColor = color;
            wrapButtonStyle.active.textColor = color;
            wrapButtonStyle.focused.textColor = color;
            wrapButtonStyle.hover.background = hoverBackground;
            wrapButtonStyle.active.background = pressedBackground;
            buttonStyle.hover.textColor = color;
            buttonStyle.active.textColor = color;
            buttonStyle.focused.textColor = color;
            buttonStyle.hover.background = hoverBackground;
            buttonStyle.active.background = pressedBackground;
            textStyle.normal.textColor = color;
            textStyle.focused.textColor = color;
            textStyle.normal.background = controlBackground;
            textStyle.focused.background = controlBackground;
            numberStyle.normal.textColor = color;
            numberStyle.focused.textColor = color;
            numberStyle.normal.background = controlBackground;
            numberStyle.focused.background = controlBackground;
            searchStyle.normal.textColor = color;
            searchStyle.focused.textColor = color;
            searchStyle.normal.background = controlBackground;
            searchStyle.focused.background = controlBackground;
            toggleStyle.normal.textColor = color;
            toggleStyle.hover.textColor = color;
            toggleStyle.active.textColor = color;
        }

        private static Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        public static GUIStyle LabelStyle { get { EnsureStyles(); return labelStyle; } }
        public static GUIStyle BoldLabelStyle { get { EnsureStyles(); return boldLabelStyle; } }
        public static GUIStyle WrapLabelStyle { get { EnsureStyles(); return wrapLabelStyle; } }
        public static GUIStyle ButtonStyle { get { EnsureStyles(); return buttonStyle; } }
        public static GUIStyle WrapButtonStyle { get { EnsureStyles(); return wrapButtonStyle; } }
        public static GUIStyle TextStyle { get { EnsureStyles(); return textStyle; } }
        public static GUIStyle NumberStyle { get { EnsureStyles(); return numberStyle; } }
        public static GUIStyle SearchStyle { get { EnsureStyles(); return searchStyle; } }
        public static GUIStyle ToggleStyle { get { EnsureStyles(); return toggleStyle; } }

        /// <summary>Draws a heading or description at the configured size with enough height to wrap.</summary>
        public static void LabelField(string text, GUIStyle sourceStyle = null)
        {
            GUILayout.Label(text, sourceStyle == EditorStyles.boldLabel ? BoldLabelStyle : WrapLabelStyle);
        }

        /// <summary>Draws a fixed row label with the configured font and colour.</summary>
        public static void LabelField(Rect rect, string text)
        {
            DrawBackground(rect);
            EditorGUI.LabelField(rect, text, LabelStyle);
        }

        /// <summary>Paints an opaque background only for plugin-owned controls.</summary>
        public static void DrawBackground(Rect rect)
        {
            if (AccessibilityPreferences.HighContrastEnabled) EditorGUI.DrawRect(rect, AccessibilityPreferences.Background);
        }

        /// <summary>Paints only the current Unity Access window, leaving project content untouched.</summary>
        public static void DrawWindowBackground(Rect windowRect)
        {
            if (AccessibilityPreferences.HighContrastEnabled)
                EditorGUI.DrawRect(new Rect(0, 0, windowRect.width, windowRect.height), AccessibilityPreferences.Background);
        }

        /// <summary>Draws a border inside the row without changing its layout or keyboard focus.</summary>
        public static void DrawFocus(Rect rect, bool focused)
        {
            if (!focused || !AccessibilityPreferences.FocusHighlightEnabled) return;
            float thickness = AccessibilityPreferences.FocusThickness;
            Color color = AccessibilityPreferences.ActiveFocusColor;
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
            EditorGUI.DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
        }

        /// <summary>Draws the standard highlight behind the currently selected control.</summary>
        public static void DrawSelection(Rect rect, bool isSelected)
        {
            if (isSelected)
            {
                Color color = AccessibilityPreferences.HighContrastEnabled
                    ? Color.Lerp(AccessibilityPreferences.Background, AccessibilityPreferences.TextColor, 0.28f)
                    : SelectionColor;
                EditorGUI.DrawRect(rect, color);
            }
        }
    }
}
