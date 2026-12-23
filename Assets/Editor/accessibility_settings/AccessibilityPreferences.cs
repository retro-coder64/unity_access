using System;
using UnityEditor;
using UnityEngine;

namespace UnityAccess
{
    /// <summary>Editor-only accessibility preferences shared by every Unity Access window.</summary>
    [InitializeOnLoad]
    public static class AccessibilityPreferences
    {
        private const string Prefix = "unity_access.accessibility.";
        public const int DefaultFontSize = 12;
        public const int MinimumFontSize = 10;
        public const int MaximumFontSize = 36;
        public const int DefaultFocusThickness = 2;
        private static readonly string[] Names = { "White on Black", "Black on White", "Yellow on Black", "Green on Black", "Custom" };

        public static event Action Changed;
        public static bool HighContrastEnabled { get; private set; }
        public static int ThemeIndex { get; private set; }
        public static int FontSize { get; private set; }
        public static bool FocusHighlightEnabled { get; private set; }
        public static int FocusThickness { get; private set; }
        public static Color32 CustomBackground { get; private set; }
        public static Color32 CustomText { get; private set; }
        public static Color32 CustomFocus { get; private set; }
        public static bool CustomThemeHasBeenEdited { get; private set; }
        public static Color32 FocusColor { get; private set; }
        public static int Version { get; private set; }
        public static string[] ThemeNames { get { return Names; } }

        static AccessibilityPreferences()
        {
            try
            {
                Load();
            }
            catch (Exception exception)
            {
                PluginErrorLog.Write(nameof(AccessibilityPreferences), exception);
                SetDefaultsInMemory();
            }
        }

        private static void SetDefaultsInMemory()
        {
            HighContrastEnabled = false;
            ThemeIndex = 0;
            FontSize = DefaultFontSize;
            FocusHighlightEnabled = true;
            FocusThickness = DefaultFocusThickness;
            CustomBackground = new Color32(0, 0, 0, 255);
            CustomText = new Color32(255, 255, 255, 255);
            CustomFocus = new Color32(255, 255, 255, 255);
            CustomThemeHasBeenEdited = false;
            FocusColor = new Color32(36, 125, 230, 255);
        }

        private static void Load()
        {
            SetDefaultsInMemory();
            HighContrastEnabled = EditorPrefs.GetBool(Prefix + "highContrast", false);
            ThemeIndex = Mathf.Clamp(EditorPrefs.GetInt(Prefix + "theme", 0), 0, Names.Length - 1);
            FontSize = Mathf.Clamp(EditorPrefs.GetInt(Prefix + "fontSize", DefaultFontSize), MinimumFontSize, MaximumFontSize);
            FocusHighlightEnabled = EditorPrefs.GetBool(Prefix + "focusEnabled", true);
            FocusThickness = Mathf.Clamp(EditorPrefs.GetInt(Prefix + "focusThickness", DefaultFocusThickness), 1, 6);
            CustomBackground = ReadColor("customBackground", CustomBackground);
            CustomText = ReadColor("customText", CustomText);
            CustomFocus = ReadColor("customFocus", CustomFocus);
            CustomThemeHasBeenEdited = EditorPrefs.GetBool(Prefix + "customEdited", false) ||
                !Same(CustomBackground, new Color32(0, 0, 0, 255)) ||
                !Same(CustomText, new Color32(255, 255, 255, 255)) ||
                !Same(CustomFocus, new Color32(255, 255, 255, 255));
            FocusColor = ReadColor("focusColor", FocusColor);
            if (Same(CustomBackground, CustomText))
            {
                CustomBackground = new Color32(0, 0, 0, 255);
                CustomText = new Color32(255, 255, 255, 255);
                SaveColor("customBackground", CustomBackground);
                SaveColor("customText", CustomText);
            }
            if (Same(CustomBackground, CustomFocus))
            {
                CustomFocus = new Color32(255, 255, 255, 255);
                SaveColor("customFocus", CustomFocus);
            }
        }

