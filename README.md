# 更好的超涡轮升级 · Cheaper SuperTurbine Upgrade

> 《深空当铺》（**Probably Stolen**）的 mod：让「电子元件」和「金属锭」也能喂养「超科技涡轮增压器」升级。

[![Steam Workshop](https://img.shields.io/badge/Steam%20Workshop-3846619660-1b2838)](https://steamcommunity.com/sharedfiles/filedetails/?id=3846619660)
[![Game Version](https://img.shields.io/badge/game-0.46d-4CBF6A)](#兼容性)
[![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

---

## 简介

原版游戏里，「超科技涡轮增压器」（Hypertech Turbo Booster）只能用「高级涡轮增压器」喂养升级，而高级涡轮本身要消耗稀缺材料。后期批量生产雷霆种子时，这条链路会卡在材料上。

装上本 mod 后，**「电子元件」与「金属锭」也能直接喂给超科技涡轮升级**，效果与喂高级涡轮完全一致，材料来源宽松得多。

> 注意：本 mod 会明显降低后期升级成本，**可能影响原版平衡**，主要面向已经进入后期的存档。

## 功能

- 电子元件、金属锭均可喂养超科技涡轮增压器，**每次 +5 充能速率**，与喂高级涡轮唯一一致（数值直接复用游戏原版函数，不存在第二套数值）
- 电力消耗（`machinery_drawn_power` / `MACHINERY_DRAWN_POWER_BASE`）随升级同步提高，与原生行为相同
- 材料消耗走游戏原版逻辑，「工匠」天赋的 1/20 不消耗照常生效
- 超科技涡轮的 tooltip 会多出一行提示（中/英文本地化）
- **不影响**两种材料的任何原有用途：金属锭修笼子 / 水箱 / RAS / 贩卖机核心，电子元件修模块 / 冰箱 / 瓶印机 / 电流转换器 / 反应堆
- 纯行为修改，**不新增物品、不改存档结构**，可随时停用（需重启游戏）

## 安装

### 方式一：创意工坊（推荐）

在 Steam 创意工坊订阅：<https://steamcommunity.com/sharedfiles/filedetails/?id=3846619660>

订阅后在游戏 `Mods` 菜单里启用即可（首次可能需要点一次 `Review and enable`）。

### 方式二：手动安装

1. 下载本仓库的 `package\` 目录内容（或 Release 里的压缩包）
2. 放到游戏目录：
   ```
   <Steam>\steamapps\common\Probably Stolen\Mods\CheaperSuperTurbineUpgrade\
   ```
   确保 `manifest.xml` 与 `CheaperSuperTurbineUpgrade.dll` 直接位于该文件夹内（不要再套一层）
3. 启动游戏 → `Mods` 菜单 → 启用 `更好的超涡轮升级` → 重启游戏

> 同一 AppID 下，本地 `Mods\<ID>\` 优先于创意工坊副本。测试订阅版时请先移走本地文件夹。

## 兼容性

| 项 | 说明 |
| --- | --- |
| 游戏版本 | 正式版 **0.46d**（manifest 声明 `0.46D`） |
| 运行环境 | Unity 2021.3.45 / `netstandard2.1` |
| 依赖 | 无。不打包 `0Harmony.dll` 等框架 DLL |
| 能力声明 | `<Capabilities />` 为空：**不读写文件、不联网、不起进程、不碰 Steam 接口** |
| 存档 | 不修改存档结构，可随时添加 / 移除（移除后已升级的属性值会保留，属正常） |
| 冲突 | 仅追加目标委托，不与其它 mod 抢同一行为；理论上与大多数平衡类 mod 兼容 |

**停用 / 启用 mod 需要重启游戏**（游戏本身不允许同进程热切换，这是引擎侧限制，不是本 mod 的问题）。

## 实现原理

一句话：**把「能喂超科技涡轮」的判定扩大，执行仍交回原版函数。**

1. Harmony postfix 打在 `MaterialDirectory.MetalIngot()` 与 `MaterialDirectory.Electronic()` 两个私有工厂方法上——金属锭与电子元件的**唯一创建入口**（含读档、生成器、购买等所有路径）。物品每次被重建都会重新挂载委托。
2. 用 `Delegate.Combine` **追加**（不覆盖）`mayThisTargetItemFunc` / `canThisTargetItemFunc` / `onThisTargetItemFunc`，因此原版针对这两种材料的全部用途原封不动。
3. 判定成立时执行顺序与原版高级涡轮分支完全一致：
   `MachineTurboBoosterAdv.UpgradeHypertech(target)` → 播放 `turbo` 音效 → `StartingPerkContent.ConsumeUpgradeMaterial(source)`。
4. 静态门闸 + 幂等挂载：重复挂载会被识别；mod 停用后残留委托只会空转返回。
5. 升级 / 音效 / 消耗三段独立异常保护——**升级失败就不会消耗材料**，不会出现「白吃材料」的情况。

## 从源码构建

需要 .NET SDK 6.0+（实测 9.0.314）与游戏本体（提供 `Assembly-CSharp.dll` 等引用）。

```powershell
# 默认从 E:\steam\steamapps\common\Probably Stolen 取依赖；换路径用 -p:GameDir=...
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Probably Stolen"
```

Release 构建会自动做两件事：

1. 把 DLL 复制进 `package\`（= 创意工坊上传内容）
2. 把 `package\` 整体同步进 `<GameDir>\Mods\CheaperSuperTurbineUpgrade\`

## 目录结构

```
CheaperSuperTurbineUpgrade\
├─ src\
│  ├─ ModEntry.cs                 # IMod 入口：Init / OnEnable / OnDisable、tooltip 钩子
│  ├─ HypertechUpgradePatch.cs    # Harmony postfix：两个材料工厂
│  └─ UpgradeRules.cs             # 判定、挂载、升级与消耗逻辑
├─ package\                       # 游戏内安装内容 = 创意工坊上传内容（唯一上传单元）
│  ├─ manifest.xml
│  ├─ CheaperSuperTurbineUpgrade.dll
│  ├─ preview.png
│  ├─ description.txt
│  └─ Localization\{zh,en}.csv
├─ preview_src\                   # 预览图素材（游戏原始贴图与 8× 放大版）
├─ workshop.vdf                   # steamcmd 上传配置
├─ upload.ps1                     # 上传命令包装
└─ CheaperSuperTurbineUpgrade.csproj
```

## 已知问题

- **vdf 里的 `visibility` 会被 `workshop_build_item` 忽略**：改可见性请去创意工坊条目页手动操作。
- **vdf 的 `description` 不支持 `\n` 转义**：必须在引号内写真实换行，否则工坊页面会显示字面 `\n`。
- 新发布的工坊条目可能需要数十分钟到一天才会出现在搜索结果里，并建议手动补 `Mod` / `Gameplay` 标签。

## 许可

[MIT](LICENSE) © 2026 QuantIzuna

游戏本体、其素材与商标归 Questing Goose Studio 所有；本仓库只包含 mod 源代码与自制资源。

## 致谢

- 游戏：**Probably Stolen** — Questing Goose Studio
- 模组 API 与文档：[`dragonpan2/probably-stolen-modding`](https://github.com/dragonpan2/probably-stolen-modding)
- Harmony：[`pardeike/Harmony`](https://github.com/pardeike/Harmony)
