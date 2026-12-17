using System;
using Leopotam.EcsLite;

namespace __ROOT__.Ecs
{
   public interface IEcsWorldService
   {
      EcsWorld World { get; }

      void Clear();
   }

   public sealed class EcsWorldService : IEcsWorldService, IDisposable
   {
      private int[] _entities = Array.Empty<int>();

      public EcsWorld World { get; } = new();

      public void Clear()
      {
         int count = World.GetAllEntities(ref _entities);
         for (int i = 0; i < count; i++)
            World.DelEntity(_entities[i]);
      }

      public void Dispose()
      {
         if (World.IsAlive())
            World.Destroy();
      }
   }
}
