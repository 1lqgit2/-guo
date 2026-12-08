using _Content.Data;
using _Content.InGame.Character;
using _Content.InGame.Events;
using DG.Tweening;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class GoldBag: MonoBehaviour, IDroppable
	{
		[SerializeField] [ReadOnly] private int _goldAmount;
		[SerializeField] private LayerMask _interactionMask;
		[SerializeField] private MMF_Player _onDestroyFeedback;
		private bool _interacted;
		private DropObject _drop;
		private DropObject _dropObject;

		private void Awake()
		{
			_dropObject = GetComponent<DropObject>();
			_onDestroyFeedback?.Initialization(gameObject);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (!_interactionMask.Contains(other.gameObject.layer))
				return;

			OnInteraction(other);
		}
		private void OnTriggerStay(Collider other)
		{
			if (_interacted)
				return;
			
			if (!_interactionMask.Contains(other.gameObject.layer))
				return;

			OnInteraction(other);
		}

		private void OnInteraction(Collider other)
		{
			if (!CanInteract())
				return;

			if (_interacted)
				return;

			var characterInventory = other.GetComponent<CharacterInventory>() ??
			                         other.GetComponentInParent<CharacterInventory>();
			if (characterInventory != null)
			{
				if (characterInventory.AddMoney(_goldAmount) > 0)
				{
					_onDestroyFeedback?.PlayFeedbacks();
					DOVirtual.DelayedCall(0.1f, () => Destroy(gameObject));
					_interacted = true;
					EventHandler.ExecuteEvent(InGameEvents.BagOfGoldCollected);
				}
			}
		}

		private bool CanInteract()
		{
			if (_dropObject != null)
				return _dropObject.Dropped;

			return true;
		}

		public void SetCount(int count)
		{
			_goldAmount = count;
		}
	}
}