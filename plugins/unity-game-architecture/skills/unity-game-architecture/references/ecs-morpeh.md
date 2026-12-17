# Morpeh

**Состояние адаптера:** написан по API Morpeh 2023.1, компилятором не проверялся. В версии 2024 и новее API менялся (сущность стала структурой, другие правила фиксации изменений). При разворачивании собери проект. Если есть ошибки, правь только семь файлов адаптера по исходникам пакета, потом запиши ниже, на какой версии адаптер собрался.

## Лицензия

MIT.

## Установка

`Packages/manifest.json`:

```json
"com.scellecs.morpeh": "https://github.com/scellecs/morpeh.git?path=Scellecs.Morpeh"
```

Адрес и нужную ветку или тег сверьте с README проекта. Имя asmdef: `Scellecs.Morpeh` (в `ecs-refs.json`).

## Шпаргалка API (2023.1)

| Что | Как |
|---|---|
| Мир | `World.Create()`, `world.UpdateByUnity = false`, `world.Update(deltaTime)`, `world.Dispose()` |
| Сущность | `world.CreateEntity()`, `world.RemoveEntity(e)` |
| Компонент | структура с `IComponent`; `world.GetStash<T>()`; `stash.Add(e)`, `stash.Get(e)` возвращают `ref`; `stash.Has(e)`, `stash.Remove(e)` |
| Фильтр | `world.Filter.With<A>().Without<B>().Build()`; `foreach (Entity e in filter)` |
| Система | `ISystem`: свойство `World`, `OnAwake()`, `OnUpdate(float)`, `Dispose()` |
| Порядок | `world.CreateSystemsGroup()`, `group.AddSystem(system)`, `world.AddSystemsGroup(order, group)`, `world.RemoveSystemsGroup(group)` |

## Как устроен адаптер

- На каждый этап кадра — своя группа систем, номер этапа — порядок группы.
- Мир обновляется вручную из `ModeFeature.Tick()` (`UpdateByUnity = false`).
- `Clear()` пересоздаёт мир: так проще, чем удалять сущности по одной. Шины берут мир у `IEcsWorldService` при каждой публикации, поэтому новый мир подхватывается сам.
- `OnAwake` систем Morpeh зовёт при первом обновлении мира, а не в `ModeFeature.Init()`.

## Что проверить при первой сборке

- Есть ли `World.Create()`, `UpdateByUnity`, `Update(float)`, `RemoveSystemsGroup`.
- Видны ли изменения, сделанные одной системой, следующей системе в том же кадре. В 2023.1 изменения фиксируются после каждой системы. Если в вашей версии нужен явный `world.Commit()`, добавьте его после публикации событий в шинах.
