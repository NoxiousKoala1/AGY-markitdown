---
name: markitdown
description: Convert files, Office documents (Word, Excel, PowerPoint), PDFs, HTML, EPUBs, ZIP archives, images, audio, and web/YouTube URLs into clean Markdown using Microsoft MarkItDown (via the markitdown-mcp MCP server or the markitdown CLI). Use whenever the user asks to convert documents to Markdown, read/extract structured text from Office/PDF/binary files, or check for/install updates to the MarkItDown plugin.
---

# MarkItDown

Convert local files, Office documents, and web resources into clean, LLM-friendly Markdown using Microsoft MarkItDown.

## Supported Formats

- **Office & Documents:** PDF (`.pdf`), Word (`.docx`), PowerPoint (`.pptx`), Excel (`.xlsx`, `.xls`), EPUB (`.epub`), Outlook (`.msg`)
- **Web & Structured Data:** HTML, CSV, JSON, XML, RSS, YouTube URLs
- **Media & Archives:** Images (EXIF metadata / OCR), Audio (EXIF / speech transcription), ZIP archives (iterates over contents)

## Method 1: MCP Tool (Preferred for Reading & Summarizing)

Use the `convert_to_markdown` tool provided by the `markitdown-mcp` MCP server.

- **Parameter:** `uri` (required) — supports `http:`, `https:`, `file:`, and `data:` URIs.
- **Local files on Windows:** Format local paths as `file:///C:/path/to/file.docx` (use forward slashes and URL-encode spaces as `%20` if needed).
- **Web URLs:** Pass the URL directly, e.g., `https://example.com/article`.

## Method 2: CLI (Preferred for Saving Output or Batch Conversion)

When the user wants to write the converted Markdown directly to disk, process large documents without flooding context, or batch-convert a folder, use the `markitdown` CLI via `run_command`:

```powershell
# Convert a single file and save to Markdown
markitdown "C:\path\to\document.docx" -o "C:\path\to\document.md"

# Batch convert all .docx / .pdf files in a folder
Get-ChildItem -Path "C:\path\to\folder" -Include *.pdf,*.docx,*.pptx,*.xlsx -Recurse | ForEach-Object {
    $out = [System.IO.Path]::ChangeExtension($_.FullName, ".md")
    markitdown $_.FullName -o $out
}
```

## Tips

- If `convert_to_markdown` fails on a Windows path with spaces or non-ASCII characters, fall back to the `markitdown` CLI (`markitdown "<path>" -o "<output.md>"`).
- For huge PDFs or spreadsheets, prefer converting to a `.md` file via CLI and reading sections with `read_file` rather than returning the entire document inline.

## Check for Updates & Upgrade

Only check for updates when the user asks (do not poll the network automatically during unrelated tasks).

1. **Inspect local versions:**
   - Plugin version: read `~/.gemini/config/plugins/markitdown/plugin.json` (Windows: `%USERPROFILE%\.gemini\config\plugins\markitdown\plugin.json`).
   - Python package versions: run `python` (or `python3`) with:
     ```bash
     python -c "import markitdown; from importlib.metadata import version; print('markitdown:', markitdown.__version__, '| markitdown-mcp:', version('markitdown-mcp'))"
     ```
2. **Fetch latest available versions:**
   - Plugin release: `https://api.github.com/repos/NoxiousKoala1/AGY-markitdown/releases/latest` (`tag_name`).
   - PyPI packages: `https://pypi.org/pypi/markitdown/json` and `https://pypi.org/pypi/markitdown-mcp/json` (`info.version`).
3. **Report & confirm before upgrading:** Show current vs. latest versions concisely. Never run `pip install --upgrade` or overwrite plugin files until the user confirms.
4. **Upgrade (after user confirmation):**
   - If the plugin directory is a git clone, run `git -C <plugin_dir> pull --ff-only`; otherwise re-run the official installer:
     - **Windows (PowerShell):** `irm https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.ps1 | iex`
     - **macOS / Linux:** `curl -fsSL https://raw.githubusercontent.com/NoxiousKoala1/AGY-markitdown/main/scripts/install.sh | bash`
   - Or upgrade only the Python packages: `pip install --upgrade "markitdown[all]" markitdown-mcp`.
   - On Windows, if `pip` fails because `markitdown-mcp.exe` is locked, ask the user to temporarily disable the plugin in **Customizations → Plugins** (or close Antigravity), upgrade, and re-enable it.
