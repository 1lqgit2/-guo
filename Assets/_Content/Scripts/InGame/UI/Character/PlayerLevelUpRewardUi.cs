using System.Linq;
using _Content.Data;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using Doozy.Engine.UI;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public class PlayerLevelUpRewardUi : UIViewWrapper
	{
		[SerializeField] private float _delayBeforeHide = 1f;
		[SerializeField] private TextMeshProUGUI _costText;
		[SerializeField] private UIButton _claimButton;
		[SerializeField] private MMF_Player _onOpenFeedback;
		[SerializeField] private MMF_Player _onClaimFeedback;

		protected override void OnAwake()
		{
			base.OnAwake();
			_onOpenFeedback?.Initialization(gameObject);
			_onClaimFeedback?.Initialization(gameObject);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_claimButton.EnableButton();
			UpdateInfo();
			_onOpenFeedback?.PlayFeedbacks();
		}

		private void UpdateInfo()
		{
			var reward =
				BalanceManager.Instance.PlayerLevelInfos.FirstOrDefault(
					l => l.Level == PlayerData.Instance.PlayersLevel);
			var cost = reward.Reward;
			_costText.text = $"+{cost}";
		}

		public void Claim()
		{
			var reward =
				BalanceManager.Instance.PlayerLevelInfos.FirstOrDefault(
					l => l.Level == PlayerData.Instance.PlayersLevel);
			var cost = reward.Reward;
			_onClaimFeedback?.PlayFeedbacks();
			_claimButton.DisableButton();
			PlayerData.Instance.AddMoney(cost);
			
			DOVirtual.DelayedCall(_delayBeforeHide, () => HideView());
		}
	}
}