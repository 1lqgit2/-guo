using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame.Character.Abilities
{
	public abstract class AbilityBase : MonoBehaviour
	{
		[Header("Common")] [SerializeField] private string _abilityId;
		[SerializeField] private string _abilityCaption;
		[SerializeField] private string _abilityDescription;
		[SerializeField] private string _abilityUiIconName;
		[SerializeField] private Sprite _abilityIcon;
		[SerializeField] private float _abilityTime = 100f;
		[SerializeField] private bool _canBeUsedOnlyInBattle = true;
		[SerializeField] protected MMF_Player _abilityUseFeedback;

		protected CharacterAbilitiesHandler _characterAbilityHandler;
		public string AbilityUiIconName => _abilityUiIconName;
		public string AbilityId => _abilityId;
		public string AbilityCaption => _abilityCaption;
		public string AbilityDescription => _abilityDescription;
		public Sprite AbilityIcon => _abilityIcon;
		public float AbilityTime => _abilityTime;
		public bool CanBeUseOnlyInBattle => _canBeUsedOnlyInBattle;

		public abstract void UpdateAbility(float deltaTime);
		public abstract void ApplyAbility();
		public abstract bool CanApplyAbility();

		public void Initialize(CharacterAbilitiesHandler characterAbilitiesHandler)
		{
			_characterAbilityHandler = characterAbilitiesHandler;
			_abilityUseFeedback?.Initialization(gameObject);
		}

		public abstract float GetCooldownRatio();
	}
}