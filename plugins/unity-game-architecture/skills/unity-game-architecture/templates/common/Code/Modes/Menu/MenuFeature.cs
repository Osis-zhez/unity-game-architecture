using __ROOT__.Contracts;
using __ROOT__.Core;
using __ROOT__.Ecs;
using __ROOT__.Modes.Flow;
using Zenject;

namespace __ROOT__.Modes.Menu
{
   public sealed class MenuFeature : ModeFeature
   {
      public MenuFeature(IEcsWorldService ecs, IInstantiator instantiator) : base(ecs, instantiator)
      {
      }

      protected override void Compose()
      {
         AddModule<FlowModule>();
         AddSystem<MenuPlaySystem>(FrameStage.Scenario);
      }
   }

   public sealed class MenuPlaySystem : ModeSystem
   {
      private readonly IMenuInput _input;
      private readonly IChangeStateCommand _changeState;

      public MenuPlaySystem(IMenuInput input, IChangeStateCommand changeState)
      {
         _input = input;
         _changeState = changeState;
      }

      public override void Run()
      {
         if (_input.TryConsumePlay())
            _changeState.Game();
      }
   }
}
