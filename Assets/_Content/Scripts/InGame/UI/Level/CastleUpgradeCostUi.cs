using System;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using TMPro;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Level
{
	public class CastleUpgradeCostUi : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _castleUpgradeCostText;
		private void Awake()
		{
			UpdateInfo();
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
			UpdateInfo();
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
		}

		private void OnCastleUpgrade()
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var castleLevel = PlayerData.Instance.GetCastleLevel(GameplayManager.Instance.CountryId);
			var balance = BalanceManager.Instance.CastleLevelInfos.FirstOrDefault(cl => cl.CastleLevel == castleLevel);
			var cost = balance.Cost;
			_castleUpgradeCostText.text = $"{cost} <sprite name=\"Icon_Chest\">";
		}
	}
}