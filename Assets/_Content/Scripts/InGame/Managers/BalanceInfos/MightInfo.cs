using System;
using System.Collections.Generic;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class MightInfo
		{
			public int Level;
			public int Might;
			public int NextCost;
			public int Exp;

			public static IEnumerable<MightInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				foreach (var column in columns)
				{
					if (column[0].Equals("health", StringComparison.InvariantCultureIgnoreCase))
					{
						var level = int.Parse(column[1]);
						var might = int.Parse(column[2]);
						var nextCost = int.Parse(column[3]);
						var exp = int.Parse(column[4]);

						yield return new MightInfo() { Level = level, Might = might, NextCost = nextCost, Exp = exp };
					}
				}
			}
		}
	}
}