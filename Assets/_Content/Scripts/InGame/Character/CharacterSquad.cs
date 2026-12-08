using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Feedbacks;
using _Content.InGame.Formations;
using _Content.InGame.Managers;
using _Content.InGame.UI.Damage;
using Extensions;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;
using Random = UnityEngine.Random;

namespace _Content.InGame.Character
{
	public class CharacterSquad : MonoBehaviour, ILevelHolder
	{
		[SerializeField] private List<Squad> _defaultSquads;

		[SerializeField] private MMF_Player _defaultRestoreFeedback;
		[SerializeField] private AnimationCurve _unitRemoveCurve;
		[SerializeField] [ReadOnly] private List<Squad> _currentSquads = new List<Squad>();
		[SerializeField] private ChestSquad _chestSquad;
		[SerializeField] private MMF_Player _onPlayersUnitAttackFeedback;
		[SerializeField] private MMF_Player _onPlayersUnitHealFeedback;
		private bool _battleInProgress;
		private float _changePositionTimer;
		private CharacterSquadsFormation _formation;
		private Might _might;
		private Dictionary<int, float> _showDamageTimers = new Dictionary<int, float>();

		public int MaxUnitsCount => _currentSquads.Select(s => s.UnitsMaxCount).Aggregate((c1, c2) => c1 + c2);

		public AnimationCurve UnitRemoveCurve => _unitRemoveCurve;

