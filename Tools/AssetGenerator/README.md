# AssetGenerator

Uruchom serwer zgodnie z [COMFYUI.md](../../docs/COMFYUI.md). W katalogu projektu ustaw $env:COMFY_HOME na katalog Portable. Polecenia assets:* działają offline. Konfiguracja, historia i robocze warianty pozostają lokalne. Szczegóły procesu opisuje [M0.AI.2](../../docs/CHARACTER_CONSISTENCY.md).

## Bez generacji

Po ustawieniu zmiennych poniżej użyj `& $py -B $ai assets:list --character elena`, `assets:missing`, `assets:validate` lub `assets:reindex`. Migracja, zatwierdzanie i cofanie są opisane w [organizacji assetów](../../docs/ASSET_ORGANIZATION.md). Każda nowa generacja zapisuje się automatycznie. Pole assetId identyfikuje wersję, run identyfikuje zadanie.

```powershell
$py = Join-Path $env:COMFY_HOME 'python_embeded/python.exe'
$ai = 'Tools/AssetGenerator/ai.py'
& $py -B $ai status
& $py -B $ai models --json
& $py -B $ai queue
& $py -B $ai character --character elena
& $py -B $ai validate --character elena
& $py -B $ai scene --character elena --scene forest --dry-run
& $py -B $ai report --character elena --json
& $py -B Tools/AssetGenerator/test_ai.py
& $py -B Tools/AssetGenerator/test_consistency.py
& $py -B Tools/AssetGenerator/test_assets.py
```

character sprawdza definicję i pliki lokalnie. validate oraz --dry-run sprawdzają też schemat serwera bez uploadu i bez POST /prompt. Lista adapterów w samym węźle może zawierać pozycje do automatycznego pobrania. Sprawdź obecność wag w models. --json zwraca JSON na stdout lub błąd na stderr z kodem 1.

## Pojedyncze generacje

```powershell
& $py -B $ai scene --character elena --scene tavern --emotion happy
& $py -B $ai scene --character elena --scene forest --pose 'walking, side view' --params settings.json
& $py -B $ai expression --character elena --emotion sad --region face
& $py -B $ai expression --character elena --emotion blink --mask eyes.png
& $py -B $ai view --character elena --view side
& $py -B $ai validate --run $run
& $py -B $ai generate --run $run
```

--limit 0 wymusza walidację, domyślny limit to 1. --timeout określa sekundy oczekiwania na zadanie. Po przekroczeniu czasu sprawdź queue i job.json przed powtórzeniem. --params wskazuje JSON z wybranymi polami, np. `{"seed":43,"steps":30,"cfg":4.5,"referenceGuidance":4.5,"referenceMegapixels":1,"strength":1,"width":832,"height":1216}`. Dla mimiki użyj np. `{"denoise":0.65}`. Wymiary i siła adaptera nie dotyczą mimiki. --require-alpha odrzuca wzorzec RGB przy ekspresjach. --outfit wybiera klucz z outfits. --expression to alias --emotion.

## Seria i porównanie

```powershell
& $py -B Tools/AssetGenerator/trial.py --character elena --limit 6 --dry-run
& $py -B $ai compare --character elena
& $py -B $ai sheet --character elena
```

Usunięcie --dry-run z trial.py uruchamia płatną zasobami GPU serię lokalną do sześciu zadań. Nie uruchamiaj jej ponownie bez uzgodnienia limitu. --start 4 --limit 3 obejmuje tylko mimikę. Najpierw skrypt waliduje całą wybraną serię. Przerywa ją przy błędzie. Nie ponawia automatycznie. GPU 0 jest próbkowane przez nvidia-smi, pomiar obejmuje cały system. compare i sheet składają istniejące pliki bez inferencji. Można ograniczyć wybór przez --runs id1 id2. Komendy nie zmieniają statusu akceptacji.
