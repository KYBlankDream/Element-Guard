using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MonsterGenerator : SingleMono<MonsterGenerator>
{

    public List<CellVector> spawnPosList; //怪物生成格子

    public Dictionary<string,int> alllWaveDic;//怪物生成波数

    //怪物每波，每波需要出现的怪物进行先进先出[入口][波数]
    public Dictionary<int, Dictionary<int, Queue>> waveDic = new Dictionary<int, Dictionary<int, Queue>>();

    public int firstWaveTime;//首次波次出现时间
    public int waveTime;//波次之间间隔
    public int waveOneTime;//波次内怪物出现间隔

    public MonsterGeneratorInfo monsterGeneratorInfo;

    private int levelId;

    List<List<Cell>> shortesPathList = new List<List<Cell>>();


    List<MonsterGeneratorTip> allTips = new List<MonsterGeneratorTip>();

    public override void Awake()
    {
        base.Awake();
        //获得关卡的ID，并且得到怪物生成数据
        levelId = LevelMgr.Instance().levelId;
        this.monsterGeneratorInfo = DataMgr.Instance().GetMonsterGeneratorInfo(levelId);

        //生成位置的格子
        spawnPosList = LevelMgr.Instance().startPosList;

        SetShortesPath();

        //总波数的获取
        alllWaveDic = monsterGeneratorInfo.allWaveDic;

        for (int m = 1; m <= monsterGeneratorInfo.waveDic.Count; m++)
        {
            //遍历本地存储的数据
            //这里不知道对否
            int maxWave = monsterGeneratorInfo.waveDic[m.ToString()].Keys.Max(k => int.Parse(k));
            for (int i = 1; i <= maxWave; i++)
            {
                //如果还没有这个入口，那么就添加这个入口
                if (!waveDic.ContainsKey(m))
                    waveDic.Add(m, new Dictionary<int, Queue>());
                //如果这个入口还没有这波，那么就添加这波
                if (!waveDic[m].ContainsKey(i))
                    waveDic[m].Add(i, new Queue());
                //如果这个入口没有这个波数，那么跳过这个波数
                if (!monsterGeneratorInfo.waveDic[m.ToString()].ContainsKey(i.ToString()))
                    continue;
                for (int j = 0; j < monsterGeneratorInfo.waveDic[m.ToString()][i.ToString()].Count; j++)
                {
                    //从怪物生成数据中取出
                    waveDic[m][i].Enqueue(monsterGeneratorInfo.waveDic[m.ToString()][i.ToString()][j]);
                }
            }
        }


        
        //怪物生成和波数之间的各个时间获取
        firstWaveTime = monsterGeneratorInfo.firstWaveTime;
        waveTime = monsterGeneratorInfo.waveTime;
        waveOneTime = monsterGeneratorInfo.waveOneTime;
    }

    /// <summary>
    /// 设置最短路径
    /// </summary>
    public void SetShortesPath()
    {
        //最短路径
        shortesPathList = LevelMgr.Instance().GetShortesPath();

        CurrentSceneMonsterResetPath();
    }

    /// <summary>
    /// 当前场景中怪物重新设置路径
    /// </summary>
    public void CurrentSceneMonsterResetPath()
    {
        //场上的怪物进行重新设置路线
#warning 这里如果怪物数量多的情况下，需要用到协程来缓解压力，因为这里是找的所有怪物
        //如果场景上有怪物的情况下
        if (LevelMgr.Instance().CurrentMonsterNum > 0)
        {
            //怪物重新寻找最短路线(怪物类型，不包括非活动对象，不进行排序)
            Monster[] monsterArray = FindObjectsByType<Monster>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < monsterArray.Length; i++)
            {
                monsterArray[i].GetPath();
            }
        }
    }


    public void AddAllTips(MonsterGeneratorTip tip)
    {
        if (!allTips.Contains(tip))
        {
            allTips.Add(tip);
        }
    }

    int currentWave =1;//当前波数

    /// <summary>
    /// 开始生成怪物
    /// </summary>
    public void StartGenerator(int entrance,MonsterGeneratorTip tipComp,bool isPoint)
    {
        if (!waveDic[entrance].ContainsKey(currentWave))
            return;

        if (isPoint)
        {
            foreach (var tip in allTips)
            {
                tip.ShowHide(false); // **隐藏所有 UI**
            }
        }

        //有几个入口，开几个协程
        StartCoroutine(SpawnWave(entrance, tipComp));
    }

    private IEnumerator SpawnWave(int entrance, MonsterGeneratorTip tipComp)
    {

        // 如果入口的这波有怪物
        if (waveDic[entrance][currentWave].Count > 0)
        {
            //当这波怪物波数中还有没出完的怪物
            while (true)
            {
                //从该波怪物中拿出怪物，先进去的先出来
                object monsterComp = waveDic[entrance][currentWave].Dequeue();

                //如果队列中是Monster数据，就转为Monster数据并创建
                if (monsterComp is MonsterInfo)
                    SpawnMgr.Instance().SpawnMonster(entrance, shortesPathList[entrance - 1], Consts.Res_Monster + (monsterComp as MonsterInfo).resName);

                if (waveDic[entrance][currentWave].Count <= 0)
                    break;

                //延迟每个怪出现时间
                yield return new WaitForSeconds(waveOneTime);

            }

            //移除该入口已经加载完的怪物波数
            waveDic[entrance].Remove(currentWave);

            //这里是为了确保不同入口的 怪物数量不同 导致数量少的入口提前进行判断
            for (int i = 1; i <= waveDic.Count; i++)
            {
                while (true)
                {
                    if (!waveDic[i].ContainsKey(currentWave))
                        break;

                    yield return null;
                    continue;
                }
            }

            
            currentWave++;
            foreach (var tip in allTips)
            {
                if (waveDic[tip.entrance].ContainsKey(currentWave) && waveDic[tip.entrance][currentWave].Count > 0)
                {
                    tip.SetSecond(waveTime);
                }

            }
        }
    }

}
