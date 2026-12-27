<img src="assets/sproutly.png" width="80" alt="Sproutly">

# Sproutly

[English](#english) | [Русский](#русский) | [Releases](https://github.com/ksky9054/sproutly/releases)

## Русский

Sproutly собирает урожай и сажает семена в Magic Garden в настольном Discord для Windows. Программа читает подсказки на экране через Windows OCR и управляет мышью и клавиатурой. Распознавание работает на компьютере.

<img src="assets/harvest-ru.png" width="49%" alt="Настройки сбора"> <img src="assets/plant-ru.png" width="49%" alt="Настройки посадки">

### Первый запуск

1. Закрой старую версию клавишей F10 и запусти `Sproutly.exe`.
2. В Magic Garden выбери русский язык. Для чтения подсказок нужен русский пакет распознавания текста Windows. Переключатель RU/EN меняет только язык Sproutly.
3. Разверни Discord и щёлкни по игре, чтобы клавиши не срабатывали в чате. Оставь поле и кнопки игры на виду. При разрешении, отличном от 1920x1080, или масштабе, отличном от 100%, сетка может сместиться.

### Сбор

Встань на грядку и нажми F2. Если сетка не совпадает с клетками, нажми F5. Попробуй собрать один спелый плод клавишей F6. Чтобы пройти всё поле, нажми F8. Для сбора на одной грядке сними галочку «Оба поля».

Sproutly фотографирует новые плоды для журнала. Когда сумка заполняется до 100/100, программа ищет кнопку продажи урожая. **Продажу нельзя отменить.** Если программа распознаёт предложение ускорить рост за игровую валюту, она пропускает его. Распознавание может ошибиться. Следи за игрой и нажми F9 или Esc, если что-то пошло не так.

### Посадка

Встань на свободную клетку и выбери семена в сумке. На вкладке «Посадка» задай лимит семян. Когда в игре появится кнопка «Посадить», нажми Ctrl + F6 для одной клетки или Ctrl + F8 для свободных клеток текущего поля.

Если растение закрыто персонажем, программа может его пропустить. Сбор радужных плодов и посадку нескольких семян подряд ещё нужно проверить в игре. Используй Sproutly только там, где разрешена автоматизация.

## English

Sproutly harvests crops and plants seeds in Magic Garden on the Discord desktop app for Windows. It reads game prompts locally with Windows OCR and sends keystrokes and mouse clicks to Discord.

<img src="assets/harvest-en.png" width="49%" alt="Harvest settings"> <img src="assets/plant-en.png" width="49%" alt="Planting settings">

### Getting started

1. Press F10 to close any older version, then run `Sproutly.exe`.
2. Set Magic Garden to Russian and install Russian text recognition for Windows. The RU/EN switch only changes the language of Sproutly.
3. Maximize Discord and click inside the game to move focus away from chat. Keep the field and controls visible. Check the grid carefully if your display differs from 1920x1080 at 100% scaling.

### Harvesting

Stand on the field and press F2. If the grid is off, press F5 to realign it. Try F6 on one ripe crop before pressing F8 to start a run. Uncheck **Both fields** to stay on one field.

Sproutly takes photos of new crops for the journal. When the bag reaches 100/100, it looks for the button to sell crops. **Sales are final.** Sproutly skips paid growth prompts it recognizes. It can misread a prompt, so watch the game and press F9 or Esc to stop.

### Planting

Stand on an empty tile and select seeds in the bag. Set the seed limit on the Planting tab. When the game shows «Посадить», press Ctrl + F6 to plant once or Ctrl + F8 to plant on empty tiles in the current field.

Sproutly can miss crops hidden behind your character. Rainbow harvesting and planting several seeds in a row still need testing in the game. Only use Sproutly where automation is allowed.

## Клавиши / Hotkeys

| Клавиша | Действие | Action |
| --- | --- | --- |
| F2 | Показать или скрыть сетку | Toggle grid |
| F3 | Отметить левый верхний угол | Mark top left corner |
| F4 | Отметить правый нижний угол | Mark bottom right corner |
| F5 | Найти сетку заново | Realign grid |
| F6 | Собрать один плод | Pick one crop |
| F7 | Шаг вправо | Move right |
| F8 | Начать или продолжить сбор | Start or resume harvesting |
| Ctrl + F6 | Посадить одно семя | Plant one seed |
| Ctrl + F8 | Засеять свободные клетки | Plant on empty tiles |
| F9 / Esc | Остановить | Stop |
| F10 | Закрыть программу | Quit |

## Сборка / Build

Для сборки нужны Windows x64, PowerShell, .NET Framework 4.8 Developer Pack и русский пакет OCR. Запусти команду из корня проекта. Она соберёт `bin/Sproutly.exe` и проверит сетку, маршрут и распознавание текста на тестовых данных. Для обновления скриншотов замени `-Test` на `-Preview`.

On Windows x64 with the .NET Framework 4.8 Developer Pack and Russian OCR installed, run this command in PowerShell from the project root. It builds `bin/Sproutly.exe` and tests grid detection, routing and OCR on sample data. Use `-Preview` instead of `-Test` to update the screenshots.

```powershell
.\build.ps1 -Test
```

[MIT License](LICENSE)

Sproutly is an independent project. It is not affiliated with Discord or Magic Garden.
