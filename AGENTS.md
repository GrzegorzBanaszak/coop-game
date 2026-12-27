# Pc Coop Game — specyfikacja projektu i instrukcje dla AI

> Dokument nadrzędny dla agenta programistycznego pracującego w repozytorium Unity.
> Etap projektu: koncepcja i przygotowanie pierwszego prototypu.
> Nazwa Pc Coop Game jest robocza. Założenia oznaczone jako propozycje można zmieniać za zgodą właściciela projektu.

## 1. Cel projektu

Stworzyć oryginalną grę PC typu izometryczny Action RPG / Dungeon Crawler w stylistyce pixel art, osadzoną w autorskim świecie średniowiecznego dark fantasy. Gra ma umożliwiać wspólną rozgrywkę 1–4 graczom na jednym komputerze i jednym ekranie, przede wszystkim z wykorzystaniem osobnych padów.

Projekt realizujemy w podejściu AI-first: agent tworzy i modyfikuje kod, sceny, prefabrykaty, grafiki, animacje, dźwięki, testy i dokumentację. Właściciel projektu podejmuje decyzje kreatywne, zatwierdza istotne zmiany i testuje rzeczywistą rozgrywkę. Nie zakładaj, że AI może zastąpić test z fizycznymi kontrolerami.

## 2. Stack technologiczny

| Element | Technologia |
|---|---|
| Silnik | Unity 6 LTS (dokładną wersję ustalić na podstawie zainstalowanego edytora) |
| Język | C# |
| Renderowanie | Universal Render Pipeline, 2D Renderer (szablon Universal 2D) |
| Mapy | Unity 2D Isometric Tilemap |
| Sterowanie | Unity Input System |
| Kamera | Wspólna kamera ortograficzna; Cinemachine lub prosty własny kontroler |
| Pixel art | Pixel Perfect Camera, filtrowanie Point, ustawienia importu sprite'ów |
| Animacje | Sprite sheets, Animation Clips, Animator |
| Dane gry | ScriptableObjects dla definicji klas, przedmiotów, przeciwników i umiejętności |
| Testy | Unity Test Framework — Edit Mode i Play Mode |
| Agent | OpenAI Codex w VS Code |
| Integracja edytora | Oficjalny Unity MCP, jeśli jest dostępny i skonfigurowany |
| Grafiki | PixelLab MCP, jeśli jest dostępny i skonfigurowany |
| Koncepcje i ilustracje | ImageGen lub uzgodniony generator grafiki |
| Audio | ChatGPT Sound lub uzgodnione oryginalne zasoby audio |
| Kontrola wersji | Git / GitHub |
| Platforma docelowa | Windows PC, wersja wykonywalna .exe |

Nie instaluj dodatkowych pakietów bez potrzeby. Przed zmianą zależności sprawdź wersję Unity, Packages/manifest.json oraz zgodność pakietu. Nie zmieniaj wersji edytora samodzielnie.

## 3. Wizja gry

- Gatunek: Action RPG / Dungeon Crawler, walka w czasie rzeczywistym.
- Widok: izometryczne 2D (nie 3D stylizowane na pixel art).
- Setting: podziemia zamków, krypty, ruiny, mroczne korytarze, magia i potwory.
- Tryb: lokalny couch co-op dla maksymalnie czterech graczy; również możliwość gry solo.
- Jeden współdzielony ekran, bez split-screen w MVP.
- Brak sieciowego multiplayera, serwera i kont użytkowników w MVP.
- Nacisk na czytelną walkę, współpracę, eksplorację i różnorodność bohaterów.
- Przykładowa pętla rozgrywki: wybór bohatera → wejście do lochu → eksploracja → walka → nagroda → kolejna komnata → boss.
- Proponowane klasy na dalszych etapach: wojownik, mag, łucznik, łotrzyk. Nie są jeszcze zatwierdzonymi klasami docelowymi.

## 4. Sterowanie i lokalny multiplayer

- Użyj PlayerInput oraz PlayerInputManager.
- Każdy dołączający gracz otrzymuje własną instancję prefabrykatu bohatera, indeks gracza i przypisany kontroler.
- Dołączanie: naciśnięcie wyznaczonego przycisku na nieprzypisanym padzie.
- Limit: 4 aktywnych graczy.
- Żaden pad nie może sterować jednocześnie innym bohaterem.
- Klawiatura i mysz mogą być opcjonalnym trybem gracza testowego.
- Uwzględnij dead zone analogów, odłączenie kontrolera, ponowne połączenie oraz jednoznaczną identyfikację graczy (np. kolor nad bohaterem).
- Wspólna kamera śledzi grupę, utrzymując wszystkich aktywnych graczy w kadrze. Ogranicz rozdzielanie się graczy do granic wspólnego obszaru rozgrywki.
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

