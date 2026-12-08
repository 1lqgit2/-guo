using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Formations;
using _Content.InGame.Level;
using _Content.InGame.Managers;
using _Content.InGame.UI.Damage;
using DG.Tweening;
using Extensions;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;
#if UNITY_EDITOR_64
using UnityEditor;
#endif

namespace _Content.InGame.Enemies
{
	public class EnemySquad : SquadBase, ILevelHolder
	{
		[SerializeField] private EnemySquadData _currentSquadData;
		[SerializeField] private List<Unit> _enemies;

		[SerializeField] [OnValueChanged("OnAggroRangeChanged")]
		private float _aggroZoneRange;

		[SerializeField] private LayerMask _aggroMask;
		[SerializeField] private Transform _aggroZone;

		[SerializeField] private SphereCollider _sphereCollider;
		[SerializeField] private Transform _markerPoint;

		[SerializeField] [Header("Formations")]
		private SquadFormation _idleFormation;

		[SerializeField] private SquadFormation _battleFormation;

		private float _checkTimer;
		private bool _initialized;

		private Might _might;
		private Reward _reward;
		private int _currentLevel;
		private int _damage;
		private bool _constantValues;
		private bool _inBattle;

		public EnemySquadData CurrentSquadData => _currentSquadData;
		public override Might Might => _might;
		public bool ConstantValues => _constantValues;
		public int CurrentLevel => _currentLevel;
		public Transform MarkerPoint => _markerPoint;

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

		private void Awake()
		{
			if (_idleFormation == null)
				_idleFormation = GetComponent<SquadFormation>();
			if (_battleFormation == null)
				_battleFormation = _idleFormation;

			_might = GetComponent<Might>();
			_reward = GetComponent<Reward>();
		}

		private void OnEnable()
		{
			_might.MightChanged += OnMightChanged;
		}

		private void OnDisable()
		{
			_might.MightChanged -= OnMightChanged;
		}

		private void Start()
		{
			//Initialize();
		}

		private void Update()
		{
			if (!_initialized)
				return;

			if (_checkTimer <= Time.time)
			{
				_enemies.RemoveAll(e => e == null);
				_checkTimer = Time.time + 0.5f;
			}
		}

		public override void DestroySquad()
		{
			_enemies.ForEach(e => Destroy(e.gameObject));
			Destroy(gameObject);
		}
		public override int GetSquadsDamage()
		{
			if (_constantValues)
				return _damage;
			var baseDamage = GameplayManager.Instance.GetEnemyBaseDamageByLevel(GetSquadsLevel());
			return Mathf.RoundToInt(baseDamage * _currentSquadData.GetDamageMultiplier());
		}

		public override int GetSquadsLevel()
		{
			return _currentLevel;
		}

		private void OnMightChanged()
		{
			UpdateAgroZone(false);
			var unitsT = Mathf.Clamp01(_might.CurrentMight / (float)_might.MaxMight);
			var neededUnitsCount = Mathf.CeilToInt(unitsT * _currentSquadData.UnitsMaxCount);
			var currentUnits = _enemies.ToList();
			if (neededUnitsCount < currentUnits.Count)
			{
				var unitsToDestroy = currentUnits.Count - neededUnitsCount;
				for (int i = 0; i < unitsToDestroy; i++)
				{
					var unit = currentUnits.PopRandomElement();
					var health = unit.GetComponent<Health>();
					if (health != null)
					{
						health.Damage(Vector3.zero, 1000);
					}
				}
			}
		}

		[Button()]
		private void AlignEnemies()
		{
			if (_idleFormation == null)
				_idleFormation = GetComponent<SquadFormation>();

			if (_idleFormation != null)
			{
				var points = _idleFormation.GetPositions(_enemies.Count, transform.position, transform.eulerAngles.y)
					.ToList();
				for (int i = 0; i < _enemies.Count; i++)
				{
					if (i < points.Count)
					{
						var point = points[i];
						_enemies[i].transform.position = point;
					}
				}
			}
		}

		public override float GetUnitsDepth(int count = 0)
		{
			if (count == 0)
				count = _enemies.Count;
			return _idleFormation.GetDepth(count);
		}

		public override int SquadId => 0;

		public void Initialize(EnemySquadData enemySquadData, int reward, int level, bool realignByCenter = false)
		{
			_currentLevel = level;
			_currentSquadData = enemySquadData;

			var might = GameplayManager.Instance.GetEnemyMightByLevel(level);
			_might.SetMaxValue(might);
			_might.SetValue(might);
			_reward.SetReward(reward);
			Initialize(realignByCenter);
		}

		public void SetSkin(string skinId)
		{
			_enemies.ForEach(e => e.SetSkin(skinId));
		}

