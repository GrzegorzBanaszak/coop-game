# Lokalne ilustracje ComfyUI

## M0.AI.4 — profile i pomiary

Użyj Pythona Portable i zmiennych z sekcji uruchomienia. CLI zastępuje odpowiedniki npm. Po sprawdzeniu statusu, models, queue i validate wybierz jedno polecenie. Każdy portret kosztuje jedną generację, pełny benchmark dziewięć.

```powershell
& $py -B $ai models
& $py -B $ai portrait --character elena --profile draft
& $py -B $ai portrait --character elena --profile production
& $py -B $ai portrait --character elena --profile reference
& $py -B $ai benchmark --character elena --dry-run
& $py -B $ai benchmark --character elena
```

[Profile](../AI/ComfyUI/profiles.json) nadpisują ustawienia grafu i postaci. Następnie stosowane są pola z `--params params.json`, np. `{"steps":12,"cfg":1,"sampler":"euler","scheduler":"simple"}`. Ostatni wybór wag to `--model anima-turbo-v1.2b.safetensors`. Działa również dla scene, view, expression i generate. Bez profilu portret nadal korzysta z Base, ogólne generate z presetu konfiguracji. Replay używa zapisanego grafu. Profile sterują także dodatkowymi samplerami z bezpośrednimi polami w grafie API. Wejścia sterowane połączeniem wymagają jawnego mapowania. Oryginały edytora pozostają bez zmian.

Do pomiarów zamiast zwykłego serwera użyj poniższego launchera z katalogu projektu. Wymaga CUDA i API ComfyUI 0.50.0. Zmiany funkcji dotyczą tylko tego procesu. Zakończ Ctrl+C przy pustej kolejce.

```powershell
$server = (Resolve-Path Tools/AssetGenerator/measured_server.py).Path
Push-Location $env:COMFY_HOME
try { & $py -B -s $server } finally { Pop-Location }
```

Wyniki są osobnym eksperymentem w `AI/Benchmarks/Anima/<data-godzina>` poza katalogiem zatwierdzeń. Przed wysłaniem CLI sprawdza wszystkie dziewięć grafów, wymagane są trzy modele i V2. Limit 0 waliduje, 1 wykonuje tylko jedną kolejną próbę. Domyślnie limit benchmarku wynosi 9. Po sprawdzeniu historii i kolejki można użyć `--resume YYYYMMDD-HHMMSS` dla kompletnego prefiksu prób. Niezgodny graf, zmieniony PNG, błąd lub istniejący katalog niedokończonego zadania blokują ponowne wysłanie. Zwykły serwer daje czas całkowity bez szczegółowych metryk CUDA. [Raport, plansza i ograniczenia pomiarów](MODEL_BENCHMARK.md).

Od M0.AI.2 polecenia z postacią wymagają wzorca i używają osobnych grafów. Zobacz [spójność postaci](CHARACTER_CONSISTENCY.md) i [CLI](../Tools/AssetGenerator/README.md).

## Uruchomienie

Testowano Windows, ComfyUI Portable 0.50.0, Python 3.13.6 z dołączonymi aiohttp i Pillow oraz RTX 5070 Ti. CLI wymaga Pythona 3.11+ z tymi bibliotekami. Node i npm nie były w PATH. Używamy istniejącego interpretera i REST bez dodatkowego MCP. Gra nie ładuje tych narzędzi.

W PowerShell w katalogu Portable, jeśli serwer jeszcze nie działa, uruchom poniższe polecenie. Zakończ przez Ctrl+C po opróżnieniu kolejki. Flagi dotyczą tylko tej sesji. Zwykły launcher NVIDIA to run_nvidia_gpu.bat.

```powershell
.\python_embeded\python.exe -s ComfyUI/main.py --windows-standalone-build --listen 127.0.0.1 --port 8188 --disable-auto-launch --disable-all-custom-nodes --whitelist-custom-nodes ComfyUI-Anima-Ref-Adapter
```

W drugim terminalu w katalogu gry ustaw zmienną COMFY_HOME na katalog Portable. Domyślnie wystarczy config.example.json. Opcjonalnie skopiuj go obok jako config.local.json i ustaw port, timeout oczekiwania w sekundach i preset. Adres jest ograniczony do 127.0.0.1.

```powershell
$py = Join-Path $env:COMFY_HOME 'python_embeded/python.exe'
$ai = 'Tools/AssetGenerator/ai.py'
& $py -B $ai status
& $py -B $ai models --json
& $py -B $ai workflows
& $py -B $ai queue
& $py -B $ai validate --character elena
& $py -B Tools/AssetGenerator/test_ai.py -v
```

Polecenia portrait, expression, scene, view i generate wysyłają po jednym zadaniu. Każde wymaga osobnego budżetu obrazów. Przykładowy plik params.json dla generate zawiera `{"positive":"fantasy guild hall","negative":"text","seed":42}`.

```powershell
& $py -B $ai expression --character elena --expression happy
& $py -B $ai generate --params params.json
& $py -B $ai validate --run $run
& $py -B $ai generate --run $run
& $py -B $ai assets:approve --asset $assetId
& $py -B $ai promote --run $run --category Portraits --approved
```

