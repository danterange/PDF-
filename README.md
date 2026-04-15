# PDF Analyzer / PDF 分析工具

A desktop PDF analysis and comparison tool built with .NET 8 + WPF.

一款基于 .NET 8 + WPF 的桌面级 PDF 分析对比工具。面向 PDF 开发者、排版工程师、质量检查人员，用于深入检查 PDF 内部结构 —— 内容流、页面资源、对象树、交叉引用表。

---

## Features / 功能

### Content Stream Inspector / 内容流检查器
- Parse and display all PDF content stream operators with category classification (69 standard operators)
- 解析并展示所有 PDF 内容流操作符，按类别分类（覆盖 69 种标准操作符）
- Color-coded categories: TextState, TextShowing, GraphicsState, PathConstruction, Color, XObject, MarkedContent, etc.
- 彩色标签区分类别：文本状态、文本显示、图形状态、路径构建、颜色、XObject、标记内容等
- Filter operators by category / 按类别筛选操作符
- Editable raw content stream text / 可直接编辑原始内容流文本

### Content Search & Locate / 内容搜索与定位
- Full-text search across all pages (case-sensitive, whole word, regex)
- 全文搜索，支持区分大小写、全词匹配、正则表达式
- Click a search result to **auto-navigate** to the corresponding content stream operator
- 点击搜索结果 **自动跳转** 到对应的内容流操作符
- Auto page switching and DataGrid scroll-to-row
- 自动切换页面并滚动到目标行

### Content Stream Editing & Preview / 内容流编辑与预览
- Edit the raw content stream text directly
- 直接编辑原始内容流文本
- **Apply & Preview**: generates a temporary PDF via incremental update and opens it with the system PDF viewer
- **应用并预览**：通过 PDF 增量更新生成临时 PDF，用系统默认阅读器打开查看修改效果
- Original fonts, images, and resources are preserved — only the content stream is replaced
- 保留原始字体、图片和资源，仅替换内容流
- Reset button to restore original content / 重置按钮恢复原始内容

### Two-PDF Comparison / 双 PDF 对比
- Open two PDFs side by side / 左右并排打开两份 PDF
- Compare content streams at the operator level (powered by DiffPlex)
- 在操作符级别比较内容流（基于 DiffPlex）
- Side-by-side diff view with color-coded lines (green=added, red=removed, yellow=modified)
- 并排差异视图，颜色编码（绿=新增，红=删除，黄=修改）
- Diff navigation (previous/next difference)
- 差异导航（上一个/下一个差异）

### Page Resource Inspector / 页面资源检查器
- Fonts: name, base font, subtype, encoding, ToUnicode flag
- 字体：名称、基字体、子类型、编码、ToUnicode 标志
- Images: dimensions, color space, bits per component, filter
- 图片：尺寸、色彩空间、位深、滤波器
- Form XObjects, ExtGState, ColorSpaces, Patterns, Shadings
- Form XObject、ExtGState、色彩空间、图案、阴影

### PDF Structure Browser / PDF 结构浏览器
- **Object Tree / 对象树**: hierarchical view of the PDF catalog dictionary / PDF 目录字典的层级视图
- **Page Tree / 页面树**: per-page dictionary inspection / 逐页字典检查
- **Cross-Reference Table / 交叉引用表**: object number, generation, byte offset / 对象号、世代号、字节偏移
- Lazy-loaded tree nodes for large documents / 大文档懒加载节点

### OCG Layer Viewer / OCG 图层查看器
- List Optional Content Groups (layers) / 列出可选内容组（图层）
- Display visibility state and element count / 显示可见性状态和元素数量

### Internationalization / 国际化
- English / Chinese bilingual UI / 中英文双语界面
- Switch language at runtime via toolbar dropdown / 工具栏下拉切换语言

---

## Tech Stack / 技术栈

| Component / 组件 | Technology / 技术 | Version / 版本 |
|-----------|-----------|---------|
| Framework / 框架 | .NET | 8.0 |
| UI / 界面 | WPF | - |
| PDF Parsing / PDF 解析 | UglyToad.PdfPig | 1.7.0-custom-5 |
| PDF Rendering / PDF 渲染 | PdfiumViewer | 2.13.0 |
| MVVM | CommunityToolkit.Mvvm | 8.4.2 |
| Diff Engine / 差异引擎 | DiffPlex | 1.9.0 |
| DI Container / 依赖注入 | Microsoft.Extensions.DependencyInjection | 10.0.6 |
| Tests / 测试 | xUnit | 2.5.3 |

---

## Project Structure / 项目结构

```
PdfAnalyzer/
├── PdfAnalyzer.sln
├── publish.bat                        # One-click build / 一键发布脚本
├── src/
│   ├── PdfAnalyzer.Core/              # Core library / 核心库 (无 UI 依赖)
│   │   ├── Models/                    # Domain models / 领域模型 (13 classes)
│   │   ├── Services/                  # Services / 服务层 (7 services)
│   │   └── Helpers/                   # Operator definitions / 操作符定义 (69 个, 中英双语)
│   │
│   └── PdfAnalyzer.App/              # WPF application / WPF 应用层
│       ├── ViewModels/                # MVVM ViewModels (7 classes)
│       ├── Views/                     # XAML views / 视图 (6 UserControls)
│       ├── Converters/                # Value converters / 值转换器
│       ├── Messages/                  # Cross-ViewModel messages / 跨 ViewModel 消息
│       └── Resources/                 # i18n resource files / 国际化资源 (en-US, zh-CN)
│
└── tests/
    └── PdfAnalyzer.Core.Tests/        # Unit tests / 单元测试
```

