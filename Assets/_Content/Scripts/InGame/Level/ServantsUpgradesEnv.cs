using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class ServantsUpgradesEnv: BuildingBase
	{
		[SerializeField] private ChildTrigger _areaTrigger;
		private bool _needExitForTriggerWork;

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

		private void Update()
		{
			if (_environmentBuildInThisFrame && (Time.time - _buildTime) > 0.1f)
			{
				_environmentBuildInThisFrame = false;
			}
		}

		private void TriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseUpgrades();
			if (_needExitForTriggerWork)
				_needExitForTriggerWork = false;
		}


		private void TriggerEntered(Collider other)
		{
			if (_environmentBuildInThisFrame)
			{
				_environmentBuildInThisFrame = false;
				_needExitForTriggerWork = true;
			}

			if (_needExitForTriggerWork)
				return;

			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			OpenUpgrades();
		}

		private void OpenUpgrades()
		{
			UIManager.Instance.ShowView<ServantsUpgradeUi>();
			UIManager.Instance.HideView<TasksUi>();
		}

		private void CloseUpgrades()
		{
			UIManager.Instance.HideView<ServantsUpgradeUi>();
			UIManager.Instance.ShowView<TasksUi>();
		}

		public override bool CanShowBuild()
		{
			return true;
		}
	}
}