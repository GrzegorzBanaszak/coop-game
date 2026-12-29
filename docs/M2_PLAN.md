# M2 — walka i zachowanie przeciwnika

**Stan techniczny M2** · M2.A, M2.3, M2.B, M2.4 i seria automatyczna M2.5 wykonane. **Próba czterech osób** pozostaje otwarta. [Raport odbioru](M2_RESULTS.md) zawiera wersję, parametry i checklistę.

**Cel gracza** — kiedy wróg przygotowuje cios, każdy z 1–4 graczy potrafi rozpoznać zagrożenie, zejść z linii ataku i wykorzystać okazję do kontry. Po trafieniu wiadomo, kto otrzymał obrażenia i dlaczego.

**Zakres** — istniejąca sala Prototype, Nowicjusz, tymczasowa broń, jeden przeciwnik i wspólna kamera. Zachowujemy obsługę padów i zasady zakończenia walki z M1. Wybór broni i klasy pozostają w M3. Nie dodajemy kolejnych lokacji, ekwipunku, zapisu ani docelowych grafik.

## M2.0 — potwierdzenie kierunku po M1

- [x] Sprawdź M1_RESULTS.md, PROGRESS.md i nowsze ustalenia właściciela. W przekazanej roadmapie M1.5 jest odhaczone, lecz opis nadal wskazuje oczekiwanie na próbę sprzętową. Jeżeli wynik już istnieje, uzupełnij odwołanie bez powtarzania próby.
- [x] Zapisz, czy cztery osoby odnajdują bohaterów, widzą zapowiedź i zdążają zareagować. Oddziel problem sterowania, kadru lub efektów od problemu tempa walki.
- [x] Odnotuj wybór modelu walki i uzasadnienie. Skutki porażki oceń osobno. Przy braku wyniku przygotuj scenariusze testów i poproś o brakującą decyzję przed wdrożeniem mechanik zależnych od modelu.
- [x] Przeczytaj sekcję 8 AGENTS.md oraz odpowiednie wymagania MVP.md i CONTROLS.md. Zapisz wynik testów bazowych M1 przed pierwszą zmianą.

**29.12.2026** — Właściciel zatwierdził M1, czas rzeczywisty i kierunkowy unik B. Wszyscy czterej gracze odnajdywali bohaterów, widzieli zapowiedź i zdążali reagować. [Wyniki bazowe i porażka](PROGRESS.md).

**Decyzja** — dalszy plan zakłada utrzymanie czasu rzeczywistego z M1. Jeśli wybrano tury, przeplanuj M2.1–M2.5 dla tego jednego wariantu. Nie implementuj obu.

## M2.1 — przewidywalne trafienia

- [x] Prześledź działanie dotychczasowego ataku. Zachowaj sprawdzone reguły M1, w tym wynik jednoczesnych trafień. Uzupełnij brakujące fazy przygotowania, aktywnego trafienia i powrotu do gotowości.
- [x] Ustal, kiedy zapamiętywany jest kierunek, zasięg i obszar ciosu. Tylko faza aktywna zadaje obrażenia. Jeden zamach może trafić każdy uprawniony cel najwyżej raz, również przy kilku colliderach.
- [x] Umieść parametry w istniejącym mechanizmie konfiguracji projektu. Dodaj opcjonalny podgląd obszaru trafienia w edytorze.

**Odbiór** — testy celu tuż wewnątrz i na zewnątrz zasięgu, celu za plecami przy ataku kierunkowym, kilku klatek kontaktu, ponownego ataku oraz jednoczesnego trafienia. Porównaj zmianę HP z oczekiwanym wynikiem.

## M2.2 — unik i odzyskanie kontroli

- [x] Najpierw sprawdź, czy zwykłe zejście z obszaru ataku daje czas na reakcję. Jako proponowane rozszerzenie przetestuj krótki unik kierunkowy, jeśli jest zgodny z ustaleniami projektu. Nie przypisuj zajętego przycisku.
- [x] Dla osobnej akcji ustal kierunek przy neutralnej gałce, czas ruchu, odnowienie i relację z atakiem. Pierwszą próbę wykonaj bez nietykalności, aby ocenić faktyczne opuszczenie obszaru.
- [x] Zachowaj kolizje, niezależne wejście i pauzę. Przy restarcie usuń stan trwającego uniku i zaległe wejścia.

