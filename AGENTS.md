# Pc Coop Game — specyfikacja projektu i instrukcje dla AI

> Dokument nadrzędny dla agenta programistycznego pracującego w repozytorium Unity.
> Etap projektu: koncepcja i przygotowanie pierwszego prototypu.
> Nazwa Pc Coop Game jest robocza. Założenia oznaczone jako propozycje można zmieniać za zgodą właściciela projektu.

## 1. Cel projektu

Tworzymy autorskie RPG 2D top-down 3/4 na Windows PC w stylistyce pixel art. Od jednej do czterech osób eksploruje lochy na jednym ekranie, każda z własnym padem.

Projekt realizujemy w podejściu AI-first: agent tworzy i modyfikuje kod, sceny, prefabrykaty, grafiki, animacje, dźwięki, testy i dokumentację. Właściciel projektu podejmuje decyzje kreatywne, zatwierdza istotne zmiany i testuje rzeczywistą rozgrywkę. Nie zakładaj, że AI może zastąpić test z fizycznymi kontrolerami.

## 2. Stack technologiczny

| Element | Technologia |
|---|---|
| Silnik | Unity 6 (6000.7.1f1 według ProjectVersion.txt) |
| Język | C# |
| Renderowanie | Universal Render Pipeline, 2D Renderer (szablon Universal 2D) |
| Mapy | Unity 2D Tilemap, Grid Rectangle |
| Sterowanie | Unity Input System |
| Kamera | Wspólna kamera ortograficzna; Cinemachine lub prosty własny kontroler |
| Pixel art | Pixel Perfect Camera, filtrowanie Point, ustawienia importu sprite'ów |
| Animacje | Sprite sheets, Animation Clips, Animator |
| Dane gry | ScriptableObjects dla definicji profesji, przedmiotów, przeciwników i umiejętności |
| Testy | Unity Test Framework — Edit Mode i Play Mode |
| Agent | OpenAI Codex w VS Code |
| Integracja edytora | Oficjalny Unity MCP, jeśli jest dostępny i skonfigurowany |
| Grafiki | PixelLab MCP, jeśli jest dostępny i skonfigurowany |
| Koncepcje i ilustracje | ComfyUI do portretów i emocji, opcjonalnie ImageGen do koncepcji |
| Audio | ChatGPT Sound lub uzgodnione oryginalne zasoby audio |
| Kontrola wersji | Git / GitHub |
| Platforma docelowa | Windows PC, wersja wykonywalna .exe |

Nie instaluj dodatkowych pakietów bez potrzeby. Przed zmianą zależności sprawdź wersję Unity, Packages/manifest.json oraz zgodność pakietu. Nie zmieniaj wersji edytora samodzielnie.

## 3. Wizja gry

- W średniowiecznym świecie fantasy w klimacie isekai jasne, przytulne miasta kontrastują z niebezpiecznymi lochami. Miasta, wioski i gildie mają stałe układy i powracających NPC.
- Gildia obsługuje zlecenia, rangi i próby profesji. Drużyna wspólnie przechodzi przez drzwi proceduralnie łączonych komnat i po walce z bossem wraca rozliczyć zlecenie. Dialogi fabularne mają formę visual novel.
- Każdy tworzy Nowicjusza i wybiera tylko broń. Późniejsze profesje to Wojownik, Mag i Łucznik. Specjalizacje opisuje [koncepcja gry](docs/GDD.md).
- MVP działa lokalnie bez podziału ekranu, sieci, serwera i kont. W M1 testuj wyłącznie czas rzeczywisty. Po próbie oceń również możliwość przejścia na tury.

## 4. Sterowanie i lokalny multiplayer

