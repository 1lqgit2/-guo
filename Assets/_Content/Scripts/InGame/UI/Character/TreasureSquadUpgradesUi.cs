using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Doozy.Engine.UI;
using Opsive.Shared.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Character
{
	public class TreasureSquadUpgradesUi : SquadUpgradesBaseUi
	{
		[SerializeField] private TextMeshProUGUI _generalCapacity;
		[SerializeField] private Sprite _enableUpgradeButtonColor;
		[SerializeField] private Sprite _disableUpgradeButtonColor;

		[Header("Capacity")] [SerializeField] private TextMeshProUGUI _treasuresLevelText;
		[SerializeField] private TextMeshProUGUI _treasuresValueText;
		[SerializeField] private UIButton _treasuresUpgradeButton;
		[SerializeField] private TextMeshProUGUI _treasuresUpgradeCostText;
		[SerializeField] private Image _treasuresUpgradeButtonBack;
		[SerializeField] private Slider _treasuresSlider;

		public override int SquadId => 4;

		public override void UpdateInfo()
		{
			UpdateCapacityInfo();
		}

		private void UpdateCapacityInfo()
		{
			var capacityLevel = PlayerData.Instance.TreasureCapacityLevel;
			_treasuresLevelText.text = $"{capacityLevel}";
			var levelInfo = BalanceManager.Instance.TreasureCapacityInfos
				.FirstOrDefault(w => w.Level == capacityLevel);
			var capacity = levelInfo.Capacity;
			var nextCost = levelInfo?.NextCost ?? 0;
			_generalCapacity.text = $"{capacity}";
			_treasuresValueText.text = $"{capacity}";
			var costText = nextCost == 0 ? "满级" : $"<sprite name=\"RI_Coin\">{nextCost}";
			_treasuresUpgradeCostText.text = $"{costText}";
			var maxLevel = BalanceManager.Instance.TreasureCapacityInfos.Max(l => l.Level);
			_treasuresSlider.value = Mathf.Clamp01((capacityLevel - 1) / (float)(maxLevel - 1));

			var hasEnoughMoney = nextCost > 0 && PlayerData.Instance.Money >= nextCost;
			if (hasEnoughMoney)
			{
				_treasuresUpgradeButton.EnableButton();
				_treasuresUpgradeButtonBack.sprite = _enableUpgradeButtonColor;
			}
			else
			{
				_treasuresUpgradeButton.DisableButton();
				_treasuresUpgradeButtonBack.sprite = _disableUpgradeButtonColor;
			}
		}

		public void UpgradeTreasures()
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
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);
			EventHandler.ExecuteEvent(InGameEvents.MaxChestsUpdated);

			GameplayManager.Instance.AddPlayerExperience(levelInfo.Exp);
		}
	}
}