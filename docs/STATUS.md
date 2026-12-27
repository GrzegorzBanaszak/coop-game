# Stan projektu

## 2026-12-27 — PixelLab MCP

Nowy proces Codexa z włączonym Unity wykrył 151 narzędzi PixelLab. Nie uruchamiano generacji. Lokalny config.toml korzysta z adaptera %LOCALAPPDATA%/PixelLabMCP/codex-http-bridge.cjs i zmiennej PIXELLAB_API_KEY. Po ponownym uruchomieniu VS Code sprawdzić listę narzędzi w nowej sesji. Dostępność zmiennej po restarcie Windows pozostaje niezweryfikowana.

## 2026-12-27 — M0.1

Git 2.56.1.windows.2 i Git LFS 3.8.1. Lokalne repozytorium main bez zdalnego serwera. Autor lokalny Grzegorz <Grzegorz@localhost> do zmiany przed publikacją.
Dodano .gitignore i .gitattributes. Sprawdzono pomijanie katalogów Unity, diagnostyki i .env oraz filtr LFS dla WAV. LFS obejmuje PSD, PSB, WAV, MP4 i MOV. PNG pozostają w Git. Sprawdzono kompletność plików .meta. Bez zmian w grze i bez testów Play Mode.
Następny krok M0.2 — struktura katalogów i dokumentacja.
