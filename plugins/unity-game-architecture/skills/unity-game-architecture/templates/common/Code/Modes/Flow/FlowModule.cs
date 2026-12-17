using __ROOT__.Core;
using __ROOT__.Ecs;

namespace __ROOT__.Modes.Flow
{
   public sealed class FlowModule : IFeatureModule
   {
      public void Install(ModeFeature feature)
      {
         feature.AddSystem<ChangeStateSystem>(FrameStage.EndOfFrame);
         feature.AddSystem<CleanupEventsSystem>(FrameStage.Cleanup);
      }
   }
}
