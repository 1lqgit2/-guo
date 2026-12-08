using System.Collections;
using System.Collections.Generic;
using _Content.InGame.Core;
using _Content.InGame.UI.Misc;
using Base;
using MoreMountains.Feedbacks;
using Pathfinding;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Content.InGame.Managers
{
	public class GameManager : Singleton<GameManager>
	{
		[SerializeField] private List<SceneRef> _scenes;
		[SerializeField] private MMF_Player _musicFeedback;
		[SerializeField] private AudioSource _musicAudioSource;
		private SceneController _sceneController;
		private StateMachine _gameStateMachine;
		private State _splashScreenState;
		private bool _initialized;

		public void Initialize()
		{
			_sceneController = new SceneController(SceneManager.GetActiveScene());
			AstarPath.active.logPathResults = PathLog.OnlyErrors;
			AstarPath.active.Scan();
			_musicFeedback?.Initialization(gameObject);
			_initialized = true;
			LoadLevel();
			//_musicFeedback?.PlayFeedbacks();
		}

		private IEnumerator PlayMusic()
		{
			yield return new WaitForSeconds(0.3f);
			PlayBackgroundMusic();
		}

		private void LoadLevel()
		{
			StartCoroutine(LoadLevelAsync());
		}

		private IEnumerator LoadLevelAsync()
		{
			UIManager.Instance.ShowView<LoadingUi>(true);
			yield return _sceneController.UnloadLastScene();
			yield return _sceneController.LoadScene(_scenes[0].ScenePath);
			GameplayManager.Instance.InitializeLevel();
			StartCoroutine(PlayMusic());
			UIManager.Instance.HideView<LoadingUi>();
		}

		public void PlayBackgroundMusic()
		{
			if (!_initialized)
				return;
			if (_musicFeedback == null)
				return;
			
			if (!_musicFeedback.IsPlaying || !_musicAudioSource.isPlaying)
			{
				_musicFeedback.StopFeedbacks();
				_musicAudioSource.Stop();
				_musicFeedback.PlayFeedbacks();
			}
		}
	}
}