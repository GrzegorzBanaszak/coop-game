# M0.AI.2 — spójność postaci

## Dobór rozwiązania

Model Anima ma architekturę DiT pochodną Cosmos Predict2 (MiniTrainDIT) z mostkiem dla Qwen3. W nagłówkach obu lokalnych wag Base i Turbo występuje llm_adapter.blocks.0.cross_attn.q_proj.weight, którego szuka detekcja Anima w ComfyUI. Różnią się prefiksy net oraz model.diffusion_model. Nie utożsamiamy nieobecnego pliku anima_baseV10.safetensors z konkretną sumą wag.

[ArcAnima](https://github.com/ArcAnima/ComfyUI-Anima-Ref-Adapter/tree/f02d54dd34593b4d4ce27b38de2a996049aeac58) V2 warunkuje uwagę dodatkową klatką referencji z przesunięciem RoPE i LoRA rank 64. Był trenowany na Base v1.0. Wersja pilot jest wolniejsza w pomiarach autora. SnapRef wymaga osobnych wag. Pełny Turbo nie jest wariantem Base z dołożoną turbo LoRA testowaną przez autora. Zainstalowany IPAdapter Plus i LoRA dla SDXL, SD1.5 czy FLUX nie zapewniają zgodności z Anima. LoRA zgodne z Anima można dołączać przed adapterem po osobnym teście. Nie włączono żadnej dodatkowej LoRA.

Jeden węzeł przyjmuje jeden obraz. Przykład producenta dla dwóch osób używa dwóch obrazów obok siebie z opisem stron w prompcie. Nie potwierdza to skuteczności łączenia kilku ujęć tej samej postaci. CLI generuje z jednego zatwierdzonego mastera. Rejestr dodatkowych referencji służy archiwizacji i ocenie. W instalacji węzła znajdują się też grafy advanced, two_characters i snapref.

## Instalacja i zgodność

1. Użyj Portable z [instrukcji](COMFYUI.md). Testowane środowisko obejmuje ComfyUI 0.50.0, Python 3.13.6, torch 2.8.0+cu129 i RTX 5070 Ti 16 GB. Autor opisuje również 832 × 1216 na 8 GB. Nie gwarantuje to dostępności pamięci przy innych rozmiarach.
2. Pobierz [kod węzła 0.2.0](https://github.com/ArcAnima/ComfyUI-Anima-Ref-Adapter/tree/f02d54dd34593b4d4ce27b38de2a996049aeac58) do ComfyUI/custom_nodes/ComfyUI-Anima-Ref-Adapter. Sprawdzono moduły Python, importy, obsługę plików i endpointu oraz rozszerzenie JS. Projekt nie deklaruje dodatkowych pakietów. Korzysta m.in. z torch, safetensors, Pillow, numpy, aiohttp oraz huggingface_hub (tu 2.8.0). Kod potrafi pobierać brakujące oficjalne adaptery. Instaluj wagi wcześniej.
3. Z [CircleStone Anima](https://huggingface.co/circlestone-labs/Anima/tree/1bb9a04f43992ebb2ad28bcdb79bf14fc6ddf101/split_files) umieść anima-base-v1.0.safetensors w models/diffusion_models, qwen_3_06b_base.safetensors w models/text_encoders i qwen_image_vae.safetensors w models/vae. Dwa ostatnie pliki były już zainstalowane. Oficjalny SHA-256 Base to `bd43b7cffe1ed1153d9c41e7beb2f18cb1273eafbaa3af3edd6a173dc90a006e`.
4. Umieść [adapter V2](https://huggingface.co/ElectronGirl/anima-ref-adapter/tree/b729afd0c3307f27438df42697ccafaecf051d26) anima_ref_adapter_v2_r64.safetensors w models/loras. SHA-256 to `71dda6079e18d354e16e3347bc49a9b710afd9495c378efbb833d30cac9cb81b`. Sprawdź Get-FileHash przed uruchomieniem.
5. Uruchom serwer na loopback z whitelistą. W /api/object_info sprawdź AnimaRefAdapter, AnimaRefAdapterLoader, AnimaRefLatent i AnimaRefGuider. Korzystamy z pierwszego. Zobacz [polecenia CLI](../Tools/AssetGenerator/README.md) i [opis API](https://docs.comfy.org/development/comfyui-server/comms_routes). Kod narzędzi i modele nie trafiają do buildu.

## Wzorzec i definicja

Skopiuj AI/Characters/elena.json do pliku o własnym id. Wypełnij name, role, identity, palette (hex RGB), outfits z items i equipment, expressions z neutral i generation. Zmień również ścieżki, pochodzenie, hashe i maski. Pierwszy strój jest domyślny. Klucze są lokalne dla postaci. Sceny i ujęcia są wspólne w AI/ComfyUI/Prompts/scenes.json. Styl projektu i uzupełniający styl postaci są łączone z opisem tożsamości. Paleta dokumentuje barwy do oceny, nie wymusza dokładnych wartości pikseli.

Dla nowej postaci zacznij od pustego references.versions. Po osobistej akceptacji wzorca zarejestruj go pod nowym identyfikatorem, np. dla kolejnej wersji Eleny:

```powershell
& $py -B $ai register --character elena --source approved.png --version v2 --origin 'autor, źródło, data lub id generacji' --approved
```

Wstaw zwróconą parę do references.versions. Dopisz id do additional albo ręcznie ustaw master na nowy identyfikator i usuń go z additional. Zachowaj stare wersje do odtwarzania. register zapisuje nowy PNG w References w trybie wyłącznym. Nie modyfikuje manifestu. Polecenie character sprawdza schemat i SHA-256. Zatwierdzone referencje przechowujemy w Git LFS. Po sklonowaniu pobierz je przez git lfs pull. Elena v1 pochodzi z dostarczonego master.png, zgodnego bajtowo z M0.AI.1. Zatwierdzenie wzorca nie jest zgodą na import do gry.

## Grafy

- Sceny, portrety i widoki korzystają z Workflows/reference.json oraz mapy parametrów. Przyjmują seed, sampler, scheduler, kroki, CFG, rozdzielczość podzielną przez 16, strength, referenceGuidance, referenceMegapixels. Domyślnie er_sde, simple, 30, CFG 4.5, guidance 4.5, APG, 1 MP. Rozdzielczość referencji wewnątrz adaptera jest osobna od rozdzielczości wyjścia. Graf Editor/reference.json można otworzyć w UI i wskazać zatwierdzony obraz w LoadImage. UI pomija kontrolę manifestu i limit CLI.
- Mimika używa Workflows/expression.json. VAEEncode koduje master, ImageToMask pobiera kanał czerwony z maski RGB, SetLatentNoiseMask ogranicza odszumianie do maski. Denoise domyślnie 0.72. Po dekodowaniu CLI miesza tylko fragment z oryginałem i przywraca oryginalną alfę. Surowe wyjście serwera nie zastępuje lokalnego wyniku. Nie używaj portrait do zmiany mimiki.
- Maski face, eyes, eyebrows, mouth są ręcznie opisane elipsami w pikselach per wersja wzorca. Zmiękczenie wynosi do 6 px promienia. Alternatywnie --mask przyjmuje PNG w skali szarości o wymiarach wzorca. Czerń chroni, biel zmienia, szarości mieszają. Nie używaj samej przezroczystości jako maski. OpenCV 4.12 frontalface na Elenie dał trzy prostokąty, w tym dwa fałszywe. Lokalnych YOLO .pt nie ładowano. Brak automatycznego zatwierdzania masek.
- Wyrażenia Eleny to neutral, happy, angry, sad, surprised, scared, embarrassed, suspicious, laughing, blink i talking. Dla blink wybierz eyes, dla talking mouth. Zmiany dotyczą tylko dostępnych obszarów maski.
- Użyj view kolejno z front, three_quarter, side, back, full_body i face. Każde wywołanie czyta master. sheet składa komplet z ostatnich pasujących widoków lub wskazanych --runs. Powstaje plansza PNG. Nie powstają nowe zatwierdzone wzorce.

## Kontrola i odtworzenie

Każda próba ma lokalny katalog AI/.runs/<run>. Plik files.json wskazuje grafikę i ewentualną maskę w [katalogu wersji](ASSET_ORGANIZATION.md). plan.json wiąże parametry z graph.json i jego hashem, job.json wskazuje zadanie, result.json zawiera czas w sekundach, hash wyniku i status pending. Identyczne maski jednej postaci współdzielą plik. Stan w result.json jest historyczny. Bieżący status zawiera JSON obok grafiki. Odtworzenie przez generate --run ponownie sprawdza wejścia i przesyła pliki po ich hashu. Nie wymaga poprzedniej zawartości katalogu input serwera. Wagi i środowisko muszą odpowiadać oryginałowi. report sprawdza zakończone wyniki bieżącego wzorca, a compare robi planszę. Skontroluj też niepełne katalogi po błędach. Automaty sprawdzają wymiary, hashe, dekodowanie, metadane, alfę i zerową różnicę poza efektywną maską. Ręcznie porównaj oczy, twarz, włosy, strój, broszkę, proporcje, styl, scenę i emocje. Nie importuj wyników przed oceną.

## Licencje i przyszły trening

Kod ArcAnima jest objęty Apache-2.0. [Licencja modelu](https://huggingface.co/circlestone-labs/Anima/blob/main/LICENSE.md) i [licencja adaptera](https://huggingface.co/ElectronGirl/anima-ref-adapter/blob/main/LICENSE.md) to CircleStone Non-Commercial. Sekcja 2(e) dopuszcza komercyjne użycie wyników z zastrzeżeniem pozostałych zakazów. Wagi i pochodne, w tym LoRA, podlegają ograniczeniom użycia komercyjnego i produkcyjnego. Przed produkcją zweryfikuj konkretny sposób użycia, prawa do materiałów wejściowych i wyniku. Nie dystrybuuj wag z grą.

[kohya-ss/sd-scripts](https://github.com/kohya-ss/sd-scripts/blob/main/docs/anima_train_network.md) ma dedykowany [anima_train_network.py](https://github.com/kohya-ss/sd-scripts/blob/main/anima_train_network.py). Na 16 GB zacznij od osobnego środowiska, małego rank, batch 1, gradient checkpointing, cache latentów i przy stałych podpisach cache enkodera. Zmierz VRAM na krótkiej próbie przed zwiększeniem rozdzielczości. Nie potwierdzono treningu na tym komputerze.

Opcjonalne lokalne AI/Training zawierałoby Characters, Styles, Datasets, Captions i Configs. Wybieraj tylko dozwolone prawnie, zaakceptowane ujęcia bez duplikatów i błędów anatomii. Rozdziel trening i walidację po scenach. Zachowaj przykłady niewykorzystane w treningu. Podpisuj spójnym tokenem osoby i oddzielnymi tagami pozy, odzieży, światła i tła. Nie ucz tożsamości wyłącznie na powtarzalnym stroju. Nie instalowano środowiska treningowego ani nie uruchamiano treningu.
