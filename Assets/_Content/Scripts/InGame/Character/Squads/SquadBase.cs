using System.Collections.Generic;
using _Content.InGame.Damagables;
using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public abstract class SquadBase : MonoBehaviour
	{
		public abstract void OnUnitDestroy(Unit unit);
		public abstract List<Unit> GetUnits();

		public abstract Might Might { get; }

		public virtual int GetSquadsDamage()
		{
			return 0;
		}

		public virtual int GetSquadsLevel()
		{
			return 0;
		}


		public virtual void StartBattle(Vector3 direction)
		{
		}

		public virtual void FinishBattle()
		{
		}

		public abstract float GetUnitsDepth(int count = 0);
		public abstract int SquadId { get; }

		public virtual void DestroySquad()
		{
			
		}
	}
}