using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using Doozy.Engine.UI;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Level
{
	public class TasksUi : UIViewWrapper
	{
		[SerializeField] private CanvasGroup _mainCanvasGroup;
		[SerializeField] private CanvasGroup _panelCanvasGroup;
		[SerializeField] private RectTransform _panelRectTransform;
		[SerializeField] private Slider _mainSlider;
		[SerializeField] private TextMeshProUGUI _mainSliderText;
		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private Image _taskIcon;
		[SerializeField] private Slider _taskProgressor;
		[SerializeField] private TextMeshProUGUI _taskProgressorValueText;
		[SerializeField] private UIButton _claimRewardButton;
		[SerializeField] private float _delayBeforeNextTask = 2f;
		[SerializeField] private MMF_Player _nextTaskActivatedFeedback;
		[SerializeField] private MMF_Player _onTaskCompleteFeedback;
		[SerializeField] private float _yStartAnimation;
		[SerializeField] private float _yEndAnimation;
		[SerializeField] private float _delayBeforClaimButton = 2f;

		protected override void OnAwake()
		{
			base.OnAwake();
			_nextTaskActivatedFeedback?.Initialization();
			_onTaskCompleteFeedback?.Initialization();
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent<bool>(InGameEvents.TaskActivated, OnTaskActivated);
			EventHandler.RegisterEvent(InGameEvents.TaskUpdated, OnTaskUpdated);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<bool>(InGameEvents.TaskActivated, OnTaskActivated);
			EventHandler.UnregisterEvent(InGameEvents.TaskUpdated, OnTaskUpdated);
		}

		private void OnTaskUpdated()
		{
			UpdateInfo();
		}

		private void OnTaskActivated(bool force)
		{
			if (force)
			{
				_panelCanvasGroup.alpha = 1f;
				EventHandler.ExecuteEvent(InGameEvents.NewTaskShown);
			}
			else
			{
				_panelCanvasGroup.alpha = 0f;
				DOVirtual.DelayedCall(_delayBeforeNextTask, () =>
				{
					_panelCanvasGroup.DOFade(1f, .5f);
					_panelCanvasGroup.transform.localScale = Vector3.zero;
					_panelRectTransform.anchoredPosition = new Vector3(_panelRectTransform.anchoredPosition.x, _yStartAnimation);
					_panelRectTransform.DOAnchorPosY(_yEndAnimation, 1f)
						.SetDelay(1f);
					_panelCanvasGroup.transform.DOScale(Vector3.one * 1.5f, .7f)
						.OnComplete(() => _panelCanvasGroup.transform.DOScale(Vector3.one, 1.5f));
					/*_panelCanvasGroup.transform.DOScale(Vector3.one, .5f)
						.SetEase(Ease.OutBack);*/

					EventHandler.ExecuteEvent(InGameEvents.NewTaskShown);
					_nextTaskActivatedFeedback?.PlayFeedbacks();
					UpdateInfo(force);
				});
			}

			UpdateInfo(force);
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			UpdateInfo();
		}

		private void UpdateInfo(bool force = false)
		{
			var tasks = GameplayManager.Instance.LevelTasks;

			var currentTask = tasks.GetCurrentTask();
			if (currentTask == null)
			{
				_mainCanvasGroup.DOFade(0f, 0.5f);
			}
			else
			{
				if (_mainCanvasGroup.alpha < 0.9f)
				{
					_mainCanvasGroup.DOKill();
					_mainCanvasGroup.DOFade(1f, 0.5f);
				}

				var completedTask = tasks.GetCompletedTasksCount();
				var allTasks = tasks.GetTasksCount();
				_mainSlider.value = completedTask / (float)allTasks;
				_mainSliderText.text = $"{completedTask}/{allTasks}";
				
				_descriptionText.text = currentTask.GetDescription();
				var neededProgress = currentTask.TaskEventsCount;
				var currentProgress = currentTask.CurrentTaskEventsCount;
				_taskProgressorValueText.text = $"{currentProgress}/{neededProgress}";
				_taskIcon.sprite = currentTask.TaskIcon;
				var progressValue = Mathf.Clamp01(currentProgress / (float)neededProgress);
				if (_taskProgressor.value > progressValue)
				{
					_taskProgressor.value = 0f;
				}
				else
				{
					_taskProgressor.DOValue(progressValue, .3f)
						.SetEase(Ease.InBack);
				}

				if (currentProgress >= neededProgress)
				{
					_claimRewardButton.transform.localScale = Vector3.zero;
					_claimRewardButton.StopNormalLoopAnimation();
					_claimRewardButton.DOKill();
					_claimRewardButton.transform.DOScale(Vector3.one, 0.7f)
						.OnComplete(() => { _claimRewardButton.StartNormalLoopAnimation(); })
						.SetEase(Ease.OutBack)
						.SetDelay(_delayBeforClaimButton);
					_onTaskCompleteFeedback?.PlayFeedbacks();
				}
				else
				{
					_claimRewardButton.DOKill();
					_claimRewardButton.StopNormalLoopAnimation();
					_claimRewardButton.transform.localScale = Vector3.zero;
				}
			}
		}

		public void ClaimReward()
		{
			_claimRewardButton.StopNormalLoopAnimation();
			_claimRewardButton.transform.DOScale(Vector3.zero, .7f)
				.SetEase(Ease.InExpo);
			_panelCanvasGroup.DOFade(0f, 0.5f);
			EventHandler.ExecuteEvent(InGameEvents.TaskRewardWindowShown);
			UIManager.Instance.ShowView<TaskRewardUi>();
		}
	}
}