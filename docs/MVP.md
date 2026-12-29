# Pc Coop Game — MVP 0.1 „Próba gildii”

Dokument zakresu i odbioru pierwszej grywalnej wersji na Windows. Numeracja i stan zadań pochodzą z [roadmapy](ROADMAP.md). Dokument uzupełnia [AGENTS.md](../AGENTS.md), [koncepcję gry](GDD.md), [architekturę](ARCHITECTURE.md), [wytyczne graficzne](ART_STYLE.md) i [sterowanie](CONTROLS.md).

**Granica wersji 0.1** — zakończenie M1.5 po akceptacji właściciela. „Próba gildii” to robocza nazwa walki treningowej. Gildia jako lokacja powstanie w M4.

## Co ma sprawdzić pierwsza wersja

Czy cztery osoby na jednej kanapie mogą jednocześnie odnaleźć swoich bohaterów, zauważyć zapowiedź ataku, zejść z zagrożonego obszaru i wspólnie pokonać przeciwnika? Czy ta sama walka działa również solo?

Minimalna wersja daje odpowiedź po jednej sesji testowej. Jeżeli problemem jest oznaczenie postaci, kamera lub sterowanie, poprawiamy je i ponawiamy próbę przed oceną tempa walki.

## Pierwsza minuta z perspektywy gracza

1. Po uruchomieniu gry widać salę treningową i podpowiedź dołączenia padem. Pierwszy gracz może rozpocząć sam. Kolejne pady zajmują wolne miejsca do P4.
2. Każdy otrzymuje Nowicjusza z taką samą tymczasową bronią. Przed rozpoczęciem walki można się poruszyć i rozpoznać swój numer oraz kolor.
3. Po rozpoczęciu rundy przeciwnik podchodzi do najbliższego aktywnego gracza. Zatrzymuje się i zaznacza miejsce uderzenia. Gracze mogą wyjść z zasięgu albo zaryzykować kolejny cios.
4. Po uderzeniu wróg przez chwilę nie atakuje. Drużyna ma czas na kontratak. Trafienia i utrata zdrowia są widoczne od razu.
5. Zwycięstwo lub porażka kończy walkę. Jedną akcją na padzie można rozpocząć następną próbę z tym samym składem.

To proponowany przebieg testowy. Zachowaj istniejące przypisania przycisków z CONTROLS.md. Brakujące akcje opisz w tym samym dokumencie i pokaż ich podpowiedzi w grze.

## Zakres i kryteria odbioru

Wersja 0.1 bazuje na ukończonych M0.1–M0.3. Wyniki wykonania zapisuj w [dzienniku](PROGRESS.md).

| ID | Co dostarczamy | Jak sprawdzić |
|---|---|---|
| M0.4 | Osobna scena Prototype | Zapisz scenę, otwórz inną i wróć. Grid Rectangle i kamera ortograficzna skierowana na XY zachowują ustawienia. |
| M0.5 | Stabilny start | Po kompilacji wejdź do Play Mode i wyjdź. Zapisz stan konsoli, usuń błędy blokujące działanie i opisz ostrzeżenia. |
| M1.1 | Jedna prostokątna sala top-down 3/4 | Obiektem testowym sprawdź cztery ściany, cztery narożniki i ruch wzdłuż krawędzi. Po M1.2 powtórz próbę Nowicjuszem. Brak wyjścia poza salę i zakleszczenia. |
| M1.2 | Jeden prefab Nowicjusza, 1–4 pady, pauza i odzyskanie urządzenia | Sprawdź każdy rozmiar drużyny. Pojedynczy pad steruje wyłącznie swoim graczem. Częściowe wychylenie spowalnia ruch. Pełne wychylenie po przekątnej nie przyspiesza. Po odzyskaniu pada wracają właściwy gracz i jego stan. |
| M1.3 | Wspólna kamera, oznaczenia i HUD | Ustaw P1–P4 w czterech narożnikach, potem skrzyżuj ich ścieżki na środku. Wszyscy pozostają widoczni i rozpoznawalni. HUD nie zakrywa pola walki. |
| M1.4 | Jedna walka w czasie rzeczywistym | Sprawdź trafienie, chybienie, wyjście z zapowiedzi, otrzymanie obrażeń, wygraną solo i w grupie, porażkę i ponowną próbę. |
| M1.5 | Uruchamialny build Windows i raport odbioru | Zapisz osobno Edit Mode, Play Mode, konsolę, uruchomienie poza edytorem i próbę sprzętową. Wymagane potwierdzenie właściciela po teście czterech fizycznych padów. |

