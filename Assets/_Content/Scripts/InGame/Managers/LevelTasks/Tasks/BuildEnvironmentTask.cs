using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class BuildEnvironmentTask : TaskBase
	{
		[SerializeField] private string _buildingId;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions;

		public override int TaskEventsCount => 1;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		private void OnEnable()
		{
			EventHandler.RegisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void OnEnvironmentBuilt(string buildingId)
		{
			if (_activated)
			{
				if (_buildingId == buildingId)
					AddProgress(1);
			}
		}

		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
			CheckProgress();
			UpdateMarkerPositions();
		}

		private void UpdateMarkerPositions()
		{
			_markerPositions = new List<Vector3>();
			var buildings = FindObjectsOfType<BuildingBase>();
			if (buildings.Length > 0)
			{
				var neededBuilding = buildings.FirstOrDefault(b => b.BuildingId == _buildingId);
				if (neededBuilding != null)
				{
					_markerPositions.Add(neededBuilding.MarkerPoint.position);
				}
			}
		}

		private void CheckProgress()
		{
			var data = PlayerData.Instance.GetEnvironmentData(GameplayManager.Instance.CountryId, _buildingId);
			if (data.Built && GetTaskInfo().ProgressCount == 0)
			{
				AddProgress(1);
			}
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}

		public override List<Vector3> GetMarkersPositions()
		{
			if (GetTaskInfo().ProgressCount >= 1)
				return new List<Vector3>();
			return _markerPositions;
		}
	}
}