using __ROOT__.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace __ROOT__.Ecs
{
   public struct EventTag
   {
   }

   public struct RequestTag
   {
      public int Frames;
   }

   public struct StateChangeRequest
   {
      public GameStateId Id;
      public string Key;
   }

   public struct WalletChanged
   {
      public int Balance;
      public int Delta;
   }

   public sealed class EventsAspect : ProtoAspectInject
   {
      public ProtoPool<EventTag> EventTags;
      public ProtoPool<RequestTag> RequestTags;
      public readonly ProtoIt Facts = new(new[] { typeof(EventTag) });
      public readonly ProtoIt Requests = new(new[] { typeof(RequestTag) });
   }

   public sealed class FlowAspect : ProtoAspectInject
   {
      public ProtoPool<StateChangeRequest> StateChangeRequests;
      public readonly ProtoIt StateChangeRequestIt = new(new[] { typeof(RequestTag), typeof(StateChangeRequest) });
   }

   public sealed class WalletAspect : ProtoAspectInject
   {
      public ProtoPool<WalletChanged> Changed;
      public readonly ProtoIt ChangedIt = new(new[] { typeof(EventTag), typeof(WalletChanged) });
   }

   public sealed class GameAspect : ProtoAspectInject
   {
      public EventsAspect Events;
      public FlowAspect Flow;
      public WalletAspect Wallet;
   }
}
