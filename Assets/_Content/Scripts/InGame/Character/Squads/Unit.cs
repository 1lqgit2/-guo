using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public abstract class Unit: MonoBehaviour
	{
		public abstract string UnitId {get;}
		public abstract bool PlayerUnit {get;}
		public abstract SquadBase Squad { get; }
		protected bool _inBattle;
		public abstract bool IsDead { get; }
		public virtual void ShowUnitForMovement(bool force = false)
		{
			_inBattle = false;
		}
		public virtual void ShowUnitForBattle()
		{
			_inBattle = true;
		}

		public virtual Vector3 GetDamageUiOffset()
		{
			return Vector3.up * 2f;
		}

		public virtual void SetSkin(string skinId)
		{
			
		}
		public abstract Vector3 GetNearestPosition(Vector3 pos);
		public abstract void Attack(Transform target, int damage);
		public abstract float GetAttackRange();
		public abstract void SetDestinationPoint(Vector3 position, bool force = false);
		public abstract void Initialize(SquadBase squad);
		public abstract bool IsAttacking();

		public abstract void StartBattle(Vector3 direction);
		public abstract void FinishBattle();

		public abstract bool CanAttack();
	}
}