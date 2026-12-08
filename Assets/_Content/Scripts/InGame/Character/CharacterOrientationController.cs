using _Content.InGame.Managers;
using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.Character
{
	public class CharacterOrientationController : MonoBehaviour
	{
		[SerializeField] private Transform _rootTransform;
		[SerializeField] private float _rotationSpeed;
		[SerializeField] [ReadOnly] private Vector3 _currentForwardDirection;
		[SerializeField] [ReadOnly] private Vector3 _desiredForward;
		public Vector3 CurrentDirection => _currentForwardDirection;

		private void Awake()
		{
			_currentForwardDirection = _rootTransform.forward;
			_desiredForward = _currentForwardDirection;
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;

			var angle = Vector3.SignedAngle(_currentForwardDirection, _desiredForward, Vector3.up);
			var absAngle = Mathf.Abs(angle);
			if (absAngle > 0.001f)
			{
				var delta = _rotationSpeed * deltaTime;
				if (delta > absAngle)
					delta = absAngle;
				_currentForwardDirection =
					Quaternion.Euler(0f, Mathf.Sign(angle) * delta, 0f) * _currentForwardDirection;
			}

			_rootTransform.forward = _currentForwardDirection;
		}

		public void SetForwardVector(Vector3 forwardDirection, bool force = false)
		{
			if (forwardDirection == Vector3.zero)
				return;

			forwardDirection.y = 0f;
			forwardDirection.Normalize();

			if (force)
			{
				_currentForwardDirection = forwardDirection;
				_desiredForward = forwardDirection;
			}
			else
			{
				_desiredForward = forwardDirection;
			}
		}
	}
}