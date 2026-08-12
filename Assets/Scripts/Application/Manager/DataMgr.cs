using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UIElements;

public class DataMgr : Single<DataMgr>
{
    private List<HeroData> heroData;

    public List<HeroData> HeroData => heroData;

    private MonsterData monsterData;

    public MonsterData MonsterData => monsterData;

    private Dictionary<string, CellData> cellData;

    public Dictionary<string, CellData> CellData => cellData;

    private LevelData levelData;

    public LevelData LevelData => levelData;

    private Dictionary<string, WallData> wallData;

    public Dictionary<string, WallData> WallData => wallData;

    private MonsterGeneratorData monsterGeneratorData;

    public MonsterGeneratorData MonsterGeneratorData => monsterGeneratorData;

    private ItemData itemData;

    public ItemData ItemData => itemData;

    private ShootObjData shootObjData;
    public ShootObjData ShootObjData => shootObjData;

    private BackPackInfo backPackInfo;
    public BackPackInfo BackPackInfo => backPackInfo;

    private FetterData fetterData;

    public FetterData FetterData => fetterData;

    private SkillData skillData;
    public SkillData SkillData => skillData;

    public DataMgr()
    {
        heroData = JsonMgr.Instance.LoadJson<List<HeroData>>("HeroData");
        monsterData = JsonMgr.Instance.LoadJson<MonsterData>("MonsterData");
        cellData = JsonMgr.Instance.LoadJson<Dictionary<string, CellData>>("CellData");
        levelData = JsonMgr.Instance.LoadJson<LevelData>("LevelData");
        wallData = JsonMgr.Instance.LoadJson<Dictionary<string, WallData>>("WallData");
        monsterGeneratorData = JsonMgr.Instance.LoadJson<MonsterGeneratorData>("MonsterGeneratorData");
        itemData = JsonMgr.Instance.LoadJson<ItemData>("ItemData");
        shootObjData = JsonMgr.Instance.LoadJson<ShootObjData>("ShootObjData");
        backPackInfo = JsonMgr.Instance.LoadJson<BackPackInfo>("BackPackData");
        fetterData = JsonMgr.Instance.LoadJson<FetterData>("FetterData");
        skillData = JsonMgr.Instance.LoadJson<SkillData>("SkillData");

        if (heroData == null)
            heroData = new List<HeroData>() { new HeroData() };

        if (monsterData == null)
            monsterData = new MonsterData();

        if (cellData == null)
            cellData = new Dictionary<string, CellData>() { { "关卡1", new CellData() } };

        if (levelData == null)
            levelData = new LevelData();

        if (wallData == null)
            wallData = new Dictionary<string, WallData>() { { "关卡1", new WallData() } };

        if (monsterGeneratorData == null)
            monsterGeneratorData = new MonsterGeneratorData();

        if (itemData == null)
            itemData = new ItemData();

        if (shootObjData == null)
            shootObjData = new ShootObjData();

        if(backPackInfo == null)
            backPackInfo = new BackPackInfo();

        if(fetterData == null)
            fetterData = new FetterData();

        if(skillData == null)
            skillData = new SkillData();
    }
    /// <summary>
    /// 保存格子数据
    /// </summary>
    /// <param name="cellInfoList"></param>
    public void SaveCellData(int levelId, List<CellInfo> cellInfoList)
    {
        if (!cellData.ContainsKey("关卡" + levelId))
            cellData.Add("关卡" + levelId, new CellData() { cellList = cellInfoList });
        else
            cellData["关卡" + levelId].cellList = cellInfoList;//将格子数据保存

        JsonMgr.Instance.SaveJson(cellData, "CellData", Application.streamingAssetsPath);
    }
    /// <summary>
    /// 得到格子数据
    /// </summary>
    /// <param name="levelIndex"></param>
    /// <returns></returns>
    public CellInfo GetCellInfo(int levelId, CellVector cellPos)
    {
        return cellData["关卡" + levelId].GetCellInfo(cellPos);
    }
    /// <summary>
    /// 得到该关卡ID的所有格子
    /// </summary>
    /// <param name="levelId"></param>
    /// <returns></returns>
    public List<CellInfo> GetAllCellInfo(int levelId)
    {
        return cellData["关卡" + levelId].cellList;
    }






