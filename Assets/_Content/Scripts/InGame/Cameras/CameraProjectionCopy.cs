using UnityEngine;

namespace _Content.InGame.Managers
{
	[RequireComponent(typeof(Camera))]
	public class CameraProjectionCopy : MonoBehaviour
	{
		[SerializeField] private Camera _copyCamera;
		private Camera _camera;

		private void Awake()
		{
			_camera = GetComponent<Camera>();
		}

		private void LateUpdate()
		{
			_camera.fieldOfView = _copyCamera.fieldOfView;
		}
	}
}