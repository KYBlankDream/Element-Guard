# Element Guard（元素守卫）

> 一款基于 Unity 开发的 **3D 体素风格塔防策略游戏**。融合体素方块世界观、植物防御塔养成、五行元素路线与羁绊、动态 A* 寻路以及数据驱动的技能/Buff 引擎。

---

## 1. 项目概览

| 项目属性 | 详情 |
| --- | --- |
| **引擎版本** | Unity `2022.3.17f1c1` |
| **游戏类型** | 3D 体素网格塔防 / 策略养成 |
| **代码规模** | 运行时 C# 脚本 `250` 个（`Assets/Scripts`）+ 编辑器扩展脚本 `16` 个（`Assets/Editor`） |
| **资源规模** | 预制体 `210` 个（`Assets/Resources` 206 个 + `Assets/Prefabs` 4 个）、自定义 Shader `5` 个 |
| **数据驱动** | 运行时统一读取 `Assets/StreamingAssets/*.json`（共 `10` 份核心配置），支持自研 Unity 编辑器窗口可视化配置 |
| **主要依赖** | Unity uGUI、TextMesh Pro、LitJson（内嵌）、StandaloneFileBrowser、Minimal UI Sounds |

---

## 2. 核心玩法与特色系统

### 2.1 动态网格建造与 A* 寻路
- 关卡基于 `40 × 25` 3D 方块网格构建，支持**多格组合墙体/塔槽预览、旋转与放置**（`WallCombinationMgr`、`PreviewObj`）。
- 放置障碍物后，场上怪物通过 `AStarMgr` 动态重新计算通往终点的最短路径，兼具“堵路绕路”与“火力布防”策略维度。

### 2.2 防御塔与五行元素路线
- **攻击单位**：当前已配置 **豌豆射手**、**西瓜投手**、**忧郁菇**、**骰子**（工程内另含 `ArcherTower` 脚本），支持 1–5 级成长、升级换模以及**单体、范围、穿透、弹射、连击**等多种可组合攻击模式。
- **五行元素装配**：提供 **火、水、木、金、土** 五种元素道具，可装配至防御塔上，解锁对应的元素属性增量与专属元素技能分支。
- **元素羁绊（Fetter）**：当场上指定元素的数量满足条件时，由 `FetterMgr` 触发全局元素羁绊事件（如雨、雪等环境/全局机制）。

### 2.3 技能与 Buff 引擎
- **技能系统**：当前 `SkillData.json` 已定义 **67 个技能**，配合 `SkillRuntimeFactory` 与 `Assets/Scripts/Application/Skill/` 下 50+ 运行时技能脚本，按主动释放或被动触发时机（攻击时、命中后、进入射程、条件触发等）执行。
- **Buff 系统**：内置 15 种核心 Buff，涵盖状态控制（冰冻、眩晕、缠绕、禁锢、魅惑等）、持续伤害（燃烧、腐蚀、诅咒）、破甲与属性增益/减益（攻速、攻击力、射程、移速）。

### 2.4 经济、矿石、功能道具与陷阱
- **矿石经济**：内置铜、铁、金、钻石、绿宝石 5 种矿石方块（`Ore`），提供局内金币收益。
- **功能道具与场景机关**：塔槽、发射器（`Emitter` + `Arrow`）、TNT、火焰、信标（`Beacon`）、铁轨与矿车（`Rail` / `Minecar`）、传送门与流体贴图动画。
- **防御陷阱**：土豆雷、甜浆果、食人花、毒尸花、魅惑菇（可魅惑敌方单位）。

### 2.5 怪物生态与昼夜循环
- **怪物阵容**：已配置 **15 个怪物条目**，包含敌对生物（僵尸、小白、苦力怕、史莱姆、小史莱姆、蜘蛛、末影人）与动物/中立系（羊、猪、牛、鸡、狼、蜜蜂、乌龟等），支持地面与飞行单位（`E_MonsterType.Fly`）。
- **昼夜与光照**：内置 `0–24000` 游戏时间循环（`LevelMgr` / `GameMgr`）与动态光照/局部自发光控制（`Illumination`、`LocalEmissiveLight`）。

