using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public class ChestUnit: UnitBase
	{
		[SerializeField] private float _distanceToMaxSpeed = 1f;
		[SerializeField] private Vector2 _speedRange = new Vector2(5f, 7f);
		public override bool IsDead => _health.IsDead;

		private static readonly int RandomAnimatorParameter = Animator.StringToHash("Random");
		private static readonly int IsMovingAnimatorParam = Animator.StringToHash("IsMoving");

		protected override void Awake()
		{
			base.Awake();
			_animator?.SetFloat(RandomAnimatorParameter, Random.Range(0f, 1f));
		}

		protected override void UpdateAnimator()
		{
			base.UpdateAnimator();
			_animator.SetBool(IsMovingAnimatorParam, _currentSpeed > 0.001f);
		}

		protected override float GetSpeed()
		{
			if (!_aiPath.reachedDestination)
			{
				var distanceT =
					Mathf.Clamp01(Vector3.Distance(_aiPath.destination, transform.position) / _distanceToMaxSpeed);
				var speed = Mathf.Lerp(_speedRange.x, _speedRange.y, distanceT);
				return speed;
			}

			return 0f;
		}

		public override void Initialize(SquadBase squadBase)
		{
			base.Initialize(squadBase);
			ShowUnitForMovement(true);
		}

		public override void ShowUnitForMovement(bool force = false)
		{
			base.ShowUnitForMovement(force);
			//_rvo.enabled = false;
		}

		public override void ShowUnitForBattle()
		{
			base.ShowUnitForBattle();
			
			//_rvo.enabled = true;
		}
	}
}