<p align="center">
  <img src="assets/logo.svg" alt="MarkItDown Logo" width="128" height="128" />
</p>

<h1 align="center">MarkItDown Antigravity 插件</h1>

<p align="center">
  在 Antigravity 中将 PDF、Word、Excel、PowerPoint、HTML、压缩包、图片、音频及网页一键转换为 LLM 友好的 Markdown。
</p>

<p align="center">
  <a href="./README.md">English</a> · <a href="./README_zh-CN.md">简体中文</a>
</p>

<p align="center">
  <a href="./LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue.svg" alt="License: MIT" /></a>
  <a href="https://github.com/microsoft/markitdown"><img src="https://img.shields.io/badge/Powered%20by-Microsoft%20MarkItDown-0EA5E9" alt="Powered by Microsoft MarkItDown" /></a>
  <a href="https://github.com/NoxiousKoala1/AGY-markitdown/releases"><img src="https://img.shields.io/github/v/release/NoxiousKoala1/AGY-markitdown?include_prereleases&label=Release" alt="Release" /></a>
</p>

---

## 🤖 让 AI 自动安装（推荐）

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

---

## ⚡ 一键脚本安装

无需安装 `git`，自动完成 Python 依赖安装与插件配置：

**Windows（PowerShell）：**
```powershell
irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
```

**macOS / Linux：**
```bash
curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
```

---

## 📦 Windows 安装程序（`.exe`）

更习惯双击安装？

1. 前往 [Releases 页面](https://github.com/NoxiousKoala1/AGY-markitdown/releases) 下载 **`AGY-markitdown-installer.exe`**（仅约 90 KB）。
2. 双击运行，程序会自动检测 Python 3.10+、安装 `markitdown[all]` 与 `markitdown-mcp`、拉取最新插件文件并配置 `mcp_config.json`。
3. 安装器源码完全公开在 [`installer/Program.cs`](./installer/Program.cs)，并由 GitHub Actions 自动构建发布。

---

## 🛠️ 手动安装

1. 安装依赖（需 Python 3.10+）：
   ```bash
   pip install "markitdown[all]" markitdown-mcp
   ```
2. 克隆仓库到 Antigravity 全局插件目录：
   ```bash
   # Windows (PowerShell)
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

   # macOS / Linux
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
   ```

---

## 功能组成

1. **MCP 服务（`markitdown-mcp`）**：向 Antigravity Agent 暴露 `convert_to_markdown(uri)` 工具，支持 `file:`、`http:`、`https:` 与 `data:` URI。
2. **Skill（`markitdown`）**：指导 Agent 在读取、提取或批量转换文档时，智能选择 `markitdown-mcp` 或 `markitdown` CLI。

## 支持格式

- **办公与文档**：PDF (`.pdf`)、Word (`.docx`)、Excel (`.xlsx` / `.xls`)、PowerPoint (`.pptx`)、EPUB (`.epub`)、Outlook (`.msg`)
- **网页与结构化数据**：HTML、CSV、JSON、XML、RSS、YouTube 链接
- **媒体与归档**：图片（EXIF / OCR）、音频（语音转文字）、ZIP 压缩包

## 常用命令行示例

```bash
markitdown "document.pdf" -o "document.md"
```

## 开源协议与致谢

- 本项目采用 [MIT License](./LICENSE) 开源。
- 底层能力基于微软开源项目 [microsoft/markitdown](https://github.com/microsoft/markitdown)（MIT License）封装；本项目为社区自制插件，非微软官方项目。
