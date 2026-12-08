using _Content.InGame.Managers;
using UnityEngine;

namespace _Content.InGame
{
	public class ProjectileUnitAttack : UnitAttack
	{
		[SerializeField] private Animator _animator;
		[SerializeField] private float _attackAnimationTime = 0.8f;
		[SerializeField] private float _attackRange = 2f;
		[SerializeField] private float _timeBetweenAttacks;
		[SerializeField] private int _damage;
		[SerializeField] private Projectile _projectilePrefab;
		[SerializeField] private Transform _projectileInstantiatePoint;
		[SerializeField] private LayerMask _projectileHitMask;
		private float _attackTimer;
		private Transform _currentTarget;
		private int _lastDamage;
		private bool _isAttacking;
		private float _attackAnimationTimer;
		public override bool IsAttacking => _attackAnimationTimer > 0f;

		private void Update()
		{
			if (_attackTimer > 0f)
				_attackTimer -= TimeManager.Instance.DeltaTime;
			if (_attackAnimationTimer > 0f)
				_attackAnimationTimer -= TimeManager.Instance.DeltaTime;
		}

		public override float GetAttackRange()
		{
			return _attackRange;
		}
		
		public override bool CanAttack()
		{
			return _attackTimer <= 0f;
		}

		public override void Attack(Transform target, int damage)
		{
			_lastDamage = _damage;
			
			_animator.SetTrigger("Attack");
			_attackTimer = _timeBetweenAttacks;
			_currentTarget = target;
			_isAttacking = true;
			_attackAnimationTimer = _attackAnimationTime;
		}

		public override void OnAttackAnimationEvent()
		{
			if (_currentTarget != null)
			{
				var projectile = Instantiate(_projectilePrefab, _projectileInstantiatePoint.position,
					Quaternion.identity);

				var pos = _currentTarget.transform.position;
				pos.y = _projectileInstantiatePoint.position.y;
				projectile.ShootProjectile(_lastDamage, pos, _projectileHitMask);
			}

			_isAttacking = false;
		}
	}
}