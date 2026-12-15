---
name: markitdown
description: Convert files, Office documents (Word, Excel, PowerPoint), PDFs, HTML, EPUBs, ZIP archives, images, audio, and web/YouTube URLs into clean Markdown using Microsoft MarkItDown (via the markitdown-mcp MCP server or the markitdown CLI). Use whenever the user asks to convert documents to Markdown or read/extract structured text from Office/PDF/binary files.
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
