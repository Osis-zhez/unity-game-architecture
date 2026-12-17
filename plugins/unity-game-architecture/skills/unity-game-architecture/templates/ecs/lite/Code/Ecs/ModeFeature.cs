using System;
using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Zenject;

namespace __ROOT__.Ecs
{
   public abstract class ModeFeature
   {
      private readonly IEcsWorldService _ecs;
      private readonly IInstantiator _instantiator;
      private readonly EcsSystems _systems;
      private readonly List<(int Stage, int Order, IEcsSystem System)> _pending = new();
      private bool _inited;

      protected ModeFeature(IEcsWorldService ecs, IInstantiator instantiator)
      {
         _ecs = ecs;
         _instantiator = instantiator;
         _systems = new EcsSystems(ecs.World);
      }

      protected abstract void Compose();

      public void Init()
      {
         Compose();
         foreach (var (_, _, system) in _pending.OrderBy(p => p.Stage).ThenBy(p => p.Order))
            _systems.Add(system);

         _pending.Clear();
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
         IEcsSystem ecsSystem = system switch
         {
            IEcsSystem native => native,
            IModeSystem mode => new ModeSystemAdapter(mode),
            _ => throw new ArgumentException($"{typeof(TSystem).Name} is neither an ECS system nor an IModeSystem."),
         };

         _pending.Add((stage, _pending.Count, ecsSystem));
         return this;
      }

      private sealed class ModeSystemAdapter : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
      {
         private readonly IModeSystem _system;

         public ModeSystemAdapter(IModeSystem system)
         {
            _system = system;
         }

         public void Init(IEcsSystems systems) => _system.Init();
         public void Run(IEcsSystems systems) => _system.Run();
         public void Destroy(IEcsSystems systems) => _system.Destroy();
      }
   }
}
