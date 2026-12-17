using __ROOT__.Commands;
using __ROOT__.Contracts;
using __ROOT__.Domains;
using __ROOT__.Ecs;
using __ROOT__.Infrastructure;
using __ROOT__.Modes;
using __ROOT__.Modes.Boot;
using Zenject;

namespace __ROOT__.App
{
   public sealed class BootstrapInstaller : MonoInstaller, IInitializable
   {
      public override void InstallBindings()
      {
         InfrastructureInstaller.Install(Container);
         EcsInstaller.Install(Container);
         DomainsInstaller.Install(Container);
         CommandsInstaller.Install(Container);
         ModesInstaller.Install(Container);

         Container.BindInterfacesTo<BootstrapInstaller>().FromInstance(this).AsSingle();
      }

      public void Initialize()
      {
         Container.Resolve<IGameStateMachine>().Enter<BootstrapState>();
      }
   }
}
