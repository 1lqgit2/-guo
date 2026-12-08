using System;
using _Content.InGame.Managers;
using Kit;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Level
{
	public class GoldBagSpawnPoint : MonoBehaviour
	{
		[SerializeField] private GoldBag _goldBagPrefab;
		[SerializeField] private float _timeToCreateBag = 60f;
		[SerializeField] private Vector2Int _minMaxreward = new Vector2Int(10, 15);
		[SerializeField] private bool _drawGizmos;
		private GoldBag _currentBag;
		private bool _activated;
		private float _resurrectionTimer;
		private float _checkTime;
		private bool _needToCreateSquad;

		private void Start()
		{
			_needToCreateSquad = true;
			Activate();
		}

		public void Activate()
		{
			_activated = true;
		}

		public void Deactivate()
		{
			_activated = false;
		}

		private void Update()
		{
			if (!_activated)
				return;

			var deltaTime = TimeManager.Instance.DeltaTime;
			if (_resurrectionTimer > 0)
				_resurrectionTimer -= deltaTime;

			if (Time.time > _checkTime)
			{
				if (!_needToCreateSquad && _currentBag == null)
				{
					_resurrectionTimer = _timeToCreateBag;
					_needToCreateSquad = true;
				}

				if (_needToCreateSquad && _resurrectionTimer <= 0f && _currentBag == null)
				{
					CreateBag();
					_needToCreateSquad = false;
				}

				_checkTime = Time.time + 1f;
			}
		}

		private void CreateBag()
		{
			var reward = Random.Range(_minMaxreward.x, _minMaxreward.y);
			_currentBag = Instantiate(_goldBagPrefab, transform);
			_currentBag.SetCount(reward);
		}

		private void OnDrawGizmos()
		{
			if (_drawGizmos)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawSphere(transform.position, 1f);
			}
		}
	}
}