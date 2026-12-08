using System;
using System.Collections.Generic;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class CastleLevelInfo
		{
			public int CountryLevel;
			public int CastleLevel;
			public int Cost;

			public static IEnumerable<CastleLevelInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				foreach (var column in columns)
				{
					var countryLevel = int.Parse(column[0]);
					var castleLevel = int.Parse(column[1]);
					var cost = int.Parse(column[2]);

					yield return new CastleLevelInfo()
					{
						CountryLevel = countryLevel,
						CastleLevel = castleLevel,
						Cost = cost
					};
				}
			}
		}
	}
}