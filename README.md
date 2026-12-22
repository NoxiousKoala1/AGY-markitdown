<p align="center">
  <img src="assets/logo.svg" alt="MarkItDown Logo" width="128" height="128" />
</p>

<h1 align="center">MarkItDown Antigravity 插件</h1>

<p align="center">
  <strong>让 Antigravity 原生读懂 PDF、Word、Excel、PowerPoint、网页、压缩包与音视频文档。</strong><br />
  基于微软开源 <a href="https://github.com/microsoft/markitdown">MarkItDown</a> 封装的 Antigravity 插件，集成了 <code>markitdown-mcp</code> 服务与专属 <code>Skill</code>。
</p>

<p align="center">
  <a href="./README.md">简体中文</a> · <a href="./README_en.md">English</a>
</p>

<p align="center">
  <a href="./LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue.svg" alt="License: MIT" /></a>
  <a href="https://github.com/microsoft/markitdown"><img src="https://img.shields.io/badge/Powered%20by-Microsoft%20MarkItDown-0EA5E9" alt="Powered by Microsoft MarkItDown" /></a>
  <a href="https://github.com/NoxiousKoala1/AGY-markitdown/releases"><img src="https://img.shields.io/github/v/release/NoxiousKoala1/AGY-markitdown?include_prereleases&label=Release" alt="Release" /></a>
</p>

---

## ✨ 这是什么？为什么需要它？

在日常使用 **Google Antigravity** 进行开发、调研或整理资料时，你经常需要让 AI 读取本地的 **PDF、Word（`.docx`）、Excel（`.xlsx`）、PowerPoint（`.pptx`）** 或在线网页。如果直接复制粘贴：
- 表格、多级标题和列表结构容易丢失或错位；
- 大量无关格式标签会浪费上下文 Token；
- 面对整个文件夹的文档，手动逐个转换非常繁琐。

