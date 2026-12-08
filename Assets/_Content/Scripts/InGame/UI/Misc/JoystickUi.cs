using Common.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Content.InGame.UI.Misc
{
	public class JoystickUi: UIViewWrapper
	{
		[SerializeField] private Joystick _currentJoystick;

		public Joystick Joystick => _currentJoystick;

		public override void HideView(bool force = false)
		{
			base.HideView(force);
			Joystick.OnPointerUp(new PointerEventData(EventSystem.current));
		}
	}
}