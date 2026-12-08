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
	public class SquadUpgradesUi : SquadUpgradesBaseUi
	{
		[SerializeField] private int _squadId = 1;
		[SerializeField] private TextMeshProUGUI _generalHealthText;
		[SerializeField] private TextMeshProUGUI _generalDamageText;
		[SerializeField] private Sprite _enableUpgradeButtonColor;
		[SerializeField] private Sprite _disableUpgradeButtonColor;

		[Header("Health")] [SerializeField] private TextMeshProUGUI _healthLevelText;
		[SerializeField] private TextMeshProUGUI _healthValueText;
		[SerializeField] private UIButton _healthUpgradeButton;
		[SerializeField] private TextMeshProUGUI _healthUpgradeCostText;
		[SerializeField] private Image _healthUpgradeButtonBack;
		[SerializeField] private Slider _healthSlider;

		[Header("Damage")] [SerializeField] private TextMeshProUGUI _damageLevelText;
		[SerializeField] private TextMeshProUGUI _damageValueText;
		[SerializeField] private UIButton _damageUpgradeButton;
		[SerializeField] private TextMeshProUGUI _damageUpgradeCostText;
		[SerializeField] private Image _damageUpgradeButtonBack;
		[SerializeField] private Slider _damageSlider;

		[Header("Crowd")] [SerializeField] private TextMeshProUGUI _crowdLevelText;
		[SerializeField] private TextMeshProUGUI _crowdValueText;
		[SerializeField] private UIButton _crowdUpgradeButton;
		[SerializeField] private TextMeshProUGUI _crowdUpgradeCostText;
		[SerializeField] private Image _crowdUpgradeButtonBack;
		[SerializeField] private Slider _crowdSlider;

		[Header("Armor")] [SerializeField] private TextMeshProUGUI _armorLevelText;
		[SerializeField] private TextMeshProUGUI _armorValueText;
		[SerializeField] private UIButton _armorUpgradeButton;
		[SerializeField] private TextMeshProUGUI _armorUpgradeCostText;
		[SerializeField] private Image _armorUpgradeButtonBack;
		[SerializeField] private Slider _armorSlider;

		public override int SquadId => _squadId;

		public override void UpdateInfo()
		{
			UpdateHealthInfo();
			UpdateDamageInfo();
			UpdateCrowdInfo();
			UpdateArmorInfo();
		}

		private void UpdateArmorInfo()
		{
			var armorLevel = PlayerData.Instance.GetSquadLevels(_squadId).ArmorLevel;
			_armorLevelText.text = $"{armorLevel}";
			var levelInfo = BalanceManager.Instance.WarriorArmorUpgradeInfos
				.FirstOrDefault(w => w.Level == armorLevel);
			var multiplier = levelInfo?.ArmorMultiplier ?? 1;
			var nextCost = levelInfo?.NextCost ?? 0;
			_armorValueText.text = $"生命 x{multiplier:0.0}";
			var costText = nextCost == 0 ? "满级" : $"<sprite name=\"RI_Coin\">{nextCost}";
			_armorUpgradeCostText.text = $"{costText}";
			var maxLevel = BalanceManager.Instance.WarriorArmorUpgradeInfos.Max(l => l.Level);
			_armorSlider.value = Mathf.Clamp01((armorLevel - 1) / (float)(maxLevel - 1));

			var hasEnoughMoney = nextCost > 0 && PlayerData.Instance.Money >= nextCost;
			if (hasEnoughMoney)
			{
				_armorUpgradeButton.EnableButton();
				_armorUpgradeButtonBack.sprite = _enableUpgradeButtonColor;
			}
			else
			{
				_armorUpgradeButton.DisableButton();
				_armorUpgradeButtonBack.sprite = _disableUpgradeButtonColor;
			}
		}
		private void UpdateCrowdInfo()
		{
			var crowdLevel = PlayerData.Instance.GetSquadLevels(_squadId).CrowdLevel;
			_crowdLevelText.text = $"{crowdLevel}";
			var levelInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos
				.FirstOrDefault(w => w.Level == crowdLevel);
			var multiplier = levelInfo?.CrowdMultiplier ?? 1;
			var nextCost = levelInfo?.NextCost ?? 0;
			_crowdValueText.text = $"攻击 x{multiplier:0.0}";
			var costText = nextCost == 0 ? "满级" : $"<sprite name=\"RI_Coin\">{nextCost}";
			_crowdUpgradeCostText.text = $"{costText}";
			var maxLevel = BalanceManager.Instance.WarriorCrowdUpgradeInfos.Max(l => l.Level);
			_crowdSlider.value = Mathf.Clamp01((crowdLevel - 1) / (float)(maxLevel - 1));

			var hasEnoughMoney = nextCost > 0 && PlayerData.Instance.Money >= nextCost;
			if (hasEnoughMoney)
			{
				_crowdUpgradeButton.EnableButton();
				_crowdUpgradeButtonBack.sprite = _enableUpgradeButtonColor;
			}
			else
			{
				_crowdUpgradeButton.DisableButton();
				_crowdUpgradeButtonBack.sprite = _disableUpgradeButtonColor;
			}
		}

		private void UpdateHealthInfo()
		{
			var healthLevel = PlayerData.Instance.GetSquadLevels(_squadId).HealthLevel;
			_healthLevelText.text = $"{healthLevel}";
			var levelInfo = BalanceManager.Instance.WarriorMightInfos.FirstOrDefault(w => w.Level == healthLevel);
			var healthValue = levelInfo?.Might ?? 100;
			var nextCost = levelInfo?.NextCost ?? 0;
			_healthValueText.text = $"{healthValue}";
			_generalHealthText.text = $"{healthValue}";
			var costText = nextCost == 0 ? "满级" : $"<sprite name=\"RI_Coin\">{nextCost}";
			_healthUpgradeCostText.text = $"{costText}";
			var maxLevel = BalanceManager.Instance.WarriorMightInfos.Max(l => l.Level);
			_healthSlider.value = Mathf.Clamp01((healthLevel - 1) / (float)(maxLevel - 1));

			var hasEnoughMoney = nextCost > 0 && PlayerData.Instance.Money >= nextCost;
			if (hasEnoughMoney)
			{
				_healthUpgradeButton.EnableButton();
				_healthUpgradeButtonBack.sprite = _enableUpgradeButtonColor;
			}
			else
			{
				_healthUpgradeButton.DisableButton();
				_healthUpgradeButtonBack.sprite = _disableUpgradeButtonColor;
			}
		}

		private void UpdateDamageInfo()
		{
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			_damageLevelText.text = $"{levels.DamageLevel}";
			var levelInfo =
				BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault(w => w.Level == levels.DamageLevel);
			var damageValue = levelInfo?.Damage ?? 100;
			var nextCost = levelInfo?.NextCost ?? 0;
			var crowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos
				.FirstOrDefault(w => w.Level == levels.CrowdLevel);
			var multiplier = crowdInfo.CrowdMultiplier;
			_damageValueText.text = $"{damageValue}";
			_generalDamageText.text = $"{Mathf.RoundToInt(damageValue * multiplier)}";
			var costText = nextCost == 0 ? "满级" : $"<sprite name=\"RI_Coin\">{nextCost}";
			_damageUpgradeCostText.text = $"{costText}";
			var maxLevel = BalanceManager.Instance.WarriorDamageInfos.Max(l => l.Level);
			_damageSlider.value = Mathf.Clamp01((levels.DamageLevel - 1) / (float)(maxLevel - 1));

			var hasEnoughMoney = nextCost > 0 && PlayerData.Instance.Money >= nextCost;
			if (hasEnoughMoney)
			{
				_damageUpgradeButton.EnableButton();
				_damageUpgradeButtonBack.sprite = _enableUpgradeButtonColor;
			}
			else
			{
				_damageUpgradeButton.DisableButton();
				_damageUpgradeButtonBack.sprite = _disableUpgradeButtonColor;
			}
		}

		public void UpgradeHealth()
		{
			var healthLevel = PlayerData.Instance.GetSquadLevels(_squadId).HealthLevel;
			var levelInfo = BalanceManager.Instance.WarriorMightInfos.FirstOrDefault(w => w.Level == healthLevel);
			var nextCost = levelInfo?.NextCost ?? 0;

			if (PlayerData.Instance.Money < nextCost)
				return;

			PlayerData.Instance.AddMoney(-nextCost);
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			levels.HealthLevel++;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);

			GameplayManager.Instance.AddPlayerExperience(levelInfo.Exp);
		}

		public void UpgradeDamage()
		{
			var damageLevel = PlayerData.Instance.GetSquadLevels(_squadId).DamageLevel;
			var levelInfo = BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault(w => w.Level == damageLevel);
			var nextCost = levelInfo?.NextCost ?? 0;

			if (PlayerData.Instance.Money < nextCost)
				return;

			PlayerData.Instance.AddMoney(-nextCost);
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			levels.DamageLevel++;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);

			GameplayManager.Instance.AddPlayerExperience(levelInfo.Exp);
		}

		public void UpgradeCrowd()
		{
			var crowdLevel = PlayerData.Instance.GetSquadLevels(_squadId).CrowdLevel;
			var levelInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos
				.FirstOrDefault(w => w.Level == crowdLevel);
			var nextCost = levelInfo?.NextCost ?? 0;

			if (PlayerData.Instance.Money < nextCost)
				return;

			PlayerData.Instance.AddMoney(-nextCost);
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			levels.CrowdLevel++;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);

			GameplayManager.Instance.AddPlayerExperience(levelInfo.Exp);
		}
		
		public void UpgradeArmor()
		{
			var armorLevel = PlayerData.Instance.GetSquadLevels(_squadId).ArmorLevel;
			var levelInfo = BalanceManager.Instance.WarriorArmorUpgradeInfos
				.FirstOrDefault(w => w.Level == armorLevel);
			var nextCost = levelInfo?.NextCost ?? 0;

			if (PlayerData.Instance.Money < nextCost)
				return;

			PlayerData.Instance.AddMoney(-nextCost);
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			levels.ArmorLevel++;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerUnitsUpgrade);
			EventHandler.ExecuteEvent(InGameEvents.OnUnitSkinChange);

			GameplayManager.Instance.AddPlayerExperience(levelInfo.Exp);
		}
	}
}