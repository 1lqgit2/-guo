using System.Linq;
using _Content.Data;
using _Content.InGame.Character;
using _Content.InGame.Managers;
using Common.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Level
{
	public class CastleUpgradeUi : UIViewWrapper
	{
		[SerializeField] private UIButton _button;
		[SerializeField] private TextMeshProUGUI _cost;
		[SerializeField] private Image _buttonBackground;
		[SerializeField] private Sprite _enableBackground;
		[SerializeField] private Sprite _disableBackground;

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var countryId = GameplayManager.Instance.CountryId;
			var castleLevel = PlayerData.Instance.GetCastleLevel(countryId);
			var info = BalanceManager.Instance.CastleLevelInfos
				.FirstOrDefault(l => l.CountryLevel == countryId && l.CastleLevel == castleLevel);
			if (info == null)
			{
				HideView();
				return;
			}

			_cost.text = info.Cost.ToString();
			var hasEnoughMoney = PlayerData.Instance.TreasuresCount >= info.Cost;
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

		public void UpgradeCastle()
		{
			var countryId = GameplayManager.Instance.CountryId;
			var castleLevel = PlayerData.Instance.GetCastleLevel(countryId);
			var info = BalanceManager.Instance.CastleLevelInfos
				.FirstOrDefault(l => l.CountryLevel == countryId && l.CastleLevel == castleLevel);
			if (info == null || info.Cost == 0)
			{
				HideView();
				return;
			}
			
			var hasEnoughMoney = PlayerData.Instance.TreasuresCount >= info.Cost;
			if (!hasEnoughMoney)
				return;

			var characterInventory = FindObjectOfType<CharacterInventory>();
			if (characterInventory == null)
				return;
			characterInventory.AddChests(-info.Cost);

			PlayerData.Instance.UpgradeCastleLevel(GameplayManager.Instance.CountryId);
			HideView();
			UIManager.Instance.ShowViewIfHidden<TasksUi>();
		}
	}
}