# LeoECS Proto

**Состояние адаптера:** собран компилятором вместе со всем каркасом и прогнан вне Unity: этапы идут по порядку, аспекты внедряются, факт гаснет в конце кадра, запрос снимает обработчик, мир чистится на выходе из режима. Проверено на Proto 2025 года из официального репозитория.

## Лицензия

MIT-ZARYA. Бесплатно, можно менять и распространять, но с условием: если игра переведена на несколько языков, в ней обязательна русская локализация, не менее полная, чем любая другая. Файл лицензии распространяется вместе с кодом. Если условие не подходит, выбирайте другой ECS.

## Установка

`Packages/manifest.json`:

```json
"ru.leopotam.ecsproto": "https://gitverse.ru/leopotam/ecsproto.git",
"ru.leopotam.ecsproto-qol": "https://gitverse.ru/leopotam/ecsproto-qol.git"
```

Официальный источник — только gitverse.ru/leopotam. Копии на других сайтах автор называет неофициальными.

Имена asmdef: `Leopotam.EcsProto`, `Leopotam.EcsProto.QoL` (уже в `ecs-refs.json`).

Proto требует C# 9. Внутренние проверки работают только в DEBUG-сборках.

## Шпаргалка API

| Что | Как |
|---|---|
| Мир | `new ProtoWorld(rootAspect)`, `world.Clear()`, `world.Destroy()`, `world.DelEntity(e)` |
| Аспект | класс от `ProtoAspectInject`: поля `ProtoPool<T>` создаются сами, вложенные аспекты тоже, поля `ProtoIt` нужно создать заранее (`new ProtoIt(new[] { typeof(A), typeof(B) })`) |
| Сущность | пустых сущностей нет: `ref var c = ref pool.NewEntity(out ProtoEntity e)` |
| Компонент | `pool.Add(e)`, `pool.Get(e)`, `pool.Has(e)`, `pool.Del(e)` — все возвращают `ref` |
| Перебор | `foreach (ProtoEntity e in it)`; удалять сущность внутри перебора можно |
| Системы | `ProtoSystems`, `AddSystem(system, weight)`, веса по возрастанию; `Init()`, `Run()`, `Destroy()` |
| Интерфейсы систем | `IProtoInitSystem.Init(IProtoSystems)`, `IProtoRunSystem.Run()`, `IProtoDestroySystem.Destroy()` |
| Внедрение | модуль `AutoInjectModule` (QoL) и атрибут `[DI]` на полях-аспектах, итераторах и мире |

## Как устроен адаптер

- Корневой аспект `GameAspect` держит аспекты тем: `EventsAspect` (метки), `FlowAspect` (смена состояния), `WalletAspect` (факты кошелька). Новая тема — новый аспект и поле в `GameAspect`.
- `AutoInjectModule` добавляется первым и стоит на весе 0, поэтому внедрение проходит раньше `Init` систем каркаса (их этапы от 100).
- Этап кадра — это вес системы.

## Что проверить при обновлении Proto

- Не стал ли `ProtoWorld.NewEntity()` публичным или, наоборот, не убран ли `pool.NewEntity(out e)`.
- Порядок весов в `ProtoSystems.Init` по возрастанию.
- `IProtoPostRunSystem` в официальной версии может отсутствовать. Каркас его не использует: очистка идёт обычной системой на последнем этапе.
