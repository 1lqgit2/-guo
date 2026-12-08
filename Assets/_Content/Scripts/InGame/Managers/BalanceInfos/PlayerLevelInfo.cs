using System;
using System.Collections.Generic;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager
	{
		[Serializable]
		public class PlayerLevelInfo
		{
			public int Level;
			public int ExpToEarnNextLevel;
			public int Reward;

			public static IEnumerable<PlayerLevelInfo> ProcessLines(IEnumerable<List<string>> columns)
			{
				foreach (var column in columns)
				{
					var level = int.Parse(column[0]);
					var expToEarn = int.Parse(column[1]);
					var reward = int.Parse(column[2]);

					yield return new PlayerLevelInfo()
						{ Level = level, ExpToEarnNextLevel = expToEarn, Reward = reward };
				}
			}
		}
	}
}