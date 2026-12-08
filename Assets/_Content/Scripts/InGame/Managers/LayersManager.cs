using Base;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class LayersManager:Singleton<LayersManager>
	{
		[SerializeField] private LayerMask _characterMask;
		[SerializeField] private LayerMask _characterGroundMask;
		[SerializeField] private LayerMask _characterObstaclesMask;
		[SerializeField] private LayerMask _enemyMask;
		[SerializeField] private LayerMask _checkReachablePositionMask;

		public LayerMask CharacterMask => _characterMask;
		public LayerMask CharacterGroundMask => _characterGroundMask;
		public LayerMask CharacterObstaclesMask => _characterObstaclesMask;
		public LayerMask EnemyMask => _enemyMask;
		public LayerMask CheckReachablePositionMask => _checkReachablePositionMask;
	}
}