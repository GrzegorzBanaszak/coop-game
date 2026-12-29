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
