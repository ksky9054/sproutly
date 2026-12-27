<div align="center">
<img src="assets/sproutly.png" width="104" alt="Sproutly">
<h1>Sproutly</h1>
<p>Plant seeds and harvest crops in Magic Garden on Discord.</p>
<p><strong>Windows x64 · v1.0.0 · MIT</strong></p>
<a href="#русский">Русский</a> · <a href="https://github.com/ksky9054/sproutly/releases">Releases</a>
</div>

## English

Sproutly is an unofficial Windows desktop helper. It reads visible game controls using local screen capture and Windows OCR, then sends keystrokes and mouse clicks to Discord. It includes a tracking grid, hotkey notifications and separate harvesting and planting modes.

<img src="assets/harvest-en.png" width="49%" alt="Harvest settings"> <img src="assets/plant-en.png" width="49%" alt="Planting settings">

### First run

1. Close any previous version with **F10**. Launch **Sproutly.exe** and open Magic Garden in desktop Discord. Keep Discord focused, the game unobstructed and chat unfocused.
2. Use **Russian in the game** and install Russian Windows OCR. The RU / EN switch changes the helper interface. The reference layout is a maximized 1920 × 1080 desktop at 100% scaling. Other layouts can shift the controls.
3. Stand on a plot, press **F2** and check the grid. Try **F6** on one ripe crop first. **F8** starts the route. Disable both fields for a single plot. Smart mode can miss occluded plants.
4. To plant, stand on an empty tile and select seeds until **Посадить** appears. Set a limit on the Planting tab. **Ctrl + F6** plants once. **Ctrl + F8** attempts empty tiles on the current plot with the selected seed.

**Before starting** · Harvest mode can photograph new crops and automatically sell crops at 100/100. Sales cannot be undone. The helper checks for the crop sale button and rejects recognized paid growth prompts. Recognition can fail, so supervise it and press **F9** to stop. Use only where automation is allowed.

| Keys | Action | Действие |
| --- | --- | --- |
| F2 / F5 | Toggle grid / refresh | Сетка / обновить |
| F3 / F4 | Mark upper left / lower right | Отметить левый верхний / правый нижний угол |
| F6 / F7 | Pick one / move right | Собрать один плод / шаг вправо |
| F8 | Start or resume harvesting | Начать или продолжить сбор |
| Ctrl + F6 / Ctrl + F8 | Plant one / auto plant | Посадить одно семя / автопосадка |
| F9 / Esc | Stop | Остановить |
| F10 | Quit | Выход |

## Русский

Sproutly — неофициальный помощник для Magic Garden в настольном Discord. Программа распознаёт элементы игры на экране с помощью Windows OCR, перемещает мышь и нажимает клавиши. Обработка выполняется локально.

<img src="assets/harvest-ru.png" width="49%" alt="Настройки сбора"> <img src="assets/plant-ru.png" width="49%" alt="Настройки посадки">

1. Закрой предыдущую версию через **F10** и запусти **Sproutly.exe**. Открой игру на русском языке. Для распознавания нужен русский OCR Windows. Переключатель RU / EN меняет язык помощника.
2. Разверни Discord, оставь игровое окно активным и выйди из поля ввода чата. Программа рассчитана на 1920 × 1080 при масштабе 100%. При другой разметке кнопки могут сместиться.
3. Встань на грядку. Проверь сетку через **F2** и сбор одного плода через **F6**. Нажми **F8** для обхода. Для одного поля отключи «Оба поля». Скрытые растения могут пропускаться.
4. Для посадки выбери семена на пустой клетке. Когда появится «Посадить», нажми **Ctrl + F6** для одного семени или **Ctrl + F8** для текущего поля. Лимит задаётся на вкладке «Посадка».

**Важно** · При сборе программа может делать снимки для журнала и автоматически продавать урожай при 100/100. Продажу нельзя отменить. Программа проверяет кнопку продажи культур и отбрасывает распознанные предложения платного роста. Распознавание может ошибаться. Следи за игрой и нажми **F9** для остановки. Используй программу только там, где разрешена автоматизация.

## Build / Сборка

Windows x64, PowerShell, .NET Framework 4.8 Developer Pack and Russian Windows OCR are required. Run from the repository root. Для сборки запусти из корня проекта в PowerShell.

```powershell
.\build.ps1 -Test
```

The executable is written to `bin/Sproutly.exe`. Use `-Preview` to refresh interface images. Tests cover synthetic grid, route and OCR cases. Live gameplay depends on the current UI. Multi-seed planting and rainbow harvesting still need full in-game verification.

[MIT](LICENSE) · Independent project, unaffiliated with Discord or Magic Garden.
