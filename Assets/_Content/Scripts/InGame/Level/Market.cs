using System;
using _Content.Data;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class Market : BuildingBase
	{
		[SerializeField] private ChildTrigger _areaTrigger;
		private bool _needExitForTriggerWork;

		protected override void OnEnable()
		{
			base.OnEnable();
			_areaTrigger.TriggerEntered += TriggerEntered;
			_areaTrigger.TriggerExit += TriggerExit;
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			_areaTrigger.TriggerEntered -= TriggerEntered;
			_areaTrigger.TriggerExit -= TriggerExit;
		}

		private void Update()
		{
			if (_environmentBuildInThisFrame && (Time.time - _buildTime) > 0.1f)
			{
				_environmentBuildInThisFrame = false;
			}
		}

		private void TriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseMarket();
			if (_needExitForTriggerWork)
				_needExitForTriggerWork = false;
		}


		private void TriggerEntered(Collider other)
		{
			if (_environmentBuildInThisFrame)
			{
				_environmentBuildInThisFrame = false;
				_needExitForTriggerWork = true;
			}

			if (_needExitForTriggerWork)
				return;

			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			if (PlayerData.Instance.TreasuresCount == 0)
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(UIManager.Instance.ZeroTreasuresMessage);
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}

			OpenMarket();
		}

		private void OpenMarket()
		{
			UIManager.Instance.ShowView<MarketUi>();
			UIManager.Instance.HideView<TasksUi>();
		}

		private void CloseMarket()
		{
			UIManager.Instance.HideView<MarketUi>();
			UIManager.Instance.ShowView<TasksUi>();
		}

		public override bool CanShowBuild()
		{
			return true;
		}
	}
}