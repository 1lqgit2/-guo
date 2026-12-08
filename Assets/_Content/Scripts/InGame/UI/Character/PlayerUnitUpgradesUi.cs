using System;
using System.Collections.Generic;
using _Content.Data;
using _Content.InGame.Character;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common.UI;
using DG.Tweening;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Character
{
	public class PlayerUnitUpgradesUi : UIViewWrapper
	{
		[Serializable]
		private class SquadsUiInfo
		{
			public int _squadUi;
		}

		[Header("Players Level")] [SerializeField]
		private TextMeshProUGUI _playerLevelText;

		[SerializeField] private Slider _playerLevelSlider;
		[SerializeField] private TextMeshProUGUI _playerExpText;
		[SerializeField] private MMF_Player _onLevelUpdated;

		[SerializeField] private List<SquadUpgradesBaseUi> _squadsInfos;

		private int _currentSquadIndex = 0;

		protected override void OnAwake()
		{
			base.OnAwake();
			_onLevelUpdated?.Initialization();
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUpgrade);
			EventHandler.RegisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
			EventHandler.RegisterEvent(InGameEvents.PlayerExperienceChanged, OnPlayerExpChanged);
			EventHandler.RegisterEvent(InGameEvents.PlayerLevelChanged, OnPlayerLevelChanged);
		}


		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUpgrade);
			EventHandler.UnregisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
			EventHandler.UnregisterEvent(InGameEvents.PlayerExperienceChanged, OnPlayerExpChanged);
			EventHandler.UnregisterEvent(InGameEvents.PlayerLevelChanged, OnPlayerLevelChanged);
		}

		private void OnPlayerExpChanged()
		{
			UpdateInfo();
		}

		private void OnPlayerLevelChanged()
		{
			UpdateInfo();
			_onLevelUpdated?.PlayFeedbacks();
		}

		private void OnMoneyUpdated(int count)
		{
			UpdateInfo();
		}

		private void OnUpgrade()
		{
			UpdateInfo();
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			SquadsShowcase.Instance.EnableCamera();
			UpdateInfo(true);
			for (int i = 0; i < _squadsInfos.Count; i++)
			{
				if (i == _currentSquadIndex)
				{
					SquadsShowcase.Instance.ShowSquad(_squadsInfos[i].SquadId);
					_squadsInfos[i].Show();
				}
				else
				{
					_squadsInfos[i].Hide();
				}
			}
		}

		public override void HideView(bool force = false)
		{
			base.HideView(force);
			SquadsShowcase.Instance.DisableCamera();
		}

		private void UpdateInfo(bool force = false)
		{
			if (!_shown)
				return;

			UpdateGeneralInfo(force);
			_squadsInfos.ForEach(i => i.UpdateInfo());
		}

		private void UpdateGeneralInfo(bool force = false)
		{
			_playerLevelText.text = $"{PlayerData.Instance.PlayersLevel}";
			var levelInfo = BalanceManager.Instance.GetPlayersLevelInfo(PlayerData.Instance.PlayersLevel);
			var currentExp = PlayerData.Instance.PlayerExperience;
			var maxExp = levelInfo.ExpToEarnNextLevel;

			_playerExpText.text = $"{currentExp}/{maxExp}";
			var value =
				Mathf.Clamp01(currentExp / (float)maxExp);
			_playerLevelSlider.DOKill();

			if (force)
			{
				_playerLevelSlider.value = value;
			}
			else
			{
				if (_playerLevelSlider.value > value)
				{
					_playerLevelSlider.DOValue(1f, 0.3f)
						.OnComplete(() =>
						{
							_playerLevelSlider.value = 0f;
							_playerLevelSlider.DOValue(value, 0.4f);
						});
				}
				else
				{
					_playerLevelSlider.DOValue(value, .7f);
				}
			}
		}

		public override void OnBackButton()
		{
			base.OnBackButton();
			CloseUpgrades();
		}

		public void CloseUpgrades()
		{
			UIManager.Instance.HideView<PlayerUnitUpgradesUi>();
			UIManager.Instance.ShowViewIfHidden<TasksUi>();
		}

		public void NextSquad()
		{
			var currentSquad = _squadsInfos[_currentSquadIndex];
			currentSquad.Hide();
			_currentSquadIndex++;
			if (_currentSquadIndex > _squadsInfos.Count - 1)
				_currentSquadIndex = 0;
			currentSquad = _squadsInfos[_currentSquadIndex];
			currentSquad.Show();

			SquadsShowcase.Instance.ShowSquad(currentSquad.SquadId);
		}

		public void PrevSquad()
		{
			var currentSquad = _squadsInfos[_currentSquadIndex];
			currentSquad.Hide();
			_currentSquadIndex--;
			if (_currentSquadIndex < 0)
				_currentSquadIndex = _squadsInfos.Count - 1;
			currentSquad = _squadsInfos[_currentSquadIndex];
			currentSquad.Show();

			SquadsShowcase.Instance.ShowSquad(currentSquad.SquadId);
		}
	}
}