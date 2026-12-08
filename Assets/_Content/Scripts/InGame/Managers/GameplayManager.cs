using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Appmetricas;
using _Content.InGame.Character;
using _Content.InGame.Character.Abilities;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Enemies;
using _Content.InGame.Events;
using _Content.InGame.Level;
using _Content.InGame.Managers.Tutorials;
using _Content.InGame.UI.Character;
using _Content.InGame.UI.Level;
using _Content.InGame.UI.Misc;
using Base;
using DG.Tweening;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using Opsive.Shared.Events;
using Pathfinding;
using UnityEngine;
using UnityEngine.Profiling;

namespace _Content.InGame.Managers
{
	public class GameplayManager : Singleton<GameplayManager>
	{
		[SerializeField] [Expandable] private EnemySquadBalance _enemySquadBalance;
		[SerializeField] private float _battleTime = 6f;
		[SerializeField] private int _treasureToCoinsRatio = 10;
		[SerializeField] private MMF_Player _battleWinFeedback;
		[SerializeField] private MMF_Player _battleStartFeedback;
		[SerializeField] private DropObject _dropPrefab;

		//[SerializeField] private Vector2Int _minMaxDropAmount;
		[SerializeField] private Vector2 _rewardRandomRange;
		[SerializeField] private EnemySquad _enemySquadPrefab;
		[Header("Settings")] [SerializeField] private List<UnitBase> _playerUnitsPrefabs;
		[SerializeField] private List<Unit> _enemyUnitsPrefabs;
		[SerializeField] private List<AbilityBase> _abilityPrefabs;

		public enum GameState
		{
			PlayerMoving,
			Battle
		}

		[SerializeField] [ReadOnly] private GameState _gameState;
		private Character.Character _currentCharacter;
		private Battle _currentBattle;
		private Level.Castle _currentCastle;
		private Collider[] _reachableResults = new Collider[10];
		private LevelTasks.LevelTasks _levelTasks;
		private Transform _revivePosition;
		private Transform _revivePositionAtFirstStart;

		public List<AbilityBase> AbilityPrefabs => _abilityPrefabs;
		public List<UnitBase> PlayerUnitsPrefabs => _playerUnitsPrefabs;
		public bool PlayerInputEnabled { get; set; }
		public List<Unit> EnemyUnitsPrefabs => _enemyUnitsPrefabs;
		public EnemySquad EnemySquadPrefab => _enemySquadPrefab;
		public int CountryId => 1;

		public GameState CurrentGameState => _gameState;

		public Character.Character CurrentCharacter => _currentCharacter;

		public LevelTasks.LevelTasks LevelTasks => _levelTasks;

		public Transform RevivePosition => _revivePosition;


		protected override void OnAwake()
		{
			base.OnAwake();
			_battleWinFeedback?.Initialization(gameObject);
			_battleStartFeedback?.Initialization(gameObject);
			_currentCharacter = FindObjectOfType<Character.Character>();
		}

