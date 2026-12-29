# Zadanie dla Codex — aktualizacja kierunku Pc Coop Game po M0.2

Wykonaj poniższe zmiany w dokumentacji istniejącego projektu Unity. Pracuj w katalogu głównym repozytorium coop-game. Ten plik jest jednorazowym poleceniem. Nie zastępuj nim AGENTS.md ani nie dodawaj go do indeksu dokumentacji.

## 1. Stan początkowy i granice zadania

- [x] M0.1 — lokalny Git, LFS, reguły ignorowania i pierwszy commit.
- [x] M0.2 — siedem dokumentów projektu i spójne odwołania w instrukcjach.

Przeczytaj lokalny AGENTS.md, instrukcje dla podkatalogów, README i wszystkie dokumenty w docs/. Sprawdź git status --short i bieżące różnice. Ustal faktyczne nazwy siedmiu dokumentów z repozytorium. Zachowaj lokalne uzupełnienia, konwencje, identyfikatory zadań i niezwiązane zmiany użytkownika. Jeśli jakaś nazwa poniżej różni się od lokalnej, kieruj się funkcją dokumentu. Nie twórz duplikatów.

Zaktualizuj istniejące pliki Markdown bezpośrednio. Pozostaw oba ukończone zadania zaznaczone. Zmianę kierunku odnotuj w historii decyzji lub w STATUS jako aktualizację po M0.2. Nie zajmuj numeru kolejnego zadania. Nie uruchamiaj instrukcji startowej z AGENTS.md w ramach tej korekty.

Nie zmieniaj Assets, Packages, ProjectSettings, plików .meta, Git LFS ani konfiguracji MCP. Nie generuj grafik, nie instaluj pakietów, nie wykonuj commitu ani push. Zakończ po weryfikacji dokumentacji.

## 2. Nowy kierunek projektu

Zastąp sprzeczne bieżące założenia poniższymi. Zachowaj zapisy historyczne, wyraźnie oznaczając nieaktualne decyzje.

- PC, lokalna kooperacja dla 1–4 graczy, jeden ekran, osobne pady. Zachowaj Unity 6, C#, Universal 2D, URP 2D Renderer i Unity Input System zgodnie z projektem.
- Widok 2D top-down 3/4. Widać podłogę, fronty ścian i twarze postaci. Krawędzie pomieszczeń biegną poziomo i pionowo. Efekt głębi wynika z rysunku sprite’ów i kolejności ich wyświetlania. Usuń wymaganie izometrii i rombowych kafli.
- Autorski świat średniowiecznego fantasy w klimacie isekai. Jasne, przytulne miasta kontrastują z niebezpiecznymi lochami. Moonlighter jest odniesieniem do perspektywy, skali i czytelności pikseli. Zaprojektuj własne postacie, potwory, lokacje i interfejs.
- Miasta, wioski i gildie mają stałe układy oraz powracających NPC. Gildia służy do przyjmowania i rozliczania zleceń, sprawdzania rangi poszukiwacza i podejmowania prób związanych z profesjami.
- Gracz tworzy bohatera. Każdy zaczyna jako Nowicjusz i na starcie wybiera wyłącznie broń. Później rozwój pozwala wybrać profesję Wojownika, Maga lub Łucznika. Każda gałąź prowadzi do dalszych specjalizacji. Część wymaga jedynie postępu, inne wymagają ukończenia zadania. Im rzadsza profesja zadaniowa, tym trudniejsza próba. Rozróżnij poziom postaci, statystyki, rangę gildii i odblokowane profesje. Nie ustalaj jeszcze progów liczbowych ani warunków zmiany gałęzi.
- Wyprawy prowadzą przez proceduralnie łączone komnaty. Losuj układ połączeń i dobór przygotowanych wcześniej pomieszczeń. Drużyna wspólnie przechodzi przez drzwi. Zapisz przykładową trasę od wejścia przez walkę i rozwidlenie do nagrody lub elity, następnie do bossa i powrotu do gildii.
- Dialogi fabularne wykorzystują tryb visual novel z dużym portretem rozmówcy, imieniem i tekstem. Sposób zatwierdzania wyborów przez kilku graczy pozostaje otwarty.

## 3. Decyzje do sprawdzenia w prototypie

Walka w czasie rzeczywistym to wariant roboczy M1. Właściciel nadal rozważa walkę turową. Oddziel decyzję o tempie walki od decyzji o utracie postępów po porażce. Proceduralne pokoje mogą działać w obu wariantach. Nie deklaruj permadeath ani resetu ekwipunku lub profesji.

W M1 sprawdź, czy cztery osoby jednocześnie odnajdują bohaterów, widzą zapowiedź ataku i mogą zareagować na padzie. Po teście zapisz obserwacje i rekomendację przed rozwinięciem walki w M2. Nie buduj równolegle dwóch systemów walki.

## 4. Zmiany w dokumentach

