using __ROOT__.Contracts;
using __ROOT__.Data;
using UnityEngine;

namespace __ROOT__.Infrastructure
{
   public sealed class ConfigService : IConfigService
   {
      public GameConfig Game { get; private set; }

      public void Load()
      {
         Game = Resources.Load<GameConfig>(GameConfig.ResourcePath);
         if (Game != null)
            return;

         Debug.LogWarning($"[Configs] Resources/{GameConfig.ResourcePath} not found, using defaults.");
         Game = ScriptableObject.CreateInstance<GameConfig>();
      }
   }
}
