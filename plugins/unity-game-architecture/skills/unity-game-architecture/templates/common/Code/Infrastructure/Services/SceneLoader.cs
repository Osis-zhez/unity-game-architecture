using __ROOT__.Contracts;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace __ROOT__.Infrastructure
{
   public sealed class SceneLoader : ISceneLoader
   {
      public async UniTask LoadAsync(string sceneName)
      {
         await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single).ToUniTask();
      }
   }
}
