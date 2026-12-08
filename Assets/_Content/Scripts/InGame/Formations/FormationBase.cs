using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public abstract class FormationBase : MonoBehaviour
	{
		[Header("Gizmos"), SerializeField] protected Vector3 _gizmoSize;
		[SerializeField] protected bool _useNoise;
		[SerializeField] [Range(0, 1)] [ShowIf("_useNoise")] protected float _noise = 0;
		[SerializeField] protected float Spread = 1;
		public abstract IEnumerable<Vector3> EvaluatePoints();
		public abstract IEnumerable<Vector3> EvaluatePoints(Vector3 center, int amount);

		public abstract IEnumerable<PositionMarker> EvaluatePositionMarkers(int amount, bool rotate = true);
		public Vector3 GetNoise(Vector3 pos)
		{
			if (!_useNoise)
				return pos;
			
			var noise = Mathf.PerlinNoise(pos.x * _noise, pos.z * _noise);
			return new Vector3(noise, 0, noise);
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying) return;
			Gizmos.color = Color.yellow;

			foreach (var pos in EvaluatePoints())
			{
				Gizmos.DrawCube(transform.position + pos + new Vector3(0, _gizmoSize.y * 0.5f, 0), _gizmoSize);
			}
		}
	}
}