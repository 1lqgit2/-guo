using System.Collections.Generic;
using _Content.Data;
using _Content.InGame.Appmetricas;
using _Content.InGame.Events;
using Base;
using DG.Tweening;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.Tutorials
{
	public class TutorialManager: Singleton<TutorialManager>
	{
		[SerializeField] private List<TutorialEvent> _tutorials;
		[SerializeField] private bool _disableTutorial;
		private TutorialEvent _currentTutorialEvent;

		private void Update()
		{
			if (_currentTutorialEvent != null)
			{
				if (!_currentTutorialEvent.Shown && _currentTutorialEvent.CanShow())
				{
					_currentTutorialEvent.Show();
				}
			}
		}

		public void StartTutorial()
		{
			if (_disableTutorial)
				return;
			
			if (!IsTutorialCompleted())
			{
				FixTutorialStage();
				DOVirtual.DelayedCall(0.1f, () => ShowCurrentTutorial());
			}
		}

		public void StopTutorial()
		{
			_currentTutorialEvent = null;
		}
		
		private void FixTutorialStage()
		{
			/*if (PlayerData.Instance.TutorialStage == _tutorialStageWaitFullCicle)
			{
				PlayerData.Instance.TutorialStage = _tutorialStageEnterTrain;
				PlayerData.Instance.Save();
			}*/
		}

		public bool IsTutorialCompleted()
		{
			return PlayerData.Instance.TutorialStage > _tutorials.Count;
		}
		
		private void ShowCurrentTutorial()
		{
			var tutorialStage = PlayerData.Instance.TutorialStage;
			if (tutorialStage > _tutorials.Count || tutorialStage <= 0)
				return;

			var tutorialEvent = GetTutorialEvent(tutorialStage);
			StartTutorialStage(tutorialEvent);
		}
		
		private void StartTutorialStage(TutorialEvent tutorialEvent)
		{
			_currentTutorialEvent = tutorialEvent;
			//_currentTutorialEvent.Show();
		}
		
		public void CompleteTutorialStage()
		{
			_currentTutorialEvent.Hide();
			AppMetricaEvents.SendTutorialStage(PlayerData.Instance.TutorialStage);
			PlayerData.Instance.TutorialStage++;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.TutorialStageCompleted, PlayerData.Instance.TutorialStage);
			_currentTutorialEvent = null;
			if (!IsTutorialCompleted())
			{
				DOVirtual.DelayedCall(1.5f, () => ShowCurrentTutorial());
			}
		}

		private TutorialEvent GetTutorialEvent(int tutorialStage)
		{
			return _tutorials[tutorialStage - 1];
		}

		public int GetMaxStage()
		{
			return _tutorials.Count;
		}

		public void SkipTutorial()
		{
			_currentTutorialEvent?.Hide();
			PlayerData.Instance.TutorialStage = GetMaxStage() + 1;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.TutorialStageCompleted, PlayerData.Instance.TutorialStage);
		}
	}
}