using __ROOT__.Contracts;
using __ROOT__.Ecs;
using Scellecs.Morpeh;

namespace __ROOT__.Modes.Flow
{
   public sealed class ChangeStateSystem : ISystem
   {
      private readonly IGameStateMachine _states;
      private readonly ICurtainService _curtain;
      private Filter _requests;
      private Stash<StateChangeRequest> _requestStash;

      public World World { get; set; }

      public ChangeStateSystem(IGameStateMachine states, ICurtainService curtain)
      {
         _states = states;
         _curtain = curtain;
      }

      public void OnAwake()
      {
         _requests = World.Filter.With<StateChangeRequest>().With<RequestTag>().Build();
         _requestStash = World.GetStash<StateChangeRequest>();
      }

      public void OnUpdate(float deltaTime)
      {
         foreach (Entity entity in _requests)
         {
            ref StateChangeRequest request = ref _requestStash.Get(entity);
            _curtain.Show();
            _states.Schedule(request.Id, request.Key);
            World.RemoveEntity(entity);
         }
      }

      public void Dispose()
      {
      }
   }
}
