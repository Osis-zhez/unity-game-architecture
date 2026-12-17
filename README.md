# Unity Game Architecture

> A layered Unity game skeleton (assemblies by layer, Zenject bootstrap, game state machine, passive domains, modes as scenarios, cross-mode commands, fixed ECS frame stages) shipped as a Claude Code skill. The agent deploys it into your Unity project with the ECS of your choice, installs the Unity MCP bridge and checks compilation and tests itself. Docs are in Russian.

Каркас Unity-игры: слои-сборки, запуск на Zenject, машина состояний, пассивные домены, режимы-сценарии, общие команды, этапы кадра ECS. Поставляется как скилл для ИИ-агента: Claude Code, Codex и других. ИИ создаёт Unity-проект, если его ещё нет, разворачивает каркас, ставит мост к редактору (Unity MCP) и сам проверяет компиляцию и тесты. Жанр значения не имеет.

Канон каркаса — [ARCHITECTURE.md](plugins/unity-game-architecture/skills/unity-game-architecture/ARCHITECTURE.md): его стоит прочитать до начала работы.

**ИИ-агенту, которому дали эту ссылку:** начни с [AGENTS.md](AGENTS.md).

## Что получится

```
Assets/Code/
  Core/            ID, этапы кадра, канал ввода
  Data/            модель сейва, конфиги
  Contracts/       интерфейсы между слоями
  Ecs/             адаптер выбранного ECS: мир, фича режима, события
  Infrastructure/  машина состояний, сцены, сейв, конфиги, штора загрузки
  Domains/         домены; пример — кошелёк с UI
  Commands/        общие шаги сценария
  Modes/           состояния и режимы: меню и игра
  App/             корень композиции
  Editor/          пункт меню, который создаёт сцены и ProjectContext
  Tests/EditMode/  тесты машины состояний, домена, презентера, канала ввода
```

Сцены Boot, Menu и Game. Play в Boot → меню → «Play» → игра: кнопки «Earn» и «Spend» меняют баланс, «To menu» возвращает в меню, баланс сохраняется между запусками. Пример нужен, чтобы увидеть канон в работе. Потом его заменяют своими доменами и своим UI.

## Что нужно

