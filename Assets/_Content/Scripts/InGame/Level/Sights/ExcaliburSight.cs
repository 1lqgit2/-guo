using _Content.Data;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class ExcaliburSight: LevelSight
	{
		[SerializeField] private int _goldRewardOnOption2;
		protected override void OnLevelSightVisited(string sightId, int optionId)
		{
			base.OnLevelSightVisited(sightId, optionId);
			if (optionId == 1)
			{
				PlayerData.Instance.AddMoney(_goldRewardOnOption2);
			}
		}
	}
}