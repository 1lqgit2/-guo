using System;
using _Content.Data;
using _Content.InGame.Character;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class Chest : MonoBehaviour, IDroppable
	{
		[SerializeField] private int _chestsAmount;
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
				if (characterInventory.AddChests(_chestsAmount) > 0)
				{
					transform.SetParent(characterInventory.transform);
					_onDestroyFeedback?.PlayFeedbacks();
					DOVirtual.DelayedCall(0.1f, () => Destroy(gameObject));
					_interacted = true;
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
			_chestsAmount = count;
		}
	}
}