# Unity MCP — мост ИИ к редактору

Пакет «AI Game Developer» Ивана Мурзака: `com.ivanmurzak.unity.mcp`, лицензия Apache-2.0, исходники — `https://github.com/IvanMurzak/Unity-MCP`. Плагин в редакторе отдаёт свои инструменты MCP-серверу, Claude Code зовёт их через сервер. Нужна Unity 2022.3 или новее. Справка написана по версии 2.0.1: если команды или имена инструментов не совпадают, смотри README пакета.

Мост нужен только для работы с ИИ: игра от него не зависит, в сборку игрока он по умолчанию не попадает.

## Установка

Ставь только после «да» пользователя. Выбери один способ.

**CLI** (Node.js 22.14+, редактор не нужен):

```
npm install -g unity-mcp-cli
unity-mcp-cli install-plugin "<путь к проекту>"
unity-mcp-cli setup-mcp claude-code "<путь к проекту>" --transport stdio
```

`install-plugin` дописывает плагин в `Packages/manifest.json`, `setup-mcp` пишет настройку Claude Code в проект. `--transport stdio` — локальный сервер без аккаунта.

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

Предлагай локальное подключение. В Unity: **Window ▸ AI Game Dev** → подключение **Custom** → **Configure** для Claude Code. Это то же, что делает `setup-mcp … --transport stdio`.

Вручную, `.mcp.json` в корне проекта:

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

На macOS и Linux бинарник лежит в `Library/mcp-server/osx-arm64/`, `linux-x64/` и т. п., без `.exe`.

**Безопасность.** В локальном режиме без токена инструменты может вызвать любая программа на машине, а `csharp-exec` выполняет C# с правами редактора. На общей машине: **Window ▸ AI Game Dev** → **Authorization Token** → `token`, затем снова **Configure**.

После настройки Claude Code должен переподключиться: новая сессия или `/mcp`.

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

## Грабли

- **Проверяй мост по факту.** Ошибка подключения на старте сессии бывает ложной: вызови `unity-tool-list`, прежде чем решать, что моста нет.
- **После перекомпиляции** редактор перезагружает домен, и сессия моста рвётся. Подожди несколько секунд и повтори вызов.
- **Тесты на грязной сцене** могут отказать: перед `tests-run` сохрани или закрой изменённую сцену.
- **Фильтр по классу тестов** — короткое имя класса без пространства имён, иначе «No tests found».
- **Редактор один.** Тяжёлое (импорт, сборку, все тесты) запускай по одному, не параллельно.
- Мост не заменяет проверку игры глазами: Play и вид экрана смотрит пользователь.
