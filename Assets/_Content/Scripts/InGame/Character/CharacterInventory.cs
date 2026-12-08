using System;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Feedbacks;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using MoreMountains.Feedbacks;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Character
{
	public class CharacterInventory : MonoBehaviour
	{
		[SerializeField] private MMF_Player _onAddChestsFeedback;
		[SerializeField] private MMF_Player _onAddMoneyFeedback;
		private int _chestAmountToShowInUi;
		private float _lastAddTime;
		private int _moneyAmountToShowInUi;

		private void Start()
		{
			EventHandler.ExecuteEvent(InGameEvents.MaxChestsUpdated);
		}

		public int AddMoney(int count)
		{
			PlayerData.Instance.AddMoney(count);
			var countToShow = count;
			if (Time.time - _lastAddTime < 1.5f)
			{
				_moneyAmountToShowInUi += count;
				countToShow = _moneyAmountToShowInUi;
			}
			else
			{
				_moneyAmountToShowInUi = count;
			}
			
			if (_onAddMoneyFeedback != null)
			{
				var fM = _onAddMoneyFeedback.GetFeedbackOfType<FloatingMessagesFeedback>();
				if (fM != null)
				{
					var sign = countToShow >= 0 ? "+" : "";
					fM.Text = $"{sign}{countToShow}";
				}

				_onAddMoneyFeedback.PlayFeedbacks();
			}

			_lastAddTime = Time.time;
			return count;
		}
		
		public int AddChests(int count)
		{
			var freeChestsCount = GetFreeChestsCount();
			if (freeChestsCount <= count)
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(UIManager.Instance.FullTreasuresMessage);
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				//UIManager.Instance.ShowViewIfHidden<TreasureMaxWarningUi>();
				count = freeChestsCount;
			}

			PlayerData.Instance.AddChests(count);

			var countToShow = count;
			if (Time.time - _lastAddTime < 1.5f)
			{
				_chestAmountToShowInUi += count;
				countToShow = _chestAmountToShowInUi;
			}
			else
			{
				_chestAmountToShowInUi = count;
			}

			if (_onAddChestsFeedback != null)
			{
				var fM = _onAddChestsFeedback.GetFeedbackOfType<FloatingMessagesFeedback>();
				if (fM != null)
				{
					var sign = countToShow >= 0 ? "+" : "";
					fM.Text = $"{sign}{countToShow}";
				}

				_onAddChestsFeedback.PlayFeedbacks();
			}

			_lastAddTime = Time.time;
			return count;
		}

		public int GetFreeChestsCount()
		{
			var currentCapacity = PlayerData.Instance.TreasuresCount;
			var dif = GetMaxTreasuresCount() - currentCapacity;
			return dif > 0 ? dif : 0;
		}

		public int GetCurrentTreasuresCount()
		{
			return PlayerData.Instance.TreasuresCount;
		}

		public int GetMaxTreasuresCount()
		{
			var level = PlayerData.Instance.TreasureCapacityLevel;
			var info = BalanceManager.Instance.TreasureCapacityInfos
				.FirstOrDefault(i => i.Level == level);
			return info.Capacity;
		}
	}
}