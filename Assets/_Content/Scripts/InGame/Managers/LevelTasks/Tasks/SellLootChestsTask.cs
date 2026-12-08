using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Events;
using _Content.InGame.Level;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class SellLootChestsTask : TaskBase
	{
		[SerializeField] private int _lootCount = 3;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions = new List<Vector3>();

		public override int TaskEventsCount => _lootCount;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int>(InGameEvents.TreasuresWasSold, OnChestsUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int>(InGameEvents.TreasuresWasSold, OnChestsUpdated);
		}

		private void OnChestsUpdated(int count)
		{
			if (_activated)
			{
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
			UpdateMarkerPositions();
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}

		private void UpdateMarkerPositions()
		{
			_markerPositions = new List<Vector3>();
			var buildings = FindObjectsOfType<BuildingBase>();
			if (buildings.Length > 0)
			{
				var neededBuilding = buildings.FirstOrDefault(b => b.BuildingId == "market");
				if (neededBuilding != null)
				{
					_markerPositions.Add(neededBuilding.MarkerPoint.position);
				}
			}
		}

		public override List<Vector3> GetMarkersPositions()
		{
			if (GetTaskInfo().ProgressCount == 1)
				return new List<Vector3>();
			return _markerPositions;
		}
	}
}