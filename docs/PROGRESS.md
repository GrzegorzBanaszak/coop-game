# Stan projektu

## M3.A · Ostrość postaci i kierunek ruchu

Unity 6000.7.1f1. Po kompilacji uruchomiono Edit Mode i Play Mode. Wynik 65/65, zero pominiętych testów, błędów i ostrzeżeń w konsoli. Kierunki sprawdzono na wirtualnym padzie.

W Prototype kamera używa 32 PPU oraz 960 × 540. Kafle zachowują 16 PPU i pole widzenia sali. TrainingFrame i TrainingHud dopasowują kadr w oknach mniejszych od rozdzielczości odniesienia lub o nieparzystych wymiarach. Coop.Runtime korzysta z zainstalowanego modułu URP 2D. Przy 1920 × 1080 zmierzono 64 piksele ekranu na jednostkę świata. Przy 900 × 506 kamera pokazała salę i HUD przy około 30 pikselach na jednostkę. Przy takiej skali drobne elementy mogą tracić część pikseli.

FighterView wybiera chód, bieg i unik według prędkości Rigidbody2D. Postój zachowuje kierunek celowania, a zamach kierunek rozpoczęcia ataku. W PlayerTests dodano próbę ośmiu kierunków chodu i biegu przy stałym celowaniu w lewo. CameraTests sprawdza zmianę rozmiaru okna i powrót do pełnej skali.

Do sprawdzenia na padzie w Prototype użyj lewego drążka do ruchu i prawego do celowania w przeciwną stronę. Puść lewy drążek i wykonaj atak RT/R2. Oceń czytelność obu postaci również przy skosach i uniku.

## M3.A · Nowicjusz, Nowicjuszka i Slime w walce

Unity 6000.7.1f1 skompilowało skrypty. Edit Mode i Play Mode przeszły łącznie 63/63 testy po korekcie HUD. Konsola wykazała 0 błędów i 0 ostrzeżeń.

Otwórz [Prototype](../Assets/_Game/Scenes/Prototype.unity) i włącz Play. Menu/Options dołącza gracza. P1 i P3 zaczynają jako Nowicjusz, P2 i P4 jako Nowicjuszka. W lobby Y/△ zmienia wygląd na przypisanym padzie. A/× rozpoczyna rundę ze Slime’em. Lewy drążek steruje ruchem, prawy kierunkiem ataku. RT/R2 uruchamia cięcie. Po wygranej A/× rozpoczyna następną rundę.

Arkusze z [rejestru](ASSET_REGISTRY.md) obsługują osiem kierunków. CombatSheet wybiera klatki i kotwice, FighterView obsługuje ruch, cięcie i animacje Slime’a. TrainingCombat udostępnia czas zamachu. LocalParty i Training.inputactions obsługują wybór wyglądu. TrainingHud wyświetla nazwę Slime i oznaczenia graczy. PlayerTests sprawdza wybór wyglądu dwoma padami, śmierć Slime’a i restart.

Próba Play Mode z czterema wirtualnymi padami objęła start rundy i atak obszarowy. Po ocenie obrazu podniesiono znaczniki o 5 px bazowych. Slime korzysta z zachowania strażnika i jednej animacji śmierci od przodu. Unik wykorzystuje bieg. Do oceny przez właściciela pozostają perspektywa Slime’a względem bohaterów, skala mieczy oraz czytelność walki na czterech fizycznych padach.

## 2026-12-29 — M2.6 · odbiór techniczny

M2CaptureTests i TrainingHud sprawdzają celowanie i wymianę urządzenia Xbox na PlayStation w P2. Edit Mode 18/18, Play Mode 41/41, 128 pomiarów obejmujących 1–4 graczy. Build build_9231aa5a2b6f w Builds/M2/Windows/CoopGame.exe uruchomiono na D3D12 i D3D11. Oba starty zakończyły się kodem 0. D3D12 raportuje dwa zasoby po 4096 B przy zamknięciu. Edytor po regresji zgłaszał 0 błędów i ostrzeżeń. [Raport, logi i checklista](M2_RESULTS.md).

Następny krok to odbiór M2.6 na czterech fizycznych padach, ocena swobodnej walki i decyzja właściciela. Prace kończą się na M2.

## 2026-12-29 — M2.5

GuardAttack, Prototype, BalanceTrials, CombatTests i TwinStickTests. Wybrano 0,70 s zapowiedzi, 0,12 s kontaktu i 1,08 s przerwy po porównaniu 128 scenariuszy. Regresja 58/58. [Raport](M2_RESULTS.md). Kolejna próba M2.6.