---

## Build & Run / 构建与运行

### Prerequisites / 前置条件
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later / 或更高版本

### Debug Run / 调试运行
```bash
dotnet run --project src/PdfAnalyzer.App/PdfAnalyzer.App.csproj
```

### Publish / 发布 (Self-Contained Single EXE / 自包含单文件)
Double-click `publish.bat`, or run / 双击 `publish.bat`，或执行：
```bash
dotnet publish src/PdfAnalyzer.App/PdfAnalyzer.App.csproj -c Release -o publish
```
Output / 产物: `publish/PdfAnalyzer.App.exe` (~77 MB, no .NET runtime required / 无需安装 .NET 运行时)

### Run Tests / 运行测试
```bash
dotnet test
```

---

## Usage / 使用说明

1. **Open PDF / 打开 PDF**: Click "Open PDF 1" to load a PDF file / 点击 "Open PDF 1" 加载 PDF 文件
2. **Browse pages / 浏览页面**: Select pages from the left panel / 左侧面板选择页面
3. **Inspect content stream / 检查内容流**: Bottom panel "Content Stream" tab shows all operators / 底部面板 "Content Stream" 选项卡展示所有操作符
4. **Search text / 搜索文本**: Enter text in the toolbar search box, press Enter. Click any result to jump to its operator in the content stream / 在工具栏搜索框输入文本，按回车。点击结果自动跳转到内容流中对应的操作符
5. **Edit & preview / 编辑与预览**: Modify the raw content stream text, click "Apply & Preview" to generate a temp PDF and view the result / 修改原始内容流文本，点击 "Apply & Preview" 生成临时 PDF 查看效果
6. **Compare two PDFs / 比较两个 PDF**: Click "Open PDF 2", select a page on each side, click "Compare" / 点击 "Open PDF 2"，在两侧各选一个页面，点击 "Compare"
7. **Inspect resources / 检查资源**: Right panel tabs show fonts, images, XObjects, layers, and PDF object structure / 右侧面板选项卡展示字体、图片、XObject、图层和 PDF 对象结构

---

## Architecture / 架构

```
┌─────────────────────────────────────────────────────────┐
│  PdfAnalyzer.App  (WPF / MVVM)                         │
│  ┌─────────────┐ ┌──────────────┐ ┌──────────────────┐ │
│  │ ViewModels   │ │ Views (XAML) │ │ Converters/Msgs  │ │
│  └──────┬──────┘ └──────────────┘ └──────────────────┘ │
│         │  WeakReferenceMessenger                       │
├─────────┼───────────────────────────────────────────────┤
│  PdfAnalyzer.Core  (no UI dependency / 无 UI 依赖)     │
│  ┌──────┴──────┐                                        │
│  │  Services   │                                        │
│  │ ┌──────────────────────┐  ┌───────────────────────┐ │
│  │ │ PdfParsingService    │  │ ContentStreamParser    │ │
│  │ │ (PdfPig wrapper)     │  │ (69 operators)         │ │
│  │ ├──────────────────────┤  ├───────────────────────┤ │
│  │ │ SearchService        │  │ ContentStreamComparer  │ │
│  │ │ (text→operator map)  │  │ (DiffPlex)             │ │
│  │ ├──────────────────────┤  ├───────────────────────┤ │
│  │ │ StructureService     │  │ PdfContentStreamWriter │ │
│  │ │ (object/page/xref)   │  │ (incremental update)   │ │
│  │ └──────────────────────┘  └───────────────────────┘ │
│  └─────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────┘
         │                              │
    UglyToad.PdfPig              DiffPlex
    (PDF read/parse)         (text diffing)
```

### Key Design Decisions / 核心设计决策

- **PdfPig + PDFium dual engine / 双引擎架构**: PdfPig for structural parsing (tokens, operators, xref), PDFium for page rendering. / PdfPig 负责结构解析（token、操作符、交叉引用），PDFium 负责页面渲染。
- **Zero UI dependency in Core / Core 层零 UI 依赖**: All PDF logic is in `PdfAnalyzer.Core`, independently testable. / 所有 PDF 逻辑在 Core 层，可独立测试。
- **Content stream as the central bridge / 内容流作为核心桥梁**: Search results, diff comparisons, and structure inspection all pivot on content stream operators. / 搜索结果、差异比较、结构检查都以内容流操作符为枢纽连接。
- **PDF incremental update for editing / 增量更新实现编辑**: The "Apply & Preview" feature copies the original PDF and appends a replacement content stream object, preserving all original resources. / "应用并预览" 复制原始 PDF，追加替换的内容流对象，保留所有原始资源。
- **Messenger-based decoupling / 消息解耦**: Panels communicate via `WeakReferenceMessenger`, no tight coupling between ViewModels. / 面板间通过 WeakReferenceMessenger 通信，ViewModel 之间无紧耦合。

---

## License / 许可证

MIT
