using System;
using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Appmetricas;
using _Content.InGame.Events;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public abstract class TaskBase : MonoBehaviour
	{
		[SerializeField] protected string _taskId;
		[SerializeField] protected Sprite _taskIcon;
		[SerializeField] protected int _reward = 10;

		public int Reward => _reward;
		public string TaskId => _taskId;

		public Sprite TaskIcon => _taskIcon;
		public abstract int TaskEventsCount { get; }

		public abstract int CurrentTaskEventsCount { get; }

		public abstract string GetDescription();
		public abstract void ActivateTask();

		public virtual void ClaimReward()
		{
			PlayerData.Instance.ClaimTaskReward(GameplayManager.Instance.CountryId, _taskId);
			PlayerData.Instance.Save();

			var completedMissions = PlayerData.Instance.TaskData.Count(d => d.RewardGathered);
			AppMetricaEvents.CompleteMission(_taskId, completedMissions);
			EventHandler.ExecuteEvent(InGameEvents.TaskHide);
		}

		public virtual void AddProgress(int count)
		{
			var progressCount = GetTaskInfo().ProgressCount + count;
			if (progressCount > TaskEventsCount)
				progressCount = TaskEventsCount;
			GetTaskInfo().ProgressCount = progressCount;
			PlayerData.Instance.Save();
			EventHandler.ExecuteEvent(InGameEvents.TaskUpdated);
		}

		public PlayerData.TaskInfo GetTaskInfo()
		{
			return PlayerData.Instance.GetLevelTaskInfo(GameplayManager.Instance.CountryId, _taskId);
		}

		public virtual List<Vector3> GetMarkersPositions()
		{
			return new List<Vector3>();
		}

		public int GetReward()
		{
			return _reward;
		}

		public void SetTaskId(string taskId)
		{
			_taskId = taskId;
		}
	}
}