using System;
using _Content.InGame.Character.Abilities;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using DG.Tweening;
using Doozy.Engine.UI;
using UnityEngine;
using UnityEngine.UI;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Character
{
	public class AbilityButtonUi : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private UIButton _button;
		[SerializeField] private Image _icon;
		[SerializeField] private Image _cooldownImage;
		private bool _shown;
		private string _lastAbilityId;
		private AbilityBase _lastAbility;

		public bool Shown => _shown;

		private void Awake()
		{
			_shown = false;
			_canvasGroup.alpha = 0f;
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
		}

		public void UpdateAbility(AbilityBase abilityBase)
		{
			_lastAbilityId = abilityBase.AbilityId;
			_lastAbility = abilityBase;
			_icon.sprite = abilityBase.AbilityIcon;
			var ratio = abilityBase.GetCooldownRatio();
			_cooldownImage.fillAmount = ratio;
			if (abilityBase.CanApplyAbility())
			{
				_button.EnableButton();
			}
			else
			{
				_button.DisableButton();
			}
		}

		public void Show()
		{
			_canvasGroup.DOFade(1f, 0.3f);
			_canvasGroup.interactable = true;
			_canvasGroup.blocksRaycasts = true;
			_shown = true;
		}

		public void Hide()
		{
			_canvasGroup.DOFade(0f, 0.2f);
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
			_shown = false;
		}

		public void ApplyAbility()
		{
			if (_lastAbility.CanBeUseOnlyInBattle && GameplayManager.Instance.CurrentGameState != GameplayManager.GameState.Battle)
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(UIManager.Instance.CanUseAbilityOnlyInBattle);
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}
			EventHandler.ExecuteEvent(InGameEvents.TryUseAbility, _lastAbilityId);
		}
	}
}