- Użyj PlayerInput oraz PlayerInputManager.
- Każdy dołączający gracz otrzymuje własną instancję prefabrykatu bohatera, indeks gracza i przypisany kontroler.
- Dołączanie: naciśnięcie wyznaczonego przycisku na nieprzypisanym padzie.
- Limit: 4 aktywnych graczy.
- Żaden pad nie może sterować jednocześnie innym bohaterem.
- Klawiatura i mysz mogą być opcjonalnym trybem gracza testowego.
- Uwzględnij dead zone analogów, odłączenie kontrolera, ponowne połączenie oraz jednoznaczną identyfikację graczy kolorem i numerem lub kształtem.
- W pierwszej sali kamera obejmuje całą walkę i wszystkich graczy. Ogranicz rozdzielanie się graczy do granic wspólnego obszaru rozgrywki.
- Nie używaj systemu sieciowego tylko po to, aby rozróżnić lokalnych graczy.

Proponowane mapowanie do przetestowania (układ Xbox):

| Wejście | Akcja |
|---|---|
| Lewy analog | Ruch względem ekranu |
| Prawy analog | Celowanie, jeśli mechanika tego wymaga |
| X | Atak podstawowy |
| B | Unik |
| A | Interakcja / potwierdzenie |
| Y | Umiejętność specjalna |
| Start | Dołączenie lub pauza, zależnie od kontekstu |

Najpierw skonfiguruj tylko akcje Join, Move, Attack oraz Pause. Pozostałe dodawaj podczas realizacji odpowiednich mechanik. Skróty opisuj za pomocą Input Actions, a nie sztywnych kodów przycisków.

## 5. Kierunek artystyczny

- Widać podłogę, fronty ścian i twarze. Krawędzie sal biegną poziomo i pionowo. Głębię tworzą rysunek i kolejność wyświetlania sprite’ów.
- Moonlighter służy wyłącznie jako odniesienie dla perspektywy, skali i czytelności pikseli. Projektuj własne postacie, potwory, lokacje i UI.
- Sprawdź kafle 16 × 16 px i klatkę 32 × 32 px przy 16 PPU. Kamera ortograficzna patrzy wprost na XY. Zacznij od 480 × 270 px, czyli 4× przy 1920 × 1080.
- Skalę oceń z czterema graczami. Dolny HUD pozostaw poza dostępną podłogą. Stosuj [zasady oznaczeń i czytelności](docs/ART_STYLE.md).
- Preferuj jeden zestaw zasad perspektywy, palety, konturów i oświetlenia dla wszystkich grafik.
- Na początek wystarczą cztery kierunki animacji lub grafiki zastępcze.
- Klatki animacji muszą mieć stabilne punkty odniesienia, np. pivot przy stopach.
- Używaj przezroczystych PNG, filtrowania Point, wyłącz mipmapy i wyłącz stratną kompresję.
- Rozdziel podłogę, ściany, obiekty przesłaniające postacie i dekoracje. Zweryfikuj kolejność renderowania względem pozycji Y/punktu stóp.
- Oświetlenie 2D URP: pochodnie, magiczne światło i światło otoczenia, z zachowaniem czytelności postaci.
- Na pierwszym etapie dopuszczalne są proste grafiki zastępcze, aby nie blokować programowania.

### ComfyUI dla Codexa

Do portretów VN, emocji, ilustracji, koncepcji i teł używaj lokalnego CLI według [COMFYUI.md](docs/COMFYUI.md). Przed generacją sprawdź status, models, queue i validate. Przestrzegaj limitu obrazów, nie zamieniaj modeli po cichu i nie wystawiaj serwera poza loopback. Przed generacją sprawdź istniejące zasoby postaci i jej zatwierdzone referencje. Każda grafika musi zostać automatycznie przypisana do postaci lub właściciela, kategorii i wersji przez [wspólny katalog assetów](docs/ASSET_ORGANIZATION.md). Nie pozostawiaj gotowych, rozpoznanych grafik w Generated i nie twórz alternatywnych struktur katalogów. Dopiero po akceptacji i kontroli licencji użyj promote oraz zaktualizuj rejestr. PixelLab pozostaje narzędziem do pixel artu, sprite’ów, animacji, wrogów i kafli.

