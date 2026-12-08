using System.Collections.Generic;
using _Content.InGame.Character.Squads;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class ManySquadsFormation: MonoBehaviour
	{
		[SerializeField] private Vector3 _firstSquadsRowOffset;
		[SerializeField] private int _maxSquadsInRow;
		[SerializeField] private int _squadsPositions;
		
		
		public void GetSquadsPositions(Vector3 characterPosition, List<Squad> squads)
		{
			var squadsCount = squads.Count;
			
			
		}
	}
}