using _Content.InGame.Enemies;
using _Content.InGame.Managers;
using UnityEngine;

namespace _Content.InGame
{
	public class DragonBossAttack : UnitAttack
	{
		[SerializeField] private Animator _animator;
		[SerializeField] private float _attackAnimationTime = 0.8f;
		[SerializeField] private float _attackRange = 2f;
		[SerializeField] private float _timeBetweenAttacks;
		[SerializeField] private ParticleSystem _fireAttackPS;
		private float _attackTimer;
		private Transform _currentTarget;
		private bool _isAttacking;
		private float _attackAnimationTimer;
		private bool _applyDamageStarted;
		private bool _waitForFireStart;
		private static readonly int AttackTriggerAnimatorProperty = Animator.StringToHash("Fire Breath Attack");
		private DragonBoss _dragon;

		public override bool IsAttacking => _isAttacking;

		private void Awake()
		{
			_dragon = GetComponent<DragonBoss>();
		}

		private void Update()
		{
			if (_attackTimer > 0f)
				_attackTimer -= TimeManager.Instance.DeltaTime;
			if (_attackAnimationTimer > 0f)
				_attackAnimationTimer -= TimeManager.Instance.DeltaTime;
		}

		public override bool CanAttack()
		{
			return _attackTimer <= 0f;
		}

		public override void Attack(Transform target, int damage)
		{
			_animator.SetTrigger(AttackTriggerAnimatorProperty);
			_attackTimer = _timeBetweenAttacks;
			_currentTarget = target;
			_isAttacking = true;
			_attackAnimationTimer = _attackAnimationTime;
			_waitForFireStart = true;
			_applyDamageStarted = false;
		}


		public override float GetAttackRange()
		{
			return _attackRange;
		}

		public override void OnAttackAnimationEvent()
		{
			if (_waitForFireStart)
			{
				_fireAttackPS.Play();
				_applyDamageStarted = true;
				_waitForFireStart = false;
			}
			else
			{
				_fireAttackPS.Stop();
				_applyDamageStarted = false;
				_isAttacking = false;
				_dragon.OnAttackFinish();
			}
		}
	}
}