### Stałość postaci (M0.AI.2)

Istniejące postacie generuj wyłącznie z zatwierdzoną referencją według [CHARACTER_CONSISTENCY.md](docs/CHARACTER_CONSISTENCY.md). Nie zmieniaj automatycznie wyglądu ani nie nadpisuj Master Reference. Dla mimiki preferuj maski i inpainting, dla scen adapter referencyjny. Każdy wariant zaczynaj od wzorca. Zachowuj definicje, wersje, sumy kontrolne i metadane. Nie importuj do Unity niezatwierdzonych wyników. Ocenę wizualną oddzielaj od testów technicznych.

### Pipeline generowania assetów

1. Ustal opis i parametry grafiki na podstawie kierunku artystycznego.
2. Wygeneruj oryginalny sprite, tileset albo sprite sheet za pomocą PixelLab MCP (gdy jest dostępny).
3. Zweryfikuj przezroczystość, rozdzielczość, perspektywę i spójność z istniejącymi assetami.
4. Zapisz pliki w odpowiednim katalogu Assets/_Game/Art/.
5. Skonfiguruj import, podział klatek, pivot, animacje i prefabrykat w Unity.
6. Sprawdź efekt na scenie. W razie potrzeby powtórz generację lub popraw konfigurację.
7. Udokumentuj źródło, warunki licencji, ewentualne koszty oraz użyte ustawienia.

Nie kopiuj rozpoznawalnych postaci, poziomów, grafik ani muzyki z istniejących gier. Używaj autorskiego stylu i zasobów o zweryfikowanym prawie do użycia. Nie uruchamiaj płatnych generacji bez uzgodnienia budżetu; w przypadku braku narzędzia MCP zaproponuj asset zastępczy i jasno poinformuj o ograniczeniu.

## 6. Architektura i organizacja projektu

Docelowa struktura katalogów (twórz je stopniowo, w miarę potrzeb):

```text
coop-game/
├── AGENTS.md
├── Assets/
│   └── _Game/
│       ├── Art/
│       │   ├── Characters/
│       │   ├── Enemies/
│       │   ├── Tilesets/
│       │   ├── Props/
│       │   ├── Items/
│       │   └── UI/
│       ├── Audio/
│       ├── Animations/
│       ├── Data/
│       ├── Prefabs/
│       ├── Scenes/
│       ├── Scripts/
│       │   ├── Core/
│       │   ├── Input/
│       │   ├── Player/
│       │   ├── Camera/
│       │   ├── Combat/
│       │   ├── Enemies/
│       │   ├── Dungeon/
│       │   ├── Inventory/
│       │   └── UI/
│       ├── Settings/
│       └── Tests/
│           ├── EditMode/
│           └── PlayMode/
├── Packages/
├── ProjectSettings/
└── docs/
    ├── GDD.md
    ├── MVP.md
    ├── ROADMAP.md
    ├── ARCHITECTURE.md
    ├── ART_STYLE.md
    ├── CONTROLS.md
    ├── ASSET_REGISTRY.md
    └── PROGRESS.md
```

Zasady architektury:

