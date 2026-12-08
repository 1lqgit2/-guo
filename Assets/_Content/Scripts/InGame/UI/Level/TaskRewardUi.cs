using _Content.Data;
using _Content.InGame.Appmetricas;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using Doozy.Engine.UI;
using MoreMountains.Feedbacks;
using Opsive.Shared.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Level
{
	public class TaskRewardUi : UIViewWrapper
	{
		[SerializeField] private float _delayBeforeHide = 1f;
		[SerializeField] private TextMeshProUGUI _rewardText;
		[SerializeField] private TextMeshProUGUI _taskDescriptionText;
		[SerializeField] private Image _taskIcon;
		[SerializeField] private UIButton _claimButton;
		[SerializeField] private MMF_Player _onClaimFeedback;
		private int _reward;

		protected override void OnAwake()
		{
			base.OnAwake();
			_onClaimFeedback?.Initialization(gameObject);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_claimButton.EnableButton();
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var task = GameplayManager.Instance.LevelTasks.GetCurrentTask();
			if (task == null)
				HideView();

			_reward = task.GetReward();
			_taskDescriptionText.text = task.GetDescription();
			_taskIcon.sprite = task.TaskIcon;
			_rewardText.text = $"+{_reward}<sprite name=\"RI_Coin\">";
		}

		public void Claim()
		{
			var reward = _reward;
			_onClaimFeedback?.PlayFeedbacks();
			_claimButton.DisableButton();
			PlayerData.Instance.AddMoney(reward);
			var tasks = GameplayManager.Instance.LevelTasks;
			var currentTask = tasks.GetCurrentTask();
			currentTask.ClaimReward();
			tasks.ActivateNextTask();
			DOVirtual.DelayedCall(_delayBeforeHide, () => HideView());
			EventHandler.ExecuteEvent(InGameEvents.TaskRewardClaimed);
		}
	}
}