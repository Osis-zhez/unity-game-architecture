using Leopotam.EcsLite;
using UnityEngine;

namespace __ROOT__.Ecs
{
   public sealed class CleanupEventsSystem : IEcsInitSystem, IEcsRunSystem
   {
      public const int MaxRequestFrames = 2;

      private EcsWorld _world;
      private EcsFilter _facts;
      private EcsFilter _requests;
      private EcsPool<RequestTag> _requestTags;

      public void Init(IEcsSystems systems)
      {
         _world = systems.GetWorld();
         _facts = _world.Filter<EventTag>().End();
         _requests = _world.Filter<RequestTag>().End();
         _requestTags = _world.GetPool<RequestTag>();
      }

      public void Run(IEcsSystems systems)
      {
         foreach (int entity in _facts)
            _world.DelEntity(entity);

         foreach (int entity in _requests)
         {
            ref RequestTag tag = ref _requestTags.Get(entity);
            if (++tag.Frames < MaxRequestFrames)
               continue;

            Debug.LogWarning($"[Events] Request entity {entity} lived {MaxRequestFrames} frames without a handler and was removed.");
            _world.DelEntity(entity);
         }
      }
   }
}
