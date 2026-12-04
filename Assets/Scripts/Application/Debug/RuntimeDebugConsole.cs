using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 游戏运行内可视化调试控制台框架。
/// 仅在 Unity 编辑器中通过菜单【编辑器拓展 -> 调试控制台 -> 启用游戏内调试按钮】勾选开启后才会在游戏画面内显示。
/// </summary>
public class RuntimeDebugConsole : MonoBehaviour
{
    public const string EditorPrefKey = "ElementGuard_EnableRuntimeDebugButton";

    private static RuntimeDebugConsole instance;
    public static RuntimeDebugConsole Instance => instance;

    public static bool IsEditorEnabled
    {
        get
        {
#if UNITY_EDITOR
            return EditorPrefs.GetBool(EditorPrefKey, false);
#else
            return false;
#endif
        }
        set
        {
#if UNITY_EDITOR
            EditorPrefs.SetBool(EditorPrefKey, value);
#endif
        }
    }

    private bool isPanelOpen;
    private Rect windowRect = new Rect(24f, 68f, 640f, 680f);
    private bool stylesInitialized;

    private GUIStyle toggleButtonStyle;
    private GUIStyle windowStyle;
    private GUIStyle headerLabelStyle;
    private GUIStyle sectionLabelStyle;
    private GUIStyle bodyLabelStyle;
    private GUIStyle normalButtonStyle;
    private GUIStyle selectedButtonStyle;
    private GUIStyle closeButtonStyle;
    private GUIStyle bannerStyle;
    private GUIStyle textFieldStyle;

    private Texture2D darkBgTex;
    private Texture2D buttonBgTex;
    private Texture2D buttonHoverTex;
    private Texture2D selectedBgTex;
    private Texture2D bannerBgTex;

    private enum DebugTab
    {
        Monster,
        Plant,
        Item
    }

    private DebugTab currentTab = DebugTab.Monster;
    private MonsterDebugModule monsterModule;
    private PlantDebugModule plantModule;
    private ItemDebugModule itemModule;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
#if UNITY_EDITOR
        if (instance != null)
            return;

