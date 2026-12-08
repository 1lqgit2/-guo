using _Content.InGame.Level;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class AbilityHolderUi : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _timerText;
		[SerializeField] private GameObject _timerGo;
		[SerializeField] private GameObject _iconGo;
		[SerializeField] private GameObject _parentGo;
		[SerializeField] private float _timerShowDelay = 0.5f;
		private bool _shown;
		private AbilityHolderEnvironment _abilityHolder;
		private float _checkTime;
		private bool _timerIsActive;

		private void Awake()
		{
			_abilityHolder = GetComponentInParent<AbilityHolderEnvironment>();
		}

		public void Update()
		{
			if (Time.time >= _checkTime)
			{
				UpdateInfo();
				_checkTime = Time.time + 0.2f;
			}
		}

		private void UpdateInfo()
		{
			if (_abilityHolder.Unlocked())
			{
				if (!_parentGo.activeSelf)
					_parentGo.SetActive(true);
				var timer = _abilityHolder.CooldownTimer;
				if (timer > 0)
				{
					if (!_timerIsActive)
					{
						DOVirtual.DelayedCall(_timerShowDelay,() => _timerGo.SetActive(true));
						_iconGo.SetActive(false);
						_timerIsActive = true;
					}
					_timerText.text = $"{timer:###0}秒";
				}
				else
				{
					if (_timerIsActive)
					{
						_timerGo.SetActive(false);
						_iconGo.SetActive(true);
						_timerIsActive = false;
					}
				}
			}
			else
			{
				if (_timerGo.activeSelf)
					_timerGo.SetActive(false);
				if (!_iconGo.activeSelf)
					_iconGo.SetActive(true);
				/*if (_parentGo.activeSelf)
					_parentGo.SetActive(false);*/
			}
		}

		public void ShowUi()
		{
			_shown = true;
		}

		public void HideUi()
		{
			_shown = false;
		}
	}
}