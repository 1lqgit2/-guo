using System.Collections.Generic;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class BoxFormation : FormationBase
	{
		[SerializeField] private int _unitWidth = 5;
		[SerializeField] private int _unitDepth = 5;
		[SerializeField] private bool _hollow = false;
		[SerializeField] private float _nthOffset = 0;

		public override IEnumerable<Vector3> EvaluatePoints(Vector3 center,int amount)
		{
			var unitWidth = _unitWidth;
			var unitDepth = _unitDepth;
			if (amount <= 3)
			{
				unitWidth = 3;
				unitDepth = 1;
			}
			else if (amount <=4)
			{
				unitWidth = 2;
				unitDepth = 2;
			}
			else if (amount <= 6)
			{
				unitWidth = 3;
				unitDepth = 2;
			}
			else if (amount <= 9)
			{
				unitWidth = 3;
				unitDepth = 3;
			}
			else if (amount <= 12)
			{
				unitWidth = 4;
				unitDepth = 3;
			}
			else
			{
				unitWidth = 4;
				unitDepth = 4;
			}

			_unitWidth = unitWidth;
			_unitDepth = unitDepth;
			
			var middleOffset = new Vector3(unitWidth * 0.5f, 0, unitDepth * 0.5f);

			for (var x = 0; x < unitWidth; x++)
			{
				for (var z = 0; z < unitDepth; z++)
				{
					var width = unitWidth;
					if (z == unitDepth - 1)
					{
						width = amount - x * unitWidth;
					}
					if (_hollow && x != 0 && x != width - 1 && z != 0 && z != unitDepth - 1) continue;
					var pos = new Vector3(x + (z % 2 == 0 ? 0 : _nthOffset), 0, z);

					pos -= middleOffset;

					pos += GetNoise(pos);

					pos *= Spread;

					yield return pos;
				}
			}
		}

		public override IEnumerable<PositionMarker> EvaluatePositionMarkers(int amount, bool rotate = true)
		{
			return new List<PositionMarker>();
		}
		
		public override IEnumerable<Vector3> EvaluatePoints()
		{
			var middleOffset = new Vector3(_unitWidth * 0.5f, 0, _unitDepth * 0.5f);

			for (var x = 0; x < _unitWidth; x++)
			{
				for (var z = 0; z < _unitDepth; z++)
				{
					if (_hollow && x != 0 && x != _unitWidth - 1 && z != 0 && z != _unitDepth - 1) continue;
					var pos = new Vector3(x + (z % 2 == 0 ? 0 : _nthOffset), 0, z);

					pos -= middleOffset;

					pos += GetNoise(pos);

					pos *= Spread;

					yield return pos;
				}
			}
		}
	}
}