		private void Awake()
		{
			_formation = GetComponent<CharacterSquadsFormation>();
			_might = GetComponent<Might>() ?? GetComponentInParent<Might>();
			_onPlayersUnitAttackFeedback?.Initialization(gameObject);
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitUpgrade);
			EventHandler.RegisterEvent<int, Vector3>(InGameEvents.SquadUnitAttack, OnSquadUnitAttack);
			EventHandler.RegisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
			_might.MightChanged += OnMightChanged;
		}


		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitUpgrade);
			EventHandler.UnregisterEvent<int, Vector3>(InGameEvents.SquadUnitAttack, OnSquadUnitAttack);
			EventHandler.UnregisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
			_might.MightChanged -= OnMightChanged;
		}

		private void OnLevelInitialized()
		{
			Initialize();
		}

		private void Update()
		{
			if (_changePositionTimer <= Time.time)
			{
				FormatUnitsByMarkers(false);
				_changePositionTimer = Time.time + 0.02f;
			}
		}

		private void OnSquadUnitAttack(int squadId, Vector3 position)
		{
			var canShow = false;
			if (_showDamageTimers.TryGetValue(squadId, out var timer))
			{
				if (Time.time >= timer)
				{
					_showDamageTimers[squadId] = Time.time + Random.Range(0.3f, 1.2f);
					canShow = true;
				}
			}
			else
			{
				_showDamageTimers.Add(squadId, Time.time);
				canShow = true;
			}

			if (canShow)
			{
				var damage = GetDamageForSquad(squadId);
				ShowUnitsDamage(damage, position);
			}
		}

		public void ShowHeal(int damage, Vector3 position)
		{
			if (_onPlayersUnitHealFeedback != null)
			{
				var floatingMessageFeedback =
					_onPlayersUnitHealFeedback.GetFeedbackOfType<FloatingMessagesFeedback>();
				if (floatingMessageFeedback != null)
				{
					floatingMessageFeedback.Text = $"+{damage}";
				}

				_onPlayersUnitHealFeedback.PlayFeedbacks(position + Vector3.up * 2f);
			}
		}
		public void ShowDamage(int damage, Vector3 position, bool fromAbility = false)
		{
			ShowUnitsDamage(damage, position, fromAbility);
		}

		private void ShowUnitsDamage(int damage, Vector3 position, bool fromAbility = false)
		{
			if (_onPlayersUnitAttackFeedback != null)
			{
				var floatingMessageFeedback =
					_onPlayersUnitAttackFeedback.GetFeedbackOfType<FloatingMessagesFeedback>();
				if (floatingMessageFeedback != null)
				{
					floatingMessageFeedback.ChannelId = fromAbility ? 5 : 1;
					floatingMessageFeedback.Text = $"-{damage}";
				}

				_onPlayersUnitAttackFeedback.PlayFeedbacks(position);
			}
		}

		private void OnUnitUpgrade()
		{
		}

		private void OnMightChanged()
		{
			if (_might.LastMightChange >= 0)
				return;

			var removeT = _might.CurrentMight / (float)_might.MaxMight;
			var unitsT = Mathf.Clamp01(_unitRemoveCurve.Evaluate(removeT));
			var unitsMaxCount = 0;
			if (_currentSquads.Count > 0)
			{
				if (_currentSquads.Count == 1)
					unitsMaxCount = _currentSquads[0].UnitsMaxCount;
				else
					unitsMaxCount = _currentSquads.Select(s => s.UnitsMaxCount).Aggregate((m1, m2) => m1 + m2);
			}

			var neededUnitsCount = Mathf.CeilToInt(unitsT * unitsMaxCount);
			var currentUnits = GetCurrentUnits();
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

		private void FormatUnitsByMarkers(bool force)
		{
			var points =
				_formation.GetSquadsPositions(_currentSquads.ToList<SquadBase>()
					.Union(new List<SquadBase> { _chestSquad }).ToList());
			for (int i = 0; i < _currentSquads.Count; i++)
			{
				var squad = _currentSquads[i];
				squad.SetDestinationPoint(points[i].Position, force);
				squad.SetDestinationRotation(points[i].Rotation);
			}

			var lastMarker = points.LastOrDefault();
			if (lastMarker != null && _chestSquad != null)
			{
				_chestSquad.SetDestinationPoint(lastMarker.Position, force);
				_chestSquad.SetDestinationRotation(lastMarker.Rotation);
			}
		}

		private void Initialize()
		{
			_formation.Reset();
			_defaultSquads.ForEach(AddSquad);
		}

		private void AddSquad(Squad squad)
		{
			_currentSquads.Add(squad);
			FormatUnitsByMarkers(true);
			squad.Initialize(this);
			squad.UpdateUnitsPositions();
		}

		public void StartBattle(Vector3 direction)
		{
			direction.y = 0f;
			direction.Normalize();

			var rotation = Quaternion.LookRotation(direction);
			for (int i = 0; i < _currentSquads.Count; i++)
			{
				var squad = _currentSquads[i];
				squad.StartBattle();
				var units = squad.GetUnits();
				units.ForEach(u => u.ShowUnitForBattle());
			}

			_battleInProgress = true;
		}

		public void FinishBattle()
		{
			_battleInProgress = false;
			foreach (var squad in _currentSquads)
			{
				var units = squad.GetUnits();
				units.ForEach(u => u.ShowUnitForMovement());
				squad.FinishBattle();
			}
		}

		public List<Unit> GetCurrentUnits()
		{
			var result = _currentSquads.SelectMany(s => s.GetUnits()).ToList();
			return result;
		}

		public bool TryRestoreUnits(Vector3 startPosition)
		{
			var squads = _currentSquads.ToList();
			squads.Shuffle();
			foreach (var squad in squads)
			{
				if (squad.HasUnitsToRestore)
				{
					squad.RestoreUnit(startPosition);
					return true;
				}
			}

			return false;
		}

		public int GetCurrentUnitsCount()
		{
			if (_currentSquads.Count == 0)
				return 0;
			if (_currentSquads.Count == 1)
				return _currentSquads[0].CurrentUnitsCount;

			return _currentSquads.Select(sq => sq.CurrentUnitsCount).Aggregate((s1, s2) => s1 + s2);
		}

		public Vector3 GetChestSquadCenter()
		{
			return _chestSquad?.GetUnitsCenter() ?? transform.position;
		}

		public void RestoreAllUnits()
		{
			_formation.Reset();
			foreach (var squad in _currentSquads)
			{
				FormatUnitsByMarkers(true);
				squad.Initialize(this);
				squad.UpdateUnitsPositions();
			}
		}

		public List<SquadBase> GetSquadsToBattle()
		{
			return _currentSquads.ToList<SquadBase>();
		}

		public int CurrentLevel => PlayerData.Instance.PlayersLevel;
		public MMF_Player DefaultRestoreFeedback => _defaultRestoreFeedback;

		public int GetDamageForSquad(int squadId)
		{
			BalanceManager.DamageInfo damageInfo;
			BalanceManager.CrowdUpgradeInfo crowdInfo;
			PlayerData.PlayerSquadLevel levelInfos = PlayerData.Instance.GetSquadLevels(squadId);
			switch (squadId)
			{
				case 1:
					damageInfo =
						BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault(
							i => i.Level == levelInfos.DamageLevel);

					crowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos.FirstOrDefault(
						i => i.Level == levelInfos.CrowdLevel);
					break;
				default:
					damageInfo =
						BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault(
							i => i.Level == levelInfos.DamageLevel);
					crowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos.FirstOrDefault(
						i => i.Level == levelInfos.CrowdLevel);
					break;
			}

			return Mathf.RoundToInt((damageInfo?.Damage ?? 4) * (crowdInfo?.CrowdMultiplier ?? 1f));
		}
	}
}