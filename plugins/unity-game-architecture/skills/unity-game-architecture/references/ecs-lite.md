# LeoECS Lite

**Состояние адаптера:** написан по API LeoECS Lite, компилятором не проверялся. При разворачивании собери проект. Если есть ошибки, правь только семь файлов адаптера по исходникам пакета, потом запиши ниже, на какой версии адаптер собрался.

## Лицензия

Посмотрите файл LICENSE в репозитории до выпуска игры: автор менял условия у своих библиотек.

## Установка

`Packages/manifest.json`:

```json
"com.leopotam.ecslite": "https://github.com/Leopotam/ecslite.git"
```

Адрес сверьте с README проекта. Имя asmdef: `Leopotam.EcsLite` (в `ecs-refs.json`). Если в пакете другое, поправьте `ecs-refs.json` до раскладки.

## Шпаргалка API

| Что | Как |
|---|---|
| Мир | `new EcsWorld()`, `world.NewEntity()` → `int`, `world.DelEntity(e)`, `world.GetAllEntities(ref int[] list)` → количество, `world.Destroy()` |
| Пул | `world.GetPool<T>()`; `pool.Add(e)`, `pool.Get(e)` возвращают `ref`; `pool.Has(e)`, `pool.Del(e)` |
| Фильтр | `world.Filter<A>().Inc<B>().Exc<C>().End()`; `foreach (int e in filter)` |
| Системы | `new EcsSystems(world)`, `.Add(system)`, `.Init()`, `.Run()`, `.Destroy()`; порядок — порядок добавления |
| Интерфейсы систем | `IEcsInitSystem.Init(IEcsSystems)`, `IEcsRunSystem.Run(IEcsSystems)`, `IEcsDestroySystem.Destroy(IEcsSystems)` |
| Мир внутри системы | `systems.GetWorld()` |

## Как устроен адаптер

- Весов у систем нет, поэтому `ModeFeature` копит системы списком и перед `Init` сортирует их по этапу, при равном этапе — по порядку добавления.
- `Clear()` удаляет все сущности через `GetAllEntities`.
- Фильтры и пулы системы берут в `Init` из `systems.GetWorld()`.

## Что проверить при первой сборке

- Есть ли `EcsWorld.GetAllEntities(ref int[])` и `EcsWorld.IsAlive()`.
- Сигнатуры интерфейсов систем (`Run(IEcsSystems)`).
- Удаление сущности внутри `foreach` по фильтру: в Lite фильтр откладывает изменения до конца перебора. Если в вашей версии это не так, собирайте сущности в список и удаляйте после перебора.
