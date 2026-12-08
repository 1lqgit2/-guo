using System;
using System.Collections.Generic;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class DamageInfo
		{
			public int Level;
			public int Damage;
			public int NextCost;
			public int Exp;

			public static IEnumerable<DamageInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				foreach (var column in columns)
				{
					if (column[0].Equals("damage", StringComparison.InvariantCultureIgnoreCase))
					{
						var level = int.Parse(column[1]);
						var damage = int.Parse(column[2]);
						var nextCost = int.Parse(column[3]);
						var exp = int.Parse(column[4]);

						yield return new DamageInfo()
							{ Level = level, Damage = damage, NextCost = nextCost, Exp = exp };
					}
				}
			}
		}
	}
}