using __ROOT__.Core;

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
         GameAspect aspect = _ecs.Aspect;
         ref StateChangeRequest request = ref aspect.Flow.StateChangeRequests.NewEntity(out var entity);
         request.Id = id;
         request.Key = key;
         aspect.Events.RequestTags.Add(entity);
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
         GameAspect aspect = _ecs.Aspect;
         ref WalletChanged fact = ref aspect.Wallet.Changed.NewEntity(out var entity);
         fact.Balance = balance;
         fact.Delta = delta;
         aspect.Events.EventTags.Add(entity);
      }
   }
}
