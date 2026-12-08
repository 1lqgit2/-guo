using _Content.InGame.Damagables;
using _Content.InGame.Events;
using NaughtyAttributes;
using Opsive.Shared.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Damage
{
	public class MightBarUi : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _mainCanvasGroup;
		[SerializeField] private TextMeshProUGUI _levelText;
		[SerializeField] private bool _useSlider;

		[SerializeField] [HideIf("_useSlider")]
		private TextMeshProUGUI _mightValue;

		[SerializeField] [ShowIf("_useSlider")]
		private Slider _slider;

		private Might _might;
		private ILevelHolder _levelHolder;

		private void Awake()
		{
			_might = GetComponentInParent<Might>();
			_levelHolder = GetComponentInParent<ILevelHolder>();
			UpdateInfo();
		}

		private void OnEnable()
		{
			_might.MightChanged += OnMightChanged;
			EventHandler.RegisterEvent(InGameEvents.PlayerLevelChanged, OnPlayerLevelChanged);
			EventHandler.RegisterEvent(InGameEvents.CastleUpgradeStarted, OnCastleUpgradeStarted);
			EventHandler.RegisterEvent(InGameEvents.CastleUpgradeEnded, OnCastleUpgradeEnded);
			UpdateInfo();
		}



		private void OnDisable()
		{
			_might.MightChanged -= OnMightChanged;
			EventHandler.UnregisterEvent(InGameEvents.PlayerLevelChanged, OnPlayerLevelChanged);
			EventHandler.UnregisterEvent(InGameEvents.CastleUpgradeStarted, OnCastleUpgradeStarted);
			EventHandler.UnregisterEvent(InGameEvents.CastleUpgradeEnded, OnCastleUpgradeEnded);
		}

		private void OnCastleUpgradeEnded()
		{
			_mainCanvasGroup.alpha = 1f;
		}

		private void OnCastleUpgradeStarted()
		{
			_mainCanvasGroup.alpha = 2f;
		}
		
		private void OnMightChanged()
		{
			UpdateInfo();
		}

		private void OnPlayerLevelChanged()
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var health = _might.CurrentMight;
			//var maxHealth = (float)_might.MaxHealth;
			if (!_useSlider)
			{
				_mightValue.text = health.ToString();
			}
			else
			{
				_slider.value = Mathf.Clamp01(health / (float)_might.MaxMight);
			}

			if (_levelHolder != null)
			{
				_levelText.text = $"{_levelHolder.CurrentLevel}";
			}
		}
	}
}