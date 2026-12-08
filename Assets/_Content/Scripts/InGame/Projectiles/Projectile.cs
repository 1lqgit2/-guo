using _Content.InGame.Damagables;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame
{
	public class Projectile : MonoBehaviour
	{
		[SerializeField] private Transform _bodyTransform;
		[SerializeField] private bool _raycastDestinationPoint;
		[SerializeField] private Vector2 _jumpHeight = new Vector2(0.5f, 1f);
		[SerializeField] private Vector2 _minMaxMovementDuration = new Vector2(0.3f, 0.6f);
		[SerializeField] private float _magnitudeToMaxParameters = 10f;
		[SerializeField] private AnimationCurve _movementCurve;
		[SerializeField] private MMF_Player _projectileDestroyFeedback;
		[SerializeField] private bool _destroyOnFinish;

		private int _damage;
		private bool _shooted;
		private LayerMask _hitMask;
		private Collider[] _hitResult = new Collider[1];


		private void Awake()
		{
			_projectileDestroyFeedback?.Initialization();
		}

		public void ShootProjectile(int damage, Vector3 destination, LayerMask hitMask)
		{
			if (_shooted)
				return;

			_damage = damage;
			_hitMask = hitMask;
			var destinationPoint = destination;
			if (_raycastDestinationPoint && Physics.Linecast(transform.position, destination, out var hit, hitMask))
			{
				destinationPoint = hit.point;
			}

			var dif = destination - transform.position;
			_bodyTransform.forward = dif.normalized;
			var t = Mathf.Clamp01(dif.magnitude / _magnitudeToMaxParameters);
			var jumpHeight = Mathf.Lerp(_jumpHeight.x, _jumpHeight.y, t);
			var duration = Mathf.Lerp(_minMaxMovementDuration.x, _minMaxMovementDuration.y, t);
			transform.DOJump(destinationPoint, jumpHeight, 1, duration)
				.SetEase(_movementCurve)
				.OnComplete(() => OnMoveCompleted());

			_shooted = true;
		}

		private void OnMoveCompleted()
		{
			var count = Physics.OverlapSphereNonAlloc(transform.position, 0.1f, _hitResult, _hitMask);
			if (count > 0)
			{
				var col = _hitResult[0];
				var damagable = col.GetComponent<Damagable>() ?? col.GetComponentInParent<Damagable>();
				if (damagable != null)
				{
					damagable.Damage(Vector3.zero, _damage);
				}
			}

			DestroyProjectile();
		}

		private void DestroyProjectile()
		{
			_projectileDestroyFeedback?.PlayFeedbacks();
			if (_destroyOnFinish)
			{
				Destroy(gameObject);
			}
		}
	}
}