**Odbiór** — wyjście ze strefy przed ciosem chroni przed obrażeniami. Pozostanie w strefie w fazie aktywnej skutkuje trafieniem. Sprawdź ścianę, narożnik, ruch po skosie, szybkie powtórzenia i odłączenie kontrolera. Pozostali gracze zachowują kontrolę zgodnie z zasadami pauzy z M1.

## M2.3 — jeden przeciwnik z czytelnym zachowaniem

- [ ] Wróg wybiera aktywnego gracza, podchodzi na dystans ataku, zapowiada cios, atakuje, a następnie przez chwilę pozostaje odsłonięty. Po porażce przestaje zadawać obrażenia.
- [ ] Zacznij od najbliższego aktywnego gracza. Przy podobnym dystansie utrzymaj obecny cel. Rozstrzygaj remisy w powtarzalny sposób.
- [ ] Na początku zapowiedzi zablokuj kierunek i obszar ciosu. Jeśli gracz odejdzie, wróg może chybić. Jeśli cel przestanie być aktywny, dokończ cios w oznaczonym miejscu lub anuluj go zgodnie z udokumentowaną regułą. Nie przekierowuj go nagle na inną postać.
- [ ] Po zakończeniu ataku ponownie oceń cele. Sprawdź brak aktywnych graczy, pauzę oraz restart.

**Odbiór** — dwóch graczy zamienia się miejscami podczas zapowiedzi. Obszar pozostaje w miejscu. Przy czterech graczach w podobnej odległości wróg podejmuje decyzję i kończy atak. Po chybieniu Nowicjusz ma czas na kontrę.

## M2.4 — czytelność i reakcja na cios

- [ ] Wykorzystaj ten sam kształt i kierunek dla ostrzeżenia i wykrywania trafienia. Odróżnij przygotowanie od momentu ciosu kształtem lub zmianą animacji. Kolor pełni funkcję pomocniczą.
- [ ] Dodaj krótki sygnał otrzymania obrażeń, np. błysk postaci i zmianę HP. Chybienie nie może wywoływać efektu trafienia. Nie zasłaniaj oznaczeń P1–P4.
- [ ] Sprawdź grupę w jednym miejscu, przeciwnika przy dolnym HUD oraz rozstawienie po narożnikach. Oceń obraz przy 480 × 270 i 1920 × 1080 w ruchu.

**Odbiór** — porównaj zapowiedź z podglądem trafienia. Zachowaj zrzuty przygotowania, aktywnego ciosu i reakcji. Czytelność w ruchu oceniają gracze podczas M2.6.

## M2.5 — strojenie walki

Poniższe wartości są propozycją do pierwszej próby. Zapisz istniejące wartości z M1 i użyj ich jako punktu odniesienia. Zmieniaj jeden parametr na serię.

| Parametr | Punkt startowy | Co obserwować |
|---|---:|---|
| Zapowiedź wroga | 0,7 s | Czy gracz rozpoznaje atak i wychodzi ze strefy? |
| Aktywna faza ciosu | 0,12 s | Czy trafienie pokrywa się z widocznym ciosem? |
| Przerwa po ataku | 0,6 s | Czy można wykonać kontrę? |
| Czas osobnego uniku, jeśli wybrany | 0,2 s | Czy gracz kontroluje pozycję końcową? |
| Odnowienie uniku, jeśli wybrany | 0,8 s | Czy ciągłe wciskanie przycisku zastępuje reakcję? |

- [ ] Dla 1, 2 i 4 graczy wykonaj po trzy krótkie starcia w tej samej sali. Uwzględnij próbę bez uniku, próbę świadomego unikania i próbę swobodnej walki.
- [ ] Zapisz liczbę ataków wroga, trafienia, udane zejścia z obszaru, czas starcia i przypadki niezrozumiałych obrażeń. Jeśli grupa pokonuje wroga przed pierwszym atakiem, zapewnij osobną próbę z opóźnionym atakiem graczy.
- [ ] Zachowaj wybrany zestaw parametrów z krótkim uzasadnieniem. Nie dodawaj skalowania trudności bez wyników wskazujących taką potrzebę.

## M2.6 — regresja, build Windows i odbiór

