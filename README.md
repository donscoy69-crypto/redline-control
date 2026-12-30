<p align="center">
  <img src="assets/redline-256.png" width="104" alt="REDLINE Control" />
</p>

<h1 align="center">REDLINE Control</h1>

<p align="center">
  <b>Кастомная панель мониторинга и управления ПК для Windows.</b><br/>
  Температуры, железо, сеть, накопители и быстрые действия — в одном тёмном<br/>
  и живом интерфейсе, который превращает отдельный монитор в центр управления системой.
</p>

<p align="center">
  <a href="https://github.com/donscoy69-crypto/redline-control/releases/latest"><img alt="Release" src="https://img.shields.io/badge/release-v1.2.1-FF4D5E?style=for-the-badge" /></a>
  <img alt="Windows" src="https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6?style=for-the-badge&logo=windows&logoColor=white" />
  <img alt=".NET Framework" src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="WPF" src="https://img.shields.io/badge/UI-WPF-FF3347?style=for-the-badge" />
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-34D399?style=for-the-badge" /></a>
</p>

![REDLINE Control — обзор на малом дисплее 1600×900](docs/screenshots/overview.png)

> **REDLINE Control** — нативное WPF-приложение на C# для Windows. Оно читает реальные датчики через LibreHardwareMonitor и PawnIO, показывает живую телеметрию без облака и рекламы и позволяет управлять звуком, питанием и системными инструментами прямо с панели.

## Возможности

- **Процессор** — температура пакета и каждого ядра, загрузка 20 логических потоков, частота, мощность, напряжение и обороты вентилятора.
- **Видеокарта** — температура ядра и hotspot, загрузка, VRAM, частоты, вентилятор и напряжение через NVML/NVAPI.
- **Память и система** — ОЗУ, файл подкачки, аптайм, версия Windows, материнская плата, BIOS, драйвер NVIDIA и 12 самых активных процессов.
- **Накопители** — заполнение томов, свободное место, температуры, SMART-ресурс и график чтения/записи.
- **Охлаждение** — датчики Super I/O (Nuvoton NCT6779D), ШИМ и обороты вентиляторов, напряжения, история температур за 90 секунд.
- **Сеть** — IPv4, шлюз, DNS, MAC, скорость канала, график трафика и ICMP-диагностика шлюза и интернета.
- **Управление** — громкость и mute системного микшера, планы питания Windows, запуск 10 системных инструментов, блокировка/сон/перезагрузка/выключение с подтверждением.
- **Комфорт** — закрепление поверх окон, режим «не выключать экран», автозапуск через Планировщик заданий, сворачивание в трей и уведомления о перегреве.
- **Игровой режим** — при запуске игры панель автоматически переключается в минималистичный HUD: FPS, пинг, температуры CPU/GPU, нагрузка GPU и память. Определяются игры Steam, Epic Games, Riot Games, Lesta Games («Мир танков» / «Мир кораблей»), Xbox и другие; есть ручной предпросмотр кнопкой-геймпадом. После выхода показывается сводка сессии.
- **FPS и пинг в игре** — частота кадров измеряется Intel PresentMon 2.3.1 (ETW, без внедрения в игру). Пинг автоматически проверяется до `1.1.1.1`, резерв — шлюз. В игровом режиме включается «Не беспокоить».
- **Оформление под рабочий стол** — палитра фона извлекается из текущих обоев, а сами обои показываются затемнённой подложкой. Неоновый Hero-обзор с градиентными плитками, плавными анимированными графиками и стеклянными карточками настраивается и выглядит как современный gaming dashboard.

### Дисплей и адаптивность

REDLINE сам выбирает **самый маленький подключённый монитор** и разворачивается на нём в полноэкранный пульт. Для экрана 1600×900 включается компактная шапка и масштабирование рабочей сетки без обрезки карточек; на больших мониторах используется полноразмерная компоновка 1920×1080.

На целевом малом экране окно занимает всю площадь 1600×900 и перекрывает верхнюю полосу оболочки. На остальных мониторах их панели и рабочие столы не затрагиваются. Если свернуть REDLINE или снять закрепление, полоса снова появится.

## Скриншоты

