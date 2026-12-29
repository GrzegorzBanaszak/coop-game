# Pc Coop Game — koncepcja gry

Roboczy tytuł RPG na Windows PC. W autorskim świecie średniowiecznego fantasy w klimacie isekai 1–4 osoby grają lokalnie na jednym ekranie, każda na własnym padzie. MVP nie wymaga sieci ani kont. Widok 2D top-down 3/4 pokazuje podłogę, fronty ścian i twarze postaci.

## Od zlecenia do rozliczenia

Jasne, przytulne miasta i wioski dają wytchnienie po niebezpiecznych lochach. Osady i gildie mają stały układ oraz powracających NPC. W gildii gracze sprawdzają rangę poszukiwacza, podejmują próby profesji, przyjmują zlecenie i po wyprawie rozliczają jego wynik.

Na każdą wyprawę generator losuje dobór wcześniej przygotowanych komnat i układ połączeń. Przy rozwidleniu drużyna wybiera dalszą drogę i wspólnie przechodzi przez drzwi.

**Przykładowa trasa**

Gildia → wejście do lochu → walka → rozwidlenie → nagroda lub starcie z elitą → boss → powrót do gildii i rozliczenie.

Rozmowy fabularne mają formę visual novel. Gracze widzą duży portret rozmówcy, jego imię i tekst wypowiedzi. Sposób zatwierdzania wyborów przez grupę pozostaje otwarty.

## Rozwój bohatera

Każdy gracz tworzy Nowicjusza i na początku wybiera wyłącznie broń. Później wybiera profesję Wojownika, Maga lub Łucznika. Każda gałąź prowadzi do dalszych specjalizacji. Część odblokowuje sam postęp, inne wymagają ukończenia zadania. Im rzadsza profesja zadaniowa, tym trudniejsza próba.

| Element | Co opisuje |
|---|---|
| Poziom postaci | Ogólny postęp bohatera |
| Statystyki | Bieżące wartości cech bohatera |
| Ranga gildii | Pozycję poszukiwacza w gildii |
| Odblokowane profesje | Dostępne ścieżki rozwoju danej postaci |

Progi liczbowe i warunki zmiany gałęzi pozostają otwarte.

## Pierwszy grywalny scenariusz i decyzje

[MVP 0.1 „Próba gildii”](MVP.md) obejmuje trening z jednym strażnikiem. Reset rundy dotyczy tylko treningu. Stała siedziba gildii i zlecenia pojawią się w M4.

W [M1](ROADMAP.md) Nowicjusze z tymczasową bronią walczą z jednym przeciwnikiem w ręcznie przygotowanej sali. Spotkanie musi być wykonalne solo i w grupie. Testujemy tylko czas rzeczywisty. Cztery osoby powinny jednocześnie odnaleźć swoich bohaterów, dostrzec zapowiedź ataku i zdążyć z reakcją na padzie.

Przed M2 zapisz obserwacje i rekomendację dotyczącą czasu rzeczywistego lub tur. Oba warianty pozwalają proceduralnie łączyć komnaty. Osobną decyzją są skutki porażki dla postępów, wyposażenia i profesji. Do ustalenia pozostają też celowanie, przywracanie bohaterów i przyjazny ogień.
