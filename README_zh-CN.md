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
</p>

## 功能组成

1. **MCP 服务（`markitdown-mcp`）**：向 Antigravity Agent 暴露 `convert_to_markdown(uri)` 工具，支持 `file:`、`http:`、`https:` 与 `data:` URI。
2. **Skill（`markitdown`）**：指导 Agent 在读取、提取或批量转换文档时，智能选择 `markitdown-mcp` 或 `markitdown` CLI。

## 支持格式

- **办公与文档**：PDF (`.pdf`)、Word (`.docx`)、Excel (`.xlsx` / `.xls`)、PowerPoint (`.pptx`)、EPUB (`.epub`)、Outlook (`.msg`)
- **网页与结构化数据**：HTML、CSV、JSON、XML、RSS、YouTube 链接
- **媒体与归档**：图片（EXIF / OCR）、音频（语音转文字）、ZIP 压缩包

## 安装方法

### 1. 安装 Python 依赖

确保已安装 Python 3.10+，并执行：

```bash
pip install "markitdown[all]" markitdown-mcp
```

安装完成后，确认 `markitdown-mcp` 已在系统 `PATH` 中可用：

```bash
markitdown-mcp --help
```

### 2. 安装 Antigravity 插件

将本仓库克隆到 Antigravity 全局插件目录：

```bash
# Windows (PowerShell)
git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

# macOS / Linux
git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
```

插件会自动加载，无需重启。

## 常用命令行示例

```bash
# 单文件转换
markitdown "document.pdf" -o "document.md"
```

## 开源协议与致谢

- 本项目采用 [MIT License](./LICENSE) 开源。
- 底层能力基于微软开源项目 [microsoft/markitdown](https://github.com/microsoft/markitdown)（MIT License）封装；本项目为社区自制插件，非微软官方项目。
