using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public abstract class SquadUpgradesBaseUi : MonoBehaviour
	{
		public abstract int SquadId { get; }
		public virtual void Show()
		{
			gameObject.SetActive(true);
		}

		public virtual void Hide()
		{
			gameObject.SetActive(false);
		}

		public abstract void UpdateInfo();
	}
}