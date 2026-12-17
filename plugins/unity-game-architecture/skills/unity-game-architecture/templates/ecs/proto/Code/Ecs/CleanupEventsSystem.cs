using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace __ROOT__.Ecs
{
   public sealed class CleanupEventsSystem : IProtoInitSystem, IProtoRunSystem
   {
      public const int MaxRequestFrames = 2;

      [DI] private EventsAspect _events;
      [DI] private ProtoWorld _world;

      public void Init(IProtoSystems systems)
      {
      }

      public void Run()
      {
         foreach (ProtoEntity entity in _events.Facts)
            _world.DelEntity(entity);

         foreach (ProtoEntity entity in _events.Requests)
         {
            ref RequestTag tag = ref _events.RequestTags.Get(entity);
            if (++tag.Frames < MaxRequestFrames)
               continue;

            Debug.LogWarning($"[Events] Request entity {entity} lived {MaxRequestFrames} frames without a handler and was removed.");
            _world.DelEntity(entity);
         }
      }
   }
}