        GameObject go = new GameObject("[RuntimeDebugConsole]");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<RuntimeDebugConsole>();
#endif
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        monsterModule = new MonsterDebugModule(this);
        plantModule = new PlantDebugModule(this);
        itemModule = new ItemDebugModule(this);
    }

    private void Update()
    {
        if (!IsEditorEnabled)
        {
            isPanelOpen = false;
            monsterModule?.CancelHold();
            plantModule?.CancelHold();
            itemModule?.CancelHold();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F1))
        {
            isPanelOpen = !isPanelOpen;
        }

        bool overUI = IsMouseOverDebugUI();
        monsterModule?.Update(overUI);
        plantModule?.Update(overUI);
        itemModule?.Update(overUI);
    }

    /// <summary>
    /// 判断当前鼠标是否悬停在调试按钮或调试窗口上，防止点击面板穿透到地图。
    /// </summary>
    public bool IsMouseOverDebugUI()
    {
        if (!IsEditorEnabled)
            return false;

        Vector2 guiMousePos = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        if (GetToggleButtonRect().Contains(guiMousePos))
            return true;

        if (isPanelOpen && windowRect.Contains(guiMousePos))
            return true;

        return false;
    }

    private Rect GetToggleButtonRect()
    {
        const float width = 168f;
        const float height = 44f;
        return new Rect(Screen.width - width - 18f, 14f, width, height);
    }

    private void OnGUI()
    {
        if (!IsEditorEnabled)
            return;

        EnsureStyles();

        // 右上角浮动调试按钮
        Rect btnRect = GetToggleButtonRect();
        string btnText = isPanelOpen ? "关闭调试 [F1]" : "调试面板 [F1]";
        if (GUI.Button(btnRect, btnText, toggleButtonStyle))
        {
            isPanelOpen = !isPanelOpen;
        }

        // 手持放置状态顶部横幅提示
        string activeBanner = null;
        if (monsterModule != null && monsterModule.IsHolding)
            activeBanner = monsterModule.HoldingBannerText;
        else if (plantModule != null && plantModule.IsHolding)
            activeBanner = plantModule.HoldingBannerText;
        else if (itemModule != null && itemModule.IsHolding)
            activeBanner = itemModule.HoldingBannerText;

        if (!string.IsNullOrEmpty(activeBanner))
        {
            float bannerW = Mathf.Min(Screen.width - 360f, 880f);
            Rect bannerRect = new Rect((Screen.width - bannerW) * 0.5f, 64f, bannerW, 40f);
            GUI.Box(bannerRect, activeBanner, bannerStyle);
        }

        if (!isPanelOpen)
            return;

        // 限制窗口不超出屏幕范围
        windowRect.width = Mathf.Min(650f, Screen.width - 24f);
        windowRect.height = Mathf.Min(720f, Screen.height - 24f);
        windowRect.x = Mathf.Clamp(windowRect.x, 0f, Mathf.Max(0f, Screen.width - windowRect.width));
        windowRect.y = Mathf.Clamp(windowRect.y, 0f, Mathf.Max(0f, Screen.height - windowRect.height));

        windowRect = GUI.Window(90210, windowRect, DrawDebugWindow, string.Empty, windowStyle);
    }

    private void DrawDebugWindow(int id)
    {
        // 顶部标题栏 + 关闭按钮
        GUILayout.BeginHorizontal();
        GUILayout.Label("Element Guard 运行时调试控制台", headerLabelStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("×", closeButtonStyle, GUILayout.Width(36f), GUILayout.Height(32f)))
        {
            isPanelOpen = false;
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);

        // 页签切换栏
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("怪物测试", currentTab == DebugTab.Monster ? selectedButtonStyle : normalButtonStyle, GUILayout.Height(34f)))
        {
            SwitchTab(DebugTab.Monster);
        }
        if (GUILayout.Button("植物测试", currentTab == DebugTab.Plant ? selectedButtonStyle : normalButtonStyle, GUILayout.Height(34f)))
        {
            SwitchTab(DebugTab.Plant);
        }
        if (GUILayout.Button("道具/陷阱/矿石", currentTab == DebugTab.Item ? selectedButtonStyle : normalButtonStyle, GUILayout.Height(34f)))
        {
            SwitchTab(DebugTab.Item);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);

        switch (currentTab)
        {
            case DebugTab.Monster:
                monsterModule?.DrawGUI(sectionLabelStyle, bodyLabelStyle, normalButtonStyle, selectedButtonStyle, textFieldStyle);
                break;
            case DebugTab.Plant:
                plantModule?.DrawGUI(sectionLabelStyle, bodyLabelStyle, normalButtonStyle, selectedButtonStyle, textFieldStyle);
                break;
            case DebugTab.Item:
                itemModule?.DrawGUI(sectionLabelStyle, bodyLabelStyle, normalButtonStyle, selectedButtonStyle, textFieldStyle);
                break;
        }

        // 允许拖动窗口顶部区域
        GUI.DragWindow(new Rect(0f, 0f, windowRect.width - 44f, 40f));
    }

    private void SwitchTab(DebugTab next)
    {
        if (currentTab == next)
            return;

        monsterModule?.CancelHold();
        plantModule?.CancelHold();
        itemModule?.CancelHold();
        currentTab = next;
    }

    private void EnsureStyles()
    {
        if (stylesInitialized)
            return;

        darkBgTex = MakeSolidTexture(new Color(0.10f, 0.12f, 0.15f, 0.93f));
        buttonBgTex = MakeSolidTexture(new Color(0.18f, 0.23f, 0.30f, 0.95f));
        buttonHoverTex = MakeSolidTexture(new Color(0.24f, 0.34f, 0.46f, 0.98f));
        selectedBgTex = MakeSolidTexture(new Color(0.16f, 0.52f, 0.34f, 0.98f));
        bannerBgTex = MakeSolidTexture(new Color(0.12f, 0.28f, 0.18f, 0.94f));

        toggleButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        toggleButtonStyle.normal.background = buttonBgTex;
        toggleButtonStyle.hover.background = buttonHoverTex;
        toggleButtonStyle.active.background = buttonHoverTex;
        toggleButtonStyle.normal.textColor = Color.white;
        toggleButtonStyle.hover.textColor = new Color(0.85f, 0.96f, 1f);

        windowStyle = new GUIStyle(GUI.skin.window)
        {
            padding = new RectOffset(18, 18, 16, 18)
        };
        windowStyle.normal.background = darkBgTex;
        windowStyle.onNormal.background = darkBgTex;

        headerLabelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold
        };
        headerLabelStyle.normal.textColor = new Color(0.55f, 0.88f, 1f);

        sectionLabelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold
        };
        sectionLabelStyle.normal.textColor = new Color(0.95f, 0.84f, 0.42f);

        bodyLabelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            wordWrap = true,
            alignment = TextAnchor.MiddleLeft
        };
        bodyLabelStyle.normal.textColor = new Color(0.92f, 0.94f, 0.96f);

        normalButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter,
            imagePosition = ImagePosition.ImageLeft,
            padding = new RectOffset(6, 6, 4, 4)
        };
        normalButtonStyle.normal.background = buttonBgTex;
        normalButtonStyle.hover.background = buttonHoverTex;
        normalButtonStyle.active.background = buttonHoverTex;
        normalButtonStyle.normal.textColor = Color.white;
        normalButtonStyle.hover.textColor = Color.white;

        selectedButtonStyle = new GUIStyle(normalButtonStyle)
        {
            fontStyle = FontStyle.Bold
        };
        selectedButtonStyle.normal.background = selectedBgTex;
        selectedButtonStyle.hover.background = selectedBgTex;
        selectedButtonStyle.active.background = selectedBgTex;

        closeButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        closeButtonStyle.normal.background = buttonBgTex;
        closeButtonStyle.hover.background = MakeSolidTexture(new Color(0.75f, 0.22f, 0.22f, 0.95f));
        closeButtonStyle.normal.textColor = Color.white;
        closeButtonStyle.hover.textColor = Color.white;

        bannerStyle = new GUIStyle(GUI.skin.box)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        bannerStyle.normal.background = bannerBgTex;
        bannerStyle.normal.textColor = new Color(0.88f, 1f, 0.90f);

        textFieldStyle = new GUIStyle(GUI.skin.textField)
        {
            fontSize = 16,
            alignment = TextAnchor.MiddleLeft
        };

        stylesInitialized = true;
    }

    private static Texture2D MakeSolidTexture(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }

    private void OnDestroy()
    {
        monsterModule?.Cleanup();
        plantModule?.Cleanup();
        itemModule?.Cleanup();
        DebugIconCache.Clear();

        if (darkBgTex != null) Destroy(darkBgTex);
        if (buttonBgTex != null) Destroy(buttonBgTex);
        if (buttonHoverTex != null) Destroy(buttonHoverTex);
        if (selectedBgTex != null) Destroy(selectedBgTex);
        if (bannerBgTex != null) Destroy(bannerBgTex);

        if (instance == this)
            instance = null;
    }
}
