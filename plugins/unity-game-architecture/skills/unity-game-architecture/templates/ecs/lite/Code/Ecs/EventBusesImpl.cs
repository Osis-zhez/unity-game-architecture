using __ROOT__.Core;
using Leopotam.EcsLite;

namespace __ROOT__.Ecs
{
   public sealed class FlowEvents : IFlowEvents
   {
      private readonly IEcsWorldService _ecs;

      public FlowEvents(IEcsWorldService ecs)
      {
         _ecs = ecs;
      }

      public void RequestState(GameStateId id, string key)
      {
         EcsWorld world = _ecs.World;
         int entity = world.NewEntity();
         ref StateChangeRequest request = ref world.GetPool<StateChangeRequest>().Add(entity);
         request.Id = id;
         request.Key = key;
         world.GetPool<RequestTag>().Add(entity);
      }
   }

   public sealed class WalletEvents : IWalletEvents
   {
      private readonly IEcsWorldService _ecs;

      public WalletEvents(IEcsWorldService ecs)
      {
         _ecs = ecs;
      }

      public void Changed(int balance, int delta)
      {
         EcsWorld world = _ecs.World;
         int entity = world.NewEntity();
         ref WalletChanged fact = ref world.GetPool<WalletChanged>().Add(entity);
         fact.Balance = balance;
         fact.Delta = delta;
         world.GetPool<EventTag>().Add(entity);
      }
   }
}