**MarkItDown Antigravity 插件**将微软开源的文档转换引擎 [microsoft/markitdown](https://github.com/microsoft/markitdown) 无缝接入 Antigravity，提供两个核心组件：

1. **MCP 工具服务（`markitdown-mcp`）**：向 Antigravity Agent 注册 `convert_to_markdown(uri)` 工具，支持直接读取本地文件（`file://`）、网页（`http://` / `https://`）与内联数据（`data:`），并实时返回结构清晰的 Markdown。
2. **智能工作流技能（`markitdown` Skill）**：教会 Agent 根据任务场景自动选择最优方式：
   - **单文件快速阅读 / 总结** → 直接调用 `markitdown-mcp`；
   - **批量转换目录 / 导出 `.md` 文件 / 超大文档防上下文溢出** → 自动调用 `markitdown` 命令行保存为本地文件后再分段阅读。

```text
用户提问（文件路径 / 文件夹 / 网页链接）
            │
            ▼
   Antigravity Agent
     (加载 markitdown Skill)
       ┌────┴────┐
       ▼         ▼
  直接阅读/总结  批量转换/大文档落盘
       │         │
       ▼         ▼
 markitdown-mcp  markitdown CLI
       └────┬────┘
            ▼
   干净、保留标题与表格的 Markdown
```

---

## 💬 装完后怎么用？（对话示例）

安装完成后**无需配置或重启**，直接在 Antigravity 对话框里用自然语言提出需求即可：

- **读办公文档**
  > “帮我读取 `D:\docs\产品需求文档.docx`，整理出核心功能清单和待确认的风险点。”
- **分析表格数据**
  > “读取 `Q3销售统计.xlsx`，汇总各区域销售额并找出异常波动的月份。”
- **批量转 Markdown**
  > “把 `C:\Users\Me\Desktop\课件` 目录下所有的 `.pptx` 和 `.pdf` 批量转换成同名 `.md` 文件。”
- **提取网页 / 视频字幕**
  > “把这个网页链接的正文提取成干净的 Markdown 笔记：`https://example.com/article`”
- **解析压缩包**
  > “读取 `归档资料.zip` 里的文档内容，帮我做一份结构化摘要。”

---

## 📂 支持的文件格式

| 类别 | 支持格式 / 来源 | 说明 |
| :--- | :--- | :--- |
| **办公文档** | `.pdf`、`.docx`、`.pptx`、`.xlsx`、`.xls`、`.msg` | 保留标题层级、列表与表格结构 |
| **电子书与网页** | `.epub`、`.html` / `.htm`、`http://` / `https://` URL | 自动剥离网页冗余标签，提取正文 |
| **结构化数据** | `.csv`、`.json`、`.xml`、RSS | 转为易读的 Markdown 表格或层级文本 |
| **媒体与归档** | 图片（EXIF / OCR）、音频（EXIF / 语音转文字）、`.zip`、YouTube 链接 | 压缩包会自动递归解析内部支持的文件 |

---

## 🚀 安装方式（任选其一）

> **前置要求**：本机已安装 **Python 3.10+**。

### 方式 1：🤖 让 AI 自动安装（推荐）

直接把本仓库链接发给 **Antigravity**（或任意 AI 编程助手），对它说：

> `帮我安装这个 Antigravity 插件：https://github.com/NoxiousKoala1/AGY-markitdown`

<details>
<summary><strong>给 AI Agent 的执行指令（点击展开）</strong></summary>

当用户请求安装 `https://github.com/NoxiousKoala1/AGY-markitdown` 时，请严格按以下步骤执行：

1. **检查 Python 3.10+**：运行 `python --version` 或 `python3 --version`。如未安装，请先提示用户安装 Python 3.10+。
2. **安装 Python 依赖**：
   ```bash
   pip install --upgrade "markitdown[all]" markitdown-mcp
   ```
3. **安装插件文件**到 Antigravity 全局插件目录：
   - **Windows**：`git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"`（若无 `git`，可直接下载并解压 `main.zip`）
   - **macOS / Linux**：`git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown`
4. **验证 `markitdown-mcp` 可用**：运行 `markitdown-mcp --help`。
   - 如果 `markitdown-mcp` 不在 `PATH` 中，请通过 `python -c "import sysconfig; print(sysconfig.get_path('scripts'))"` 找到可执行文件的绝对路径，并更新 `~/.gemini/config/plugins/markitdown/mcp_config.json` 中的 `"command"` 字段。
5. **完成反馈**：Antigravity 会自动热加载插件（无需重启），向用户返回插件管理链接 `[MarkItDown](customization://markitdown)`。

</details>

### 方式 2：📦 Windows 安装程序（`.exe`）

适合不熟悉命令行或未安装 Git 的 Windows 用户：

1. 前往 [Releases 页面](https://github.com/NoxiousKoala1/AGY-markitdown/releases) 下载 **`AGY-markitdown-installer.exe`**（约 90 KB 轻量引导程序）。
2. 双击运行，程序会自动检测 Python 3.10+、通过 `pip` 安装依赖、下载最新插件文件到 `%USERPROFILE%\.gemini\config\plugins\markitdown`，并在必要时自动修正 `mcp_config.json` 路径。
3. 安装器源码完全公开在 [`installer/Program.cs`](./installer/Program.cs)，并由 GitHub Actions 自动编译发布。

### 方式 3：⚡ 一键脚本安装（跨平台，无需 Git）

- **Windows（PowerShell）**：
  ```powershell
  irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
  ```
- **macOS / Linux**：
  ```bash
  curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
  ```

### 方式 4：🛠️ 手动安装

1. 安装 Python 依赖：
   ```bash
   pip install "markitdown[all]" markitdown-mcp
   ```
2. 克隆本仓库到 Antigravity 全局插件目录：
   ```bash
   # Windows (PowerShell)
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

   # macOS / Linux
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
   ```

---

## 🔧 常用命令行参考

除了在 Antigravity 对话中自动调用，你也可以直接在终端使用 `markitdown` CLI：

```bash
# 单文件转换并输出为 Markdown
markitdown "document.pdf" -o "document.md"

# 直接输出到标准输出
markitdown "slides.pptx"
```

---

## 📁 仓库结构

```text
AGY-markitdown/
├── plugin.json                 # Antigravity 插件清单与元数据
├── mcp_config.json             # markitdown-mcp 服务配置（STDIO）
├── assets/
│   ├── logo.svg                # 插件与文档矢量图标
│   └── logo.ico                # Windows 安装程序图标
├── skills/
│   └── markitdown/
│       └── SKILL.md            # 指导 Agent 使用 MCP 与 CLI 的技能说明
├── scripts/
│   ├── install.ps1             # Windows PowerShell 一键安装脚本
│   └── install.sh              # macOS / Linux 一键安装脚本
├── installer/
│   └── Program.cs              # 轻量 Windows .exe 引导安装器源码
└── .github/workflows/
    ├── release.yml             # 打标签或自动同步时编译并发布 .exe 到 GitHub Releases
    └── sync-upstream.yml       # 每日自动跟随 microsoft/markitdown 新版本校验并发布
```

---

## 🔄 检查与更新

本插件**不在启动时联网自检**（避免拖慢对话启动或因网络/限流报错），而是采用**按需手动检查与升级**。你可以任选以下方式：

### 方式 1：让 AI 帮你检查与更新

直接在 Antigravity 对话框里说：

> `帮我检查一下 MarkItDown 插件有没有更新`

Agent 会自动加载 `markitdown` Skill，对比本地插件/依赖版本与最新 GitHub Release / PyPI；若发现新版本，会在征得你确认后执行升级。

### 方式 2：手动查看与一键升级

1. **查看本地版本**与**最新 Release**：
   - 最新版本：[Releases 页面](https://github.com/NoxiousKoala1/AGY-markitdown/releases)（本仓库每日自动跟随 `microsoft/markitdown` 发版）
   - 查看本地依赖版本：
     ```bash
     python -c "import markitdown; from importlib.metadata import version; print('markitdown:', markitdown.__version__, '| markitdown-mcp:', version('markitdown-mcp'))"
     ```
2. **执行升级**（重新运行安装脚本即可幂等覆盖更新，若你是通过 `git clone` 安装也可先 `git pull` 再执行 `pip install --upgrade`）：
   - **Windows（PowerShell）**：
     ```powershell
     irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
     ```
     （或下载最新版 `AGY-markitdown-installer.exe` 重新运行）
   - **macOS / Linux**：
     ```bash
     curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
     ```
   - **仅升级 Python 依赖**：
     ```bash
     pip install --upgrade "markitdown[all]" markitdown-mcp
     ```

> **Windows 提示**：如果升级时提示 `markitdown-mcp.exe` 被占用，请先在 **Customizations → Plugins** 中临时禁用 MarkItDown 插件（或关闭 Antigravity 后在终端执行升级），完成后重新启用即可。

---

## ❓ 常见问题

- **首次安装时间较长？**
  `markitdown[all]` 会安装 `onnxruntime`、`pandas`、`pdfplumber`、`speechrecognition` 等文档与多媒体解析库，受网络环境影响通常需要 1–3 分钟，耐心等待即可。
- **提示找不到 `markitdown-mcp`？**
  说明 Python 的 `Scripts`（Windows）或 `bin`（macOS/Linux）目录未加入系统 `PATH`。使用本仓库的一键脚本、`.exe` 安装器或 AI 安装方式时，程序会自动将其替换为绝对路径写入 `mcp_config.json`。
- **如何启用、停用或卸载？**
  打开 Antigravity 的 **Customizations（自定义设置）→ Plugins**，找到 **MarkItDown** 即可随时一键开关或卸载；或直接删除插件目录 `~/.gemini/config/plugins/markitdown`。
- **如何跟进官方 `microsoft/markitdown` 更新？**
  本仓库已配置 GitHub Actions 定时任务（`sync-upstream.yml`，每天 UTC 07:17 / 北京时间 15:17 检查一次）：检测到官方新稳定版且 PyPI 就绪后，会自动完成安装与 CLI/MCP 冒烟测试，并将版本号同步至 `plugin.json`、打标签并发布带 `.exe` 安装包的新 Release。已安装用户按上方 [检查与更新](#-检查与更新) 章节操作即可升级。

---

## 📄 开源协议与致谢

- 本项目采用 [MIT License](./LICENSE) 开源。
- 底层文档解析与 MCP 能力基于微软开源项目 [microsoft/markitdown](https://github.com/microsoft/markitdown)（MIT License）封装；本项目为社区自制扩展，与微软无官方隶属关系。
