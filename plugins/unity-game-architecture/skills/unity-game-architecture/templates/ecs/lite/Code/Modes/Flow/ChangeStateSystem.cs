using __ROOT__.Contracts;
using __ROOT__.Ecs;
using Leopotam.EcsLite;

namespace __ROOT__.Modes.Flow
{
   public sealed class ChangeStateSystem : IEcsInitSystem, IEcsRunSystem
   {
      private readonly IGameStateMachine _states;
      private readonly ICurtainService _curtain;
      private EcsWorld _world;
      private EcsFilter _requests;
      private EcsPool<StateChangeRequest> _requestPool;

      public ChangeStateSystem(IGameStateMachine states, ICurtainService curtain)
      {
         _states = states;
         _curtain = curtain;
      }

      public void Init(IEcsSystems systems)
      {
         _world = systems.GetWorld();
         _requests = _world.Filter<StateChangeRequest>().Inc<RequestTag>().End();
         _requestPool = _world.GetPool<StateChangeRequest>();
      }

      public void Run(IEcsSystems systems)
      {
         foreach (int entity in _requests)
         {
            ref StateChangeRequest request = ref _requestPool.Get(entity);
            _curtain.Show();
            _states.Schedule(request.Id, request.Key);
            _world.DelEntity(entity);
         }
      }
   }
}
