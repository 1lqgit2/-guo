using Common.UI;
using Doozy.Engine.UI;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class TreasureMaxWarningUi: UIViewWrapper
	{
		[SerializeField] private float _showDuration = 2f;
		private float _timeToHide;


		private void Update()
		{
			if (Time.time >= _timeToHide && _uiView.Visibility == VisibilityState.Visible)
			{
				HideView();
			}
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_timeToHide = Time.time + _showDuration;
		}
	}
}