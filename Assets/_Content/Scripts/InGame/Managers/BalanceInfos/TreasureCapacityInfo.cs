using System;
using System.Collections.Generic;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class TreasureCapacityInfo
		{
			public int Level;
			public int Capacity;
			public int UnitsCount;
			public int NextCost;
			public int Exp;

			public static IEnumerable<TreasureCapacityInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				foreach (var column in columns)
				{
					var level = int.Parse(column[0]);
					var capacity = int.Parse(column[1]);
					var unitsCount = int.Parse(column[2]);
					var nextCost = int.Parse(column[3]);
					var exp = int.Parse(column[4]);

					yield return new TreasureCapacityInfo()
						{ UnitsCount = unitsCount, Level = level, Capacity = capacity, NextCost = nextCost, Exp = exp };
				}
			}
		}
	}
}