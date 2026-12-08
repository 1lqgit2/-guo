using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace _Content.InGame.Managers
{
	[Serializable]
	public class ArmorUpgradeInfo
	{
		public int Level;
		public string SkinId;
		public float ArmorMultiplier;
		public int NextCost;
		public int Exp;

		public static IEnumerable<ArmorUpgradeInfo> ProcessLines(IEnumerable<List<string>> columns)
		{
			var result = new List<ArmorUpgradeInfo>();
			foreach (var column in columns)
			{
				if (column[0].Equals("armorskinid", StringComparison.InvariantCultureIgnoreCase))
				{
					var level = int.Parse(column[1]);
					var skinId = column[2];
					var nextCost = int.Parse(column[3]);
					var exp = int.Parse(column[4]);
					var existingRecord = result.FirstOrDefault(r => r.Level == level);
					if (existingRecord != null)
					{
						existingRecord.Exp = exp;
						existingRecord.NextCost = nextCost;
						existingRecord.SkinId = skinId;
					}
					else
					{
						existingRecord = new ArmorUpgradeInfo()
						{
							Level = level,
							Exp = exp,
							NextCost = nextCost,
							SkinId = skinId
						};
						result.Add(existingRecord);
					}
				}
				else if (column[0].Equals("armormultiplier", StringComparison.InvariantCultureIgnoreCase))
				{
					var level = int.Parse(column[1]);
					var multiplier = float.Parse(column[2], CultureInfo.InvariantCulture);
					var existingRecord = result.FirstOrDefault(r => r.Level == level);
					if (existingRecord != null)
					{
						existingRecord.ArmorMultiplier = multiplier;
					}
					else
					{
						existingRecord = new ArmorUpgradeInfo()
						{
							Level = level,
							ArmorMultiplier = multiplier
						};
						result.Add(existingRecord);
					}
				}
			}

			return result;
		}
	}
}