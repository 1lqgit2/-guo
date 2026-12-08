using System;
using System.Linq;
using _Content.Data;
using _Content.InGame.Appmetricas;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using Doozy.Engine.UI;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Level
{
	public class ServantsUpgradeUi : UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _description;
		[SerializeField] private string _descriptionPattern;
		[SerializeField] private TextMeshProUGUI _cost;
		[SerializeField] private UIButton _button;
		[SerializeField] private Image _buttonBackground;
		[SerializeField] private Sprite _enableBackground;
		[SerializeField] private Sprite _disableBackground;
		[SerializeField] private MMF_Player _onUpgradeServantsFeedback;

		protected override void OnAwake()
		{
			base.OnAwake();
			_onUpgradeServantsFeedback?.Initialization(gameObject);
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUpgrade);
			EventHandler.RegisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUpgrade);
			EventHandler.UnregisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			UpdateInfo();
		}

		private void OnUpgrade()
		{
			UpdateInfo();
		}

		private void OnMoneyUpdated(int count)
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var currentLevel = PlayerData.Instance.TreasureCapacityLevel;
			var nextLevel = PlayerData.Instance.TreasureCapacityLevel + 1;
			var currentLevelUnitsInfo = BalanceManager.Instance
				.TreasureCapacityInfos
				.FirstOrDefault(ci => ci.Level == currentLevel);
			var nextLevelUnitsInfo = BalanceManager.Instance
				.TreasureCapacityInfos
				.FirstOrDefault(ci => ci.Level == nextLevel);

			bool maxLevel = nextLevelUnitsInfo == null;
			if (maxLevel)
			{
				_description.text = string.Format(_descriptionPattern, currentLevelUnitsInfo.Capacity);
				_button.gameObject.SetActive(false);
			}
			else
			{
				_description.text = string.Format(_descriptionPattern, nextLevelUnitsInfo.Capacity);
				var cost = currentLevelUnitsInfo.NextCost;
				_cost.text = $"<sprite name=\"RI_Coin\">{cost}";
				var hasEnoughMoney = PlayerData.Instance.Money >= cost;
				if (hasEnoughMoney)
				{
					_button.EnableButton();
					_buttonBackground.sprite = _enableBackground;
				}
				else
				{
					_button.DisableButton();
					_buttonBackground.sprite = _disableBackground;
				}
			}
		}

		public void UpgradeServants()
		{
			var capacityLevel = PlayerData.Instance.TreasureCapacityLevel;
			var levelInfo = BalanceManager.Instance.TreasureCapacityInfos
				.FirstOrDefault(w => w.Level == capacityLevel);
			var nextCost = levelInfo?.NextCost ?? 0;

			if (PlayerData.Instance.Money < nextCost)
				return;

			PlayerData.Instance.AddMoney(-nextCost);
			PlayerData.Instance.TreasureCapacityLevel++;
			PlayerData.Instance.Save();
			AppMetricaEvents.ServantsLevelUp(PlayerData.Instance.TreasureCapacityLevel);
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);
			EventHandler.ExecuteEvent(InGameEvents.MaxChestsUpdated);
			_onUpgradeServantsFeedback?.PlayFeedbacks();
		}
	}
}