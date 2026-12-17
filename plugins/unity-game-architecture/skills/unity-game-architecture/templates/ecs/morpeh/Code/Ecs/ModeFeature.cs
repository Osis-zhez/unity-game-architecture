using System;
using System.Collections.Generic;
using Scellecs.Morpeh;
using UnityEngine;
using Zenject;

namespace __ROOT__.Ecs
{
   public abstract class ModeFeature
   {
      private readonly IEcsWorldService _ecs;
      private readonly IInstantiator _instantiator;
      private readonly SortedDictionary<int, SystemsGroup> _stages = new();
      private bool _inited;

      protected ModeFeature(IEcsWorldService ecs, IInstantiator instantiator)
      {
         _ecs = ecs;
         _instantiator = instantiator;
      }

      protected abstract void Compose();

      public void Init()
      {
         Compose();
         foreach (KeyValuePair<int, SystemsGroup> stage in _stages)
            _ecs.World.AddSystemsGroup(stage.Key, stage.Value);

         _inited = true;
      }

      public void Tick()
      {
         if (_inited)
            _ecs.World.Update(Time.deltaTime);
      }

      public void Destroy()
      {
         if (_inited)
            foreach (SystemsGroup group in _stages.Values)
               _ecs.World.RemoveSystemsGroup(group);

         _stages.Clear();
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
         ISystem morpehSystem = system switch
         {
            ISystem native => native,
            IModeSystem mode => new ModeSystemAdapter(mode),
            _ => throw new ArgumentException($"{typeof(TSystem).Name} is neither an ECS system nor an IModeSystem."),
         };

         if (!_stages.TryGetValue(stage, out SystemsGroup group))
         {
            group = _ecs.World.CreateSystemsGroup();
            _stages.Add(stage, group);
         }

         group.AddSystem(morpehSystem);
         return this;
      }

      private sealed class ModeSystemAdapter : ISystem
      {
         private readonly IModeSystem _system;

         public World World { get; set; }

         public ModeSystemAdapter(IModeSystem system)
         {
            _system = system;
         }

         public void OnAwake() => _system.Init();
         public void OnUpdate(float deltaTime) => _system.Run();
         public void Dispose() => _system.Destroy();
      }
   }
}
