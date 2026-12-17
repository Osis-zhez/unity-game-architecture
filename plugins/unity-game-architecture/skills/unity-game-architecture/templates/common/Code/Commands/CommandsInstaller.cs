using __ROOT__.Contracts;
using Zenject;

namespace __ROOT__.Commands
{
   public sealed class CommandsInstaller : Installer<CommandsInstaller>
   {
      public override void InstallBindings()
      {
         Container.Bind<IChangeStateCommand>().To<ChangeStateCommand>().AsSingle();
      }
   }
}