		public void Initialize(bool realignByCenter)
		{
			_enemies.ForEach(e => e.Initialize(this));
			CreateUnits(_currentSquadData.UnitsMaxCount);
			if (_idleFormation != null)
			{
				var depth = GetUnitsDepth();
				var pos = realignByCenter ? transform.position + Vector3.back * depth : transform.position;
				var points = _idleFormation.GetPositions(_enemies.Count, pos, transform.eulerAngles.y)
					.ToList();
				for (int i = 0; i < _enemies.Count; i++)
				{
					if (i < points.Count)
					{
						var point = points[i];
						_enemies[i].SetDestinationPoint(point, true);
					}
				}
			}

			UpdateAgroZone();
			_initialized = true;
		}

		private void CreateUnits(int unitsMaxCount)
		{
			var count = unitsMaxCount - _enemies.Count();

			for (int i = 0; i < count; i++)
			{
				CreateUnit(Vector3.zero);
			}
		}

		private void CreateUnit(Vector3 position)
		{
			var prefab =
				GameplayManager.Instance.EnemyUnitsPrefabs.FirstOrDefault(u =>
					u.UnitId == _currentSquadData.UnitTypeId);
			if (prefab == null)
				return;

			var unit = Instantiate(prefab, position, Quaternion.LookRotation(Vector3.back));
			_enemies.Add(unit);
			unit.Initialize(this);
		}

		private void OnAggroRangeChanged()
		{
			UpdateAgroZone();
		}

		private void UpdateAgroZone(bool force = true)
		{
			if (_enemies.Count == 0)
				return;

			_sphereCollider.radius = _aggroZoneRange;
			var scale = new Vector3(2f, 2f, 2f) * _aggroZoneRange;
			var mightT = _might != null ? Mathf.Clamp01(_might.CurrentMight / (float)_might.MaxMight) : 1f;
			scale = Vector3.Lerp(scale * 0.6f, scale, mightT);
			if (force)
			{
				_aggroZone.localScale = scale;
			}
			else
			{
				_aggroZone.DOKill();
				_aggroZone.DOScale(scale, 0.05f);
			}
		}

		public override void FinishBattle()
		{
			base.FinishBattle();
			foreach (var enemy in _enemies)
			{
				if (enemy != null)
					enemy.FinishBattle();
			}

			if (_idleFormation != null)
			{
				var enemies = _enemies.Where(e => e != null).ToList();
				var points = _idleFormation.GetPositions(enemies.Count, transform.position, transform.eulerAngles.y)
					.ToList();
				for (int i = 0; i < enemies.Count; i++)
				{
					if (i < points.Count)
					{
						var point = points[i];
						enemies[i].SetDestinationPoint(point, true);
					}
				}
			}

			_inBattle = false;
		}

		public override void StartBattle(Vector3 direction)
		{
			base.StartBattle(direction);
			if (_battleFormation != null)
			{
				var angle = Quaternion.LookRotation(-direction).eulerAngles.y;
				var points = _battleFormation.GetPositions(_enemies.Count, transform.position, angle).ToList();
				for (int i = 0; i < _enemies.Count; i++)
				{
					if (i < points.Count)
					{
						var point = points[i] - direction * 0.5f;
						var enemy = _enemies[i];
						DOVirtual.DelayedCall(Random.Range(0f, 0.05f),
							() => enemy.SetDestinationPoint(point, false));
					}
				}
			}

			var scale = _aggroZone.localScale;
			scale *= 0.25f;
			_aggroZone.DOPunchScale(scale, 0.25f);
			_inBattle = true;
		}


		private void OnTriggerEnter(Collider other)
		{
			if (!_aggroMask.Contains(other.gameObject.layer))
				return;

			if (_inBattle || _enemies.Count == 0)
				return;

			GameplayManager.Instance.OnAggroRange(this);
		}

		public override List<Unit> GetUnits()
		{
			return _enemies.Where(e => e != null).ToList();
		}

		public override void OnUnitDestroy(Unit unit)
		{
			_enemies.Remove(unit);
			if (_enemies.Count == 0)
			{
				_reward.DropReward();
				DestroyAfterFrame();
			}
		}

		private void DestroyAfterFrame()
		{
			_aggroZone.DOKill();
			_aggroZone.DOScale(Vector3.zero, 0.5f)
				.SetEase(Ease.InBack)
				.OnComplete(() => Destroy(gameObject));
		}

		public void SetConstantHealthAndDamage(int health, int damage)
		{
			_might.SetMaxValue(health);
			_might.SetValue(health);
			_damage = damage;
			_constantValues = true;
		}
	}
}