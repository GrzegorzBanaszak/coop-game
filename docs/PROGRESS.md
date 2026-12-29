# Stan projektu

## 2026-12-29 — M0.AI.1 · Lokalne ComfyUI

Dodano Tools/AssetGenerator, AI/Characters i AI/ComfyUI, reguły ignorowania, COMFYUI.md oraz wpisy w AGENTS, ROADMAP i ARCHITECTURE. Python Portable zastąpił niedostępne w PATH Node/npm. Unity MCP nie zgłasza błędów kompilacji ani konsoli, PixelLab MCP odpowiedział bez generacji.

Sprawdzono system_stats, object_info, queue, prompt, history, view, upload/image (istniejący kafel do temp) i ws. Jeden portret Eleny na Anima Turbo, run `8fb39a69f76949d3ba037e7036f34d25`, prompt `6c250e1e-608e-4a70-9b44-0078e0f2e96c`. PNG 1024 × 1536 rozkodowany i zgodny bajtowo z odpowiedzią serwera. Graf zgodny z historią i ponownie zwalidowany bez drugiej generacji. Siedem testów offline zaliczonych poza izolacją. Wariant baseV10 odrzucony z powodu braku wag. Brak zapasu nad włosami, wynik lokalny bez akceptacji do gry. Nie zmieniano Assets ani zakresu M1. Następne pozostaje M1.2.

## 2026-12-29 — M1.1 · Sala treningowa

W Unity 6000.7.1f1 zapisano i ponownie otwarto [Prototype](../Assets/_Game/Scenes/Prototype.unity). Dodano dwie Tilemapy, cztery BoxCollider2D i cztery punkty startowe. Trzy tymczasowe PNG i odpowiadające im Tile w Assets/_Game/Art/Tilesets opisuje [rejestr](ASSET_REGISTRY.md). Zachowano pliki .meta. Unity utworzyło też ProjectSettings/SceneTemplateSettings.json. Uzupełniono ARCHITECTURE.md i ROADMAP.md.

W Play Mode uruchomiono [test sali](../Tools/CheckTrainingRoom.cs) poleceniem `unity command script eval --file Tools/CheckTrainingRoom.cs`. Sprawdzono 288 pól podłogi, 76 pól ścian i 4 różne wolne starty. Dynamiczny Rigidbody2D z kołem o promieniu 0,25 przy prędkości 4 pola/s i kroku 0,02 s zatrzymał się na każdej ścianie, przesunął wzdłuż wszystkich krawędzi i opuścił każdy z czterech narożników bez zakleszczenia. W renderze 480 × 270 cała sala była widoczna, dolne 32 px wolne. Konsola w trakcie i po próbie bez błędów i ostrzeżeń.

**Następny krok — M1.2**. Przygotować prefabrykat Nowicjusza z tymczasową bronią i wejściem, sprawdzić sterowanie oraz powtórzyć test granic Nowicjuszem. Czytelność oznaczeń i HUD pozostaje do M1.3. Nie wykonywano prób padów, buildu Windows ani odbioru M1.

## 2026-12-29 — M0.4 i M0.5 · Prototype

[MVP 0.1](MVP.md) doprecyzowuje trening, bez zmian kolejności etapów. W M1 numer gracza jest wymagany, dołączanie kończy się przy starcie rundy, a reset dotyczy tylko treningu. Uzupełniono AGENTS.md, MVP.md, GDD.md, ARCHITECTURE.md, ART_STYLE.md, CONTROLS.md, ROADMAP.md i PROGRESS.md.

- M0.4 w Unity 6000.7.1f1. Utworzono `Assets/_Game/Scenes/Prototype.unity` z kopii SampleScene. Po zapisie i przejściu przez SampleScene z powrotem do Prototype odczytano Rectangle 1 × 1, kamerę ortograficzną w (0, −1, −10) skierowaną w +Z, Pixel Snapping, 16 PPU i 480 × 270. Przesunięcie kadru zostawia miejsce na dolny HUD.
- M0.5. Unity CLI potwierdziło aktywny Play Mode w Prototype i powrót do Edit Mode. Po wyjściu `compiling=false`, `compilationFailed=false`, 0 błędów i 0 ostrzeżeń. Bez buildu i kontrolerów.

## 2026-12-29 — M0.3 · Skala i ostrość

Dodano [pomiar w edytorze](../Tools/CheckPixelScale.cs), zaktualizowano [roadmapę](ROADMAP.md) i PROGRESS.md. Aby powtórzyć próbę, otwórz projekt w Unity w Edit Mode i w katalogu repozytorium wykonaj `unity command script eval --file Tools/CheckPixelScale.cs`.

Unity 6000.7.1f1, UniversalRP, URP 17.7.0. Tymczasowe szachownice PNG po imporcie miały 16 PPU, Point, jeden poziom tekstury i nieskompresowany format R8G8B8_SRGB. Na Grid Rectangle wzorce 16 × 16 i 32 × 32 px zajęły odpowiednio 1 × 1 i 2 × 2 jednostki XY. Pierwsza próba błędnie uwzględniała grubość sprite’a w Z. Po poprawieniu porównania na XY wszystkie próby przeszły.

