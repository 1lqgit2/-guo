using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class UpgradeUnitsTask : TaskBase
	{
		private enum UpgradeTypes
		{
			Damage,
			Health,
			Crowd,
			Armor
		}

		[SerializeField] private UpgradeTypes UpgradeType;
		[SerializeField] private int _squadId;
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
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnPlayerUnitsUpgrade);
		}

		private void OnDisable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnPlayerUnitsUpgrade);
		}

		private void OnPlayerUnitsUpgrade()
		{
			if (_activated)
			{
				var currentLevel = GetCurrentLevel(UpgradeType);
				var progress = currentLevel - _startUpgradesLevel;
				var progressCount = progress;
				GetTaskInfo().ProgressCount = progressCount;
				PlayerData.Instance.Save();
				EventHandler.ExecuteEvent(InGameEvents.TaskUpdated);
			}
		}

		private int GetCurrentLevel(UpgradeTypes upgradeTypes)
		{
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			switch (upgradeTypes)
			{
				case UpgradeTypes.Health:
					return levels.HealthLevel;
				case UpgradeTypes.Damage:
					return levels.DamageLevel;
				case UpgradeTypes.Crowd:
					return levels.CrowdLevel;
				case UpgradeTypes.Armor:
					return levels.ArmorLevel;
				default:
					return 1;
			}
		}

		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
			OnPlayerUnitsUpgrade();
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

		private void UpdateMarkerPositions()
		{
			_markerPositions = new List<Vector3>();
			var buildings = FindObjectsOfType<BuildingBase>();
			if (buildings.Length > 0)
			{
				var neededBuilding = buildings.FirstOrDefault(b => b.BuildingId == "unitstower");
				if (neededBuilding != null)
				{
					_markerPositions.Add(neededBuilding.MarkerPoint.position);
				}
			}
		}
	}
}