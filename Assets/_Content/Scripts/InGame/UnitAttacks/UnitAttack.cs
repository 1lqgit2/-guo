using UnityEngine;

namespace _Content.InGame
{
	public abstract class UnitAttack : MonoBehaviour
	{
		public abstract bool CanAttack();
		public abstract void Attack(Transform target, int damage);

		public virtual void OnAttackAnimationEvent()
		{
		}

		public abstract bool IsAttacking { get; }

		public abstract float GetAttackRange();
	}
}