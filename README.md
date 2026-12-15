<p align="center">
  <img src="assets/logo.svg" alt="MarkItDown Logo" width="128" height="128" />
</p>

<h1 align="center">MarkItDown Antigravity Plugin</h1>

<p align="center">
  Convert PDFs, Word, Excel, PowerPoint, HTML, archives, images, audio, and web pages into clean, LLM-friendly Markdown directly inside Antigravity.
</p>

<p align="center">
  <a href="./README.md">English</a> · <a href="./README_zh-CN.md">简体中文</a>
</p>

<p align="center">
  <a href="./LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue.svg" alt="License: MIT" /></a>
  <a href="https://github.com/microsoft/markitdown"><img src="https://img.shields.io/badge/Powered%20by-Microsoft%20MarkItDown-0EA5E9" alt="Powered by Microsoft MarkItDown" /></a>
</p>

## What's Included

1. **MCP Server (`markitdown-mcp`)**: Exposes the `convert_to_markdown(uri)` tool to Antigravity agents, supporting `file:`, `http:`, `https:`, and `data:` URIs.
2. **Skill (`markitdown`)**: Guides the agent to choose between the `markitdown-mcp` tool (for direct reading and summarization) and the `markitdown` CLI (for saving `.md` output or batch-converting folders).

## Supported Formats

- **Office & Documents**: PDF (`.pdf`), Word (`.docx`), Excel (`.xlsx`, `.xls`), PowerPoint (`.pptx`), EPUB (`.epub`), Outlook (`.msg`)
- **Web & Structured Data**: HTML, CSV, JSON, XML, RSS, YouTube URLs
- **Media & Archives**: Images (EXIF metadata / OCR), Audio (EXIF / speech transcription), ZIP archives

## Installation

### 1. Install Python Dependencies

Requires Python 3.10+:

```bash
pip install "markitdown[all]" markitdown-mcp
```

Verify that `markitdown-mcp` is available on your `PATH`:

```bash
markitdown-mcp --help
```

### 2. Install the Antigravity Plugin

Clone this repository into your global Antigravity plugins directory:

```bash
# Windows (PowerShell)
git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

# macOS / Linux
git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
```

The plugin loads automatically—no restart required.

## CLI Quick Reference

```bash
# Convert a single document to Markdown
markitdown "document.pdf" -o "document.md"
```

## License & Attribution

- Licensed under the [MIT License](./LICENSE).
- Built on top of Microsoft's open-source [microsoft/markitdown](https://github.com/microsoft/markitdown) (MIT License). This is an independent community plugin and is not affiliated with or endorsed by Microsoft.
