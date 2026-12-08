using _Content.InGame.Level;
using TMPro;
using UnityEngine;

namespace _Content.InGame.UI.Level
{
	public class EnvironmentCostUi: MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _cost;
		private BuildingBase _buildingBase;

		private void Awake()
		{
			_buildingBase = GetComponentInParent<BuildingBase>();
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			var cost = _buildingBase.Cost;
			_cost.text = $"{cost} <sprite name=\"Icon_Chest\">";
		}
	}
}