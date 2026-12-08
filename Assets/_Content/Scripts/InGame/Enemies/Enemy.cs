using _Content.InGame.Character.Squads;
using DG.Tweening;
using UnityEngine;

namespace _Content.InGame.Enemies
{
	public class Enemy : UnitBase
	{
		[SerializeField] private float _speed;

		private static readonly int RandomAnimatorParameter = Animator.StringToHash("Random");
		private static readonly int IsMovingAnimatorParam = Animator.StringToHash("IsMoving");
		private static readonly int SkinIdAnimatorParam = Animator.StringToHash("SkinId");
		private bool _readyForAttack;
		private Vector3 _battleStartDirection;

		private UnitSkins _unitSkins;
		public override bool IsDead => _health.IsDead;
		public GameObject GO => gameObject;
		public Transform Transform => transform;

		protected override void Awake()
		{
			base.Awake();
			_unitSkins = GetComponent<UnitSkins>();
			_animator?.SetFloat(RandomAnimatorParameter, Random.Range(0f, 1f));
		}

		public override void SetSkin(string skinId)
		{
			_unitSkins.SetSkin(skinId);
			var skinAnimatorId = _unitSkins.GetAnimatorSkinId(skinId);
			_animator.SetInteger("SkinId", skinAnimatorId);
			_animator.SetTrigger("Reset");
		}

		protected override void Update()
		{
			if (IsDead || IsAttacking())
				return;

			if (!_inBattle && !_aiPath.hasPath && !_aiPath.pathPending)
				_aiPath.canMove = false;
			UpdateMove();
			UpdateAnimator();
		}

		protected override void UpdateAnimator()
		{
			base.UpdateAnimator();
			_animator.SetBool(IsMovingAnimatorParam, _currentSpeed > 0.001f);
		}

		protected override float GetSpeed()
		{
			if (_inBattle)
			{
				return _readyForAttack ? 0.5f : _speed;
			}
			else if (!_aiPath.reachedDestination)
			{
				return _speed;
			}

			return 0f;
		}

		public override void Attack(Transform target, int damage)
		{
			_readyForAttack = false;
			_animator.SetBool("ReadyForAttack", _readyForAttack);
			base.Attack(target, damage);
		}

		public override void FinishBattle()
		{
			_aiPath.enableRotation = true;
			_animator.SetBool("ReadyForAttack", false);
			base.FinishBattle();
		}

		public override void StartBattle(Vector3 direction)
		{
			_animator.SetBool("ReadyForAttack", _readyForAttack);
			base.StartBattle(direction);
			_battleStartDirection = direction;
			transform.DORotateQuaternion(Quaternion.LookRotation(direction), 0.3f);
			_readyForAttack = true;
			_aiPath.enableRotation = false;
			_aiPath.canMove = true;
		}

		protected override void OnDeath()
		{
			transform.parent = null;
			base.OnDeath();
		}
	}
}