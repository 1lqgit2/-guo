using System;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.Character
{
	public class CharacterMovementController : MonoBehaviour
	{
		[SerializeField] private LayerMask _obstaclesMask;
		[SerializeField] private bool _useOrientationDirection;
		[SerializeField] private float _maxSpeed;
		[SerializeField] private float _acceleration;
		[SerializeField] private float _deceleration;
		private Vector3 _lastInput;
		[SerializeField] [ReadOnly] private Vector3 _currentVelocity;
		[SerializeField] [ReadOnly] private float _currentSpeed;
		[SerializeField] private MMF_Player _footstepFeedbacks;
		private Vector3 _lastNonZeroInput;
		private Collider[] _obstaclesCheckResult = new Collider[10];

		private CharacterOrientationController _orientationController;
		private CharacterController _characterController;
		private RaycastHit[] _closestPointResult = new RaycastHit[10];
		private bool _footstepFeedbacksIsActive;
		public bool IsMoving => _currentSpeed > 0.01f;

		private void Awake()
		{
			_orientationController = GetComponent<CharacterOrientationController>();
			_characterController = GetComponent<CharacterController>();
			_footstepFeedbacks?.Initialization(gameObject);
		}

		private void FixedUpdate()
		{
			if (_currentVelocity == Vector3.zero)
				return;
			var position = transform.position;
			var dif = _currentVelocity * TimeManager.Instance.FixedDeltaTime;
			_characterController.Move(dif);
			if (!CheckGround(transform.position))
			{
				var closestPointToGround = GetClosestPointToGround(transform.position);
				if (closestPointToGround.HasValue)
				{
					dif = closestPointToGround.Value - transform.position;
					dif.y = 0f;
				}

				_characterController.Move(dif);
				return;
			}

			var fogCenter = GameplayManager.Instance.GetFogCenter();
			var maxMovementRadius = GameplayManager.Instance.GetCurrentMaxMovementRadius();
			if (!CheckMaxMovementRadius(transform.position, fogCenter, maxMovementRadius))
			{
				var dir = transform.position - fogCenter;
				dir.y = 0f;
				dir.Normalize();
				var closestPoint = fogCenter + dir * maxMovementRadius;
				dif = closestPoint - transform.position;
				dif.y = 0f;

				_characterController.Move(dif);

				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(UIManager.Instance.NeedCastleUpgradeMessage);
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}
		}

		private bool CheckMaxMovementRadius(Vector3 currentPosition, Vector3 fogCenter, float maxMovementRadius)
		{
			var dif = currentPosition - fogCenter;
			dif.y = 0f;
			return dif.magnitude <= maxMovementRadius;
		}

		private Vector3? GetClosestPointToGround(Vector3 position)
		{
			Vector3? result = null;
			var foundGround = false;
			var tries = 0;
			var radius = 0.05f;
			while (tries < 20)
			{
				var count = Physics.SphereCastNonAlloc(position + Vector3.up * 0.5f, radius, Vector3.down,
					_closestPointResult, 1.5f, LayersManager.Instance.CharacterGroundMask);
				if (count > 0)
				{
					var closestPointDistance = float.MaxValue;
					for (int i = 0; i < count; i++)
					{
						var col = _closestPointResult[i];
						var point = col.point;
						var distance = Vector3.Distance(position, point);
						if (distance < closestPointDistance)
						{
							closestPointDistance = distance;
							result = point;
						}
					}

					break;
				}

				radius *= 2f;
				tries++;
			}

			return result;
		}

		private bool CheckObstacles(Vector3 position)
		{
			var count = Physics.OverlapSphereNonAlloc(position, 0.1f, _obstaclesCheckResult, _obstaclesMask);
			if (count > 0)
			{
				return true;
			}

			return false;
		}

		private bool CheckGround(Vector3 position)
		{
			var ray = new Ray(position + Vector3.up * 0.3f, Vector3.down);
			if (Physics.SphereCast(ray, 0.1f, 1f, LayersManager.Instance.CharacterGroundMask))
			{
				return true;
			}

			return false;
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;

			if (_lastInput == Vector3.zero)
			{
				if (_currentSpeed > 0f)
				{
					_currentSpeed -= _deceleration * deltaTime;
					if (_currentSpeed < 0f)
						_currentSpeed = 0f;
				}
			}
			else
			{
				if (_currentSpeed < _maxSpeed)
				{
					_currentSpeed += _acceleration * deltaTime;
					if (_currentSpeed > _maxSpeed)
						_currentSpeed = _maxSpeed;
				}
			}

			var direction = _useOrientationDirection ? _orientationController.CurrentDirection : _lastNonZeroInput;
			direction.y = 0f;
			direction.Normalize();
			_currentVelocity = direction * _currentSpeed;

			if (_footstepFeedbacks != null)
			{
				if (_currentSpeed > 0 && !_footstepFeedbacksIsActive)
				{
					_footstepFeedbacksIsActive = true;
					_footstepFeedbacks.PlayFeedbacks();
				}
				else if (_currentSpeed <= 0f && _footstepFeedbacksIsActive)
				{
					_footstepFeedbacksIsActive = false;
					_footstepFeedbacks.StopFeedbacks();
				}
			}
		}

		public void Move(Vector3 direction)
		{
			direction.y = 0f;
			_lastInput = direction.normalized;
			if (_lastInput != Vector3.zero)
				_lastNonZeroInput = _lastInput;
		}

		public void Teleport(Vector3 position, Quaternion rotation)
		{
			transform.position = position;
			transform.rotation = rotation;
			_lastNonZeroInput = Vector3.forward;
			_lastInput = Vector3.zero;
			_currentVelocity = Vector3.zero;
			_currentSpeed = 0f;
		}
	}
}