Pixel Perfect Camera z Pixel Snapping, baza 480 × 270. Dla obu wzorców i obu rozdzielczości sprawdzono pięć pozycji kamery przesuwanej po skosie o 0, 0,25, 0,75, 1 i 1,75 piksela źródłowego na oś. W 20 renderach kolory i pozycje pikseli wzorca oraz obramowania zgadzały się dokładnie z oczekiwanymi. Przy 480 × 270 piksel zajmował 1 × 1 px, przy 1920 × 1080 zajmował 4 × 4 px. Konsola po próbie bez błędów i ostrzeżeń.

Próbę wykonano w tymczasowej scenie podglądu z RenderTexture. Wzorce usunięto. Nie zmieniano scen ani domyślnych ustawień importu. Płynność w Play Mode i czytelność grupy z HUD-em wymagają osobnej oceny.

Ówczesny następny krok — M0.4 — zapisać osobną scenę Prototype i otworzyć ją ponownie.

## 2026-12-29 — aktualizacja kierunku po M0.2

M0.1 i M0.2 pozostają ukończone. Dawne założenia o izometrii i dark fantasy są nieaktualne. Przyjęto widok 2D top-down 3/4, fantasy w klimacie isekai, stałe osady i gildie, wyprawy przez proceduralnie łączone komnaty oraz rozwój od Nowicjusza. Parametry obrazu wymagają próby na wspólnym ekranie.

Zaktualizowano AGENTS.md oraz siedem plików w docs/ — GDD.md, ARCHITECTURE.md, ART_STYLE.md, CONTROLS.md, ASSET_REGISTRY.md, ROADMAP.md i PROGRESS.md.

Po M1 pozostaje wybór między czasem rzeczywistym i turami. Osobno trzeba ustalić skutki porażki. Otwarte są również progi rozwoju, zmiana gałęzi profesji i zatwierdzanie wyborów dialogowych w grupie.

Sprawdzono 23 lokalne odsyłacze. Dawne założenia występują tylko w historii. Dziennik i roadmapa wskazują M0.3. Kontrola `git diff --check` nie wykazała błędów. Lista plików w `git status --short` pozostała bez zmian. Nie uruchamiano Unity, generowania zasobów ani testów sprzętowych.

Ówczesny następny krok — M0.3 — sprawdzić import sprite’ów, skalę kafelka i ostrość obrazu przy powiększeniu.

## 2026-12-27 — M0.2 · Dokumentacja

Utworzono [GDD](GDD.md), [plan etapów](ROADMAP.md), [opis architektury](ARCHITECTURE.md), [wytyczne graficzne](ART_STYLE.md), [opis sterowania](CONTROLS.md) i [rejestr zasobów](ASSET_REGISTRY.md). Przeniesiono historię do tego pliku i zaktualizowano [instrukcje agenta](../AGENTS.md).

Projekt używa Unity 6000.7.1f1. W audycie Unity MCP zwróciło scenę SampleScene z Main Camera i Global Light 2D oraz pustą konsolę. PixelLab MCP odpowiedziało na odczyt salda. Nie przeprowadzono testu generacji ani testów padów.

Weryfikacja dokumentacji obejmuje nazwy plików, odnośniki i zachowanie historii. Zmiany dotyczą tylko Markdown. Nie uruchamiano Play Mode.

Plan zapisany przy M0.2 dla M0.3. Sprawdzić skalę siatki i konfigurację Pixel Perfect Camera. Katalogi Assets/_Game będą powstawały wraz z pierwszymi zasobami.

## Historia

## 2026-12-27 — PixelLab MCP

Nowy proces Codexa z włączonym Unity wykrył 151 narzędzi PixelLab. Nie uruchamiano generacji. Lokalny config.toml korzysta z adaptera %LOCALAPPDATA%/PixelLabMCP/codex-http-bridge.cjs i zmiennej PIXELLAB_API_KEY. Po ponownym uruchomieniu VS Code sprawdzić listę narzędzi w nowej sesji. Dostępność zmiennej po restarcie Windows pozostaje niezweryfikowana.

## 2026-12-27 — M0.1

Git 2.56.1.windows.2 i Git LFS 3.8.1. Lokalne repozytorium main bez zdalnego serwera. Autor lokalny Grzegorz <Grzegorz@localhost> do zmiany przed publikacją.
Dodano .gitignore i .gitattributes. Sprawdzono pomijanie katalogów Unity, diagnostyki i .env oraz filtr LFS dla WAV. LFS obejmuje PSD, PSB, WAV, MP4 i MOV. PNG pozostają w Git. Sprawdzono kompletność plików .meta. Bez zmian w grze i bez testów Play Mode.
Ówczesny następny krok M0.2 — struktura katalogów i dokumentacja.
