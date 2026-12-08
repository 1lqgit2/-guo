using System;
using System.Collections.Generic;
using _Content.InGame.Managers;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Misc
{
	public class TutorialUi: UIViewWrapper
	{
		[SerializeField] private List<TutorialHintUi> _tutorialHints;
		private Transform _target;
		private TutorialHintUi _currentHint;

		protected override void OnAwake()
		{
			base.OnAwake();
			ShowHint(-1);
		}

		private void LateUpdate()
		{
			if (!_shown)
				return;
			
			if (_target == null || _currentHint == null)
				return;

			var pos = _target.position;
			var viewPortPos = CameraManager.Instance.GetViewPortPosition(pos);
			var canvasPosition = _canvas.ViewportToCanvasPosition(viewPortPos);
			_currentHint.RectTransform.anchoredPosition = canvasPosition;
		}

		public override void HideView(bool force = false)
		{
			base.HideView(force);
			_target = null;
			_currentHint = null;
		}

		public void ShowHint(int tutorialStageId)
		{
			foreach (var tutorialHintUi in _tutorialHints)
			{
				if (tutorialHintUi.TutorialStageId == tutorialStageId)
				{
					tutorialHintUi.gameObject.SetActive(true);
					_currentHint = tutorialHintUi;
				}
				else
				{
					tutorialHintUi.gameObject.SetActive(false);
				}
			}
		}

		public void SetTarget(Transform target)
		{
			_target = target;
		}
	}
}