## Zasady prototypu do dostrojenia

Wartości poniżej są propozycją na pierwszy test. Trzymaj je w polach dostępnych w Inspectorze. Jeżeli istniejące dokumenty ustalają daną regułę, zachowaj ustalenie i odnotuj rozbieżność.

| Element | Wartość początkowa |
|---|---|
| Sala | 24 × 12 pól dostępnej podłogi, obramowanie ścianą grubości jednego pola, cztery odrębne punkty startowe |
| Obraz | Kafel 16 × 16 px, klatka 32 × 32 px, 16 PPU, obraz odniesienia 480 × 270 px, próba przy 1920 × 1080 |
| Identyfikacja | P1 czerwony, P2 niebieski, P3 zielony, P4 żółty. Numer zawsze widoczny nad głową, ten sam numer przy zdrowiu w HUD |
| Nowicjusz | 5 HP, prędkość 4 pola/s, krótki miecz, zasięg 1,5 pola przed postacią, 1 obrażenie co najmniej 0,45 s od poprzedniego ataku |
| Strażnik treningowy | 12 HP solo i po 6 HP za każdego kolejnego gracza, czyli 12/18/24/30 HP. Skład ustalany na początku rundy. Prędkość 2 pola/s |
| Uderzenie strażnika | Po zbliżeniu na 1,5 pola wróg zatrzymuje się. Okrąg o promieniu 2 pól wokół niego pulsuje przez 1 s. Potem każdy żywy gracz w obszarze traci 1 HP tylko raz. Po ciosie następuje 1,2 s przerwy |
| Informacja zwrotna | Krótki błysk trafionego celu, pasek HP strażnika, osobne HP graczy. Zapowiedź ma wyraźny obrys oraz zmianę wypełnienia widoczną podczas ataków drużyny |

**Sprawdzenie kadru.** Sala ze ścianami zajmuje 416 × 224 px. Przy 480 × 270 px pozostaje 64 px w poziomie i 46 px w pionie. Na dolny HUD można przeznaczyć 32 px. Pozostałe 14 px w pionie trzeba sprawdzić przy górnej ścianie z najwyższym znacznikiem. W razie przycięcia zmniejsz salę o jeden rząd.

### Reguły, które zapobiegają zablokowaniu rundy

- Dołączenie odbywa się przed walką. W trakcie rundy wolno odzyskać utracone urządzenie. Jeden pad nigdy nie zajmuje dwóch miejsc.
- Pauza zatrzymuje ruch, obrażenia, zapowiedź i odliczanie czasu ataków. Po utracie pada pokaż numer brakującego gracza i umożliw ponowne przypisanie bez utraty HP. Pozostaw możliwość powrotu do ekranu dołączania.
- Gracze mogą przechodzić przez siebie. Nie zadają sobie obrażeń. Bohater z 0 HP pozostaje poza walką do końca próby i przestaje być celem wroga.
- Sprawdź wynik po rozliczeniu trafień w danym kroku. Jeśli wróg ma 0 HP, drużyna wygrywa, również przy równoczesnym ostatnim trafieniu. Jeśli wróg żyje i nikt z drużyny nie ma HP, następuje porażka.
- Ekran wyniku zatrzymuje walkę. Restart odtwarza HP, pozycje, stan przeciwnika i czasy ataków. Zachowuje przypisania urządzeń. Nie tworzy dodatkowych postaci ani kolejnych subskrypcji wejścia.

## Próby odbiorowe

