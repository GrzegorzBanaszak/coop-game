# M2 — wyniki prób

Unity 6000.7.1f1, Prototype, Windows. Próby Input System korzystają z wirtualnych urządzeń. Automatyzacja obejmuje logikę gry i integrację ze sceną.

## M2.A — PASS

Początkowo 25/27. Po przeniesieniu sprawdzenia ataku z lobby do walki i synchronizacji odczytu kierunku powtórzono regresję M1, M2.1, M2.2 i osiem prób twin-stick. Edit Mode + Play Mode 35/35, kompilacja PASS, konsola 0 błędów i ostrzeżeń. Identyfikator Pipeline `fe378abb77f748c4aaeb105cecd74bf1`.

Osłona działa na granicy ±60° włącznie i spowalnia o połowę. Zaokrąglamy końcowe obrażenia do najbliższego całego HP. Przy redukcji 70% strażnik zadaje 0 zamiast 1 HP w sektorze. Test 10 HP daje 3 z przodu i na granicy oraz 10 poza nią. Cios od tyłu zadaje pełne obrażenia.

## M2.3 — PASS

Edit Mode + Play Mode 43/43, kompilacja PASS, konsola 0 błędów i ostrzeżeń. Pipeline `a5f6b41cd711497fbaebfdb1ad2e0815`. GuardDecisionTests sprawdza remis, zmianę celu, wymianę miejsc, utratę celu, późne wejście i powrót po pudle. Przy remisie decyduje kolejność dołączenia, zmiana celu wymaga przewagi ponad 0,25 pola. Środek koła i kierunek pozostają stałe od zapowiedzi do końca aktywności, również po utracie celu. Nowy wybór po przerwie. Obrażenia obejmują całe oznaczone koło o promieniu 2.

## M2.B — PASS

Play Mode 9/9 w pierwszym imporcie SkillTests, pełna regresja po dodaniu przypadku granicznego 53/53 w Edit Mode + Play Mode. Pipeline `71cfd31bc61e4285863d099daa062a3f`. Konsola 0 błędów i ostrzeżeń. Cztery niezależne podglądy, wyczerpanie zasobu, niewłaściwy punkt, próby na granicy, rezygnacja, pauza, dwa utracone pady, restart i cztery typy efektów. Definicje w TrainingCombat, osobne zegary i ładunki każdego gracza. Brak regeneracji do restartu.

## M2.4 — PASS techniczny · PENDING HUMAN VALIDATION

Regresja pierwotna FAIL 57/58. Przy 480 × 270 górny znacznik przekraczał granicę o 3 px, następnie spód obrysu strażnika przy ścianie wchodził na HUD o 1 px. Dopasowanie wysokości znacznika i obniżenie kamery o 1/16 pola przywróciło test CameraTests. Po rozdzieleniu etykiet wspólnego celu i zwiększeniu czcionki slotów do 7 px pełna seria PASS 58/58 (`aa44ed610dd14a508b07003b66d2e951`). Zapisano zestawy `Builds/M2/Frames/{480x270,1920x1080}-{preview,guard,strike,recovery,corners}.png`. Wirtualne DualShock i XInput. Cztery cele na sobie, po dwa pociski i osłony, kontakt, przerwa, narożniki. Zweryfikowano rozróżnienie rodzin przycisków i odczyt na statycznych kadrach. Ocena komfortu w ruchu czeka na sprzęt.

## M2.5 — PASS w symulacji · PENDING HUMAN VALIDATION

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
