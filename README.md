# KKS_FreeHAutoPlay & KKS_TrackingCamera

面向 Koikatsu Sunshine（KKS）的一套 H 场景体验增强插件集合，包含自动播放控制插件 `KKS_FreeHAutoPlay` 与多机位智能追踪镜头插件 `KKS_TrackingCamera`，采用共享源码层与精简 MSBuild 工程结构，提供完整源码与可直接安装的插件文件。

## 插件功能与效果

### 1. `KKS_FreeHAutoPlay`（H 场景自动播放与选单增强）

- **全自动流程推进**：在 H 场景中按可自定义时长依次自动推进慢速 / 中速 / 快速、冲刺次数、高潮次数与倒计时，并配合 `AutoSpeed` 自动调节节奏速度，解放双手。
- **底部状态栏与快捷控制**：实时显示当前动作名称、角色姓名与状态信息，支持一键启动 / 暂停 / 停止自动播放以及快捷隐藏 / 显示 H 界面 UI。
- **动作扩展与游玩记录**：支持解锁全部动作姿势、扩展动作子菜单，并记录姿势与角色的星级收藏及游玩次数。
- **选单列表增强**：为角色卡列表、服装卡列表与地图选择界面增加排序、星标与筛选扩展功能。

### 2. `KKS_TrackingCamera`（多机位智能追踪镜头与场景辅助）

- **多机位分屏与智能目标追踪**：支持单画面及多画面分屏布局，通过虚拟镜头实时跟随目标角色的指定部位 / 骨骼；可按需切换视距、构图比例、绑定模式与预设视角，并支持配置导入导出。
- **自动运镜与定时切镜**：支持镜头自动环绕摆动（可调旋转轴、角度上限与速度），以及多机位按设定间隔自动轮播切换，轻松获得动态观影视角。
- **镜头防遮挡与男性显示控制**：自动隐藏镜头与角色之间的场景地图障碍物及人物遮挡，并支持快速切换男性模型渲染着色模式。
- **独立补光与场景打光**：每个机位自带独立镜头补光灯（支持开关、亮度调节与按角色控制照明），同时集成三点打光、面部补光与点光源面板。
- **场景内快捷微调面板**：在 H 场景内直接呼出角色身形微调、服装穿脱步骤控制与偏好设置，无需切出场景即可调整画面效果。

## 安装方式与校验

下载 Release `v0.0.16-fix.2` 中的两份 DLL 文件，覆盖放入游戏目录下的 `BepInEx/plugins/KKS_FreeHAutoPlay/` 即可：

| 文件 | 大小 | SHA-256 |
|---|---|---|
| `KKS_FreeHAutoPlay.dll` | `2,227,200` B | `3BBC87FC6B7CC40E865ACF7AF87CEEEFE2B637E884C025D49DEDC105DE119195` |
| `KKS_TrackingCamera.dll` | `2,531,840` B | `965499EBC7AFD8A9A575ED45130DAAA8313207F3C5ED26DC17FD29CBF6F1109A` |

## 仓库结构

```text
KKS_FreeHAutoPlay-TrackingCamera/
├── src/
│   ├── Directory.Build.props                # 公共编译属性、游戏依赖引用及 Shared 源码挂载
│   ├── KKS_FreeHAutoPlay/                   # KKS_FreeHAutoPlay 核心源码与精简工程（9 个核心 .cs）
│   ├── KKS_TrackingCamera/                  # KKS_TrackingCamera 核心源码与精简工程（29 个核心 .cs）
│   └── Shared/                              # 两款插件共用源码（编译期直接编入各自 DLL）
│       ├── KKS_Common/                      # 公共框架、UI 控件与配置工具
│       ├── AnimationLoader/                 # 动作列表加载扩展
│       └── ThirdParty/                      # 内嵌第三方开源库（InputAsRx / UnityEngine.UI.Extensions 等）
├── Directory.Build.props                    # 根级 KKSGameDir 导入（支持环境变量与 .user 覆盖）
├── KKS_FreeHAutoPlay-TrackingCamera.sln     # 解决方案文件
├── LICENSE                                  # MIT 许可证
├── .gitignore
└── README.md
```

## 从源码编译

仓库不包含任何硬编码路径或游戏程序集，需自行指定 Koikatsu Sunshine 游戏根目录（支持以下任一方式）：

1. 命令行参数：
   ```powershell
   dotnet build KKS_FreeHAutoPlay-TrackingCamera.sln -c Release -p:KKSGameDir="<你的 KKS 游戏根目录>"
   ```
2. 环境变量：设置 `KKS_GAME_DIR` 指向游戏根目录后执行 `dotnet build -c Release`。
3. 自定义覆盖文件：在仓库根目录创建 `Directory.Build.props.user`（已被 `.gitignore` 忽略）：
   ```xml
   <Project>
     <PropertyGroup>
       <KKSGameDir>你的 KKS 游戏根目录</KKSGameDir>
     </PropertyGroup>
   </Project>
   ```

编译产物位于：
- `src/KKS_FreeHAutoPlay/bin/Release/KKS_FreeHAutoPlay.dll`
- `src/KKS_TrackingCamera/bin/Release/KKS_TrackingCamera.dll`

## 版权与说明

- 本仓库工程整理与新增内容遵循仓库根目录的 MIT `LICENSE`。
- 原插件版权归原作者所有（程序集信息标注 `Copyright © 2021`）。公开检索未找到两者的原始开源仓库；如原作者后续提供官方仓库或提出移除请求，可随时联系配合处理。
