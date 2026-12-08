using System;
using System.Collections.Generic;
using _Content.InGame.Damagables;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public class UnitBase : Unit
	{
		[SerializeField] protected string _unitId;
		[SerializeField] protected Animator _animator;
		[SerializeField] private List<GameObject> _hideOnDeath;
		[SerializeField] protected bool _playerUnit = true;
		protected Vector3 _lastDestinationPosition;
		protected float _currentSpeed;

		protected Health _health;
		protected AIPath _aiPath;
		protected RVOController _rvo;
		protected SquadBase _squad;
		protected UnitAttack _attack;

		public override bool PlayerUnit => _playerUnit;
		public override SquadBase Squad => _squad;
		public override bool IsDead => _health.IsDead;

		public override string UnitId => _unitId;

		protected virtual void Awake()
		{
			_health = GetComponent<Health>();
			_aiPath = GetComponent<AIPath>();
			_rvo = GetComponent<RVOController>();
			_attack = GetComponent<UnitAttack>();
		}

		protected virtual void OnEnable()
		{
			_health.OnDeath += OnDeath;
		}

		protected virtual  void OnDisable()
		{
			_health.OnDeath -= OnDeath;
		}

		protected virtual void OnDeath()
		{
			if (_squad != null)
				_squad.OnUnitDestroy(this);

			_animator.SetBool("IsDead", true);
			_aiPath.SetPath(null);
			//_rvo.locked = true;
			if (_rvo != null)
				_rvo.enabled = false;
			_aiPath.enabled = false;
			_hideOnDeath.ForEach(o => o.SetActive(false));
			//_deathRenderer.material = _deathMaterial;
		}

		protected virtual void Update()
		{
			if (IsDead)
				return;

			if (_inBattle && !IsAttacking() && _rvo != null && _rvo.locked)
				_rvo.locked = false;

			UpdateMove();
			UpdateAnimator();
		}

		protected virtual void UpdateAnimator()
		{
			//_animator.SetBool(IsMovingAnimatorParam, _currentSpeed > 0.001f);
		}

		protected virtual void UpdateMove()
		{
			_currentSpeed = GetSpeed();
			if (Math.Abs(_aiPath.maxSpeed - _currentSpeed) > 0.1f)
				_aiPath.maxSpeed = _currentSpeed;
			//if (_aiPath.rvoDensityBehavior.)
		}

		protected virtual float GetSpeed()
		{
			if (!_aiPath.reachedDestination)
				return 3f;

			return 0f;
		}

		public override void Initialize(SquadBase squad)
		{
			_squad = squad;
		}

		public override void Attack(Transform target, int damage)
		{
			var direction = target.transform.position - transform.position;
			direction.y = 0f;
			direction.Normalize();
			_aiPath.SetPath(null);
			if (_rvo != null)
				_rvo.locked = true;
			transform.forward = direction;

			if (_attack != null)
			{
				_attack.Attack(target.transform, damage);
			}
		}

		public override bool IsAttacking()
		{
			if (_attack == null)
				return false;
			
			return _attack.IsAttacking;
		}

		public override float GetAttackRange()
		{
			return _attack?.GetAttackRange() ?? 5f;
		}

		public override void SetDestinationPoint(Vector3 position, bool force = false)
		{
			if ((_lastDestinationPosition - position).sqrMagnitude < 0.07f)
				return;

			_lastDestinationPosition = position;

			if (force)
			{
				Teleport(position);
			}
			else
			{
				_aiPath.destination = position;
				_aiPath.SearchPath();
			}
		}

		private void Teleport(Vector3 position)
		{
			_aiPath.destination = position;
			_aiPath.Teleport(position);
		}

		public override void StartBattle(Vector3 direction)
		{
		}

		public override void FinishBattle()
		{
			_aiPath.SearchPath();
		}

		public override bool CanAttack()
		{
			return _attack.CanAttack();
		}

		public override Vector3 GetNearestPosition(Vector3 pos)
		{
			return transform.position;
		}
	}
}