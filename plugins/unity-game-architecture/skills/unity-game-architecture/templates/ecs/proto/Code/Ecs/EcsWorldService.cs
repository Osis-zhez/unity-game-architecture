using System;
using Leopotam.EcsProto;

namespace __ROOT__.Ecs
{
   public interface IEcsWorldService
   {
      ProtoWorld World { get; }
      GameAspect Aspect { get; }

      void Clear();
   }

   public sealed class EcsWorldService : IEcsWorldService, IDisposable
   {
      public ProtoWorld World { get; }
      public GameAspect Aspect { get; }

      public EcsWorldService()
      {
         Aspect = new GameAspect();
         World = new ProtoWorld(Aspect);
      }

      public void Clear() => World.Clear();

      public void Dispose()
      {
         if (World.IsAlive())
            World.Destroy();
      }
   }
}
