# ExcelHelper - Excel模板导出工具 软件需求文档

## 1. 项目概述

**项目名称**：ExcelHelper - Excel模板导出工具

**技术栈**：WPF (.NET 8.0) + Prism + EPPlus

**目标**：从Excel文件读取数据，根据用户定义的模板批量生成文本内容，并导出为txt文件。

---

## 2. 架构设计

### 2.1 Prism模块化架构

```
MainWindow (Shell)
    └── ContentRegion
        ├── ExcelTemplateView (本次功能)
        └── FutureView1 (预留)
        └── FutureView2 (预留)
```

### 2.2 目录结构

```
excelHelper/
├── Views/
│   ├── MainWindow.xaml          # Shell主窗口
│   └── ExcelTemplateView.xaml   # Excel模板导出视图
├── ViewModels/
│   ├── MainWindowViewModel.cs   # Shell主ViewModel
│   └── ExcelTemplateViewModel.cs # Excel模板导出ViewModel
└── Models/
    └── ExcelColumnInfo.cs       # 列信息模型
```

### 2.3 导航方式

- MainWindow作为Shell，包含ContentRegion
- ExcelTemplateView注册到ContentRegion
- 后续功能可新增View并注册到同一Region

---

## 3. 功能需求

### 3.1 Excel文件导入
- 用户通过文件选择对话框选择Excel文件（.xlsx/.xls）
- 系统读取Excel文件，自动识别第一行作为列名
- 在界面上展示所有可用列名（供用户后续选择）

### 3.2 模板编辑
- 用户可输入模板语句，支持列名占位符语法：`[列名]`
- 示例模板：`<add key="[软件名称]" value="ns=2;s=[模拟IGS名称]"/>`
- 界面提供列名列表，用户可点击快速插入占位符

### 3.3 数据预览
- 显示Excel数据预览（前几行）
- 显示模板替换后的示例输出（实时预览）

### 3.4 批量生成
- 遍历Excel每一行数据，将模板中的`[列名]`替换为对应行的实际值
- 生成所有行的文本内容

### 3.5 导出功能
- 用户可选择导出文件路径和文件名
- 将生成的所有文本内容写入txt文件
- 每行生成的内容独占一行

---

## 4. 界面需求

| 区域 | 功能说明 |
|------|----------|
| 文件选择区 | 选择Excel文件按钮 + 文件路径显示 |
| 列名展示区 | 显示Excel中所有列名（可点击插入模板） |
| 数据预览区 | 显示Excel数据表格预览 |
| 模板输入区 | 多行文本框，用户输入模板语句 |
| 输出预览区 | 显示模板替换后的示例结果 |
| 操作区 | 生成按钮 + 导出按钮 |

---

## 5. 交互流程

```
选择Excel文件 → 显示列名和数据预览 → 输入模板语句 → 预览输出结果 → 点击导出 → 选择保存路径 → 生成txt文件
```

---

## 6. 示例场景

**输入Excel**：

| 名称 | 软件名称 | IGS名称 | 模拟IGS名称 |
|------|----------|---------|-------------|
| 设备A | SoftA | IGS_001 | SimIGS_001 |
| 设备B | SoftB | IGS_002 | SimIGS_002 |

**模板**：`<add key="[软件名称]" value="ns=2;s=[模拟IGS名称]"/>`

**输出txt**：
```
<add key="SoftA" value="ns=2;s=SimIGS_001"/>
<add key="SoftB" value="ns=2;s=SimIGS_002"/>
```

---

## 7. 非功能需求
- 支持.xlsx和.xls格式
- 大文件处理时需显示进度或异步处理
- 模板语法错误时给出提示

---

## 8. 代码规范
- MVVM模式，使用Prism的BindableBase
- 使用DialogService进行文件对话框交互
- 使用RegionManager进行视图导航
