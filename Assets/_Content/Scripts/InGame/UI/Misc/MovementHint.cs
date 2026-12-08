using _Content.InGame.Managers;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Misc
{
	public class MovementHint: UIViewWrapper
	{

		protected override void Update()
		{
			base.Update();
			if (!_shown)
				return;

			if (PlayerInput.Instance.LastInput != Vector3.zero)
			{
				HideView();
			}
		}
	}
}