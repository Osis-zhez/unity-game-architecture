using __ROOT__.Contracts;
using __ROOT__.Data;

namespace __ROOT__.Infrastructure
{
   public sealed class ProgressService : IProgressService
   {
      public GameProgress Progress { get; set; } = new();
   }
}
