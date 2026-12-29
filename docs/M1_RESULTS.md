# M1 · Wyniki „Próby gildii”

**M1.5 pozostaje otwarte.** Próby automatyczne i uruchomienie Windows zakończono. Do odbioru potrzeba próby czterech osób na fizycznych padach i decyzji właściciela.

29.12.2026 · Unity 6000.7.1f1 · Windows x86_64 · scena `Assets/_Game/Scenes/Prototype.unity` · stan kodu i testów `3c66fa8` na main. Build `build_77a085e7c0b7` w `Builds/M1/CoopGame.exe`. Do uruchomienia zachowaj cały katalog gry razem z danymi i bibliotekami. Buildy, logi i zrzuty pozostają lokalne.

## Weryfikacja automatyczna

Unity Test Runner przez Pipeline. Zestawy Coop.EditMode i Coop.PlayMode w Assets/_Game/Tests. Testy Play Mode ładują Prototype, dodają urządzenia Gamepad i wysyłają zdarzenia Input System. Liczba symulowanych graczy wynosiła 1–4. Piąty pad służył do kontroli limitu. Fizyczne pady użyte w próbie odbiorowej — 0. Uczestnicy — 0.

| Próba | Oczekiwany rezultat | Wynik zaobserwowany | Status |
|---|---|---|---|
| Edit Mode, MovementTests | Słabsze wychylenie zachowuje wartość, długość pełnego ruchu wynosi 1 | 4/4, w tym osiem kierunków | PASS |
| Edit Mode, HealthTests | HP zatrzymuje się na 0, porażka raz na życie, wygrywa drużyna przy remisie, zasięg sprawdzany w chwili ciosu | 6/6, w tym cztery kombinacje wyniku, reset HP i wyjście poza promień | PASS |
| Play Mode, jednoczesne dołączenie i mijanie | Dwa wejścia zachowują własne postacie | Start obu padów w jednym kroku utworzył dwie postacie. Minęły się bez blokady | PASS |
| Play Mode, dołączanie i izolacja | P1–P4 osobno chodzą i atakują. Limit 4 | Po każdym dołączeniu właściwe indeksy i urządzenia. Piąty pad bez postaci. Ruch i żądanie ciosu wyłącznie u właściciela | PASS |
| Play Mode, analog i pauza | Martwa strefa, ruch częściowy, limit prędkości i zatrzymanie | 0,05 dało bezruch, 0,5 częściową prędkość, pełny skos 4 pola/s. Po pauzie brak odłożonego ciosu | PASS |
| Play Mode, utrata P2 w walce | Stop, powrót lub wymiana bez zmiany bohatera | Nowy gracz zablokowany po starcie, P2 odzyskany, po wymianie zachował 3 HP i wyłączne urządzenie | PASS |
| Play Mode, wyjście po utracie P2 | P1 może wrócić do dołączania | B zwolniło miejsca, Start ponownie dodał gracza | PASS |
| Play Mode, regresja M1.1 | Nowicjusz respektuje cztery ściany i opuszcza narożniki | Wszystkie cztery narożniki w tolerancji 0,06 pola, ślizg w obu kierunkach przy każdej krawędzi | PASS |
| Play Mode, CameraTests | Kadr, ostrzeżenie i numery w granicach pola, oddzielone od HUD | P1–P4 w narożnikach i nałożeni w centrum zachowali oddzielne etykiety. Przy dolnej prawej ścianie zapowiedź zmieściła się w kadrze | PASS |
| Play Mode, zwycięstwo solo | 12 HP strażnika, po wygranej ta sama postać i urządzenie | W ustawionym zasięgu 12 trafień przyciskiem X, po A pełne HP i kolejna walka | PASS |
| Play Mode, zwycięstwo grupy | 30 HP strażnika dla P1–P4, sumowanie ataków i restart | W ustawionym zasięgu każdy pad atakował. Drużyna zwyciężyła i zachowała przypisania | PASS |
| Play Mode, pauza w zapowiedzi i porażka | Przebieg zatrzymany na 2 s, po wznowieniu pojedynczy cios i ponowienie | Postęp i 1 HP bez zmian w pauzie. Po wznowieniu 0 HP, porażka i reset do 5/12 HP gracza i strażnika | PASS |
| Play Mode, chybienie i remis | Chybienie zużywa czas ataku. Równoczesny ostatni cios daje zwycięstwo | Atak w złym kierunku chybił, kolejny zbyt szybki pominięty. W tym samym kroku oba HP osiągnęły 0 i drużyna wygrała | PASS |
| Play Mode, trzy pady i trzy rundy | Unik P2, zachowanie składu i jeden strażnik | P2 wyszedł z okręgu z 5 HP. P1 chybił. Test kończył rundy bezpośrednimi obrażeniami strażnika, sprawdzał 24 HP przy starcie i przypisanie P2 | PASS |
| Końcowe przebiegi | Brak pominiętych i nieudanych testów | Edit Mode 10/10, Play Mode 12/12. Lokalne podsumowania w Logs/editor.txt i Logs/playmode.txt | PASS |
| Kompilacja i konsola | Zero błędów kodu, wyjątków i ostrzeżeń w końcowych próbach | Ostatnia kompilacja udana, końcowa konsola 0 błędów i 0 ostrzeżeń | PASS |

W pierwszych przebiegach Unity wykryło podwójne referencje do zestawów testowych, brak dołączeń w izolowanym środowisku testów wejścia i wywołanie OnAttack przez Send Messages. Usunięto nadmiarowe referencje, podłączono wirtualne urządzenia do pętli gry i zmieniono powiadomienia PlayerInput na zdarzenia C#. Test restartu odczytuje pozycję ciała fizycznego. Zestawy uruchomiono ponownie po poprawkach.

