using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 调试控制台 — 怪物测试模块：
/// 1. 实时修改怪物数值配置（血量/防御/移速/攻击力/攻击距离/初始护盾），支持一键恢复默认与同步到场上同类怪物；
/// 2. 选择关卡出生入口批量生成怪物；
/// 3. 手持怪物模型在可放置区域(isUpdateActiveArea 且无阻挡且有路径)自定义放置，落地后自动 A* 寻路至终点；
/// 4. 一键清空场上怪物。
/// </summary>
public class MonsterDebugModule
{
    private struct MonsterStatSnapshot
    {
        public int hp;
        public float def;
        public float moveSpeed;
        public float atk;
        public float atkDis;
    }

    private readonly MonoBehaviour host;
    private readonly Dictionary<int, MonsterStatSnapshot> defaultSnapshots = new Dictionary<int, MonsterStatSnapshot>();
    private readonly Dictionary<int, float> customShieldById = new Dictionary<int, float>();

    private List<MonsterInfo> monsterList = new List<MonsterInfo>();
    private int selectedIndex = -1;
    private int selectedEntrance = 1;
    private int spawnCount = 1;

    // 数值编辑输入框字符串
    private string hpInput = "100";
    private string defInput = "0";
    private string speedInput = "1";
    private string atkInput = "0";
    private string atkDisInput = "0";
    private string shieldInput = "0";
    private string statusMessage = string.Empty;

    private Vector2 listScrollPos;

    // 手持放置状态
    private bool isHoldingMonster;
    private MonsterInfo holdingMonsterInfo;
    private GameObject previewObj;
    private GameObject cellHighlightObj;
    private Renderer cellHighlightRenderer;
    private Material highlightMat;
    private Cell hoveredCell;
    private bool hoveredCellValid;
    private string hoveredInvalidReason = string.Empty;

    public bool IsHolding => isHoldingMonster;

    public string HoldingBannerText => isHoldingMonster && holdingMonsterInfo != null
        ? $"手持怪物放置中：【{holdingMonsterInfo.characterName}】 — 左键在可放置区域生成并自动寻路 | 右键 / ESC 取消"
        : string.Empty;

    public MonsterDebugModule(MonoBehaviour host)
    {
        this.host = host;
    }

