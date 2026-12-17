---
name: unity-game-architecture
description: "Deploys and extends a layered Unity game architecture: assemblies by layer with references only downward, Zenject bootstrap, a game state machine with Load/Loop state pairs and routing by id, passive domains, modes as scenarios built from domains, cross-mode commands, fixed frame stages for ECS systems, intent channels, View/Presenter UI and save participants. Before deploying it asks which ECS to use (LeoECS Proto, LeoECS Lite, Morpeh or another one), creates the Unity project if there is none yet, and installs the Unity MCP bridge (AI Game Developer by Ivan Murzak) so the agent can compile, run editor menu items, install packages and run tests itself. Works in Claude Code, Codex and other agents with file and terminal access. Use when the user wants to start a new Unity project on this architecture, to set up the skeleton, or to add a domain, a mode (screen), a game state, a command, an ECS event or a UI feature to a project built on it, e.g. «разверни архитектуру», «создай каркас проекта», «новый проект с доменами и режимами», «добавь домен», «добавь режим», «новое состояние игры», «добавь команду», «новое событие», even if they don't name this skill."
---

# Каркас Unity-игры: слои, домены, режимы, состояния

Канон каркаса — `ARCHITECTURE.md` в этой папке. Перед разворачиванием прочитай его целиком. Перед правкой проекта на этом каркасе прочитай хотя бы разделы 3, 6, 7 и 15: в них слои, домены и режимы, кадр и запреты.

## Что лежит в папке

| Путь | Что |
|---|---|
| `ARCHITECTURE.md` | канон: слои, запуск, состояния, домены, режимы, команды, кадр, UI, сейв, грабли |
| `templates/common/Code/` | код каркаса, общий для любого ECS. `__ROOT__` — корневое имя проекта |
| `templates/ecs/<proto\|lite\|morpeh>/Code/` | адаптер выбранного ECS: семь файлов, кладутся поверх общего кода |
| `templates/ecs/<…>/ecs-refs.json` | имена asmdef пакета ECS, заменяют `"__ECS_REFS__"` в asmdef |
| `references/ecs-*.md` | установка, лицензия, шпаргалка API и что проверить для каждого ECS |
| `references/unity-mcp.md` | мост ИИ к редактору: установка, подключение, нужные инструменты |
| `scripts/deploy.ps1` | раскладывает шаблоны в проект, ничего не перезаписывает |

## Развернуть каркас

Скилл написан под Claude Code, но годится любому агенту с доступом к файлам и терминалу (Codex, Cursor, Gemini CLI). Нет названного инструмента — бери замену: вопрос пользователю — обычным сообщением, инструменты моста — из терминала через `unity-mcp-cli` (шаг 4).

