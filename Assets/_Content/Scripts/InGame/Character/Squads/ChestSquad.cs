using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Formations;
using _Content.InGame.Managers;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
#if UNITY_EDITOR_64
using UnityEditor;
#endif
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Character.Squads
{
	public class ChestSquad : SquadBase
	{
		[SerializeField] [Dropdown("GetUnitsTypes")]
		private string _unitTypeId;

		[SerializeField] private int _unitsMaxCount;

		[SerializeField] private List<Unit> _units;
		[SerializeField] private float _speed = 6f;
		[SerializeField] private MMF_Player _unitCreationFeedback;
		private SquadFormation _squadFormation;
		private Vector3 _lastDestinationPosition;
		private float _destinationRotation;
		private int _neededUnitsCount;
		public override int SquadId => 4;
		public override Might Might => null;

		[Button()]
		private void AddChests()
		{
			PlayerData.Instance.TreasuresCount += 50;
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
				if (unit != null)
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

		private void Awake()
		{
			_squadFormation = GetComponent<SquadFormation>();
			_unitCreationFeedback?.Initialization(gameObject);
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int>(InGameEvents.ChestsUpdated, OnChestsUpdated);
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnPlayerUnitsUpgrade);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int>(InGameEvents.ChestsUpdated, OnChestsUpdated);
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnPlayerUnitsUpgrade);
		}

		private void OnPlayerUnitsUpgrade()
		{
			UpdateUnitsCount(false);
		}

		private void Start()
		{
			UpdateUnitsCount(true);
		}

		private void OnChestsUpdated(int count)
		{
			UpdateUnitsCount(false);
		}

		private void FixedUpdate()
		{
			var deltaTime = TimeManager.Instance.FixedDeltaTime;
			MoveByTransform(deltaTime);
			//UpdateUnitsCount();
			if (_units.Count > 0)
				UpdateUnits();
		}

		private void UpdateUnitsCount(bool force)
		{
			var level = PlayerData.Instance.TreasureCapacityLevel;
			var unitsInfo = BalanceManager.Instance.TreasureCapacityInfos.FirstOrDefault(ci => ci.Level == level);
			if (unitsInfo == null)
				unitsInfo = BalanceManager.Instance.TreasureCapacityInfos.LastOrDefault();

			var t = Mathf.Abs(unitsInfo.Capacity / (float)unitsInfo.UnitsCount);
			_neededUnitsCount = Mathf.CeilToInt(PlayerData.Instance.TreasuresCount / t);
			if (_neededUnitsCount < 0)
				return;

			if (_neededUnitsCount != _units.Count)
			{
				if (_units.Count - _neededUnitsCount > 0)
				{
					var unitsToDeleteCount = _units.Count - _neededUnitsCount;
					var units = _units.ToList();
					for (int i = 0; i < unitsToDeleteCount; i++)
					{
						var health = units[i].GetComponent<Health>();
						if (health != null)
						{
							health.Damage(Vector3.zero, int.MaxValue);
						}
					}
				}
				else if (_neededUnitsCount - _units.Count > 0)
				{
					var unitsToCreateCount = _neededUnitsCount - _units.Count;
					var positions =
						_squadFormation.GetPositions(_neededUnitsCount, transform.position, _destinationRotation);
					positions = positions.Skip(_units.Count).ToList();
					for (int i = 0; i < unitsToCreateCount; i++)
					{
						CreateUnit(positions[i], force);
					}
				}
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

		private void MoveByTransform(float deltaTime)
		{
			var dif = _lastDestinationPosition - transform.position;
			dif.y = 0f;
			var distance = dif.magnitude;
			if (distance > 0.1f)
			{
				var speed = _speed;
				transform.position =
					Vector3.MoveTowards(transform.position, _lastDestinationPosition, speed * deltaTime);
			}

			transform.rotation =
				Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, _destinationRotation, 0f), 20);
		}

		private void CreateUnit(Vector3 startPosition, bool force)
		{
			var prefab = GameplayManager.Instance.PlayerUnitsPrefabs.FirstOrDefault(u => u.UnitId == _unitTypeId);
			if (prefab == null)
				return;

			var unit = Instantiate(prefab, startPosition, Quaternion.identity);
			_units.Add(unit);
			unit.Initialize(this);
			if (!force)
				_unitCreationFeedback?.PlayFeedbacks();
		}

		public Vector3 GetUnitsCenter()
		{
			if (_units.Count == 0)
				return transform.position;

			var center = Vector3.zero;
			foreach (var unit in _units)
			{
				center += unit.transform.position;
			}

			center /= _units.Count;

			return center;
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
			}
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

		public override void OnUnitDestroy(Unit unit)
		{
			RemoveUnitIfExists(unit);
		}

		public override List<Unit> GetUnits()
		{
			return _units.ToList();
		}
	}
}