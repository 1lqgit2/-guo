using _Content.Data;
using _Content.InGame.Events;
using Common.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Character
{
	public class CharacterInventoryUi : UIViewWrapper
	{
		[SerializeField] private RectTransform _panelTransform;
		[SerializeField] private TextMeshProUGUI _coinsText;
		private int _lastMoney;
		private int _currentMoney;
		private Tweener _textChangeTween;

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		private void OnMoneyUpdated(int count)
		{
			UpdateMoneyInfo();
		}


		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_lastMoney = _currentMoney = PlayerData.Instance.Money;
			_coinsText.text = $"{_currentMoney}";
			UpdateMoneyInfo();
		}


		private void UpdateMoneyInfo()
		{
			var money = PlayerData.Instance.Money;
			if (money != _lastMoney)
			{
				var start = _currentMoney;
				if (_textChangeTween != null && _textChangeTween.IsActive())
					_textChangeTween.Kill();
				
				_textChangeTween = DOVirtual.Int(start, money, 2f, (x) =>
				{
					_currentMoney = x;
					_coinsText.text = $"{_currentMoney}";
				})
					.SetDelay(0.5f);
				
				if (_lastMoney < money && _panelTransform != null)
				{
					_panelTransform.localScale = Vector3.one;
					_panelTransform.DOKill();
					_panelTransform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.3f)
						.SetDelay(0.5f)
						.OnComplete(() => _panelTransform.DOScale(Vector3.one, 1f));
				}
				_lastMoney = money;
			}
		}
	}
}