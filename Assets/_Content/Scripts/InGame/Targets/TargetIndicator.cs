using DG.Tweening;
using Shapes;
using UnityEngine;

namespace _Content.InGame.Targets
{
	public class TargetIndicator : MonoBehaviour
	{
		[SerializeField] private Vector3 _indicatorAngles;
		[SerializeField] private Torus _indicator;
		private bool _shown;
		public bool Shown => _shown;

		private void Awake()
		{
			//_indicatorAngles = _indicator.transform.localRotation.eulerAngles;
			_indicator.transform.localScale = Vector3.zero;
		}

		public void ShowIndicator(float startT)
		{
			if (_shown)
				return;

			_indicator.transform.rotation = Quaternion.Euler(_indicatorAngles);
			_indicator.transform.DOScale(Vector3.one, 0.3f)
				.SetEase(Ease.OutBack);

			_indicator.AngRadiansStart = 0f;
			_indicator.AngRadiansEnd = Mathf.Lerp(0f, 360f, startT) * Mathf.Deg2Rad;

			_shown = true;
		}

		public void UpdateIndicator(float t)
		{
			_indicator.AngRadiansEnd = Mathf.Lerp(0f, 360f, t) * Mathf.Deg2Rad;
		}

		public void HideIndicator()
		{
			if (!_shown)
				return;

			_indicator.transform.DOScale(Vector3.zero, 0.3f)
				.SetEase(Ease.InBack);
			_shown = false;
		}
	}
}