## 2026-12-29 — M2.B

GuardAttack, GuardDecisionTests i TrainingCombat w M2.3 uzyskały 43/43. M2.B obejmuje SkillDefinition, SkillState, Novice, TrainingCombat, Health, TwinStickTests i SkillTests. Regresja 53/53. [Raport](M2_RESULTS.md).

# Stan projektu

## 2026-12-29 — M2.A

Training.inputactions, Novice, TrainingCombat, GuardAttack, FighterView, LocalParty i TrainingHud obsługują celowanie, osłonę i nowy układ. CombatTests, PlayerTests i TwinStickTests po migracji 35/35 PASS. [Wyniki M2](M2_RESULTS.md). Kolejny krok M2.3.

## 2026-12-29 — M2.2 · Unik kierunkowy

Najpierw powtórzono próbę zwykłego odejścia podczas zapowiedzi z trzema wirtualnymi padami, PASS 1/1. W Training.inputactions, Novice, TrainingCombat, LocalParty i TrainingHud dodano B w walce według [sterowania](CONTROLS.md). Unik trwa 0,2 s i pokonuje 1,8 pola przy wolnej drodze. Odnowienie od startu 0,8 s. Przy neutralnej gałce postać korzysta z ostatniego kierunku. W strefie nadal traci HP. Pauza i utrata pada zatrzymują unik, ponowienie czyści ruch, odnowienie i wejścia.

CombatTests, pierwsze uruchomienie 26/27. Poprawiono oczekiwane HP strażnika dla dwóch osób z 12 na 18. Kompilacja PASS, Edit Mode i Play Mode 27/27, konsola 0 błędów i ostrzeżeń. Sprawdzono wyjście i pozostanie w kole, granice narożnika, skos, powtórzenie B, konflikt z X, dwa niezależne pady, pauzę, rozłączenie, wznowienie i restart. Próba fizyczna nowego B pozostaje do sprawdzenia. Plan i roadmapa obejmują M2.0–M2.2. Kolejna sesja od M2.3 w Prototype. Punktem wyjścia jest GuardAttack z promieniem 2, zapowiedzią 1 s i aktywnością 0,12 s. Wykorzystaj CombatTests do sprawdzenia zamiany miejsc podczas zapowiedzi.

## 2026-12-29 — M2.1 · Przewidywalne trafienia

TrainingCombat zapamiętuje przy X kierunek i zasięg półkola 1,5 pola. Środek podąża za graczem. Przygotowanie 0,06 s, aktywność 0,10 s, powrót do gotowości po 0,45 s od początku. FighterView zachowuje kierunek zamachu. GuardAttack zachowuje sekundową zapowiedź i 1,2 s od uderzenia do gotowości, w tym 0,12 s aktywności. Jeden cel Health otrzymuje najwyżej 1 obrażenie na zamach. Zwycięstwo ma pierwszeństwo przy równoczesnym nokaucie.

Pierwsza próba 22/24. Poprawiono odliczanie przerwy od otwarcia ciosu oraz pozycję celu podczas testu pudła. Unity 6000.7.1f1, kompilacja PASS, Edit Mode i Play Mode 24/24, konsola 0 błędów i ostrzeżeń. CombatTests sprawdza oba brzegi zasięgu, plecy, obrót, dwa collidery, kolejne kroki, ponowienie, kilku graczy i wspólny ostatni cios. Zaktualizowano plan i roadmapę. Następny krok M2.2.

## 2026-12-29 — M2.0 · Weryfikacja M1

Właściciel potwierdził ukończenie M1 i wybrał czas rzeczywisty z unikiem B. Cała czwórka odnajdywała postacie, widziała zapowiedź i zdążyła reagować. Pozostajemy przy tym tempie, bo umożliwiło reakcję całej grupie. Brak zgłoszonych trudności ze sterowaniem, kadrem i efektami. [Historyczna symulacja](M1_RESULTS.md) obejmowała 1–4 wirtualne pady. Osobno po porażce pozostaje ponowienie z tym samym składem i pełnym HP. Brak indywidualnej oceny konsekwencji przez graczy.

Unity 6000.7.1f1, przed zmianami 21/22. MissCostsCooldownAndFinalBlowsResolveTogether zawiódł na zapowiedzi, osobno przeszedł, a po wcześniejszym zatrzymaniu automatycznych kroków zawiódł na wyniku. W CombatTests.cs ustawiono stan przed ręcznymi krokami po synchronizacji fizyki. Po poprawce kompilacja PASS, Edit Mode i Play Mode razem 22/22, konsola 0 błędów i ostrzeżeń. Zaktualizowano ROADMAP.md i M2_PLAN.md. Następny krok M2.1.