    public void Update(bool isMouseOverDebugUI)
    {
        if (!isHoldingMonster)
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

            TryPlaceHeldMonster();
        }
    }

    public void DrawGUI(GUIStyle sectionStyle, GUIStyle labelStyle, GUIStyle buttonStyle, GUIStyle selectedBtnStyle, GUIStyle textFieldStyle)
    {
        if (!LevelMgr.Instance().gameing)
        {
            GUILayout.Label("请先进入关卡后再使用怪物测试模块。", labelStyle);
            return;
        }

        RefreshMonsterListIfNeeded();

        if (monsterList.Count == 0)
        {
            GUILayout.Label("未在 MonsterData 中读取到可用怪物配置。", labelStyle);
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= monsterList.Count)
        {
            SelectMonster(0);
        }

        MonsterInfo current = monsterList[selectedIndex];

        // 1. 怪物列表选择区
        GUILayout.Label("1. 选择怪物", sectionStyle);
        listScrollPos = GUILayout.BeginScrollView(listScrollPos, GUILayout.Height(156f));
        const int cols = 4;
        for (int i = 0; i < monsterList.Count; i += cols)
        {
            GUILayout.BeginHorizontal();
            for (int c = 0; c < cols; c++)
            {
                int idx = i + c;
                if (idx >= monsterList.Count)
                {
                    GUILayout.Label(string.Empty, GUILayout.Height(34f));
                    continue;
                }

                MonsterInfo info = monsterList[idx];
                GUIStyle style = (idx == selectedIndex) ? selectedBtnStyle : buttonStyle;
                string label = string.IsNullOrEmpty(info.characterName) ? info.resName : info.characterName;
                Texture2D icon = DebugIconCache.GetMonsterIcon(info);
                GUIContent content = icon != null ? new GUIContent(" " + label, icon) : new GUIContent(label);
                if (GUILayout.Button(content, style, GUILayout.Height(36f)))
                {
                    SelectMonster(idx);
                    current = monsterList[selectedIndex];
                    if (isHoldingMonster)
                        StartHoldMonster(current);
                }
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.EndScrollView();

        GUILayout.Space(8f);

        // 2. 数值配置修改区
        GUILayout.Label($"2. 修改数值配置 — {current.characterName} (ID:{current.id})", sectionStyle);

        GUILayout.BeginHorizontal();
        hpInput = DrawLabeledField("血量 HP", hpInput, labelStyle, textFieldStyle);
        GUILayout.Space(10f);
        defInput = DrawLabeledField("防御 Def", defInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        speedInput = DrawLabeledField("移速", speedInput, labelStyle, textFieldStyle);
        GUILayout.Space(10f);
        shieldInput = DrawLabeledField("初始护盾", shieldInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        atkInput = DrawLabeledField("攻击力", atkInput, labelStyle, textFieldStyle);
        GUILayout.Space(10f);
        atkDisInput = DrawLabeledField("攻击距离", atkDisInput, labelStyle, textFieldStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("应用配置(本次运行)", buttonStyle, GUILayout.Height(34f)))
        {
            ApplyStatsToConfig(current, false);
        }
        if (GUILayout.Button("应用并同步场上同类", buttonStyle, GUILayout.Height(34f)))
        {
            ApplyStatsToConfig(current, true);
        }
        if (GUILayout.Button("恢复默认", buttonStyle, GUILayout.Width(96f), GUILayout.Height(34f)))
        {
            RestoreDefaultStats(current);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);

        // 3. 出生点生成 & 手持放置区
        GUILayout.Label("3. 生成与放置测试", sectionStyle);

        int entranceCount = LevelMgr.Instance().startPosList != null ? LevelMgr.Instance().startPosList.Count : 0;
        if (entranceCount > 0)
        {
            selectedEntrance = Mathf.Clamp(selectedEntrance, 1, entranceCount);
            GUILayout.BeginHorizontal();
            GUILayout.Label("出生入口:", labelStyle, GUILayout.Width(84f));
            for (int e = 1; e <= entranceCount; e++)
            {
                CellVector sp = LevelMgr.Instance().startPosList[e - 1];
                GUIStyle style = (e == selectedEntrance) ? selectedBtnStyle : buttonStyle;
                if (GUILayout.Button($"入口{e} ({sp.x},{sp.z})", style, GUILayout.Height(32f)))
                {
                    selectedEntrance = e;
                }
            }
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        GUILayout.Label("生成数量:", labelStyle, GUILayout.Width(84f));
        int[] counts = { 1, 3, 5, 10 };
        foreach (int cnt in counts)
        {
            GUIStyle style = (spawnCount == cnt) ? selectedBtnStyle : buttonStyle;
            if (GUILayout.Button(cnt.ToString(), style, GUILayout.Width(54f), GUILayout.Height(32f)))
            {
                spawnCount = cnt;
            }
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button($"在入口{selectedEntrance}生成 ×{spawnCount}", buttonStyle, GUILayout.Height(40f)))
        {
            ApplyStatsToConfig(current, false);
            host.StartCoroutine(SpawnAtEntranceCoroutine(current, selectedEntrance, spawnCount));
        }

        string holdLabel = (isHoldingMonster && holdingMonsterInfo == current)
            ? "取消手持放置 [ESC]"
            : "手持放置到地图";
        GUIStyle holdStyle = (isHoldingMonster && holdingMonsterInfo == current) ? selectedBtnStyle : buttonStyle;
        if (GUILayout.Button(holdLabel, holdStyle, GUILayout.Height(40f)))
        {
            if (isHoldingMonster && holdingMonsterInfo == current)
            {
                CancelHold();
            }
            else
            {
                ApplyStatsToConfig(current, false);
                StartHoldMonster(current);
            }
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);

        // 4. 场上怪物快捷管理
        int activeCount = MonsterMgr.Instance().GetMonsterList() != null ? MonsterMgr.Instance().GetMonsterList().Count : 0;
        GUILayout.BeginHorizontal();
        GUILayout.Label($"当前场上怪物：{activeCount} 只", labelStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("清空场上所有怪物", buttonStyle, GUILayout.Width(176f), GUILayout.Height(34f)))
        {
            ClearAllActiveMonsters();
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
        GUILayout.Label(label, labelStyle, GUILayout.Width(84f));
        return GUILayout.TextField(value, textFieldStyle, GUILayout.Height(30f));
    }

    private void RefreshMonsterListIfNeeded()
    {
        if (monsterList.Count > 0)
            return;

        List<MonsterInfo> all = DataMgr.Instance().GetAllMonsterInfo();
        if (all == null)
            return;

        for (int i = 0; i < all.Count; i++)
        {
            MonsterInfo info = all[i];
            if (info == null || string.IsNullOrEmpty(info.resName))
                continue;

            monsterList.Add(info);
            if (!defaultSnapshots.ContainsKey(info.id))
            {
                defaultSnapshots[info.id] = new MonsterStatSnapshot
                {
                    hp = info.hp,
                    def = info.def,
                    moveSpeed = info.moveSpeed,
                    atk = info.atk,
                    atkDis = info.atkDis
                };
            }
        }
    }

    private void SelectMonster(int index)
    {
        selectedIndex = index;
        MonsterInfo info = monsterList[index];
        hpInput = info.hp.ToString("G");
        defInput = info.def.ToString("G");
        speedInput = info.moveSpeed.ToString("G");
        atkInput = info.atk.ToString("G");
        atkDisInput = info.atkDis.ToString("G");
        float shield = customShieldById.TryGetValue(info.id, out float s) ? s : 0f;
        shieldInput = shield.ToString("G");
    }

    private void ApplyStatsToConfig(MonsterInfo info, bool syncActiveMonsters)
    {
        if (info == null)
            return;

        if (float.TryParse(hpInput, out float hp)) info.hp = Mathf.RoundToInt(Mathf.Max(1f, hp));
        if (float.TryParse(defInput, out float def)) info.def = Mathf.Max(0f, def);
        if (float.TryParse(speedInput, out float spd)) info.moveSpeed = Mathf.Max(0.05f, spd);
        if (float.TryParse(atkInput, out float atk)) info.atk = Mathf.Max(0f, atk);
        if (float.TryParse(atkDisInput, out float dis)) info.atkDis = Mathf.Max(0f, dis);

        float shield = 0f;
        if (float.TryParse(shieldInput, out float parsedShield))
            shield = Mathf.Max(0f, parsedShield);
        customShieldById[info.id] = shield;

        int syncedCount = 0;
        if (syncActiveMonsters)
        {
            List<Monster> active = MonsterMgr.Instance().GetMonsterList();
            if (active != null)
            {
                for (int i = 0; i < active.Count; i++)
                {
                    Monster m = active[i];
                    if (m == null || !m.gameObject.activeInHierarchy)
                        continue;

                    if (m.CharacterName != info.resName && m.CharacterName != info.characterName)
                        continue;

                    m.MaxHp = info.hp;
                    m.CurrentHp = info.hp;
                    m.MaxDef = info.def;
                    m.CurrentDef = info.def;
                    m.MaxMoveSpeed = info.moveSpeed;
                    m.CurrentMoveSpeed = info.moveSpeed;
                    m.MaxAtk = info.atk;
                    m.CurrentAtk = info.atk;
                    if (shield > 0f)
                        m.ChangeShield(shield - m.Shield);
                    syncedCount++;
                }
            }
        }

        statusMessage = syncActiveMonsters
            ? $"已更新【{info.characterName}】配置，并同步场上 {syncedCount} 只同类怪物。"
            : $"已更新【{info.characterName}】运行时配置（HP:{info.hp} Def:{info.def} 移速:{info.moveSpeed} 护盾:{shield}）。";
    }

    private void RestoreDefaultStats(MonsterInfo info)
    {
        if (info == null || !defaultSnapshots.TryGetValue(info.id, out MonsterStatSnapshot snap))
            return;

        info.hp = snap.hp;
        info.def = snap.def;
        info.moveSpeed = snap.moveSpeed;
        info.atk = snap.atk;
        info.atkDis = snap.atkDis;
        customShieldById[info.id] = 0f;

        SelectMonster(selectedIndex);
        statusMessage = $"已恢复【{info.characterName}】默认数值配置。";
    }

    private IEnumerator SpawnAtEntranceCoroutine(MonsterInfo info, int entrance, int count)
    {
        List<List<Cell>> shortestPaths = LevelMgr.Instance().GetShortesPath();
        if (shortestPaths == null || entrance - 1 < 0 || entrance - 1 >= shortestPaths.Count)
        {
            statusMessage = $"入口 {entrance} 无有效寻路路径，无法生成！";
            yield break;
        }

        List<Cell> path = shortestPaths[entrance - 1];
        if (path == null || path.Count == 0)
        {
            statusMessage = $"入口 {entrance} 路径为空！";
            yield break;
        }

        float shield = customShieldById.TryGetValue(info.id, out float s) ? s : 0f;
        statusMessage = $"正在入口 {entrance} 生成 {count} 只【{info.characterName}】...";

        for (int i = 0; i < count; i++)
        {
            List<Cell> pathCopy = new List<Cell>(path);
            SpawnMgr.Instance().SpawnMonster(entrance, pathCopy, Consts.Res_Monster + info.resName, (obj) =>
            {
                if (obj == null)
                    return;
                Monster m = obj.GetComponent<Monster>();
                if (m != null && shield > 0f)
                    m.ChangeShield(shield);
            });

            if (i + 1 < count)
                yield return new WaitForSeconds(0.25f);
        }
    }

    private void StartHoldMonster(MonsterInfo info)
    {
        CancelHold();

        if (info == null || string.IsNullOrEmpty(info.resName))
            return;

        holdingMonsterInfo = info;
        isHoldingMonster = true;

        // 实例化纯视觉预览模型（禁用脚本/碰撞体/刚体，避免触发陷阱或攻击）
        GameObject loaded = ResMgr.Instance().LoadRes<GameObject>(Consts.Res_Monster + info.resName);
        if (loaded != null)
        {
            previewObj = loaded;
            previewObj.name = "[DebugMonsterPreview]_" + info.resName;
            foreach (Monster m in previewObj.GetComponentsInChildren<Monster>(true))
                m.enabled = false;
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
        statusMessage = $"已手持【{info.characterName}】，请在地图绿色可放置区域点击放置。";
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

        Vector3 yOffset = (holdingMonsterInfo != null && holdingMonsterInfo.monsterType == E_MonsterType.Fly)
            ? Vector3.up * 4f
            : Vector3.up;

        SetPreviewVisible(true);

        if (previewObj != null)
            previewObj.transform.position = cell.cellPos.GetVector3() + yOffset;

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

        bool isFly = holdingMonsterInfo != null && holdingMonsterInfo.monsterType == E_MonsterType.Fly;
        if (!isFly && (cell.isBlockedByWall || !cell.isCanPut))
        {
            reason = "该格子被墙体阻挡";
            return;
        }

        List<Cell> path = LevelMgr.Instance().GetShortesPath(cell);
        if (path == null || path.Count == 0)
        {
            reason = "该位置无法寻路到终点";
            return;
        }

        valid = true;
    }

    private void TryPlaceHeldMonster()
    {
        if (holdingMonsterInfo == null || hoveredCell == null)
            return;

        ValidatePlacementCell(hoveredCell, out bool valid, out string reason);
        if (!valid)
        {
            statusMessage = $"无法放置：{reason}";
            return;
        }

        List<Cell> path = LevelMgr.Instance().GetShortesPath(hoveredCell);
        if (path == null || path.Count == 0)
        {
            statusMessage = "无法放置：找不到通往终点的路径";
            return;
        }

        MonsterInfo info = holdingMonsterInfo;
        Cell targetCell = hoveredCell;
        float shield = customShieldById.TryGetValue(info.id, out float s) ? s : 0f;

        SpawnMgr.Instance().SpawnMonster(selectedEntrance, path, Consts.Res_Monster + info.resName, (obj) =>
        {
            if (obj == null)
                return;

            Monster m = obj.GetComponent<Monster>();
            if (m != null && shield > 0f)
                m.ChangeShield(shield);
        });

        statusMessage = $"已在 ({targetCell.X}, {targetCell.Z}) 放置【{info.characterName}】，开始自动寻路（路径 {path.Count} 格）。";
    }

    private void ClearAllActiveMonsters()
    {
        List<Monster> active = MonsterMgr.Instance().GetMonsterList();
        if (active == null || active.Count == 0)
        {
            statusMessage = "场上目前没有存活怪物。";
            return;
        }

        List<Monster> snapshot = new List<Monster>(active);
        int cleared = 0;
        for (int i = 0; i < snapshot.Count; i++)
        {
            if (snapshot[i] != null && snapshot[i].gameObject.activeInHierarchy)
            {
                snapshot[i].Death();
                cleared++;
            }
        }
        statusMessage = $"已清空场上 {cleared} 只怪物。";
    }

    private void EnsureCellHighlight()
    {
        if (cellHighlightObj != null)
            return;

        cellHighlightObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
        cellHighlightObj.name = "[DebugMonsterCellHighlight]";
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
        isHoldingMonster = false;
        holdingMonsterInfo = null;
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