| Próba | Oczekiwany wynik | Sposób sprawdzenia |
|---|---|---|
| Granice faz ataku, wiele colliderów | Brak obrażeń poza fazą aktywną i podwójnych trafień | Edit Mode / Play Mode |
| Zejście ze strefy, zmiana celu, kontra | Wróg może chybić, a cios jest zgodny z zapowiedzią | Play Mode |
| 1–4 kontrolery, w tym 3 graczy | Każdy steruje własną postacią | Play Mode, pady wirtualne |
| Pauza w trakcie zapowiedzi i utrata pada | Brak niekontrolowanego upływu faz, poprawne odzyskanie sterowania | Play Mode i sprzęt |
| Ściany, narożniki, HUD i wspólna kamera | Brak przenikania i zasłaniania bohaterów | Play Mode i ocena obrazu |
| Porażka, jednoczesne trafienie, restart | Wynik zgodny z M1, zachowany skład, brak starych trafień po restarcie | Play Mode |
| Uruchomienie buildu Windows | Pełne starcie i restart bez nowych błędów konsoli lub logu | Windows |
| Cztery osoby i cztery fizyczne pady | Każda osoba rozpoznaje postać, zagrożenie i moment reakcji | Potwierdzenie właściciela |

### Formularz próby sprzętowej

Zagrajcie najpierw blisko siebie, następnie przy granicach sali. Po obu próbach każda osoba odpowiada osobno. Zapisz konkretną sytuację, jeśli odpowiedź brzmi „nie”.

| Gracz | Odnajduję postać | Widzę zagrożony obszar | Mogę zareagować | Rozumiem otrzymane obrażenia | Uwagi |
|---|---|---|---|---|---|
| P1 | | | | | |
| P2 | | | | | |
| P3 | | | | | |
| P4 | | | | | |

### Warunki zamknięcia

- [ ] Zapisz w M2_RESULTS.md wersję buildu, konfigurację, wyniki, odnośniki do logów i oddzielne sekcje dla symulacji oraz sprzętu. Stosuj PASS, FAIL, BLOCKED, NOT RUN lub PENDING HUMAN VALIDATION.
- [ ] Usuń błędy blokujące odbiór i ponów dotknięte próby. Dla odpowiedzi „nie” zapisz przyczynę oraz wynik ponownej próby.
- [ ] Uzupełnij PROGRESS.md, ROADMAP.md i w razie zmian sterowania CONTROLS.md. Zweryfikuj zgodność z sekcją 8 AGENTS.md. Zapisz decyzję właściciela o przejściu do M3.

## Organizacja pracy w Codex

Proponowany podział zakłada maksymalnie dwóch podagentów jednocześnie, jeśli skonfigurowano te role. Koordynator odpowiada za integrację. Jedna osoba lub jeden agent steruje edytorem Unity w danym momencie.

| Kolejność | Wykonawca | Zakres równoległy |
|---|---|---|
| M2.0 | Koordynator | Sprawdzenie decyzji i ustalenie zakresu |
| M2.1–M2.2 | gameplay | qa przygotowuje przypadki testowe w osobnych plikach |
| M2.3–M2.4 | gameplay | ui-ux tworzy ostrzeżenia na podstawie uzgodnionych danych ataku |
| M2.5–M2.6 | Koordynator lub unity | qa analizuje wyniki, właściciel potwierdza próbę sprzętową |

## Prompt startowy do wklejenia w Codex

```text
Przeczytaj M2_PLAN.md, AGENTS.md i odpowiednie części dokumentacji
projektu. Zacznij od M2.0. Zweryfikuj aktualny wynik M1.5 oraz
decyzję o modelu walki. Jeśli decyzja jest już potwierdzona,
nie pytaj ponownie. Jeśli brakuje potwierdzenia, przygotuj
niezależne testy bazowe i wskaż, jakiej decyzji potrzebujesz.

Po potwierdzeniu czasu rzeczywistego wykonaj M2.1–M2.6 zgodnie
z planem. Jeśli wybrano tury, dostosuj plan do tej decyzji
przed implementacją. Nie rozwijaj obu wariantów.

Użyj dostępnych ról gameplay, qa, ui-ux i unity według planu.
Maksymalnie dwóch podagentów jednocześnie. Przy braku delegowania
wykonaj zadania kolejno. Zachowaj istniejące zmiany użytkownika.
Nie uruchamiaj płatnego generowania grafik.

Zintegruj zmiany, wykonaj testy i uruchom build Windows,
jeśli środowisko na to pozwala. Zapisz rzeczywiste wyniki
i listę prób dla właściciela. Nie zastępuj próby fizycznych
padów symulacją. Nie rozpoczynaj M3.
```