## 2026-12-29 — M1.5 · Oczekuje na graczy i akceptację

[Wyniki i checklista](M1_RESULTS.md) obejmują Unity 6000.7.1f1, kod 3c66fa8, scenę Prototype, build Windows x64 `Builds/M1/CoopGame.exe`, Edit Mode 10/10, Play Mode 12/12 i końcową konsolę bez błędów ani ostrzeżeń. Poza edytorem sprawdzono lobby DX12 i DX11. Komunikaty o buforach przy zamykaniu odtworzyła również kontrolna SampleScene. Automatyczne zmiany ustawień renderowania z buildu wycofano. W Build Settings Prototype jest pierwsza.

Symulacja objęła 1–4 graczy. Cztery osoby i fizyczne pady czekają na próbę. Do uzupełnienia w raporcie pozostają obserwacje P1–P4, rozłączenia, skutki porażki, rekomendacja tempa walki oraz decyzja właściciela. Następny krok to próba sprzętowa M1.5.

## 2026-12-29 — M1.4 · Walka strażnika

TrainingCombat rozstrzyga ciosy w jednym kroku fizyki. GuardAttack wybiera najbliższego żyjącego gracza i sprawdza promień w chwili uderzenia. Health należy do instancji. Ponowienie przywraca HP, starty i czasy ataków, a skład zostaje.

Zaliczono 6 przypadków HealthTests w Edit Mode i 5 scenariuszy CombatTests w Play Mode. Zwycięstwo solo i w czwórkę sprawdzono przy ustawionych pozycjach startowych do ataku. Próba trzech graczy objęła unik i restart z wymuszonym zakończeniem rund. Pauza przez 2 s zachowała zapowiedź. Porażka i ostatni cios obu stron mają pokrycie w testach. Następny punkt to M1.5.

## 2026-12-29 — M1.3 · Kamera i HUD

TrainingFrame i TrainingHud na Main Camera utrzymują salę oraz dolny pas o wysokości 32 px w skali bazowej. Znaczniki P1–P4 rozchodzą się przy nałożeniu i ustępują miejsca strażnikowi. CameraTests w Play Mode zaliczony dla czterech narożników, wspólnego środka i zapowiedzi przy dolnej prawej ścianie. Rendery 480 × 270 i 1920 × 1080 dały skalę 1× i 4×, zapas nad HUD-em 7 i 28 px. Zrzut z czterema symulowanymi padami w Logs/M1-team.png. Przy nieparzystym podglądzie edytor wyświetla komunikat Pixel Perfect Camera. Następny punkt odbioru to M1.4.

## 2026-12-29 — M1.2 · Drużyna lokalna i integracja Prototype

Scena startowa Prototype korzysta z Training.inputactions, PlayerInputManager, prefabrykatu Nowicjusza, czterech punktów startowych i dotychczasowych ścian M1.1. Powiązane komponenty sesji, HUD-u i walki zapisano razem z referencjami sceny. Tymczasowe PNG opisuje [rejestr](ASSET_REGISTRY.md). [Sterowanie](CONTROLS.md) obejmuje także lobby, pauzę i wymianę pada.

Unity 6000.7.1f1. Cztery przypadki ruchu w Edit Mode oraz sześć prób graczy w Play Mode zaliczone. Wirtualne pady zachowały rozdział wejść przy przecinaniu dróg, utracie P2, powrocie i wymianie urządzenia. Nowicjusz przeszedł próbę czterech ścian i narożników. Następny punkt odbioru to M1.3.

## 2026-12-29 — M0.AI.4 · Profile Anima

Rozszerzono Tools/AssetGenerator, dodano AI/ComfyUI/profiles.json i osobny eksperyment AI/Benchmarks/Anima/20261229-153119. Zaktualizowano COMFYUI i ROADMAP. [Raport](MODEL_BENCHMARK.md) opisuje 9 wyników i przerwaną próbę bez PNG, brak części pomiarów portretów oraz ograniczenia testów Face Detailer i inpaintingu.

29 testów offline zaliczonych, walidacja 9 grafów i 3 grafów mimiki, katalog bez uszkodzonych wpisów. Modele już lokalne, SHA-256 zgodne. Bez zmiany domyślnych wag, importu, modyfikacji scen i mechanik. Unity MCP nie wykrył instancji projektu. Bez nowej kompilacji i Play Mode. Następne M1.2.

