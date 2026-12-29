# M0.AI.3 — organizacja assetów

Polecenia z [AssetGenerator](../Tools/AssetGenerator/README.md) używają katalogu z assets.py i wspólnego zapisu z organize.py. Nie zmieniamy output ComfyUI. Zwykła generacja, ekspresja, widok, plansza i ponowienie przechodzą przez ten sam mechanizm. Serwer jest potrzebny tylko do operacji sieciowych.

## Układ na dysku

Zachowujemy definicję AI/Characters/elena.json, w tym identity. Identyfikator elena odpowiada katalogowi Elena, nazwy plików zachowują id. Poniżej przykład po migracji.

```text
AI/Characters/Elena/
    References/master.png
    Portraits/neutral/elena_portrait_neutral_v001.png
    Portraits/happy/elena_portrait_happy_v001.json
    Portraits/happy/elena_portrait_happy_v001.png
    Scenes/Tavern/elena_scene_tavern_v001.png
    Masks/elena_mask_v1_v001.png
    Comparisons/elena_comparison_contact_v002.png
    assets.index.json
```

Portret z jawnym --outfit winter trafi do Outfits/winter po zdefiniowaniu stroju. Scena ma pierwszeństwo przed strojem. Polecenia view i sheet korzystają z CharacterSheets. Identyczne maski danej postaci mają jeden plik, każda próba posiada własne odwołanie. Dla ilustracji bez postaci użyj generate --params params.json z --asset-type environment --owner guild, --asset-type item --owner sword lub --asset-type ui. Opcjonalny --variant określa wariant. Katalogi Environments, Items i UI powstają na żądanie.

AI/Generated/Pending zawiera rozpoczęte próby, a Unassigned nierozpoznane obrazy. AI/.runs/<run> przechowuje oryginalne JSON i files.json z odwołaniami względem projektu. --run nadal przyjmuje id zadania. Obok obrazu powstaje JSON z assetId, źródłem, wersją, parametrami i SHA-256. Brakujące dane historyczne są oznaczone null. W przypadku plansz generowanych od M0.AI.3 lista runs wskazuje próby składowe.

Numeracja zaczyna się od v001 dla każdego wariantu. Blokada systemowa AI/.assets.lock obejmuje wybór wersji, wyłączny zapis, kontrolę kopii i atomową wymianę indeksu. Zwolnienie blokady następuje po zamknięciu uchwytu, plik może pozostać. Nie kasuj go podczas pracy. To synchronizacja lokalna na jednym systemie plików. Po przerwaniu operacji sprawdź Pending, katalog docelowy i manifest przed ponowieniem. Cała seria operacji nie jest pojedynczą transakcją systemu plików.

## Przegląd i akceptacja

```powershell
$py = Join-Path $env:COMFY_HOME 'python_embeded/python.exe'
$ai = 'Tools/AssetGenerator/ai.py'
& $py -B $ai assets:list --character elena --json
& $py -B $ai assets:missing --character elena
& $py -B $ai assets:validate
& $py -B $ai assets:reindex --character elena
& $py -B $ai assets:status --asset $assetId --state pending_review
& $py -B $ai assets:approve --asset $assetId
```

Użyj assetId z listy. Indeks odbudowuje się z opisów i grafik. Braki dotyczą osobnych portretów, grafik strojów oraz scen ze słowników. Strój widoczny na portrecie nie zastępuje osobnej grafiki stroju. Błędy odwołań sprawdź w broken. Uszkodzone pliki przywróć z kopii zapasowej przed kolejnym zapisem.

Stan początkowy to generated. Dostępne są także pending_review, rejected, archived i approved. Po ręcznej ocenie i sprawdzeniu praw assets:approve tworzy oddzielną wersjonowaną kopię z JSON w Approved. Zachowuje assetId i sourcePath. Wcześniejsze zatwierdzenia są niezmienne. Akceptacja nie zmienia wzorca. Dopiero osobne promote --run $run --category Portraits --approved kopiuje grafikę do Unity.

## Migracja i cofanie

```powershell
& $py -B $ai assets:organize --dry-run
& $py -B $ai assets:organize
& $py -B $ai assets:rollback --manifest $manifest
```

Dry-run zapisuje wyłącznie raport lokalny. Przed przeniesieniem sprawdź targets, duplicates i unassigned. Wykonanie ponownie oblicza plan pod blokadą i zapisuje osobny manifest w AI/.migrations. Do cofania podaj względną ścieżkę z pola manifest wykonanej operacji. Nie używaj raportu dry-run. Po odtworzeniu i weryfikacji oryginałów usuwane są wyłącznie kopie objęte migracją. Konflikt źródła, zmiana wersji lub późniejsze użycie maski blokuje cofnięcie.

Migrator obsługuje PNG, JPEG i WebP w starym Generated, pomija Pending oraz Unassigned. Korzysta z metadanych prób, grafu lub osadzonego promptu, nazw plansz i zgodności z zatwierdzonymi referencjami. Sam opis wyglądu nie dowodzi tożsamości. Wzorzec i portret źródłowy pełnią różne role, nawet przy identycznym hashu.

Git przechowuje definicje, workflow oraz zatwierdzone referencje i kopie produkcyjne. PNG referencji i grafiki Approved korzystają z Git LFS. Robocze warianty, archiwum prób, indeksy i manifesty pozostają lokalne. Twórz ich kopie zapasowe razem, zachowując ścieżki.
