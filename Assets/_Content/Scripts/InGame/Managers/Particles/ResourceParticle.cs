using DG.Tweening;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class ResourceParticle : MonoBehaviour
	{
		[SerializeReference] private float _dropTime = 0.5f;
		private ResourceParticleSystemUi _ps;
		private bool _startMoving;
		private Vector3 _dropStart;
		private Transform _destinationEndPoint;
		private float _dropTimer;
		private Camera _camera;
		private float _currentDropTime;

		private string _id;
		public string ID => _id;

		private void Start()
		{
			_camera = Camera.main;
		}

		private void LateUpdate()
		{
			if (_startMoving)
			{
				_dropTimer += Time.deltaTime;
				var t = _dropTimer / _currentDropTime;
				var destination = GetDestinationWorldPoint(_destinationEndPoint);
				transform.position = Vector3.Slerp(_dropStart, destination, t);
				if (t > 1f)
				{
					_dropTimer = 0f;
					_startMoving = false;
					//_ps.ReturnToPool(this);
				}
			}
		}

		public Rect GetScreenCoordinates(RectTransform uiElement)
		{
			var worldCorners = new Vector3[4];
			uiElement.GetWorldCorners(worldCorners);
			var result = new Rect(
				worldCorners[0].x,
				worldCorners[0].y,
				worldCorners[2].x - worldCorners[0].x,
				worldCorners[2].y - worldCorners[0].y);
			return result;
		}

		private Vector3 GetDestinationWorldPoint(Transform destination)
		{
			var rectTransform = destination.GetComponent<RectTransform>();
			if (rectTransform != null)
			{
				var screenCoords = GetScreenCoordinates(rectTransform);
				var ray = _camera.ScreenPointToRay(screenCoords.center);
				if (Physics.Raycast(ray, out var hit, 10000f, LayersManager.Instance.CharacterGroundMask))
				{
					return hit.point - ray.direction * 5f;
				}
			}

			return destination.position;
		}

		public void Initialize(ResourceParticleSystemUi resourceParticleSystemUi, string id)
		{
			_id = id;
			_ps = resourceParticleSystemUi;
		}

		public void FlyToDestination(Vector3 center, Transform destinationPoint, float delay)
		{
			_dropTimer = 0f;
			transform.DOKill();
			_dropStart = center;
			_destinationEndPoint = destinationPoint;
			transform.position = center;
			transform.localScale = Vector3.zero;
			gameObject.SetActive(true);
			DOVirtual.DelayedCall(delay, () =>
			{
				transform.DOScale(Vector3.one * 1.5f, 0.05f);
				_currentDropTime = _dropTime;
				_startMoving = true;
			});
		}

		public void DropAndFly(Vector3 center, Transform destinationPoint, float delay)
		{
			_dropTimer = 0f;
			transform.DOKill();
			_destinationEndPoint = destinationPoint;
			var random = Random.insideUnitSphere;
			random.y = 0f;
			_dropStart = center + random;
			transform.position = center;
			transform.localScale = Vector3.zero;
			gameObject.SetActive(true);
			transform.DOScale(Vector3.one, 0.2f)
				.SetDelay(delay);
			transform.DOJump(_dropStart, 2f, 1, 0.45f)
				.SetDelay(delay)
				.OnComplete(() =>
				{
					_currentDropTime = _dropTime;
					_startMoving = true;
				});
		}
	}
}