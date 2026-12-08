using System;
using _Content.InGame.Level;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class SquadRewardUi : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _rewardText;
		private Reward _reward;

		private void Awake()
		{
			_reward = GetComponentInParent<Reward>();
		}

		private void OnEnable()
		{
			_reward.OnRewardChanged += OnRewardChanged;
			UpdateInfo();
		}

		private void OnDisable()
		{
			_reward.OnRewardChanged -= OnRewardChanged;
		}

		private void OnRewardChanged()
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			_rewardText.text = $"<sprite name=\"Icon_Chest\">{_reward.CurrentReward}";
		}
	}
}