1. **Проект.** Найди Unity-проект в рабочей папке или по пути, который назвал пользователь (`ProjectSettings/ProjectVersion.txt`). Нужна Unity 2022.3 или новее. Посмотри, есть ли уже `Assets/Code/`: чужие файлы не трогай. Проекта нет — пустая папка или пользователь просит создать — создашь его на шаге 3.
2. **Вопросы.** Задай все сразу, одним сообщением (в Claude Code — AskUserQuestion):
   - **ECS:** LeoECS Proto (каркас проверен на нём сборкой и прогоном) / LeoECS Lite / Morpeh / другой. Про Proto сразу скажи условие лицензии из `references/ecs-proto.md`.
   - **Корневое имя:** PascalCase, без точек. Предложи вариант из имени проекта.
   - **Мост к редактору:** поставить Unity MCP локально (рекомендуется) / в облачном режиме / без моста.
   - **Пакеты:** «ставь сам» или «пользователь поставит сам».
   - **Только если проекта нет:** папка нового проекта и версия Unity из установленных. Установленные редакторы Unity Hub лежат в `C:\Program Files\Unity\Hub\Editor\<версия>\` (Windows) и `/Applications/Unity/Hub/Editor/<версия>/` (macOS).
   Что пользователь уже назвал, не переспрашивай.
3. **Новый проект** — только если его нет. С Node.js 22.14+:
   ```
   npm install -g unity-mcp-cli
   unity-mcp-cli create-project "<путь к проекту>" --unity <версия>
   ```
   Без `--unity` берётся самая новая установленная версия. Без Node.js — сам редактор: `"<Unity>" -batchmode -quit -createProject "<путь к проекту>"`, где `<Unity>` — `…\Editor\<версия>\Editor\Unity.exe` на Windows или `…/Editor/<версия>/Unity.app/Contents/MacOS/Unity` на macOS. Unity не установлена — попроси пользователя поставить её через Unity Hub. `unity-mcp-cli install-unity <версия>` ставит редактор и сам Hub, но может попросить права администратора: только после «да».
4. **Мост к редактору — Unity MCP.** Пакет «AI Game Developer» Ивана Мурзака (`com.ivanmurzak.unity.mcp`, Apache-2.0, `https://github.com/IvanMurzak/Unity-MCP`). Через него ты сам компилируешь, читаешь консоль, запускаешь пункты меню, ставишь пакеты и гоняешь тесты. Подробности — `references/unity-mcp.md`.
   - Уже стоит? Ищи `com.ivanmurzak.unity.mcp` в `Packages/manifest.json` и настройку MCP своего агента (у Claude Code — `.mcp.json` проекта).
   - С Node.js 22.14+ — через CLI:
     ```
     npm install -g unity-mcp-cli
     unity-mcp-cli install-plugin "<путь к проекту>"
     unity-mcp-cli setup-mcp <агент> "<путь к проекту>" --transport stdio
     unity-mcp-cli open "<путь к проекту>"
     unity-mcp-cli wait-for-ready "<путь к проекту>"
     ```
     `<агент>` — id твоего агента: `claude-code` для Claude Code, остальные — в `unity-mcp-cli setup-mcp --list`. `--transport stdio` — локальный сервер без аккаунта. Без него — облако ai-game.dev, нужен вход (`unity-mcp-cli login`, браузер — делает пользователь). `open` запускает редактор; если он уже открыт, этот шаг пропусти.
   - Без Node.js — через `Packages/manifest.json`: реестр OpenUPM и пакет (раздел «Без CLI» в `references/unity-mcp.md`). Пользователь открывает проект, в Unity открывает **Window ▸ AI Game Dev**, ставит подключение **Custom** и жмёт **Configure** для своего агента.
   - Новый MCP-сервер агент видит после переподключения: в Claude Code — `/mcp` или новая сессия, в других агентах — перезапуск. Не хочешь прерываться — вызывай те же инструменты из терминала: `unity-mcp-cli run-tool <имя> "<путь к проекту>" --input '<json>'`. Проверяй мост по факту: `unity-tool-list` в сессии или `unity-mcp-cli tools "<путь к проекту>"`. Нет инструментов — Unity закрыт, не дорос импорт или занят порт.
   - Если пользователь против или установка не удалась, работай без моста: проси открыть Unity и присылать ошибки консоли.
5. **Пакеты.** Нужны Zenject (Extenject), UniTask, Newtonsoft Json (`com.unity.nuget.newtonsoft-json`), Test Framework (`com.unity.test-framework`, обычно уже стоит) и выбранный ECS. Строки установки — в разделе 2 `ARCHITECTURE.md` и в `references/ecs-<выбор>.md`. Перед записью сверь адреса со страницей проекта. Ставь только после «да»: инструментом моста `package-add` или правкой `manifest.json`. Extenject по умолчанию ставь из OpenUPM; если пользователь хочет версию из Asset Store, её импортирует он сам. После установки найди в проекте asmdef с именами `Zenject`, `UniTask` и именами из `ecs-refs.json`. Если имена другие, поправь `ecs-refs.json` перед раскладкой.
6. **Раскладка.**
   ```
   pwsh -NoProfile -File "<папка скилла>/scripts/deploy.ps1" -Project "<путь к проекту>" -Root <Имя> -Ecs <proto|lite|morpeh>
   ```
   Сначала с `-DryRun`. Код 2 — файлы уже есть: покажи список пользователю, ничего не удаляй. Без PowerShell сделай то же сам: скопируй `templates/common/Code` и `templates/ecs/<выбор>/Code` в `Assets/Code`, замени `__ROOT__` на имя в путях и в тексте, в asmdef замени строку `"__ECS_REFS__"` на имена из `ecs-refs.json`.
   Для «другого» ECS разложи общий код и адаптер Proto как образец, затем перепиши семь файлов адаптера по разделу 7.6 `ARCHITECTURE.md`.
