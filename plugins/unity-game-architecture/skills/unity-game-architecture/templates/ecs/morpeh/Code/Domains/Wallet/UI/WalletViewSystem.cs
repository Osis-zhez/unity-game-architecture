using __ROOT__.Ecs;
using Scellecs.Morpeh;

namespace __ROOT__.Domains.Wallet
{
   public sealed class WalletViewSystem : ISystem
   {
      private readonly IWallet _wallet;
      private readonly IWalletPresenter _presenter;
      private Filter _facts;
      private Stash<WalletChanged> _factStash;

      public World World { get; set; }

      public WalletViewSystem(IWallet wallet, IWalletPresenter presenter)
      {
         _wallet = wallet;
         _presenter = presenter;
      }

      public void OnAwake()
      {
         _facts = World.Filter.With<WalletChanged>().With<EventTag>().Build();
         _factStash = World.GetStash<WalletChanged>();
         _presenter.ShowBalance(_wallet.Balance);
      }

      public void OnUpdate(float deltaTime)
      {
         foreach (Entity entity in _facts)
            _presenter.ShowBalance(_factStash.Get(entity).Balance);
      }

      public void Dispose()
      {
      }
   }
}
