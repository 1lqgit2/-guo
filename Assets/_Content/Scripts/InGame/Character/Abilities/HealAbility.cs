using _Content.InGame.Damagables;
using _Content.InGame.Managers;
using UnityEngine;

namespace _Content.InGame.Character.Abilities
{
	public class HealAbility: AbilityBase
	{
		[SerializeField] private float _healAmountPercent;
		[SerializeField] private float _cooldown = 2.5f;
		[SerializeField] private ParticleSystem _onHealParticle;
		private float _cooldownTimer;
		private float _lastCooldownTime;

		private void Awake()
		{
			_lastCooldownTime = GetCooldown();
		}

		public override bool CanApplyAbility()
		{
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
			var character = GameplayManager.Instance.CurrentCharacter;
			if (character != null)
			{
				var healAmount = GetHealAmount();
				var might = character.GetComponent<Might>();
				might.Damage(Vector3.zero, -healAmount);
				_characterAbilityHandler.AddUnitsIfNeeded();
				var units = character.GetCurrentSquadUnits();
				foreach (var unit in units)
				{
					if (unit != null)
					{
						var particle = Instantiate(_onHealParticle, unit.transform.position, Quaternion.identity);
						particle.transform.SetParent(unit.transform);
						particle.Play();
						_characterAbilityHandler.ShowHeal(healAmount, unit.transform.position);
					}
				}
				var charParticle = Instantiate(_onHealParticle, character.transform.position, Quaternion.identity);
				charParticle.transform.SetParent(charParticle.transform);
				charParticle.Play();
				
				_cooldownTimer = GetCooldown();
				_lastCooldownTime = _cooldownTimer;
				
				_abilityUseFeedback?.PlayFeedbacks(character.transform.position);
			}
		}

		private Character GetTarget()
		{
			return GameplayManager.Instance.CurrentCharacter;
		}

		private float GetCooldown()
		{
			return _cooldown * _characterAbilityHandler.CharacterSightVisitHandler.GetHealAbilityTimeRatio();
		}

		private int GetHealAmount()
		{
			var might = GameplayManager.Instance.CurrentCharacter.GetCurrentMaxMight();
			return Mathf.RoundToInt(might * (_healAmountPercent / 100f));
		}
	}
}