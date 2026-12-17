# Unity MCP — мост ИИ к редактору

Пакет «AI Game Developer» Ивана Мурзака: `com.ivanmurzak.unity.mcp`, лицензия Apache-2.0, исходники — `https://github.com/IvanMurzak/Unity-MCP`. Плагин в редакторе отдаёт свои инструменты MCP-серверу, ИИ-агент (Claude Code, Codex, Cursor и другие) зовёт их через сервер или из терминала через `unity-mcp-cli`. Нужна Unity 2022.3 или новее. Справка написана по плагину 2.0.1 и CLI 2.1.0: если команды или имена инструментов не совпадают, смотри README пакета и `https://github.com/IvanMurzak/Unity-MCP/blob/main/cli/docs/commands.md`.

Мост нужен только для работы с ИИ: игра от него не зависит, в сборку игрока он по умолчанию не попадает.

## Установка

Ставь только после «да» пользователя. Выбери один способ.

**CLI** (Node.js 22.14+, редактор не нужен):

```
npm install -g unity-mcp-cli
unity-mcp-cli install-plugin "<путь к проекту>"
unity-mcp-cli setup-mcp <агент> "<путь к проекту>" --transport stdio
unity-mcp-cli open "<путь к проекту>"
unity-mcp-cli wait-for-ready "<путь к проекту>"
```

`install-plugin` дописывает реестр OpenUPM и плагин в `Packages/manifest.json`. `setup-mcp` пишет настройку MCP для агента: `claude-code` для Claude Code, полный список id — `unity-mcp-cli setup-mcp --list`. `--transport stdio` — локальный сервер без аккаунта; без него CLI пишет облачную настройку. `open` запускает редактор, `wait-for-ready` ждёт, пока редактор и сервер начнут принимать вызовы (код 0 — готово, 14 — время вышло, 18 — редактор держит диалог).

Тот же CLI создаёт проект и ставит редактор:

```
unity-mcp-cli create-project "<путь к проекту>" --unity <версия>
unity-mcp-cli install-unity <версия>
```

`create-project` без `--unity` берёт самую новую установленную версию. `install-unity` ставит редактор через Unity Hub, а если Hub нет — ставит и его, иногда с запросом прав администратора.

**Без CLI** — в `Packages/manifest.json`:

```json
"dependencies": {
  "com.ivanmurzak.unity.mcp": "<последняя версия с https://openupm.com/packages/com.ivanmurzak.unity.mcp/>"
},
"scopedRegistries": [
  {
    "name": "package.openupm.com",
    "url": "https://package.openupm.com",
    "scopes": ["com.ivanmurzak", "extensions.unity"]
  }
]
```

Если `scopedRegistries` в файле уже есть, добавь недостающие scopes в существующую запись с тем же url, второй записи не заводи.

**Установщик** — `AI-Game-Dev-Installer.unitypackage` со страницы релизов репозитория. Его импортирует пользователь: двойной клик при открытом проекте.

## Подключение

| | Локально (Custom) | Облако (Cloud, по умолчанию в плагине) |
|---|---|---|
| Сервер | `gamedev-mcp-server` на `127.0.0.1`, его запускает плагин | `https://ai-game.dev/mcp` |
| Аккаунт | не нужен | вход на ai-game.dev через браузер — делает пользователь |
| Данные проекта | остаются на машине | вызовы идут через ретранслятор, он хранит метаданные событий |

Предлагай локальное подключение. В Unity: **Window ▸ AI Game Dev** → подключение **Custom** → **Configure** для своего агента. Это то же, что делает `setup-mcp … --transport stdio`.

Вручную для Claude Code — `.mcp.json` в корне проекта:

```json
{
  "mcpServers": {
    "ai-game-developer": {
      "command": "<проект>/Library/mcp-server/win-x64/gamedev-mcp-server.exe",
      "args": ["port=<порт из окна AI Game Dev>", "client-transport=stdio"]
    }
  }
}
```

Вручную для Codex — `~/.codex/config.toml`:

```toml
[mcp_servers.ai-game-developer]
command = "<проект>/Library/mcp-server/win-x64/gamedev-mcp-server.exe"
args = ["port=<порт из окна AI Game Dev>", "client-transport=stdio"]
```

На macOS и Linux бинарник лежит в `Library/mcp-server/osx-arm64/`, `linux-x64/` и т. п., без `.exe`.

**Безопасность.** В локальном режиме без токена инструменты может вызвать любая программа на машине, а `csharp-exec` выполняет C# с правами редактора. На общей машине: **Window ▸ AI Game Dev** → **Authorization Token** → `token`, затем снова **Configure**.

После настройки агент должен переподключиться: в Claude Code — `/mcp` или новая сессия, в Codex и других — перезапуск. До этого те же инструменты доступны из терминала, раздел ниже.

## Инструменты, которые нужны каркасу

| Задача | Инструмент |
|---|---|
| Проверить, что мост жив | `unity-tool-list` |
| Ошибки консоли, состояние редактора, объекты сцены | `rql-query`; схему спроси у `rql-schema` |
| Обновить ассеты, проверить компиляцию, нажать пункт меню | `csharp-exec`: `AssetDatabase.Refresh()`, `EditorApplication.isCompiling`, `EditorUtility.scriptCompilationFailed`, `EditorApplication.ExecuteMenuItem("…")` |
| Поставить пакет | `package-add`, `package-search`, `package-list` |
| Тесты | `tests-run`: режим EditMode, сборка `<Имя>.Tests.EditMode` |
| Кадр объекта или сцены | `screenshot-isolated` |
| Без открытого редактора | `unity-mcp-cli compile "<проект>"`, `unity-mcp-cli test "<проект>" --mode EditMode` |

Часть инструментов скрыта по умолчанию: полный список — в документации пакета.

**Из терминала**, когда сервер ещё не подключён к сессии агента или агент MCP не поддерживает:

| Задача | Команда |
|---|---|
| Список инструментов | `unity-mcp-cli tools "<проект>"` |
| Вызвать инструмент | `unity-mcp-cli run-tool <имя> "<проект>" --input '<json>'` |
| Компиляция | `unity-mcp-cli compile "<проект>"`: код 0 — собралось, 6 — ошибки компиляции, 7 — редактор недоступен |
| Тесты | `unity-mcp-cli test "<проект>" --mode EditMode`: запускает отдельный редактор в пакетном режиме, мост не нужен; код 0 — прошли, 8 — упали |

Без входа на ai-game.dev эти команды идут в локальный сервер проекта.

## Грабли

- **Новый проект плагин начинает в облачном режиме.** Для локального подключения нужен `setup-mcp … --transport stdio` или **Custom** в окне AI Game Dev.
- **Проверяй мост по факту.** Ошибка подключения на старте сессии бывает ложной: вызови `unity-tool-list`, прежде чем решать, что моста нет.
- **После перекомпиляции** редактор перезагружает домен, и сессия моста рвётся. Подожди несколько секунд и повтори вызов.
- **Тесты на грязной сцене** могут отказать: перед `tests-run` сохрани или закрой изменённую сцену.
- **Фильтр по классу тестов** — короткое имя класса без пространства имён, иначе «No tests found».
- **Редактор один.** Тяжёлое (импорт, сборку, все тесты) запускай по одному, не параллельно.
- Мост не заменяет проверку игры глазами: Play и вид экрана смотрит пользователь.
