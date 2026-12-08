using System;
using System.Collections;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.Damagables
{
	public class Health : Damagable
	{
		[SerializeField] private int _health;
		[SerializeField] private MMF_Player _onDamageFeedback;
		[SerializeField] private MMF_Player _onDeathFeedback;
		[SerializeField] private bool _destroyOnDeath = true;
		[SerializeField] private bool _delayedDeath;

		[SerializeField] [ShowIf("_delayedDeath")]
		private float _deathDelay;

		private bool _isDead;
		private int _maxHealth;

		public bool IsDead => _isDead;
		public int CurrentHealth => _health;
		public int MaxHealth => _maxHealth;
		public event Action OnDeath;
		public event Action OnDamage;

		private void Awake()
		{
			_maxHealth = _health;

			_onDamageFeedback?.Initialization(gameObject);
			_onDeathFeedback?.Initialization(gameObject);
		}

		public override void Damage(Vector3 damageDirection, int damage, bool withoutEvent = false)
		{
			if (_isDead)
				return;

			if (_delayedDeath && _health <= 0)
				return;
			
			_health -= damage;
			if (_health < 0)
				_health = 0;
			
			_onDamageFeedback?.PlayFeedbacks();
			if (!withoutEvent)
				OnDamage?.Invoke();
			if (_health <= 0)
			{
				if (_delayedDeath)
				{
					StartCoroutine(DelayedDeath());
				}
				else
				{
					Death();
				}
			}
		}

		public override void SetValue(int value, bool withoutEvent = false)
		{
			if (_isDead)
				return;

			if (_delayedDeath && _health <= 0)
				return;
			
			_health = value;
			if (_health < 0)
				_health = 0;
			
			_onDamageFeedback?.PlayFeedbacks();
			if (!withoutEvent)
				OnDamage?.Invoke();
			if (_health <= 0)
			{
				if (_delayedDeath)
				{
					StartCoroutine(DelayedDeath());
				}
				else
				{
					Death();
				}
			}
		}

		private IEnumerator DelayedDeath()
		{
			yield return new WaitForSeconds(_deathDelay);
			_isDead = true;
			_onDeathFeedback?.PlayFeedbacks();
			OnDeath?.Invoke();
			if (_destroyOnDeath)
				StartCoroutine(DestroyGo());
		}

		private void Death()
		{
			_isDead = true;
			_onDeathFeedback?.PlayFeedbacks();
			OnDeath?.Invoke();
			if (_destroyOnDeath)
				StartCoroutine(DestroyGo());
		}

		private IEnumerator DestroyGo()
		{
			yield return null;
			Destroy(gameObject);
		}
	}
}