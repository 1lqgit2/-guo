using System;
using _Content.InGame.Managers;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame
{
	public class SwordAttack: UnitAttack
	{
		[SerializeField] private Animator _animator;
		[SerializeField] private float _attackAnimationTime = 0.8f;
		[SerializeField] private float _attackRange = 2f;
		[SerializeField] private MMF_Player _attackFeedback;
		private float _attackAnimationTimer;

		public override bool IsAttacking => _attackAnimationTimer > 0f;

		private void Awake()
		{
			_attackFeedback?.Initialization(gameObject);
		}

		private void Update()
		{
			if (_attackAnimationTimer > 0f)
				_attackAnimationTimer -= TimeManager.Instance.DeltaTime;
		}
		
		public override bool CanAttack()
		{
			return true;
		}

		public override void Attack(Transform target, int damage)
		{
			_animator.SetTrigger("Attack");
			_attackAnimationTimer = _attackAnimationTime;
			_attackFeedback?.PlayFeedbacks();
		}

		public override float GetAttackRange()
		{
			return _attackRange;
		}
	}
}