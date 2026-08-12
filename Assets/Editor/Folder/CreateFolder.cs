using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CreateFolder : Editor
{
    [MenuItem("编辑器拓展/创建文件夹/创建资源路径下音乐文件夹")]
    private static void CreateResourcesMusicFolder()
    {
        Create("Assets/Resources/Music","Assets/Resources", "Music");
        Create("Assets/Resources/Music/Music", "Assets/Resources/Music", "Music");
        Create("Assets/Resources/Music/Sound", "Assets/Resources/Music", "Sound");
    }
    [MenuItem("编辑器拓展/创建文件夹/创建常用文件夹")]
    private static void CreateCommonFolder()
    {
        Create("Assets/ArtRes", "Assets", "ArtRes");
        Create("Assets/Animator", "Assets", "Animator");
        Create("Assets/Prefabs", "Assets", "Prefabs");
        Create("Assets/EditorDefaultResources", "Assets", "EditorDefaultResources");
    }

    static void Create(string isPath,string path,string folderName)
    {
        if (!AssetDatabase.IsValidFolder(isPath))
            AssetDatabase.CreateFolder(path, folderName);
    }
}
