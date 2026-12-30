# Сторонние компоненты REDLINE Control

## LibreHardwareMonitorLib 0.9.6

- Репозиторий: https://github.com/LibreHardwareMonitor/LibreHardwareMonitor
- Лицензия: Mozilla Public License 2.0 (MPL-2.0)
- Используется без изменений как библиотека датчиков. Исходный код и условия лицензии доступны в репозитории.
- В сборку включены зависимости из официального релиза LibreHardwareMonitor.zip: HidSharp 2.6.4, DiskInfoToolkit 1.1.2, RAMSPDToolkit-NDD 1.4.2, BlackSharp.Core и системные библиотеки .NET, перечисленные в каталоге `dist\RedlineControl`.

## PawnIO 2.2.0

- Сайт и исходный код: https://pawnio.eu/ , https://github.com/namazso/PawnIO
- Установщик: https://github.com/namazso/PawnIO.Setup/releases/tag/2.2.0
- Подпись установщика проверена: CN=namazso.eu, издатель GLOBALTRUST 2015 CODESIGNING 1, срок действия до 05.08.2027.
- SHA-256 установщика: `1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032`.
- PawnIO — системный драйвер; распространяется по лицензии его автора. REDLINE использует его через LibreHardwareMonitor для чтения датчиков CPU, Super I/O и накопителей.

## Intel PresentMon 2.3.1

- Репозиторий: https://github.com/GameTechDev/PresentMon
- Лицензия: MIT (`dist\RedlineControl\licenses\PresentMon-MIT.txt`).
- Используется без изменений как внешний CLI-инструмент для измерения частоты кадров
  (FPS) в игровом режиме через ETW. Бинарный файл подписан `CN=Intel Corporation`
  (Authenticode действительна); SHA-256: `364E5D98D4D134BD54DD25C22ED2CA2F4883F8BC3ED6502BEE0C151E3436D30C`.
- PresentMon запускается только при обнаружении активной игры и завершается вместе
  с игрой. REDLINE не модифицирует игру, не внедряется в неё и не передаёт данные
  в интернет. ETW-сессия `RedlineControl-FPS` останавливается при выходе из игры
  и при старте REDLINE очищаются её зависшие экземпляры.

## Шрифты

Интерфейс использует системные шрифты Windows: Bahnschrift, Segoe UI, Consolas. Шрифты не распространяются в составе приложения.
