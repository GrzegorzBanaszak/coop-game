# Kierunek graficzny

Oryginalny pixel art 2D top-down 3/4 w średniowiecznym fantasy w klimacie isekai. Jasne, przytulne miasta i wioski kontrastują z niebezpiecznymi lochami. Kamienne krypty i ciemne korytarze rozświetlają pochodnie oraz magia. Sylwetki i oznaczenia czterech bohaterów muszą pozostać czytelne na tle posadzki.

Pokaż podłogę, fronty ścian i twarze. Prowadź krawędzie sal poziomo i pionowo. Buduj głębię rysunkiem i sortowaniem według Y przy stopach. Moonlighter jest odniesieniem dla perspektywy, skali i czytelności pikseli. Postacie, potwory, lokacje i interfejs projektujemy samodzielnie.

## Parametry do sprawdzenia na prototypie

| Element | Punkt wyjścia |
|---|---|
| Podłoga | Grid Rectangle, 16 × 16 px przy 16 PPU, czyli 1 × 1 jednostkę świata. |
| Bohater | Klatka 32 × 32 px przy 16 PPU zajmuje 2 × 2 jednostki. Pivot i mała kolizja przy stopach. Początkowo cztery kierunki animacji lub grafika zastępcza. |
| Kamera | W Prototype kamera Pixel Perfect renderuje 960 × 540 px przy 32 PPU. Przy 1920 × 1080 każdy piksel postaci zajmuje 2 × 2 px, a piksel kafla 4 × 4 px. HUD używa siatki 480 × 270. |
| Import | Przezroczysty PNG, Point, mipmapy wyłączone, bez stratnej kompresji. |

## Wspólny ekran

P1 czerwony, P2 niebieski, P3 zielony, P4 żółty. W [MVP 0.1](MVP.md) numer nad głową powtórz przy zdrowiu w HUD. Zachowaj oznaczenie po zmianie profesji. W dolnym pasie 32 px poza obszarem ruchu pokaż broń, zdrowie i zasób każdego aktywnego gracza. W pierwszej sali obejmij całą walkę. Sprawdź, czy efekty nie zasłaniają zapowiedzi ataku.

W dialogach visual novel umieść duży portret i warianty emocji na osobnej warstwie UI, obok imienia i tekstu rozmówcy.

## Kontrola spójności

1. Porównaj kąt widzenia, kontur, paletę i kierunek światła z zaakceptowanymi zasobami.
2. Ułóż sąsiednie kafelki, sprawdź szczeliny i przejście bohatera przed oraz za ścianą. Rozdziel podłogę, ściany, przesłony i dekoracje.
3. Odtwórz animację w miejscu i sprawdź, czy stopy nie przesuwają się między klatkami.
4. Sprawdź Pixel Perfect Camera w ruchu i widoczność czterech postaci i HUD przy bazowej rozdzielczości. Zapisz wyniki w [rejestrze](ASSET_REGISTRY.md).

Na M1 wystarczą grafiki zastępcze. Ostateczna paleta i rozmiary wymagają oceny prototypu. Płatne generacje wymagają uzgodnienia budżetu.
