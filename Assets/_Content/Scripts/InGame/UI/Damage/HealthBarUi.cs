using _Content.InGame.Damagables;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Damage
{
	public class HealthBarUi: MonoBehaviour
	{
		[SerializeField] private Slider _healthSlider;
		[SerializeField] private TextMeshProUGUI _healthText;
		private Health _health;

		private void Awake()
		{
			_health = GetComponentInParent<Health>();
			UpdateInfo();
		}

		private void OnEnable()
		{
			_health.OnDamage += OnDamage;
			_health.OnDeath += OnDeath;
		}


		private void OnDisable()
		{
			_health.OnDamage -= OnDamage;
			_health.OnDeath -= OnDeath;
		}

		private void OnDamage()
		{
			UpdateInfo();
		}
		private void OnDeath()
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			if (_health.IsDead)
			{
				transform.localScale = Vector3.zero;
			}
			var health = (float)_health.CurrentHealth;
			var maxHealth = (float)_health.MaxHealth;
			_healthSlider.value = Mathf.Clamp01(health / maxHealth);
			_healthText.text = $"{health}";
		}
	}
}