<p align="center">
  <img src="assets/logo.svg" alt="MarkItDown Logo" width="128" height="128" />
</p>

<h1 align="center">MarkItDown Antigravity Plugin</h1>

<p align="center">
  <strong>Give Antigravity native support for reading and converting PDF, Word, Excel, PowerPoint, HTML, archives, images, audio, and web pages into clean Markdown.</strong><br />
  An Antigravity plugin wrapping Microsoft's open-source <a href="https://github.com/microsoft/markitdown">MarkItDown</a> with both an MCP server (<code>markitdown-mcp</code>) and a dedicated agent <code>Skill</code>.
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

## ✨ What Is This?

When working in **Google Antigravity**, feeding local **PDFs, Word (`.docx`), Excel (`.xlsx`), PowerPoint (`.pptx`)** files or web articles to an AI agent by copy-pasting often breaks tables, strips heading hierarchy, wastes context tokens, and becomes tedious across multiple files.

**MarkItDown Antigravity Plugin** integrates [microsoft/markitdown](https://github.com/microsoft/markitdown) directly into Antigravity as a single toggleable bundle containing two components:

1. **MCP Server (`markitdown-mcp`)**: Exposes the `convert_to_markdown(uri)` tool supporting `file:`, `http:`, `https:`, and `data:` URIs, returning clean, structure-preserving Markdown.
2. **Agent Skill (`markitdown`)**: Guides Antigravity agents to pick the best workflow automatically:
   - **Quick reading & summarization** → calls `markitdown-mcp` directly;
   - **Batch folder conversion / saving `.md` files / huge documents** → runs the `markitdown` CLI to write `.md` files on disk so context stays lean.

```text
User Prompt (local file / folder / URL)
                  │
                  ▼
          Antigravity Agent
        (with markitdown Skill)
             ┌────┴────┐
             ▼         ▼
     Read/Summarize  Batch/Save to disk
             │         │
             ▼         ▼
      markitdown-mcp  markitdown CLI
             └────┬────┘
                  ▼
   Clean Markdown (headings, lists, tables preserved)
```

---

## 💬 Usage Examples

Once installed, the plugin loads automatically (no restart needed). Just ask Antigravity naturally:

- **Summarize Office docs**:
  > *"Read `D:\docs\product-spec.docx` and list the key changes and open questions."*
- **Analyze spreadsheets**:
  > *"Inspect `Q3-sales.xlsx`, summarize totals by region, and flag any anomalies."*
- **Batch-convert a folder**:
  > *"Convert all `.pptx` and `.pdf` files in `~/Desktop/lectures` into `.md` files in the same folder."*
- **Extract web articles**:
  > *"Convert `https://example.com/article` into clean Markdown notes."*
- **Inspect archives**:
  > *"Read the documents inside `archive.zip` and give me a structured summary."*

---

## 📂 Supported Formats

| Category | Formats / Sources | Highlights |
| :--- | :--- | :--- |
| **Office & Documents** | `.pdf`, `.docx`, `.pptx`, `.xlsx`, `.xls`, `.msg` | Preserves headings, lists, and Markdown tables |
| **E-books & Web** | `.epub`, `.html` / `.htm`, `http://` / `https://` URLs | Strips boilerplate markup and extracts main content |
| **Structured Data** | `.csv`, `.json`, `.xml`, RSS | Converts to clean Markdown tables or readable hierarchy |
| **Media & Archives** | Images (EXIF / OCR), Audio (EXIF / transcription), `.zip`, YouTube URLs | Recursively iterates over supported files inside `.zip` |

---

## 🚀 Installation

> **Prerequisite**: **Python 3.10+** installed on your machine.

### Option 1: 🤖 Install with AI (Recommended)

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

### Option 2: 📦 Windows Installer (`.exe`)

1. Download **`AGY-markitdown-installer.exe`** (~90 KB lightweight bootstrapper) from the [Releases page](https://github.com/NoxiousKoala1/AGY-markitdown/releases).
2. Double-click to run—it checks Python 3.10+, installs `markitdown[all]` and `markitdown-mcp`, downloads the plugin files, and configures `mcp_config.json`.
3. The installer source code is 100% open-source in [`installer/Program.cs`](./installer/Program.cs) and automatically built via GitHub Actions.

### Option 3: ⚡ One-Line Script (Cross-Platform, No Git Needed)

- **Windows (PowerShell)**:
  ```powershell
  irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
  ```
- **macOS / Linux**:
  ```bash
  curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
  ```

### Option 4: 🛠️ Manual Installation

1. Install Python dependencies:
   ```bash
   pip install "markitdown[all]" markitdown-mcp
   ```
2. Clone this repository into your global Antigravity plugins directory:
   ```bash
   # Windows (PowerShell)
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git "$env:USERPROFILE\.gemini\config\plugins\markitdown"

   # macOS / Linux
   git clone https://github.com/NoxiousKoala1/AGY-markitdown.git ~/.gemini/config/plugins/markitdown
   ```

---

## 🔧 CLI Quick Reference

```bash
# Convert a single file and save as Markdown
markitdown "document.pdf" -o "document.md"

# Print Markdown directly to stdout
markitdown "slides.pptx"
```

---

## 📁 Repository Structure

```text
AGY-markitdown/
├── plugin.json                 # Antigravity plugin manifest & metadata
├── mcp_config.json             # markitdown-mcp server config (STDIO)
├── assets/
│   ├── logo.svg                # Vector logo for plugin & README
│   └── logo.ico                # Windows installer icon
├── skills/
│   └── markitdown/
│       └── SKILL.md            # Agent instructions for MCP & CLI workflows
├── scripts/
│   ├── install.ps1             # Windows PowerShell one-line installer
│   └── install.sh              # macOS / Linux one-line installer
├── installer/
│   └── Program.cs              # Lightweight Windows .exe bootstrapper source
└── .github/workflows/
    ├── release.yml             # Auto-builds & attaches .exe on v* tags or upstream sync
    └── sync-upstream.yml       # Daily check to follow microsoft/markitdown releases & publish
```

---

## 🔄 Check for Updates & Upgrade

This plugin intentionally **does not poll the network on startup** (avoiding slower session starts, rate limits, and offline errors). Instead, check and upgrade on demand:

### Option 1: Ask AI to Check & Upgrade

Simply ask in Antigravity:

> `Check if there are any updates for the MarkItDown plugin`

The agent loads the `markitdown` skill, compares your local plugin/package versions against the latest GitHub Release and PyPI, and asks for confirmation before upgrading.

### Option 2: Manual Check & One-Line Upgrade

1. **Compare your local version** with the [Releases page](https://github.com/NoxiousKoala1/AGY-markitdown/releases) (synced daily with `microsoft/markitdown`):
   ```bash
   python -c "import markitdown; from importlib.metadata import version; print('markitdown:', markitdown.__version__, '| markitdown-mcp:', version('markitdown-mcp'))"
   ```
2. **Upgrade** (re-running the installer overwrites plugin files and runs `pip install --upgrade`; if installed via `git clone`, you can also run `git pull` plus `pip install --upgrade`):
   - **Windows (PowerShell)**:
     ```powershell
     irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex
     ```
     (or download and run the latest `AGY-markitdown-installer.exe`)
   - **macOS / Linux**:
     ```bash
     curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash
     ```
   - **Python packages only**:
     ```bash
     pip install --upgrade "markitdown[all]" markitdown-mcp
     ```

> **Windows tip**: If `pip` reports that `markitdown-mcp.exe` is in use, temporarily disable the MarkItDown plugin under **Customizations → Plugins** (or close Antigravity before running the upgrade), then re-enable it afterward.

---

## ❓ FAQ

- **Why does the first install take 1–3 minutes?**
  `markitdown[all]` pulls parsing dependencies such as `onnxruntime`, `pandas`, `pdfplumber`, and `speechrecognition`. Subsequent updates are fast.
- **`markitdown-mcp` not found on `PATH`?**
  The one-line scripts, `.exe` installer, and AI install steps automatically detect Python's `scripts` folder and write the absolute path to `mcp_config.json`.
- **How do I disable or uninstall it?**
  Open Antigravity **Customizations → Plugins → MarkItDown** to toggle or uninstall it with one click, or delete `~/.gemini/config/plugins/markitdown`.
- **How does it stay up to date with `microsoft/markitdown`?**
  A scheduled GitHub Actions workflow (`sync-upstream.yml`, daily at 07:17 UTC) checks for new stable releases from `microsoft/markitdown`, verifies PyPI availability, runs a CLI/MCP smoke test, mirrors the upstream version in `plugin.json`, tags the release, and publishes an updated `.exe` installer. Existing users can follow [Check for Updates & Upgrade](#-check-for-updates--upgrade) above.

---

## 📄 License & Attribution

- Licensed under the [MIT License](./LICENSE).
- Built on top of Microsoft's open-source [microsoft/markitdown](https://github.com/microsoft/markitdown) (MIT License). This is an independent community plugin and is not affiliated with or endorsed by Microsoft.
