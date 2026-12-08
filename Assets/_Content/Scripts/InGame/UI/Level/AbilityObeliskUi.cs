using System;
using System.Linq;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Common.UI;
using TMPro;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.UI.Level
{
	public class AbilityObeliskUi : UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _abilityDescription;
		private string _currentAbilityId;

		public void SetAbility(string abilityId)
		{
			var abilityBase = GameplayManager.Instance.AbilityPrefabs.FirstOrDefault(a => a.AbilityId == abilityId);
			if (abilityBase == null)
				return;
			
			_abilityDescription.text = $"获得 <color=#00D2FF>{abilityBase.AbilityCaption}</color> <sprite name=\"{abilityBase.AbilityUiIconName}\"> 技能{Environment.NewLine}可在战斗中使用";
			_currentAbilityId = abilityBase.AbilityId;
		}

		public void TakeAbilityButtonClick()
		{
			var character = GameplayManager.Instance.CurrentCharacter;
			if (character != null)
				character.CharacterAbilitiesHandler.SetAbilityById(_currentAbilityId);
			
			EventHandler.ExecuteEvent(InGameEvents.AbilityTaken, _currentAbilityId);
			UIManager.Instance.HideView<AbilityObeliskUi>();
			UIManager.Instance.ShowViewIfHidden<TasksUi>();
			CameraManager.Instance.SetMovementCamera();
		}
	}
}