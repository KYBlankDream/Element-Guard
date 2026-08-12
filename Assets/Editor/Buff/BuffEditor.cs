using Codice.Client.Commands;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class BuffEditor : EditorWindow
{

    BuffData buffData;
    BuffInfo buffInfo;

    bool isBeginLook = false;//是否进入查看模式

    int buffCount;//buff总数

    public string[] buffNameArray;//buff名字数组

    //基础属性
    public int buffId;//buffID

    public string buffName;//buff名字

    public E_BuffType type;//buff类型

    public string effect;//有什么效果

    public Sprite icon;//图标
    public string iconResPath;//图标路径

    public int maxTier;//最大层级

    public int priority;//优先级

    public int tagList;//标签属性，例如火，水

    //时间
    public bool isPermanent;//是否是永久的

    public float duration;//持续时间

    public float intervalTime;//间隔时间，每多少秒进行一次

    //更新方式
    public E_BuffAddUpdate buffAddUpdate;//添加buff的更新方式

    public E_BuffRemoveUpdate buffRemoveUpdate;//移除buff的更新方式



    int labelWidth = 120;//label宽度
    Vector2 ve;

    int idIndex;//id索引

    private bool isShowIdBox;//是否显示修改ID的小框
    private int inputID;//小框中输入的修改ID

    bool isCanChangeNameText;//是否可以修改名字的文本内容

    bool isCanChangeEffectText;//是否可以修改效果的文本内容

    bool isCanChangeTierText;//是否可以修改层级的文本内容

    bool isCanChangePriorityText;//是否可以修改优先级的文本内容

    E_ElementStats tag;

    bool isCanChangeDurationText;//是否可以修改持续时间的文本内容

    bool isCanChangeIntervalTimeText;//是否可以修改间隔时间的文本内容


    int count;//buff值要更改的数量
    Dictionary<string, string> characterStatsNameDic = new Dictionary<string, string>();//角色属性名字
    Dictionary<string, PercentAndValue> buffChangeDic = new Dictionary<string, PercentAndValue>();//角色属性名字和对应需要修改的值

    List<int> characterStatsNameIndexList = new List<int>();//角色属性名字索引列表
    List<PercentAndValue> buffChangePercentAndValueList = new List<PercentAndValue>();//Buff效果数值列表
    List<float> buffChangeValueList = new List<float>();//buff效果值列表
    List<bool> buffChangeIsPercentList = new List<bool>();//buff效果是否百分比列表
    List<bool> buffChangeIsMaxOrCurrentList = new List<bool>();//buff效果是否最大还是当前列表

    List<string[]> characterStatsKeyNameList = new List<string[]>();//角色属性键的名字数组列表
    string[] characterStatsKeyNameArray;//角色属性键名字数组
    string[] buffChangeKeyNameArray;//Buff改变键名字数组

    [MenuItem("编辑器拓展/Buff系统")]
    public static void Create()
    {
        EditorWindow win = EditorWindow.GetWindow<BuffEditor>();
        win.Show();
    }

    void InitInfo(bool isHasBuff,int lookId = 1)
    {
        if (isHasBuff)
        {
            //如果没有buff或者 新添加了一个buff
            if(buffNameArray == null || buffCount != buffData.buffInfoList.Count)
            {
                buffCount = buffData.buffInfoList.Count;

                buffNameArray = new string[buffCount];
                for (int i = 0; i < buffNameArray.Length; i++)
                {
                    buffNameArray[i] = buffData.buffInfoList[i].buffName;
                }
            }

            LookBuffInfo(lookId);
        }
            
        else
        {
            buffCount = 0;
            if (count == 0)
            {
                //自动添加一个按钮
                count++;
                characterStatsKeyNameList.Add(characterStatsKeyNameArray);
                characterStatsNameIndexList.Add(0);
                buffChangeValueList.Add(0);
                buffChangeIsPercentList.Add(false);
                buffChangeIsMaxOrCurrentList.Add(false);

                buffChangePercentAndValueList.Add(new PercentAndValue(0,false));
            }
        }

    }


    void LookBuffInfo(int id)
    {
        buffId = id;
        if (buffData.buffInfoList.Count <= buffId - 1)
        {
            buffId = 0;
            effect = "";
            buffName = "";
            maxTier = 0;
            priority = 0;
            tagList = 0;
            isPermanent = false;
            duration = 0;
            intervalTime = 0;
            buffAddUpdate = 0;
            buffRemoveUpdate = 0;
            return;
        }

        buffInfo = buffData.buffInfoList[buffId - 1];

        buffId = buffInfo.buffId;
        effect = buffInfo.effect;
        buffName = buffInfo.buffName;
        maxTier = buffInfo.maxTier;
        priority = buffInfo.priority;
        tagList = buffInfo.tagList;

        tag = (E_ElementStats)tagList;

        isPermanent = buffInfo.isPermanent;
        duration = buffInfo.duration;
        intervalTime = buffInfo.intervalTime;
        buffAddUpdate = buffInfo.buffAddUpdate;
        buffRemoveUpdate = buffInfo.buffRemoveUpdate;


        count = buffInfo.buffChangeDic.Count;

        buffChangeDic = buffInfo.buffChangeDic;
        buffChangeKeyNameArray = buffChangeDic.Keys.ToArray();


        characterStatsNameIndexList.Clear();
        characterStatsKeyNameList.Clear();
        buffChangeValueList.Clear();
        buffChangeIsPercentList.Clear();
        buffChangeIsMaxOrCurrentList.Clear();
        buffChangePercentAndValueList.Clear();

        for (int i = 0; i < count; i++)
        {
            if (buffChangeKeyNameArray != null && buffChangeKeyNameArray.Length > 0)
            {
                //进行该Buff是否在外部存储了的判断，并且显示出来
                for (int j = 0; j < characterStatsNameDic.Count; j++)
                {
                    if (characterStatsNameDic.GetKeyByValue(characterStatsKeyNameArray[j]) == buffChangeKeyNameArray[i])
                    {
                        characterStatsNameIndexList.Add(j);
                        characterStatsKeyNameList.Add(characterStatsKeyNameArray);
                        buffChangeValueList.Add(buffChangeDic[buffChangeKeyNameArray[i]].value);
                        buffChangeIsPercentList.Add(buffChangeDic[buffChangeKeyNameArray[i]].isPercent);
                            buffChangeIsMaxOrCurrentList.Add(buffChangeDic[buffChangeKeyNameArray[i]].isMaxOrCurrent);

                        buffChangePercentAndValueList.Add( buffChangeDic[buffChangeKeyNameArray[i]]);
                    }
                }
            }
        }
    }

    private void OnEnable()
    {
        Debug.Log(Application.persistentDataPath);

        AddCharacterStatsNameDic();

        buffData = BuffDataMgr.Instance().buffData;
        //如果具有buff，那么就直接显示第一个ID的buff
        if (buffData.buffInfoList.Count > 0)
            InitInfo(true);
        //如果没有buff，就需要用户输入完这些内容之后创建buff
        else
            InitInfo(false);


    }

    public void OnGUI()
    {
        EditorGUILayout.LabelField("当前的buff总数为：", buffCount.ToString());

        isBeginLook = EditorGUILayout.Toggle("是否进入查看模式", isBeginLook);
        if (buffCount > 0 && isBeginLook)
        {
            idIndex = EditorGUILayout.Popup("查看哪个buff", idIndex, buffNameArray, GUILayout.Width(300));
            if(idIndex+1 != buffId)
                InitInfo(true, idIndex + 1);
        }

        GUIStyle st = new GUIStyle();
        st.fontStyle = FontStyle.Bold;
        st.normal.textColor = Color.white;
        st.fontSize = 12;

        ve = EditorGUILayout.BeginScrollView(ve, false, true, GUILayout.Width(Screen.width));

        EditorGUILayout.Space(20);
        GUILayout.Label("Buff的各项配置属性：", st);
        //BuffID
        BuffID();

        EditorGUILayout.Space(20);

        //Buff名字
        BuffName();

        EditorGUILayout.Space(20);

        //Buff类型
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buff类型", GUILayout.Width(labelWidth));
        type = (E_BuffType)EditorGUILayout.EnumPopup(type,GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);

        //Buff效果
        BuffEffect();

        EditorGUILayout.Space(20);

        //图标
        if (buffName != null)
        {
            iconResPath = Consts.Res_UI_Sprite + "Buff/";
            icon = ResMgr.Instance().LoadRes<Sprite>(iconResPath + buffName);
        }  
        else
            icon = null;

        if (icon != null)
            EditorGUI.DrawPreviewTexture(GUILayoutUtility.GetRect(100,100,GUILayout.Width(100),GUILayout.Height(100)), icon.texture);

        EditorGUILayout.Space(20);

        //Buff层级
        BuffTier();

        EditorGUILayout.Space(20);

        //Buff优先级
        BuffPriority();

        EditorGUILayout.Space(20);

        //Buff标签
        BuffTags();

        EditorGUILayout.Space(20);

        //Buff是否是永久的
        isPermanent = EditorGUILayout.BeginToggleGroup("是否是永久的Buff", isPermanent);

        EditorGUILayout.Space(20);

        GUI.enabled = !isPermanent;
        //Buff持续时间
        BuffDuration();

        EditorGUILayout.Space(20);

        //Buff每搁多少秒生效一次
        BuffIntervalTime();

        EditorGUILayout.EndToggleGroup();

        EditorGUILayout.Space(20);

        //Buff添加方式
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buff的添加方式", GUILayout.MaxWidth(labelWidth));
        buffAddUpdate = (E_BuffAddUpdate)EditorGUILayout.EnumPopup(buffAddUpdate, GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);

        //Buff移除方式
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buff的移除方式", GUILayout.MaxWidth(labelWidth));
        buffRemoveUpdate = (E_BuffRemoveUpdate)EditorGUILayout.EnumPopup(buffRemoveUpdate, GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);

        //Buff类型和值的更改
        BuffTypeAndChangeStats();

        EditorGUILayout.Space(20);

        EditorGUILayout.BeginHorizontal();

        //添加这个Buff
        if (GUILayout.Button("添加Buff"))
            AddBuff();

        //移除buff
        if (GUILayout.Button("移除Buff"))
            RemoveBuff();

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }


    void AddBuff()
    {
        int a = EditorUtility.DisplayDialogComplex("添加或修改Buff", "确定要添加或修改这个Buff", "确定", "取消", "修改");
        if (a == 1)
            return;

        string tipContent = "";
        if (a == 0)
        {
            //如果buff数据中没有该ID的数据才可以添加
            //添加
            tipContent = BuffDataMgr.Instance().AddBuffInfo(buffId, buffName,type, effect, iconResPath, maxTier, priority, tagList,isPermanent,duration,intervalTime,buffAddUpdate,buffRemoveUpdate);
        }
        else if(a == 2)
        {
            tipContent = BuffDataMgr.Instance().ChangeBuffInfo(buffId, buffName,type, effect, iconResPath, maxTier, priority, tagList, isPermanent, duration, intervalTime, buffAddUpdate, buffRemoveUpdate);
        }


        switch (type)
        {
            case E_BuffType.伤害型:
                BuffDataMgr.Instance().SetBuffChangeDic(buffId, buffChangeDic);
                break;
            case E_BuffType.功能型:
                break;
        }

        EditorUtility.DisplayDialog("", tipContent, "确定");
        InitInfo(true, buffId);

    }

    void RemoveBuff()
    {
        int a = EditorUtility.DisplayDialogComplex("移除Buff", "确定要移除这个Buff", "确定", "取消", "取消");
        if (a == 0)
        {
            //如果buff数据中有这个ID的数据才移除
            //移除
            bool isRemoveSucceed = BuffDataMgr.Instance().RemoveBuffInfo(buffId);

            if (isRemoveSucceed)
            {
                InitInfo(true, buffId - 1);
                EditorUtility.DisplayDialog("", "移除成功", "确定");
            }
            else
                EditorUtility.DisplayDialog("", "并没有该ID的Buff存在", "确定");
            
        }

    }

    private void BuffID()
    {
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Buff的ID", GUILayout.MaxWidth(labelWidth));
        GUILayout.Label(buffId.ToString(), GUILayout.MaxWidth(50));

        if (GUILayout.Button("修改", GUILayout.Width(100), GUILayout.Height(25)))
            isShowIdBox = true;

        if (isShowIdBox)
        {
            EditorGUILayout.BeginHorizontal("box", GUILayout.Width(350));
            GUILayout.Label("请更改ID：", GUILayout.MaxWidth(100));
            inputID = EditorGUILayout.IntField(inputID,GUILayout.Width(50));

            
            if (GUILayout.Button("确定", GUILayout.Width(100)))
            {

                if (BuffDataMgr.Instance().IsHasThisId(inputID))
                {
                    EditorUtility.DisplayDialog("", "这个ID已经存在，请重新输入ID", "确定");
                }
                else
                {
                    buffId = inputID;
                    isShowIdBox = false;
                }
            }
            if (GUILayout.Button("取消", GUILayout.Width(100)))
                isShowIdBox = false;

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndHorizontal();

    }
    
    private void BuffName()
    {
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Buff的名字", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangeNameText);
        buffName = EditorGUILayout.TextField(buffName, GUILayout.Width(50));
        
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangeNameText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffEffect()
    {
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Buff效果", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangeEffectText);
        effect = EditorGUILayout.TextField(effect, GUILayout.Height(200), GUILayout.Width(500));
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangeEffectText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffTier()
    {
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Buff最多具有几层", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangeTierText);
        maxTier = int.Parse(EditorGUILayout.TextField(maxTier.ToString(), GUILayout.Width(50)));
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangeTierText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffPriority()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buff的优先级", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangePriorityText);
        priority = int.Parse(EditorGUILayout.TextField(priority.ToString(), GUILayout.Width(50)));
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangePriorityText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffTags()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buff的标签属性", GUILayout.MaxWidth(labelWidth));


        tag = (E_ElementStats)EditorGUILayout.EnumFlagsField(tag, GUILayout.Width(100));
        tagList = (int)tag;

        foreach (E_ElementStats flag in System.Enum.GetValues(typeof(E_ElementStats)))
        {
            if (flag == E_ElementStats.None) continue; // 跳过 "None" 选项

            if ((tag & flag) == flag) // 判断当前 flag 是否被选中
            {
                string elementName = flag.ToString();
                GUILayout.Label(elementName, GUILayout.Width(30));
            }
            
        }

        EditorGUILayout.EndHorizontal();
    }

    private void BuffDuration()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(50);

        GUILayout.Label("Buff的持续时间", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangeDurationText);
        duration = EditorGUILayout.FloatField(duration, GUILayout.Width(50));
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangeDurationText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffIntervalTime()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(50);

        GUILayout.Label("Buff每搁几秒触发效果", GUILayout.MaxWidth(labelWidth));

        EditorGUI.BeginDisabledGroup(!isCanChangeIntervalTimeText);
        intervalTime = EditorGUILayout.FloatField(intervalTime, GUILayout.Width(50));
        EditorGUI.EndDisabledGroup();

        IsChangeTextButton(ref isCanChangeIntervalTimeText);

        EditorGUILayout.EndHorizontal();
    }

    private void BuffTypeAndChangeStats()
    {

        

        switch (type)
        {
            case E_BuffType.伤害型:

                if (GUILayout.Button("+", GUILayout.Width(50)))
                {
                    if (count < characterStatsNameDic.Count)
                    {
                        count++;
                        characterStatsKeyNameList.Add(characterStatsKeyNameArray);
                        characterStatsNameIndexList.Add(0);
                        buffChangeValueList.Add(0);
                        buffChangeIsPercentList.Add(false);
                        buffChangeIsMaxOrCurrentList.Add(false);

                        buffChangePercentAndValueList.Add(new PercentAndValue(0,false));
                    }

                    else
                        EditorUtility.DisplayDialog("", "没有多余的属性了","确定");
                }

                EditorGUILayout.BeginVertical();



                for (int i = 0; i < count; i++)
                {
                    string beforeKeyName = characterStatsNameDic.GetKeyByValue(characterStatsKeyNameArray[characterStatsNameIndexList[i]]);

                    EditorGUIUtility.labelWidth = 100;
                    EditorGUILayout.BeginHorizontal();
                    //角色属性名字索引列表（从键名字列表中，选取的索引列表）
                    characterStatsNameIndexList[i] = EditorGUILayout.Popup(characterStatsNameIndexList[i], characterStatsKeyNameList[i],GUILayout.Width(200));
                    //buff效果值列表
                    buffChangeValueList[i] = EditorGUILayout.FloatField(buffChangeValueList[i], GUILayout.Width(80));
                    //buff效果是否是百分比列表
                    buffChangeIsPercentList[i] = EditorGUILayout.Toggle("是否是百分比", buffChangeIsPercentList[i], GUILayout.Width(120));
                    if (buffChangeIsPercentList[i])
                    {
                        EditorGUIUtility.labelWidth = 200;
                        buffChangeIsMaxOrCurrentList[i] = EditorGUILayout.Toggle("百分比使用最大还是当前进行计算", buffChangeIsMaxOrCurrentList[i], GUILayout.Width(220));
                        buffChangePercentAndValueList[i] = new PercentAndValue(buffChangeValueList[i], buffChangeIsPercentList[i], buffChangeIsMaxOrCurrentList[i]);
                    }  
                    else
                    {
                        //buff效果百分比和值列表
                        buffChangePercentAndValueList[i] = new PercentAndValue(buffChangeValueList[i], buffChangeIsPercentList[i]);
                    }

                    
                    string keyName = characterStatsNameDic.GetKeyByValue(characterStatsKeyNameArray[characterStatsNameIndexList[i]]);
                    if (!buffChangeDic.ContainsKey(keyName))
                    {
                        buffChangeDic.Add(keyName, buffChangePercentAndValueList[i]);
                        buffChangeDic.Remove(beforeKeyName);
                    }
                    else
                        buffChangeDic[keyName] = buffChangePercentAndValueList[i];

                    if (GUILayout.Button("-", GUILayout.Width(50)))
                    {
                        if (count > 1)
                        {
                            count--;
                            characterStatsKeyNameList.RemoveAt(i);
                            characterStatsNameIndexList.RemoveAt(i);
                            buffChangePercentAndValueList.RemoveAt(i);
                            buffChangeDic.Remove(keyName);
                        }

                    }
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUILayout.EndVertical();

                break;
            case E_BuffType.功能型:
                break;
        }
    }

    private void IsChangeTextButton(ref bool isCanChangeText)
    {

        EditorGUILayout.BeginHorizontal();
        if (!isCanChangeText)
        {
            if (GUILayout.Button("修改", GUILayout.Width(100)))
                isCanChangeText = true;
        }

        if (isCanChangeText)
        {
            if (GUILayout.Button("确定", GUILayout.Width(100)))
                isCanChangeText = false;
        }
        EditorGUILayout.EndHorizontal();
    }

    /// <summary>
    /// 添加角色属性名字
    /// </summary>
    public void AddCharacterStatsNameDic()
    {
        if(!characterStatsNameDic.ContainsKey("CurrentHp"))
            characterStatsNameDic.Add("CurrentHp","当前血量");

        if (!characterStatsNameDic.ContainsKey("CurrentMaxHp"))
            characterStatsNameDic.Add("CurrentMaxHp","最大血量" );

        if (!characterStatsNameDic.ContainsKey("CurrentAtk"))
            characterStatsNameDic.Add("CurrentAtk", "当前攻击力");

        if (!characterStatsNameDic.ContainsKey("CurrentAtkSpeed"))
            characterStatsNameDic.Add("CurrentAtkSpeed", "当前攻击速度");

        if (!characterStatsNameDic.ContainsKey("CurrentDef"))
            characterStatsNameDic.Add("CurrentDef", "当前防御力");

        if (!characterStatsNameDic.ContainsKey("CurrentAtkRadius"))
            characterStatsNameDic.Add("CurrentAtkRadius", "当前攻击范围");

        if (!characterStatsNameDic.ContainsKey("Money"))
            characterStatsNameDic.Add("Money", "获得的金钱或是需要的金钱");

        if (!characterStatsNameDic.ContainsKey("CurrentMoveSpeed"))
            characterStatsNameDic.Add("CurrentMoveSpeed", "当前移动速度");

        if (!characterStatsNameDic.ContainsKey("DamageBoostReduction"))
            characterStatsNameDic.Add("DamageBoostReduction", "百分比增伤减伤");


        //这两个不是属于伤害型属性，它属于功能型
        if (!characterStatsNameDic.ContainsKey("isCanMove"))
            characterStatsNameDic.Add("isCanMove", "当前是否可以移动");

        if (!characterStatsNameDic.ContainsKey("isCanAtk"))
            characterStatsNameDic.Add("isCanAtk", "当前是否可以攻击");

        characterStatsKeyNameArray = characterStatsNameDic.Values.ToArray();
    }
}
