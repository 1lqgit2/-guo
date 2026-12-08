using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.UI.Misc;
using DG.Tweening;
using Opsive.Shared.Events;

namespace _Content.InGame.Managers.Tutorials
{
	public class BuildCastleTutorial : TutorialEvent
	{
		private Tween _tween;

		protected virtual void OnEnable()
		{
			EventHandler.RegisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		protected virtual void OnDisable()
		{
			EventHandler.UnregisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void OnEnvironmentBuilt(string envId)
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
			var data = PlayerData.Instance.GetEnvironmentData(1, "castle");
			if (data.Built)
			{
				CompleteStage();
				return;
			}

			_shown = true;
			gameObject.SetActive(true);
			var tutorialUi = UIManager.Instance.GetView<TutorialUi>();
			tutorialUi.ShowHint(StageId);
			if (_target != null)
				tutorialUi.SetTarget(_target);
			_tween = DOVirtual.DelayedCall(1.5f, () =>
				tutorialUi.ShowView());
		}
	}
}