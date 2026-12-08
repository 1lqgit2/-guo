using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class LevelPointOfInterest: MonoBehaviour
	{
		[SerializeField] protected int _playerLevelToUnlock;
		[SerializeField] private ChildTrigger _areaTrigger;
		
		protected virtual void OnEnable()
		{
			_areaTrigger.TriggerEntered += TriggerEntered;
			_areaTrigger.TriggerExit += TriggerExit;
		}

		protected virtual void OnDisable()
		{
			_areaTrigger.TriggerEntered -= TriggerEntered;
			_areaTrigger.TriggerExit -= TriggerExit;
		}

		protected virtual void TriggerEntered(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			var currentLevel = GameplayManager.Instance.GetCurrentPlayersLevel();
			if (_playerLevelToUnlock > currentLevel)
			{
				var messageUi = UIManager.Instance.GetView<MessageUi>();
				messageUi.SetMessage(string.Format(UIManager.Instance.NeedPlayersLevelMessage, _playerLevelToUnlock));
				UIManager.Instance.ShowViewIfHidden<MessageUi>();
				return;
			}
		}
		
		protected virtual void TriggerExit(Collider other)
		{
			/*var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseMarket();
			if (_needExitForTriggerWork)
				_needExitForTriggerWork = false;*/
		}
	}
}