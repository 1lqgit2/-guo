using _Content.InGame.Enemies;
using _Content.InGame.Managers;
using UnityEngine;

namespace _Content.InGame
{
	public class DemonBossAttack: UnitAttack
	{
		[SerializeField] private Animator _animator;
		[SerializeField] private float _attackAnimationTime = 0.8f;
		[SerializeField] private float _attackRange = 2f;
		[SerializeField] private float _timeBetweenAttacks;
		[SerializeField] private ParticleSystem _shockWavePS;
		[SerializeField] private Transform _shockWavePoint;
		
		private float _attackTimer;
		private bool _isAttacking;
		private float _attackAnimationTimer;
		private static readonly int AttackTriggerAnimatorProperty = Animator.StringToHash("Shockwave Attack");
		private DemonBoss _demon;

		public override bool IsAttacking => _isAttacking;

		private void Awake()
		{
			_demon = GetComponent<DemonBoss>();
		}

		private void Update()
		{
			if (_attackTimer > 0f)
				_attackTimer -= TimeManager.Instance.DeltaTime;
			if (_attackAnimationTimer > 0f)
			{
				_attackAnimationTimer -= TimeManager.Instance.DeltaTime;
				if (_attackAnimationTimer <= 0f)
				{
					_isAttacking = false;
				}
			}
		}

		public override bool CanAttack()
		{
			return _attackTimer <= 0f;
		}

		public override void Attack(Transform target, int damage)
		{
			_animator.SetTrigger(AttackTriggerAnimatorProperty);
			_attackTimer = _timeBetweenAttacks;
			_isAttacking = true;
			_attackAnimationTimer = _attackAnimationTime;
		}


		public override float GetAttackRange()
		{
			return _attackRange;
		}

		public override void OnAttackAnimationEvent()
		{
			_shockWavePS.transform.position = _shockWavePoint.position;
			_shockWavePS.Play();
		}
	}
}