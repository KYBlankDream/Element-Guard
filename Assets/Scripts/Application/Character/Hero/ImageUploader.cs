using SFB;
using UnityEngine;
using System.IO;

public class ImageUploader
{
    public Texture2D loadedTexture; // 存储加载的纹理
    public Sprite sprite;

    public void UploadImage()
    {
        // 设置允许的文件类型
        var extensions = new[] {
            new ExtensionFilter("Image Files", "png", "jpg", "jpeg", "bmp"),
            new ExtensionFilter("All Files", "*")
        };

        // 打开文件选择对话框
        string[] paths = StandaloneFileBrowser.OpenFilePanel("选择图片", "", extensions, false);
        if (paths.Length > 0)
        {
            string filePath = paths[0];
            Debug.Log("Selected file: " + filePath);

            // 调用 LoadImage 方法来加载和应用图片
            LoadImage(filePath);
        }
    }

    private void LoadImage(string filePath)
    {
        // 读取文件并转换为纹理
        byte[] imageData = File.ReadAllBytes(filePath);
        loadedTexture = new Texture2D(1024,1024); // 创建一个小的纹理来加载图片
        loadedTexture.LoadImage(imageData); // 加载图片

        SetMaterialTexture(loadedTexture);
    }

    public Sprite GetSprite()
    {
        return Sprite.Create(loadedTexture, new Rect(0, 0, 1024, 1024), Vector2.one * 0.5f);
    }

    public void SetMaterialTexture(Texture texture)
    {
        // 应用图片到一个材质
        Material material1 = ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "史蒂夫外壳");
        material1.mainTexture = texture;
        Material material2 = ResMgr.Instance().LoadRes<Material>(Consts.Res_Material + "史蒂夫本体");
        material2.mainTexture = texture;
    }
}
