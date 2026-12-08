using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class CrowdUpgradeInfo
		{
			public int Level;
			public int CrowdCount;
			public float CrowdMultiplier;
			public int NextCost;
			public int Exp;

			public static IEnumerable<CrowdUpgradeInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				var result = new List<CrowdUpgradeInfo>();
				foreach (var column in columns)
				{
					if (column[0].Equals("crowdcount", StringComparison.InvariantCultureIgnoreCase))
					{
						var level = int.Parse(column[1]);
						var count = int.Parse(column[2]);
						var nextCost = int.Parse(column[3]);
						var exp = int.Parse(column[4]);
						var existingRecord = result.FirstOrDefault(r => r.Level == level);
						if (existingRecord != null)
						{
							existingRecord.Exp = exp;
							existingRecord.NextCost = nextCost;
							existingRecord.CrowdCount = count;
						}
						else
						{
							existingRecord = new CrowdUpgradeInfo()
							{
								Level = level,
								Exp = exp,
								NextCost = nextCost,
								CrowdCount = count
							};
							result.Add(existingRecord);
						}
					}
					else if (column[0].Equals("crowdmultiplier", StringComparison.InvariantCultureIgnoreCase))
					{
						var level = int.Parse(column[1]);
						var multiplier = float.Parse(column[2], CultureInfo.InvariantCulture);
						var existingRecord = result.FirstOrDefault(r => r.Level == level);
						if (existingRecord != null)
						{
							existingRecord.CrowdMultiplier = multiplier;
						}
						else
						{
							existingRecord = new CrowdUpgradeInfo()
							{
								Level = level,
								CrowdMultiplier = multiplier
							};
							result.Add(existingRecord);
						}
					}
				}

				return result;
			}
		}
	}
}