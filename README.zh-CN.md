# DVR_Air_Pollution / 基于 VolumeSTCube 的 Unity 可视化项目

## 项目简介

这个仓库是一个用于探索**时变体数据**的 Unity 可视化项目。

它继承了 **VolumeSTCube** 的体渲染和时空探索思路，并在此基础上扩展成了一个更偏实验应用的版本，加入了：

- 时间动画播放
- small multiples 并排对比视图
- 对象选择与基础操作
- 多轴裁剪控制
- 截图记录
- 用户交互日志与相机日志

虽然项目名是 `DVR_Air_Pollution`，但当前场景里也包含了与 `oxygen` 相关的数据对象和传输函数，所以更准确地说，它是一个**通用的体数据时间序列可视化工程**，不只是空气污染演示。

## 这个项目在做什么

从功能上看，这个项目主要用于：

1. 管理和展示多个 3D 体数据
2. 通过体渲染或表面风格渲染进行可视化
3. 用动画模式查看时间变化
4. 用 small multiples 模式并排比较多个时间步
5. 在空间维度上做裁剪
6. 选择并操作单个体对象
7. 记录实验过程中的用户操作和相机行为

这个仓库主要是 **Unity 端的渲染与交互工程**。它**不包含完整的数据预处理流程**。

## 和原始 VolumeSTCube / STC 项目的对比

和原始的 VolumeSTCube 项目相比，这个仓库更适合被理解成：**建立在原始 Unity 渲染部分之上的一个定制化实验应用**，而不是原始项目的完整、干净复刻版。

### 继承自原始 STC / VolumeSTCube 的部分

- 基于体渲染的时空探索思路
- Unity 中的体数据渲染管线
- 基于裁剪的时间/空间探索机制
- 地图、锚点、坐标轴等时空探索组件
- Unity 端对 RAW 体数据的导入方式

### 当前项目新增或更强调的部分

- 更明确的应用级交互流程，例如 `Animation` 和 `Small Multiples` 两种模式
- 面向时间步浏览的动画播放能力
- 用于并排观察多个时间步的多对象比较布局
- 在比较视图中对单个对象进行选择和简单操作
- 把截图也纳入了交互流程
- 更重的用户行为日志与相机日志能力，明显偏向实验记录用途

### 相比完整原始研究流程，这个项目缺少的部分

原始 VolumeSTCube 论文和项目描述的是一个更完整的流程，其中包括在 Unity 渲染之前的数据处理步骤，例如插值和平滑。

而这个仓库**不包含完整的端到端预处理模块**。实际使用时，它要求体数据在导入 Unity 之前就已经准备好。

### 一句话总结

如果把原始 STC / VolumeSTCube 看成**方法原型和研究参考实现**，那么这个仓库更像是**围绕这些思路搭出来的实验型 Unity 应用层**，并且在交互方式和日志记录上做了较多定制扩展。

## 主要交互模式

### 1. Animation 模式

- 按时间顺序逐个播放体数据
- 用时间范围滑块控制要播放的子范围
- 支持播放、暂停和重置式恢复

相关脚本：

- `Assets/Scripts/UI/Panels/MainMenuManager.cs`
- `Assets/Scripts/Experiment/Modes/Animation/AutoPlaySlider.cs`
- `Assets/Scripts/Experiment/Layout/Reposition.cs`

### 2. Small Multiples 模式

- 同时展示多个时间步
- 将对象重新排布成适合比较的布局
- 支持对象选择和简单三维操作

相关脚本：

- `Assets/Scripts/Experiment/Modes/SmallMultiples/ArrangeAroundCamera.cs`
- `Assets/Scripts/Experiment/Modes/SmallMultiples/SteppedArrangement.cs`
- `Assets/Scripts/Experiment/Layout/Reposition.cs`
- `Assets/Scripts/Experiment/Selection/MouseHitIndicator.cs`
- `Assets/Scripts/Experiment/Interaction/ObjectManipulation.cs`

