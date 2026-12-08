using UnityEngine;

namespace _Content.InGame.Damagables
{
	public abstract class Damagable : MonoBehaviour
	{
		public abstract void Damage(Vector3 damageDirection, int damage, bool withoutEvent = false);
		public abstract void SetValue(int value, bool withoutEvent = false);
	}
}