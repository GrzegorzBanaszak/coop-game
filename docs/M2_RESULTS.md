# M2 — wyniki prób

Unity 6000.7.1f1, Prototype, Windows. Próby Input System korzystają z wirtualnych urządzeń. Automatyzacja obejmuje logikę gry i integrację ze sceną.

## Odbiór techniczny M2.6 — PASS · odbiór właściciela PENDING HUMAN VALIDATION

Właściciel potwierdził przy M2.0 grę w czasie rzeczywistym i możliwość reakcji czterech osób w M1. Przeniesienie przycisków, zapowiedź 0,7 s i umiejętności wymagają nowej oceny. M2 pozostaje otwarte do próby na sprzęcie i decyzji właściciela.

| Próba | Status | Dowód |
|---|---|---|
| Kompilacja skryptów | PASS | Unity Pipeline, brak błędów kompilacji |
| Edit Mode | PASS | 18/18, zdrowie, ruch, decyzje i fazy AI |
| Play Mode | PASS | 41/41, scena Prototype, wirtualne pady 1–4, regresja M1/M2, porównanie czasów, kamera i zrzuty |
| Runda i powtórzenie | PASS | Solo i grupa, zwycięstwo, porażka, równoczesny cios, zachowanie składu, wyczyszczenie stanu akcji |
| Wymiana urządzenia | PASS | Wirtualny XInput → DualShock w trakcie wyboru obszaru. Zachowane P2, 3 HP, punkt i koszt. Po powrocie stary pad nie potwierdził czaru, nowy potwierdził go raz. HUD zmienił Y na △. |
| Konsola po testach | PASS | W edytorze 0 błędów i 0 ostrzeżeń. Historia Pipeline zawiera 1 wpis błędu skryptu narzędziowego przy usuwaniu tymczasowego rozmiaru Game View. Poprawiono indeks, zweryfikowano listę i przywrócono Free Aspect. |
| Kompilacja Windows x86_64 | PASS | build_9231aa5a2b6f, Succeeded, 106159923 B, 0 błędów i 0 ostrzeżeń. Scena Assets/_Game/Scenes/Prototype.unity, Mono, wersja gry 1.0 |
| Start i wyjście Windows | PASS | Domyślny D3D12 i wymuszony D3D11. Proces odpowiadał po 8 s, otrzymał WM_CLOSE i zwrócił kod 0 w obu próbach. Input System zainicjalizowany i zamknięty. Brak wyjątków C# w logach. |
| Czyste zamykanie D3D12 | FAIL | Zapytanie o interfejs diagnostyczny zwróciło 0x80004002. Przy zamykaniu pozostały dwa wpisy po 4096 B. Podobne wpisy występowały w M1. Pochodzenie otwarte. |
| Czyste zamykanie D3D11 | PASS | Ponowienie z opcją `-force-d3d11` bez powyższych wpisów |
| Pełna walka i restart w samodzielnym programie | NOT RUN | Build objęto próbą uruchomienia. Rundy i restart wykonano w Play Mode. |
| PS4 i Xbox na USB / Bluetooth | PENDING HUMAN VALIDATION | Cztery osoby i niezależne fizyczne urządzenia. Formularz poniżej. |

### Artefakty lokalne

SHA-256 pliku wykonywalnego `01575A907FE777A17AB07BB4403CD90720405B7CB839AD0B1FBD5854E83D88B5`. Identyfikator ostatniej serii testów `21bd5d35d26c451495fd8ea5f1cca450`.

Uruchom [CoopGame.exe](../Builds/M2/Windows/CoopGame.exe) z całym folderem Windows. Pliki w Builds są lokalne i pomijane przez Git. [Wyniki 59 testów](../Builds/M2/UnityTests.json) · [Raport buildu](../Builds/M2/BuildReport.json) · [Konsola](../Builds/M2/Console.json) · [D3D12](../Builds/M2/Windows-final.log) · [D3D11](../Builds/M2/Windows-final-D3D11.log) · [Pomiary](../Builds/M2/Balance.csv)

| Ujęcie | 480 × 270 | 1920 × 1080 |
|---|---|---|
| Zapowiedź i cztery cele | [1×](../Builds/M2/Frames/480x270-preview.png) | [4×](../Builds/M2/Frames/1920x1080-preview.png) |
| Osłona i lot | [1×](../Builds/M2/Frames/480x270-guard.png) | [4×](../Builds/M2/Frames/1920x1080-guard.png) |
| Faza aktywna i obrażenia | [1×](../Builds/M2/Frames/480x270-strike.png) | [4×](../Builds/M2/Frames/1920x1080-strike.png) |
| Kontra po kontakcie | [1×](../Builds/M2/Frames/480x270-recovery.png) | [4×](../Builds/M2/Frames/1920x1080-recovery.png) |
| Narożniki i dolny HUD | [1×](../Builds/M2/Frames/480x270-corners.png) | [4×](../Builds/M2/Frames/1920x1080-corners.png) |

