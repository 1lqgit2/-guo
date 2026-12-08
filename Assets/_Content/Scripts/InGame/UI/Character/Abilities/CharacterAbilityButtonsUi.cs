using System.Collections.Generic;
using _Content.InGame.Managers;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public class CharacterAbilityButtonsUi : UIViewWrapper
	{
		[SerializeField] private List<AbilityButtonUi> _abilityButtons;
		private float _updateTime;

		protected override void Update()
		{
			base.Update();
			if (_shown)
			{
				if (Time.time >= _updateTime)
				{
					UpdateInfo();
					_updateTime = Time.time + 0.05f;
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
				for (int i = 0; i < _abilityButtons.Count; i++)
				{
					var btn = _abilityButtons[i];
					if (i < abilities.Count)
					{
						if (!btn.Shown)
							btn.Show();
						btn.UpdateAbility(abilities[i].Ability);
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