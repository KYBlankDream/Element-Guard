using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 调试控制台 — 植物测试模块：
/// 1. 列出全部攻击塔(AtkWall)植物，支持选择任意等级(Lv1~Lv5)与任意元素(含暂未配置的预留项)；
/// 2. 实时调整植物参数（攻击力/攻速/射程/穿甲/对盾增伤），支持覆写新放置植物或一键同步场上同类植物；
/// 3. 手持植物模型在地图可放置区域放置（支持自动在空地垫砖墙），放置后自动免费升级到目标等级并附加目标元素；
/// 4. 一键清空场上全部植物。
/// </summary>
public class PlantDebugModule
{
    private static readonly E_ElementStats[] AllElements =
    {
        E_ElementStats.None,
        E_ElementStats.火,
        E_ElementStats.水,
        E_ElementStats.木,
        E_ElementStats.金,
        E_ElementStats.土,
        E_ElementStats.毒,
        E_ElementStats.电,
        E_ElementStats.风,
        E_ElementStats.光,
        E_ElementStats.暗
    };

    private readonly MonoBehaviour host;

    private List<ItemInfo> plantList = new List<ItemInfo>();
    private int selectedPlantIndex = -1;
    private int selectedLevel = 1;
    private E_ElementStats selectedElement = E_ElementStats.None;

    private bool autoPlaceWallUnderneath = true;
    private bool useCustomStatOverride = false;

    private string atkInput = "10";
    private string atkSpeedInput = "1";
    private string atkRadiusInput = "5";
    private string defPenInput = "0";
    private string shieldExtraInput = "0";
    private string statusMessage = string.Empty;

    private Vector2 plantScrollPos;

    // 手持放置状态
    private bool isHoldingPlant;
    private ItemInfo holdingPlantInfo;
    private int holdingLevel = 1;
    private E_ElementStats holdingElement = E_ElementStats.None;
    private GameObject previewObj;
    private GameObject cellHighlightObj;
    private Renderer cellHighlightRenderer;
    private Material highlightMat;
    private Cell hoveredCell;
    private bool hoveredCellValid;
    private string hoveredInvalidReason = string.Empty;

    public bool IsHolding => isHoldingPlant;

    public string HoldingBannerText
    {
        get
        {
            if (!isHoldingPlant || holdingPlantInfo == null)
                return string.Empty;
            string elemStr = holdingElement == E_ElementStats.None ? "无元素" : holdingElement.ToString();
            return $"手持植物放置中：【{holdingPlantInfo.itemName} Lv{holdingLevel} / {elemStr}】 — 左键放置 | 右键 / ESC 取消";
        }
    }

    public PlantDebugModule(MonoBehaviour host)
    {
        this.host = host;
    }

    public void Update(bool isMouseOverDebugUI)
    {
        if (!isHoldingPlant)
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

        UpdateHoldPreview(isMouseOverDebugUI);

        if (!isMouseOverDebugUI && Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            TryPlaceHeldPlant();
        }
    }

