using __ROOT__.Core;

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
}