### 2.6 已配置关卡
当前 `LevelData.json` 包含 **3 个正式关卡**（统一为 `40 × 25` 网格，初始生命 `20`、金币 `1000`、魔力 `10`）：
1. **关卡 1：白桦森林**（单入口）
2. **关卡 2：沙滩**（单入口）
3. **关卡 3：平原**（双入口）

---

## 3. 目录结构与技术架构

### 3.1 项目目录一览
```text
Element Guard/
├── Assets/
│   ├── Scenes/                  # 场景文件（StartScene / MainScene / EditorScene）
│   ├── Scripts/
│   │   ├── Application/         # 游戏核心业务层
│   │   │   ├── Buff/            # Buff 基类、处理器及 15 种具体 Buff
│   │   │   ├── Character/       # 角色基类、防御塔(AtkWall)、怪物(Monster)、弹体(ShootObj)、玩家与英雄
│   │   │   ├── Data/            # 24 个数据结构定义（Level/Item/Monster/Skill/Cell/Wall 等）
│   │   │   ├── Effect/          # 技能指示器、范围预览、特效控制
│   │   │   ├── Fetter/          # 元素羁绊表现（雨、雪等）
│   │   │   ├── Main/            # 启动入口（Entrance）与主控（MainPlayer）
│   │   │   ├── Manager/         # 15 个核心业务管理器
│   │   │   ├── Map/             # 网格单元（Cell / NullCell / TowerSlot / PreviewObj）
│   │   │   ├── PutObject/       # 墙体、矿石、功能道具、陷阱、动态贴图方块
│   │   │   ├── Scene/           # 相机、光照、描边、矿车与铁轨
│   │   │   ├── Skill/           # 技能基类、技能工厂及火/水/木/金/土技能实现
│   │   │   ├── UI/              # 各类面板（主界面、选关、局内 HUD、属性、设置、改键等）
│   │   │   └── Video/           # 过场视频控制
│   │   └── Tool/
│   │       ├── Frame/           # 通用底层框架（单例、对象池、事件、资源、UI、音频、输入与改键等）
│   │       ├── Json/            # JSON 管理器与 LitJson
│   │       └── Tool/            # 常量、扩展方法、接口与法线平滑工具
│   ├── Editor/                  # 16 个自研 Unity 编辑器扩展工具
│   ├── StreamingAssets/         # 运行时 JSON 配置文件（10 份）
│   ├── Excel/                   # 策划数值 Excel 源文件（6 份）
│   ├── Resources/               # 动态加载预制体与资源（206 个 Prefab）
│   ├── Prefabs/                 # 场景级预制体
│   ├── Shader/                  # 自定义 Shader（Outline / TopOutline / GlowEffect 等）
│   ├── ArtRes/                  # 美术资源
│   ├── Animator/                # 动画控制器
│   └── Video/                   # 过场视频资源
├── 制作说明与配置表/             # 策划案、制作配置指南与数值工作簿
├── Packages/                    # Unity Package 依赖清单
└── ProjectSettings/             # Unity 工程设置
```

### 3.2 架构分层说明
- **通用框架层（`Assets/Scripts/Tool/Frame/`）**：提供 `Single`/`SingleMono` 单例基类、`PoolMgr` 对象池、`EventEnterMgr` 事件中心、`ResMgr` 资源加载、`UIMgr` 分层 UI 管理、`MusicMgr` 音频管理、`InputMgr` & `ChangeKeyMgr` 输入与自定义按键映射、`SceneMgr` 场景切换及 `MonoMgr` 全局协程/帧更新调度。
- **核心业务层（`Assets/Scripts/Application/Manager/`）**：由 `DataMgr` 负责全量 JSON 读写，`LevelMgr` 驱动关卡初始化与局内资源管理，`MonsterGenerator` 与 `MonsterMgr` 负责波次刷怪与敌人管理，`SkillMgr` / `SkillCoolMgr` 管理技能执行与冷却，`ElementMgr` / `FetterMgr` 处理元素统计与羁绊激活。
- **编辑器工具链（`Assets/Editor/`）**：在 Unity 菜单 `编辑器拓展` 下提供可视化配置窗口，覆盖道具/塔列表、元素与攻击墙、技能配置、Buff 编辑、弹体编辑、怪物与波次生成、地图格子与场景编辑，以及 `RenderTextureToPNG` 图标导出工具。

