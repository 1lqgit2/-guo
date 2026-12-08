using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class UpgradeCastleTask: TaskBase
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
			EventHandler.RegisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
		}

		private void OnCastleUpgrade()
		{
			if (_activated)
			{
				var currentLevel = PlayerData.Instance.GetCastleLevel(GameplayManager.Instance.CountryId);
				var progress = currentLevel - _startUpgradesLevel;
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
				var neededBuilding = buildings.FirstOrDefault(b => b.BuildingId == "castle");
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
			OnCastleUpgrade();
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