        private static Color32 ReadColor(string key, Color32 fallback)
        {
            int rgb = EditorPrefs.GetInt(Prefix + key, (fallback.r << 16) | (fallback.g << 8) | fallback.b);
            return new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);
        }

        private static void SaveColor(string key, Color32 value)
        {
            EditorPrefs.SetInt(Prefix + key, (value.r << 16) | (value.g << 8) | value.b);
        }

        private static bool Same(Color32 a, Color32 b)
        {
            return a.r == b.r && a.g == b.g && a.b == b.b;
        }

        private static void NotifyChanged()
        {
            Version++;
            if (Changed != null) Changed();
            // Repaint open editor windows so a setting takes effect without reopening them.
            EditorWindow[] windows = Resources.FindObjectsOfTypeAll<EditorWindow>();
            foreach (EditorWindow window in windows)
            {
                string windowNamespace = window == null ? null : window.GetType().Namespace;
                if (windowNamespace != null && windowNamespace.StartsWith("UnityAccess", StringComparison.Ordinal)) window.Repaint();
            }
        }

        public static void SetHighContrast(bool value)
        {
            if (HighContrastEnabled == value) return;
            HighContrastEnabled = value;
            EditorPrefs.SetBool(Prefix + "highContrast", value);
            NotifyChanged();
        }

        public static void SetTheme(int index)
        {
            index = Mathf.Clamp(index, 0, Names.Length - 1);
            if (ThemeIndex == index) return;
            ThemeIndex = index;
            EditorPrefs.SetInt(Prefix + "theme", index);
            NotifyChanged();
        }

        public static bool SetFontSize(int value)
        {
            if (value < MinimumFontSize || value > MaximumFontSize) return false;
            if (FontSize == value) return true;
            FontSize = value;
            EditorPrefs.SetInt(Prefix + "fontSize", value);
            NotifyChanged();
            return true;
        }

        public static void SetFocusEnabled(bool value)
        {
            if (FocusHighlightEnabled == value) return;
            FocusHighlightEnabled = value;
            EditorPrefs.SetBool(Prefix + "focusEnabled", value);
            NotifyChanged();
        }

        public static bool SetFocusThickness(int value)
        {
            if (value < 1 || value > 6) return false;
            if (FocusThickness == value) return true;
            FocusThickness = value;
            EditorPrefs.SetInt(Prefix + "focusThickness", value);
            NotifyChanged();
            return true;
        }

        public static Color32 Background { get { return ThemeIndex == 4 ? CustomBackground : BuiltIn(ThemeIndex, 0); } }
        public static Color32 TextColor { get { return ThemeIndex == 4 ? CustomText : BuiltIn(ThemeIndex, 1); } }
        public static Color32 HighlightColor { get { return ThemeIndex == 4 ? CustomFocus : BuiltIn(ThemeIndex, 2); } }
        public static Color32 ActiveFocusColor { get { return HighContrastEnabled ? HighlightColor : FocusColor; } }

        private static Color32 BuiltIn(int theme, int part)
        {
            if (theme == 1) return part == 0 ? new Color32(255, 255, 255, 255) : part == 1 ? new Color32(0, 0, 0, 255) : new Color32(0, 95, 204, 255);
            if (part == 0) return new Color32(0, 0, 0, 255);
            if (part == 2) return new Color32(255, 255, 255, 255);
            return theme == 2 ? new Color32(255, 255, 0, 255) : theme == 3 ? new Color32(0, 255, 0, 255) : new Color32(255, 255, 255, 255);
        }

        public static Color32 GetColor(int part)
        {
            return part == 0 ? Background : part == 1 ? TextColor : part == 2 ? HighlightColor : FocusColor;
        }

        /// <summary>Returns a theme's colour for the preview without applying the theme.</summary>
        public static Color32 GetThemeColor(int index, int part)
        {
            if (index == 4) return part == 0 ? CustomBackground : part == 1 ? CustomText : CustomFocus;
            return BuiltIn(Mathf.Clamp(index, 0, 3), Mathf.Clamp(part, 0, 2));
        }

