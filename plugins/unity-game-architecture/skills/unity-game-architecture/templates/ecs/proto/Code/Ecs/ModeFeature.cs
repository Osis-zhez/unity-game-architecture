using System;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Zenject;

namespace __ROOT__.Ecs
{
   public abstract class ModeFeature
   {
      private readonly IEcsWorldService _ecs;
      private readonly IInstantiator _instantiator;
      private readonly ProtoSystems _systems;
      private bool _inited;

      protected ModeFeature(IEcsWorldService ecs, IInstantiator instantiator)
      {
         _ecs = ecs;
         _instantiator = instantiator;
         _systems = new ProtoSystems(ecs.World);
         _systems.AddModule(new AutoInjectModule());
      }

      protected abstract void Compose();

      public void Init()
      {
         Compose();
         _systems.Init();
         _inited = true;
      }

      public void Tick()
      {
         if (_inited)
            _systems.Run();
      }

      public void Destroy()
      {
         if (_inited)
            _systems.Destroy();

         _inited = false;
         _ecs.Clear();
      }

      public ModeFeature AddModule<TModule>() where TModule : IFeatureModule
      {
         _instantiator.Instantiate<TModule>().Install(this);
         return this;
      }

      public ModeFeature AddSystem<TSystem>(int stage) where TSystem : class
      {
         object system = _instantiator.Instantiate<TSystem>();
         switch (system)
         {
            case IProtoSystem protoSystem:
               _systems.AddSystem(protoSystem, stage);
               break;
            case IModeSystem modeSystem:
               _systems.AddSystem(new ModeSystemAdapter(modeSystem), stage);
               break;
            default:
               throw new ArgumentException($"{typeof(TSystem).Name} is neither an ECS system nor an IModeSystem.");
         }

         return this;
      }

      private sealed class ModeSystemAdapter : IProtoInitSystem, IProtoRunSystem, IProtoDestroySystem
      {
         private readonly IModeSystem _system;

         public ModeSystemAdapter(IModeSystem system)
         {
            _system = system;
         }

         public void Init(IProtoSystems systems) => _system.Init();
         public void Run() => _system.Run();
         public void Destroy() => _system.Destroy();
      }
   }
}
