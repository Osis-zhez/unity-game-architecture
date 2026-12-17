using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

public sealed class MiniInstantiator : IInstantiator
{
   private readonly Dictionary<Type, object> _services = new();

   public void Register<TContract>(object instance) => _services[typeof(TContract)] = instance;

   public T Resolve<T>() => (T)_services[typeof(T)];

   public T Instantiate<T>() => (T)Instantiate(typeof(T));

   public object Instantiate(Type type)
   {
      if (type == typeof(IInstantiator))
         return this;

      var ctor = type.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
      var args = ctor.GetParameters().Select(p => p.ParameterType == typeof(IInstantiator) ? this : _services[p.ParameterType]).ToArray();
      return ctor.Invoke(args);
   }

   private static Exception No() => new NotSupportedException("smoke instantiator");

   public T Instantiate<T>(IEnumerable<object> extraArgs) => throw No();
   public object Instantiate(Type concreteType, IEnumerable<object> extraArgs) => throw No();
   public TContract InstantiateComponent<TContract>(GameObject gameObject) where TContract : Component => throw No();
   public TContract InstantiateComponent<TContract>(GameObject gameObject, IEnumerable<object> extraArgs) where TContract : Component => throw No();
   public Component InstantiateComponent(Type componentType, GameObject gameObject) => throw No();
   public Component InstantiateComponent(Type componentType, GameObject gameObject, IEnumerable<object> extraArgs) => throw No();
   public T InstantiateComponentOnNewGameObject<T>() where T : Component => throw No();
   public T InstantiateComponentOnNewGameObject<T>(string gameObjectName) where T : Component => throw No();
   public T InstantiateComponentOnNewGameObject<T>(IEnumerable<object> extraArgs) where T : Component => throw No();
   public T InstantiateComponentOnNewGameObject<T>(string gameObjectName, IEnumerable<object> extraArgs) where T : Component => throw No();
   public GameObject InstantiatePrefab(Object prefab) => throw No();
   public GameObject InstantiatePrefab(Object prefab, Transform parentTransform) => throw No();
   public GameObject InstantiatePrefab(Object prefab, Vector3 position, Quaternion rotation, Transform parentTransform) => throw No();
   public GameObject InstantiatePrefabResource(string resourcePath) => throw No();
   public GameObject InstantiatePrefabResource(string resourcePath, Transform parentTransform) => throw No();
   public GameObject InstantiatePrefabResource(string resourcePath, Vector3 position, Quaternion rotation, Transform parentTransform) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab, IEnumerable<object> extraArgs) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab, Transform parentTransform) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab, Vector3 position, Quaternion rotation, Transform parentTransform) => throw No();
   public T InstantiatePrefabForComponent<T>(Object prefab, Vector3 position, Quaternion rotation, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public object InstantiatePrefabForComponent(Type concreteType, Object prefab, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath, IEnumerable<object> extraArgs) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Vector3 position, Quaternion rotation, Transform parentTransform) => throw No();
   public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Vector3 position, Quaternion rotation, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public object InstantiatePrefabResourceForComponent(Type concreteType, string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs) => throw No();
   public T InstantiateScriptableObjectResource<T>(string resourcePath) where T : ScriptableObject => throw No();
   public T InstantiateScriptableObjectResource<T>(string resourcePath, IEnumerable<object> extraArgs) where T : ScriptableObject => throw No();
   public object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath) => throw No();
   public object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath, IEnumerable<object> extraArgs) => throw No();
   public GameObject CreateEmptyGameObject(string name) => throw No();
}
