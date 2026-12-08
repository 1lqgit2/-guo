using UnityEngine;

namespace _Content.InGame.Targets
{
	public interface ITarget
	{
		GameObject GO { get; }
		Transform Transform { get; }
		TargetIndicator TargetIndicator { get; }
		bool CanInteract { get; }
		bool IsInteracting { get; }
		void StartInteraction(float time);
		void FinishInteraction();
		void Interact();
	}
}