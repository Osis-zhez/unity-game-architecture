using Zenject;

namespace __ROOT__.Ecs
{
   public sealed class EcsInstaller : Installer<EcsInstaller>
   {
      public override void InstallBindings()
      {
         Container.BindInterfacesAndSelfTo<EcsWorldService>().AsSingle();
         Container.Bind<IFeatureFactory>().To<FeatureFactory>().AsSingle();
         Container.Bind<IFlowEvents>().To<FlowEvents>().AsSingle();
         Container.Bind<IWalletEvents>().To<WalletEvents>().AsSingle();
      }
   }
}
