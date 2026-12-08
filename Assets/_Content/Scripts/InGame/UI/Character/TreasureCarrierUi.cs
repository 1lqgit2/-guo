using _Content.InGame.Character;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using DG.Tweening;
using Opsive.Shared.Events;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public class TreasureCarrierUi : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private TextMeshProUGUI _treasuresText;
		private CharacterInventory _characterInventory;
		private bool _shown;

		private void Awake()
		{
			_characterInventory = GetComponentInParent<CharacterInventory>();
			//_canvasGroup.alpha = 0f;
			_shown = true;
			//transform.SetParent(null);
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent<int>(InGameEvents.ChestsUpdated, OnChestsUpdated);
			EventHandler.RegisterEvent(InGameEvents.MaxChestsUpdated, OnMaxChestsUpdated);
			UpdateInfo();
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent<int>(InGameEvents.ChestsUpdated, OnChestsUpdated);
			EventHandler.UnregisterEvent(InGameEvents.MaxChestsUpdated, OnMaxChestsUpdated);
		}

		private void OnMaxChestsUpdated()
		{
			UpdateInfo();
		}

		private void OnChestsUpdated(int count)
		{
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var current = _characterInventory.GetCurrentTreasuresCount();
			var max = _characterInventory.GetMaxTreasuresCount();
			/*if (_characterInventory.GetCurrentTreasuresCount() != 0 && !_shown)
			{
				_canvasGroup.DOKill();
				_canvasGroup.DOFade(1f, 0.5f);
				_shown = true;
			}
			else if (_characterInventory.GetCurrentTreasuresCount() == 0 && _shown)
			{
				_canvasGroup.DOKill();
				_canvasGroup.alpha = 0f;
				_shown = false;
			}*/

			_treasuresText.text = $"{current}/{max}";
		}
	}
}