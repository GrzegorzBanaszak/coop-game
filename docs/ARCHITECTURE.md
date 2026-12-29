# Architektura C# w Unity

Unity 6, C#, Universal 2D, URP 2D Renderer i Unity Input System. Poniższy podział opisuje plan M1. Komponenty powstaną stopniowo w `Assets/_Game/Scripts/`.

| Katalog | Odpowiedzialność |
|---|---|
| Input | PlayerInputManager obsługuje dołączanie. PlayerInput na prefabrykacie przekazuje akcje przypisanej postaci. |
| Player | Ruch względem ekranu i obsługa kolizji 2D. Punkt stóp wyznacza kolejność rysowania. |
| Camera | Wspólna kamera ortograficzna korzysta z listy aktywnych bohaterów i granic komnaty. |
| Dungeon | Tilemap na Grid Rectangle, warstwy ścian i podłogi, kolizje i punkty startowe. |
| Combat | Atak przekazuje obrażenia do osobnego komponentu zdrowia. Zmiana zdrowia i pokonanie są zdarzeniami. |
| Enemies | Zachowanie przeciwnika korzysta ze wspólnej logiki obrażeń. |
| UI | Oznaczenie gracza, stan połączenia i pauzy. |

## Granice M1

[Specyfikacja MVP](MVP.md) określa parametry do edycji w Inspectorze. Rozdziel dołączanie, walkę i wynik. Ustal skład przy starcie rundy. Przy restarcie resetuj stan walki bez ponownego tworzenia graczy i subskrypcji.

Jedna ręcznie przygotowana prostokątna sala top-down 3/4, 1–4 Nowicjuszy z tymczasową bronią i jeden przeciwnik. Testujemy czas rzeczywisty. Generator, gildia, rozwój profesji i drugi wariant walki są poza zakresem M1.

- Po martwej strefie przenieś wejście bezpośrednio na XY. Ogranicz długość wektora do 1, zachowując słabsze wychylenia. Sprawdź osiem kierunków ruchu przy czterech kierunkach animacji lub grafice zastępczej.
- Przy 16 PPU kafel 16 × 16 px zajmuje jednostkę na oś, klatka 32 × 32 px dwie. Kolizję dopasuj do stóp niezależnie od klatki. Rozdziel podłoże, kolizje i przesłony. Sortuj postacie i przeszkody według Y przy podstawie.
- Importuj grafikę świata z filtrem Point, bez mipmap i stratnej kompresji. Kamerę skieruj prostopadle do XY. Sprawdź Pixel Perfect Camera w ruchu przy 480 × 270 px i 1920 × 1080 (4×). Dobierz skalę po ocenie widoczności czterech graczy.
- Obejmij całą walkę. Zarezerwuj dolny pas poza zasięgiem ruchu na broń, zdrowie i zasób aktywnych graczy. Powiąż [kolory i znaczniki](ART_STYLE.md) z indeksem gracza niezależnie od profesji. Zachowaj czytelność zapowiedzi ataku pod efektami.

W późniejszych dialogach portrety trafią na osobną warstwę UI. Planowane narzędzia opisuje [rejestr](ASSET_REGISTRY.md).

## Stan i zależności

W Prototype warstwy Floor i Walls są wizualnymi Tilemapami. Cztery statyczne BoxCollider2D w Grid/Collisions wyznaczają granice. Przy zmianie wymiarów dopasuj je do kafli. Punkty Grid/SpawnPoints/P1–P4 określają starty. Ruch Nowicjusza ma korzystać z Rigidbody2D i Collider2D zgodnie z wyborem właściciela.

Każda instancja bohatera ma własny stan wejścia i zdrowia. Definicje współdzielone można przechowywać w ScriptableObjects. Bieżące punkty zdrowia należą do instancji. Referencje przypisujemy w edytorze, a listę graczy aktualizujemy przy dołączeniu i opuszczeniu sesji. Utrata urządzenia wymaga osobnej obsługi zgodnie z [planem sterowania](CONTROLS.md).

## Narzędzia poza grą

Codex uruchamia [CLI ComfyUI](COMFYUI.md) z Tools/AssetGenerator. Definicje i grafy w AI są odseparowane od Unity. REST obsługuje kolejkę i pliki, WebSocket służy do diagnostyki. Tylko zatwierdzony PNG trafia do Assets przez promote. Gra odpowiada za prezentację, dialogi i UI bez zależności od serwera, modeli lub Pythona.

## Testy

W `Assets/_Game/Tests/EditMode/` sprawdzamy obliczanie obrażeń, granice zdrowia i limit graczy. W `PlayMode/` sprawdzamy instancje prefabrykatów, izolację wejść, kolizje i kadr. Wynik sprzętowy zapisujemy osobno w [dzienniku](PROGRESS.md).
