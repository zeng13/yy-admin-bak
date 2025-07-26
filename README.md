YY-Admin WPF 后端通用框架
介绍
YY-Admin 是一个基于 WPF 的现代后端管理系统通用框架，专为快速构建企业级管理后台而设计。
该框架融合了前沿的 WPF 开发技术和最佳实践，提供了丰富的 UI 组件、
强大的导航系统和完善的权限管理机制，帮助开发者高效构建功能强大、
界面美观的管理系统。

框架采用模块化架构设计，内置用户管理、角色权限、系统监控等核心模块，
支持快速扩展业务功能。通过精心设计的界面布局和交互体验，
YY-Admin 使开发者能够专注于业务逻辑实现，大幅提升开发效率。

核心价值：

🚀 快速开发：提供通用管理功能模板，减少重复编码

🎨 现代化界面：基于 HandyControl 的优雅 UI 设计

🔒 完善权限体系：细粒度的角色和权限控制

📱 响应式布局：适配不同屏幕尺寸

⚙️ 模块化架构：支持功能模块灵活扩展

软件架构
技术栈
组件	名称	版本	用途
UI框架	HandyControl	3.5.1	提供现代化UI组件和样式
MVVM框架	Prism.Core	9.0.537	应用架构和模块化管理
IoC容器	Prism.DryIoc	9.0.537	依赖注入和控制反转
ORM	SqlSugar	-	数据库访问和对象映射
导航	Prism.Regions	9.0.537	实现区域导航系统
验证	FluentValidation	-	数据验证解决方案
架构设计
text
YY-Admin
├── YY.Admin.Core          # 核心公共组件
│   ├── Models             # 数据模型
│   ├── Enums              # 枚举类型
│   └── Extensions         # 扩展方法
├── YY.Admin.Services      # 业务服务层
│   ├── AuthService.cs     # 认证服务
│   ├── UserService.cs     # 用户服务
│   └── ...                # 其他业务服务
├── YY.Admin.Views         # 视图层
│   ├── LoginWindow.xaml   # 登录窗口
│   ├── MainWindow.xaml    # 主窗口
│   └── ...                # 功能视图
├── YY.Admin.ViewModels    # 视图模型层
│   ├── LoginViewModel.cs  # 登录逻辑
│   ├── MainViewModel.cs   # 主窗口逻辑
│   └── ...                # 其他视图模型
└── App.xaml.cs            # 应用入口和配置
功能模块
认证模块：用户登录、登出、权限验证

用户管理：用户CRUD、角色分配

角色权限：角色管理、权限配置

系统监控：性能监控、日志查看

数据报表：数据可视化展示

基础设置：系统参数配置

安装教程
环境要求
Visual Studio 2022+

.NET 8.0 SDK

SQL Server 2016+ (或其他支持数据库)

快速开始
克隆仓库

bash
git clone https://gitee.com/your-repo/YY-Admin.git
数据库配置

创建空数据库 YYAdminDB

修改 appsettings.json 中的连接字符串：

json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=YYAdminDB;Integrated Security=True;"
}
数据库初始化

bash
cd YY.Admin
dotnet run --migrate
运行应用

bash
dotnet run
或通过 Visual Studio 启动项目

登录系统

用户名: admin

密码: 123456

使用说明
功能演示

1. 主界面布局
text
+------------------------------------------+
|  顶部导航栏 [标题+用户信息]               |
+------------------+-----------------------+
| 左侧菜单         |                        |
|  - 仪表盘        |                        |
|  - 系统管理      | 内容区域               |
|    · 用户管理    | (动态加载功能视图)     |
|    · 角色管理    |                        |
|  - 业务管理      |                        |
|  - ...           |                        |
+------------------+-----------------------+
参与贡献
欢迎贡献代码，共同打造更好的 WPF 管理框架！

