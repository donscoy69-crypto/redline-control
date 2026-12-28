# Сторонние компоненты REDLINE Control

## LibreHardwareMonitorLib 0.9.6

- Репозиторий: https://github.com/LibreHardwareMonitor/LibreHardwareMonitor
- Лицензия: Mozilla Public License 2.0 (MPL-2.0)
- Используется без изменений как библиотека датчиков. Полный текст MPL-2.0 приложен в [`licenses/LibreHardwareMonitor-MPL-2.0.txt`](licenses/LibreHardwareMonitor-MPL-2.0.txt).
- В папке `vendor/packages/lhm-0.9.6/lib` и в релизном архиве распространяются неизменённые зависимости из официального `LibreHardwareMonitor.zip` версии 0.9.6:
  - **HidSharp 2.6.4** — © James F. Bellinger, Apache License 2.0 ([`licenses/HidSharp-Apache-2.0.txt`](licenses/HidSharp-Apache-2.0.txt));
  - **DiskInfoToolkit 1.1.2** и **RAMSPDToolkit-NDD 1.4.2** — MPL-2.0;
  - **BlackSharp.Core** и **OxyPlot.WindowsForms** — компоненты официальной сборки LibreHardwareMonitor, условия см. в их репозиториях;
  - **System.*, Microsoft.Bcl.*** — © .NET Foundation and Contributors, MIT License (https://github.com/dotnet/runtime/blob/main/LICENSE.TXT).

## PawnIO 2.2.0

- Сайт и исходный код: https://pawnio.eu/ , https://github.com/namazso/PawnIO
- Установщик: https://github.com/namazso/PawnIO.Setup/releases/tag/2.2.0
- Подпись установщика проверена: CN=namazso.eu, издатель GLOBALTRUST 2015 CODESIGNING 1, срок действия до 05.08.2027.
- SHA-256 установщика: `1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032`.
- PawnIO — системный драйвер; распространяется по лицензии его автора и **не входит** в репозиторий или релизный архив REDLINE — пользователь устанавливает его отдельно с официального сайта. REDLINE использует PawnIO через LibreHardwareMonitor для чтения датчиков CPU, Super I/O и накопителей.

## Шрифты

Интерфейс использует системные шрифты Windows: Bahnschrift, Segoe UI, Consolas. Шрифты не распространяются в составе приложения.
