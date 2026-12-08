using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using Doozy.Engine.UI;
using MoreMountains.Feedbacks;
using Opsive.Shared.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Level
{
	public class MarketUi : UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _conversionMoneyCount;
		[SerializeField] private TextMeshProUGUI _treasuresCount;
		[SerializeField] private UIButton _convertButton;
		[SerializeField] private Image _buttonBackground;
		[SerializeField] private Sprite _enableColor;
		[SerializeField] private Sprite _disableColor;
		[SerializeField] private MMF_Player _onCoinsSellFeedback;
		[SerializeField] private CanvasGroup _convertButtonCanvasGroup;

		protected override void OnAwake()
		{
			base.OnAwake();
			_onCoinsSellFeedback?.Initialization(gameObject);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_convertButtonCanvasGroup.alpha = 1f;
			_convertButton.EnableButton();
			UpdateInfo();
			UpdateButtons();
		}

		private void UpdateButtons()
		{
			if (PlayerData.Instance.TreasuresCount <= 0)
			{
				_convertButton.DisableButton();
				_buttonBackground.sprite = _disableColor;
			}
			else
			{
				_convertButton.EnableButton();
				_buttonBackground.sprite = _enableColor;
			}
		}

		private void UpdateInfo()
		{
			var treasuresCount = PlayerData.Instance.TreasuresCount;
			_treasuresCount.text = $"x{treasuresCount}";
			var money = GameplayManager.Instance.ConvertTreasureToMoney(PlayerData.Instance.TreasuresCount);
			_conversionMoneyCount.text = $"+{money}";
		}

		public void OnSell()
		{
			var treasuresCount = PlayerData.Instance.TreasuresCount;
			var money = GameplayManager.Instance.ConvertTreasureToMoney(treasuresCount);
			PlayerData.Instance.AddMoney(money);
			PlayerData.Instance.AddChests(-treasuresCount);
			EventHandler.ExecuteEvent(InGameEvents.TreasuresWasSold, treasuresCount);
			_onCoinsSellFeedback?.PlayFeedbacks();
			_convertButtonCanvasGroup.DOFade(0f, 0.5f);
			_convertButton.DisableButton();
			DOVirtual.DelayedCall(2f, () =>
			{
				_convertButton.DisableButton();
				UIManager.Instance.HideView<MarketUi>();
				UIManager.Instance.ShowViewIfHidden<TasksUi>();
				GameplayManager.Instance.EnablePlayerInput();
			});
		}

		public override void OnBackButton()
		{
			base.OnBackButton();
			OnCloseButton();
		}

		public void OnCloseButton()
		{
			UIManager.Instance.HideView<MarketUi>();
			GameplayManager.Instance.EnablePlayerInput();
		}
	}
}