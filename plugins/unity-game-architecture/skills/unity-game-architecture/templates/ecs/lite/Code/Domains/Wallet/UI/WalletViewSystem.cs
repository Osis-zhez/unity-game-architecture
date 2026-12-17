using __ROOT__.Ecs;
using Leopotam.EcsLite;

namespace __ROOT__.Domains.Wallet
{
   public sealed class WalletViewSystem : IEcsInitSystem, IEcsRunSystem
   {
      private readonly IWallet _wallet;
      private readonly IWalletPresenter _presenter;
      private EcsFilter _facts;
      private EcsPool<WalletChanged> _factPool;

      public WalletViewSystem(IWallet wallet, IWalletPresenter presenter)
      {
         _wallet = wallet;
         _presenter = presenter;
      }

      public void Init(IEcsSystems systems)
      {
         EcsWorld world = systems.GetWorld();
         _facts = world.Filter<WalletChanged>().Inc<EventTag>().End();
         _factPool = world.GetPool<WalletChanged>();
         _presenter.ShowBalance(_wallet.Balance);
      }

      public void Run(IEcsSystems systems)
      {
         foreach (int entity in _facts)
            _presenter.ShowBalance(_factPool.Get(entity).Balance);
      }
   }
}
