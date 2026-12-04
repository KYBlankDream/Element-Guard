using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

/// <summary>
/// 调试控制台图标缓存：将项目现有的 SpriteAtlas 图标（怪物、植物、元素）提取为锐利像素 Texture2D 供 IMGUI 按钮显示。
/// </summary>
public static class DebugIconCache
{
    private static readonly Dictionary<string, Texture2D> iconCache = new Dictionary<string, Texture2D>();
    private static readonly Dictionary<string, SpriteAtlas> atlasCache = new Dictionary<string, SpriteAtlas>();
    private static SpriteAtlas monsterAtlas;
    private static bool monsterAtlasTried;

    public static Texture2D GetMonsterIcon(MonsterInfo info)
    {
        if (info == null)
            return null;

        string key = "M_" + info.id;
        if (iconCache.TryGetValue(key, out Texture2D cached))
            return cached;

        if (!monsterAtlasTried)
        {
            monsterAtlasTried = true;
            monsterAtlas = ResMgr.Instance().LoadRes<SpriteAtlas>(Consts.Res_UI_Atlas + "MonsterIcon");
        }

        Sprite sp = null;
        if (monsterAtlas != null)
        {
            if (!string.IsNullOrEmpty(info.resName))
                sp = monsterAtlas.GetSprite(info.resName);
            if (sp == null && !string.IsNullOrEmpty(info.characterName))
                sp = monsterAtlas.GetSprite(info.characterName);
        }

        Texture2D tex = ExtractSpriteTexture(sp);
        iconCache[key] = tex;
        return tex;
    }

    public static Texture2D GetItemIcon(ItemInfo info)
    {
        if (info == null)
            return null;

        string key = "I_" + info.itemId;
        if (iconCache.TryGetValue(key, out Texture2D cached))
            return cached;

        Sprite sp = null;
        if (!string.IsNullOrEmpty(info.atlasPath) && !string.IsNullOrEmpty(info.spriteName))
        {
            SpriteAtlas atlas = LoadAtlas(info.atlasPath);
            if (atlas != null)
                sp = atlas.GetSprite(info.spriteName);
        }

        if (sp == null && !string.IsNullOrEmpty(info.itemName))
        {
            SpriteAtlas atkAtlas = LoadAtlas(Consts.Res_UI_Items + "AtkWall");
            if (atkAtlas != null)
                sp = atkAtlas.GetSprite(info.itemName);
        }

        Texture2D tex = ExtractSpriteTexture(sp);
        iconCache[key] = tex;
        return tex;
    }

    public static Texture2D GetElementIcon(E_ElementStats elem)
    {
        if (elem == E_ElementStats.None)
            return null;

        string key = "E_" + (int)elem;
        if (iconCache.TryGetValue(key, out Texture2D cached))
            return cached;

        Sprite sp = ElementMgr.Instance().GetElementSprite(elem);
        Texture2D tex = ExtractSpriteTexture(sp);
        iconCache[key] = tex;
        return tex;
    }

    private static SpriteAtlas LoadAtlas(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;

        if (atlasCache.TryGetValue(path, out SpriteAtlas cached))
            return cached;

        SpriteAtlas loaded = ResMgr.Instance().LoadRes<SpriteAtlas>(path);
        atlasCache[path] = loaded;
        return loaded;
    }

    /// <summary>
    /// 通过临时 RenderTexture 从图集 Sprite 裁剪并统一缩放到 targetSize x targetSize，
    /// 避免高分辨率图标撑爆 IMGUI 按钮宽度导致出现长横向滚动条。
    /// </summary>
    private static Texture2D ExtractSpriteTexture(Sprite sprite, int targetSize = 22)
    {
        if (sprite == null || sprite.texture == null)
            return null;

        Texture2D src = sprite.texture;
        Rect rect = sprite.textureRect;
        int srcW = Mathf.Max(1, Mathf.RoundToInt(rect.width));
        int srcH = Mathf.Max(1, Mathf.RoundToInt(rect.height));

        RenderTexture fullRt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture scaledRt = RenderTexture.GetTemporary(targetSize, targetSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        RenderTexture prev = RenderTexture.active;
        Texture2D cropped = null;
        try
        {
            Graphics.Blit(src, fullRt);
            RenderTexture.active = fullRt;

            float readY = fullRt.height - rect.y - rect.height;
            cropped = new Texture2D(srcW, srcH, TextureFormat.RGBA32, false);
            cropped.filterMode = FilterMode.Point;
            cropped.ReadPixels(new Rect(rect.x, readY, srcW, srcH), 0, 0);
            cropped.Apply();

            Graphics.Blit(cropped, scaledRt);
            RenderTexture.active = scaledRt;

            Texture2D outTex = new Texture2D(targetSize, targetSize, TextureFormat.RGBA32, false);
            outTex.filterMode = FilterMode.Point;
            outTex.wrapMode = TextureWrapMode.Clamp;
            outTex.ReadPixels(new Rect(0, 0, targetSize, targetSize), 0, 0);
            outTex.Apply();
            return outTex;
        }
        catch
        {
            return null;
        }
        finally
        {
            if (cropped != null)
                Object.Destroy(cropped);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(scaledRt);
            RenderTexture.ReleaseTemporary(fullRt);
        }
    }

    public static void Clear()
    {
        foreach (var kv in iconCache)
        {
            if (kv.Value != null)
                Object.Destroy(kv.Value);
        }
        iconCache.Clear();
        atlasCache.Clear();
        monsterAtlas = null;
        monsterAtlasTried = false;
    }
}
