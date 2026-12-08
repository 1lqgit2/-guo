using System;
using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Abilities;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using NaughtyAttributes;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Character
{
	[RequireComponent(typeof(CharacterSquad))]
	[RequireComponent(typeof(Character))]
	public class CharacterAbilitiesHandler : MonoBehaviour
	{
		[Serializable]
		public class AbilityCooldown
		{
			public AbilityBase Ability { get; }
			public float CooldownTimer { get; set; }

			public AbilityCooldown(AbilityBase ability, float cooldownTimer)
			{
				Ability = ability;
				CooldownTimer = cooldownTimer;
			}
		}

		[SerializeField] private Transform _abilitiesParent;
		[SerializeField] private AbilityBase _defaultAbilityPrefab;
		[SerializeField] [ReadOnly] private List<AbilityCooldown> _abilities;

		private CharacterSquad _characterSquad;
		private Might _characterMight;
		private CharacterSightVisitHandler _characterSightVisitHandler;
		public CharacterSightVisitHandler CharacterSightVisitHandler => _characterSightVisitHandler;

		private void Awake()
		{
			_characterSquad = GetComponent<CharacterSquad>();
			_characterMight = GetComponent<Might>();
			_characterSightVisitHandler = GetComponent<CharacterSightVisitHandler>();
			/*if (_defaultAbilityPrefab != null)
				SetAbility(_defaultAbilityPrefab, 100f);*/
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.BattleStarted, OnBattleStarted);
			EventHandler.RegisterEvent(InGameEvents.BattleFinished, OnBattleFinished);
			EventHandler.RegisterEvent<string>(InGameEvents.TryUseAbility, OnTryUseAbility);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.BattleStarted, OnBattleStarted);
			EventHandler.UnregisterEvent(InGameEvents.BattleFinished, OnBattleFinished);
			EventHandler.UnregisterEvent<string>(InGameEvents.TryUseAbility, OnTryUseAbility);
		}

		private void OnTryUseAbility(string abilityId)
		{
			var existedAbility = _abilities.FirstOrDefault(a => a.Ability.AbilityId == abilityId);
			if (existedAbility != null && existedAbility.Ability.CanApplyAbility())
			{
				existedAbility.Ability.ApplyAbility();
				EventHandler.ExecuteEvent(InGameEvents.AbilityUsed, existedAbility.Ability.AbilityId);
			}
		}

		private void OnBattleFinished()
		{
			//_abilityRange.SetActive(false);
		}

		private void OnBattleStarted()
		{
			//_abilityRange.SetActive(true);
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			foreach (var ability in _abilities.ToList())
			{
				ability.CooldownTimer -= deltaTime;
				if (ability.CooldownTimer <= 0)
				{
					_abilities.Remove(ability);
					Destroy(ability.Ability.gameObject);
				}
				else
				{
					ability.Ability.UpdateAbility(deltaTime);
				}
			}
		}

		public void SetAbilityById(string abilityId)
		{
			var abilityPrefab = GameplayManager.Instance.AbilityPrefabs.FirstOrDefault(a => a.AbilityId == abilityId);
			if (abilityPrefab == null)
			{
				Debug.LogError("Can't find ability in abilities list");
				return;
			}

			SetAbility(abilityPrefab, abilityPrefab.AbilityTime);
		}

		public void SetAbility(AbilityBase abilityPrefab, float time)
		{
			var existedAbility = _abilities.FirstOrDefault(a => a.Ability.AbilityId == abilityPrefab.AbilityId);
			if (existedAbility != null)
			{
				existedAbility.CooldownTimer = time;
			}
			else
			{
				var ability = Instantiate(abilityPrefab, _abilitiesParent);
				ability.Initialize(this);
				_abilities.Add(new AbilityCooldown(ability, time));
			}
		}

		public void ShowDamage(int damage, Vector3 position)
		{
			_characterSquad.ShowDamage(damage, position, true);
		}

		public void ShowHeal(int heal, Vector3 position)
		{
			_characterSquad.ShowHeal(heal, position);
		}

		public List<AbilityCooldown> GetCurrentAbilities()
		{
			return _abilities.ToList();
		}

		public void AddUnitsIfNeeded()
		{
			var unitsCount =
				Mathf.CeilToInt(
					_characterSquad.UnitRemoveCurve.Evaluate(
						Mathf.Clamp01(_characterMight.CurrentMight / (float)_characterMight.MaxMight)) *
					_characterSquad.MaxUnitsCount);
			var unitsToRestore = unitsCount - _characterSquad.GetCurrentUnitsCount();
			if (unitsToRestore > 0)
			{
				var position = _characterSquad.transform.position + Vector3.back * 2f;
				if (_characterSquad.TryRestoreUnits(position))
				{
					_characterSquad.DefaultRestoreFeedback?.PlayFeedbacks(position);
				}
			}
		}
	}
}