- Oryginalny średniowieczny dark fantasy pixel art.
- Proporcje kafelków: 2:1, proponowany rozmiar 64 × 32 px.
- Proponowany rozmiar bazowy klatki bohatera: 64 × 64 px; zmień go, jeżeli animacje tego wymagają.
- Proponowana rozdzielczość bazowa: 640 × 360 px (16:9). Zweryfikuj czytelność czterech graczy i HUD w prototypie; nie traktuj jej jako sztywnego wymagania.
- Zachowaj spójny Pixels Per Unit. Dla kafelków o szerokości 64 px zacznij od 64 PPU i zweryfikuj skalę siatki.
- Preferuj jeden zestaw zasad perspektywy, palety, konturów i oświetlenia dla wszystkich grafik.
- Postacie docelowo posiadają 8 kierunków animacji; na prototypie można użyć uproszczonej reprezentacji.
- Klatki animacji muszą mieć stabilne punkty odniesienia, np. pivot przy stopach.
- Używaj przezroczystych PNG, filtrowania Point, wyłącz mipmapy i unikaj kompresji powodującej artefakty na małych sprite'ach.
- Rozdziel podłogę, ściany, obiekty przesłaniające postacie i dekoracje. Zweryfikuj kolejność renderowania względem pozycji Y/punktu stóp.
- Oświetlenie 2D URP: pochodnie, magiczne światło i światło otoczenia, z zachowaniem czytelności postaci.
- Na pierwszym etapie dopuszczalne są proste grafiki zastępcze, aby nie blokować programowania.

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
PcCoopGame/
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
    ├── ROADMAP.md
    ├── GDD.md
    ├── ARCHITECTURE.md
    ├── ART_STYLE.md
    ├── ASSET_SOURCES.md
    └── STATUS.md