## Obraz, kompilacja i Windows

| Próba | Oczekiwany rezultat | Wynik zaobserwowany | Status |
|---|---|---|---|
| Render kamery 480 × 270 i 1920 × 1080 | Pełne ściany i pas HUD | Skala 1× i 4×. Narożniki sali w pikselach bazowych (32, 7) i (448, 231). HUD od y = 238 | PASS |
| Zrzut Play Mode w trakcie zapowiedzi | Widoczne cztery numery, sylwetka wroga, obrys i HUD | Po przesunięciu etykiety P2 ponad strażnika zrzut Logs/M1-team.png pokazuje cztery oznaczenia i zapowiedź. Podgląd 1101 × 506 wyświetla ostrzeżenie Pixel Perfect Camera o nieparzystej szerokości | PASS |
| Build Windows x64 | Sukces, scena Prototype | StandaloneWindows64, 106 142 307 B, 0 błędów i 0 ostrzeżeń | PASS |
| Start gry poza Unity | Widoczna sala i wezwanie do dołączenia, poprawne zamknięcie | Uruchomiono okna DX12 1920 × 1080 i DX11 960 × 540. Widać lobby. Oba procesy zakończyły się kodem 0. Logs/M1-Windows-1080.png i Logs/M1-Windows-DX11.png | PASS |
| Log Windows | Uruchomienie bez wyjątków rozgrywki | Brak wyjątków C# w sprawdzonym scenariuszu. Oba uruchomienia z widocznym lobby zakończyły się poprawnie | PASS |
| Diagnostyka grafiki | Przy zamknięciu wszystkie zasoby zwolnione | W DX12 komunikat info queue 0x80004002. Przy zamykaniu dwa komunikaty ComputeBuffer, w DX12 także dwa niezwrócone zasoby po 4096 B. Kontrolny build SampleScene odtworzył te same wpisy. Przyczyna wciąż otwarta | FAIL |
| Windows solo, walka | Wygrana, porażka i ponowienie bez myszy | Próba Windows zakończyła się w lobby. Do walki wymagany pad | NOT RUN |
| Windows 2–3 osoby | Odłączyć i odzyskać P2 bez zmiany HP | Brak próby fizycznej. Próba wirtualna w Play Mode opisana powyżej | PENDING HUMAN VALIDATION |
| Windows 4 osoby | Rozpoznać graczy i uniknąć ataku podczas wspólnej walki | Oczekuje na cztery osoby i cztery fizyczne pady | PENDING HUMAN VALIDATION |

Logi lokalne w Logs/M1-Windows-1080.log, Logs/M1-Windows-DX11.log i Logs/M1-Control.log. Pierwsze uruchomienie z ukrytym oknem dało czarny zrzut. Do kontroli obrazu posłużyły kolejne uruchomienia z widocznym oknem gry. Próba kontrolna służyła porównaniu wpisów przy zamykaniu.

## Odbiór właściciela — PENDING HUMAN VALIDATION

Data, wersja gry, komputer i rozdzielczość — …

1. Uruchom `Builds\M1\CoopGame.exe`. Na pierwszym padzie wciśnij Start. Przejdź do narożników. Wciśnij A. Zwróć się analogiem do strażnika, wejdź w zasięg i naciskaj X. Wygraj solo, ponów A, pozwól się pokonać i znów ponów A. W pauzie wróć przez B.
2. Dołącz P1 i P2 w lobby. Sprawdź każdy analog i miecz oddzielnie. Odłącz P2 w ruchu podczas zapowiedzi. Sprawdź numer, zatrzymanie, ponowne podłączenie i to samo HP. Powtórz z trzecią osobą, sprawdź wymianę przez Start na wolnym padzie. Wróć do lobby.
3. Dołącz po kolei cztery pady przez Start. Sprawdź kolory i P1–P4 w narożnikach. Przejdźcie przez środek na krzyż. Każdy wskazuje swojego bohatera i jego pasek HP.
4. Wciśnij A. Wszyscy atakują X przy strażniku. Na zapowiedź wyjdźcie z obszaru. Zanotujcie, kto widział obrys, błyski i własną postać, kto zdążył wyjść i czy ktoś zniknął za HUD-em.
5. Podczas kolejnej zapowiedzi wciśnij Start, odczekaj 2 sekundy, wznów Start. Powtórz z odłączeniem jednego urządzenia. Sprawdź pozostały czas ostrzeżenia, numery i HP.
6. Rozegrajcie trzy próby z rzędu, w tym zwycięstwo i porażkę. Po wyniku wciśnij A. Sprawdź ten sam skład, pełne zdrowie, starty i pojedynczego strażnika. Zapisz błędy wraz ze sposobem odtworzenia.

| Gracz | Model i połączenie pada | Tylko własny bohater? | Odnaleziony po skrzyżowaniu? | Widać zapowiedź i efekty? | Czas na reakcję? |
|---|---|---|---|---|---|
| P1 | … | … | … | … | … |
| P2 | … | … | … | … | … |
| P3 | … | … | … | … | … |
| P4 | … | … | … | … | … |

- Przebieg pauzy, utraty urządzenia i restartu — …
- Obserwacje po porażce i proponowane konsekwencje w dalszej grze — …
- Ocena walki w czasie rzeczywistym i przyczyny trudności — …
- Rekomendacja po próbie wraz z uzasadnieniem — utrzymać czas rzeczywisty / poprawić i powtórzyć / rozważyć tury — …
- Decyzja właściciela, data i uwagi — …
