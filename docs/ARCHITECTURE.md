# Архитектура REDLINE Control

## Общая схема

```text
LibreHardwareMonitorLib 0.9.6 ─┐
PawnIO 2.2.0 (MSR / Super I/O) ├─► TelemetryService (фон) ─► TelemetrySnapshot ─► WPF UI (Dispatcher)
Windows counters / .NET / Win32 ┘                                   │
                                                                   ├─► MainWindow / 6 разделов
                                                                   ├─► история 90 с, пики сессии
                                                                   └─► уведомления о перегреве, трей
SystemControl: Core Audio COM, powercfg, Process.Start, SetSuspendState

GameFinder ──► GameMetricsService (фон) ──► Game HUD
PresentMon 2.3.1 (ETW) ──► FPS  ────────────┘
Ping (1.1.1.1 / шлюз) ───► Ping ────────────┘

Обои рабочего стола ──► DesktopTheme ──► Backdrop (фон, свечения) + HUD
```

`TelemetryService` работает в отдельном фоновом потоке с приоритетом `BelowNormal`.
Каждую секунду он обновляет железо, считает скорости сети и дисков, раз в две
секунды пересчитывает топ процессов. UI-поток получает готовый неизменяемый
снимок через `Dispatcher.BeginInvoke`, поэтому чтение датчиков и отрисовка не
блокируют друг друга.

## Игровой режим

- `GameFinder` перечисляет процессы и определяет игру по известному имени
  процесса, пути установки (Steam, Epic Games, Riot Games, Lesta Games, Xbox и
  др.) или по полноэкранному окну. Список исключений не даёт принимать браузеры,
  лаунчеры, OBS и NVIDIA App за игру.
- `GameMetricsService` в отдельном фоновом потоке следит за появлением/выходом
  игры. При старте запускается `PresentMon.exe` (ETW, без внедрения в игру),
  который раз в секунду агрегирует FPS; раз в ~2 секунды выполняется ICMP-пинг
  `1.1.1.1` (резерв — шлюз). HUD показывает только FPS, пинг, температуры
  CPU/GPU, нагрузку GPU и память.
- При выходе из игры выводится сводка сессии; в настройках есть автозапуск
  игрового режима, режим «Не беспокоить» и ручной предпросмотр по кнопке-геймпаду.
- FPS запускается по имени exe игры (`--process_name Tanki.exe`) и не
  фильтруется по PID, поэтому кадры из дочернего процесса с тем же именем не
  теряются. PresentMon использует постоянную ETW-сессию `RedlineControl-FPS`;
  при её запуске передаётся `--stop_existing_session`.
- `GameMetricsService.StopPresentMon` завершает PresentMon и явно останавливает
  ETW-сессию через `logman stop ... -ets`. Без этого убитый PresentMon оставлял
  сессию активной, они накапливались и после исчерпания лимита ETW новый запуск
  падал с ошибкой 1450, оставляя FPS с прочерком.
- При старте `CleanupOrphanPresentMon` завершает только свои процессы
  PresentMon и останавливает все зависшие ETW-сессии `RedlineControl-*`
  (включая имена старой версии с PID и временем). `install.ps1` по-прежнему
  останавливает PresentMon перед заменой файлов.

## Датчики

- **CPU** — `LibreHardwareMonitor.Hardware.Computer` с `IsCpuEnabled`. Читаются
  `Load`, `Temperature`, `Clock`, `Power`, `Voltage`. Имена сенсоров
  нормализуются: `CPU Package`, `Core Average`, `Core Max`, `CPU Core #N`,
  `CPU Core #N Thread #M`.
- **Плата** — `IsMotherboardEnabled`, подсистема `SuperIO` Nuvoton NCT6779D.
  Значения температур выше 100 °C отбрасываются как недостоверные.
- **GPU** — `IsGpuEnabled`, NVIDIA через LHM (NVML/NVAPI): ядро, hotspot, VRAM,
  частоты, вентилятор, напряжение.
- **Накопители** — `IsStorageEnabled`, NVMe/SATA. Модель, температура, SMART
  привязываются к логическим томам `DriveInfo` по размеру в байтах.
- **Память** — сенсоры LHM `Total Memory`/`Virtual Memory`, с резервом через
  `GlobalMemoryStatusEx`.
- **Система** — реестр Windows, `Process`, `GetTickCount64`.
- **Диски** — `PerformanceCounter` (`PhysicalDisk`).
- **Сеть** — `NetworkInterface` и `IPv4InterfaceStatistics`.

Без прав администратора или PawnIO часть сенсоров отсутствует. Приложение
показывает прочерк и статус «Ограниченный мониторинг» вместо оценочных значений.

## Интерфейс

WPF-интерфейс полностью строится в C# без XAML-разметки. Собственные контролы
в `Controls.cs` / `ControlsExtra.cs` рисуют векторную графику через
`DrawingContext`:

