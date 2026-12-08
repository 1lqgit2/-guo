using System;
using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Squads;
using _Content.InGame.Managers;
using Extensions;
#if UNITY_EDITOR
using Kit;
using UnityEditor;
#endif
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Enemies
{
	public class EnemySpawnOrchestrator : MonoBehaviour
	{
		private enum SpawnType
		{
			Week,
			Medium,
			Strong
		}

		[Serializable]
		private class SpawnInfo
		{
			[SerializeField] private SpawnType _spawnType;
			[SerializeField] private int _squadsCount;
			[SerializeField] private List<EnemySquadData> _squadDatas;

			public SpawnType SpawnType => _spawnType;

			public int SquadsCount => _squadsCount;

			public List<EnemySquadData> SquadDatas => _squadDatas;
		}

		[Serializable]
		private class SpawnPointInfo
		{
			public Transform SpawnPoint;
			public float ResurectionTimer;
		}

		private class EnemySquadSpawnPoint
		{
			public SpawnPointInfo SpawnPointInfo;
			public SpawnType SpawnType;
			public EnemySquad Squad;
		}

		[SerializeField] private List<SpawnInfo> _spawnInfos;
		[SerializeField] private List<SpawnPointInfo> _spawnPoints;
		[SerializeField] private EnemySquad _enemySquadPrefab;
		[Header("Gizmos")] [SerializeField] private bool _drawGizmos;
		[SerializeField] private float _gizmosRadius = 5f;
		private List<EnemySquadSpawnPoint> _enemySquadSpawnPoints = new List<EnemySquadSpawnPoint>();
		private float _checkTime;

		private void Start()
		{
			Initialize();
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			_spawnPoints.ForEach(sp =>
			{
				if (sp.ResurectionTimer > 0) sp.ResurectionTimer -= deltaTime;
			});

			if (Time.time > _checkTime)
			{
				var deletedSquads = _enemySquadSpawnPoints.Where(e => e.Squad == null).ToList();
				if (deletedSquads.Count > 0)
				{
					foreach (var deletedSquad in deletedSquads)
					{
						deletedSquad.SpawnPointInfo.ResurectionTimer = 60f;
					}

					_enemySquadSpawnPoints.RemoveAll(e => e.Squad == null);
				}

				var maxSquadsCount = _spawnInfos.Select(si => si.SquadsCount).Aggregate((c1, c2) => c1 + c2);
				if (_enemySquadSpawnPoints.Count < maxSquadsCount)
				{
					foreach (var spawnInfo in _spawnInfos)
					{
						var squadsCount = _enemySquadSpawnPoints.Count(sp => sp.SpawnType == spawnInfo.SpawnType);
						var countToCreate = spawnInfo.SquadsCount - squadsCount;
						CreateSquads(spawnInfo, countToCreate);
					}
				}

				_checkTime = Time.time + 1f;
			}
		}

		public void Initialize()
		{
			foreach (var spawnInfo in _spawnInfos)
			{
				var squadsCount = spawnInfo.SquadsCount;
				CreateSquads(spawnInfo, squadsCount);
			}
		}

		private void CreateSquads(SpawnInfo spawnInfo, int squadsCount)
		{
			for (int i = 0; i < squadsCount; i++)
			{
				var freeSpawnPosition = _spawnPoints
					.Where(sp => sp.ResurectionTimer <= 0f && _enemySquadSpawnPoints.All(ep => ep.SpawnPointInfo != sp))
					.ToList().GetRandomElement();
				if (freeSpawnPosition == null)
					return;

				var levelDif = GetLevelDifferenceForSpawnType(spawnInfo.SpawnType);
				var level = Mathf.Clamp(GameplayManager.Instance.GetCurrentPlayersLevel() + levelDif, 1, int.MaxValue);
				var reward = GetRewardForSpawnType(spawnInfo.SpawnType);
				var data = spawnInfo.SquadDatas.GetRandomElement();
				var enemySquad = Instantiate(_enemySquadPrefab, freeSpawnPosition.SpawnPoint.position,
					Quaternion.Euler(0f, 180f, 0f));
				enemySquad.Initialize(data, reward, level);
				_enemySquadSpawnPoints.Add(new EnemySquadSpawnPoint()
					{ SpawnPointInfo = freeSpawnPosition, Squad = enemySquad, SpawnType = spawnInfo.SpawnType });
			}
		}

		private int GetLevelDifferenceForSpawnType(SpawnType spawnType)
		{
			var levelDif = 0;
			switch (spawnType)
			{
				case SpawnType.Week:
					levelDif = Random.Range(-8, -4);
					break;
				case SpawnType.Medium:
					levelDif = Random.Range(-4, -1);
					break;
				case SpawnType.Strong:
					levelDif = Random.Range(-1, 2);
					break;
			}

			return levelDif;
		}
		private int GetRewardForSpawnType(SpawnType spawnType)
		{
			var reward = Random.Range(20, 30);
			switch (spawnType)
			{
				case SpawnType.Week:
					reward = Random.Range(20, 30);
					break;
				case SpawnType.Medium:
					reward = Random.Range(50, 80);
					break;
				case SpawnType.Strong:
					reward = Random.Range(100, 150);
					break;
			}

			return reward;
		}

		private int GetMightForSpawnType(SpawnType spawnType)
		{
			var percent = 10;
			switch (spawnType)
			{
				case SpawnType.Week:
					percent = Random.Range(10, 20);
					break;
				case SpawnType.Medium:
					percent = Random.Range(40, 60);
					break;
				case SpawnType.Strong:
					percent = Random.Range(70, 90);
					break;
			}

			var playersMight = GameplayManager.Instance.GetPlayersMaxMight();
			return Mathf.RoundToInt(playersMight * percent / 100f);
		}

		private void OnDrawGizmos()
		{
			if (!_drawGizmos)
				return;
			foreach (var spawnPoint in _spawnPoints)
			{
#if UNITY_EDITOR
				GizmosExtend.DrawCircleWithHandles(spawnPoint.SpawnPoint.position, Vector3.up, Color.red,
					_gizmosRadius);
				/*Handles.color = Color.red;
				Handles.DrawSolidDisc(spawnPoint.SpawnPoint.position, Vector3.up, _gizmosRadius);*/
#endif
			}
		}
	}
}