| Dokument lub funkcja | Co zaktualizować |
|---|---|
| AGENTS.md | Cel, stack map, zasady ruchu i grafiki, skrót etapów, listę otwartych decyzji i polecenie startowe. Kolejna sesja ma wznowić pierwszy nieukończony punkt z ROADMAP. |
| GDD.md | Opisz pętlę od gildii przez wyprawę do powrotu, tworzenie postaci, profesje, zlecenia, rangi, dialogi i decyzje otwarte. |
| ARCHITECTURE.md | Zapisz założenia techniczne z sekcji 5 oraz granice prototypu. |
| ART_STYLE.md | Opisz oba typy lokacji, skalę, HUD, oznaczenia graczy i portrety według sekcji 5. |
| ROADMAP.md | Wprowadź kryteria z sekcji 6 do odpowiadających im istniejących zadań. Zachowaj numerację. |
| ASSET_SOURCES.md | Rozróżnij referencje stylistyczne, planowane narzędzia i faktycznie pozyskane zasoby. Nie dopisuj fikcyjnych ścieżek, licencji ani wyników generowania. |
| STATUS.md | Odnotuj zmianę kierunku, faktycznie zmienione pliki, weryfikację, otwarte decyzje i pierwszy niewykonany krok. |
| Pozostałe dokumenty i README | Popraw tylko sprzeczne założenia, opisy i odsyłacze. |

## 5. Parametry robocze do testów w Unity

Poniższe wartości są punktem wyjścia. Ostateczną skalę dobierz po teście widoczności na wspólnym ekranie.

- Grid z układem Rectangle, kafle 16 × 16 px, 16 PPU, sprite bohatera w klatce 32 × 32 px. Kafel zajmuje jedną jednostkę świata, klatka bohatera dwie. Oddziel rozmiar grafiki od kolizji przy stopach.
- Kamera ortograficzna skierowana wprost na płaszczyznę XY. Punkt odniesienia 480 × 270 px, co daje skalowanie 4× przy 1920 × 1080. W pierwszej sali kamera obejmuje całą walkę. Zaplanuj miejsce na HUD poza obszarem, w którym można stanąć.
- Import grafiki świata z filtrowaniem Point, bez mipmap i stratnej kompresji. Sprawdź Pixel Perfect Camera w ruchu. Sortuj postacie i przeszkody według Y przy stopach. Oddziel podłoże, kolizje i elementy zasłaniające.
- Ruch w osiach XY bez transformacji izometrycznej. Ogranicz długość wektora wejścia do 1, zachowując analogową siłę wychylenia. Testuj osiem kierunków ruchu. Na początek wystarczą cztery kierunki animacji lub proste grafiki zastępcze.
- P1 czerwony, P2 niebieski, P3 zielony, P4 żółty. Dodaj numer lub odmienny kształt znacznika. Kolor identyfikuje gracza niezależnie od profesji. Na dole pokaż broń, zdrowie i zasób aktywnych graczy. Zapowiedź ataku musi pozostać widoczna pod efektami.
- PixelLab można wykorzystać do sprite’ów i kafli, ComfyUI do portretów i wariantów emocji. Portrety umieść w oddzielnej warstwie UI. Dostępność integracji potwierdź dopiero przy odpowiednim zadaniu.

## 6. Jak dostosować plan prac

- **M0** — zachowaj dotychczasowe zadania konfiguracyjne. W planie sceny i importu uwzględnij nową siatkę. Nie powtarzaj konfiguracji repozytorium.
- **M1** — jedna ręcznie przygotowana prostokątna sala z kolizjami, dołączanie 1–4 padów, Nowicjusze z tymczasową bronią, ruch, kamera, znaczniki, podstawowy atak, zdrowie i jeden przeciwnik. Sprawdź build Windows. Test zaliczony, gdy każdy pad steruje wyłącznie swoim graczem, ruch po skosie nie przyspiesza, wszyscy mieszczą się na ekranie, a HUD nie zakrywa postaci. Odróżnij test symulowany od testu fizycznymi padami.
- **M2** — po ocenie M1 dopracuj wybrany model walki, zachowania wrogów i czytelność ataków.
- **M3** — tworzenie Nowicjusza, wybór broni, trzy profesje i współpraca. Sprawdź, czy dwóch graczy może rozwijać się niezależnie.
- **M4** — prototyp stałej gildii z jednym NPC i zleceniem oraz wyprawa z powrotem do gildii. Ten sam seed i wersja generatora mają dawać ten sam układ. Sprawdź osiągalność bossa, zgodność drzwi i bezpieczne miejsca startowe dla czterech osób.
- **M5** — statystyki, rangi, ekwipunek, zapis, gałęzie profesji, zadania odblokowujące i dialogi visual novel. Sprawdź odblokowanie jednej specjalizacji dopiero po zaliczeniu próby oraz zachowanie wyniku po wczytaniu.
- **M6** — zachowaj plan dopracowania i wydania.

## 7. Kontrola końcowa

1. Przeszukaj śledzone pliki Markdown pod kątem słów izometr, isometr, diamond, dark fantasy, wyboru klasy na starcie i obowiązkowych ośmiu kierunków animacji. Oceń trafienia w kontekście. Zachowaj uzasadnione wzmianki historyczne.
2. Sprawdź lokalne odsyłacze, zgodność STATUS z ROADMAP i zachowanie M0.1 oraz M0.2. Zweryfikuj, że pozostałe zadania nie uzyskały statusu wykonanych.
3. Uruchom git diff --check, git diff --stat i git status --short. Porównaj stan z początkiem pracy. Nie cofaj cudzych zmian.
4. Odpowiedz po polsku. Wymień zmienione pliki, wyniki kontroli, decyzje otwarte i dokładny numer oraz tytuł następnego zadania z repozytorium. Nie zgłaszaj wykonania testów Unity ani padów w ramach aktualizacji dokumentacji.