Podstaw do $run identyfikator run zwrócony przez CLI. Opcja --json daje zwarty JSON, błędy trafiają na stderr z kodem 1. Bez niej widać identyfikatory kolejki co 2 s. Status sprawdza też WebSocket. Klient używa prefiksu /api, bo serwer oznacza stare ścieżki jako przestarzałe.

## Co działa w AnimaStandardV11

Oryginał w Documents/AnimaV11 to graf edytora (109 węzłów). Obok są Basic, Advanced, Detailer i TIPO Advanced. W ComfyUI/user/default/workflows znaleziono też Game asset, Podstawowe workflow, Standard_V33 i plik tymczasowy. Oryginały pozostały na miejscu. Porównano połączenia z grafem API w metadanych wcześniejszego PNG Turbo.

- UNETLoader 1 w oryginale wskazuje nieobecny anima_baseV10.safetensors. Od M0.AI.2 preset base wskazuje oficjalny anima-base-v1.0.safetensors. Preset turbo dla zwykłych ilustracji wybiera anima-turbo-v1.2b.safetensors. CLIPLoader 15 korzysta z qwen_3_06b_base.safetensors w trybie stable_diffusion, VAELoader 23 z qwen_image_vae.safetensors.
- Lora Manager 5 ma pustą listę. Dla statycznych promptów pominięto puste wyzwalacze 57, składanie 71/72 i wildcards 3/56. Teksty trafiają bezpośrednio do 87 i 89.
- Węzeł 30 steruje KSampler 6 przez połączenia, także przez 61/60. Seed 42 w CLI jest stały (edytor ma randomize), 28 kroków, CFG 4, euler_ancestral, simple, denoise 1. Wartości widoczne na samym samplerze są przesłonięte. 59/70/86 sterują 91 przez 1024 × 1536 i batch 1. Przełącznik 64 wybiera pusty latent.
- Drugi sampler 36, wejście obrazu, detektory twarzy, DetailerForEachPipe 38 i 73–76, hiresFix, wyostrzanie i filtry są w bypass. SAM3 7 nie wpływa na obraz. Po VAEDecode 65 używamy standardowego SaveImage zamiast Image Saver Simple 13 i jego metadanych 93. Zmienia to nazwy i metadane. Nie odtwarzamy rozszerzeń edytora.
- Standardowy graf nie wymaga zainstalowanych rozszerzeń takich jak Easy Use, Impact Pack/Subpack, Image Saver, Lora Manager, rgthree, KJNodes, WAS, IPAdapter czy Ultimate SD Upscale. Obecność katalogów nie dowodzi poprawnego ładowania.

## Rozszerzenia i kontrola

Parametry nadpisuje kolejno preset, postać i --params. Dla postaci obowiązuje opisany osobno schemat identity, outfits, expressions i references. Nie używaj ogólnego generate bez referencji do kolejnych wariantów istniejącej postaci.

Dla nowego zaufanego grafu wybierz w ComfyUI Workflow → Export (API) lub Save (API Format) po włączeniu Dev Mode Options. Usuń dane lokalne i sekrety. W AI/ComfyUI/Workflows dodaj nazwany JSON i plik .map.json według anima (parametr → id, klasa, pole). Dodaj preset w Presets, uruchom validate. Walidator sprawdza klasy, wejścia, połączenia, enumy, zakresy, batch 1 i jedno wyjście SaveImage. Ostatecznej walidacji dokonuje serwer. Używaj tylko sprawdzonych grafów generujących pojedynczy obraz. Kolejne workflow mogą wymagać rozszerzenia walidatora. Maskowane img2img i referencje mają własne grafy. Dodatkowe LoRA, usuwanie tła i upscale wymagają rozszerzenia grafów.

Serwer ma katalogi ComfyUI/input i ComfyUI/output. Od M0.AI.3 [organizator](ASSET_ORGANIZATION.md) automatycznie zapisuje wynik i JSON w katalogu wariantu. AI/.runs/<run> przechowuje oryginalne metadane i files.json. Ponowienie używa grafu bez nowych nadpisań. Zachowaj te same wagi i środowisko, identyczność pikseli nie jest gwarantowana. Sprawdź licencję, kadr i osadzone w PNG prompty przed publikacją. Po assets:approve polecenie promote kopiuje bez nadpisywania do Assets/_Game/Art w kategorii Portraits, Illustrations, Backgrounds, Loading lub Concept. Uzupełnij rejestr assetów, sprawdź import i zachowaj .meta Unity. Referencje dla PixelLab trzymaj poza Assets w AI/References.

Przy odmowie połączenia sprawdź proces i port. Przy unavailable porównaj models z presetem. Nie pobieraj wag automatycznie. Po timeout (30 s na żądanie HTTP, domyślnie 600 s na oczekiwanie) sprawdź queue i /api/history/{prompt_id} z job.json. Timeout nie anuluje pracy GPU. Nie powtarzaj w ciemno.