## 数据要求

这个项目要求输入的是**已经准备好的体数据**，而不是原始的时空表格数据。

### 支持的数据形式

内置的 RAW 导入器要求：

- 每个体数据对应一个 `.raw` 文件
- 需要给出体素尺寸：`dimX`、`dimY`、`dimZ`
- 需要给出数据类型：
  - `Int8`
  - `Uint8`
  - `Int16`
  - `Uint16`
  - `Int32`
  - `Uint32`
- 需要给出字节序：
  - `LittleEndian`
  - `BigEndian`
- 可选设置头部跳过字节数

这些参数可以在 Unity 导入窗口手动填写，也可以通过同名 `.ini` 文件自动预填。

### 重要说明

如果你的原始数据是下面这种形式：

- CSV 表格
- 监测站时间序列
- 点数据
- `x, y, time, value` 形式的离散观测值

那么不能直接导入这个 Unity 项目。你需要先在外部把它转换成规则体素网格，再导出成 `.raw` 体数据。

## 项目结构

这个项目目前最适合按四层结构理解。

### 1. 核心体渲染层

- `Assets/Scripts/VolumeData/`
- `Assets/Scripts/VolumeObject/`
- `Assets/Scripts/TransferFunction/`
- `Assets/Scripts/Importing/`
- `Assets/Shaders/`

这一层负责数据加载、3D 纹理生成、传输函数、材质设置和渲染模式。

### 2. 时空探索层

- `Assets/Scripts/MapController/`
- `Assets/Scripts/AnchorController/`
- `Assets/Scripts/AxisController/`
- `Assets/StreamingAssets/anchorList_new_Test100_100_4416_processed.json`

这一层更接近原始 VolumeSTCube 的时空立方体交互逻辑，包括时间裁剪、地图交互、事件锚点和时间轴显示。

### 3. 实验交互层

- `Assets/Scripts/Experiment/`
- `Assets/Scripts/UI/`

这一层是当前项目后加的应用逻辑，负责动画模式、并排对比模式、对象交互和截图等功能。

### 4. 日志与实验支持层

- `Assets/LogTool/`
- `Assets/Scripts/Logger/GlobalLogCounter.cs`
- `Assets/Scripts/Logger/ManipulationEventUtility.cs`

这一层负责记录操作日志和相机日志，为用户研究或实验评估提供支持。

## 主要场景

- `Assets/Scenes/test1.unity`
- `Assets/Scenes/SampleScene.unity`

其中 `test1.unity` 看起来是当前实验配置下的主工作场景。

说明：本地的 `Assets/Scenes/test1.unity` 目前体积过大，不适合直接上传到标准 GitHub 仓库；如果不做瘦身或替换，仓库快照里可能会排除它。

## Unity 版本

- Unity `2022.3.60f1c1`

## 代码现状

这个项目目前是**可用的**，但整体上更接近“科研原型/实验工程”，而不是已经完成工程化整理的产品代码。

当前特点：

- 一些脚本同时混合了 UI、交互和场景控制职责
- 部分布局逻辑存在交叉和重叠
- 许多依赖通过 `FindObjectOfType` 或 `GameObject.Find` 动态查找
- 一些逻辑是在多轮实验中逐步叠加形成的

最近已经做过一轮基础整理，把重复的交互日志逻辑抽到了：

- `Assets/Scripts/Logger/ManipulationEventUtility.cs`
- `Assets/Scripts/README.md`

## 建议的后续整理方向

1. 把布局计算和 UI 按钮处理分离
2. 用序列化引用或场景上下文对象替代重复的场景查找
3. 继续减少交互脚本中的重复逻辑
4. 把 `threeDManipulation`、`SequentialShow` 这类旧脚本改成更清晰的命名

## 相关参考

- VolumeSTCube 项目页：https://zkdeng.org/publication/volumestcube/
- VolumeSTCube 仓库：https://github.com/Kapo-Huang/VolumeSTCube
