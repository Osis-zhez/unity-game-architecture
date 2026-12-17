using __ROOT__.Core;
using Scellecs.Morpeh;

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
         World world = _ecs.World;
         Entity entity = world.CreateEntity();
         ref StateChangeRequest request = ref world.GetStash<StateChangeRequest>().Add(entity);
         request.Id = id;
         request.Key = key;
         world.GetStash<RequestTag>().Add(entity);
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
         World world = _ecs.World;
         Entity entity = world.CreateEntity();
         ref WalletChanged fact = ref world.GetStash<WalletChanged>().Add(entity);
         fact.Balance = balance;
         fact.Delta = delta;
         world.GetStash<EventTag>().Add(entity);
      }
   }
}