- Unity Hub и Unity 2022.3 или новее. Каркас собран и прогнан на Unity 6000.0.
- ИИ-агент с доступом к файлам и терминалу: [Claude Code](https://claude.com/claude-code), Codex, Cursor, Gemini CLI или другой. Чат в браузере прочитает канон и ответит на вопросы, но разложить файлы в проект не сможет.
- Git.
- PowerShell 7 (`pwsh`) для скрипта раскладки. Без него ИИ разложит файлы сам.
- Node.js 22.14+ — по желанию: с ним ИИ сам создаёт проект и ставит мост к редактору командами `unity-mcp-cli`.

## Установка скилла

Ставить не обязательно: агенту с доступом к файлам хватит ссылки на этот репозиторий (шаг 2 в «Как разворачивать»). Установленный скилл агент находит сам и помнит каркас в следующих сессиях.

**Claude Code** — через маркетплейс плагинов:

```
/plugin marketplace add Osis-zhez/unity-game-architecture
/plugin install unity-game-architecture@unity-game-architecture
```

**Вручную** — склонируйте репозиторий и скопируйте папку скилла в папку скиллов агента: `~/.claude/skills/` у Claude Code, `~/.agents/skills/` у Codex. Codex видит скилл и в папке `.agents/skills/` внутри проекта.

```bash
git clone https://github.com/Osis-zhez/unity-game-architecture.git
cp -r unity-game-architecture/plugins/unity-game-architecture/skills/unity-game-architecture ~/.claude/skills/
```

```powershell
git clone https://github.com/Osis-zhez/unity-game-architecture.git
Copy-Item -Recurse unity-game-architecture/plugins/unity-game-architecture/skills/unity-game-architecture "$HOME/.claude/skills/"
```

Для Codex замените `~/.claude/skills/` на `~/.agents/skills/`.

## Как разворачивать

1. **Подготовьте папку.** Создайте Unity-проект в Unity Hub или просто пустую папку: тогда проект создаст ИИ командой `unity-mcp-cli create-project` из установленной у вас Unity.
2. **Откройте ИИ-агента в этой папке** и напишите:
   - скилл установлен — «разверни архитектуру»;
   - скилл не установлен — «Разверни архитектуру по https://github.com/Osis-zhez/unity-game-architecture». Агент скачает репозиторий во временную папку и пойдёт по [AGENTS.md](AGENTS.md).
3. **Ответьте на вопросы ИИ:**
   - какой ECS ставить (таблица ниже);
   - корневое имя: им станут пространство имён и префикс сборок, например `MyGame`;
   - ставить ли мост к редактору Unity MCP: локально (рекомендуется), через облако или без него;
   - ставит ли пакеты ИИ или вы сами;
   - если проекта ещё нет — какую версию Unity взять.
4. **ИИ ставит мост к редактору** — Unity MCP «AI Game Developer» ([IvanMurzak/Unity-MCP](https://github.com/IvanMurzak/Unity-MCP)). С ним ИИ сам обновляет ассеты, читает консоль, нажимает пункты меню, ставит пакеты и запускает тесты. С Node.js это команды `unity-mcp-cli install-plugin`, `unity-mcp-cli setup-mcp <агент> … --transport stdio` и `unity-mcp-cli open`, который открывает редактор. Без Node.js ИИ дописывает реестр OpenUPM и пакет в `Packages/manifest.json`, а вы открываете проект, в Unity выбираете **Window ▸ AI Game Dev ▸ Custom** и жмёте **Configure**. Новый сервер агент видит после переподключения: в Claude Code — `/mcp`, в других агентах — перезапуск. Ждать не обязательно: до переподключения ИИ зовёт те же инструменты из терминала через `unity-mcp-cli`.
5. **ИИ ставит пакеты:** Zenject (Extenject), UniTask, Newtonsoft Json и выбранный ECS. Extenject ИИ берёт из OpenUPM; если хотите версию из Asset Store, импортируете её сами.
6. **ИИ раскладывает каркас** в `Assets/Code`, компилирует, создаёт сцены и ProjectContext пунктом меню `<Имя>/Setup/Create Scenes and Project Context` и запускает EditMode-тесты.
7. **Вы проверяете игру глазами:** Play в сцене Boot, сценарий — в разделе «Что получится».
8. **Канон в проекте.** ИИ предложит положить `ARCHITECTURE.md` в проект и ссылку на него в файл правил агента (`AGENTS.md`, `CLAUDE.md`). Тогда любой агент, открытый в проекте, будет знать каркас и без скилла.

Правила разворачивания:

- **Разворачивайте в новый проект.** Скрипт ничего не перезаписывает: если файл уже есть, он останавливается и показывает список.
- **Пакеты и правки `manifest.json` — только после вашего «да».** ИИ сверяет адреса пакетов со страницами проектов перед установкой.
- **Один ECS на проект.** Код вне адаптера от ECS не зависит, адаптер — семь файлов.
- **Мост локальный по умолчанию.** Облачный режим требует входа на ai-game.dev, это делаете вы в браузере. На общей машине включите токен: **Window ▸ AI Game Dev ▸ Authorization Token ▸ token**, затем **Configure**.
- **Без моста тоже можно.** Тогда ИИ попросит открыть Unity и прислать ошибки консоли, а пункт меню и тесты запустите вы.
- **Play и вид экранов проверяете вы:** мост не заменяет взгляд на игру.

## Выбор ECS

| ECS | Лицензия | Состояние адаптера |
|---|---|---|
| [LeoECS Proto](https://gitverse.ru/leopotam/ecsproto) | MIT-ZARYA: бесплатно, но если игра переведена на несколько языков, русская локализация обязательна и не меньше остальных | собран компилятором и прогнан |
| [LeoECS Lite](https://github.com/Leopotam/ecslite) | проверьте LICENSE в репозитории: автор менял условия своих библиотек | написан по API; при разворачивании ИИ собирает и правит адаптер по исходникам пакета |
| [Morpeh](https://github.com/scellecs/morpeh) | MIT | написан по API версии 2023.1; при разворачивании ИИ собирает и правит адаптер |
| другой | — | ИИ пишет адаптер по образцу Proto, раздел 7.6 канона |

## Без ИИ

```powershell
pwsh -File plugins/unity-game-architecture/skills/unity-game-architecture/scripts/deploy.ps1 -Project "<путь к проекту>" -Root MyGame -Ecs proto -DryRun
pwsh -File plugins/unity-game-architecture/skills/unity-game-architecture/scripts/deploy.ps1 -Project "<путь к проекту>" -Root MyGame -Ecs proto
```

Затем поставьте пакеты (раздел 2 канона и `references/ecs-<выбор>.md`), дождитесь компиляции, нажмите `MyGame/Setup/Create Scenes and Project Context` и запустите EditMode-тесты.

## После разворачивания

Пишите ИИ задачи словами: «добавь домен инвентаря», «добавь режим магазина», «новое состояние игры», «добавь команду», «новое событие». Рецепты — в [SKILL.md](plugins/unity-game-architecture/skills/unity-game-architecture/SKILL.md), правила — в каноне: слои, домены и режимы, кадр, запреты.

## Структура репозитория

| Путь | Что |
|---|---|
| `AGENTS.md` | вход для любого ИИ-агента, которому дали ссылку на репозиторий |
| `.claude-plugin/marketplace.json` | маркетплейс для `/plugin marketplace add` |
| `plugins/unity-game-architecture/skills/unity-game-architecture/` | скилл: `SKILL.md`, `ARCHITECTURE.md`, `templates/`, `references/`, `scripts/` |
| `tools/verify.ps1` | собирает шаблоны компилятором, каждую сборку со ссылками из её asmdef |
| `tools/smoke.ps1`, `tools/smoke/` | прогон потока вне Unity на Proto: клик → домен → факт → показ, смена состояния, очистка |

## Проверка шаблонов

Для тех, кто правит репозиторий. Нужны .NET SDK и любой Unity-проект, где уже установлены и собраны Zenject, UniTask и проверяемый ECS:

```powershell
pwsh -File tools/verify.ps1 -UnityProject "<проект>" -Variant proto
pwsh -File tools/smoke.ps1 -UnityProject "<проект>"
```

Скрипты находят редактор Unity по версии проекта в стандартных папках Hub, иначе передайте `-UnityEditor`. Проверено на Windows. Ничего не скачивается: используются сборки из `Library/ScriptAssemblies` проекта.

Адаптеры Lite и Morpeh пока не собирались. Если соберёте их и поправите, присылайте pull request с версией пакета.

## Лицензия

Код и документы этого репозитория — [MIT](LICENSE). Zenject, UniTask, ECS-библиотеки и Unity MCP сюда не входят: они ставятся отдельно и распространяются на своих условиях (Zenject и UniTask — MIT, LeoECS Proto — MIT-ZARYA, Morpeh — MIT, Unity MCP — Apache-2.0).
