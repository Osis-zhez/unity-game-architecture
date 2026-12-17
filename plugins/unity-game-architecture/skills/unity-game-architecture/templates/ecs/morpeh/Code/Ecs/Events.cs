using __ROOT__.Core;
using Scellecs.Morpeh;

namespace __ROOT__.Ecs
{
   public struct EventTag : IComponent
   {
   }

   public struct RequestTag : IComponent
   {
      public int Frames;
   }

   public struct StateChangeRequest : IComponent
   {
      public GameStateId Id;
      public string Key;
   }

   public struct WalletChanged : IComponent
   {
      public int Balance;
      public int Delta;
   }
}
