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
  <a href="https://github.com/NoxiousKoala1/AGY-markitdown/releases"><img src="https://img.shields.io/github/v/release/NoxiousKoala1/AGY-markitdown?include_prereleases&label=Release" alt="Release" /></a>
</p>

---

## 🤖 Install with AI (Recommended)

Simply paste this repository URL into **Antigravity** (or any AI coding agent) and say:

> `Install this Antigravity plugin for me: https://github.com/NoxiousKoala1/AGY-markitdown`

<details>
<summary><strong>Instructions for AI Agents (click to expand)</strong></summary>

When a user asks you to install `https://github.com/NoxiousKoala1/AGY-markitdown`, follow these exact steps:

1. **Verify Python 3.10+** is installed (`python --version` or `python3 --version`). If missing, ask the user to install Python 3.10+ first.
2. **Install Python dependencies**:
   ```bash
   pip install --upgrade "markitdown[all]" markitdown-mcp
   ```
3. **Install the plugin** into the user's global Antigravity plugins directory:
   - **Windows**: `git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"` (or download and extract `main.zip` if `git` is unavailable)
   - **macOS / Linux**: `git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown`
4. **Verify `markitdown-mcp` is callable**: run `markitdown-mcp --help`.
   - If `markitdown-mcp` is not on `PATH`, locate its full path in Python's `scripts` directory (`python -c "import sysconfig; print(sysconfig.get_path('scripts'))"`) and update `"command"` in `~/.gemini/config/plugins/markitdown/mcp_config.json` to that absolute executable path.
5. **Confirm registration**: Antigravity loads the plugin automatically without restarting. Report the plugin link `[MarkItDown](customization://markitdown)` to the user.

</details>

---

## ⚡ One-Line Script Install

No `git` required—automatically installs Python dependencies and configures the plugin:

**Windows (PowerShell):**
```powershell
irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
```

**macOS / Linux:**
```bash
curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
```

---

## 📦 Windows Installer (`.exe`)

Prefer a double-click installer on Windows?

1. Download **`AGY-markitdown-installer.exe`** (~90 KB) from the [Releases page](https://github.com/NoxiousKoala1/AGY-markitdown/releases).
2. Double-click to run—it automatically checks Python 3.10+, installs `markitdown[all]` and `markitdown-mcp`, downloads the plugin files, and configures `mcp_config.json`.
3. The installer source code is fully open-source in [`installer/Program.cs`](./installer/Program.cs) and automatically built by GitHub Actions.

---

## 🛠️ Manual Installation

1. Install dependencies (Python 3.10+):
   ```bash
   pip install "markitdown[all]" markitdown-mcp
   ```
2. Clone the repository into your global Antigravity plugins directory:
   ```bash
   # Windows (PowerShell)
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

   # macOS / Linux
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
   ```

---

## What's Included

1. **MCP Server (`markitdown-mcp`)**: Exposes the `convert_to_markdown(uri)` tool to Antigravity agents, supporting `file:`, `http:`, `https:`, and `data:` URIs.
2. **Skill (`markitdown`)**: Guides the agent to choose between the `markitdown-mcp` tool (for direct reading and summarization) and the `markitdown` CLI (for saving `.md` output or batch-converting folders).

## Supported Formats

- **Office & Documents**: PDF (`.pdf`), Word (`.docx`), Excel (`.xlsx`, `.xls`), PowerPoint (`.pptx`), EPUB (`.epub`), Outlook (`.msg`)
- **Web & Structured Data**: HTML, CSV, JSON, XML, RSS, YouTube URLs
- **Media & Archives**: Images (EXIF metadata / OCR), Audio (EXIF / speech transcription), ZIP archives

## CLI Quick Reference

```bash
markitdown "document.pdf" -o "document.md"
```

## License & Attribution

- Licensed under the [MIT License](./LICENSE).
- Built on top of Microsoft's open-source [microsoft/markitdown](https://github.com/microsoft/markitdown) (MIT License). This is an independent community plugin and is not affiliated with or endorsed by Microsoft.
