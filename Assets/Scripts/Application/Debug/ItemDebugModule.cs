using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 调试控制台 — 道具 / 陷阱 / 矿石 / 功能方块模块：
/// 1. 分类展示全部陷阱(BuyItem)、矿石(Ore)、功能方块(FunctionItem)，带 22x22 像素图标；
/// 2. 支持实时修改陷阱持续时间、触发次数、伤害/范围等配置并一键恢复默认；
/// 3. 支持手持 3D 模型免费放置到可放置区域（支持按 R 键旋转 90°，适配发射器等定向道具）；
/// 4. 内置“手持 1×1 免费砖墙”与“清空场上陷阱与矿石”快捷操作。
/// </summary>
public class ItemDebugModule
{
    private enum CategoryFilter
    {
        All,
        Trap,
        Ore,
        Function
    }

    private struct ItemStatSnapshot
    {
        public float trapDuration;
        public int trapTriggerNum;
        public float atk;
        public float atkDis;
    }

    private readonly MonoBehaviour host;
    private readonly Dictionary<int, ItemStatSnapshot> defaultSnapshots = new Dictionary<int, ItemStatSnapshot>();

    private List<ItemInfo> allItems = new List<ItemInfo>();
    private List<ItemInfo> filteredItems = new List<ItemInfo>();
    private CategoryFilter currentFilter = CategoryFilter.All;
    private int selectedIndex = -1;

    private string durationInput = "0";
    private string triggerNumInput = "0";
    private string atkInput = "0";
    private string atkDisInput = "0";
    private string statusMessage = string.Empty;

    private Vector2 listScrollPos;

    // 手持放置状态
    private bool isHolding;
    private bool isHoldingBrickWall;
    private ItemInfo holdingItemInfo;
    private float holdYawDegrees;
    private GameObject previewObj;
    private GameObject cellHighlightObj;
    private Renderer cellHighlightRenderer;
    private Material highlightMat;
    private Cell hoveredCell;
    private bool hoveredCellValid;
    private string hoveredInvalidReason = string.Empty;

    public bool IsHolding => isHolding;

    public string HoldingBannerText
    {
        get
        {
            if (!isHolding)
                return string.Empty;

            if (isHoldingBrickWall)
                return "手持放置中：【1×1 免费砖墙】 — 左键放置 | 右键 / ESC 取消";

            if (holdingItemInfo == null)
                return string.Empty;

            return $"手持道具放置中：【{holdingItemInfo.itemName}】(朝向 {Mathf.RoundToInt(holdYawDegrees)}°) — 左键放置 | R 旋转 | 右键 / ESC 取消";
        }
    }

    public ItemDebugModule(MonoBehaviour host)
    {
        this.host = host;
    }

    public void Update(bool isMouseOverDebugUI)
    {
        if (!isHolding)
            return;

        if (!LevelMgr.Instance().gameing)
        {
            CancelHold();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelHold();
            return;
        }

        if (!isHoldingBrickWall && Input.GetKeyDown(KeyCode.R))
        {
            holdYawDegrees = (holdYawDegrees + 90f) % 360f;
            if (previewObj != null)
                previewObj.transform.rotation = Quaternion.Euler(0f, holdYawDegrees, 0f);
        }

        UpdateHoldPreview(isMouseOverDebugUI);

        if (!isMouseOverDebugUI && Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            TryPlaceHeldItem();
        }
    }

