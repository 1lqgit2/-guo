using System;
using System.Collections.Generic;
using _Content.InGame.Managers;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public class CharacterAbilityTimersUi: UIViewWrapper
	{
		[SerializeField] private List<AbilityCooldownUi> _abilityTimers;
		private float _updateTime;

		protected override void Update()
		{
			base.Update();
			if (_shown)
			{
				if (Time.time >= _updateTime)
				{
					UpdateInfo();
					_updateTime = Time.time + 0.2f;
				}
			}
		}

		public override void ShowView(bool force = false)
		{
			base.ShowView(force);
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var character = GameplayManager.Instance.CurrentCharacter;
			if (character != null)
			{
				var abilities = character.CharacterAbilitiesHandler.GetCurrentAbilities();
				for (int i = 0; i < _abilityTimers.Count; i++)
				{
					var btn = _abilityTimers[i];
					if (i < abilities.Count)
					{
						if (!btn.Shown)
							btn.Show();
						btn.UpdateAbility(abilities[i].Ability, abilities[i].CooldownTimer);
					}
					else
					{
						if (btn.Shown)
							btn.Hide();
					}
				}
			}
		}
	}
}