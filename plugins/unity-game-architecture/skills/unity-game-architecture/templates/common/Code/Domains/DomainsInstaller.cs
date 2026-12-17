using __ROOT__.Domains.Wallet;
using Zenject;

namespace __ROOT__.Domains
{
   public sealed class DomainsInstaller : Installer<DomainsInstaller>
   {
      public override void InstallBindings()
      {
         Container.BindInterfacesAndSelfTo<WalletAggregate>().AsSingle();
         Container.Bind<IWalletInput>().To<WalletInput>().AsSingle();
         Container.BindInterfacesAndSelfTo<WalletPresenter>().AsSingle();
      }
   }
}