    public void DrawGUI(GUIStyle sectionStyle, GUIStyle labelStyle, GUIStyle buttonStyle, GUIStyle selectedBtnStyle, GUIStyle textFieldStyle)
    {
        if (!LevelMgr.Instance().gameing)
        {
            GUILayout.Label("请先进入关卡后再使用道具/陷阱测试模块。", labelStyle);
            return;
        }

        RefreshItemsIfNeeded();

        // 1. 分类筛选
        GUILayout.Label("1. 选择分类与道具", sectionStyle);
        GUILayout.BeginHorizontal();
        DrawFilterButton("全部", CategoryFilter.All, buttonStyle, selectedBtnStyle);
        DrawFilterButton("陷阱/购买道具", CategoryFilter.Trap, buttonStyle, selectedBtnStyle);
        DrawFilterButton("矿石", CategoryFilter.Ore, buttonStyle, selectedBtnStyle);
        DrawFilterButton("功能方块", CategoryFilter.Function, buttonStyle, selectedBtnStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);

        if (filteredItems.Count == 0)
        {
            GUILayout.Label("当前分类下暂无道具配置。", labelStyle);
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= filteredItems.Count)
            SelectItem(0);

        ItemInfo current = filteredItems[selectedIndex];

        listScrollPos = GUILayout.BeginScrollView(listScrollPos, GUILayout.Height(152f));
        const int cols = 4;
        for (int i = 0; i < filteredItems.Count; i += cols)
        {
            GUILayout.BeginHorizontal();
            for (int c = 0; c < cols; c++)
            {
                int idx = i + c;
                if (idx >= filteredItems.Count)
                {
                    GUILayout.Label(string.Empty, GUILayout.Height(36f));
                    continue;
                }

                ItemInfo info = filteredItems[idx];
                GUIStyle style = (idx == selectedIndex) ? selectedBtnStyle : buttonStyle;
                Texture2D icon = DebugIconCache.GetItemIcon(info);
                GUIContent content = icon != null ? new GUIContent(" " + info.itemName, icon) : new GUIContent(info.itemName);
                if (GUILayout.Button(content, style, GUILayout.Height(36f)))
                {
                    SelectItem(idx);
                    current = filteredItems[selectedIndex];
                    if (isHolding && !isHoldingBrickWall)
                        StartHoldItem(current);
                }
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();

        GUILayout.Space(8f);

        // 2. 道具参数配置区
        string typeTag = GetTabDisplayName(current.tab);
        string wallTag = current.isBelongWall ? "阻挡路径" : "不阻挡路径";
        GUILayout.Label($"2. 参数设置 — {current.itemName}（{typeTag} / {wallTag}）", sectionStyle);

        GUILayout.BeginHorizontal();
        durationInput = DrawLabeledField("持续时间", durationInput, labelStyle, textFieldStyle);
        GUILayout.Space(10f);
        triggerNumInput = DrawLabeledField("触发次数", triggerNumInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        atkInput = DrawLabeledField("基础伤害", atkInput, labelStyle, textFieldStyle);
        GUILayout.Space(10f);
        atkDisInput = DrawLabeledField("作用范围", atkDisInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("应用配置(本次运行)", buttonStyle, GUILayout.Height(34f)))
        {
            ApplyStatsToConfig(current);
        }
        if (GUILayout.Button("恢复默认", buttonStyle, GUILayout.Width(100f), GUILayout.Height(34f)))
        {
            RestoreDefaultStats(current);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);

        // 3. 手持放置与快捷操作
        GUILayout.Label("3. 放置与快捷测试（按 R 键旋转 90°）", sectionStyle);

        GUILayout.BeginHorizontal();
        bool holdingCurrent = isHolding && !isHoldingBrickWall && holdingItemInfo == current;
        string holdLabel = holdingCurrent ? "取消手持放置 [ESC]" : $"手持放置【{current.itemName}】";
        if (GUILayout.Button(holdLabel, holdingCurrent ? selectedBtnStyle : buttonStyle, GUILayout.Height(40f)))
        {
            if (holdingCurrent)
                CancelHold();
            else
            {
                ApplyStatsToConfig(current);
                StartHoldItem(current);
            }
        }

        string brickLabel = (isHolding && isHoldingBrickWall) ? "取消放砖墙 [ESC]" : "手持 1×1 免费砖墙";
        if (GUILayout.Button(brickLabel, (isHolding && isHoldingBrickWall) ? selectedBtnStyle : buttonStyle, GUILayout.Width(180f), GUILayout.Height(40f)))
        {
            if (isHolding && isHoldingBrickWall)
                CancelHold();
            else
                StartHoldBrickWall();
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("清空场上所有陷阱", buttonStyle, GUILayout.Height(34f)))
        {
            ClearAllTraps();
        }
        if (GUILayout.Button("清空场上所有矿石", buttonStyle, GUILayout.Height(34f)))
        {
            ClearAllOres();
        }
        GUILayout.EndHorizontal();

        if (!string.IsNullOrEmpty(statusMessage))
        {
            GUILayout.Space(6f);
            GUILayout.Label(statusMessage, labelStyle);
        }
    }

    private void DrawFilterButton(string text, CategoryFilter filter, GUIStyle normal, GUIStyle selected)
    {
        if (GUILayout.Button(text, currentFilter == filter ? selected : normal, GUILayout.Height(30f)))
        {
            if (currentFilter != filter)
            {
                currentFilter = filter;
                RebuildFilteredList();
            }
        }
    }

    private string DrawLabeledField(string label, string value, GUIStyle labelStyle, GUIStyle textFieldStyle)
    {
        GUILayout.Label(label, labelStyle, GUILayout.Width(80f));
        return GUILayout.TextField(value, textFieldStyle, GUILayout.Height(28f));
    }

    private void RefreshItemsIfNeeded()
    {
        if (allItems.Count > 0)
            return;

        List<ItemInfo> items = DataMgr.Instance().GetAllItemInfo();
        if (items == null)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            ItemInfo info = items[i];
            if (info == null || string.IsNullOrEmpty(info.objPath))
                continue;

            if (info.tab != E_UITab.BuyItem && info.tab != E_UITab.Ore && info.tab != E_UITab.FunctionItem)
                continue;

            allItems.Add(info);
            if (!defaultSnapshots.ContainsKey(info.itemId))
            {
                LvInfo lv1 = info.GetLvInfo(1);
                defaultSnapshots[info.itemId] = new ItemStatSnapshot
                {
                    trapDuration = info.trapDuration,
                    trapTriggerNum = info.trapTriggerNum,
                    atk = lv1 != null ? lv1.atk : 0f,
                    atkDis = lv1 != null ? lv1.atkDis : 0f
                };
            }
        }

        RebuildFilteredList();
    }

    private void RebuildFilteredList()
    {
        filteredItems.Clear();
        for (int i = 0; i < allItems.Count; i++)
        {
            ItemInfo info = allItems[i];
            bool match = currentFilter == CategoryFilter.All
                || (currentFilter == CategoryFilter.Trap && info.tab == E_UITab.BuyItem)
                || (currentFilter == CategoryFilter.Ore && info.tab == E_UITab.Ore)
                || (currentFilter == CategoryFilter.Function && info.tab == E_UITab.FunctionItem);

            if (match)
                filteredItems.Add(info);
        }

        selectedIndex = filteredItems.Count > 0 ? 0 : -1;
        if (selectedIndex >= 0)
            SelectItem(0);
    }

    private void SelectItem(int index)
    {
        selectedIndex = index;
        ItemInfo info = filteredItems[index];
        LvInfo lv1 = info.GetLvInfo(1);
        durationInput = info.trapDuration.ToString("G");
        triggerNumInput = info.trapTriggerNum.ToString();
        atkInput = (lv1 != null ? lv1.atk : 0f).ToString("G");
        atkDisInput = (lv1 != null ? lv1.atkDis : 0f).ToString("G");
    }

    private void ApplyStatsToConfig(ItemInfo info)
    {
        if (info == null)
            return;

        if (float.TryParse(durationInput, out float dur)) info.trapDuration = Mathf.Max(0f, dur);
        if (int.TryParse(triggerNumInput, out int trig)) info.trapTriggerNum = Mathf.Max(0, trig);

        LvInfo lv1 = info.GetLvInfo(1);
        if (lv1 != null)
        {
            if (float.TryParse(atkInput, out float atk)) lv1.atk = Mathf.Max(0f, atk);
            if (float.TryParse(atkDisInput, out float dis)) lv1.atkDis = Mathf.Max(0f, dis);
        }

        statusMessage = $"已更新【{info.itemName}】运行时配置（持续:{info.trapDuration} 次数:{info.trapTriggerNum}）。";
    }

    private void RestoreDefaultStats(ItemInfo info)
    {
        if (info == null || !defaultSnapshots.TryGetValue(info.itemId, out ItemStatSnapshot snap))
            return;

        info.trapDuration = snap.trapDuration;
        info.trapTriggerNum = snap.trapTriggerNum;
        LvInfo lv1 = info.GetLvInfo(1);
        if (lv1 != null)
        {
            lv1.atk = snap.atk;
            lv1.atkDis = snap.atkDis;
        }

        SelectItem(selectedIndex);
        statusMessage = $"已恢复【{info.itemName}】默认配置。";
    }

    private void StartHoldItem(ItemInfo info)
    {
        CancelHold();
        if (info == null || string.IsNullOrEmpty(info.objPath))
            return;

        holdingItemInfo = info;
        isHoldingBrickWall = false;
        isHolding = true;
        holdYawDegrees = 0f;

        CreatePreviewFromPath(info.objPath, "[DebugItemPreview]_" + info.itemName);
        EnsureCellHighlight();
        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(true);
        statusMessage = $"已手持【{info.itemName}】，在地图绿色可放置区域点击放置（R 键旋转）。";
    }

    private void StartHoldBrickWall()
    {
        CancelHold();
        holdingItemInfo = null;
        isHoldingBrickWall = true;
        isHolding = true;
        holdYawDegrees = 0f;

        CreatePreviewFromPath(Consts.Res_Combination土地, "[DebugBrickPreview]");
        EnsureCellHighlight();
        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(true);
        statusMessage = "已手持【1×1 免费砖墙】，在地图绿色格子点击放置。";
    }

    private void CreatePreviewFromPath(string resPath, string previewName)
    {
        GameObject loaded = ResMgr.Instance().LoadRes<GameObject>(resPath);
        if (loaded == null)
            return;

        previewObj = loaded;
        previewObj.name = previewName;
        foreach (MonoBehaviour mb in previewObj.GetComponentsInChildren<MonoBehaviour>(true))
            mb.enabled = false;
        foreach (Collider col in previewObj.GetComponentsInChildren<Collider>(true))
            col.enabled = false;
        foreach (Rigidbody rb in previewObj.GetComponentsInChildren<Rigidbody>(true))
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
        previewObj.SetActive(false);
    }

    private void UpdateHoldPreview(bool isMouseOverDebugUI)
    {
        if (isMouseOverDebugUI || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
        {
            SetPreviewVisible(false);
            hoveredCell = null;
            hoveredCellValid = false;
            return;
        }

        Cell cell = LevelMgr.Instance().GetCellByMousePos();
        if (cell == null)
        {
            SetPreviewVisible(false);
            hoveredCell = null;
            hoveredCellValid = false;
            return;
        }

        if (cell != hoveredCell)
        {
            hoveredCell = cell;
            ValidatePlacementCell(cell, out hoveredCellValid, out hoveredInvalidReason);
        }

        SetPreviewVisible(true);

        if (previewObj != null)
        {
            previewObj.transform.position = cell.cellPos.GetVector3() + Vector3.up;
            previewObj.transform.rotation = Quaternion.Euler(0f, holdYawDegrees, 0f);
        }

        if (cellHighlightObj != null)
        {
            cellHighlightObj.transform.position = cell.cellPos.GetVector3() + new Vector3(0f, 1.04f, 0f);
            if (highlightMat != null)
            {
                highlightMat.color = hoveredCellValid
                    ? new Color(0.18f, 0.92f, 0.35f, 0.50f)
                    : new Color(0.95f, 0.22f, 0.22f, 0.55f);
            }
        }
    }

    private void ValidatePlacementCell(Cell cell, out bool valid, out string reason)
    {
        valid = false;
        reason = string.Empty;

        if (cell == null)
        {
            reason = "未指向有效格子";
            return;
        }

        if (!cell.isUpdateActiveArea)
        {
            reason = "超出可放置区域";
            return;
        }

        bool blocksPath = isHoldingBrickWall || (holdingItemInfo != null && holdingItemInfo.isBelongWall);
        if (blocksPath)
        {
            if (!cell.isCanPut || cell.isBlockedByWall || cell.wallList.Count > 0)
            {
                reason = "该格子已有方块阻挡";
                return;
            }

            // 模拟阻挡检查是否会堵死怪物寻路
            cell.isBlockedByWall = true;
            List<List<Cell>> paths = LevelMgr.Instance().GetShortesPath();
            cell.isBlockedByWall = false;

            if (paths != null)
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    if (paths[i] == null)
                    {
                        reason = "放置此处会堵死怪物路径";
                        return;
                    }
                }
            }
        }
        else
        {
            // 非阻挡类陷阱（土豆雷/魅惑菇/甜浆果/毒尸花/TNT/塔槽）：不能叠放在砖墙内部
            if (cell.isBlockedByWall)
            {
                reason = "不能放置在实心墙体内部";
                return;
            }
        }

        valid = true;
    }

    private void TryPlaceHeldItem()
    {
        if (hoveredCell == null)
            return;

        ValidatePlacementCell(hoveredCell, out bool valid, out string reason);
        if (!valid)
        {
            statusMessage = $"无法放置：{reason}";
            return;
        }

        Cell targetCell = hoveredCell;
        Vector3 pos = targetCell.cellPos.GetVector3();
        pos.y = 1f;
        Quaternion rot = Quaternion.Euler(0f, holdYawDegrees, 0f);

        if (isHoldingBrickWall)
        {
            WallInfo wallInfo = new WallInfo(pos.x, pos.y, pos.z, Consts.Res_Combination土地);
            SpawnMgr.Instance().SpawnWall(targetCell, Quaternion.identity, wallInfo, LevelMgr.Instance().wallParent, true);
            targetCell.SetStartIsCanPutAtkWall();
            MonsterGenerator.Instance().SetShortesPath();
            MusicMgr.Instance().PlaySound("草类型方块放置", 4);
            statusMessage = $"已在 ({targetCell.X}, {targetCell.Z}) 放置 1×1 免费砖墙。";
            hoveredCell = null;
            return;
        }

        if (holdingItemInfo == null)
            return;

        ItemInfo info = holdingItemInfo;
        WallInfo itemWallInfo = new WallInfo(pos.x, pos.y, pos.z, info.objPath);
        GameObject spawned = SpawnMgr.Instance().SpawnWall(targetCell, rot, itemWallInfo, LevelMgr.Instance().wallParent, info.isBelongWall);

        if (spawned != null && info.tab == E_UITab.Ore && spawned.GetComponent<Ore>() == null)
        {
            spawned.AddComponent<Ore>();
        }

        if (info.isBelongWall)
        {
            targetCell.SetStartIsCanPutAtkWall();
            MonsterGenerator.Instance().SetShortesPath();
        }

        MusicMgr.Instance().PlaySound("草类型方块放置", 4);
        statusMessage = $"已在 ({targetCell.X}, {targetCell.Z}) 放置【{info.itemName}】。";
        hoveredCell = null;
    }

    private void ClearAllTraps()
    {
        Trap[] traps = UnityEngine.Object.FindObjectsByType<Trap>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < traps.Length; i++)
        {
            Trap t = traps[i];
            if (t == null)
                continue;

            Wall w = t.GetComponent<Wall>();
            if (w != null && w.Cell != null)
            {
                Cell c = w.Cell;
                c.RemoveWall(w.pos, true);
                if (c.wallList.Count <= 0)
                    c.isBlockedByWall = false;
            }
            else
            {
                UnityEngine.Object.Destroy(t.gameObject);
            }
            count++;
        }
        MonsterGenerator.Instance()?.SetShortesPath();
        statusMessage = $"已清空场上 {count} 个陷阱。";
    }