- Stosuj kompozycję komponentów Unity i odpowiedzialności o małym zakresie zamiast rozbudowanych hierarchii dziedziczenia.
- Rozdziel Input, Movement, Health, Combat, Inventory oraz zachowanie przeciwników, kiedy wymagają niezależnej logiki.
- Używaj ScriptableObjects jako definicji danych; oddziel je od stanu konkretnej sesji i postaci.
- Preferuj czytelne API komponentów, serializowane referencje oraz zdarzenia. Unikaj nadmiarowych singletonów, wyszukiwania obiektów w każdej klatce i przedwczesnego tworzenia abstrakcji.
- Ruch odbywa się bezpośrednio w XY. Ogranicz długość wejścia do 1 z zachowaniem siły analoga. Sprawdź osiem kierunków. Oddziel kolizję przy stopach od wymiarów klatki.
- Nazwy klas, plików, funkcji i zmiennych w języku angielskim. Dokumentacja projektu może być po polsku.
- Unity generuje pliki .meta; zachowuj je razem z odpowiadającymi assetami, nie regeneruj ich bez potrzeby i uwzględnij je w Git.
- Preferuj tworzenie i edycję scen/prefabrykatów przez Unity MCP albo dedykowane narzędzia Unity Editor, zamiast ręcznej modyfikacji złożonych plików YAML.
- Nie dodawaj do Git katalogów Library/, Temp/, Logs/, Obj/, UserSettings/ ani danych lokalnych i sekretów. Zachowaj istniejące reguły .gitignore i Git LFS.
- Nigdy nie zapisuj kluczy API ani tokenów MCP w repozytorium.

## 7. Roadmap

Stan zadań i kolejność prac określa [roadmapa](docs/ROADMAP.md). [MVP 0.1 „Próba gildii”](docs/MVP.md) precyzuje zakres, reguły treningowe i próby odbiorowe. M2–M6 wymagają wcześniejszej akceptacji M1 przez właściciela.

- **M0** — zachowaj ukończone M0.1 i M0.2. Pozostają import i skala, scena Prototype oraz kontrola kompilacji i Play Mode.
- **M1** — ręcznie przygotowana prostokątna sala z kolizjami, 1–4 Nowicjuszy z tymczasową bronią, ruch, kamera, znaczniki, HUD, atak, zdrowie, jeden wróg i build Windows.
- **M2** — po ocenie M1 dopracuj wybrany model walki, reakcje wrogów i czytelność ataków.
- **M3** — tworzenie Nowicjusza, broń, trzy profesje, współpraca i niezależny rozwój bohaterów.
- **M4** — stała gildia, NPC, zlecenie, generator wypraw, wspólne przejścia, boss i powrót.
- **M5** — statystyki, rangi, ekwipunek, specjalizacje, próby, zapis i dialogi visual novel.

**Nie rozpoczynaj rozbudowanych mechanik ani masowego generowania grafik, zanim M1 nie przejdzie testów.**

### M6 — dopracowanie i wydanie

- [ ] Główne menu, opcje, podstawy dostępności i samouczek.
- [ ] Oryginalna muzyka, efekty i ambient lochów.
- [ ] Testy wydajności z czterema graczami.
- [ ] Testy stabilności, rozłączenia kontrolerów i różnych rozdzielczości.
- [ ] Audyt źródeł i licencji assetów.
- [ ] Build Windows i instrukcja uruchomienia gry.

## 8. Kryteria akceptacji MVP (M1)

M1 można uznać za gotowy do akceptacji, gdy:

- [ ] Unity kompiluje projekt bez błędów.
- [ ] Scena prototypu uruchamia się bez wyjątków w konsoli podczas testowanego scenariusza.
- [ ] Można rozpocząć grę samotnie, a trzy kolejne osoby mogą dołączyć, korzystając z osobnych padów.
- [ ] Jeden kontroler nie steruje cudzą postacią.
- [ ] Wszyscy gracze poruszają się poprawnie względem ekranu, nie przyspieszają po skosie, nie przechodzą przez ściany i pozostają w widocznym obszarze rozgrywki.
- [ ] Działa atak, obrażenia oraz pokonanie prostego przeciwnika.
- [ ] Kamera nie przekracza dozwolonych granic, a drużyna pozostaje w kadrze poza HUD-em.
- [ ] Zatrzymanie lub odłączenie pada nie powoduje awarii; zachowanie jest jednoznaczne dla gracza.
- [ ] Testy automatyczne obejmują dostępną logikę (np. zdrowie, obrażenia, limit graczy), a wyniki są zapisane.
- [ ] Build Windows uruchamia się na komputerze docelowym, a fizyczny test czterech padów zostaje potwierdzony przez właściciela projektu.
- [ ] Cztery osoby jednocześnie odnajdują swoje postacie, widzą zapowiedź ataku mimo efektów i reagują padem. Przed M2 zapisz osobno wyniki symulacji i próby sprzętowej, obserwacje oraz rekomendację modelu walki.

