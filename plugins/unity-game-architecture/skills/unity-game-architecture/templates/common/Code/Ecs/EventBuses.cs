using __ROOT__.Core;

namespace __ROOT__.Ecs
{
   public interface IFlowEvents
   {
      void RequestState(GameStateId id, string key);
   }

   public interface IWalletEvents
   {
      void Changed(int balance, int delta);
   }
}
