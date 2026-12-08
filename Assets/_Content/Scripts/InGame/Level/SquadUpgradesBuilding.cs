using _Content.InGame.Managers;
using _Content.InGame.UI.Character;
using _Content.InGame.UI.Level;
using Common;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class SquadUpgradesBuilding : BuildingBase
	{
		[SerializeField] private ChildTrigger _areaTrigger;

		protected override void OnEnable()
		{
			base.OnEnable();
			_areaTrigger.TriggerEntered += TriggerEntered;
			_areaTrigger.TriggerExit += TriggerExit;
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			_areaTrigger.TriggerEntered -= TriggerEntered;
			_areaTrigger.TriggerExit -= TriggerExit;
		}

		private void TriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseUpgrades();
			if (_environmentBuildInThisFrame)
				_environmentBuildInThisFrame = false;
		}


		private void TriggerEntered(Collider other)
		{
			if (_environmentBuildInThisFrame)
				return;

			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			OpenUpgrades();
		}

		private void OpenUpgrades()
		{
			UIManager.Instance.ShowView<PlayerUnitUpgradesUi>();
			UIManager.Instance.HideView<TasksUi>();
		}

		private void CloseUpgrades()
		{
			UIManager.Instance.HideView<PlayerUnitUpgradesUi>();
			UIManager.Instance.ShowView<TasksUi>();
		}
	}
}