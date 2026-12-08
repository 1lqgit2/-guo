using System.Collections.Generic;
using _Content.Data;
using _Content.InGame.Level;
using _Content.InGame.Managers;
using Common.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class LevelSightUi : UIViewWrapper
	{
		[SerializeField] private TextMeshProUGUI _descriptionText;
		[SerializeField] private TextMeshProUGUI _resultText;
		[SerializeField] private CanvasGroup _resultCanvasGroup;
		[SerializeField] private CanvasGroup _buttonsCanvasGroup;
		[SerializeField] private CanvasGroup _descriptionCanvasGroup;
		[SerializeField] private RectTransform _resultRectTransform;
		[SerializeField] private Vector2 _resultStartEndY;
		[SerializeField] private List<SightOptionUi> _optionsUi;
		[SerializeField] private float _delayToHideOnResult = 3f;
		private string _currentSightId;

		public override void ShowView(bool force = false)
		{
			_resultCanvasGroup.alpha = 0f;
			_buttonsCanvasGroup.alpha = 1f;
			_descriptionCanvasGroup.alpha = 1f;
			base.ShowView(force);
		}

		public void SetSight(LevelSight sight)
		{
			_currentSightId = sight.SightId;
			_descriptionText.text = sight.Description.Replace("\\n", "\n");

			for (int i = 0; i < _optionsUi.Count; i++)
			{
				var optionUi = _optionsUi[i];
				if (i < sight.Options.Count)
				{
					optionUi.gameObject.SetActive(true);
					var option = sight.Options[i];
					optionUi.Initialize(this, option.Description, i, option.ButtonBackgroundSprite,
						option.ResultDescription, option.ResultDescriptionSpriteAsset);
				}
				else
				{
					optionUi.gameObject.SetActive(false);
				}
			}
		}

		public void OptionClick(int optionId, string resultDescr, TMP_SpriteAsset spriteAsset)
		{
			PlayerData.Instance.SightVisit(GameplayManager.Instance.CountryId, _currentSightId, optionId);
			_resultText.text = resultDescr;
			if (spriteAsset != null)
				_resultText.spriteAsset = spriteAsset;
			_buttonsCanvasGroup.DOFade(0f, 0.2f);
			_descriptionCanvasGroup.DOFade(0f, 0.2f);
			_resultCanvasGroup.DOFade(1f, 0.2f);
			
			var pos = _resultRectTransform.anchoredPosition;
			pos.y = _resultStartEndY.x;
			_resultRectTransform.anchoredPosition = pos;
			
			_resultRectTransform.DOAnchorPosY(_resultStartEndY.y, 0.5f);
			DOVirtual.DelayedCall(_delayToHideOnResult, () =>
			{
				HideView();
				UIManager.Instance.ShowViewIfHidden<TasksUi>();
			});
		}
	}
}