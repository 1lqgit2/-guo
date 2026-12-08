using _Content.InGame.Events;
using _Content.InGame.UI.Misc;
using Opsive.Shared.Events;

namespace _Content.InGame.Managers.Tutorials
{
	public class DestroyEnemySquadTutorial: TutorialEvent
	{
		protected virtual void OnEnable()
		{
			EventHandler.RegisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
		}

		protected virtual void OnDisable()
		{
			EventHandler.UnregisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
		}

		private void OnBattleWon(int level, string unitId)
		{
			if (!_shown)
				return;
			
			CompleteStage();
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
			if (_target != null)
				tutorialUi.SetTarget(_target);
			tutorialUi.ShowView();
		}
	}
}