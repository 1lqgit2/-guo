using _Content.InGame.Managers;
using _Content.InGame.UI.Misc;
using Base;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class PlayerInput: Singleton<PlayerInput>
	{
		private JoystickUi _currentJoystick;
		private Vector3 _lastInput;
		private Vector3 _lastNonZeroInput;

		public Vector3 LastInput => _lastInput;
		public Vector3 LastNonZeroInput => _lastNonZeroInput;
		private void OnEnable()
		{
			_currentJoystick = UIManager.Instance.GetView<JoystickUi>();
		}

		private void OnDisable()
		{
			_currentJoystick = null;
		}

		private void Update()
		{
			if (_currentJoystick != null)
			{
				_lastInput = new Vector3(_currentJoystick.Joystick.Direction.x, 0f,
					_currentJoystick.Joystick.Direction.y);
				if (_lastInput != Vector3.zero)
				{
					_lastNonZeroInput = _lastInput;
				}
			}
		}
	}
}