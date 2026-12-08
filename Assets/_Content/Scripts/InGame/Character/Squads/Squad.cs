using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Formations;
using _Content.InGame.Managers;
using NaughtyAttributes;
using Opsive.Shared.Events;
#if UNITY_EDITOR_64
using UnityEditor;
#endif
using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public class Squad : SquadBase
	{
		[SerializeField] private int _squadId = 1;

		[SerializeField] [Dropdown("GetUnitsTypes")]
		private string _unitTypeId;

		[SerializeField] private int _unitsMaxCount;

		[SerializeField] private List<Unit> _units;
		[SerializeField] private float _speed = 6f;
		private SquadFormation _squadFormation;
		private Vector3 _lastDestinationPosition;

		private float _destinationRotation;

		//private List<int> _positionIndexes = new List<int>();
		private bool _battleInProgress;
		private CharacterSquad _characterSquad;

		public override Might Might => null;
		public int UnitsMaxCount => _unitsMaxCount;
		public bool HasUnitsToRestore => _unitsMaxCount - _units.Count > 0;
		public int CurrentUnitsCount => _units.Count;

		public string UnitTypeId => _unitTypeId;

		public override int SquadId => _squadId;

		private void Awake()
		{
			_squadFormation = GetComponent<SquadFormation>();
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitUpgrade);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitUpgrade);
		}

		private void OnUnitUpgrade()
		{
			SetMaxUnitsCount();
		}

		private void SetMaxUnitsCount(bool createUnits = true)
		{
			if (_squadId == 1)
			{
				var levels = PlayerData.Instance.GetSquadLevels(_squadId);
				var crowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos
					.FirstOrDefault(i => i.Level == levels.CrowdLevel);
				var newMaxCount = crowdInfo.CrowdCount;
				var dif = newMaxCount - _unitsMaxCount;
				_unitsMaxCount = crowdInfo.CrowdCount;
				if (createUnits && dif > 0)
				{
					for (int i = 0; i < dif; i++)
					{
						RestoreUnit(transform.position);
					}
				}
			}
		}

		protected DropdownList<string> GetUnitsTypes()
		{
#if UNITY_EDITOR_64
			var result = new DropdownList<string>();
			string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/_Content/Prefabs" });

			foreach (var guid in guids)
			{
				var path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
				var unit = go.GetComponent<UnitBase>();
				if (unit != null && unit.PlayerUnit)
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

		[Button()]
		private void RealignUnitsEditor()
		{
			_squadFormation = GetComponent<SquadFormation>();
			var positions = _squadFormation.GetPositions(_units.Count, transform.position, _destinationRotation);
			for (int i = 0; i < _units.Count; i++)
			{
				var unit = _units[i];
				var position = positions[i];

				unit.transform.position = position;
			}
		}

		private void FixedUpdate()
		{
			var deltaTime = TimeManager.Instance.FixedDeltaTime;
			var result = MoveByTransform(deltaTime);
			if (result && !_battleInProgress)
			{
				UpdateUnits();
			}
		}

		private void UpdateUnits(bool force = false)
		{
			var positions = _squadFormation.GetPositions(_units.Count, transform.position, _destinationRotation);

			for (int i = 0; i < _units.Count; i++)
			{
				var unit = _units[i];
				var position = positions[i];

				unit.SetDestinationPoint(position, force);
			}
		}

		private bool MoveByTransform(float deltaTime)
		{
			var dif = _lastDestinationPosition - transform.position;
			dif.y = 0f;
			var distance = dif.magnitude;
			if (distance < 0.1f)
				return false;
			if (distance > 0.1f)
			{
				var speed = _speed;
				transform.position =
					Vector3.MoveTowards(transform.position, _lastDestinationPosition, speed * deltaTime);
			}

			transform.rotation =
				Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, _destinationRotation, 0f), 20);
			return true;
		}

		public void SetDestinationPoint(Vector3 position, bool force = false)
		{
			if ((_lastDestinationPosition - position).sqrMagnitude < 0.001f)
				return;

			_lastDestinationPosition = position;

			if (force)
			{
				Teleport(position);
			}
			else
			{
				//_aiPath.destination = position;
			}
		}

		public void Teleport(Vector3 position)
		{
			transform.position = position;
		}

		public void SetDestinationRotation(float rotation)
		{
			_destinationRotation = rotation;
		}

		public override List<Unit> GetUnits()
		{
			return _units.ToList();
		}

		public override float GetUnitsDepth(int count = 0)
		{
			if (count == 0)
				count = _units.Count;
			return _squadFormation.GetDepth(count);
		}

		public void RemoveUnitIfExists(Unit unit)
		{
			if (_units.Contains(unit))
			{
				_units.Remove(unit);
				//ResetNearestUnitPositions();
			}
		}

		public void UpdateUnitsPositions()
		{
			UpdateUnits(true);
		}

		public void StartBattle()
		{
			_battleInProgress = true;
		}

		public void FinishBattle()
		{
			_battleInProgress = false;
			UpdateUnits();
		}

		public void Initialize(CharacterSquad characterSquad)
		{
			SetMaxUnitsCount(false);
			_characterSquad = characterSquad;
			_units.ForEach(u => u.Initialize(this));
			CreateUnits();

			//ResetNearestUnitPositions();
			_squadFormation.Reset();
			UpdateUnits(true);
		}

		public override int GetSquadsDamage()
		{
			return _characterSquad.GetDamageForSquad(_squadId);
		}

		private void CreateUnits()
		{
			var count = _unitsMaxCount - _units.Count();

			for (int i = 0; i < count; i++)
			{
				CreateUnit(Vector3.zero);
			}
		}

		public override void OnUnitDestroy(Unit unit)
		{
			RemoveUnitIfExists(unit);
		}

		public void RestoreUnit(Vector3 startPosition)
		{
			CreateUnit(startPosition);
			UpdateUnits();
		}

		private void CreateUnit(Vector3 startPosition)
		{
			var prefab = GameplayManager.Instance.PlayerUnitsPrefabs.FirstOrDefault(u => u.UnitId == _unitTypeId);
			if (prefab == null)
				return;

			var unit = Instantiate(prefab, startPosition, Quaternion.identity);
			_units.Add(unit);
			unit.Initialize(this);
		}
	}
}