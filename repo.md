# b688_pre

## Repo简介

这是一个基于 C# 和 Godot 4.4.1 引擎开发的2D游戏项目。游戏使用了一个基于触发器和效果的抽象系统，玩家可以控制实体（Entity）进行各种操作。项目使用 C# 作为主要编程语言，通过 Godot 的 Mono 支持运行。

**技术栈**：
- C# (.NET 8)
- Godot 4.4.1 (Mono版本)

**项目结构**：
- `Global.cs`：全局游戏管理器，处理实体生成、触发器处理、升级系统等核心逻辑
- `Entity.cs`：实体类，代表游戏中的各种角色和对象
- `CoreBasic.cs`、`CoreManual.cs`、`CoreAuto.cs`：三种不同类型的核心组件，控制实体的行为模式
- `TriggerLine.cs`：触发器连线可视化
- `Projectile.cs`：弹道类，处理弹道的移动和墙壁碰撞
- `NPC.cs`：NPC类，处理NPC的游走、追逐和射击行为
- `levels/`：关卡数据文件（JSON格式）
- `resources/`：游戏资源文件

**主要功能**：
- 基于触发器和效果的复杂游戏系统
- 实体对齐系统（player, friendly, neutral, enemy, boss）
- 升级系统，包括属性提升、事件概率调整等
- 关卡加载和管理
- 可视化的事件和属性形状系统
- 弹道系统，支持墙壁碰撞检测
- NPC系统，支持随机游走和追逐玩家
- 玩家被击中计数器

**当前实现**：
- 实体系统已实现，支持多种对齐类型和核心类型
- 触发器和效果系统已实现
- 升级选择系统已实现
- 关卡加载系统已实现
- 弹道系统已实现，弹道会击中墙壁并在切换关卡时清除
- NPC系统已实现，NPC会在每个关卡生成，随机游走，在玩家50px内时追逐并射击
- 玩家被击中计数器已实现，显示在屏幕上

## 题目Prompt

Make projectiles hit the walls. Clear all projectiles when level switches. Create a NPC class with minimal features to be expanded upon later. Place a NPC walking around each room on each level. NPC are PNG images stored as sprites/npc_x.png with x being 1, 2, 3 in the same format as the player sprite. Projectiles should also make NPCs disappear. Have the NPCs wander randomly until the player is within 50px. Then, the NPCs should move toward the player and shoot projectiles. Create a counter on screen that tracks how many times the player is hit with a projectile.

## PR链接

待创建