        /// <summary>Validates before saving. Conflicting custom colours reset to their defaults.</summary>
        public static bool SetColor(int part, Color32 value, out string warning)
        {
            warning = null;
            value.a = 255;
            if (part < 0 || part > 3) return false;
            if (part == 3)
            {
                if (Same(FocusColor, value)) return true;
                FocusColor = value;
                SaveColor("focusColor", value);
                NotifyChanged();
                return true;
            }
            if (Same(GetColor(part), value)) return true;
            Color32 background = part == 0 ? value : Background;
            Color32 text = part == 1 ? value : TextColor;
            Color32 focus = part == 2 ? value : HighlightColor;
            if (Same(background, text) || Same(background, focus))
            {
                warning = Same(background, text) ? "Background and text cannot have the same colour. Their defaults were restored." : "Background and focus highlight cannot have the same colour. Their defaults were restored.";
                // An invalid edit to a built-in theme must not discard a saved Custom theme.
                if (ThemeIndex != 4) return false;
                // Preserve unrelated settings and reset only the conflicting pair.
                Color32 oldBackground = CustomBackground;
                Color32 oldText = CustomText;
                Color32 oldFocus = CustomFocus;
                CustomBackground = new Color32(0, 0, 0, 255);
                if (Same(background, text)) CustomText = new Color32(255, 255, 255, 255);
                if (Same(background, focus)) CustomFocus = new Color32(255, 255, 255, 255);
                if (!Same(oldBackground, CustomBackground)) SaveColor("customBackground", CustomBackground);
                if (!Same(oldText, CustomText)) SaveColor("customText", CustomText);
                if (!Same(oldFocus, CustomFocus)) SaveColor("customFocus", CustomFocus);
                NotifyChanged();
                return false;
            }
            if (ThemeIndex != 4)
            {
                CustomBackground = Background;
                CustomText = TextColor;
                CustomFocus = HighlightColor;
                ThemeIndex = 4;
                EditorPrefs.SetInt(Prefix + "theme", 4);
            }
            if (part == 0) CustomBackground = value;
            if (part == 1) CustomText = value;
            if (part == 2) CustomFocus = value;
            SaveColor("customBackground", CustomBackground);
            SaveColor("customText", CustomText);
            SaveColor("customFocus", CustomFocus);
            CustomThemeHasBeenEdited = true;
            EditorPrefs.SetBool(Prefix + "customEdited", true);
            NotifyChanged();
            return true;
        }

        public static void RestoreTheme()
        {
            if (ThemeIndex == 4)
            {
                CustomBackground = new Color32(0, 0, 0, 255);
                CustomText = new Color32(255, 255, 255, 255);
                CustomFocus = new Color32(255, 255, 255, 255);
                SaveColor("customBackground", CustomBackground);
                SaveColor("customText", CustomText);
                SaveColor("customFocus", CustomFocus);
                CustomThemeHasBeenEdited = false;
                EditorPrefs.SetBool(Prefix + "customEdited", false);
                NotifyChanged();
            }
        }

        public static void RestoreAll()
        {
            SetDefaultsInMemory();
            EditorPrefs.SetBool(Prefix + "highContrast", HighContrastEnabled);
            EditorPrefs.SetInt(Prefix + "theme", ThemeIndex);
            EditorPrefs.SetInt(Prefix + "fontSize", FontSize);
            EditorPrefs.SetBool(Prefix + "focusEnabled", FocusHighlightEnabled);
            EditorPrefs.SetInt(Prefix + "focusThickness", FocusThickness);
            SaveColor("customBackground", CustomBackground);
            SaveColor("customText", CustomText);
            SaveColor("customFocus", CustomFocus);
            EditorPrefs.SetBool(Prefix + "customEdited", CustomThemeHasBeenEdited);
            SaveColor("focusColor", FocusColor);
            NotifyChanged();
        }

        public static double Contrast(Color32 first, Color32 second)
        {
            double a = Luminance(first), b = Luminance(second);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        private static double Luminance(Color32 color)
        {
            double r = Linear(color.r), g = Linear(color.g), b = Linear(color.b);
            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }

        private static double Linear(byte component)
        {
            double value = component / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
