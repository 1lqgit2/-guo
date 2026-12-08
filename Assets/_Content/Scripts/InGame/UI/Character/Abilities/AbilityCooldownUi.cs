using System;
using _Content.InGame.Character.Abilities;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Character
{
	public class AbilityCooldownUi : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private Image _icon;
		[SerializeField] private TextMeshProUGUI _cooldownTimerText;
		private bool _shown;

		public bool Shown => _shown;

		private void Awake()
		{
			_shown = false;
			_canvasGroup.alpha = 0f;
		}

		public void UpdateAbility(AbilityBase abilityBase, float timer)
		{
			_icon.sprite = abilityBase.AbilityIcon;
			_cooldownTimerText.text = $"{timer:####}秒";
		}

		public void Show()
		{
			_canvasGroup.DOFade(1f, 0.3f);
			_shown = true;
		}

		public void Hide()
		{
			_canvasGroup.DOFade(0f, 0.2f);
			_shown = false;
		}
	}
}