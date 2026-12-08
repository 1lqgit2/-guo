using _Content.InGame.Events;
using _Content.InGame.UI.Misc;
using DG.Tweening;
using Opsive.Shared.Events;

namespace _Content.InGame.Managers.Tutorials
{
	public class ClaimQuestRewardTutorial : TutorialEvent
	{
		private Tween _tween;

		protected virtual void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.TaskRewardWindowShown, OnTaskRewardClaimed);
		}

		protected virtual void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.TaskRewardWindowShown, OnTaskRewardClaimed);
		}

		private void OnTaskRewardClaimed()
		{
			if (!_shown)
				return;

			CompleteStage();
			if (_tween != null && _tween.IsActive())
				_tween.Kill();
		}

		public override bool CanShow()
		{
			return true;
		}

		public override void Show()
		{
			_shown = true;
			gameObject.SetActive(true);
			var tutorialUi = UIManager.Instance.GetView<TutorialUi>();
			tutorialUi.ShowHint(StageId);
			_tween = DOVirtual.DelayedCall(2f, () =>
				tutorialUi.ShowView());
		}
	}
}