using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Level
{
	public class SightOptionUi : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _optionText;
		[SerializeField] private Image _optionBackground;
		private int _optionId;
		private LevelSightUi _levelSightUi;
		private string _resultDescr;
		private TMP_SpriteAsset _spriteAsset;

		public void Initialize(LevelSightUi levelSightUi, string optionDescription, int optionId,
			Sprite optionButtonBackgroundSprite, string resultDescription,
			TMP_SpriteAsset spriteAsset)
		{
			_spriteAsset = spriteAsset;
			_resultDescr = resultDescription;
			_levelSightUi = levelSightUi;
			_optionId = optionId;
			_optionText.text = optionDescription;
			if (optionButtonBackgroundSprite != null)
				_optionBackground.sprite = optionButtonBackgroundSprite;
		}

		public void OnOptionClicked()
		{
			_levelSightUi.OptionClick(_optionId, _resultDescr, _spriteAsset);
		}
	}
}