Все изображения ниже — не макеты, а кадры, отрендеренные самим WPF-приложением с живой телеметрией. Локальный IP, MAC-адрес, имя компьютера и пользователя на публичных скриншотах заменены демонстрационными значениями.

| Охлаждение | Система |
| :---: | :---: |
| [![Охлаждение](docs/screenshots/cooling.png)](docs/screenshots/cooling.png) | [![Система](docs/screenshots/system.png)](docs/screenshots/system.png) |
| **Накопители** | **Сеть** |
| [![Накопители](docs/screenshots/storage.png)](docs/screenshots/storage.png) | [![Сеть](docs/screenshots/network.png)](docs/screenshots/network.png) |
| **Управление** | **Настройки** |
| [![Управление](docs/screenshots/control.png)](docs/screenshots/control.png) | [![Настройки](docs/screenshots/settings.png)](docs/screenshots/settings.png) |

<details>
<summary>Ещё: игровой режим, подтверждение выключения и полноразмерный обзор 1920×1080</summary>

**Игровой режим**

![Игровой режим](docs/screenshots/game-hud.png)

**Подтверждение выключения**

![Подтверждение выключения](docs/screenshots/confirm-shutdown.png)

**Полноразмерная компоновка 1920×1080**

![Обзор 1920×1080](docs/screenshots/overview-fullhd.png)

</details>

## Быстрый старт

