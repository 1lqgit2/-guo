using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Character.Squads;
using _Content.InGame.Damagables;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.Targets;
using Common;
using Kit;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Character
{
	[RequireComponent(typeof(CharacterMovementController))]
	[RequireComponent(typeof(CharacterOrientationController))]
	[RequireComponent(typeof(CharacterSquad))]
	public class Character : MonoBehaviour
	{
		private static readonly int IsMovingAnimatorParameter = Animator.StringToHash("IsMoving");

		[SerializeField] private Animator _animator;

		[Header("Target Check")] [SerializeField]
		private float _targetCheckRadius = 5f;

		[SerializeField] private ChildTrigger _targetCheckTrigger;
		[SerializeField] private SphereCollider _targetCheckCollider;
		[SerializeField] private float _timeToInteract = 1f;
		[SerializeField] private LayerMask _targetMask;
		[Header("Battle")] [SerializeField] private float _battleLeaveDistance = 15f;
		[SerializeField] private Transform _battleCameraPosition;


		private CharacterOrientationController _characterOrientation;
		private CharacterMovementController _characterMovement;
		private CharacterSquad _characterSquads;
		private Might _characterMight;
		private CharacterInventory _characterInventory;
		private CharacterAbilitiesHandler _characterAbilitiesHandler;

		private bool _enablePlayersInput;
		private List<ITarget> _currentTargets = new List<ITarget>();
		private float _timeToCheck;
		private bool _battleInProgress;
		private float _exitBattleTimer;

		public CharacterAbilitiesHandler CharacterAbilitiesHandler => _characterAbilitiesHandler;
		public CharacterMovementController CharacterMovement => _characterMovement;

		private void Awake()
		{
			_characterOrientation = GetComponent<CharacterOrientationController>();
			_characterMovement = GetComponent<CharacterMovementController>();
			_characterSquads = GetComponent<CharacterSquad>();
			_characterMight = GetComponent<Might>();
			_characterInventory = GetComponent<CharacterInventory>();
			_characterAbilitiesHandler = GetComponent<CharacterAbilitiesHandler>();
			_targetCheckCollider.radius = _targetCheckRadius;
			_battleCameraPosition.SetParent(null);
			var might = GetCurrentMaxMight();
			_characterMight.SetMaxValue(might);
			_characterMight.SetValue(might);

			_enablePlayersInput = true;
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitsUpgrade);
			EventHandler.RegisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitsUpgrade);
			EventHandler.UnregisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
		}

		private void OnLevelInitialized()
		{
			_characterSquads.RestoreAllUnits();
		}

		private void OnUnitsUpgrade()
		{
			var might = GetCurrentMaxMight();
			_characterMight.SetMaxValue(might);
		}

		public int GetCurrentMaxMight()
		{
			var warriorLevels = PlayerData.Instance.GetSquadLevels(1);
			var warriorMightInfo = BalanceManager.Instance.WarriorMightInfos.FirstOrDefault(w =>
				w.Level == warriorLevels.HealthLevel);
			if (warriorMightInfo == null)
				warriorMightInfo = BalanceManager.Instance.WarriorMightInfos.FirstOrDefault();

			var might = warriorMightInfo?.Might ?? 10;

			return might;
		}

		public int GetCurrentDps()
		{
			var warriorLevels = PlayerData.Instance.GetSquadLevels(1);
			var warriorDamageInfo = BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault(w =>
				w.Level == warriorLevels.DamageLevel);
			if (warriorDamageInfo == null)
				warriorDamageInfo = BalanceManager.Instance.WarriorDamageInfos.FirstOrDefault();

			var warriorCrowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos.FirstOrDefault(w =>
				w.Level == warriorLevels.CrowdLevel);
			if (warriorCrowdInfo == null)
				warriorCrowdInfo = BalanceManager.Instance.WarriorCrowdUpgradeInfos.FirstOrDefault();

			return Mathf.RoundToInt(warriorDamageInfo?.Damage ?? 10 * warriorCrowdInfo?.CrowdMultiplier ?? 1f);
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			if (_enablePlayersInput)
			{
				HandleRotation();
				HandleMovement();
			}

			HandleTargets();
			HandleBattle(deltaTime);
			HandleAnimator();
		}

		private void HandleBattle(float deltaTime)
		{
			if (_battleInProgress)
			{
				if (Vector3.Distance(transform.position, _battleCameraPosition.position) > _battleLeaveDistance)
				{
					EventHandler.ExecuteEvent(InGameEvents.LeaveBattle);
				}
			}
		}

		private void HandleTargets()
		{
			var interacted = false;
			_currentTargets.RemoveAll(t => t == null || t.GO == null);
			foreach (var target in _currentTargets)
			{
				if (!interacted && target.IsInteracting && target.CanInteract)
				{
					target.Interact();
					interacted = true;
				}

				if (!CanInteract() && target.IsInteracting)
					target.FinishInteraction();

				if (CanInteract() && !target.IsInteracting)
					target.StartInteraction(_timeToInteract);
			}
		}

		private bool CanInteract()
		{
			return !_battleInProgress;
		}

		private void HandleAnimator()
		{
			_animator.SetBool(IsMovingAnimatorParameter, _characterMovement.IsMoving);
		}

		public void StartBattle(Unit target)
		{
			var direction = Vector3.forward;
			if (target != null)
			{
				direction = target.transform.position - transform.position;
				var cameraPos = (transform.position + target.transform.position) * 0.5f;
				direction.y = 0f;
				direction.Normalize();

				//target.StartBattle(-direction);
				_battleCameraPosition.position = cameraPos;
			}
			else
			{
				_battleCameraPosition.position = transform.position + Vector3.forward * 2f;
			}

			//_characterOrientation.SetForwardVector(direction);
			//_characterMovement.Move(Vector3.zero);
			_characterSquads.StartBattle(direction);
			//_enablePlayersInput = false;
			_battleInProgress = true;
		}

		public void StopBattle()
		{
			_characterSquads.FinishBattle();
			_enablePlayersInput = true;
			_battleInProgress = false;
		}

		private void HandleMovement()
		{
			_characterMovement.Move(PlayerInput.Instance.LastInput);
		}

		private void HandleRotation()
		{
			_characterOrientation.SetForwardVector(PlayerInput.Instance.LastNonZeroInput);
		}

		private void OnDrawGizmosSelected()
		{
			GizmosExtend.DrawCircle(transform.position, Vector3.up, Color.yellow, _battleLeaveDistance);
		}

		public List<Unit> GetCurrentSquadUnits()
		{
			return _characterSquads.GetCurrentUnits();
		}

		public void OnBattleFailed()
		{
			var count = _characterInventory.GetCurrentTreasuresCount();
			GameplayManager.Instance.DropTreasures(transform.position, count);
			_characterInventory.AddChests(-count);
		}

		public void RestoreMight(bool force)
		{
			var position = GameplayManager.Instance.RevivePosition?.position ?? Vector3.zero;
			var rotation = Quaternion.identity;
			_characterMight.RestoreMight();
			Teleport(position, rotation);
			/*position.y = transform.position.y;
			_characterMovement.Teleport(position, rotation);
			_characterSquads.RestoreAllUnits();*/
		}

		public void Teleport(Vector3 position, Quaternion rotation)
		{
			position.y = transform.position.y;
			_characterMovement.Teleport(position, rotation);
			_characterSquads.RestoreAllUnits();
		}

		public int GetMaxTreasureCount()
		{
			return _characterInventory.GetMaxTreasuresCount();
		}

		public List<SquadBase> GetCurrentSquadsToBattle()
		{
			return _characterSquads.GetSquadsToBattle();
		}
	}
}