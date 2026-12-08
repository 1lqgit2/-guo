using System;
using _Content.InGame.Managers;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class Reward: MonoBehaviour
	{
		private int _currentReward;

		public event Action OnRewardChanged;
		public int CurrentReward => _currentReward;
		
		public void SetReward(int reward)
		{
			_currentReward = reward;
			OnRewardChanged?.Invoke();
		}

		public void DropReward()
		{
			GameplayManager.Instance.DropTreasures(transform.position, _currentReward);
		}
	}
}