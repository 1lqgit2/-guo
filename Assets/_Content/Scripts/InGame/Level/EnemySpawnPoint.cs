using System;
using System.Collections.Generic;
using _Content.InGame.Character.Squads;
using _Content.InGame.Enemies;
using _Content.InGame.Managers;
using Extensions;
using Kit;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Level
{
	public class EnemySpawnPoint : MonoBehaviour
	{
		private enum EnemyLevelType
		{
			Constant,
			DiffFromPlayerLevel,
			ConstantHealthAndDamage
		}

		[SerializeField] private Vector2 _resurrectionTime;
		[SerializeField] private bool _randomPoints;

		[SerializeField] [ShowIf("_randomPoints")]
		private List<Transform> _positions;

		[SerializeField] private EnemyLevelType _levelType;
		[SerializeField] private Vector2Int _squadLevel;

		[SerializeField, ShowIf("_levelType", EnemyLevelType.ConstantHealthAndDamage)]
		private int _health;

		[SerializeField, ShowIf("_levelType", EnemyLevelType.ConstantHealthAndDamage)]
		private int _damage;

		[SerializeField] private List<EnemySquadData> _squadDatas;

		private SquadBase _currentSquad;
		private float _resurrectionTimer;
		private bool _activated;
		private float _checkTime;
		private bool _needToCreateSquad;

		public SquadBase CurrentSquad => _currentSquad;

		private void Start()
		{
			_needToCreateSquad = true;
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
				if (!_needToCreateSquad && _currentSquad == null)
				{
					_resurrectionTimer = Random.Range(_resurrectionTime.x, _resurrectionTime.y);
					_needToCreateSquad = true;
				}

				if (_needToCreateSquad && _resurrectionTimer <= 0f && _currentSquad == null)
				{
					CreateSquad();
					_needToCreateSquad = false;
				}

				_checkTime = Time.time + 1f;
			}
		}

		private void CreateSquad()
		{
			var freeSpawnPosition = transform;
			if (_randomPoints)
				freeSpawnPosition = _positions.GetRandomElement();

			if (freeSpawnPosition == null)
				return;

			var level = Random.Range(_squadLevel.x, _squadLevel.y);
			if (_levelType == EnemyLevelType.DiffFromPlayerLevel)
			{
				var playersLevel = GameplayManager.Instance.GetCurrentPlayersLevel();
				level = Mathf.Clamp(playersLevel + level, 1, int.MaxValue);
			}

			var reward = GameplayManager.Instance.GetEnemyRewardByLevel(level);
			var data = _squadDatas.GetRandomElement();
			var pos = freeSpawnPosition.position;
			var enemySquad = Instantiate(GameplayManager.Instance.EnemySquadPrefab, pos,
				Quaternion.Euler(0f, 180f, 0f));
			enemySquad.transform.position = pos + Vector3.back * enemySquad.GetUnitsDepth(data.UnitsMaxCount);
			enemySquad.Initialize(data, reward, level, true);

			if (!string.IsNullOrEmpty(data.UnitSkinId) && !string.Equals(data.UnitSkinId, "default"))
			{
				enemySquad.SetSkin(data.UnitSkinId);
			}

			if (_levelType == EnemyLevelType.ConstantHealthAndDamage)
				enemySquad.SetConstantHealthAndDamage(_health, _damage);
			_currentSquad = enemySquad;
		}


		private void OnDrawGizmos()
		{
			if (_randomPoints)
			{
				foreach (var position in _positions)
				{
					GizmosExtend.DrawCircleWithHandles(position.position, Vector3.up, Color.red,
						7);
				}
			}
			else
			{
				GizmosExtend.DrawCircleWithHandles(transform.position, Vector3.up, Color.red,
					7);
			}
		}

		public void RecreateSquad()
		{
			_currentSquad.DestroySquad();
			CreateSquad();
		}
	}
}