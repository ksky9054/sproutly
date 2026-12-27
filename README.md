<img src="assets/sproutly.png" width="80" alt="Sproutly">

# Sproutly

[Download for Windows](https://github.com/ksky9054/sproutly/releases/latest/download/Sproutly.exe) | [Releases](https://github.com/ksky9054/sproutly/releases) | [Русский](README.ru.md)

Sproutly harvests crops and plants seeds in Magic Garden on the Discord desktop app for Windows. It reads game prompts locally and sends keystrokes and mouse clicks to Discord.

<img src="assets/harvest-en.png" width="49%" alt="Harvest settings"> <img src="assets/plant-en.png" width="49%" alt="Planting settings">

## Getting started

1. Press F10 to close any older version, then run `Sproutly.exe`.
2. Play in English or Russian. Sproutly detects the language of each prompt. Choose either language for the app menu using RU/EN.
3. Maximize Discord and click inside the game to move focus away from chat. Keep the field and controls visible. Check the grid carefully if your display differs from 1920x1080 at 100% scaling.

## Harvesting

Stand on the field and press F2. If the grid is off, press F5 to realign it. Try F6 on one ripe crop before pressing F8 to start a run. Uncheck **Both fields** to stay on one field.

Sproutly takes photos of new crops for the journal. When the bag reaches 100/100, it looks for the button to sell crops. **Sales are final.** Sproutly skips paid growth prompts it recognizes. It can misread a prompt, so watch the game and press F9 or Esc to stop.

## Planting

Select seeds in the bag and start anywhere on the field. Press Ctrl + F6 to plant once or Ctrl + F8 to plant up to the limit on the Planting tab. Sproutly moves directly to the nearest visible patch of bare soil and checks for the Plant button. It can miss tiles hidden by the character or game controls. Zoom out if part of the bed is off screen.

## Planned fixes

- Pause field tracking while the camera is open and resume after the photo. For now, close the camera and press F8 if the route stops.
- Improve hold detection on gold and rainbow crops. A missed pick can stop a run.

## How button recognition works

Starting with 1.1.0, Sproutly checks button text against built-in samples. These work without language packs. If there is no match, Sproutly tries any English and Russian OCR engines already installed in Windows. If it cannot identify the plant, sell crops or hold-to-harvest prompt, it skips that action.

English prompts have been tested on sample images. Button text and placement may differ in the game. Try planting one seed with Ctrl + F6 before starting a full run.

Sproutly can miss crops hidden behind your character. Rainbow harvesting still needs verification in the game. Only use Sproutly where automation is allowed.

## Hotkeys

| Key | Action |
| --- | --- |
| F2 | Toggle grid |
| F3 | Mark top left corner |
| F4 | Mark bottom right corner |
| F5 | Realign grid |
| F6 | Pick one crop |
| F7 | Move right |
| F8 | Start or resume harvesting |
| Ctrl + F6 | Plant one seed |
| Ctrl + F8 | Plant on empty tiles |
| F9 / Esc | Stop |
| F10 | Quit |

## Build

On Windows x64 with the .NET Framework 4.8 Developer Pack installed, run this command in PowerShell from the project root. It builds `bin/Sproutly.exe` and tests grid detection, routing and prompt recognition on sample data, then repeats the tests with Windows OCR disabled. Use `-Preview` instead of `-Test` to update the screenshots.

```powershell
.\build.ps1 -Test
```

[MIT License](LICENSE)

Sproutly is an independent project. It is not affiliated with Discord or Magic Garden.
