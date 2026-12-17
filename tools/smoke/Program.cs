using System;
using System.Collections.Generic;
using Sample.Contracts;
using Sample.Core;
using Sample.Domains.Wallet;
using Sample.Ecs;
using Sample.Commands;
using Sample.Modes.Flow;
using Zenject;

public static class Program
{
   private sealed class FakeCurtain : ICurtainService
   {
      public bool IsShown { get; private set; }
      public void Show() => IsShown = true;
      public void Hide() => IsShown = false;
   }

   private sealed class FakeStates : IGameStateMachine
   {
      public readonly List<(GameStateId, string)> Scheduled = new();
      public GameStateId CurrentRoute => GameStateId.None;
      public void Enter<TState>() where TState : class, IState { }
      public void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload> { }
      public void Schedule(GameStateId id, string key) => Scheduled.Add((id, key));
   }

   public sealed class ScriptSystem : ModeSystem
   {
      public static int Frame;
      private readonly IWallet _wallet;
      private readonly IChangeStateCommand _changeState;

      public ScriptSystem(IWallet wallet, IChangeStateCommand changeState)
      {
         _wallet = wallet;
         _changeState = changeState;
      }

      public override void Run()
      {
         Frame++;
         if (Frame != 1)
            return;

         _wallet.Add(5);
         _changeState.Menu();
      }
   }

   public sealed class SmokeFeature : ModeFeature
   {
      public SmokeFeature(IEcsWorldService ecs, IInstantiator instantiator) : base(ecs, instantiator)
      {
      }

      protected override void Compose()
      {
         AddModule<FlowModule>();
         AddSystem<ScriptSystem>(FrameStage.Domains);
         AddModule<WalletUiModule>();
      }
   }

   public static int Main()
   {
      var di = new MiniInstantiator();
      var curtain = new FakeCurtain();
      var states = new FakeStates();
      di.Register<ICurtainService>(curtain);
      di.Register<IGameStateMachine>(states);
      var ecsService = new EcsWorldService();
      di.Register<IEcsWorldService>(ecsService);
      di.Register<IFlowEvents>(new FlowEvents(ecsService));
      di.Register<IWalletEvents>(new WalletEvents(ecsService));
      var wallet = new WalletAggregate(di.Resolve<IWalletEvents>(), null);
      di.Register<IWallet>(wallet);
      var presenter = new WalletPresenter(new WalletInput());
      di.Register<IWalletPresenter>(presenter);
      di.Register<IChangeStateCommand>(new ChangeStateCommand(di.Resolve<IFlowEvents>()));
      di.Register<IFeatureFactory>(new FeatureFactory(di));

      var shown = new List<int>();
      presenter.BalanceChanged += shown.Add;

      IEcsWorldService ecs = ecsService;
      var feature = di.Resolve<IFeatureFactory>().Create<SmokeFeature>();
      feature.Init();
      feature.Tick();
      int aliveAfterFrame1 = Alive(ecs);
      feature.Tick();

      int failures = 0;
      failures += Check("presenter got 0 on init then 5 from fact", string.Join(",", shown) == "0,5");
      failures += Check("state change scheduled once to Menu", states.Scheduled.Count == 1 && states.Scheduled[0].Item1 == GameStateId.Menu);
      failures += Check("curtain raised before switch", curtain.IsShown);
      failures += Check("no entities left after frame 1 (fact cleaned, request handled)", aliveAfterFrame1 == 0);

      wallet.Add(1);
      failures += Check("fact published outside run is alive until clear", Alive(ecs) == 1);
      feature.Destroy();
      failures += Check("destroy clears world", Alive(ecs) == 0);
      ((IDisposable)ecs).Dispose();

      Console.WriteLine(failures == 0 ? "SMOKE OK" : $"SMOKE FAILED: {failures}");
      return failures == 0 ? 0 : 1;
   }

   private static int Alive(IEcsWorldService ecs)
   {
      var gens = ecs.World.EntityGens();
      int alive = 0;
      for (int i = 0; i < gens.Len(); i++)
         if (gens.Get(i) > 0)
            alive++;
      return alive;
   }

   private static int Check(string what, bool ok)
   {
      Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {what}");
      return ok ? 0 : 1;
   }
}
