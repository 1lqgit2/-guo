using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Misc
{
	public class LoadingUi: UIViewWrapper
	{
		private float _showTime;

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			_showTime = Time.time;
		}
	}
}