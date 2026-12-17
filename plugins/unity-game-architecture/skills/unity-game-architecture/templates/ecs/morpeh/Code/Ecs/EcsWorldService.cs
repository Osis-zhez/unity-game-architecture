using System;
using Scellecs.Morpeh;

namespace __ROOT__.Ecs
{
   public interface IEcsWorldService
   {
      World World { get; }

      void Clear();
   }

   public sealed class EcsWorldService : IEcsWorldService, IDisposable
   {
      public World World { get; private set; }

      public EcsWorldService()
      {
         World = CreateWorld();
      }

      public void Clear()
      {
         World.Dispose();
         World = CreateWorld();
      }

      public void Dispose() => World.Dispose();

      private static World CreateWorld()
      {
         World world = World.Create();
         world.UpdateByUnity = false;
         return world;
      }
   }
}