    private void ClearAllOres()
    {
        Ore[] ores = UnityEngine.Object.FindObjectsByType<Ore>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < ores.Length; i++)
        {
            Ore o = ores[i];
            if (o == null)
                continue;

            Wall w = o.GetComponent<Wall>();
            if (w != null && w.Cell != null)
            {
                Cell c = w.Cell;
                c.RemoveWall(w.pos, true);
                if (c.wallList.Count <= 0)
                    c.isBlockedByWall = false;
            }
            else
            {
                UnityEngine.Object.Destroy(o.gameObject);
            }
            count++;
        }
        MonsterGenerator.Instance()?.SetShortesPath();
        statusMessage = $"已清空场上 {count} 个矿石。";
    }

    private static string GetTabDisplayName(E_UITab tab)
    {
        switch (tab)
        {
            case E_UITab.BuyItem: return "陷阱/道具";
            case E_UITab.Ore: return "矿石";
            case E_UITab.FunctionItem: return "功能方块";
            default: return tab.ToString();
        }
    }

    private void EnsureCellHighlight()
    {
        if (cellHighlightObj != null)
            return;

        cellHighlightObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
        cellHighlightObj.name = "[DebugItemCellHighlight]";
        cellHighlightObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        cellHighlightObj.transform.localScale = new Vector3(0.96f, 0.96f, 1f);

        Collider col = cellHighlightObj.GetComponent<Collider>();
        if (col != null)
            UnityEngine.Object.Destroy(col);

        cellHighlightRenderer = cellHighlightObj.GetComponent<Renderer>();
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            highlightMat = new Material(shader);
            highlightMat.color = new Color(0.18f, 0.92f, 0.35f, 0.50f);
            cellHighlightRenderer.sharedMaterial = highlightMat;
        }
        cellHighlightRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        cellHighlightRenderer.receiveShadows = false;
        cellHighlightObj.SetActive(false);
    }

    private void SetPreviewVisible(bool visible)
    {
        if (previewObj != null && previewObj.activeSelf != visible)
            previewObj.SetActive(visible);
        if (cellHighlightObj != null && cellHighlightObj.activeSelf != visible)
            cellHighlightObj.SetActive(visible);
    }

    public void CancelHold()
    {
        isHolding = false;
        isHoldingBrickWall = false;
        holdingItemInfo = null;
        hoveredCell = null;
        hoveredCellValid = false;

        if (previewObj != null)
        {
            UnityEngine.Object.Destroy(previewObj);
            previewObj = null;
        }
        if (cellHighlightObj != null)
            cellHighlightObj.SetActive(false);

        if (LevelMgr.Instance().gameing)
            TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
    }

    public void Cleanup()
    {
        CancelHold();
        if (cellHighlightObj != null)
        {
            UnityEngine.Object.Destroy(cellHighlightObj);
            cellHighlightObj = null;
        }
        if (highlightMat != null)
        {
            UnityEngine.Object.Destroy(highlightMat);
            highlightMat = null;
        }
    }
}
