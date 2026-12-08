using System;
using System.Collections;
using UnityEngine.SceneManagement;

namespace _Content.InGame.Core
{
	public class SceneController
	{
		private Scene _lastScene;
		private readonly Scene _neverUnloadScene;

		public SceneController(Scene neverUnloadScene)
		{
			_neverUnloadScene = neverUnloadScene;
			_lastScene = _neverUnloadScene;
		}

		/// <summary>
		/// Loads a scene at the given path and unload others
		/// </summary>
		/// <param name="scene">scene path</param>
		/// <exception cref="ArgumentException">scene path is invalid</exception>
		public IEnumerator LoadScene(string scene)
		{
			if (string.IsNullOrEmpty(scene))
				throw new ArgumentException($"{nameof(scene)} is invalid!");

			//yield return UnloadLastScene();

			yield return LoadSceneAdditive(scene);
		}

		private IEnumerator UnloadScene(Scene scene)
		{
			if (!_lastScene.IsValid())
				yield break;

			var asyncUnload = SceneManager.UnloadSceneAsync(scene);
			while (!asyncUnload.isDone)
			{
				yield return null;
			}
		}

		private IEnumerator LoadSceneAdditive(string scenePath)
		{
			var asyncLoad = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Additive);

			while (!asyncLoad.isDone)
			{
				yield return null;
			}

			_lastScene = SceneManager.GetSceneByPath(scenePath);
			//SceneManager.SetActiveScene(_lastScene);
		}

		private void LoadNewSceneAdditive(string sceneName)
		{
			var scene = SceneManager.CreateScene(sceneName);
			SceneManager.SetActiveScene(scene);
			_lastScene = scene;
		}

		/// <summary>
		/// Unloads last loaded scene
		/// </summary>
		public IEnumerator UnloadLastScene()
		{
			if (_lastScene != _neverUnloadScene)
				yield return UnloadScene(_lastScene);
		}
	}
}