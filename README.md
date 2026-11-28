Gobang - 基于 Alpha-Beta 剪枝的五子棋 AI 对战程序
基于 C#/.NET 实现的控制台五子棋游戏，内置 Alpha-Beta 剪枝博弈搜索 AI 对手，采用棋型模板匹配的局面评估函数与候选落子剪枝策略，支持人机对战与 AI 参数配置化管理。
功能特性
- 完整的 13×13 五子棋规则实现，包含落子合法性校验、四方向五连胜负判定
- 泛型化 Alpha-Beta 剪枝搜索树框架，可复用至其他零和博弈场景
- 一维棋型模板匹配的局面评估函数，覆盖横、竖、正斜、反斜全方向棋型打分
- 二维棋盘模板 + 曼哈顿距离加权的候选落子排序与剪枝，大幅提升搜索效率
- AI 参数支持 JSON 文件导入导出，便于调参与棋型模板扩展
- 分层架构设计，基础设施层提供通用数据结构、序列化工具与数学扩展
- 控制台可视化棋盘与人机对战交互流程
技术栈
- 开发语言：C#
- 运行环境：.NET 6 及以上
- 序列化：System.Text.Json（含自定义二维数组转换器）
- 核心算法：Alpha-Beta 剪枝、极小极大搜索、模板匹配、博弈树搜索
项目结构
Gobang/
├── .sharplsp/                 # LSP 配置目录
├── .vscode/                   # VS Code 配置目录
├── Gobang/                    # 主项目目录
│   ├── AI/                    # AI 算法层
│   │   ├── AlphaBetaAlgorithm.cs    # 五子棋专属 Alpha-Beta 算法实现
│   │   └── AlphaBetaSearchTree.cs   # 泛型 Alpha-Beta 搜索树通用框架
│   ├── bin/                   # 编译输出目录
│   ├── Core/                  # 游戏核心逻辑层
│   │   ├── Gobang.cs          # 棋局核心：落子、判负、控制台渲染
│   │   └── HumanMachineGame.cs # 人机对战流程控制器
│   ├── Data/                  # 配置数据
│   │   └── Parameter.json     # AI 模板与权重参数文件
│   ├── Infrastructure/        # 基础设施层
│   │   ├── DataStructures/
│   │   │   └── Tree.cs        # 通用树节点数据结构
│   │   ├── Serialization/
│   │   │   └── JsonFunction.cs # JSON 序列化辅助工具
│   │   └── MathPlus.cs        # 数学工具扩展方法
│   ├── Models/                # 数据模型层
│   │   ├── ABparameters.cs    # AI 参数容器，模板管理与 JSON 序列化
│   │   ├── GobangAction.cs    # 落子动作封装，支持等值比较
│   │   └── GobangState.cs     # 棋局状态，支持状态前进/回退
│   ├── obj/                   # 编译中间文件
│   ├── Gobang.csproj          # 项目配置文件
│   └── Program.cs             # 程序入口
├── .gitignore
└── Gobang.sln                 # 解决方案文件
快速开始
环境要求
- .NET SDK 6.0 及以上版本
运行步骤
1. 克隆或下载项目源码
2. 确保 Gobang/Data/Parameter.json 参数文件存在且路径正确
3. 在解决方案根目录执行：
dotnet run --project Gobang/Gobang.csproj
1. 按照控制台提示，以「行号 列号」格式输入落子位置，例如：
7 7
棋盘行列编号均为 1~13，中心位置为 (7,7)；先手执 X（值为 1），后手执 O（值为 -1）
核心算法说明
1. Alpha-Beta 剪枝搜索
基于极小极大（Minimax）框架实现 Alpha-Beta 剪枝，通过维护 alpha（最大化方下界）与 beta（最小化方上界）剪去不可能更优的分支，在相同深度下显著减少搜索节点数。
- 支持自定义最大搜索深度 MaxDepth
- 搜索树支持节点复用，每步落子后可继承已有子树
- 采用原地状态修改 + 回退的方式，避免频繁克隆棋盘带来的性能开销
2. 局面评估函数
对当前棋盘的所有行、列、正对角线、反对角线进行切片提取，边界以特殊值填充后，与预设一维棋型模板逐一匹配并累加分值。
- 模板支持通配符（ANY = -10）匹配
- 分值由 ValueTemplate 配置，可区分活四、冲四、活三等不同棋型权重
3. 候选落子剪枝
为降低搜索分支数，每步对所有空位进行价值排序后仅保留前 SearchSize 个候选：
- 主价值：二维棋盘模板匹配打分，识别局部攻防要点
- 辅助价值：到上一步落子位置的曼哈顿距离（负值，倾向于贴近已有棋子）
- 两者通过 ChooseRate 加权融合，最终按分值降序截取候选
配置参数说明
在 Program.cs 中可调整 AI 核心参数：
- depth：搜索深度，值越大 AI 越强、耗时越长，默认 5
- SearchSize：每步保留的候选落子数，默认 13
- ChooseRate：模板分值权重（0~1），越接近 1 越侧重棋型，越接近 0 越侧重落子聚集性，默认 0.9
- Parameter.json：可自定义棋型模板与对应分值，支持热加载
模块说明
Models 层
- GobangAction：封装落子坐标 (I,J)，实现等值比较与哈希，支持与元组隐式转换
- GobangState：棋局状态快照，包含棋盘、当前执子方、历史步数，提供状态前进/回退静态方法
- ABparameters：管理所有评估模板，支持 JSON 序列化持久化，提供玩家颜色映射初始化
AI 层
- AlphaBetaSearchTree<State, Action>：通用博弈搜索树，通过委托接入状态转移、动作生成、评估函数，不与具体游戏耦合
- AlphaBetaAlgorithm：五子棋业务实现，注入评估逻辑与候选动作生成逻辑，对外暴露 Calculate() 与 InputStep() 接口
Core 层
- Gobang：纯棋局逻辑，包含落子合法性校验、四方向五连判定、控制台棋盘绘制
- HumanMachineGame：人机对战流程编排，协调人类输入与 AI 计算，自动判定胜负并输出结果
Infrastructure 层
- Tree.cs：通用泛型树节点数据结构，为搜索树提供基础数据支撑
- JsonFunction.cs：JSON 序列化辅助工具与自定义类型转换器，支持二维数组序列化
- MathPlus.cs：数学运算扩展方法，为算法层提供通用计算能力
许可证
MIT License
注:由AI生成
