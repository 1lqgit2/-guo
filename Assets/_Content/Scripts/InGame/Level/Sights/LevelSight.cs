using System;
using System.Collections.Generic;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Level
{
	public class LevelSight: LevelPointOfInterest
	{
		[Serializable]
		public class SightOptionDescription
		{
			public string Description;
			public string ResultDescription;
			public Sprite Icon;
			public Sprite ButtonBackgroundSprite;
			public TMP_SpriteAsset ResultDescriptionSpriteAsset;
		}
		[SerializeField] private string _sightId;
		[SerializeField] private string _description;
		[SerializeField] private List<SightOptionDescription> _options;
		
		[SerializeField] private List<GameObject> _beforeVisit;
		[SerializeField] private List<GameObject> _afterVisit;
		[SerializeField] private MMF_Player _onVisitFeedback;

		public List<SightOptionDescription> Options => _options;
		public string SightId => _sightId;
		public string Description => _description;

		protected virtual void Awake()
		{
			_onVisitFeedback?.Initialization(gameObject);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			EventHandler.RegisterEvent<string, int>(InGameEvents.LevelSightVisited, OnLevelSightVisited);
			UpdateSight();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			EventHandler.UnregisterEvent<string, int>(InGameEvents.LevelSightVisited, OnLevelSightVisited);
		}


		protected override void TriggerEntered(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			if (!Unlocked())
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(string.Format(UIManager.Instance.NeedPlayersLevelMessage, _playerLevelToUnlock));
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}

			if (IsVisited())
				return;
			
			var view = UIManager.Instance.GetView<LevelSightUi>();
			view.SetSight(this);
			view.ShowView();
			UIManager.Instance.HideView<TasksUi>();
			CameraManager.Instance.SetInteractionCamera();
		}

		protected override void TriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			if (!IsVisited())
			{
				UIManager.Instance.HideView<LevelSightUi>();
			}

			UIManager.Instance.ShowView<TasksUi>();
			CameraManager.Instance.SetMovementCamera();
		}

		private bool IsVisited()
		{
			var sightInfo = PlayerData.Instance.GetSightInfo(GameplayManager.Instance.CountryId, _sightId);
			return sightInfo.Visited;
		}

		private bool Unlocked()
		{
			var currentLevel = GameplayManager.Instance.GetCurrentPlayersLevel();
			return _playerLevelToUnlock <= currentLevel;
		}

		protected virtual void OnLevelSightVisited(string sightId, int optionId)
		{
			UpdateSight();
			_onVisitFeedback?.PlayFeedbacks();
		}
		
		private void UpdateSight(bool force = false)
		{
			if (IsVisited())
			{
				_beforeVisit.ForEach(o => o.SetActive(false));
				_afterVisit.ForEach(o => o.SetActive(true));
			}
			else
			{
				_beforeVisit.ForEach(o => o.SetActive(true));
				_afterVisit.ForEach(o => o.SetActive(false));
			}
		}
	}
}