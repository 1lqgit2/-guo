using System;
using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers.LevelTasks.Tasks;
using NaughtyAttributes;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Managers.LevelTasks
{
	public class LevelTasks : MonoBehaviour
	{
		[SerializeField] private List<TaskBase> _tasks;
		private TaskBase _currentTask;

		[Button()]
		public void RealignTasks()
		{
#if UNITY_EDITOR
			
			_tasks.Clear();
			var childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				var child = transform.GetChild(i);
				var task = child.gameObject.GetComponent<TaskBase>();
				if (task != null)
				{
					var taskId = $"1.{i+1:00}";
					task.SetTaskId(taskId);
					EditorUtility.SetDirty(task);
					var taskName = task.gameObject.name;
					var nameParts = taskName.Split("_");
					if (nameParts[0].Length == 4)
					{
						taskName = taskId + "_" + nameParts.Skip(1).Aggregate((p1, p2) => p1 + p2);
						task.gameObject.name = taskName;
						EditorUtility.SetDirty(task.gameObject);
					}
					_tasks.Add(task);
				}
			}
			
			EditorUtility.SetDirty(this);
#endif
		}
		
		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.TaskCompleted, OnTaskCompleted);
			EventHandler.RegisterEvent<int>(InGameEvents.TutorialStageCompleted, OnTutorialStage);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.TaskCompleted, OnTaskCompleted);
			EventHandler.UnregisterEvent<int>(InGameEvents.TutorialStageCompleted, OnTutorialStage);
		}

		private void OnTutorialStage(int stage)
		{
			if (PlayerData.Instance.TutorialStage == 2)
				ActivateNextTask();
		}

		private void OnTaskCompleted()
		{
			//ActivateNextTask();
		}

		public void Initialize()
		{
			if (PlayerData.Instance.TutorialStage > 1)
				ActivateNextTask(true);
		}

		public void ActivateNextTask(bool force = false)
		{
			_currentTask = null;
			for (int i = 0; i < _tasks.Count; i++)
			{
				var task = _tasks[i];
				var info = PlayerData.Instance.GetLevelTaskInfo(GameplayManager.Instance.CountryId, task.TaskId);
				if (info.RewardGathered)
					continue;

				_currentTask = task;
				task.ActivateTask();
				break;
			}

			EventHandler.ExecuteEvent(InGameEvents.TaskActivated, force);
		}

		public TaskBase GetCurrentTask()
		{
			return _currentTask;
		}

		public int GetCompletedTasksCount()
		{
			var completedTasks = PlayerData.Instance.TaskData.Count(td =>
				td.CountryId == GameplayManager.Instance.CountryId && td.RewardGathered);
			return completedTasks;
		}

		public int GetTasksCount()
		{
			return _tasks.Count;
		}
	}
}