using System;
using System.Collections.Generic;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Level
{
	public class TasksMarkersUi : UIViewWrapper
	{
		[SerializeField] private CanvasGroup _mainCanvas;
		[SerializeField] private List<RectTransform> _markers;
		private float _checkTimer;

		protected override void OnAwake()
		{
			base.OnAwake();
			_canvas = GetComponentInParent<Canvas>();
			_mainCanvas.alpha = 0f;
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.NewTaskShown, OnTaskShown);
			EventHandler.RegisterEvent(InGameEvents.TaskHide, OnTaskHide);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.NewTaskShown, OnTaskShown);
			EventHandler.UnregisterEvent(InGameEvents.TaskHide, OnTaskHide);
		}

		private void OnTaskHide()
		{
			_mainCanvas.DOFade(0f, 0.5f);
		}

		private void OnTaskShown()
		{
			_mainCanvas.DOFade(1f, 0.7f);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_mainCanvas.DOFade(1f, 0.7f);
		}

		private void LateUpdate()
		{
			if (!_shown)
				return;

			UpdateMarkers();
			if (Time.time > _checkTimer)
			{
				_checkTimer = Time.time + 1f;
			}
		}

		private void UpdateMarkers()
		{
			var currentTask = GameplayManager.Instance.LevelTasks.GetCurrentTask();
			var positions = new List<Vector3>();
			if (currentTask != null)
				positions = currentTask.GetMarkersPositions();

			for (int i = 0; i < _markers.Count; i++)
			{
				var marker = _markers[i];
				if (i < positions.Count)
				{
					marker.gameObject.SetActive(true);
					var viewPortPos = CameraManager.Instance.GetViewPortPosition(positions[i]);
					if (viewPortPos.x < -0.1f)
					{
						viewPortPos.x = 0.05f;
					}
					else if (viewPortPos.x > 1.1f)
					{
						viewPortPos.x = 0.95f;
					}

					if (viewPortPos.y < -0.1f)
					{
						viewPortPos.y = 0.05f;
					}
					else if (viewPortPos.y > 1.1f)
					{
						viewPortPos.y = 0.95f;
					}

					var canvasPosition = _canvas.ViewportToCanvasPosition(viewPortPos);
					marker.anchoredPosition = canvasPosition;
				}
				else
				{
					marker.gameObject.SetActive(false);
				}
			}
		}
	}
}