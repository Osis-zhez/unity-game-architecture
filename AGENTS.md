# Для ИИ-агента

Этот файл — вход для любого ИИ-агента: Codex, Claude Code, Cursor, Gemini CLI и других. Если пользователь дал ссылку на этот репозиторий и просит развернуть архитектуру, действуй так.

## Что нужно от тебя

Доступ к файлам и терминалу на машине пользователя. Если у тебя его нет (чат в браузере), прочитай канон, отвечай на вопросы по нему и скажи пользователю, что разворачивать нужно агентом с доступом к проекту.

## Развернуть

1. **Возьми репозиторий** во временную папку, не в проект пользователя:
   ```
   git clone --depth 1 https://github.com/Osis-zhez/unity-game-architecture.git <временная папка>
   ```
   Без git — архив `https://github.com/Osis-zhez/unity-game-architecture/archive/refs/heads/main.zip`.
2. **Папка скилла** — `plugins/unity-game-architecture/skills/unity-game-architecture/`. Прочитай целиком `SKILL.md` и `ARCHITECTURE.md` из неё.
3. **Иди по разделу «Развернуть каркас» в `SKILL.md`** — от поиска проекта до итога. Пути вида `<папка скилла>` — это папка из шага 2.
4. **Инструменты.** `SKILL.md` написан под Claude Code. Если у тебя нет названного инструмента, бери замену:
   - вопрос пользователю — обычным сообщением, все вопросы сразу;
   - инструменты моста Unity MCP (`csharp-exec`, `rql-query`, `tests-run`, `package-add`) — из твоей сессии, если сервер подключён, иначе из терминала: `unity-mcp-cli run-tool <имя> "<проект>" --input '<json>'`, `unity-mcp-cli compile "<проект>"`, `unity-mcp-cli test "<проект>" --mode EditMode`;
   - настройка моста под тебя — `unity-mcp-cli setup-mcp <твой id> "<проект>" --transport stdio`, id смотри в `unity-mcp-cli setup-mcp --list`.

## Правила

- Пакеты, правки `Packages/manifest.json`, установка программ — только после «да» пользователя.
- Ничего в проекте не перезаписывай и не удаляй.
- Вход в аккаунты, пароли и проверку игры в Play делает пользователь.

## Поставить как скилл

Чтобы скилл работал и в следующих сессиях, скопируй папку скилла:

| Агент | Куда |
|---|---|
| Claude Code | `~/.claude/skills/unity-game-architecture/`, или через `/plugin marketplace add Osis-zhez/unity-game-architecture` |
| Codex | `~/.agents/skills/unity-game-architecture/` — для всех проектов, `.agents/skills/unity-game-architecture/` в проекте — только для него |
| другие | в папку скиллов агента, если он их поддерживает; иначе положи `ARCHITECTURE.md` в проект и сошлись на него из файла правил агента |

## Ссылки на файлы

- Канон: https://github.com/Osis-zhez/unity-game-architecture/blob/main/plugins/unity-game-architecture/skills/unity-game-architecture/ARCHITECTURE.md
- Скилл: https://github.com/Osis-zhez/unity-game-architecture/blob/main/plugins/unity-game-architecture/skills/unity-game-architecture/SKILL.md
- Мост Unity MCP: https://github.com/Osis-zhez/unity-game-architecture/blob/main/plugins/unity-game-architecture/skills/unity-game-architecture/references/unity-mcp.md
