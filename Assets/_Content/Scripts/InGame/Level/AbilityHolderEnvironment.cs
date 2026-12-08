using System;
using System.Linq;
using _Content.InGame.Character.Abilities;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Level
{
	public class AbilityHolderEnvironment : LevelPointOfInterest
	{
		[SerializeField] [Dropdown("GetAbilityIds")]
		private string _abilityId;

		[SerializeField] private Transform _markerPoint;
		[SerializeField] private float _cooldownTime = 180f;
		[SerializeField] private MMF_Player _onCollectAbilityFeedback;
		[SerializeField] private MMF_Player _onCooldownEndedFeedback;
		private float _cooldownTimer;

		public float CooldownTimer => _cooldownTimer;
		public string AbilityId => _abilityId;
		public Transform MarkerPoint => _markerPoint;

		#region Editor

		protected DropdownList<string> GetAbilityIds()
		{
#if UNITY_EDITOR_64
			var result = new DropdownList<string>();
			string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/_Content/Prefabs" });

			foreach (var guid in guids)
			{
				var path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
				var ability = go.GetComponent<AbilityBase>();
				if (ability != null)
				{
					result.Add(ability.AbilityId, ability.AbilityId);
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

		#endregion

		private void Awake()
		{
			_onCollectAbilityFeedback?.Initialization(gameObject);
			_onCooldownEndedFeedback?.Initialization(gameObject);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			EventHandler.RegisterEvent<string>(InGameEvents.AbilityTaken, OnAbilityTaken);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			EventHandler.UnregisterEvent<string>(InGameEvents.AbilityTaken, OnAbilityTaken);
		}

		private void OnAbilityTaken(string abilityId)
		{
			if (abilityId == _abilityId)
			{
				TakeAbility();
			}
		}

		private void Update()
		{
			var deltaTime = TimeManager.Instance.DeltaTime;
			if (_cooldownTimer > 0f)
			{
				_cooldownTimer -= deltaTime;
				if (_cooldownTimer <= 0)
					_onCooldownEndedFeedback?.PlayFeedbacks();
			}
		}

		protected override void TriggerEntered(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			if (!Unlocked())
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(string.Format(UIManager.Instance.NeedPlayersLevelMessage, _playerLevelToUnlock));
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}

			if (_cooldownTimer > 0f)
				return;
			
			var view = UIManager.Instance.GetView<AbilityObeliskUi>();
			view.SetAbility(_abilityId);
			view.ShowView();
			UIManager.Instance.HideView<TasksUi>();
			CameraManager.Instance.SetInteractionCamera();
		}

		protected override void TriggerExit(Collider other)
		{
			UIManager.Instance.HideView<AbilityObeliskUi>();
			UIManager.Instance.ShowView<TasksUi>();
			CameraManager.Instance.SetMovementCamera();
		}

		public bool Unlocked()
		{
			var currentLevel = GameplayManager.Instance.GetCurrentPlayersLevel();
			return _playerLevelToUnlock <= currentLevel;
		}

		private void TakeAbility()
		{
			/*var character = GameplayManager.Instance.CurrentCharacter;
			if (character != null)
				character.CharacterAbilitiesHandler.SetAbility(_abilityPrefab, _abilityTime);*/
			_cooldownTimer = _cooldownTime;
			_onCollectAbilityFeedback?.PlayFeedbacks();
		}
	}
}