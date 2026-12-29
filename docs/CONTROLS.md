# Sterowanie lokalne

**Prototype M2** · R2 / RT atakuje, L2 / LT osłania, × / A wykonuje unik. Przyciski □ / X, △ / Y, ○ / B i R1 / RB wybierają pocisk, obszar, cios i leczenie. Prawy analog przesuwa cel obszaru, R2 / RT zatwierdza, L1 / LB anuluje. [Stan prób](M2_RESULTS.md).

W scenie Prototype każdy z 1–4 graczy ma własny PlayerInput. Mapy Lobby i Gameplay korzystają z [Training.inputactions](../Assets/_Game/Settings/Training.inputactions). Podpowiedzi używają oznaczeń Xbox.

| Input Action | Wejście | Warunek |
|---|---|---|
| Join | Start | Wolny pad w lobby lub przejęcie brakującego miejsca. |
| Move | Lewy analog | Ruch względem ekranu z martwą strefą. |
| Attack | X | Cios przed siebie w ostatnim kierunku ruchu. Podczas zapowiedzi można wyjść poza okrąg. |
| Dodge | B | W walce lewy analog wskazuje kierunek. Przy neutralnej gałce obowiązuje ostatni kierunek, po starcie w dół. |
| Pause | Start | Przypisany pad w lobby lub w walce. Kolejne naciśnięcie wznawia grę. |
| Ready | A | Dowolny gracz rozpoczyna rundę lub powtarza próbę po wyniku. |
| Leave | B | W lobby, pauzie lub po wyniku zwalnia wszystkie miejsca. |

Pojedyncze naciśnięcie Start przy dołączeniu nie może równocześnie wywołać pauzy. Celowanie, interakcję i umiejętności dodamy wraz z odpowiednimi mechanikami.

Unik trwa 0,2 s przy 9 polach/s. Kolejny jest dostępny po 0,8 s od startu. Ściany ograniczają ruch, obrażenia obowiązują przez cały czas. Jednoczesne B i X wybiera unik, jeśli jest gotowy. Podczas przygotowania i aktywnego ciosu B przepada. W końcowej przerwie po ciosie można wykonać unik. X podczas uniku przepada. Pauza i utrata pada zatrzymują ruch i zegary. Ponowienie czyści stan i oczekujące akcje.

## Próba z fizycznymi kontrolerami

Po utracie połączenia gra czeka i pokazuje numer brakującego gracza. Przywróć pad lub naciśnij Start na wolnym urządzeniu. Jeżeli brakuje kilku urządzeń, przypisuj je w kolejności numerów na ekranie. Po wymianie poprzedni pad traci swoje miejsce. Pełny [protokół próby](M1_RESULTS.md) obejmuje również odłączenie podczas zapowiedzi.

1. Dołącz jednym padem. Sprawdź ruch w ośmiu kierunkach XY, zachowanie siły wychylenia, brak przyspieszenia po skosie i bezruch po puszczeniu analoga.
2. Dołącz trzy kolejne pady. Sprawdź unikalne oznaczenia oraz brak podwójnego dołączenia. Dodatkowe urządzenie nie może utworzyć piątej postaci.
3. Poruszaj i atakuj kolejno każdym padem. Sprawdź, czy reaguje wyłącznie powiązana postać.
4. Sprawdź pauzę i wznowienie. Odłącz jeden pad podczas ruchu. Sprawdź zatrzymanie postaci, komunikat i brak przejęcia jej przez inny pad.
5. Podłącz pad ponownie i sprawdź możliwość odzyskania tej samej postaci.
6. W cztery osoby jednocześnie odszukajcie swoje postacie, sprawdźcie widoczność zapowiedzi ataku pod efektami i spróbujcie zareagować na padach. Sprawdźcie, czy HUD nie zasłania postaci.

Oddziel wyniki symulacji od próby sprzętowej. Zapisz modele padów, wersję buildu, wynik oraz potwierdzenie właściciela w [PROGRESS.md](PROGRESS.md).
