using UnityEngine;

namespace _Content.InGame
{
	public class UnitAttackAnimationProxy: MonoBehaviour
	{
		[SerializeField] private UnitAttack _unitAttack;

		private void Awake()
		{
			if (_unitAttack == null)
				_unitAttack = GetComponentInParent<UnitAttack>();
		}
		public void OnAttackAnimationEvent()
		{
			_unitAttack.OnAttackAnimationEvent();
		}
	}
}