- `ArcGauge` — дуговой индикатор с градиентом, свечением и делениями;
- `LineChart` — график с автошкалой, заливкой, временной осью, обработкой NaN,
  дополнительным сглаживанием значений, кривыми Catmull-Rom/Безье и плавной
  анимацией прорисовки слева направо;
- `Sparkline` — компактные графики FPS/пинга в игровом HUD;
- `MeterBar`, `ThreadBars`, `RedSlider`, `ToggleSwitch`, `StatePill`.

`MainWindow` разбит на partial-классы по страницам: `OverviewPage`,
`CoolingPage`, `SystemPage`, `StoragePage`, `NetworkPage`, `ControlPage`,
`SettingsPage`, `OverviewHero` и `GameHud`. Каждая страница один раз создаёт
элементы и затем обновляет только текст, значения и кисти.

### Оформление

- `DesktopTheme` извлекает доминирующие цвета текущих обоев и формирует
  `DesktopPalette` (primary/secondary/tertiary). `Backdrop` рисует затемнённые
  обои, сетку, тёплые неоновые свечения и акцентную линию.
- Обзор поддерживает стили `compact`, `minimal`, `dense` и `hero`
  (`OverviewStyle` в `settings.ini` или `--overview-style` в snapshot-режиме).
  Hero-стиль использует неоновые KPI-плитки, стеклянные карточки, градиентные
  CTA-кнопки, тени и цветные акценты.
- Активная навигация, кнопки и карточки используют собственные контролы и
  градиентные палитры; `VisualPolish` хранит цвета разделов.

### Малый дисплей и масштабирование

При старте перечисляются `Screen.AllScreens`; выбирается экран с минимальной
площадью. Для рабочей области меньше 1800×1000 включается `_compactLayout`:

- окно позиционируется по полному `Bounds` (1600×900), а не по `WorkingArea`,
  и ставится во главе topmost-порядка через `SetWindowPos(HWND_TOPMOST)`;
- шапка и подвал получают собственные компактные размеры;
- рабочая сетка 1864×892 помещается в `Viewbox` и масштабируется только вниз
  (`StretchDirection.DownOnly`), сохраняя все карточки и пропорции;
- для масштабируемого текста включается `TextFormattingMode.Ideal`.

Модальные окна (настройки, подтверждения) живут вне `Viewbox` и остаются
натурального размера.

### Потоковая модель

`MainWindow` подписан на `TelemetryService.SnapshotUpdated`. Событие приходит из
фонового потока и через `Dispatcher.BeginInvoke` попадает в `ApplySnapshot`.
В `ApplySnapshot` обновляются все разделы, графики, тревоги, трей и heartbeat в
`%LOCALAPPDATA%\RedlineControl\status.txt`.

## Управление

- **Звук** — COM-интерфейсы `IMMDeviceEnumerator`, `IMMDevice`,
  `IAudioEndpointVolume`; громкость и mute читаются/меняются без внешних библиотек.
- **Планы питания** — `powercfg /list` и `/setactive`; разбор GUID и названий.
- **Инструменты** — `Process.Start` с `UseShellExecute=true`; PowerShell
  запускается по полному пути.
- **Питание** — Win32 `LockWorkStation`, `SetSuspendState`, `shutdown.exe`.
- **Автозапуск** — задача Планировщика «Redline Control» создаётся из XML:
  logon-триггер с задержкой 8 с, `HighestAvailable`, `InteractiveToken`.
- **Не выключать экран** — `SetThreadExecutionState(ES_CONTINUOUS |
  ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED)`.

## Приватность

Приложение не использует HTTP-клиент и не отправляет телеметрию. Сетевые вызовы
ограничены ICMP-пингом: вручную на вкладке «Сеть» и автоматически в игровом
режиме. В документационных целях режим `--public` маскирует сетевые
идентификаторы и имя ПК до обновления интерфейса.

## Сборка

`build.ps1` вызывает `csc.exe` из .NET Framework 4.8, ссылается на WPF-сборки из
GAC, `LibreHardwareMonitorLib.dll` и `System.Management`, а затем копирует
зависимости, `PresentMon.exe` и документацию в `dist\RedlineControl`.
`scripts/fetch-deps.ps1` при отсутствии библиотек скачивает официальный релиз
LibreHardwareMonitor 0.9.6 и проверяет SHA-256.

## Проверки

- `--selftest` — программа сама меняет и возвращает громкость, mute, план
  питания, проверяет wake-lock, задачу автозапуска, наличие инструментов, ping и
  температуру CPU через LHM, после чего пишет отчёт.
- `--snapshot` — рендерит все разделы в PNG через `RenderTargetBitmap`; режим
  `--compact` соответствует малому экрану, `--public` включает маскировку,
  `--overview-style hero|compact|minimal|dense` выбирает вид обзора.
