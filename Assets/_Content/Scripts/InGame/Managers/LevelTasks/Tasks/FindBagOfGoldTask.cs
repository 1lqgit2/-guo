using System;
using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Enemies;
using _Content.InGame.Events;
using _Content.InGame.Level;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class FindBagOfGoldTask : TaskBase
	{
		[SerializeField] private int _bagsCount;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions;
		private float _checkTime;

		public override int TaskEventsCount => _bagsCount;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.BagOfGoldCollected, OnBagCollected);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.BagOfGoldCollected, OnBagCollected);
		}

		private void Update()
		{
			if (!_activated)
				return;

			if (Time.time > _checkTime)
			{
				UpdateMarkers();
				_checkTime = Time.time + 1f;
			}
		}

		private void OnBagCollected()
		{
			if (_activated)
			{
				AddProgress(1);
			}
		}

		private void UpdateMarkers()
		{
			_markerPositions = new List<Vector3>();
			var bags = FindObjectsOfType<GoldBag>();
			if (bags.Length > 0)
			{
				var bagsOrdered = bags
					.OrderBy(es =>
						Vector3.Distance(GameplayManager.Instance.CurrentCharacter.transform.position,
							es.transform.position))
					.ToList();

				var count = Mathf.Min(bagsOrdered.Count, _bagsCount - GetTaskInfo().ProgressCount);
				var bagsToShow = bagsOrdered.Take(count).Select(es => { return es.transform.position; }).ToList();

				_markerPositions.AddRange(bagsToShow);
			}
		}

		public override List<Vector3> GetMarkersPositions()
		{
			if (GetTaskInfo().ProgressCount == TaskEventsCount)
				return new List<Vector3>();
			return _markerPositions;
		}

		private void OnBattleWon()
		{
			if (_activated)
			{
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
			UpdateMarkers();
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}
	}
}