using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LitJson;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class JsonMgr
{
    private static JsonMgr instance = new JsonMgr();
    public static JsonMgr Instance
    {
        get { return instance; }
    }
    // 静态构造函数：注册自定义转换器
    static JsonMgr()
    {
        RegisterIntArrayConverter();
    }
    private JsonMgr() { }

    // <summary>
    /// 注册 int[] 类型的转换器（LitJSON）
    /// </summary>
    private static void RegisterIntArrayConverter()
    {
        // 反序列化：处理单值和数组 -> int[]
        JsonMapper.RegisterImporter<JsonData, int[]>(jsonData =>
        {
            if (jsonData.IsInt)
            {
                return new int[] { (int)jsonData };
            }
            else if (jsonData.IsArray)
            {
                List<int> list = new List<int>();
                foreach (JsonData item in jsonData)
                {
                    list.Add((int)item);
                }
                return list.ToArray();
            }
            throw new JsonException($"无法将 {jsonData.GetType()} 转换为 int[]");
        });

        // 序列化：int[] -> JSON数组
        JsonMapper.RegisterExporter<int[]>((array, writer) =>
        {
            writer.WriteArrayStart();
            foreach (int item in array)
            {
                writer.Write(item);
            }
            writer.WriteArrayEnd();
        });
    }



    /// <summary>
    /// 序列化
    /// </summary>
    /// <param name="obj">序列化的内容</param>
    /// <param name="fileName">文件名</param>
    /// <param name="streamingAssetsOrPersistenData">Application API 中的文件夹</param>
    public void SaveJson(object obj , string fileName,string streamingAssetsOrPersistenData)
    {
        File.WriteAllText(streamingAssetsOrPersistenData + "/" + fileName +".json", JsonMapper.ToJson(obj));
    }
    /// <summary>
    /// 反序列化
    /// </summary>
    /// <typeparam name="T">类型</typeparam>
    /// <param name="fileName">文件名</param>
    /// <returns></returns>
    public T LoadJson<T>(string fileName) where T : new()
    {
        string path = Application.streamingAssetsPath + "/" + fileName +".json";
        if (!File.Exists(path))
        {
            path = Application.persistentDataPath + "/" + fileName + ".json";
        }
        if (!File.Exists(path))
        {
            return new T();
        }
        // 读取 JSON 字符串
        string jsonString = File.ReadAllText(path);

        return JsonMapper.ToObject<T>(jsonString);
    }



}
