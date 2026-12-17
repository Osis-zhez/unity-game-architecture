using __ROOT__.Contracts;
using __ROOT__.Core;
using __ROOT__.Domains.Wallet;
using __ROOT__.Ecs;
using __ROOT__.Modes.Flow;
using UnityEngine;
using Zenject;

namespace __ROOT__.Modes.Game
{
   public sealed class GameFeature : ModeFeature
   {
      public GameFeature(IEcsWorldService ecs, IInstantiator instantiator) : base(ecs, instantiator)
      {
      }

      protected override void Compose()
      {
         AddModule<FlowModule>();
         AddSystem<GameWalletSystem>(FrameStage.Domains);
         AddSystem<GameBackSystem>(FrameStage.Scenario);
         AddModule<WalletUiModule>();
      }
   }

   public sealed class GameWalletSystem : ModeSystem
   {
      private readonly IWalletInput _input;
      private readonly IWallet _wallet;
      private readonly IConfigService _configs;

      public GameWalletSystem(IWalletInput input, IWallet wallet, IConfigService configs)
      {
         _input = input;
         _wallet = wallet;
         _configs = configs;
      }

      public override void Run()
      {
         if (_input.TryConsumeAdd())
            _wallet.Add(_configs.Game.RewardStep);

         if (_input.TryConsumeSpend() && !_wallet.TrySpend(_configs.Game.SpendStep))
            Debug.Log("[Game] Not enough funds.");
      }
   }

   public sealed class GameBackSystem : ModeSystem
   {
      private readonly IGameHudInput _input;
      private readonly IChangeStateCommand _changeState;

      public GameBackSystem(IGameHudInput input, IChangeStateCommand changeState)
      {
         _input = input;
         _changeState = changeState;
      }

      public override void Run()
      {
         if (_input.TryConsumeBack())
            _changeState.Menu();
      }
   }
}
