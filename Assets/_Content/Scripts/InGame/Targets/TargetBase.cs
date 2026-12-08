using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.Targets
{
	public abstract class TargetBase: MonoBehaviour, ITarget
	{		
		[SerializeField] protected TargetIndicator _targetIndicator;
		[SerializeField] [ReadOnly] protected bool _isInteracting;
		[SerializeField] [ReadOnly] protected bool _canInteract;
		public TargetIndicator TargetIndicator => _targetIndicator;
		public bool CanInteract => _canInteract;
		public bool IsInteracting => _isInteracting;
		public GameObject GO => gameObject;
		public Transform Transform => transform;

		public abstract void StartInteraction(float time);

		public abstract void FinishInteraction();

		public abstract void Interact();

	}
}