using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class HierarchyTools
{
    const string Prefix = "=";
    const string EnabledKey = "ME_HierarchySeparators_Enabled";
    const string ShowObjectIconKey = "ME_HierarchySeparators_ShowIcon";
    const float AccentWidth = 4f;

    static readonly Color Background = new(0.16f, 0.16f, 0.18f, 1f);
    static readonly Color Accent = new(1f, 0.5686f, 0.9843f, 1f);
    static readonly GUIStyle SeparatorLabel = new(EditorStyles.label)
    {
        alignment = TextAnchor.MiddleCenter,
        fontStyle = FontStyle.Bold,
        normal = { textColor = Color.white }
    };

    static bool Enabled
    {
        get => EditorPrefs.GetBool(EnabledKey, true);
        set => EditorPrefs.SetBool(EnabledKey, value);
    }

    static bool ShowObjectIcon
    {
        get => EditorPrefs.GetBool(ShowObjectIconKey, false);
        set => EditorPrefs.SetBool(ShowObjectIconKey, value);
    }

    static HierarchyTools()
    {
        EditorApplication.hierarchyWindowItemOnGUI -= OnHierarchyGUI;
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
    }

    [MenuItem("MateEngine/Hierarchy Separators/Enabled")]
    static void ToggleEnabled()
    {
        Enabled = !Enabled;
        EditorApplication.RepaintHierarchyWindow();
    }

    [MenuItem("MateEngine/Hierarchy Separators/Enabled", true)]
    static bool ToggleEnabledValidate()
    {
        Menu.SetChecked("MateEngine/Hierarchy Separators/Enabled", Enabled);
        return true;
    }

    [MenuItem("MateEngine/Hierarchy Separators/Show Object Icon")]
    static void ToggleObjectIcon()
    {
        ShowObjectIcon = !ShowObjectIcon;
        EditorApplication.RepaintHierarchyWindow();
    }

    [MenuItem("MateEngine/Hierarchy Separators/Show Object Icon", true)]
    static bool ToggleObjectIconValidate()
    {
        Menu.SetChecked("MateEngine/Hierarchy Separators/Show Object Icon", ShowObjectIcon);
        return true;
    }

    [MenuItem("GameObject/MateEngine/Create Hierarchy Separator", false, 0)]
    static void CreateSeparator(MenuCommand command)
    {
        var separator = new GameObject("= Section");
        GameObjectUtility.SetParentAndAlign(separator, command.context as GameObject);
        Undo.RegisterCreatedObjectUndo(separator, "Create Hierarchy Separator");
        Selection.activeObject = separator;
    }

    static void OnHierarchyGUI(int instanceID, Rect selectionRect)
    {
        if (!Enabled)
            return;

        if (EditorUtility.InstanceIDToObject(instanceID) is not GameObject obj)
            return;

        if (!obj.name.StartsWith(Prefix))
            return;

        DrawSeparator(selectionRect, obj.name.Substring(Prefix.Length).Trim());
    }

    static void DrawSeparator(Rect selectionRect, string label)
    {
        Rect fullRect = new(0, selectionRect.y, Screen.width, selectionRect.height);
        Rect accentRect = new(fullRect.x, fullRect.y, AccentWidth, fullRect.height);
        Rect labelRect = new(fullRect.x + AccentWidth, fullRect.y, fullRect.width - AccentWidth, fullRect.height);

        EditorGUI.DrawRect(fullRect, Background);
        EditorGUI.DrawRect(accentRect, Accent);

        if (!ShowObjectIcon)
        {
            var iconRect = new Rect(selectionRect.x, selectionRect.y, 18f, selectionRect.height);
            EditorGUI.DrawRect(iconRect, Background);
        }

        EditorGUI.LabelField(labelRect, string.IsNullOrWhiteSpace(label) ? "Section" : label.ToUpperInvariant(), SeparatorLabel);
    }
}
