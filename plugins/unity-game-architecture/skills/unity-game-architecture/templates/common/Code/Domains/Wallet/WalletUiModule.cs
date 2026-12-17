using __ROOT__.Core;
using __ROOT__.Ecs;

namespace __ROOT__.Domains.Wallet
{
   public sealed class WalletUiModule : IFeatureModule
   {
      public void Install(ModeFeature feature)
      {
         feature.AddSystem<WalletViewSystem>(FrameStage.Presentation);
      }
   }
}
