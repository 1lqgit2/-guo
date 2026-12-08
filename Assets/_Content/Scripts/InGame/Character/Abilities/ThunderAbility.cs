using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Managers;
using Extensions;
using UnityEngine;

namespace _Content.InGame.Character.Abilities
{
	public class ThunderAbility : AbilityBase
	{
		[SerializeField] private float _damagePercent;
		[SerializeField] private GameObject _thunderPrefab;
		[SerializeField] private float _cooldown = 2.5f;
		private float _cooldownTimer;
		private Collider[] _targetCheckResults = new Collider[10];
		private float _lastCooldownTime;

		private void Awake()
		{
			_lastCooldownTime = _cooldown;
		}

		public override bool CanApplyAbility()
		{
			/*if (GameplayManager.Instance.CurrentGameState != GameplayManager.GameState.Battle)
				return false;*/
			return _cooldownTimer <= 0f;
		}

		public override float GetCooldownRatio()
		{
			return Mathf.Clamp01(_cooldownTimer / _lastCooldownTime);
		}

		public override void UpdateAbility(float deltaTime)
		{
			if (_cooldownTimer > 0f)
			{
				_cooldownTimer -= deltaTime;
			}
		}

		public override void ApplyAbility()
		{
			var target = GetTarget();
			if (target != null && target.Squad != null)
			{
				InstantiateThunder(target);
				var cooldownTime =
					_cooldown * _characterAbilityHandler.CharacterSightVisitHandler.GetThunderTimeRatio();
				_cooldownTimer = cooldownTime;
				_lastCooldownTime = cooldownTime;
			}
		}

		private void InstantiateThunder(Unit target)
		{
			var might = target.Squad.GetComponent<Might>();
			var pos = target.transform.position + Vector3.up * 0.1f;
			var thunder = Instantiate(_thunderPrefab, pos, Quaternion.identity);

			var damage = GetDamage();
			if (might != null)
				might.Damage(Vector3.zero, damage);
			_characterAbilityHandler.ShowDamage(damage, target.transform.position + target.GetDamageUiOffset());
			_abilityUseFeedback?.PlayFeedbacks(pos);
		}

		private Unit GetTarget()
		{
			var enemies = GameplayManager.Instance.GetEnemyUnitsInBattle();
			if (enemies.Count == 0)
				return null;

			var unit = enemies.GetRandomElement();
			return unit;
		}

		private int GetDamage()
		{
			var dps = GameplayManager.Instance.CurrentCharacter.GetCurrentDps();
			return Mathf.RoundToInt(dps * (_damagePercent / 100f));
		}
	}
}