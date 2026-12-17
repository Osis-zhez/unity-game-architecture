using __ROOT__.Modes.Boot;
using __ROOT__.Modes.Game;
using __ROOT__.Modes.Menu;
using Zenject;

namespace __ROOT__.Modes
{
   public sealed class ModesInstaller : Installer<ModesInstaller>
   {
      public override void InstallBindings()
      {
         BindStates();

         Container.Bind<IMenuInput>().To<MenuInput>().AsSingle();
         Container.BindInterfacesAndSelfTo<MenuPresenter>().AsSingle();

         Container.Bind<IGameHudInput>().To<GameHudInput>().AsSingle();
         Container.BindInterfacesAndSelfTo<GameHudPresenter>().AsSingle();
      }

      private void BindStates()
      {
         Container.BindInterfacesAndSelfTo<BootstrapState>().AsSingle();
         Container.BindInterfacesAndSelfTo<MenuLoadState>().AsSingle();
         Container.BindInterfacesAndSelfTo<MenuLoopState>().AsSingle();
         Container.BindInterfacesAndSelfTo<GameLoadState>().AsSingle();
         Container.BindInterfacesAndSelfTo<GameLoopState>().AsSingle();
      }
   }
}
