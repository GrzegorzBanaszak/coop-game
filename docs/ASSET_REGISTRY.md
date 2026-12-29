# Rejestr zasobów

## Odniesienie stylistyczne

Moonlighter służy do oceny perspektywy, skali i czytelności pikseli. Wszystkie postacie, potwory, lokacje i elementy UI projektujemy samodzielnie.

## Planowane narzędzia

PixelLab może posłużyć do sprite’ów i kafli, a ComfyUI do portretów i wariantów emocji. Dostępność integracji sprawdź przy odpowiednim zadaniu. Przed płatną generacją uzgodnij budżet.

## Pozyskane zasoby

Tymczasowe kafle [sali MVP](MVP.md) powstały lokalnie w Unity bez PixelLab i zewnętrznych grafik. Każdemu PNG odpowiada Tile o tej samej nazwie w pliku .asset.

## Identyfikatory

| Klucz lokalny | Typ i nazwa | Źródło | ID zasobu PixelLab | ID postaci bazowej | ID zadania | Ścieżka w Assets | GUID z .meta |
|---|---|---|---|---|---|---|---|
| TrainingFloorA | Kafel podłogi | Unity Texture2D | — | — | — | _Game/Art/Tilesets/TrainingFloorA.png | 18f8ee2a47613fb41960e17e91291475 |
| TrainingFloorB | Kafel podłogi | Unity Texture2D | — | — | — | _Game/Art/Tilesets/TrainingFloorB.png | 036cf07ceb87dbd4797e58404c300c70 |
| TrainingWall | Kafel ściany | Unity Texture2D | — | — | — | _Game/Art/Tilesets/TrainingWall.png | d34b46df795632c4eabb554453b30492 |

## Pochodzenie i odbiór

| Klucz lokalny | Data | Model i opis generacji | Rozmiar, kierunki, klatki | PPU i pivot | Licencja lub link do warunków | Koszt i jednostka | Wynik kontroli |
|---|---|---|---|---|---|---|---|
| TrainingFloorA | 2026-12-29 | C#, wzór kamienia, seed 1 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |
| TrainingFloorB | 2026-12-29 | C#, wzór kamienia, seed 2 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |
| TrainingWall | 2026-12-29 | C#, wzór kamienia, seed 3 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |

Połącz oba wpisy tym samym kluczem lokalnym. Dla animacji lub wariantu zachowaj odniesienie do postaci bazowej. ID zadania służy do śledzenia generacji. Po ukończeniu zapisz osobno ID zwróconego zasobu. Jeśli pole nie dotyczy wpisu, wstaw kreskę. Brak potwierdzonej licencji oznacz jako wymagający weryfikacji.

Przed użyciem sprawdź [wytyczne graficzne](ART_STYLE.md). Nie wpisuj tokenów, kluczy API ani tymczasowych adresów z podpisem.
