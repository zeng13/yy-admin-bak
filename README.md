# YY-Admin WPF 后端通用框架

## 介绍

YY-Admin 是一个基于 WPF 的现代后端管理系统通用框架，专为快速构建企业级管理后台而设计。  
该框架融合了前沿的 WPF 开发技术和最佳实践，提供了丰富的 UI 组件、  
强大的导航系统和完善的权限管理机制，帮助开发者高效构建功能强大、  
界面美观的管理系统。

框架采用模块化架构设计，内置用户管理、角色权限、系统监控等核心模块，  
支持快速扩展业务功能。通过精心设计的界面布局和交互体验，  
YY-Admin 使开发者能够专注于业务逻辑实现，大幅提升开发效率。

**核心价值**：

🚀 **快速开发**：提供通用管理功能模板，减少重复编码  
🎨 **现代化界面**：基于 HandyControl 的优雅 UI 设计  
🔒 **完善权限体系**：细粒度的角色和权限控制  
📱 **响应式布局**：适配不同屏幕尺寸  
⚙️ **模块化架构**：支持功能模块灵活扩展

## 软件架构

### 技术栈

| 组件         | 名称             | 版本       | 用途                     |
|--------------|------------------|------------|--------------------------|
| UI框架       | HandyControl     | 3.5.1      | 提供现代化UI组件和样式   |
| MVVM框架     | Prism.Core       | 9.0.537    | 应用架构和模块化管理     |
| IoC容器      | Prism.DryIoc     | 9.0.537    | 依赖注入和控制反转       |
| ORM          | SqlSugar         | -          | 数据库访问和对象映射     |
| 导航         | Prism.Regions    | 9.0.537    | 实现区域导航系统         |
| 验证         | FluentValidation | -          | 数据验证解决方案         |

### 架构设计
```text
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

## 🍎效果截图
<table>
    <tr>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/1.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/2.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/3.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/4.png"/></td>
    </tr>
    <tr>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/5.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/6.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/7.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/8.png"/></td>
    </tr>
    <tr>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/9.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/10.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/11.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/12.png"/></td>
    </tr>
    <tr>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/13.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/14.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/15.png"/></td>
        <td><img src="https://gitee.com/zuohuaijun/Admin.NET/raw/next/doc/img/16.png"/></td>
    </tr>
</table>

## 界面展示

### 登录界面
![登录页](https://gitee.com/peng_xi_wei/yy-admin/raw/master/doc/1753498486755.png)

### 主界面
![首页](https://gitee.com/peng_xi_wei/yy-admin/raw/master/doc/1753498486755.png)

## 参与贡献
欢迎贡献代码，共同打造更好的 WPF 管理框架！