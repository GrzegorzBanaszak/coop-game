# M2 — wyniki prób

Unity 6000.7.1f1, Prototype, Windows. Próby Input System korzystają z wirtualnych urządzeń. Automatyzacja obejmuje logikę gry i integrację ze sceną.

## M2.A — PASS

Początkowo 25/27. Po przeniesieniu sprawdzenia ataku z lobby do walki i synchronizacji odczytu kierunku powtórzono regresję M1, M2.1, M2.2 i osiem prób twin-stick. Edit Mode + Play Mode 35/35, kompilacja PASS, konsola 0 błędów i ostrzeżeń. Identyfikator Pipeline `fe378abb77f748c4aaeb105cecd74bf1`.

Osłona działa na granicy ±60° włącznie i spowalnia o połowę. Zaokrąglamy końcowe obrażenia do najbliższego całego HP. Przy redukcji 70% strażnik zadaje 0 zamiast 1 HP w sektorze. Test 10 HP daje 3 z przodu i na granicy oraz 10 poza nią. Cios od tyłu zadaje pełne obrażenia.
