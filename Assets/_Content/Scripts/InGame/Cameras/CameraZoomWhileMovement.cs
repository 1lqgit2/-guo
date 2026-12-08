using Cinemachine;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class CameraZoomWhileMovement : MonoBehaviour
	{
		[SerializeField] private float _idleZoomValue = 5f;
		[SerializeField] private Vector3 _movementOffset;
		[SerializeField] private AnimationCurve _curve;
		[SerializeField] private float _time;
		private CinemachineVirtualCamera _camera;
		private CinemachineTransposer _transposer;
		private bool _zoomOut;
		private bool _changeMovementProgress;
		private float _changeTimer;
		private Vector3 _startOffset;
		private Vector3 _idleOffset;

		private void Awake()
		{
			_camera = GetComponent<CinemachineVirtualCamera>();
			_transposer = _camera.GetCinemachineComponent<CinemachineTransposer>();
			_idleOffset = _movementOffset + _camera.transform.forward * _idleZoomValue;
			_transposer.m_FollowOffset = _idleOffset;
		}

		private void Update()
		{
			var character = GameplayManager.Instance.CurrentCharacter;
			if (character != null)
			{
				if (!_changeMovementProgress)
				{
					if (character.CharacterMovement.IsMoving && _transposer.m_FollowOffset != _movementOffset)
					{
						_changeMovementProgress = true;
						_zoomOut = true;
						_changeTimer = _time;
						_startOffset = _transposer.m_FollowOffset;
					}
					else if (!character.CharacterMovement.IsMoving && _transposer.m_FollowOffset != _idleOffset)
					{
						_changeMovementProgress = true;
						_zoomOut = false;
						_changeTimer = _time;
						_startOffset = _transposer.m_FollowOffset;
					}
				}
				else
				{
					if (_zoomOut && !character.CharacterMovement.IsMoving)
					{
						_zoomOut = false;
						_changeTimer = _time;
						_startOffset = _transposer.m_FollowOffset;
					}
					else if (!_zoomOut && character.CharacterMovement.IsMoving)
					{
						_zoomOut = true;
						_changeTimer = _time;
						_startOffset = _transposer.m_FollowOffset;
					}
				}
			}

			HandleTransposer();
		}

		private void HandleTransposer()
		{
			if (!_changeMovementProgress)
				return;

			if (_changeTimer > 0f)
			{
				_changeTimer -= TimeManager.Instance.DeltaTime;
				var t = _curve.Evaluate(1f - Mathf.Clamp01(_changeTimer / _time));
				var offset = _transposer.m_FollowOffset;
				if (_zoomOut)
				{
					offset = Vector3.Lerp(_startOffset, _movementOffset, t);
				}
				else
				{
					offset = Vector3.Lerp(_startOffset, _idleOffset, t);
				}
				_transposer.m_FollowOffset = offset;
			}
			else
			{
				if (!_zoomOut)
					_changeMovementProgress = false;
			}
		}
	}
}