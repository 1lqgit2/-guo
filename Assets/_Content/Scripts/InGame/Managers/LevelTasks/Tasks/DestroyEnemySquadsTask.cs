using System;
using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Squads;
using _Content.InGame.Enemies;
using _Content.InGame.Events;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class DestroyEnemySquadsTask : TaskBase
	{
		[SerializeField] private int _squadsCountToDestroy;
		[SerializeField] private string _description;
		[SerializeField] private bool _hasLevelRestrictions;

		[SerializeField] [ShowIf("_hasLevelRestrictions")]
		private int _minLevel = 1;

		[SerializeField] private bool _hasUnitsRestrictions;

		[SerializeField] [ShowIf("_hasUnitsRestrictions")]
		private List<string> _allowedUnits;

		private bool _activated;

		public override int TaskEventsCount => _squadsCountToDestroy;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

		protected DropdownList<string> GetUnitsTypes()
		{
#if UNITY_EDITOR_64
			var result = new DropdownList<string>();
			string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/_Content/Prefabs" });

			foreach (var guid in guids)
			{
				var path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
				var unit = go.GetComponent<Unit>();
				if (unit != null && !unit.PlayerUnit)
				{
					result.Add(unit.UnitId, unit.UnitId);
				}
			}

			if (!result.Any())
			{
				result.Add("Empty", "empty");
			}

			return result;
#else
			return new DropdownList<string>();
#endif
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int, string>(InGameEvents.BattleWon, OnBattleWon);
		}

		public override List<Vector3> GetMarkersPositions()
		{
			var enemySquads = FindObjectsOfType<EnemySquad>();
			if (enemySquads.Length > 0)
			{
				var enemySquadsOrdered = enemySquads
					.Where(es =>
						(!_hasLevelRestrictions || _hasLevelRestrictions && es.GetSquadsLevel() >= _minLevel) &&
						(!_hasUnitsRestrictions || _hasUnitsRestrictions && _allowedUnits.Contains(es.CurrentSquadData.UnitTypeId)))
					.OrderBy(es =>
						Vector3.Distance(GameplayManager.Instance.CurrentCharacter.transform.position,
							es.transform.position))
					.ToList();
				var count = Mathf.Min(enemySquadsOrdered.Count, _squadsCountToDestroy - GetTaskInfo().ProgressCount);
				var enemiesToShow = enemySquadsOrdered.Take(count).Select(es =>
				{
					if (es.MarkerPoint != null)
						return es.MarkerPoint.position;

					return es.transform.position;
				}).ToList();

				return enemiesToShow;
			}
			else
			{
				return new List<Vector3>();
			}
		}

		private void OnBattleWon(int level, string unitId)
		{
			if (_activated)
			{
				if ((!_hasLevelRestrictions || _hasLevelRestrictions && level >= _minLevel) &&
				    (!_hasUnitsRestrictions || _hasUnitsRestrictions && _allowedUnits.Contains(unitId)))
				{
					AddProgress(1);
				}
			}
		}

		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}
	}
}