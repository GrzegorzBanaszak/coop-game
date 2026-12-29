# M0.AI.4 — Anima i Elena, 29 grudnia 2026

[Plansza PNG](../AI/Benchmarks/Anima/20261229-153119/comparison.png) · [Pomiary i prompty](../AI/Benchmarks/Anima/20261229-153119/measurements.json) · [CLI](COMFYUI.md)

## Warunki

ComfyUI Portable 0.50.0, RTX 5070 Ti 16 GB, batch 1, dziewięć PNG 1024 × 1536. Wszystkie próby wykorzystały zatwierdzony master Eleny v1 oraz ArcAnima V2 r64, strength 1, ref_guidance 4,5, APG, 1 MP. Porównujemy całe profile z referencją. W każdym wierszu oba prompty i seed są wspólne. Neutralna mimika Eleny oznacza delikatny uśmiech. Usunięto tagi score. Przy CFG 1 ComfyUI pomija standardową gałąź negatywną, a adapter oblicza wpływ referencji na gałęzi dodatniej.

[Zalecenia CircleStone](https://huggingface.co/circlestone-labs/Anima) obejmują 8–12 kroków przy CFG 1 dla Turbo oraz 30–50 przy CFG 4–5 dla zwykłego próbkowania. Wszystkie profile używają simple i denoise 1. Porównano SHA-256 z [oficjalnymi wagami](https://huggingface.co/circlestone-labs/Anima/tree/main/split_files/diffusion_models). Wszystkie były już lokalnie.

| Profil | Wagi | Kroki | CFG | Sampler | SHA-256 |
|---|---|---:|---:|---|---|
| reference | Base v1.0 | 30 | 4,5 | er_sde | bd43b7cffe1ed1153d9c41e7beb2f18cb1273eafbaa3af3edd6a173dc90a006e |
| draft | Turbo v1.2b | 10 | 1 | euler | 15e47432107d9786008f9f0e0825b84db65f5b1a83f9cb6bdae08bd612abc25e |
| production | Aesthetic v1.0 | 35 | 4,5 | er_sde | 368aad0a7bdf33ed1571f4664466e0f25768ed8dc7d706697af46ab8c183bf41 |

## Pomiary

Czasy w sekundach. UNET to wykonanie UNETLoader. GPU obejmuje wywołania load_models_gpu dla wszystkich komponentów. Sampler to common_ksampler po odjęciu tych wywołań wewnątrz samplera. Dynamiczne doczytywanie wag może nadal wpływać na wynik. Serwer mierzy od execution_start do execution_success. Całość obejmuje także obsługę CLI od submit do odbioru i zapisu. Pamięć to maksimum alokacji raportowanych przez PyTorch w MiB. Sterownik i dynamiczny menedżer pamięci mogą zajmować więcej. Nie wyznaczono minimalnej VRAM.

| Scena / seed | Model | UNET | GPU | Sampler | Serwer | Całość | MiB |
|---|---|---:|---:|---:|---:|---:|---:|
| Portret 4100 | Base | — | — | ~48 | 71,76 | 72,33 | — |
| Portret 4100 | Turbo | — | — | ~10 | 12,13 | 12,67 | — |
| Portret 4100 | Aesthetic | — | — | ~57 | 59,26 | — | — |
| Karczma 4101 | Base | 0,262 | 0,229 | 62,19 | 69,38 | 69,94 | 2082 |
| Karczma 4101 | Turbo | 0,048 | 0,129 | 11,29 | 12,12 | 12,67 | 1900 |
| Karczma 4101 | Aesthetic | 0,046 | 0,138 | 58,27 | 59,10 | 59,65 | 2082 |
| Las 4102 | Base | 0,047 | 0,164 | 49,24 | 50,15 | 50,68 | 2082 |
| Las 4102 | Turbo | 0,046 | 0,127 | 12,30 | 13,10 | 13,62 | 1900 |
| Las 4102 | Aesthetic | 0,043 | 0,200 | 58,77 | 67,97 | 68,62 | 2082 |

Kreska oznacza brak pomiaru. Przy portretach pierwszy rejestrator przechwytywał synchroniczną metodę, którą serwer pomijał. Czasy próbkowania pochodzą z końcowego licznika postępu i mają dokładność do pełnych sekund. Portret Aesthetic pobrano z historii po zatrzymaniu klienta. Późniejsze pomiary obejmują execute_async. Proces przerwano w trakcie ostatniej sceny bez zapisu PNG (katalog interrupted-forest-production). Po sprawdzeniu wyjść i kolejki wznowiono tylko tę próbę. Pierwsze zadania po uruchomieniu serwera to Base w portrecie i karczmie oraz Aesthetic w lesie. Pamięć podręczna i inicjalizacja ograniczają porównywalność czasów. Po jednym seedzie na scenę nie można oszacować powtarzalności.

## Kompatybilność

- Wszystkie modele rzeczywiście wygenerowały trzy obrazy z qwen_image_vae.safetensors, qwen_3_06b_base.safetensors i [Anima Ref Adapter V2](CHARACTER_CONSISTENCY.md). Adapter trenowano na Base. Profile nie zmieniają wag domyślnych.
- Spośród 34 lokalnych LoRA w formacie safetensors 30 deklaruje SDXL. Wśród czterech bez tej metadanej tylko V2 rozpoznano po kluczach jako kandydata Anima. Pozostałe pozostają niezweryfikowane. W benchmarku nie używano dodatkowych LoRA.
- Face Detailer pozostaje wyłączony. Impact Pack nie był aktywny w serwerze pomiarowym. Brak potwierdzenia działania detekcji i ponownego próbkowania dla tych modeli.
- Maskowany graf expression happy przeszedł walidację dla wszystkich trzech profili. Limit dziewięciu wyników wykorzystano na sceny, więc jakość inpaintingu w nowych profilach pozostaje niezweryfikowana.

## Ocena wizualna i wybór

- **Portret VN i referencje — Base.** Czytelne zielone oczy z refleksami, miękki uśmiech, wyraźne sznurowanie i romb na białym tle. Aesthetic także zachowuje rysy, ale powiększa broszę i dodaje mocne refleksy na bluzce. Oba kadry ciasno przycinają włosy u góry. Turbo pokazuje siedzącą postać między zasłonami, wzmacnia żółć złota i zmniejsza twarz. Master v1 pozostaje wzorcem.
- **Ilustracje fabularne — Aesthetic do wnętrz, Base do szerokiego planu.** W karczmie Aesthetic zachowuje znajome oczy, naturalne cienie twarzy i czytelne fałdy peleryny. Palce przy filiżance są uproszczone również w Base. Turbo przepala tło, dłonie wyglądają jak rękawiczki, a wysoki kubek odciąga wzrok od twarzy.
- W lesie Base najlepiej oddaje ruch włosów i głębię drzew. Aesthetic zachowuje kontur twarzy, ale dodaje rajstopy i prostą brukowaną alejkę. Turbo gubi szczegóły w czerni płaszcza i ma nierówne kontury dłoni. Wszystkie trzy pokazują postać niemal frontalnie mimo prośby o ujęcie trzy czwarte. W każdym trzeba sprawdzić nogi, dłonie i dół stroju, którego wzorzec nie określa.
- **Szkice — Turbo.** Serwer kończył w 12–13 s przy zachowaniu zielonej peleryny i złotego rombu. Kreskowanie, nasycenie i proporcje odbiegają od mastera bardziej niż w Base i Aesthetic. Żaden wynik nie uzyskał akceptacji produkcyjnej.