1. Скачайте **`REDLINE-Control-1.2.1.zip`** на странице [Releases](https://github.com/donscoy69-crypto/redline-control/releases/latest) и распакуйте в любую папку, например `C:\Apps\REDLINE`.
2. Для температур процессора, вентиляторов и SMART установите подписанный драйвер **PawnIO 2.2.0** (если он ещё не установлен): [официальный установщик](https://github.com/namazso/PawnIO.Setup/releases/tag/2.2.0).
3. Запустите **`RedlineControl.exe`** (потребуется подтверждение UAC) или **`RedlineLauncher.exe`** — лаунчер сам попробует запустить закреплённую задачу, а при её отсутствии запросит UAC.
4. На вкладке **«Управление»** при желании включите **«Автозапуск с Windows»** — REDLINE зарегистрирует задачу планировщика с наивысшими правами и будет стартовать после входа в Windows.
5. Для создания ярлыков на рабочем столе/в «Пуске» и установки в `%LOCALAPPDATA%\Programs\RedlineControl` можно использовать скрипт [`scripts/install.ps1`](scripts/install.ps1) из исходников после сборки.

> Сборка не подписана коммерческим сертификатом, поэтому SmartScreen может показать предупреждение о неизвестном издателе. Исходный код полностью открыт — вы можете собрать exe самостоятельно.

### Требования

| Компонент | Требование |
| --- | --- |
| ОС | Windows 10 или 11 x64 |
| Среда | .NET Framework 4.8 (входит в Windows 10 22H2 и Windows 11) |
| Дисплей | 1600×900 или больше; оптимизировано для малого 1600×900 и Full HD |
| Права | Администратор для доступа к MSR/Super I/O и управления питанием |
| Датчики | PawnIO 2.2.0 — для температур CPU/платы и SMART; без него доступны GPU, загрузка, память и сеть |
| FPS в игре | Intel PresentMon 2.3.1 — поставляется вместе с REDLINE в `PresentMon.exe` (MIT, подписан Intel) |

## Датчики и источники данных

| Что показывается | Источник |
| --- | --- |
| CPU: температуры, частоты, мощность, напряжение, загрузка потоков | LibreHardwareMonitor 0.9.6 → Intel MSR через PawnIO |
| Вентиляторы, ШИМ, температуры и напряжения платы | LibreHardwareMonitor → Nuvoton NCT6779D через PawnIO |
| GPU: температура, hotspot, VRAM, частоты, вентилятор, напряжение | LibreHardwareMonitor → NVIDIA NVML/NVAPI |
| Накопители: модель, температура, SMART-ресурс | LibreHardwareMonitor → NVMe/ATA; привязка к буквам томов по размеру |
| Тома: размер, свободное место, ФС | `System.IO.DriveInfo` |
| Дисковый ввод-вывод | `PerformanceCounter` (PhysicalDisk) |
| Память и аптайм | LHM + `GlobalMemoryStatusEx`, `GetTickCount64` |
| Сеть: адреса, трафик, адаптеры | `.NET NetworkInterface` + `IPv4InterfaceStatistics` |
| Процессы: топ CPU/памяти | `System.Diagnostics.Process` (дельта процессорного времени) |
| FPS в игровом режиме | Intel PresentMon 2.3.1 (ETW) |
| Пинг в игровом режиме | `System.Net.NetworkInformation.Ping` (`1.1.1.1`, резерв — шлюз) |
| Звук | Windows Core Audio COM (`IAudioEndpointVolume`) |
| Планы питания | `powercfg.exe` |

Некоторые датчики Super I/O на плате X99-K9 отдают физически недостоверные значения выше 100 °C — REDLINE отфильтровывает такие показания. Если источник недоступен, интерфейс честно показывает «—», а не выдуманные числа.

## Безопасность и приватность

- **Всё локально.** REDLINE не содержит телеметрии, рекламы, аналитики и облачных зависимостей.
- **Сеть — только ICMP.** REDLINE не использует HTTP-клиент, аналитику и облачные сервисы. Пинг шлюза и `1.1.1.1` выполняется по кнопке «Проверить соединение» на вкладке «Сеть» и автоматически в игровом режиме.
- **Права администратора** нужны для чтения MSR/Super I/O через PawnIO, создания задачи автозапуска и действий с питанием. Пароли и учётные данные REDLINE не запрашивает и не хранит.
- **Никакого управления железом вслепую.** Приложение не меняет обороты вентиляторов, напряжения, RGB и не разгоняет компоненты.
- **Опасные действия защищены.** Перезагрузка, выключение и выход из REDLINE требуют подтверждения в модальном окне.
- **Открытые исходники.** Весь код на C#/WPF находится в каталоге [`src`](src); сборка воспроизводима локально.

## Как это устроено

Архитектура кратко описана в [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md):

- фоновый поток `TelemetryService` раз в секунду обновляет LHM, системные счётчики, сеть и процессы;
- UI-поток WPF получает готовый снимок телеметрии и обновляет карточки, графики и индикаторы;
- собственные контролы `ArcGauge`, `LineChart`, `MeterBar`, `ThreadBars`, `RedSlider` и `ToggleSwitch` рисуются через `DrawingContext` без сторонних UI-библиотек;
- `GameMetricsService` в фоновом потоке определяет запуск игры, запускает PresentMon для FPS, проверяет пинг и передаёт HUD минимальный набор метрик;
- `DesktopTheme` строит палитру из обоев рабочего стола и поддерживает фон в тону рабочего стола;
- `LineChart` сглаживает кривые Catmull-Rom/Безье и плавно прорисовывает их слева направо;
- управление вынесено в `SystemControl.cs`: Core Audio COM, `powercfg`, `Process.Start`, Win32 `SetSuspendState`/`LockWorkStation`;
- для малого экрана сетка разделов масштабируется через `Viewbox`, а шапка и подвал остаются в натуральном размере.

## Сборка из исходников

**Требования для сборки:** Windows x64, .NET Framework 4.8, компилятор C# из состава .NET Framework. WPF-сборки берутся из GAC, библиотеки LibreHardwareMonitor — из `vendor/packages/lhm-0.9.6/lib`.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Результат — `dist\RedlineControl\RedlineControl.exe` и `RedlineLauncher.exe`. Если библиотеки LHM отсутствуют, скрипт [`scripts/fetch-deps.ps1`](scripts/fetch-deps.ps1) скачает официальный релиз LibreHardwareMonitor 0.9.6 и проверит SHA-256.

Установка/обновление с созданием задачи автозапуска и ярлыков (от имени администратора):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

Полезные режимы запуска:

```powershell
# Самотест реальных датчиков и средств управления
.\RedlineControl.exe --selftest .\selftest-result.txt

# Автономный рендер всех экранов в PNG (без показа окна)
.\RedlineControl.exe --snapshot .\public-shots\small --compact --public
.\RedlineControl.exe --snapshot .\public-shots\full --public
# Новый Hero-обзор с неоновыми плитками
.\RedlineControl.exe --snapshot .\public-shots\small --compact --public --overview-style hero
```

Флаг `--public` в режиме предпросмотра заменяет сетевые идентификаторы и имя ПК на демонстрационные — именно так сделаны скриншоты этого репозитория.

## Структура проекта

```text
redline-control/
├─ src/                  C#/WPF исходники: UI, телеметрия, управление, самотест
├─ assets/               логотип и иконка приложения
├─ docs/
│  ├─ ARCHITECTURE.md    как устроено приложение
│  └─ screenshots/       кадры интерфейса 1600×900 и 1920×1080
├─ scripts/              установка, сборка зависимостей, самотест, предпросмотр
├─ tools/make_icon.py    генерация иконки (Pillow)
├─ vendor/               библиотеки LHM 0.9.6 (lib), PresentMon 2.3.1 и лицензии
├─ build.ps1             сборка exe через csc .NET Framework
├─ app.manifest          манифест requireAdministrator
├─ RedlineControl.exe.config
├─ LICENSE               MIT
└─ THIRD-PARTY-NOTICES.md
```

## Проверка

- **Самотест:** 11 из 11 проверок пройдено, 0 ошибок — громкость/mute с восстановлением, переключение и возврат плана питания, удержание экрана, автозапуск, наличие всех инструментов, ping шлюза и `1.1.1.1`, температура CPU через LHM + PawnIO.
- **Игровой режим и FPS:** проверено на тестовом приложении с именем процесса `Tanki.exe` — HUD получает обновляемый FPS, после выхода из игры PresentMon и его ETW-сессия завершаются; очистка пяти намеренно оставленных зависших сессий при старте не мешает новому захвату FPS.
- **Живая телеметрия:** проверено на Windows 10 Pro 22H2, Intel Xeon E5-2666 v3 (10 ядер / 20 потоков), NVIDIA GeForce GTX 1650 4 ГБ, 16 ГБ ОЗУ. В простое: CPU 35–39 °C, GPU 51–57 °C, NVMe 43–44 °C.
- **Дисплей:** окно 1600×900 в полноэкранном режиме поверх оболочки на малом экране; верхние панели на двух других мониторах остаются на месте. На 1920×1080 работает полноразмерная сетка.
- **Скриншоты:** 10 кадров 1600×900 + полноразмерный обзор 1920×1048; личные идентификаторы замаскированы.

## Ограничения

- Нет управления оборотами вентиляторов, RGB и разгона — только мониторинг и безопасные действия Windows.
- HDD `ST1000LM024` не отдаёт остаточный ресурс через доступный интерфейс — показывается «SMART н/д»; температура и объём читаются.
- Вентилятор GPU при простое может показывать 0 %: у GTX 1650 включён полупассивный режим.
- Пинг `1.1.1.1` может блокироваться провайдером — локальный шлюз проверяется отдельно.
- Нет управления яркостью монитора: настольная Windows не даёт для этого универсального API.
- EXE не подписан сертификатом; SmartScreen может предупреждать при первом запуске.

## English overview

**REDLINE Control** is a native C#/WPF Windows desktop dashboard and control center. It reads real hardware sensors via LibreHardwareMonitor 0.9.6 and PawnIO 2.2.0 (CPU package/core temperatures, clocks, power, fans, Super I/O, GPU, NVMe/SMART) and combines them with RAM, disk, network and process telemetry. It also provides audio control, Windows power plans, quick-launch tools and safe power actions with confirmation. A **Game Mode** detects launched games and switches the panel to a minimal HUD with FPS (Intel PresentMon), ping, and key thermals, then shows a session summary on exit. The interface has six sections, 90-second smooth animated charts, a neon game-dashboard styled overview, wallpaper-adaptive ambient colors, tray integration, thresholds and startup configuration. It automatically becomes a full-screen panel on the smallest connected display (tested at 1600×900) while keeping a full-size layout for 1920×1080 monitors. MIT licensed; third-party notices in [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).

## Лицензия

Оригинальный код REDLINE Control распространяется по лицензии [MIT](LICENSE). Сторонние компоненты сохраняют собственные лицензии; сведения о них — в [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md) и [`licenses/`](licenses).

---

<p align="center"><sub>Сделано с любовью к железному виду тёмных панелей и честным цифрам без фейковых датчиков. Если проект полезен — поставьте ⭐.</sub></p>
