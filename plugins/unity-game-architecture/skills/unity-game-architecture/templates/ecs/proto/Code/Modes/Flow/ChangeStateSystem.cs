using __ROOT__.Contracts;
using __ROOT__.Ecs;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace __ROOT__.Modes.Flow
{
   public sealed class ChangeStateSystem : IProtoInitSystem, IProtoRunSystem
   {
      private readonly IGameStateMachine _states;
      private readonly ICurtainService _curtain;

      [DI] private FlowAspect _flow;
      [DI] private ProtoWorld _world;

      public ChangeStateSystem(IGameStateMachine states, ICurtainService curtain)
      {
         _states = states;
         _curtain = curtain;
      }

      public void Init(IProtoSystems systems)
      {
      }

      public void Run()
      {
         foreach (ProtoEntity entity in _flow.StateChangeRequestIt)
         {
            ref StateChangeRequest request = ref _flow.StateChangeRequests.Get(entity);
            _curtain.Show();
            _states.Schedule(request.Id, request.Key);
            _world.DelEntity(entity);
         }
      }
   }
}
