# Etapy realizacji

Prototype korzysta z renderowania 32 PPU dla postaci i ośmiu kierunków chodu oraz biegu niezależnych od celowania. [Próba w grze](PROGRESS.md) obejmuje również małe okno i Full HD.

M3.A. Próba walki w [Prototype](../Assets/_Game/Scenes/Prototype.unity) obejmuje Nowicjusza i Nowicjuszkę z mieczami oraz Slime’a. Do oceny w grze pozostają skala, perspektywa i czytelność animacji przy czterech osobach.

**M2.6** · Kompilacja, 59/59 testów i build Windows PASS. **Próba czterech osób** pozostaje otwarta. [Raport odbioru](M2_RESULTS.md) zawiera wersję, parametry i checklistę.

Wyniki kolejnych prób i ograniczenia zapisujemy w [dzienniku prac](PROGRESS.md). Kryteria akceptacji określa sekcja 8 [AGENTS.md](../AGENTS.md).

## M0 — przygotowanie projektu

- [x] M0.1 — lokalny Git, LFS, reguły ignorowania i pierwszy commit.
- [x] M0.2 — siedem dokumentów projektu i spójne odwołania w instrukcjach.
- [x] M0.3 — sprawdzić import sprite’ów, skalę kafelka i ostrość obrazu przy powiększeniu.
  - Na Grid Rectangle sprawdzić kafel 16 × 16 px i klatkę 32 × 32 px przy 16 PPU (odpowiednio 1 i 2 jednostki na oś). Zweryfikować Point, brak mipmap i stratnej kompresji oraz Pixel Perfect Camera w ruchu przy 480 × 270 px i 1920 × 1080 (4×).
- [x] M0.4 — zapisać osobną scenę Prototype i otworzyć ją ponownie. Potwierdzić zachowanie Grid Rectangle i kamery ortograficznej skierowanej na XY.
- [x] M0.5 — sprawdzić kompilację i konsolę po wejściu i wyjściu z Play Mode.

- [x] M0.AI.1 — [lokalne CLI ComfyUI](COMFYUI.md) i pojedynczy test portretu na Anima Turbo.
- [x] M0.AI.2 — [spójność postaci](CHARACTER_CONSISTENCY.md), wersjonowane referencje, adapter V2, maskowana mimika i porównanie sześciu prób Eleny. Akceptacja grafik pozostaje ręczna.
- [x] M0.AI.3 — [automatyczna organizacja assetów](ASSET_ORGANIZATION.md), bezpieczna migracja, wersjonowanie, indeks i zatwierdzanie.
- [x] M0.AI.4 — [profile i benchmark Anima](MODEL_BENCHMARK.md), dziewięć obrazów Eleny. Niepełna telemetria portretów.

## M1 — prototyp lokalnej rozgrywki

Obowiązują szczegółowe [próby odbiorowe MVP 0.1](MVP.md). Po M1.2 powtórzyć test ścian, narożników i ruchu wzdłuż krawędzi Nowicjuszem. W M1.4 sprawdzić także porażkę, wynik jednoczesnych trafień i restart z zachowaniem składu.

- [x] M1.1 — ręcznie przygotowana prostokątna sala top-down 3/4. Sprawdzić kolizje przy każdej ścianie i w narożnikach.
- [x] M1.2 — prefabrykat Nowicjusza z tymczasową bronią i [wejście](CONTROLS.md). Sprawdzić dołączanie 1–4 padów, wyłączną kontrolę własnej postaci, ruch analogowy w ośmiu kierunkach bez przyspieszenia po skosie, pauzę i odzyskanie kontrolera. Testy wirtualne zaliczone. Próba fizyczna w M1.5.
- [x] M1.3 — oznaczenia i wspólna kamera. Rozstawić cztery postacie przy przeciwnych granicach i sprawdzić, czy cała walka mieści się w kadrze, znaczniki są rozpoznawalne i dolny HUD nie zakrywa postaci. Geometria i zrzut sprawdzone. Ocenę czterech osób zapisujemy w M1.5.
- [x] M1.4 — atak w czasie rzeczywistym, zdrowie i jeden przeciwnik. Sprawdzić obrażenia i pokonanie wroga solo oraz w grupie. Próby automatyczne solo i z czterema padami zaliczone.
- [ ] M1.5 — zapisać wyniki Edit Mode, Play Mode i konsoli. Uruchomić build Windows. Uzyskać potwierdzenie właściciela po próbie czterech fizycznych padów. Oddzielić wyniki symulacji od próby sprzętowej. [Raport i checklista](M1_RESULTS.md). Właściciel potwierdził ukończenie M1 i reakcję czterech osób. [Ustalenia M2.0](M2_PLAN.md).
  - Sprawdzić, czy cztery osoby jednocześnie odnajdują bohaterów, widzą zapowiedź ataku mimo efektów i mogą zareagować padem. Przed M2 zapisać obserwacje i rekomendację dotyczącą czasu rzeczywistego lub tur. Nie budować obu wariantów równolegle. Skutki porażki ocenić osobno.

## Po akceptacji M1

- [x] M2.2 — [Unik kierunkowy](M2_PLAN.md).

- [x] M2.1 — [Przewidywalne trafienia](M2_PLAN.md).

- [x] M2.0 — [Weryfikacja M1](M2_PLAN.md).

| Etap | Zakres | Próba odbiorowa |
|---|---|---|
| M2 | Po ocenie M1 dopracować wybrany model walki i AI | Sprawdzić trafienie, unik, zachowanie wroga, czytelność zapowiedzi i reakcje na atak. |
| M3 | Tworzenie Nowicjusza, wybór broni, później Wojownik, Mag lub Łucznik i współpraca | Rozegrać spotkanie różnymi składami i potwierdzić niezależny rozwój dwóch graczy. |
| M4 | Stała gildia z jednym NPC i zleceniem, losowanie gotowych komnat i połączeń | Dla tego samego seeda i wersji generatora odtworzyć układ. Sprawdzić zgodność drzwi, wspólne przejścia, bezpieczne starty czterech osób, osiągalność komnat i bossa oraz powrót i rozliczenie w gildii. |
| M5 | Poziom, statystyki, rangi, ekwipunek, zapis, gałęzie profesji, zadania i dialogi visual novel | Potwierdzić blokadę specjalizacji przed próbą, odblokowanie po jej zaliczeniu oraz zachowanie wyniku i wyposażenia po wczytaniu. |
| M6 | Wydanie | Sprawdzić wydajność, dostępność, licencje i build Windows. |
