using _Content.InGame.Character.Squads;
using UnityEngine;

namespace _Content.InGame.Character
{
	public class CharacterUnit : UnitBase
	{
		[SerializeField] private UnitAttack _unitAttack;
		public override bool IsDead => false;
		
	}
}