    /// <summary>
    /// 创建关卡数据
    /// </summary>
    /// <param name="id"></param>
    /// <param name="levelName"></param>
    /// <param name="gridX"></param>
    /// <param name="gridZ"></param>
    public void CreateLevelData(int id, string levelName, string levelSpriteResName, int gridX, int gridZ, int startHp, int startMoney,int startMp)
    {
        LevelInfo levelInfo = levelData.GetLevelInfo(id);
        //如果关卡列表中没有这个关卡，就新建一个关卡数据
        if (levelInfo == null)
        {
            levelData.levelList.Add(new LevelInfo(levelName, levelSpriteResName, id, gridX, gridZ, startHp,startMoney, startMp));
        }
        JsonMgr.Instance.SaveJson(LevelData, "LevelData", Application.streamingAssetsPath);
    }
    public void SaveLevelCameraPos(int id, Transform cameraTran)
    {
        LevelInfo levelInfo = GetLevelInfo(id);
        levelInfo.SetCameraPosAndRotate(cameraTran);
    }
    /// <summary>
    /// 保存关卡数据
    /// </summary>
    /// <param name="levelIndex">关卡索引</param>
    public void SaveLevelData(int id, string levelName, string levelSpriteResName, List<Cell> startCellList, Cell endCell, Cell playerBeginPos, int gridX, int gridZ,int startHp,int startMoney,int startMp)
    {
        LevelInfo levelInfo = GetLevelInfo(id);
        if (levelInfo == null)
        {
            Debug.LogError("并没有该Id的关卡，是否未创建");
        }
        levelInfo.SetName(levelName, levelSpriteResName);
        levelInfo.SetStartEndPos(startCellList, endCell);//设置开始格子位置和结尾格子位置
        levelInfo.SetPlayerBeginPos(playerBeginPos);
        levelInfo.SetGridXZ(gridX, gridZ);
        levelInfo.SetHp(startHp);
        levelInfo.SetMoney(startMoney);
        levelInfo.SetMp(startMp);
        JsonMgr.Instance.SaveJson(LevelData, "LevelData", Application.streamingAssetsPath);
    }
    /// <summary>
    /// 得到关卡数据
    /// </summary>
    /// <param name="levelIndex">关卡索引</param>
    /// <returns></returns>
    public LevelInfo GetLevelInfo(int id)
    {
        return levelData.GetLevelInfo(id);
    }
    /// <summary>
    /// 得到所有关卡数据
    /// </summary>
    /// <returns></returns>
    public List<LevelInfo> GetAllLevelInfo()
    {
        return levelData.levelList;
    }
    /// <summary>
    /// 移除该ID的关卡
    /// </summary>
    /// <param name="id"></param>
    public void RemoveLevelInfo(int id)
    {
        LevelInfo levelInfo = levelData.GetLevelInfo(id);
        if (levelInfo != null)
            levelData.levelList.Remove(levelInfo);
        JsonMgr.Instance.SaveJson(LevelData, "LevelData", Application.streamingAssetsPath);
    }






    /// <summary>
    /// 保存墙数据
    /// </summary>
    /// <param name="levelIndex"></param>
    public void SaveWallData(int levelId, List<WallInfo> wallInfoList)
    {
        if (!wallData.ContainsKey("关卡" + levelId))
            wallData.Add("关卡" + levelId, new WallData() { wallInfoList = wallInfoList });
        else
            WallData["关卡" + levelId].wallInfoList = wallInfoList;
        JsonMgr.Instance.SaveJson(WallData, "WallData", Application.streamingAssetsPath);
    }
    /// <summary>
    /// 得到墙数据
    /// </summary>
    /// <param name="levelIndex"></param>
    /// <param name="cellIndex"></param>
    /// <returns></returns>
    public WallInfo GetWallInfo(int levelId, CellVector pos)
    {
        return wallData["关卡" + levelId].GetWallInfo(pos);
    }
    public List<WallInfo> GetAllWallInfo(int levelId)
    {
        if (!wallData.ContainsKey("关卡" + levelId))
        {
            Debug.LogError("该关卡没有墙数据");
            return null;
        }

        return wallData["关卡" + levelId].wallInfoList;
    }





    public void SaveMonsterData(List<MonsterInfo> monsterInfoList)
    {
        this.MonsterData.monsterInfoList = monsterInfoList;
        JsonMgr.Instance.SaveJson(this.monsterData, "MonsterData", Application.streamingAssetsPath);
    }
    /// <summary>
    /// 保存怪物数据
    /// </summary>
    /// <param name="monsterInfoList"></param>
    public void SaveMonsterData(MonsterData monsterData)
    {
        this.monsterData = monsterData;
        JsonMgr.Instance.SaveJson(this.monsterData, "MonsterData", Application.streamingAssetsPath);
    }
    public void RemoveMonsterData(string monsterName)
    {
        monsterData.RemoveMonsterInfoByName(monsterName);
    }
    public bool IsMonsterHasThisId(int id)
    {
        return monsterData.IsHasThisId(id);
    }
    public bool IsMonsterHasThisName(string name)
    {
        return monsterData.IsHasThisName(name);
    }
    public MonsterInfo GetMonsterInfo(int id)
    {
        return monsterData.GetMonsterInfoById(id);
    }
    /// <summary>
    /// 得到单个怪物数据
    /// </summary>
    /// <param name="monsterName"></param>
    /// <returns></returns>
    public MonsterInfo GetMonsterInfo(string monsterName)
    {
        return monsterData.GetMonsterInfoByName(monsterName);
    }
    /// <summary>
    /// 得到全部怪物数据
    /// </summary>
    /// <returns></returns>
    public List<MonsterInfo> GetAllMonsterInfo()
    {
        return monsterData.monsterInfoList;
    }






