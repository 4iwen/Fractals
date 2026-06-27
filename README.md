# Fractals

Interaktivní prohlížeč fraktůlů napsaný v C# v Godot Enginu.

![Showcase](showcase.gif)
![Showcase](showcase1.gif)

## Uživatelská dokumentace

### Instalace

Dva způsoby jak spustit projekt:

1) Godot Engine
- Nainstalujte Godot Engine 4.5.1 (Mono/C# verze). 
- Otevřete projekt v Godotu.
- Spusťte hlavní scénu `res://Scenes/Main.tscn`.

2) Exportovaný spustitelný soubor
- Repositář obsahuje spustitelné soubory pro Windows, Linux a macOS v adresáři `Export`

### Ovládání
- Panning: táhnutí tlačítkama myši nebo W, A, S, D
- Zoom: kolečko myši nebo Q, E, +, -
- Shift = rychlejší pohyb
- UI:
  - Změna typu fraktálu
  - Počet iterací v shaderu
  - Julia: nastavení komplexní a reálné části
  - Multibrot: nastavení exponentu
  - Barevné schéma, posun barev a vyhlazení
  - Reset

## Programátorská dokumentace

### Použité technologie
- Godot Engine 4.5.1
- C\#
- Godot Shading Language

### Algoritmy a implementace
- Escape-time metoda pro vykreslování fraktálů.
- Fraktály jsou vypočítávány v fragment shaderu pro maximální výkon.

### Hlavní soubory
- `Shaders/Fractal.gdshader` - fragment shader počítající fraktály.
- `Scripts/FractalController.cs` - skript obshluhující interakci, panning/zoom, aktualizace parametrů shaderu.
- `Scripts/UIController.cs` - skript obsluhující uživatelské rozhraní.
- `Scripts/FractalType.cs` - enum typů fraktálů.
- `Scripts/LabelWithIcon.cs` - jednoduchá UI komponenta pro label s ikonou.
