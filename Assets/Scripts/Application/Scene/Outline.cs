using UnityEngine;

/// <summary>
/// 场景对象悬停/预览描边统一入口（基于 ScreenOutlineEffect 屏幕空间 360° 轮廓方案）
/// </summary>
public class Outline
{
    public Color outlineColor = Color.white;                        // 我方单位/建筑/预览墙描边色
    public Color monsterOutlineColor = new Color(1f, 0.25f, 0.2f, 1f); // 敌方怪物描边色

    public void SetOutline(GameObject obj, bool isOn)
    {
        ApplyOutline(obj, isOn);
    }

    public void SetOutline(GameObject obj, bool isOn, E_UITab tab)
    {
        // 背包中的预览对象不显示场景描边
        if (tab == E_UITab.BackPack)
            return;

        ApplyOutline(obj, isOn);
    }

    private void ApplyOutline(GameObject obj, bool isOn)
    {
        ScreenOutlineEffect effect = ScreenOutlineEffect.Instance;
        if (effect == null)
            return;

        Color color = (obj != null && obj.GetComponent<Monster>() != null) ? monsterOutlineColor : outlineColor;
        effect.SetTarget(obj, isOn, color);
    }
}