| Próba | Czynność | Oczekiwany wynik |
|---|---|---|
| Edit Mode | Sprawdź długość wektora ruchu, naliczanie HP, wynik równoczesnego trafienia i reset | Długość wektora maks. 1, analog zachowuje mniejsze wartości, HP nie spada poniżej zera, wynik jest jednoznaczny |
| Play Mode | Dołącz kolejno 1, 2, 3 i 4 urządzenia symulowane. Porusz tylko jednym i zaatakuj | Wyłącznie wskazana postać wykonuje akcje. Powtórne dołączenie tym samym urządzeniem nie duplikuje gracza |
| Play Mode | Włącz pauzę w połowie zapowiedzi, odczekaj 2 s i wznów | Brak obrażeń w pauzie. Pozostała część zapowiedzi jest widoczna po wznowieniu |
| Windows solo | Wygraj, następnie przegraj i uruchom następną próbę | Oba wyniki działają bez edytora i myszy. Po restarcie nie zostają stare trafienia |
| Windows 2–3 osoby | Odłącz P2 podczas walki, przywróć urządzenie i wróć do starcia | Zachowane HP i numer P2. Inne pady nadal należą do właściwych graczy |
| Windows 4 osoby | Rozstaw drużynę przy ścianach, zbiegnij się przy wrogu, jednocześnie atakuj i wyjdź z zapowiedzi | Każdy rozpoznaje swoją postać, widzi zagrożenie i może zareagować. Żaden gracz nie znika za HUD |
| Powtarzalność | Rozegraj trzy próby z rzędu bez ponownego uruchomienia gry | Liczba graczy, urządzeń i przeciwników pozostaje prawidłowa. Brak nowych błędów w logu |

### Wpis do PROGRESS.md po próbie

- Data, wersja Unity, identyfikator testowanej wersji i ścieżka do buildu Windows —
- Edit Mode / Play Mode / konsola / uruchomienie Windows — dla każdego osobno podaj wynik, dowód lub przyczynę braku próby.
- Urządzenia symulowane / fizyczne — podaj liczby osobno oraz liczbę osób.
- P1 / P2 / P3 / P4 — dla każdej osoby zapisz odpowiedzi na trzy pytania. Czy odnajdywała postać po skrzyżowaniu dróg? Czy widziała zapowiedź? Czy miała czas zareagować?
- Problemy i sposób odtworzenia —
- Rekomendacja przed M2 — utrzymać czas rzeczywisty, poprawić i ponowić próbę lub rozważyć tury. Uzasadnij obserwacjami.
- Skutki porażki w dalszej grze — osobna decyzja, bez wnioskowania z restartu treningowego.
- Potwierdzenie właściciela po próbie czterech padów — oczekuje / zaakceptowano / do poprawy.

**Warunek zamknięcia** — spełnione kryteria M0.4–M1.5 i sekcji 8 lokalnego AGENTS.md. Brak sprzętu oznacza oczekującą próbę sprzętową. Wynik symulacji nie zamyka M1.5.

## Co powstanie później

| Etap | Zakres poza wersją 0.1 |
|---|---|
| M2 | Rozbudowana walka i AI, unik, dopracowanie wybranego modelu |
| M3 | Kreator, wybór broni, trzy profesje i współpraca klas |
| M4 | Pierwsza pełna wyprawa. Gildia → zlecenie → losowane komnaty → boss → powrót i rozliczenie |
| M5 | Trwały rozwój, rangi, zapis, ekwipunek, specjalizacje i dialogi visual novel |
| M6 | Przygotowanie wydania |

M1 sprawdza wspólną walkę. Dopiero po M4 można ocenić, czy gracze mają ochotę przyjąć kolejne zlecenie i ponownie wejść do lochu.

## Pierwsze polecenie dla Codexa (jednorazowe, sesja po M0.3)

> Przeczytaj AGENTS.md, docs/ROADMAP.md, docs/PROGRESS.md, docs/CONTROLS.md oraz docs/MVP.md. Sprawdź stan Git i aktywny projekt Unity. Zachowaj istniejące zmiany użytkownika oraz ukończone M0.1–M0.3. Jeśli stan repozytorium odpowiada roadmapie, wykonaj M0.4 i M0.5. Zapisz i ponownie otwórz Prototype, potwierdź Grid Rectangle i kamerę, sprawdź kompilację i konsolę po wejściu i wyjściu z Play Mode. Zapisz dowody w PROGRESS.md. Zaznacz tylko faktycznie zweryfikowane zadania. Jeśli fundament działa, wykonaj M1.1 z tymczasową grafiką i sprawdź wszystkie ściany oraz narożniki. Zakończ raportem o zmienionych plikach, próbach i pierwszym otwartym zadaniu. Nie rozpoczynaj M1.2 w tej sesji.
