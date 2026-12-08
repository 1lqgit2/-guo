using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class UpgradeChestsCapacityTask: TaskBase
	{
		[SerializeField] private int _neededUpgradesLevel;
		[SerializeField] private int _startUpgradesLevel;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions;

		public override int TaskEventsCount => _neededUpgradesLevel - _startUpgradesLevel;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.MaxChestsUpdated, OnChestsCapacityUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.MaxChestsUpdated, OnChestsCapacityUpdated);
		}

		private void OnChestsCapacityUpdated()
		{
			if (_activated)
			{
				var progress = PlayerData.Instance.TreasureCapacityLevel - _startUpgradesLevel;
				var progressCount = progress;
				GetTaskInfo().ProgressCount = progressCount;
				PlayerData.Instance.Save();
				EventHandler.ExecuteEvent(InGameEvents.TaskUpdated);
			}
		}
		
		private void UpdateMarkerPositions()
		{
			_markerPositions = new List<Vector3>();
			var buildings = FindObjectsOfType<BuildingBase>();
			if (buildings.Length > 0)
			{
				var neededBuilding = buildings.FirstOrDefault(b => b.BuildingId == "servantsupgrades");
				if (neededBuilding != null)
				{
					_markerPositions.Add(neededBuilding.MarkerPoint.position);
				}
			}
		}
		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
			OnChestsCapacityUpdated();
			UpdateMarkerPositions();
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}
		
		public override List<Vector3> GetMarkersPositions()
		{
			if (GetTaskInfo().ProgressCount >= TaskEventsCount)
				return new List<Vector3>();
			return _markerPositions;
		}
	}
}