using System.Collections.Generic;
using TRavljen.UnitFormation.Formations;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class SnakeLinesFormation : IFormation
	{
		private readonly int _lineWidth;
		private readonly float _spacing;

		public SnakeLinesFormation(int lineWidth, float spacing)
		{
			_spacing = spacing;
			_lineWidth = lineWidth;
		}

		public List<Vector3> GetPositions(int unitCount)
		{
			List<Vector3> unitPositions = new List<Vector3>();
			var unitsPerRow = Mathf.Min(_lineWidth, unitCount);
			float offset = (unitsPerRow - 1) * _spacing / 2f;
			float x, y, column;
			for (int row = 0; unitPositions.Count < unitCount; row++)
			{
				var firstIndexInRow = row * _lineWidth;
				if (row != 0 &&
				    firstIndexInRow + _lineWidth > unitCount)
				{
					// Alter the offset to center the units that do not fill the row
					var emptySlots = firstIndexInRow + _lineWidth - unitCount;
					offset -= emptySlots / 2f * _spacing;
				}

				for (column = 0; column < _lineWidth; column++)
				{
					if (firstIndexInRow + column < unitCount)
					{
						x = column * _spacing - offset;
						y = row * _spacing;
						unitPositions.Add(new Vector3(x, 0, -y));
					}
					else
					{
						return unitPositions;
					}
				}
			}

			return unitPositions;
		}
	}
}