		private void OnEnable()
		{
			//EventHandler.RegisterEvent<Enemy>(InGameEvents.BattleStarting, TryStartBattle);
			EventHandler.RegisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
			EventHandler.RegisterEvent(InGameEvents.LeaveBattle, OnLeaveBattle);
			EventHandler.RegisterEvent(InGameEvents.BattleFailed, OnBattleFailed);
			EventHandler.RegisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void OnDisable()
		{
			//EventHandler.UnregisterEvent<Enemy>(InGameEvents.BattleStarting, TryStartBattle);
			EventHandler.UnregisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
			EventHandler.UnregisterEvent(InGameEvents.LeaveBattle, OnLeaveBattle);
			EventHandler.UnregisterEvent(InGameEvents.BattleFailed, OnBattleFailed);
			EventHandler.UnregisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void OnEnvironmentBuilt(string buildingId)
		{
			AstarPath.active.Scan();
		}


		public void InitializeLevel()
		{
			Profiler.BeginSample("Initialize Level");
			CameraManager.Instance.SetMovementCamera();
			UIManager.Instance.ShowView<JoystickUi>();
			UIManager.Instance.ShowView<CharacterInventoryUi>();
			UIManager.Instance.ShowView<CheatsUi>();
			UIManager.Instance.ShowView<CharacterAbilityTimersUi>();
			UIManager.Instance.ShowView<CharacterAbilityButtonsUi>();
			UIManager.Instance.ShowView<CheatsUi>();
			UIManager.Instance.ShowView<SettingsButton>();

			Profiler.BeginSample("Initialize Level");
			_currentCastle = FindObjectOfType<Level.Castle>();
			_levelTasks = FindObjectOfType<LevelTasks.LevelTasks>();

			if (_levelTasks != null)
				_levelTasks.Initialize();
			_revivePosition = GameObject.FindWithTag("PlayerRevivePosition")?.transform;
			_revivePositionAtFirstStart = GameObject.FindWithTag("PlayerRevivePositionAtFirstStart")?.transform;
			if (!PlayerData.Instance.TaskData.Any(t => t.RewardGathered))
			{
				if (_revivePositionAtFirstStart != null)
					_currentCharacter.Teleport(_revivePositionAtFirstStart.position, Quaternion.identity);
			}
			else
			{
				if (_revivePosition != null)
					_currentCharacter.Teleport(_revivePosition.position, Quaternion.identity);
			}

			Profiler.EndSample();
			UIManager.Instance.ShowView<TasksUi>();
			UIManager.Instance.ShowView<TasksMarkersUi>();
			UIManager.Instance.ShowView<MovementHint>();
			Profiler.BeginSample("Scan Astar");
			AstarPath.active.Scan();
			EventHandler.ExecuteEvent(InGameEvents.LevelInitialized);
			TutorialManager.Instance.StartTutorial();
			Profiler.EndSample();
			Profiler.EndSample();
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			if (_gameState == GameState.Battle && _currentBattle != null)
			{
				_currentBattle.UpdateBattle(deltaTime);
				if (_currentBattle.Win)
				{
					EventHandler.ExecuteEvent(InGameEvents.BattleWon, _currentBattle.EnemyLevels.FirstOrDefault(),
						_currentBattle.EnemyUnitIds.FirstOrDefault());
				}
				else if (_currentBattle.Lose)
				{
					EventHandler.ExecuteEvent(InGameEvents.BattleFailed);
				}
			}
		}

		private void OnLeaveBattle()
		{
			CameraManager.Instance.SetMovementCamera();
			_currentCharacter.StopBattle();
			_currentBattle.FinishBattle();
			_currentBattle = null;
			_gameState = GameState.PlayerMoving;
			EventHandler.ExecuteEvent(InGameEvents.BattleFinished);
		}

		private void TryStartBattle(Unit enemy)
		{
			if (_currentBattle == null)
			{
				_currentCharacter.StartBattle(enemy);
				var playerUnits = _currentCharacter.GetCurrentSquadUnits();
				var enemyUnits = new List<Unit>() { enemy };
				var direction = _currentCharacter.transform.position - enemy.transform.position;
				if (enemy.Squad != null)
				{
					enemyUnits = enemy.Squad.GetUnits();
					direction = _currentCharacter.transform.position - enemy.Squad.transform.position;
				}

				direction.y = 0f;
				direction.Normalize();

				enemyUnits.ForEach(e => e.StartBattle(direction));

				enemy.Squad.StartBattle(direction);
				var playerMight = _currentCharacter.GetComponent<Might>();
				var enemyMight = enemy.Squad.GetComponent<Might>();
				var isConstantValues = ((EnemySquad)enemy.Squad).ConstantValues;
				if (!isConstantValues && enemyMight.CurrentMight == enemyMight.MaxMight)
				{
					var might = GetEnemyMightByLevel(enemy.Squad.GetSquadsLevel());
					enemyMight.SetMaxValue(might);
					enemyMight.SetValue(might);
				}

				_currentBattle = CreateBattle(
					playerMight,
					enemyMight,
					enemy.Squad,
					_currentCharacter.GetCurrentSquadsToBattle());
				_currentBattle.StartBattle(0f);
				_gameState = GameState.Battle;
				_battleStartFeedback?.PlayFeedbacks();
				EventHandler.ExecuteEvent(InGameEvents.BattleStarted);
			}
		}

		private Battle CreateBattle(Might playerMight, Might enemyMight, SquadBase enemies, List<SquadBase> playerUnits)
		{
			var battle = new Battle(
				new List<Might>() { playerMight },
				new List<Might>() { enemyMight },
				new List<SquadBase>() { enemies },
				playerUnits);
			return battle;
		}

		private void OnBattleFailed()
		{
			CameraManager.Instance.SetDeathCamera();
			_currentCharacter.StopBattle();
			_currentBattle.FinishBattle();
			_currentCharacter.OnBattleFailed();
			DisablePlayerInput();
			UIManager.Instance.ShowView<BattleFailedUi>();

			_currentBattle = null;
			_gameState = GameState.PlayerMoving;
			EventHandler.ExecuteEvent(InGameEvents.BattleFinished);
		}

		private void OnBattleWon(int level, string unitId)
		{
			CameraManager.Instance.SetMovementCamera();
			_currentCharacter.StopBattle();
			_currentBattle.FinishBattle();

			var pos = _currentBattle.EnemiesCenter + Vector3.up * 1f;
			if (_battleWinFeedback != null)
			{
				_battleWinFeedback.transform.position = pos;
				_battleWinFeedback.PlayFeedbacks();
			}

			_currentBattle = null;
			_gameState = GameState.PlayerMoving;
			EventHandler.ExecuteEvent(InGameEvents.BattleFinished);
		}

		public void DropTreasures(Vector3 centerPosition, int amount = 0)
		{
			var count = 1;
			/*if (amount == 0)
				amount = Random.Range(_minMaxDropAmount.x, _minMaxDropAmount.y);*/

			var rotation = Quaternion.Euler(0f, 180f, 0f);
			var amountPerChest = Mathf.RoundToInt(amount / (float)count);
			var restAmount = amount;
			for (int i = 0; i < count; i++)
			{
				var position = centerPosition;
				var tries = 0;
				while (tries < 100)
				{
					var randomDir = Random.insideUnitSphere;
					randomDir.y = 0;
					randomDir.Normalize();

					var newPosition = centerPosition +
					                  randomDir * Random.Range(_rewardRandomRange.x, _rewardRandomRange.y);
					if (IsPositionReachableByPlayer(newPosition))
					{
						position = newPosition;
						break;
					}

					tries++;
				}

				var pos = position;
				var drop = Instantiate(_dropPrefab, centerPosition, rotation);
				var currentAmount = i == count - 1 ? restAmount : amountPerChest;
				drop.Drop(currentAmount, centerPosition, pos);
				restAmount -= amountPerChest;
			}
		}

		private bool IsPositionReachableByPlayer(Vector3 position)
		{
			var fogCenter = GetFogCenter();
			var maxMovementRadius = GetCurrentMaxMovementRadius();
			if ((position - fogCenter).magnitude > maxMovementRadius * 0.95f)
				return false;

			var count = Physics.OverlapSphereNonAlloc(position,
				0.2f,
				_reachableResults,
				LayersManager.Instance.CheckReachablePositionMask);
			if (count < 0)
				return false;
			for (int i = 0; i < count; i++)
			{
				var col = _reachableResults[i];
				if (!LayersManager.Instance.CharacterGroundMask.Contains(col.gameObject.layer))
					return false;
			}

			return true;
		}

		public void OnAggroRange(EnemySquad enemySquad)
		{
			TryStartBattle(enemySquad.GetUnits().FirstOrDefault(u => u != null));
		}

		public int ConvertTreasureToMoney(int chestCount)
		{
			return chestCount * _treasureToCoinsRatio;
		}

		public void EnablePlayerInput()
		{
			UIManager.Instance.ShowView<JoystickUi>();
			PlayerInputEnabled = true;
		}

		public void DisablePlayerInput()
		{
			PlayerInputEnabled = false;
			UIManager.Instance.HideView<JoystickUi>();
		}

		public void TeleportPlayerToCastleWithHeal()
		{
			CameraManager.Instance.SetMovementCamera();
			UIManager.Instance.HideView<BattleFailedUi>();
			_currentCharacter.RestoreMight(true);
			EnablePlayerInput();
		}

		public int GetPlayersMaxMight()
		{
			var might = _currentCharacter.GetComponent<Might>();
			return might.MaxMight;
		}

		public int GetCurrentMaxTreasuresCount()
		{
			return _currentCharacter.GetMaxTreasureCount();
		}

		public int GetEnemyRewardByLevel(int squadLevel)
		{
			return _enemySquadBalance.GetRewardForEntitySquad(squadLevel);
		}

		public int GetEnemyBaseDamageByLevel(int squadLevel)
		{
			var playerLevel = GetCurrentPlayersLevel();
			var playerMaxMight = _currentCharacter.GetCurrentMaxMight();
			var dif = squadLevel - playerLevel;
			var ratio = _enemySquadBalance.GetDamageRatio(dif);

			var mightToRemove = playerMaxMight * ratio;
			return Mathf.RoundToInt(mightToRemove / _battleTime);
		}

		public int GetEnemyMightByLevel(int squadLevel)
		{
			var playerLevel = GetCurrentPlayersLevel();
			var playerDps = _currentCharacter.GetCurrentDps();
			var migth = playerDps * _battleTime;

			var dif = squadLevel - playerLevel;
			var ratio = _enemySquadBalance.GetMightRatio(dif);

			return Mathf.RoundToInt(ratio * migth);
		}

		public int GetCurrentPlayersLevel()
		{
			return PlayerData.Instance.PlayersLevel;
		}

		public void AddPlayerExperience(int exp)
		{
			var newExp = PlayerData.Instance.PlayerExperience + exp;
			var balance = BalanceManager.Instance.GetPlayersLevelInfo(PlayerData.Instance.PlayersLevel);

			var neededExp = balance.ExpToEarnNextLevel;
			if (neededExp == 0)
				return;

			var squadLevelInfo = PlayerData.Instance.GetSquadLevels(1);
			if (newExp >= neededExp)
			{
				var tries = 0;
				while (tries < 100)
				{
					if (neededExp == 0 || newExp < neededExp)
						break;

					newExp -= neededExp;
					PlayerData.Instance.PlayersLevel++;
					AppMetricaEvents.PlayerLevelUp(PlayerData.Instance.PlayersLevel, squadLevelInfo.HealthLevel,
						squadLevelInfo.DamageLevel, squadLevelInfo.CrowdLevel, squadLevelInfo.ArmorLevel);
					balance = BalanceManager.Instance.GetPlayersLevelInfo(PlayerData.Instance.PlayersLevel);
					neededExp = balance.ExpToEarnNextLevel;
					tries++;
				}

				EventHandler.ExecuteEvent(InGameEvents.PlayerLevelChanged);
				DOVirtual.DelayedCall(0.8f, () => UIManager.Instance.ShowView<PlayerLevelUpRewardUi>());
			}

			PlayerData.Instance.PlayerExperience = newExp;
			EventHandler.ExecuteEvent(InGameEvents.PlayerExperienceChanged);
		}

		public Vector3 GetFogCenter()
		{
			return _currentCastle.GetFogCenter();
		}

		public float GetCurrentMaxMovementRadius()
		{
			return _currentCastle.GetCurrentMovementRadius();
		}

		public List<Unit> GetEnemyUnitsInBattle()
		{
			if (_currentBattle == null)
				return new List<Unit>();

			return _currentBattle.GetEnemies();
		}

		public void RecreateEnemiesSquadWithHalfMight()
		{
			var enemySpawnPoints = FindObjectsOfType<EnemySpawnPoint>();
			foreach (var enemySpawnPoint in enemySpawnPoints)
			{
				if (enemySpawnPoint.CurrentSquad != null)
				{
					var squad = enemySpawnPoint.CurrentSquad;
					if (squad.Might.CurrentMight != squad.Might.MaxMight)
					{
						enemySpawnPoint.RecreateSquad();
					}
				}
			}
		}
	}
}