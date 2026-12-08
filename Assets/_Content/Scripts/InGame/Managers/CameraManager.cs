using System;
using Base;
using Cinemachine;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class CameraManager : Singleton<CameraManager>
	{
		[SerializeField] private int _activationPriority = 11;
		[SerializeField] private CinemachineVirtualCamera _movementCamera;
		[SerializeField] private CinemachineVirtualCamera _interactionCamera;
		[SerializeField] private CinemachineVirtualCamera _deathCamera;
		[SerializeField] private CinemachineVirtualCamera _castleUpgradeCamera;
		private Camera _camera;

		private void Start()
		{
			SetCamera();
		}

		private void SetCamera()
		{
			if (_camera == null)
				_camera = Camera.main;
		}

		public void SetMovementCamera()
		{
			_interactionCamera.Priority = 0;
			_deathCamera.Priority = 0;
			_castleUpgradeCamera.Priority = 0;
			_movementCamera.Priority = _activationPriority;
		}

		public void SetDeathCamera()
		{
			_movementCamera.Priority = 0;
			_interactionCamera.Priority = 0;
			_castleUpgradeCamera.Priority = 0;
			_deathCamera.Priority = _activationPriority;
		}

		public void SetCastleUpgradeCamera()
		{
			_movementCamera.Priority = 0;
			_interactionCamera.Priority = 0;
			_castleUpgradeCamera.Priority = _activationPriority;
			_deathCamera.Priority = 0;
		}
		public void SetInteractionCamera()
		{
			_movementCamera.Priority = 0;
			_interactionCamera.Priority = _activationPriority;
			_castleUpgradeCamera.Priority = 0;
			_deathCamera.Priority = 0;
		}

		public Vector3 GetViewPortPosition(Vector3 position)
		{
			SetCamera();
			return _camera.WorldToViewportPoint(position);
		}
	}
}