using System;
using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Character
{
	[Serializable]
	public class Battle
	{
		private class UnitPerMight
		{
			public float MightToDeath;

			public UnitPerMight(float mightToDeath)
			{
				MightToDeath = mightToDeath;
			}
		}

		private class SquadInfo
		{
			public SquadBase Squad;
			public bool AttackStarted;
			public float Timer;

			public SquadInfo(SquadBase squad)
			{
				Squad = squad;
				AttackStarted = false;
				Timer = 0f;
			}
		}

		private class BattleEntity
		{
			public Unit Unit;
			public Unit Enemy;
			public SquadInfo PlayerSquad;
			public SquadInfo EnemySquad;
		}

		private List<BattleEntity> _battleEntities = new List<BattleEntity>();
		private List<Might> _playersMights;
		private List<Might> _enemiesMights;
		private List<SquadInfo> _playersSquads;
		private List<SquadInfo> _enemySquads;
		private readonly Vector3 _enemiesCenter;
		private readonly List<int> _enemyLevels;
		private readonly List<string> _enemyUnitIds;

		public List<int> EnemyLevels => _enemyLevels;
		public List<string> EnemyUnitIds => _enemyUnitIds;
		public bool Win { get; private set; }
		public bool Lose { get; private set; }
		public Vector3 EnemiesCenter => _enemiesCenter;

		public Battle(
			List<Might> playersMight,
			List<Might> enemiesMight,
			List<SquadBase> enemies,
			List<SquadBase> playerSquads)
		{
			_playersMights = new List<Might>();
			_playersMights.AddRange(playersMight);
			_enemiesMights = new List<Might>();
			_enemiesMights.AddRange(enemiesMight);

			_playersSquads = new List<SquadInfo>();
			_enemySquads = new List<SquadInfo>();

			_enemySquads.AddRange(enemies.Select(s =>
				new SquadInfo(s)));
			_playersSquads.AddRange(playerSquads.Select(s => new SquadInfo(s)));

			_enemiesCenter = _enemiesMights.FirstOrDefault().transform.position;

			_enemyLevels = _enemySquads.Select(s => s.Squad.GetSquadsLevel()).ToList();
			_enemyUnitIds = enemies.Select(s => s.GetUnits().FirstOrDefault()?.UnitId ?? "").ToList();

			for (int i = 0; i < _enemiesMights.Count; i++)
			{
				var might = _enemiesMights[i];
				Debug.Log($"BattleBegins: EnemyMight{i + 1} - {might.MaxMight}");
			}

			for (int i = 0; i < _enemySquads.Count; i++)
			{
				var enemySquad = _enemySquads[i];
				Debug.Log($"BattleBegins: EnemyDamage{i + 1} - {enemySquad.Squad.GetSquadsDamage()}");
			}

			for (int i = 0; i < _playersMights.Count; i++)
			{
				var might = _playersMights[i];
				Debug.Log($"BattleBegins: PlayerMight{i + 1} - {might.MaxMight}");
			}

			for (int i = 0; i < _playersSquads.Count; i++)
			{
				var playersSquad = _playersSquads[i];
				Debug.Log($"BattleBegins: PlayerDamage{i + 1} - {playersSquad.Squad.GetSquadsDamage()}");
			}
		}

		public void StartBattle(float delayBeforeBattleBegins)
		{
		}

		public void UpdateBattle(float deltaTime)
		{
			if (Win || Lose)
				return;

			if (_enemiesMights.All(m => m == null || m.CurrentMight <= 0) && !Win)
			{
				_playersMights.ForEach(m => m.RaiseChangeEvent());
				_enemiesMights.ForEach(m => m.RaiseChangeEvent());
				Win = true;
				return;
			}

			if (_playersMights.All(m => m == null || m.CurrentMight <= 0) && !Lose)
			{
				_playersMights.ForEach(m => m.RaiseChangeEvent());
				_enemiesMights.ForEach(m => m.RaiseChangeEvent());
				Lose = true;
				return;
			}

			foreach (var playersSquad in _playersSquads)
			{
				if (!playersSquad.AttackStarted)
					continue;

				if (playersSquad.Timer > 0.25f)
				{
					var damage = Mathf.CeilToInt(playersSquad.Squad.GetSquadsDamage() / 4f);
					_enemiesMights.ForEach(m => m.Damage(Vector3.zero, damage, true));
					playersSquad.Timer -= 0.25f;
				}

				playersSquad.Timer += deltaTime;
			}

			if (_enemiesMights.All(m => m.CurrentMight == 0))
				return;

			foreach (var enemySquad in _enemySquads)
			{
				if (!enemySquad.AttackStarted)
					continue;

				if (enemySquad.Timer > 0.25f)
				{
					var damage = Mathf.CeilToInt(enemySquad.Squad.GetSquadsDamage() / 4f);
					_playersMights.ForEach(m => m.Damage(Vector3.zero, damage, true));
					enemySquad.Timer -= 0.25f;
				}

				enemySquad.Timer += deltaTime;
			}

			_battleEntities.RemoveAll(u => u.Unit == null || u.Enemy == null || u.Enemy.IsDead || u.Unit.IsDead);

			HandleUnits();
		}

		private void HandleUnits()
		{
			foreach (var playerSquad in _playersSquads)
			{
				var units = playerSquad.Squad.GetUnits();
				foreach (var unit in units)
				{
					if (unit == null || unit.IsDead)
						continue;

					if (unit.IsAttacking())
						continue;

					var battleEntity = _battleEntities.FirstOrDefault(be => be.Unit == unit);
					if (battleEntity == null)
					{
						var enemies = _enemySquads
							.Where(s => s.Squad != null)
							.SelectMany(es => es.Squad.GetUnits())
							.Where(u => u != null && !u.IsDead);

						var freeEnemies = enemies.OrderBy(e => _battleEntities.Count(be => be.Enemy == e))
							.ThenBy(e => Vector3.Distance(e.transform.position, unit.transform.position)).ToList();
						if (freeEnemies.Count > 0)
						{
							var enemy = freeEnemies[0];
							var enemySquad = _enemySquads.FirstOrDefault(es => es.Squad.GetUnits().Contains(enemy));
							battleEntity = new BattleEntity()
								{ Unit = unit, Enemy = enemy, PlayerSquad = playerSquad, EnemySquad = enemySquad };
							_battleEntities.Add(battleEntity);
						}
					}
				}
			}

			foreach (var enemySquad in _enemySquads)
			{
				var units = enemySquad.Squad.GetUnits();
				foreach (var enemy in units)
				{
					if (enemy == null || enemy.IsDead)
						continue;
					if (enemy.IsAttacking())
						continue;

					if (_battleEntities.All(be => be.Enemy != enemy))
					{
						var playerUnits = _playersSquads
							.Where(s => s.Squad != null)
							.SelectMany(es => es.Squad.GetUnits())
							.Where(u => u != null && !u.IsDead);

						var freePlayerUnit = playerUnits.OrderBy(u => _battleEntities.Count(be => be.Unit == u))
							.ThenBy(u => Vector3.Distance(u.transform.position, enemy.transform.position)).ToList();

						if (freePlayerUnit.Count > 0)
						{
							var playerUnit = freePlayerUnit[0];
							var playerSquad =
								_playersSquads.FirstOrDefault(es => es.Squad.GetUnits().Contains(playerUnit));
							_battleEntities.Add(new BattleEntity()
							{
								Unit = playerUnit, Enemy = enemy, PlayerSquad = playerSquad, EnemySquad = enemySquad
							});
						}
					}
				}
			}

			foreach (var battleEntity in _battleEntities)
			{
				var playerUnit = battleEntity.Unit;
				var enemy = battleEntity.Enemy;

				var dir = enemy.GetNearestPosition(playerUnit.transform.position) - playerUnit.transform.position;
				var distance = dir.magnitude;
				dir.y = 0f;
				dir.Normalize();

				if (!playerUnit.IsAttacking() && distance <= playerUnit.GetAttackRange())
				{
					playerUnit.Attack(enemy.transform, -1);
					if (!battleEntity.PlayerSquad.AttackStarted)
					{
						battleEntity.PlayerSquad.AttackStarted = true;
					}

					EventHandler.ExecuteEvent(InGameEvents.SquadUnitAttack, battleEntity.PlayerSquad.Squad.SquadId,
						battleEntity.Enemy.transform.position + battleEntity.Enemy.GetDamageUiOffset());
				}
				else if (!playerUnit.IsAttacking() && distance > playerUnit.GetAttackRange())
				{
					var playerUnitPosition = enemy.transform.position;
					playerUnit.SetDestinationPoint(playerUnitPosition);
				}

				if (!enemy.IsAttacking() && distance <= enemy.GetAttackRange() && enemy.CanAttack())
				{
					enemy.Attack(playerUnit.transform, -1);
					_playersMights.ForEach(m => m.RaiseChangeEvent());
					_enemiesMights.ForEach(m => m.RaiseChangeEvent());

					if (!battleEntity.EnemySquad.AttackStarted)
					{
						battleEntity.EnemySquad.AttackStarted = true;
					}
				}
				else if (playerUnit.IsAttacking())
				{
					_playersMights.ForEach(m => m.RaiseChangeEvent());
					_enemiesMights.ForEach(m => m.RaiseChangeEvent());
					/*var enemyPosition = playerUnit.transform.position;
					enemy.SetDestinationPoint(enemyPosition);*/
				}
			}
		}

		public List<Unit> GetEnemies()
		{
			return _enemySquads.Where(s => s.Squad != null)
				.SelectMany(s => s.Squad.GetUnits())
				.Where(u => u != null && !u.IsDead)
				.ToList();
		}

		public void FinishBattle()
		{
			foreach (var enemySquad in _enemySquads)
			{
				if (enemySquad != null && enemySquad.Squad != null)
				{
					enemySquad.Squad.FinishBattle();
				}
			}

			_playersMights.Clear();
			_enemiesMights.Clear();
			_playersSquads.Clear();
			_enemySquads.Clear();
		}
	}
}