using Common.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class MessageUi : UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _text;
		[SerializeField] private float _showDuration = 2f;
		private float _timeToHide;
		private string _lastMessage;

		protected override void Update()
		{
			base.Update();
			if (Time.time >= _timeToHide && _uiView.Visibility == VisibilityState.Visible)
			{
				HideView();
			}
		}

		public void SetMessage(string message)
		{
			_lastMessage = message;
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_text.text = _lastMessage;
			_timeToHide = Time.time + _showDuration;
		}
	}
}