### Próba sprzętowa do uzupełnienia przez właściciela

1. **PENDING HUMAN VALIDATION** — zanotować datę, wersję, rozdzielczość, model i połączenie każdego pada. Dołączyć kolejno P1–P4 przez Options / Menu, sprawdzić brak pauzy i brak uniku przy starcie.
2. **PENDING HUMAN VALIDATION** — porównać solo, parę i czwórkę. W każdej grupie rozegrać próbę marszu bez uniku, świadomego unikania i swobodnej walki. Zapisać czasy, trafienia, pudła i sytuacje, w których utrata HP była niezrozumiała. Porównać osłonę z przodu i z tyłu, sprawdzić kontrę oraz zmianę celu po pudle.
3. **PENDING HUMAN VALIDATION** — przy 480 × 270 i 1920 × 1080 wycelować najpierw osobno, potem w jedno miejsce podczas zapowiedzi przy dolnej ścianie. P1 zatwierdza, P2 anuluje, P3 i P4 kontynuują. Zamienić zadania. Użyć pocisku i osłony. Sprawdzić stopę, kolor, P1–P4, HP, sloty, odnowienie i wyjście ze strefy w ruchu.
4. **PENDING HUMAN VALIDATION** — pauza podczas podglądu i lotu, odłączyć dwa urządzenia, podłączyć kolejno, zmienić rodzinę P2. Sprawdzić przypisanie, HP, ikony, brak samoczynnego rzutu, odnowienia i brak przejęcia przez stary pad.
5. **PENDING HUMAN VALIDATION** — doprowadzić do porażki i wygranej, ponowić próbę trzy razy, wyjść całym zespołem. Wypełnić [formularz czterech osób](M2_PLAN.md#formularz-próby-sprzętowej). Dla problemu wpisać przypadek, przyczynę, korektę i powtórkę.

**Decyzja właściciela** · PENDING HUMAN VALIDATION. Odbiór M2 i zgoda na M3 pozostają otwarte.

### Lokalne commity techniczne

- `50e5ff1 feat(M2.A): separate aim from movement and resolve directional guard on contact`
- `483b9db feat(M2.3): lock telegraphed strikes and stabilize guard targeting`
- `aa6ad8f feat(M2.B): give each novice four skills with independent casts and targeting`
- `7e40fc5 feat(M2.4): show combat areas, guard arcs and per-device skill panels`
- `24dd544 test(M2.5): compare party sizes and tune warning time for counterattacks`


## M2.A — PASS

Początkowo 25/27. Po przeniesieniu sprawdzenia ataku z lobby do walki i synchronizacji odczytu kierunku powtórzono regresję M1, M2.1, M2.2 i osiem prób twin-stick. Edit Mode + Play Mode 35/35, kompilacja PASS, konsola 0 błędów i ostrzeżeń.

Osłona działa na granicy ±60° włącznie i spowalnia o połowę. Zaokrąglamy końcowe obrażenia do najbliższego całego HP. Przy redukcji 70% strażnik zadaje 0 zamiast 1 HP w sektorze. Test 10 HP daje 3 z przodu i na granicy oraz 10 poza nią. Cios od tyłu zadaje pełne obrażenia.

## M2.3 — PASS

Edit Mode + Play Mode 43/43, kompilacja PASS, konsola 0 błędów i ostrzeżeń. GuardDecisionTests sprawdza remis, zmianę celu, wymianę miejsc, utratę celu, późne wejście i powrót po pudle. Przy remisie decyduje kolejność dołączenia, zmiana celu wymaga przewagi ponad 0,25 pola. Środek koła i kierunek pozostają stałe od zapowiedzi do końca aktywności, również po utracie celu. Nowy wybór po przerwie. Obrażenia obejmują całe oznaczone koło o promieniu 2.

## M2.B — PASS

Play Mode 9/9 w pierwszym imporcie SkillTests, pełna regresja po dodaniu przypadku granicznego 53/53 w Edit Mode + Play Mode. Konsola 0 błędów i ostrzeżeń. Cztery niezależne podglądy, wyczerpanie zasobu, niewłaściwy punkt, próby na granicy, rezygnacja, pauza, dwa utracone pady, restart i cztery typy efektów. Definicje w TrainingCombat, osobne zegary i ładunki każdego gracza. Brak regeneracji do restartu.

## M2.4 — PASS techniczny · PENDING HUMAN VALIDATION

Regresja pierwotna FAIL 57/58. Przy 480 × 270 górny znacznik przekraczał granicę o 3 px, następnie spód obrysu strażnika przy ścianie wchodził na HUD o 1 px. Dopasowanie wysokości znacznika i obniżenie kamery o 1/16 pola przywróciło test CameraTests. Po rozdzieleniu etykiet wspólnego celu i zwiększeniu czcionki slotów do 7 px pełna seria PASS 58/58. Zapisano zestawy `Builds/M2/Frames/{480x270,1920x1080}-{preview,guard,strike,recovery,corners}.png`. Wirtualne DualShock i XInput. Cztery cele na sobie, po dwa pociski i osłony, kontakt, przerwa, narożniki. Zweryfikowano rozróżnienie rodzin przycisków i odczyt na statycznych kadrach. Ocena komfortu w ruchu czeka na sprzęt.

## M2.5 — PASS w symulacji · PENDING HUMAN VALIDATION

Wybrano wariant do testu technicznego. Wariant swobodny, ocena reakcji i liczba niezrozumiałych trafień pozostają w arkuszu właściciela.

BalanceTrials 4/4, [128 pomiarów](../Builds/M2/Balance.csv). 1–4 graczy × 8 scenariuszy × 4 warianty. Jeden układ startowy w odległości 1,25 pola. Krok walki 20 ms, wejścia wirtualne, ruch i unik przez fizykę 2D. Czas oznacza czas symulowany. Idle i Counter kończą się wynikiem, pozostałe próby izolują jedno zagranie. Rejestrujemy straty po osłonie. Usunięto nadmiarowy krok przy odejmowaniu 0,02 s od zegara zapowiedzi.

| Zapowiedź / przerwa od końca aktywności | Czas do porażki bez reakcji | Kontra bez wcześniejszego unikania |
|---|---:|---|
| 1,00 / 1,08 s (M2.2) | 9,90 s | zwycięstwo 1–4 |
| 0,70 / 1,08 s | 8,40 s | zwycięstwo 1–4 |
| 0,70 / 0,60 s | 6,48 s | porażka solo i w parze |
| 0,70 / 0,80 s | 7,28 s | porażka solo i w parze |

Wariant do odbioru skraca zapowiedź z 1,00 do 0,70 s, zachowuje okno 0,12 s i daje 1,08 s po zamknięciu strefy. Pozwala wykonać do trzech cięć. Przy 0,60 i 0,80 s brakuje czasu na trzecie trafienie. Strażnik idzie 2 pola/s, zatrzymuje się w odległości 1,5. HP wynosi 12 + 6 na każdą kolejną osobę. Marsz 4 pola/s, w osłonie 2. Unik 9 pól/s przez 0,20 s, gotowość 0,80 s od startu. Zasięg miecza 1,5, koszt pudła i trafienia 0,45 s od startu, obrażenia 1, przygotowanie 0,06 s i kontakt 0,10 s.

| Pady | Czas do wygranej przez kontrę | Ciosy strażnika | Łączna utrata HP | Trafione kontry |
|---|---:|---:|---:|---:|
| 1 | 7,60 s | 4 | 4 | 12 |
| 2 | 5,68 s | 3 | 6 | 18 |
| 3 | 5,22 s | 3 | 9 | 24 |
| 4 | 5,22 s | 3 | 12 | 30 |

W każdym składzie odejście oraz unik wyprowadzają wszystkich poza pole. Front osłony 0 HP straty, tył 1 HP na gracza. Pocisk leci 8 pól/s do 8 pól, kontakt w promieniu 0,4, przygotowanie 0,08 s, 2 obrażenia, odnowienie 1,4 s. Obszar ma zasięg 5, promień 1,5, prędkość kursora 7 pól/s, przygotowanie 0,20 s, 3 obrażenia i koszt 1 z 3 ładunków. W każdej serii każda osoba odrzuciła niepoprawne zatwierdzenie, anulowała i trafiła po ponownym wyborze. Zmierzone czasy gotowości 1,42 i 2,02 s w siatce 20 ms. Dodatkowe sloty obejmują cios za 2 do 2 pól z odnowieniem 1,2 s i własne leczenie o 1 HP co 4 s. Zestaw próbny wymaga opinii graczy.