---

## 4. 场景与运行方式

### 4.1 场景列表
- `Assets/Scenes/StartScene.unity`：游戏启动主界面（挂载 `Entrance.cs`，初始化输入、改键、UI 与主界面音乐）。
- `Assets/Scenes/MainScene.unity`：关卡战斗主场景（运行时由 `LevelMgr.StartLevel(id)` 动态生成地图与实体）。
- `Assets/Scenes/EditorScene.unity`：内置关卡/地图编辑辅助场景。

### 4.2 快速开始
1. 使用 **Unity 2022.3.17f1c1** 打开项目根目录 `Element Guard`。
2. 打开 `Assets/Scenes/StartScene.unity` 并点击 Play 运行游戏。
3. 如需编辑数值与关卡配置，可在 Unity 顶部菜单打开 `编辑器拓展` 对应窗口，修改后保存至 `Assets/StreamingAssets/*.json`。
4. 详细策划数值与编辑器配置流程，请参考目录 [`制作说明与配置表/`](制作说明与配置表/) 中的：
   - [`ElementGuard_游戏整体策划案.md`](制作说明与配置表/ElementGuard_游戏整体策划案.md)
   - [`项目制作与配置指南.md`](制作说明与配置表/项目制作与配置指南.md)

---

## 5. 当前项目检查报告与待完善事项

通过全面检查当前代码、配置与工程设置，梳理出以下**现状与建议优先处理项**：

1. **基地漏怪扣血未接通**
   - `Assets/Scripts/Application/Character/Monster.cs` 的 `ReachEnd()` 中基地扣血逻辑目前被注释（`//GameMgr.Instance().ChangeHp(-1);`），怪物抵达终点后仅回收到对象池，尚未触发基地扣血与失败判定。
2. **部分怪物数据与经济产出待补全**
   - `Assets/StreamingAssets/MonsterData.json` 中全部 15 种怪物的 `sellMoney` 均为 `0`，当前击杀怪物不会产出金币。
   - 乌龟（ID `115`）、鸡（ID `101`）、蜘蛛（ID `6`）的生命值 `hp` 为 `0`；ID `104` 的 `resName` 为空，启用前需补齐配置。
3. **关卡配置完整性待核对**
   - `MonsterGeneratorData.json` 目前仅包含关卡 1 与关卡 2 的波次生成器数据，**关卡 3（平原）**尚未配置刷怪波次。
   - 关卡 2（沙滩）在 `CellData.json` 中包含 `1001` 个格子（标准 `40 × 25` 应为 `1000` 格），建议排查多余格子坐标。
4. **Build Settings 启动场景顺序**
   - `ProjectSettings/EditorBuildSettings.asset` 中 `EditorScene.unity` 当前位于索引 `0`，`StartScene.unity` 位于索引 `1`。打包发布前建议将 `StartScene.unity` 调整为首个场景。
5. **代码文件编码与仓库整洁度**
   - 部分 C# 脚本存在非 UTF-8（如 GBK/GB2312）编码，容易在不同 IDE 或跨平台协作时出现中文注释乱码，建议统一转换为 UTF-8。
   - 项目根目录存在较大的压缩包 `Assets.zip`，且当前 Git 工作区存在未提交的改动，建议清理临时压缩包并按功能模块整理提交。
6. **Excel 与 JSON 同步说明**
   - `Assets/Excel/` 下的表格不会在运行时自动同步到 `Assets/StreamingAssets/*.json`，实际生效数据均以 JSON 为准。
