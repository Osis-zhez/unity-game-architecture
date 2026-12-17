using __ROOT__.Ecs;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace __ROOT__.Domains.Wallet
{
   public sealed class WalletViewSystem : IProtoInitSystem, IProtoRunSystem
   {
      private readonly IWallet _wallet;
      private readonly IWalletPresenter _presenter;

      [DI] private WalletAspect _walletEvents;

      public WalletViewSystem(IWallet wallet, IWalletPresenter presenter)
      {
         _wallet = wallet;
         _presenter = presenter;
      }

      public void Init(IProtoSystems systems) => _presenter.ShowBalance(_wallet.Balance);

      public void Run()
      {
         foreach (ProtoEntity entity in _walletEvents.ChangedIt)
            _presenter.ShowBalance(_walletEvents.Changed.Get(entity).Balance);
      }
   }
}