7. **Компиляция.** С мостом: `csharp-exec` с `AssetDatabase.Refresh()`, дождись конца компиляции (`EditorApplication.isCompiling`), проверь `EditorUtility.scriptCompilationFailed` и прочитай ошибки консоли через `rql-query`. Без открытого редактора: `unity-mcp-cli compile "<путь к проекту>"`. Без моста попроси пользователя открыть Unity и прислать ошибки. Ошибки в файлах адаптера (Lite, Morpeh, другой): открой исходники пакета (`Library/PackageCache/<пакет>/` или `Assets/Plugins/`) и поправь только семь файлов адаптера, сохраняя их публичные имена. Остальной каркас от ECS не зависит. Если правил адаптер, допиши в `references/ecs-<выбор>.md`, на какой версии пакета он собрался.
8. **Сцены.** Пункт меню `<Имя>/Setup/Create Scenes and Project Context`. С мостом: `csharp-exec` с `EditorApplication.ExecuteMenuItem("<Имя>/Setup/Create Scenes and Project Context")`, без моста его нажимает пользователь. Пункт создаёт `Resources/ProjectContext.prefab` с `BootstrapInstaller`, `Resources/GameConfig.asset`, сцены Boot, Menu и Game и кладёт их в Build Settings. Существующее он пропускает.
9. **Тесты.** EditMode, сборка `<Имя>.Tests.EditMode`: `tests-run` через мост или `unity-mcp-cli test "<путь к проекту>" --mode EditMode`. Все должны пройти.
10. **Проверка в игре — у пользователя.** Скажи, что смотреть: Play в сцене Boot → меню → «Play» → игра; «Earn» и «Spend» меняют баланс; «Spend» без денег пишет в консоль «Not enough funds»; «To menu» возвращает в меню; после перезапуска баланс сохранён.
11. **Канон в проекте.** Предложи положить `ARCHITECTURE.md` в проект (например, `Docs/ARCHITECTURE.md`) и строку со ссылкой на него в файл правил агента в корне (`AGENTS.md`, `CLAUDE.md`). Так канон увидят следующие сессии, другие агенты и люди, даже без скилла. Только после «да»; существующий файл правил дополняй, не перезаписывай.
12. **Итог.** Что создано, какой ECS, стоит ли мост, что проверить, что дальше: заменить домен-пример своими, вью на `OnGUI` — своим UI с тем же контрактом.

## Расширить проект

Каждый рецепт заканчивается компиляцией и EditMode-тестами.

**Новый домен** (разделы 6.1, 6.8, 11):
1. Папка `Domains/<Домен>/`: интерфейс (`I<Домен>`), правила — чистые функции, агрегат.
2. Факты агрегата — через шину: структура события в `Ecs/Events.cs`, интерфейс в `Ecs/EventBuses.cs`, реализация в `Ecs/EventBusesImpl.cs`, привязка в `EcsInstaller`. Для Proto ещё аспект с пулом и итератором, подключённый в `GameAspect`.
3. Сохраняемые данные: часть в `GameProgress`, агрегат реализует `ISaveParticipant`, при загрузке `??=` со значениями по умолчанию.
4. Привязка в `DomainsInstaller`: `BindInterfacesAndSelfTo<Aggregate>().AsSingle()`.
5. Тесты: правила, методы агрегата с подменённой шиной, загрузка без своей части сейва.

**UI домена** (разделы 8, 9, 12): канал (`<Домен>Input`), презентер без ссылок на вью, вью `MonoBehaviour` в файле с тем же именем, система показа на этапе «Показ», модуль `<Домен>UiModule`. Тест презентера без вью.

**Новый режим (экран)** (раздел 5.5): ID в конец `GameStateId`, сцена, пара Load/Loop, фича с `Compose()`, привязки в `ModesInstaller`, метод в `IChangeStateCommand`, тест маршрута. Цикл режима на выходе чистит каналы своих фич.

**Система режима** (разделы 6.2, 7.2): `ModeSystem`, если она читает каналы и зовёт домены; нативная система ECS, если перебирает сущности. Этап — из `FrameStage`, новых чисел не заводи. Нужна двум режимам — в общий модуль.

**Новая команда** (раздел 6.3): только если шаг — больше одного вызова метода домена. Интерфейс в Contracts, реализация в Commands, привязка в `CommandsInstaller`, получатели берут её в конструкторе.

**Новое событие** (раздел 7.3): факт — метка `EventTag`, гасит очистка; запрос — `RequestTag`, гасит обработчик. Читатель факта стоит на этапе позже производителя.

## Правила при работе в проекте на этом каркасе

- Ссылки между сборками — только вниз. Понадобилось вверх или вбок — это знак опустить кусок в общий домен, а не добавить ссылку.
- Домен не знает режимов и других доменов. Вью знает только презентер. Презентер не знает вью и ECS.
- Никаких сервис-локаторов, `Container.Resolve` в игровой логике и проверок «а мы сейчас в режиме X?».
- ID-enum: `None = 0`, явные номера, новое в конец, номера не переиспользовать.
- Один MonoBehaviour — один файл с тем же именем.
- Не перезаписывай и не удаляй файлы пользователя. Удалять ассеты Unity — через редактор, чтобы не терять ссылки.
- Сомневаешься, где место коду, — ищи ответ в разделах 3, 6 и 15 `ARCHITECTURE.md`, потом спроси пользователя.