## 2026-12-29 — M0.AI.3 · Organizacja grafik

AssetGenerator zapisuje wersjonowane pary grafika + JSON, obsługuje indeksy, statusy, migrację i cofanie. Zmieniono CLI, odczyt prób i plansz, testy, reguły Git/LFS, AGENTS, ROADMAP, COMFYUI, CHARACTER_CONSISTENCY i README. Dodano [opis organizacji](ASSET_ORGANIZATION.md). Zatwierdzony master Eleny objęto LFS bez zmiany zawartości.

Dry-run `AI/.migrations/7d036ed9a43a4a1aad2776f98765adac.json`. Manifest wykonania `AI/.migrations/32d9c8e245be427abe64170f1cd5d529.json`. Z 12 PNG powstało 10 odrębnych grafik, bez nierozpoznanych. Dwie dodatkowe kopie tej samej maski zastąpiły wskazania do wspólnego pliku. Zgodność SHA-256 dla 39/39 źródeł łącznie z 27 oryginalnymi JSON. Ponowienie znalazło 0 plików. Odczyt wszystkich 6 prób M0.AI.2 i walidacja katalogu działają. Cofanie sprawdzono na danych testowych.

27 testów offline zaliczonych, w tym zapis współbieżny. Unity MCP bez błędów kompilacji i konsoli. Bez nowej inferencji, importu do Assets i Play Mode. Lokalna historia i robocze pliki wymagają osobnej kopii zapasowej. Następne pozostaje M1.2.

## 2026-12-29 — M0.AI.2 · Spójność postaci

Rozszerzono Tools/AssetGenerator, AI/Characters/elena.json, AI/ComfyUI, .gitignore, AGENTS.md, ROADMAP.md i COMFYUI.md. Dodano [instrukcję](CHARACTER_CONSISTENCY.md) i [README CLI](../Tools/AssetGenerator/README.md). Poza repozytorium zainstalowano oficjalny Anima Base v1.0, adapter V2 r64 i węzeł ArcAnima 0.2.0. SHA-256 obu pobranych wag zgodne z Hugging Face. Serwer udostępnił cztery węzły adaptera. Wzorzec v1 użytkownika pozostał bez zmian.

**Technika.** 18/18 testów offline, 6/6 konfiguracji zwalidowanych i wygenerowanych sekwencyjnie w batch 1. Wszystkie PNG mają 1024 × 1536. Powtórnie zwalidowano zapisane plany sceny i ekspresji bez dodatkowej inferencji. Szczyt próbek zajętości całej karty wyniósł 11 450 MiB. Unity MCP nie zgłosiło błędów kompilacji ani konsoli. Nie modyfikowano Assets. Nie uruchamiano Play Mode, treningu ani dodatkowych ujęć. Sprawdzono strukturę połączeń grafu edytora, bez ręcznego otwierania UI. Alfa sprawdzona syntetycznie, master jest RGB.

| Próba | Run | Czas [s] | Zmienione piksele poza maską |
|---|---|---:|---:|
| Gildia | d7ff827f661f44d6845765bb78f4ca78 | 70,709 | — |
| Tawerna | ab1c17d035f244689c36678dc5e7d010 | 50,485 | — |
| Las | 9f26834303a34e3192a53ec5957a245d | 50,504 | — |
| Radość | 14ddd4b73ce542f6aa5931142da6db41 | 28,453 | 0 |
| Złość | 758cf79e886043508bb26e28dd24d79a | 28,419 | 0 |
| Smutek | 62dff1564a1f421f887c3253dacc1d6b | 28,419 | 0 |

**Ocena wizualna.** Lokalna plansza AI/Characters/Elena/Comparisons/elena_comparison_contact_v002.png. W scenach postać rozpoznawalna dzięki zielonym oczom, brązowym włosom z przedziałkiem, pelerynie i gorsetowi. Kontur i cieniowanie zbliżone. Różnią się kształt twarzy, proporcje sylwetki i wzór złotej broszki. W gildii jest lada i pergamin, w tawernie kubek i uśmiech, w lesie dynamiczny krok przypomina bieg, ujęcie jest bliższe frontalnemu. Wszystkie trzy emocje są czytelne, smutek ma wyraźne łzy. Mimika zachowuje pozę, ubiór i kadr. Wyniki oczekują na ocenę właściciela. Następne pozostaje M1.2.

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
