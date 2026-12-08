using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Managers
{
	[CreateAssetMenu(menuName = "Enemy Squad Balance")]
	public class EnemySquadBalance : ScriptableObject
	{
		[Serializable]
		private class LevelRatio
		{
			public int LevelDif;
			public float Ratio;
		}
		
		[Serializable]
		private class RewardByLevel
		{
			public int Level;
			public Vector2Int MinMaxReward;
		}

		[InfoBox("Default damage - is players might.")]
		[SerializeField] private List<LevelRatio> _damageRatio;
		[InfoBox("Default might - player dps * battleTime.")]
		[SerializeField] private List<LevelRatio> _mightRatio;
		[SerializeField] private List<RewardByLevel> _rewardByLevels;

		public int GetRewardForEntitySquad(int level)
		{
			var rewards = _rewardByLevels.OrderBy(r => r.Level)
				.LastOrDefault(r => r.Level <= level);
			if (rewards == null)
				rewards = _rewardByLevels.First();

			return Random.Range(rewards.MinMaxReward.x, rewards.MinMaxReward.y + 1);
		}
		
		public float GetDamageRatio(int levelDif)
		{
			var ratio = _damageRatio.OrderBy(r => r.LevelDif)
				.LastOrDefault(r => r.LevelDif <= levelDif);
			if (ratio == null)
				ratio = _damageRatio.FirstOrDefault();

			return ratio.Ratio;
		}

		public float GetMightRatio(int levelDif)
		{
			var ratio =_mightRatio.OrderBy(r => r.LevelDif)
				.LastOrDefault(r => r.LevelDif <= levelDif);
			if (ratio == null)
				ratio = _mightRatio.FirstOrDefault();

			return ratio.Ratio;
		}
	}
}