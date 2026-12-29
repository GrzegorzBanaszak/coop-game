# Sterowanie lokalne

Plan dla 1–4 graczy na jednym ekranie. Każdy gracz otrzymuje własny PlayerInput, indeks, oznaczenie i osobny pad. Poniższe przypisania Xbox są propozycją do testów.

| Input Action | Wejście | Warunek |
|---|---|---|
| Join | Start | Nieprzypisany pad i wolne miejsce w sesji. |
| Move | Lewy analog | Ruch względem ekranu z martwą strefą. |
| Attack | X | Podstawowy atak własnej postaci. |
| Pause | Start | Pad przypisany do gracza. |

Pojedyncze naciśnięcie Start przy dołączeniu nie może równocześnie wywołać pauzy. Celowanie, unik, interakcję i umiejętności dodamy wraz z odpowiednimi mechanikami.

## Próba z fizycznymi kontrolerami

W [MVP 0.1](MVP.md) dołączanie jest otwarte przed rundą. W trakcie walki można odzyskać swój pad. Przy M1.4 opisz akcje startu, ponowienia próby i powrotu do dołączania oraz pokaż podpowiedzi w grze.

1. Dołącz jednym padem. Sprawdź ruch w ośmiu kierunkach XY, zachowanie siły wychylenia, brak przyspieszenia po skosie i bezruch po puszczeniu analoga.
2. Dołącz trzy kolejne pady. Sprawdź unikalne oznaczenia oraz brak podwójnego dołączenia. Dodatkowe urządzenie nie może utworzyć piątej postaci.
3. Poruszaj i atakuj kolejno każdym padem. Sprawdź, czy reaguje wyłącznie powiązana postać.
4. Sprawdź pauzę i wznowienie. Odłącz jeden pad podczas ruchu. Sprawdź zatrzymanie postaci, komunikat i brak przejęcia jej przez inny pad.
5. Podłącz pad ponownie i sprawdź możliwość odzyskania tej samej postaci.
6. W cztery osoby jednocześnie odszukajcie swoje postacie, sprawdźcie widoczność zapowiedzi ataku pod efektami i spróbujcie zareagować na padach. Sprawdźcie, czy HUD nie zasłania postaci.

Oddziel wyniki symulacji od próby sprzętowej. Zapisz modele padów, wersję buildu, wynik oraz potwierdzenie właściciela w [PROGRESS.md](PROGRESS.md).
