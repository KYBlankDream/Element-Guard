#if UNITY_EDITOR
using UnityEditor;

/// <summary>
/// 在 Unity 顶部菜单栏“编辑器拓展/调试控制台”中控制游戏运行内调试按钮的显隐开关。
/// 只有在编辑器里勾选开启时，游戏运行画面中才会显示调试按钮。
/// </summary>
public static class RuntimeDebugConsoleMenu
{
    private const string MenuPath = "编辑器拓展/调试控制台/启用游戏内调试按钮";

    [MenuItem(MenuPath, false, 100)]
    private static void ToggleRuntimeDebugButton()
    {
        bool nextState = !RuntimeDebugConsole.IsEditorEnabled;
        RuntimeDebugConsole.IsEditorEnabled = nextState;
        Menu.SetChecked(MenuPath, nextState);
    }

    [MenuItem(MenuPath, true)]
    private static bool ValidateToggleRuntimeDebugButton()
    {
        Menu.SetChecked(MenuPath, RuntimeDebugConsole.IsEditorEnabled);
        return true;
    }
}
#endif
