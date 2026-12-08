using _Content.InGame.UI.Misc;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Managers.Tutorials
{
	public class TutorialEvent: MonoBehaviour
	{
		[SerializeField] private int _stageId;
		[SerializeField] protected Transform _target;
		protected bool _shown;

		public int StageId => _stageId;
		public bool Shown => _shown;

		private void Awake()
		{
			gameObject.SetActive(false);
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void CompleteStage()
		{
			TutorialManager.Instance.CompleteTutorialStage();
		}

		public virtual bool CanShow()
		{
			return true;
		}

		public virtual void Show()
		{
			_shown = true;
			gameObject.SetActive(true);
		}

		public virtual void Hide()
		{
			_shown = false;
			gameObject.SetActive(false);
			UIManager.Instance.HideView<TutorialUi>();
		}
	}
}