using Scellecs.Morpeh;
using UnityEngine;

namespace __ROOT__.Ecs
{
   public sealed class CleanupEventsSystem : ISystem
   {
      public const int MaxRequestFrames = 2;

      private Filter _facts;
      private Filter _requests;
      private Stash<RequestTag> _requestTags;

      public World World { get; set; }

      public void OnAwake()
      {
         _facts = World.Filter.With<EventTag>().Build();
         _requests = World.Filter.With<RequestTag>().Build();
         _requestTags = World.GetStash<RequestTag>();
      }

      public void OnUpdate(float deltaTime)
      {
         foreach (Entity entity in _facts)
            World.RemoveEntity(entity);

         foreach (Entity entity in _requests)
         {
            ref RequestTag tag = ref _requestTags.Get(entity);
            if (++tag.Frames < MaxRequestFrames)
               continue;

            Debug.LogWarning($"[Events] Request entity {entity} lived {MaxRequestFrames} frames without a handler and was removed.");
            World.RemoveEntity(entity);
         }
      }

      public void Dispose()
      {
      }
   }
}
