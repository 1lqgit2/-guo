using UnityEngine;

namespace _Content.InGame.UI.Misc
{
	internal class TutorialHintUi: MonoBehaviour
	{
		[SerializeField] private int _tutorialStageId;
		private RectTransform _rectTransform;

		public int TutorialStageId => _tutorialStageId;
		public RectTransform RectTransform => _rectTransform;

		private void Awake()
		{
			_rectTransform = GetComponent<RectTransform>();
		}
	}
}