using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

public class RenderTextureToPNG : EditorWindow
{
    Camera camera;
    RenderTexture renderTexture;
    Texture2D texture;
    string path;
    string pngName;

    E_UITab uiTab;

    [MenuItem("编辑器拓展/摄像机渲染物体转换成PNG图片")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow(typeof(RenderTextureToPNG));
        win.Show();
        
    }
    private void OnEnable()
    {
        camera = GameObject.Find("渲染3DUI摄像机").GetComponent<Camera>();

        RenderTexture t = new RenderTexture(1024, 1024, 24);

        camera.targetTexture = t;
        camera.Render();


        renderTexture = t;


    }
    private void OnGUI()
    {
        renderTexture = EditorGUILayout.ObjectField("要转换成图片的RenderTexture：", renderTexture, typeof(RenderTexture),false) as RenderTexture;
        uiTab = (E_UITab)EditorGUILayout.EnumPopup("类型:",uiTab);
        pngName = EditorGUILayout.TextField("图片的名字：",pngName);

        path = Application.dataPath + "/ArtRes/UI/Items/Items/" + uiTab.ToString() + "/";
        //如果没有这个文件夹，就创建这个文件夹
        if(!Directory.Exists(path))
            Directory.CreateDirectory(path);

        path = path + pngName + ".png";

        if(renderTexture != null )
        {
            if (GUILayout.Button("保存成图片"))
                ToPNG();
        }
    }

    void ToPNG()
    {

        RenderTexture.active = renderTexture;

        texture = new Texture2D(renderTexture.width,renderTexture.height, TextureFormat.ARGB32,false);
        texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);

        File.WriteAllBytes(path, texture.EncodeToPNG());

        AssetDatabase.Refresh();

        RenderTexture.active = null;
    }

}
