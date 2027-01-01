# Rejestr zasobów

## M3.A · PixelLab w walce testowej

Istniejące zasoby z konta właściciela, pobrane przez PixelLab Workbench. Zakres obejmuje test w scenie Prototype. Koszt pobrania 0. Akceptacja wizualna i weryfikacja licencji przed wydaniem pozostają otwarte.

| Arkusz w Assets/_Game/Art/CombatTest/Resources/CombatTest | ID stanu PixelLab | Komórka | Zawartość |
|---|---|---|---|
| Novice.png | b143ae4b-9cea-45ca-bec4-c6bfdd685d73 | 84 × 84 | Nowicjusz z mieczem, postój, chód, bieg, atak |
| NoviceF.png | 5dfbf790-9671-4888-81d7-c7cceff9071f | 88 × 88 | Nowicjuszka z mieczem, postój, chód, bieg, atak |
| Slime.png | e72692f1-f076-4703-a17f-2926e7c6e37e | 64 × 64 | Postój, ruch, trafienie, atak, śmierć od przodu |

Każda grupa zajmuje osiem wierszy od S przez SE do SW. Postój zajmuje pierwszą kolumnę, cykle po dziewięć klatek. Śmierć zajmuje ostatni wiersz Slime’a. Zachowano piksele i przezroczystość eksportu. Większe komórki mieszczą broń. CombatSheet wyświetla 32 piksele źródłowe na jednostkę świata, czyli 16 pikseli ekranu bazowego. Import Point, bez mipmap i kompresji.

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
| Guard | Strażnik | Unity Texture2D | — | — | — | _Game/Art/Characters/Guard.png | 272d954264649054ea8db60cb3717d38 |
| Novice | Nowicjusz | Unity Texture2D | — | — | — | _Game/Art/Characters/Novice.png | b1a3f055c4c25b8469ecc48e8b742b2a |
| ShortSword | Krótki miecz | Unity Texture2D | — | — | — | _Game/Art/Characters/ShortSword.png | 731470fa30916c24fa1edc71094ae68f |

## Pochodzenie i odbiór

| Klucz lokalny | Data | Model i opis generacji | Rozmiar, kierunki, klatki | PPU i pivot | Licencja lub link do warunków | Koszt i jednostka | Wynik kontroli |
|---|---|---|---|---|---|---|---|
| TrainingFloorA | 2026-12-29 | C#, wzór kamienia, seed 1 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |
| TrainingFloorB | 2026-12-29 | C#, wzór kamienia, seed 2 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |
| TrainingWall | 2026-12-29 | C#, wzór kamienia, seed 3 | 16 × 16 px | 16, środek | Własny wzór projektu | 0 zł | Widoczny w Prototype |
| Guard | 2026-12-29 | C#, ręczna siatka pikseli | 32 × 32 px, 1 klatka | 16, środek | Własny wzór projektu | 0 zł | Placeholder M1, Point, RGBA, bez mipmap i kompresji |
| Novice | 2026-12-29 | C#, ręczna siatka pikseli | 32 × 32 px, 1 klatka | 16, środek | Własny wzór projektu | 0 zł | Placeholder M1, Point, RGBA, bez mipmap i kompresji |
| ShortSword | 2026-12-29 | C#, ręczna siatka pikseli | 32 × 32 px, 1 klatka | 16, środek | Własny wzór projektu | 0 zł | Placeholder M1, Point, RGBA, bez mipmap i kompresji |

Połącz oba wpisy tym samym kluczem lokalnym. Dla animacji lub wariantu zachowaj odniesienie do postaci bazowej. ID zadania służy do śledzenia generacji. Po ukończeniu zapisz osobno ID zwróconego zasobu. Jeśli pole nie dotyczy wpisu, wstaw kreskę. Brak potwierdzonej licencji oznacz jako wymagający weryfikacji.

Przed użyciem sprawdź [wytyczne graficzne](ART_STYLE.md). Nie wpisuj tokenów, kluczy API ani tymczasowych adresów z podpisem.
