using System.Collections.Generic;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class RadialFormation : FormationBase
	{
		[SerializeField] private int _amount = 10;
		[SerializeField] private float _radius = 1;
		[SerializeField] private float _radiusGrowthMultiplier = 0;
		[SerializeField] private float _rotations = 1;
		[SerializeField] private int _rings = 1;
		[SerializeField] private float _ringOffset = 1;
		[SerializeField] private float _nthOffset = 0;

		[Header("Dynamic Amount")] [SerializeField]
		private int _maxAmountPerRing;

		public override IEnumerable<Vector3> EvaluatePoints(Vector3 center, int amount)
		{
			var amountPerRing = amount / _rings;
			var ringOffset = 0f;
			for (var i = 0; i < _rings; i++)
			{
				for (var j = 0; j < amountPerRing; j++)
				{
					var angle = j * Mathf.PI * (2 * _rotations) / amountPerRing + (i % 2 != 0 ? _nthOffset : 0);

					var radius = _radius + ringOffset + j * _radiusGrowthMultiplier;
					var x = Mathf.Cos(angle) * radius;
					var z = Mathf.Sin(angle) * radius;

					var pos = new Vector3(x, 0, z);

					pos += GetNoise(pos);

					pos *= Spread;

					yield return pos;
				}

				ringOffset += _ringOffset;
			}
		}

		public override IEnumerable<PositionMarker> EvaluatePositionMarkers(int amount, bool rotate = true)
		{
			return new List<PositionMarker>();
		}

		public override IEnumerable<Vector3> EvaluatePoints()
		{
			var amountPerRing = _amount / _rings;
			var ringOffset = 0f;
			for (var i = 0; i < _rings; i++)
			{
				for (var j = 0; j < amountPerRing; j++)
				{
					var angle = j * Mathf.PI * (2 * _rotations) / amountPerRing + (i % 2 != 0 ? _nthOffset : 0);

					var radius = _radius + ringOffset + j * _radiusGrowthMultiplier;
					var x = Mathf.Cos(angle) * radius;
					var z = Mathf.Sin(angle) * radius;

					var pos = new Vector3(x, 0, z);

					pos += GetNoise(pos);

					pos *= Spread;

					yield return pos;
				}

				ringOffset += _ringOffset;
			}
		}
	}
}