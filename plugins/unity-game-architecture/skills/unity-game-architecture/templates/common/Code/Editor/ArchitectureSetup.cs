using System.Collections.Generic;
using __ROOT__.App;
using __ROOT__.Core;
using __ROOT__.Data;
using __ROOT__.Domains.Wallet;
using __ROOT__.Modes.Game;
using __ROOT__.Modes.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Zenject;

namespace __ROOT__.Editor
{
   public static class ArchitectureSetup
   {
      private const string ResourcesFolder = "Assets/Resources";
      private const string ScenesFolder = "Assets/Scenes";
      private const string ProjectContextPath = ResourcesFolder + "/ProjectContext.prefab";
      private const string GameConfigPath = ResourcesFolder + "/" + GameConfig.ResourcePath + ".asset";

      [MenuItem("__ROOT__/Setup/Create Scenes and Project Context", false, 0)]
      public static void Run()
      {
         if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

         EnsureFolder(ResourcesFolder);
         EnsureFolder(ScenesFolder);

         CreateProjectContext();
         CreateGameConfig();

         var scenes = new List<EditorBuildSettingsScene>
         {
            CreateScene(SceneName.Boot),
            CreateScene(SceneName.Menu, typeof(MenuView)),
            CreateScene(SceneName.Game, typeof(WalletView), typeof(GameHudView)),
         };
         EditorBuildSettings.scenes = scenes.ToArray();

         AssetDatabase.SaveAssets();
         EditorSceneManager.OpenScene(ScenePath(SceneName.Boot));
         Debug.Log("[Setup] Done: ProjectContext, GameConfig, scenes Boot/Menu/Game in Build Settings. Press Play in Boot.");
      }

      private static void CreateProjectContext()
      {
         if (AssetDatabase.LoadAssetAtPath<GameObject>(ProjectContextPath) != null)
         {
            Debug.Log($"[Setup] {ProjectContextPath} exists, skipped.");
            return;
         }

         var go = new GameObject("ProjectContext");
         var context = go.AddComponent<ProjectContext>();
         var installer = go.AddComponent<BootstrapInstaller>();
         context.Installers = new MonoInstaller[] { installer };
         PrefabUtility.SaveAsPrefabAsset(go, ProjectContextPath);
         Object.DestroyImmediate(go);
      }

      private static void CreateGameConfig()
      {
         if (AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath) != null)
            return;

         AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameConfig>(), GameConfigPath);
      }

      private static EditorBuildSettingsScene CreateScene(string name, params System.Type[] views)
      {
         string path = ScenePath(name);
         if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
         {
            Debug.Log($"[Setup] {path} exists, skipped.");
            return new EditorBuildSettingsScene(path, true);
         }

         var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

         var cameraGo = new GameObject("Main Camera");
         cameraGo.tag = "MainCamera";
         var camera = cameraGo.AddComponent<Camera>();
         camera.clearFlags = CameraClearFlags.SolidColor;
         camera.backgroundColor = new Color(0.08f, 0.09f, 0.11f);

         new GameObject("SceneContext").AddComponent<SceneContext>();

         foreach (System.Type view in views)
            new GameObject(view.Name).AddComponent(view);

         EditorSceneManager.SaveScene(scene, path);
         return new EditorBuildSettingsScene(path, true);
      }

      private static string ScenePath(string name) => $"{ScenesFolder}/{name}.unity";

      private static void EnsureFolder(string path)
      {
         if (AssetDatabase.IsValidFolder(path))
            return;

         int slash = path.LastIndexOf('/');
         AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
      }
   }
}
