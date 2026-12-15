#!/usr/bin/env bash
set -euo pipefail

REPO_OWNER="NoxiousKoala1"
REPO_NAME="AGY-markitdown"
PLUGIN_DIR="${HOME}/.gemini/config/plugins/markitdown"

echo "=== MarkItDown Antigravity Plugin Installer ==="

# 1. Check Python 3.10+
if command -v python3 >/dev/null 2>&1; then
  PYTHON_CMD="python3"
elif command -v python >/dev/null 2>&1; then
  PYTHON_CMD="python"
else
  echo "Error: Python 3.10+ is required but was not found in PATH." >&2
  exit 1
fi

PY_VER="$($PYTHON_CMD -c 'import sys; print(f"{sys.version_info.major}.{sys.version_info.minor}")')"
echo "[1/3] Detected Python ${PY_VER}"

# 2. Install markitdown[all] and markitdown-mcp
echo "[2/3] Installing markitdown[all] and markitdown-mcp via pip..."
"$PYTHON_CMD" -m pip install --upgrade "markitdown[all]" markitdown-mcp

# 3. Download and install plugin files
echo "[3/3] Installing plugin files to ${PLUGIN_DIR}..."
TMP_DIR="$(mktemp -d)"
trap 'rm -rf "$TMP_DIR"' EXIT

curl -fsSL "https://github.com/${REPO_OWNER}/${REPO_NAME}/archive/refs/heads/main.tar.gz" \
  | tar -xz -C "$TMP_DIR"

EXTRACTED_ROOT="${TMP_DIR}/${REPO_NAME}-main"
mkdir -p "$PLUGIN_DIR"

for item in plugin.json mcp_config.json README.md README_zh-CN.md LICENSE assets skills; do
  if [ -e "${EXTRACTED_ROOT}/${item}" ]; then
    rm -rf "${PLUGIN_DIR:?}/${item}"
    cp -R "${EXTRACTED_ROOT}/${item}" "${PLUGIN_DIR}/"
  fi
done

# If markitdown-mcp is not on PATH, point mcp_config.json to its resolved path
if ! command -v markitdown-mcp >/dev/null 2>&1; then
  SCRIPTS_DIR="$($PYTHON_CMD -c "import sysconfig; print(sysconfig.get_path('scripts'))")"
  BIN_PATH="${SCRIPTS_DIR}/markitdown-mcp"
  if [ -x "$BIN_PATH" ]; then
    cat > "${PLUGIN_DIR}/mcp_config.json" <<EOF
{
  "mcpServers": {
    "markitdown-mcp": {
      "command": "${BIN_PATH}",
      "args": []
    }
  }
}
EOF
    echo "Configured absolute path for markitdown-mcp: ${BIN_PATH}"
  fi
fi

echo ""
echo "Installation complete! Antigravity will load the MarkItDown plugin automatically."