```

Zasady architektury:

- Stosuj kompozycję komponentów Unity i odpowiedzialności o małym zakresie zamiast rozbudowanych hierarchii dziedziczenia.
- Rozdziel Input, Movement, Health, Combat, Inventory oraz zachowanie przeciwników, kiedy wymagają niezależnej logiki.
- Używaj ScriptableObjects jako definicji danych; oddziel je od stanu konkretnej sesji i postaci.
- Preferuj czytelne API komponentów, serializowane referencje oraz zdarzenia. Unikaj nadmiarowych singletonów, wyszukiwania obiektów w każdej klatce i przedwczesnego tworzenia abstrakcji.
- Ruch w świecie 2D i sortowanie sprite'ów projektuj niezależnie od izometrycznego wyglądu.
- Nazwy klas, plików, funkcji i zmiennych w języku angielskim. Dokumentacja projektu może być po polsku.
- Unity generuje pliki .meta; zachowuj je razem z odpowiadającymi assetami, nie regeneruj ich bez potrzeby i uwzględnij je w Git.
- Preferuj tworzenie i edycję scen/prefabrykatów przez Unity MCP albo dedykowane narzędzia Unity Editor, zamiast ręcznej modyfikacji złożonych plików YAML.
- Nie dodawaj do Git katalogów Library/, Temp/, Logs/, Obj/, UserSettings/ ani danych lokalnych i sekretów. Dobierz .gitignore dla Unity. Ustal użycie Git LFS dla dużych plików binarnych.
- Nigdy nie zapisuj kluczy API ani tokenów MCP w repozytorium.

## 7. Roadmap

### M0 — konfiguracja projektu

- [ ] Sprawdzenie zainstalowanej wersji Unity 6 LTS i pakietów.
- [ ] Utworzenie projektu Universal 2D lub analiza istniejącego projektu.
- [ ] Weryfikacja dostępności Unity MCP oraz PixelLab MCP.
- [ ] Konfiguracja Git, .gitignore i katalogów roboczych.
- [ ] Utworzenie dokumentacji technicznej, sceny prototypu i konwencji importu grafik.
- [ ] Uruchomienie Unity i potwierdzenie braku błędów kompilacji.

### M1 — prototyp techniczny (pierwszy grywalny cel)

- [ ] Jedno proste izometryczne pomieszczenie z podłogą, ścianami i kolizjami.
- [ ] Prefabrykat bohatera, ruch i podstawowe animacje lub placeholder.
- [ ] Obsługa dołączania 1–4 graczy z niezależnymi padami.
- [ ] Wspólna kamera, granice obszaru rozgrywki i oznaczenia graczy.
- [ ] Podstawowy atak, zdrowie postaci i jeden prosty przeciwnik.
- [ ] Wykonanie builda Windows i test rzeczywistymi padami.

**Nie rozpoczynaj rozbudowanych mechanik ani masowego generowania grafik, zanim M1 nie przejdzie testów.**

### M2 — walka i przeciwnicy

- [ ] Atak wręcz, hitboxy, obrażenia, cooldowny i reakcja na trafienie.
- [ ] Unik i zasady śmierci bohatera.
- [ ] AI przeciwnika: bezczynność, wykrycie, podążanie, atak, śmierć.
- [ ] Czytelne efekty i animacje walki.
- [ ] Pierwsze testy komfortu lokalnego co-op.

### M3 — klasy i współpraca

- [ ] Prototypy klas oraz ich podstawowe umiejętności.
- [ ] System wyboru bohatera i role w drużynie.
- [ ] Mechaniki współpracy (np. wspólne przejścia, wspieranie sojuszników).
- [ ] Zasady przywracania pokonanego gracza i przyjaznego ognia do ustalenia.

### M4 — lochy i eksploracja

- [ ] Gotowe moduły komnat, drzwi i korytarzy.
- [ ] Proceduralny generator dozwolonego układu pomieszczeń z deterministycznym seedem.
- [ ] Weryfikacja osiągalności komnat, kolizji i punktów spawnu.
- [ ] Skrzynie, pułapki, nagrody i pierwszy boss.

### M5 — rozwój RPG

- [ ] Przedmioty, ekwipunek, łup i statystyki.
- [ ] Prototyp postępu bohatera, ulepszeń i zapisywania postępów.
- [ ] Integracja interfejsu graczy z kontrolerami.
- [ ] Balans rozgrywki dla 1–4 graczy.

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
- [ ] Wszyscy gracze poruszają się poprawnie względem ekranu, nie przechodzą przez ściany i pozostają w widocznym obszarze rozgrywki.
- [ ] Działa atak, obrażenia oraz pokonanie prostego przeciwnika.
- [ ] Kamera nie przekracza dozwolonych granic, a drużyna pozostaje w kadrze.
- [ ] Zatrzymanie lub odłączenie pada nie powoduje awarii; zachowanie jest jednoznaczne dla gracza.
- [ ] Testy automatyczne obejmują dostępną logikę (np. zdrowie, obrażenia, limit graczy), a wyniki są zapisane.
- [ ] Build Windows uruchamia się na komputerze docelowym, a fizyczny test czterech padów zostaje potwierdzony przez właściciela projektu.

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
10. Aktualizuj docs/STATUS.md: co wykonano, jakie pliki zmieniono, wyniki weryfikacji, znane ograniczenia i następny krok.
11. Po zakończeniu zadania przedstaw właścicielowi krótki raport po polsku, wraz z krokami do sprawdzenia rezultatu.
12. Nie publikuj projektu, nie wypychaj zmian do zdalnego repozytorium i nie wykonuj płatnych operacji bez polecenia właściciela.

## 10. Pierwsze polecenie do wykonania przez Codex

> Przeczytaj ten dokument i przeanalizuj bieżący katalog projektu. Sprawdź, czy istnieje projekt Unity, jego wersję, stan Git oraz dostępne integracje Unity MCP i PixelLab MCP. Jeżeli projekt jeszcze nie istnieje, przygotuj kroki jego utworzenia i zapytaj o brakujące informacje tylko wtedy, gdy są konieczne. Zaproponuj plan M0–M1 z małymi, testowalnymi zadaniami. Następnie rozpocznij M0, o ile środowisko jest gotowe. Nie generuj finalnej grafiki i nie implementuj kolejnych mechanik przed weryfikacją fundamentu.

## 11. Decyzje do późniejszego ustalenia

- Ostateczna nazwa gry i historia świata.
- Paleta, rozdzielczość sprite'ów i referencyjny styl po prototypie.
- Tempo walki, system celowania i poziom trudności.
- Zasady wspólnej kamery, śmierci, przywracania graczy i przyjaznego ognia.
- Kampania, roguelite czy osobne wyprawy; trwałość postępów.
- Liczba klas, przeciwników, biomów i bossów.
- Budżet generowania assetów i docelowa dystrybucja gry.

Zasada nadrzędna: najpierw działający, niewielki prototyp lokalnego co-op, potem rozbudowa oryginalnej gry.
