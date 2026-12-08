using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Abilities;
using _Content.InGame.Events;
using _Content.InGame.Level;
using NaughtyAttributes;
using Opsive.Shared.Events;
using UnityEditor;
using UnityEngine;

namespace _Content.InGame.Managers.LevelTasks.Tasks
{
	public class AbilityUseTask : TaskBase
	{
		[SerializeField] [Dropdown("GetAbilityIds")]
		private string _abilityId;

		[SerializeField] private int _abilityUseCount = 3;
		[SerializeField] private string _description;
		private bool _activated;
		private List<Vector3> _markerPositions = new List<Vector3>();

		public override int TaskEventsCount => _abilityUseCount;

		public override int CurrentTaskEventsCount =>
			GetTaskInfo().ProgressCount;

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


		private void OnEnable()
		{
			EventHandler.RegisterEvent<string>(InGameEvents.AbilityUsed, OnAbilityUsed);
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<string>(InGameEvents.AbilityUsed, OnAbilityUsed);
		}

		private void OnAbilityUsed(string abilityId)
		{
			if (_activated && _abilityId == abilityId)
			{
				AddProgress(1);
			}
		}

		public override string GetDescription()
		{
			return _description;
		}

		public override void ActivateTask()
		{
			_activated = true;
			UpdateMarkerPositions();
		}

		public override void ClaimReward()
		{
			base.ClaimReward();
			_activated = false;
		}

		private void UpdateMarkerPositions()
		{
			_markerPositions = new List<Vector3>();
			var buildings = FindObjectsOfType<AbilityHolderEnvironment>();
			if (buildings.Length > 0)
			{
				var neededBuilding = buildings.Where(b => b.AbilityId == _abilityId).OrderBy(b =>
					Vector3.Distance(b.transform.position,
						GameplayManager.Instance.CurrentCharacter.transform.position)).FirstOrDefault();
				if (neededBuilding != null)
				{
					_markerPositions.Add(neededBuilding.MarkerPoint.position);
				}
			}
		}

		public override List<Vector3> GetMarkersPositions()
		{
			if (GetTaskInfo().ProgressCount >= 1)
				return new List<Vector3>();

			var currentAbilities =
				GameplayManager.Instance.CurrentCharacter.CharacterAbilitiesHandler.GetCurrentAbilities();
			if (currentAbilities.Any(a => a.Ability.AbilityId == _abilityId))
			{
				return new List<Vector3>();
			}
			else
			{
				return _markerPositions;
			}
		}
	}
}