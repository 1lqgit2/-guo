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
	public class BuildUi: UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _captionText;
		[SerializeField] private TextMeshProUGUI _costText;
		[SerializeField] private UIButton _button;
		[SerializeField] private Image _buttonBackground;
		[SerializeField] private Sprite _enableBackground;
		[SerializeField] private Sprite _disableBackground;
		
		private string _currentBuildingId;
		private int _cost;
		private string _buildingCaption;

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			if (_captionText != null)
			{
				_captionText.text = _buildingCaption;
			}
			
			_costText.text = _cost.ToString();
			var hasEnoughMoney = PlayerData.Instance.TreasuresCount >= _cost;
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

		public void Build()
		{
			var hasEnoughMoney = PlayerData.Instance.TreasuresCount >= _cost;
			if (!hasEnoughMoney)
				return;
			
			var characterInventory = FindObjectOfType<CharacterInventory>();
			if (characterInventory == null)
				return;
			characterInventory.AddChests(-_cost);
			
			PlayerData.Instance.BuildEnvironment(GameplayManager.Instance.CountryId, _currentBuildingId);
			HideView();
		}

		public void SetBuildingId(string buildingId, string buildingCaption, int cost)
		{
			_currentBuildingId = buildingId;
			_buildingCaption = buildingCaption;
			_cost = cost;
		}
	}
}