    public void DrawGUI(GUIStyle sectionStyle, GUIStyle labelStyle, GUIStyle buttonStyle, GUIStyle selectedBtnStyle, GUIStyle textFieldStyle)
    {
        if (!LevelMgr.Instance().gameing)
        {
            GUILayout.Label("请先进入关卡后再使用植物测试模块。", labelStyle);
            return;
        }

        RefreshPlantListIfNeeded();

        if (plantList.Count == 0)
        {
            GUILayout.Label("未在 ItemData 中读取到可用植物(AtkWall)配置。", labelStyle);
            return;
        }

        if (selectedPlantIndex < 0 || selectedPlantIndex >= plantList.Count)
        {
            SelectPlant(0);
        }

        ItemInfo current = plantList[selectedPlantIndex];

        // 1. 植物选择区
        GUILayout.Label("1. 选择植物", sectionStyle);
        plantScrollPos = GUILayout.BeginScrollView(plantScrollPos, GUILayout.Height(78f));
        const int plantCols = 4;
        for (int i = 0; i < plantList.Count; i += plantCols)
        {
            GUILayout.BeginHorizontal();
            for (int c = 0; c < plantCols; c++)
            {
                int idx = i + c;
                if (idx >= plantList.Count)
                {
                    GUILayout.Label(string.Empty, GUILayout.Height(34f));
                    continue;
                }

                ItemInfo info = plantList[idx];
                GUIStyle style = (idx == selectedPlantIndex) ? selectedBtnStyle : buttonStyle;
                Texture2D icon = DebugIconCache.GetItemIcon(info);
                GUIContent content = icon != null ? new GUIContent(" " + info.itemName, icon) : new GUIContent(info.itemName);
                if (GUILayout.Button(content, style, GUILayout.Height(38f)))
                {
                    SelectPlant(idx);
                    current = plantList[selectedPlantIndex];
                    if (isHoldingPlant)
                        StartHoldPlant(current, selectedLevel, selectedElement);
                }
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();

        GUILayout.Space(6f);

        // 2. 等级选择区（保留 Lv1~Lv5，未配置的等级也会显示标注并预留）
        GUILayout.Label("2. 选择等级（Lv1 ~ Lv5）", sectionStyle);
        GUILayout.BeginHorizontal();
        for (int lv = 1; lv <= 5; lv++)
        {
            bool hasLv = current.GetLvInfo(lv) != null;
            string lvLabel = hasLv ? $"Lv{lv}" : $"Lv{lv}(未配)";
            GUIStyle style = (selectedLevel == lv) ? selectedBtnStyle : buttonStyle;
            if (GUILayout.Button(lvLabel, style, GUILayout.Height(32f)))
            {
                selectedLevel = lv;
                RefreshComputedStatInputs(current);
                if (isHoldingPlant)
                    StartHoldPlant(current, selectedLevel, selectedElement);
            }
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);

        // 3. 元素选择区（全部元素均预留，已配置的元素带 * 号标注）
        GUILayout.Label("3. 选择元素（带 * 表示该植物已配置专属元素路线，其余预留）", sectionStyle);
        const int elemCols = 6;
        for (int i = 0; i < AllElements.Length; i += elemCols)
        {
            GUILayout.BeginHorizontal();
            for (int c = 0; c < elemCols; c++)
            {
                int idx = i + c;
                if (idx >= AllElements.Length)
                {
                    GUILayout.Label(string.Empty, GUILayout.Height(30f));
                    continue;
                }

                E_ElementStats elem = AllElements[idx];
                string elemName = elem == E_ElementStats.None
                    ? "无元素"
                    : (HasConfiguredElement(current, elem) ? elem + "*" : elem.ToString());
                GUIStyle style = (selectedElement == elem) ? selectedBtnStyle : buttonStyle;
                Texture2D elemIcon = DebugIconCache.GetElementIcon(elem);
                GUIContent elemContent = elemIcon != null ? new GUIContent(" " + elemName, elemIcon) : new GUIContent(elemName);
                if (GUILayout.Button(elemContent, style, GUILayout.Height(32f)))
                {
                    selectedElement = elem;
                    RefreshComputedStatInputs(current);
                    if (isHoldingPlant)
                        StartHoldPlant(current, selectedLevel, selectedElement);
                }
            }
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(6f);

        // 4. 参数设置区
        GUILayout.BeginHorizontal();
        GUILayout.Label($"4. 植物参数设置（{current.itemName} Lv{selectedLevel}）", sectionStyle);
        GUILayout.FlexibleSpace();
        useCustomStatOverride = GUILayout.Toggle(useCustomStatOverride, " 放置时覆写数值", labelStyle, GUILayout.Width(148f));
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        atkInput = DrawLabeledField("攻击力", atkInput, labelStyle, textFieldStyle);
        GUILayout.Space(8f);
        atkSpeedInput = DrawLabeledField("攻速", atkSpeedInput, labelStyle, textFieldStyle);
        GUILayout.Space(8f);
        atkRadiusInput = DrawLabeledField("射程", atkRadiusInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        defPenInput = DrawLabeledField("穿甲%", defPenInput, labelStyle, textFieldStyle);
        GUILayout.Space(8f);
        shieldExtraInput = DrawLabeledField("对盾增伤", shieldExtraInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("读取当前等级默认", buttonStyle, GUILayout.Height(32f)))
        {
            RefreshComputedStatInputs(current);
            statusMessage = $"已重置为【{current.itemName} Lv{selectedLevel}】默认累加数值。";
        }
        if (GUILayout.Button("同步数值到场上同类植物", buttonStyle, GUILayout.Height(32f)))
        {
            ApplyStatsToActivePlants(current);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);

        // 5. 手持放置与快捷管理
        GUILayout.BeginHorizontal();
        autoPlaceWallUnderneath = GUILayout.Toggle(autoPlaceWallUnderneath, " 空地自动垫砖墙（无需先放方块）", labelStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        bool holdingCurrent = isHoldingPlant && holdingPlantInfo == current
            && holdingLevel == selectedLevel && holdingElement == selectedElement;
        string holdLabel = holdingCurrent
            ? "取消手持放置 [ESC]"
            : $"手持放置 {current.itemName} Lv{selectedLevel}";
        GUIStyle holdStyle = holdingCurrent ? selectedBtnStyle : buttonStyle;

        if (GUILayout.Button(holdLabel, holdStyle, GUILayout.Height(40f)))
        {
            if (holdingCurrent)
                CancelHold();
            else
                StartHoldPlant(current, selectedLevel, selectedElement);
        }

        if (GUILayout.Button("清空场上植物", buttonStyle, GUILayout.Width(138f), GUILayout.Height(40f)))
        {
            ClearAllActivePlants();
        }
        GUILayout.EndHorizontal();

        if (!string.IsNullOrEmpty(statusMessage))
        {
            GUILayout.Space(6f);
            GUILayout.Label(statusMessage, labelStyle);
        }
    }

    private string DrawLabeledField(string label, string value, GUIStyle labelStyle, GUIStyle textFieldStyle)
    {
        GUILayout.Label(label, labelStyle, GUILayout.Width(68f));
        return GUILayout.TextField(value, textFieldStyle, GUILayout.Height(28f));
    }

    private void RefreshPlantListIfNeeded()
    {
        if (plantList.Count > 0)
            return;

        List<ItemInfo> all = DataMgr.Instance().GetAllItemInfo();
        if (all == null)
            return;

        for (int i = 0; i < all.Count; i++)
        {
            ItemInfo info = all[i];
            if (info == null || info.tab != E_UITab.AtkWall || string.IsNullOrEmpty(info.objPath))
                continue;

            plantList.Add(info);
        }
    }

    private void SelectPlant(int index)
    {
        selectedPlantIndex = index;
        ItemInfo info = plantList[index];
        if (info.GetLvInfo(selectedLevel) == null)
            selectedLevel = 1;
        RefreshComputedStatInputs(info);
    }

    private bool HasConfiguredElement(ItemInfo item, E_ElementStats elem)
    {
        if (item == null || item.elementInfoList == null || elem == E_ElementStats.None)
            return false;

        for (int i = 0; i < item.elementInfoList.Count; i++)
        {
            if (item.elementInfoList[i] != null && item.elementInfoList[i].element == elem)
                return true;
        }
        return false;
    }

    private int GetMaxConfiguredLevel(ItemInfo item)
    {
        int maxLv = 1;
        if (item == null || item.lvInfoList == null)
            return maxLv;

        for (int i = 0; i < item.lvInfoList.Count; i++)
        {
            if (item.lvInfoList[i] != null && item.lvInfoList[i].lvId > maxLv)
                maxLv = item.lvInfoList[i].lvId;
        }
        return maxLv;
    }

    private void RefreshComputedStatInputs(ItemInfo item)
    {
        if (item == null)
            return;

        float totalAtk = 0f;
        float totalSpeed = 0f;
        float totalRadius = 0f;

        int maxLv = Mathf.Min(selectedLevel, GetMaxConfiguredLevel(item));
        for (int lv = 1; lv <= maxLv; lv++)
        {
            LvInfo baseLv = item.GetLvInfo(lv);
            if (baseLv != null)
            {
                totalAtk += baseLv.atk;
                totalSpeed += baseLv.atkSpeed;
                totalRadius += baseLv.atkDis;
            }

            if (selectedElement != E_ElementStats.None)
            {
                LvInfo elemLv = item.GetElementLvInfo(selectedElement, lv);
                if (elemLv != null)
                {
                    totalAtk += elemLv.atk;
                    totalSpeed += elemLv.atkSpeed;
                    totalRadius += elemLv.atkDis;
                }
            }
        }

        atkInput = totalAtk.ToString("G");
        atkSpeedInput = totalSpeed.ToString("G");
        atkRadiusInput = totalRadius.ToString("G");
        defPenInput = "0";
        shieldExtraInput = "0";
    }

    private void ApplyStatsToActivePlants(ItemInfo item)
    {
        if (item == null)
            return;

        ParseStatInputs(out float atk, out float atkSpeed, out float atkRadius, out float defPen, out float shieldExtra);

        AtkWall[] allPlants = UnityEngine.Object.FindObjectsByType<AtkWall>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < allPlants.Length; i++)
        {
            AtkWall p = allPlants[i];
            if (p == null || p.itemInfo == null || p.itemInfo.itemId != item.itemId)
                continue;

            p.CurrentAtk = atk;
            p.MaxAtk = atk;
            p.CurrentAtkSpeed = atkSpeed;
            p.AtkRadius = atkRadius;
            p.defPenetration = defPen;
            p.shieldExtraDamage = shieldExtra;
            count++;
        }

        statusMessage = $"已将自定义参数同步到场上 {count} 株【{item.itemName}】。";
    }

    private void ParseStatInputs(out float atk, out float atkSpeed, out float atkRadius, out float defPen, out float shieldExtra)
    {
        atk = float.TryParse(atkInput, out float a) ? Mathf.Max(0f, a) : 10f;
        atkSpeed = float.TryParse(atkSpeedInput, out float s) ? Mathf.Max(0.05f, s) : 1f;
        atkRadius = float.TryParse(atkRadiusInput, out float r) ? Mathf.Max(0.5f, r) : 5f;
        defPen = float.TryParse(defPenInput, out float dp) ? Mathf.Clamp01(dp) : 0f;
        shieldExtra = float.TryParse(shieldExtraInput, out float se) ? Mathf.Max(0f, se) : 0f;
    }

    private void StartHoldPlant(ItemInfo info, int targetLv, E_ElementStats targetElem)
    {
        CancelHold();

        if (info == null || string.IsNullOrEmpty(info.objPath))
            return;

        holdingPlantInfo = info;
        holdingLevel = targetLv;
        holdingElement = targetElem;
        isHoldingPlant = true;

        // 优先加载对应等级的模型作为手持预览，否则回退到基础 objPath
        string previewPath = info.objPath;
        LvInfo lvInfo = info.GetLvInfo(targetLv);
        if (lvInfo != null && !string.IsNullOrEmpty(lvInfo.lvShowObjResPath))
            previewPath = Consts.Res_AtkWall + lvInfo.lvShowObjResPath;

        GameObject loaded = ResMgr.Instance().LoadRes<GameObject>(previewPath);
        if (loaded == null && previewPath != info.objPath)
            loaded = ResMgr.Instance().LoadRes<GameObject>(info.objPath);

        if (loaded != null)
        {
            previewObj = loaded;
            previewObj.name = "[DebugPlantPreview]_" + info.itemName;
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

        EnsureCellHighlight();
        TipObjectMgr.Instance().IsShowCellActiveAreaOutline(true);

        string elemStr = targetElem == E_ElementStats.None ? "无元素" : targetElem.ToString();
        statusMessage = $"已手持【{info.itemName} Lv{targetLv} / {elemStr}】，请在地图绿色格子点击放置。";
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
            previewObj.transform.position = cell.cellPos.GetVector3() + new Vector3(0f, 2f, 0f);

        if (cellHighlightObj != null)
        {
            float highlightY = (cell.wallList != null && cell.wallList.Count > 0) ? 2.04f : 1.04f;
            cellHighlightObj.transform.position = cell.cellPos.GetVector3() + new Vector3(0f, highlightY, 0f);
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

        // 已有墙且可放炮塔（未放植物）
        if (cell.isCanPutAtkWall)
        {
            valid = true;
            return;
        }

        // 已有植物
        if (FindAtkWallOnCell(cell) != null)
        {
            reason = "该格子已放置植物";
            return;
        }

        // 空地：开启自动垫砖墙时允许放置（同时检查不完全堵死怪物路径）
        if (autoPlaceWallUnderneath && cell.wallList.Count == 0 && cell.isCanPut && !cell.isBlockedByWall)
        {
            // 临时模拟阻挡检查是否堵死路径
            cell.isBlockedByWall = true;
            List<List<Cell>> paths = LevelMgr.Instance().GetShortesPath();
            cell.isBlockedByWall = false;

            if (paths != null)
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    if (paths[i] == null)
                    {
                        reason = "垫墙会堵死怪物寻路";
                        return;
                    }
                }
            }

            valid = true;
            return;
        }

        reason = autoPlaceWallUnderneath ? "该格子不可放置" : "需要先放置砖墙/塔基，或勾选“空地自动垫砖墙”";
    }

    private void TryPlaceHeldPlant()
    {
        if (holdingPlantInfo == null || hoveredCell == null)
            return;

        ValidatePlacementCell(hoveredCell, out bool valid, out string reason);
        if (!valid)
        {
            statusMessage = $"无法放置：{reason}";
            return;
        }

        Cell targetCell = hoveredCell;
        ItemInfo info = holdingPlantInfo;
        int targetLv = holdingLevel;
        E_ElementStats targetElem = holdingElement;
        bool overrideStats = useCustomStatOverride;
        ParseStatInputs(out float atk, out float atkSpeed, out float atkRadius, out float defPen, out float shieldExtra);

        // 如为空地且启用了自动垫墙，先放一块免费砖墙
        if (!targetCell.isCanPutAtkWall && targetCell.wallList.Count == 0 && autoPlaceWallUnderneath)
        {
            Vector3 basePos = targetCell.cellPos.GetVector3();
            basePos.y = 1f;
            WallInfo baseWallInfo = new WallInfo(basePos.x, basePos.y, basePos.z, Consts.Res_Combination土地);
            SpawnMgr.Instance().SpawnWall(targetCell, Quaternion.identity, baseWallInfo, LevelMgr.Instance().wallParent, true);
            targetCell.SetStartIsCanPutAtkWall();
            MonsterGenerator.Instance().SetShortesPath();
        }

        // 在 y=2 放置基础 1 级植物
        Vector3 plantPos = targetCell.cellPos.GetVector3();
        plantPos.y = 2f;
        WallInfo plantWallInfo = new WallInfo(plantPos.x, plantPos.y, plantPos.z, info.objPath);
        GameObject spawned = SpawnMgr.Instance().SpawnWall(targetCell, Quaternion.identity, plantWallInfo, LevelMgr.Instance().wallParent, true);
        if (spawned == null)
        {
            statusMessage = $"放置【{info.itemName}】失败。";
            return;
        }

        targetCell.SetStartIsCanPutAtkWall();
        MusicMgr.Instance().PlaySound("草类型方块放置", 4);

        host.StartCoroutine(PromotePlantCoroutine(
            targetCell, info, targetLv, targetElem, overrideStats, atk, atkSpeed, atkRadius, defPen, shieldExtra));

        // 刷新悬停校验状态（避免重复点同一格）
        hoveredCell = null;
    }

    private IEnumerator PromotePlantCoroutine(
        Cell cell,
        ItemInfo itemInfo,
        int targetLv,
        E_ElementStats targetElem,
        bool overrideStats,
        float customAtk,
        float customAtkSpeed,
        float customAtkRadius,
        float customDefPen,
        float customShieldExtra)
    {
        // 等 2 帧让 Character.Start() 完成 1 级初始化
        yield return null;
        yield return null;

        AtkWall plant = FindAtkWallOnCell(cell);
        int maxConfiguredLv = GetMaxConfiguredLevel(itemInfo);
        int actualTargetLv = Mathf.Clamp(targetLv, 1, maxConfiguredLv);

        while (plant != null && plant.currentLv < actualTargetLv)
        {
            LvInfo nextLvInfo = itemInfo.GetLvInfo(plant.currentLv + 1);
            if (nextLvInfo == null)
                break;

            // 预退还升级金币，保证 UpgradeLv(true) 既不扣玩家钱又能正常触发换模(CreateNewModel)
            if (nextLvInfo.buyMoney != 0f)
                LevelMgr.Instance().ChangeMoney(nextLvInfo.buyMoney);

            plant.UpgradeLv(true);

            // 等待 CreateNewModel 协程换模及新模型 Start() 完成
            yield return null;
            yield return null;
            yield return null;

            plant = FindAtkWallOnCell(cell);
        }

        // 附加元素
        if (plant != null && targetElem != E_ElementStats.None && !plant.IsHasElement(targetElem))
        {
            plant.AddElement(targetElem, true);
            yield return null;
            yield return null;
            yield return null;

            plant = FindAtkWallOnCell(cell);
        }

        // 应用自定义数值覆写
        if (plant != null && overrideStats)
        {
            plant.CurrentAtk = customAtk;
            plant.MaxAtk = customAtk;
            plant.CurrentAtkSpeed = customAtkSpeed;
            plant.AtkRadius = customAtkRadius;
            plant.defPenetration = customDefPen;
            plant.shieldExtraDamage = customShieldExtra;
        }

        string elemStr = targetElem == E_ElementStats.None ? "无元素" : targetElem.ToString();
        string lvNote = targetLv > maxConfiguredLv ? $"（目标Lv{targetLv}未配置，已升至最高Lv{maxConfiguredLv}）" : string.Empty;
        statusMessage = $"已在 ({cell.X}, {cell.Z}) 放置【{itemInfo.itemName} Lv{actualTargetLv} / {elemStr}】{lvNote}。";
    }

    private static AtkWall FindAtkWallOnCell(Cell cell)
    {
        if (cell == null || cell.wallList == null)
            return null;

        for (int i = cell.wallList.Count - 1; i >= 0; i--)
        {
            Wall w = cell.wallList[i];
            if (w == null)
                continue;
            AtkWall aw = w.GetComponent<AtkWall>();
            if (aw != null)
                return aw;
        }
        return null;
    }

    private void ClearAllActivePlants()
    {
        AtkWall[] allPlants = UnityEngine.Object.FindObjectsByType<AtkWall>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int count = 0;
        for (int i = 0; i < allPlants.Length; i++)
        {
            AtkWall p = allPlants[i];
            if (p == null)
                continue;

            Wall w = p.GetComponent<Wall>();
            if (w != null && w.Cell != null)
            {
                Cell c = w.Cell;
                c.RemoveWall(w.pos, true);
                c.SetStartIsCanPutAtkWall();
            }
            else
            {
                UnityEngine.Object.Destroy(p.gameObject);
            }
            count++;
        }
        statusMessage = $"已清空场上 {count} 株植物。";
    }

    private void EnsureCellHighlight()
    {
        if (cellHighlightObj != null)
            return;

        cellHighlightObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
        cellHighlightObj.name = "[DebugPlantCellHighlight]";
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
        isHoldingPlant = false;
        holdingPlantInfo = null;
        hoveredCell = null;
        hoveredCellValid = false;

        if (previewObj != null)
        {
            UnityEngine.Object.Destroy(previewObj);
            previewObj = null;
        }
        if (cellHighlightObj != null)
        {
            cellHighlightObj.SetActive(false);
        }

        if (LevelMgr.Instance().gameing)
        {
            TipObjectMgr.Instance().IsShowCellActiveAreaOutline(false);
        }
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