    /// <summary>
    /// 保存怪物生成数据
    /// </summary>
    /// <param name="monsterGeneratorData"></param>
    public void SaveMonsterGeneratorData(MonsterGeneratorData monsterGeneratorData)
    {
        this.monsterGeneratorData = monsterGeneratorData;
        JsonMgr.Instance.SaveJson(this.monsterGeneratorData, "MonsterGeneratorData", Application.streamingAssetsPath);
    }
    /// <summary>
    /// 得到怪物生成数据
    /// </summary>
    /// <param name="levelId"></param>
    /// <returns></returns>
    public MonsterGeneratorInfo GetMonsterGeneratorInfo(int levelId)
    {
        return monsterGeneratorData.GetMonsterGeneratorInfo(levelId);
    }




    public void SaveItemData(List<ItemInfo> itemInfoList)
    {
        this.itemData.itemList = itemInfoList;
        this.itemData.Sort();
        JsonMgr.Instance.SaveJson(this.itemData, "ItemData", Application.streamingAssetsPath);
    }
    public void SaveItemInfo(ItemInfo itemInfo)
    {
        itemData.SaveItemInfo(itemInfo);
        JsonMgr.Instance.SaveJson(this.itemData, "ItemData", Application.streamingAssetsPath);
    }
    public void SaveItemData(ItemData itemData)
    {
        SaveItemData(itemData.itemList);
    }
    public ItemInfo GetItemInfo(string name)
    {
        return itemData.GetItemInfo(name);
    }
    public ItemInfo GetItemInfo(int itemId)
    {
        return itemData.GetItemInfo(itemId);
    }
    public List<ItemInfo> GetAllItemInfo()
    {
        return itemData.itemList;
    }



    public void SaveShootObjData(List<ShootObjInfo> shootObjInfoList)
    {
        this.shootObjData.shootObjInfoList = shootObjInfoList;
        this.shootObjData.Sort();
        JsonMgr.Instance.SaveJson(this.shootObjData, "ShootObjData", Application.streamingAssetsPath);
    }
    public void SaveShootObjData(ShootObjData shootObjData)
    {
        this.shootObjData = shootObjData;
        this.shootObjData.Sort();
        JsonMgr.Instance.SaveJson(this.shootObjData, "ShootObjData", Application.streamingAssetsPath);
    }
    public ShootObjInfo GetShootObjInfo(string name)
    {
        return shootObjData.GetShootObjInfo(name);
    }
    public List<ShootObjInfo> GetAllShootObjInfo()
    {
        return this.shootObjData.shootObjInfoList;
    }
    public string[] GetAllShootObjName()
    {
        return shootObjData.GetAllShootObjName();
    }
    public int GetIndexByName(string name)
    {
        return shootObjData.GetIndexByName(name);
    }






    public void SaveBackPackData(Dictionary<string, List<ItemInfo>> items)
    {
        this.backPackInfo.items = items;
        JsonMgr.Instance.SaveJson(backPackInfo, "BackPackData", Application.streamingAssetsPath);
    }
    public List<ItemInfo> GetBackPackData(int id)
    {
        return backPackInfo.GetItem(id);
    }
    public Dictionary<string, List<ItemInfo>> GetAllBackPackData()
    {
        return backPackInfo.GetAllItem();
    }






    public void SaveFetterData(FetterData fetterData)
    {
        this.fetterData = fetterData;
        JsonMgr.Instance.SaveJson(this.fetterData, "FetterData", Application.streamingAssetsPath);
    }

    public void SaveFetterData(List<FetterInfo> fetterInfoList)
    {
        this.fetterData.fetterInfoList = fetterInfoList;
        JsonMgr.Instance.SaveJson(this.fetterData, "FetterData", Application.streamingAssetsPath);
    }

    public FetterInfo GetFetterInfo(string elementName)
    {
        return this.fetterData.GetFetterInfo(elementName);
    }

    public List<FetterInfo> GetAllFetterInfo()
    {
        return this.fetterData.fetterInfoList;
    }
    public List<string> GetAllFetterName()
    {
        return this.fetterData.GetAllFetterName();
    }






    public void SaveSkillData(List<SkillInfo> skillInfoList)
    {
        skillData.skillInfoList = skillInfoList;
        skillData.Sort();
        JsonMgr.Instance.SaveJson(skillData, "SkillData", Application.streamingAssetsPath);
    }

    public void SaveSkillData(SkillData skillData)
    {
        this.skillData = skillData;
        this.skillData.Sort();
        JsonMgr.Instance.SaveJson(this.skillData, "SkillData", Application.streamingAssetsPath);
    }

    public SkillInfo GetSkillInfo(string skillName)
    {
        return skillData.GetSkillInfo(skillName);
    }
    public SkillInfo GetSkillInfo(int id)
    {
        return skillData.GetSkillInfo(id);
    }

    public int GetSkillIndex(string skillName,bool isInitiactiveOrPassivity)
    {
        return skillData.GetSkillIndex(skillName, isInitiactiveOrPassivity);
    }

    public List<SkillInfo> GetAllSkillInfo()
    {
        return skillData.skillInfoList;
    }
}
