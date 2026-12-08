using System.Linq;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Managers;
using DG.Tweening;
using Extensions;
using UnityEngine;

namespace _Content.InGame.Enemies
{
	public class DragonBoss : Unit
	{
		private static readonly int CastSpellAnimatorProperty = Animator.StringToHash("Cast Spell");
		private static readonly int WalkingAnimatorParam = Animator.StringToHash("Walk");

		[SerializeField] protected string _unitId;
		[SerializeField] protected Animator _animator;
		[SerializeField] private float _destroyDelay = 3f;

		private Quaternion _destinationRotation;

		protected Health _health;
		protected SquadBase _squad;
		protected UnitAttack _attack;
		private Collider _collider;
		private Vector3 _startBattleDirection;
		private float _lastRandomAngle;

		public override bool IsDead => _health.IsDead;
		public override string UnitId => _unitId;
		public override bool PlayerUnit => false;
		public override SquadBase Squad => _squad;

		private void Awake()
		{
			_health = GetComponent<Health>();
			_collider = GetComponent<Collider>();
			_attack = GetComponent<UnitAttack>();
			_destinationRotation = transform.rotation;
		}

		private void OnEnable()
		{
			_health.OnDeath += OnDeath;
		}

		private void OnDisable()
		{
			_health.OnDeath -= OnDeath;
		}

		protected virtual void OnDeath()
		{
			if (_squad != null)
				_squad.OnUnitDestroy(this);

			_animator.SetTrigger("Die");
			DOVirtual.DelayedCall(_destroyDelay, () => Destroy(gameObject));
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			var walking = false;
			if (Quaternion.Angle(transform.rotation, _destinationRotation) > 3f)
			{
				var newRotation = Quaternion.Lerp(transform.rotation, _destinationRotation,
					deltaTime * 2f);
				transform.rotation = newRotation;
				walking = true;
			}
			else
			{
				walking = false;
			}

			UpdateAnimator(walking);
		}

		public override Vector3 GetDamageUiOffset()
		{
			return Vector3.up * 5f;
		}

		public override void Initialize(SquadBase squad)
		{
			_squad = squad;
		}

		protected void UpdateAnimator(bool walking)
		{
			_animator.SetBool(WalkingAnimatorParam, walking);
		}

		public override bool CanAttack()
		{
			return _attack.CanAttack();
		}

		public override void Attack(Transform target, int damage)
		{
			_attack?.Attack(target, damage);
		}

		public override float GetAttackRange()
		{
			return _attack?.GetAttackRange() ?? 0f;
		}

		public override void SetDestinationPoint(Vector3 position, bool force = false)
		{
			transform.position = position;
		}

		public override bool IsAttacking()
		{
			return _attack?.IsAttacking ?? false;
		}

		public override void StartBattle(Vector3 direction)
		{
			_animator.SetTrigger(CastSpellAnimatorProperty);
			_startBattleDirection = direction;
			_lastRandomAngle = 0f;
			RotateTo(_startBattleDirection);
		}

		public void RotateTo(Vector3 direction)
		{
			_destinationRotation = Quaternion.LookRotation(direction, Vector3.up);
		}

		public override void FinishBattle()
		{
		}

		public override Vector3 GetNearestPosition(Vector3 pos)
		{
			return _collider.ClosestPoint(pos);
		}

		public void OnAttackFinish()
		{
			var newEuler = _lastRandomAngle;
			var tries = 0;
			while (tries < 100)
			{
				newEuler = Random.Range(-30f, 30f);
				if (Mathf.Abs(newEuler - _lastRandomAngle) > 20f)
				{
					break;
				}
				tries++;
			}

			_lastRandomAngle = newEuler;
			var newDirection = Quaternion.Euler(0f, newEuler, 0f) * _startBattleDirection;
			RotateTo(newDirection);
		}

		private Transform FindNewTarget()
		{
			var enemies = GameplayManager.Instance.CurrentCharacter.GetCurrentSquadUnits()
				.Where(u => u != null && !u.IsDead).ToList();
			if (enemies.Count > 0)
			{
				return enemies.GetRandomElement().transform;
			}

			return null;
		}
	}
}