using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class GainMoneyTask: TaskBase
	{
		[SerializeField] private int _moneyCount = 100;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions = new List<Vector3>();

		public override int TaskEventsCount => _moneyCount;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int>(InGameEvents.MoneyUpdated, OnMoneyUpdated);
		}

		private void OnMoneyUpdated(int count)
		{
			if (_activated && GetTaskInfo().ProgressCount != TaskEventsCount)
			{
				if (count > 0)
					AddProgress(count);
			}
		}

		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}

		public override List<Vector3> GetMarkersPositions()
		{
			return new List<Vector3>();
		}
	}
}