## 9. Zasady współpracy z agentem AI

1. Przeczytaj AGENTS.md oraz dostępne dokumenty w docs/ przed rozpoczęciem zadania.
2. Sprawdź faktyczny stan repozytorium, wersję Unity, dostępne narzędzia oraz aktualne zmiany Git. Nie zakładaj, że którykolwiek etap został wykonany.
3. Przygotuj krótki plan dla aktualnego zadania. Realizuj jeden mierzalny fragment roadmapy naraz.
4. Korzystaj z Unity MCP do inspekcji i pracy w edytorze, jeśli narzędzie jest faktycznie dostępne. Nie deklaruj używania integracji, której nie ma.
5. Gdy integracja lub zasób jest niedostępny, zastosuj bezpieczne rozwiązanie zastępcze lub zapytaj o konfigurację, jeśli bez niego nie można kontynuować.
6. Szanuj prywatne zmiany użytkownika. Nie usuwaj istniejących assetów, scen ani plików bez uzasadnienia i zgody na istotną operację.
7. Po każdej zmianie uruchom odpowiednią weryfikację: kompilację, testy, scenę lub build, w zależności od zadania i dostępnego środowiska. Analizuj błędy i poprawiaj je przed rozpoczęciem kolejnych funkcji.
8. Nie oznaczaj testów jako zaliczone bez rzeczywistego uruchomienia. Jeśli nie możesz uruchomić Unity lub fizycznych padów, zapisz to jako nieweryfikowane i podaj instrukcję testu.
9. Nie rozszerzaj zakresu zadania samodzielnie. Pytaj o decyzje, które wpływają na kierunek artystyczny, mechaniki, budżet lub architekturę projektu.
10. Aktualizuj docs/PROGRESS.md: co wykonano, jakie pliki zmieniono, wyniki weryfikacji, znane ograniczenia i następny krok.
11. Po zakończeniu zadania przedstaw właścicielowi krótki raport po polsku, wraz z krokami do sprawdzenia rezultatu.
12. Nie publikuj projektu, nie wypychaj zmian do zdalnego repozytorium i nie wykonuj płatnych operacji bez polecenia właściciela.

## 10. Polecenie startowe na kolejną sesję

> Przeczytaj AGENTS.md i docs/, porównaj [dziennik](docs/PROGRESS.md) ze stanem Git i projektu. Wznów pierwszy nieukończony punkt z [roadmapy](docs/ROADMAP.md). Nie powtarzaj konfiguracji repozytorium. Sprawdź potrzebne integracje przy właściwym zadaniu. Zweryfikuj wynik i zaktualizuj dziennik.

## 11. Decyzje do późniejszego ustalenia

- Ostateczna nazwa gry i historia świata.
- Paleta, rozdzielczość sprite'ów i referencyjny styl po prototypie.
- Po M1 wybór między czasem rzeczywistym i turami, system celowania i poziom trudności.
- Zasady wspólnej kamery, śmierci, przywracania graczy i przyjaznego ognia.
- Niezależnie od tempa walki ustal skutki porażki i trwałość postępów.
- Progi rozwoju, zmiana gałęzi profesji i zatwierdzanie wyborów dialogowych w grupie.
- Liczba specjalizacji, przeciwników, biomów i bossów.
- Budżet generowania assetów i docelowa dystrybucja gry.

Zasada nadrzędna: najpierw działający, niewielki prototyp lokalnego co-op, potem rozbudowa oryginalnej gry.
