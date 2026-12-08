using System.Linq;
using NaughtyAttributes;
using UnityEngine;
#if UNITY_EDITOR_64
using _Content.InGame.Character.Squads;
using UnityEditor;
#endif

namespace _Content.InGame.Enemies
{
	[CreateAssetMenu(menuName = "Enemies/Squad Data")]
	public class EnemySquadData : ScriptableObject
	{
		[SerializeField] private int _unitsMaxCount;

		[SerializeField] [Dropdown("GetUnitsTypes")]
		private string _unitTypeId;

		[SerializeField] [Dropdown("GetUnitsSkins")]
		private string _unitSkinId;

		public int UnitsMaxCount => _unitsMaxCount;

		public string UnitTypeId => _unitTypeId;

		public string UnitSkinId => _unitSkinId;

		protected DropdownList<string> GetUnitsTypes()
		{
#if UNITY_EDITOR_64
			var result = new DropdownList<string>();
			string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/_Content/Prefabs" });

			foreach (var guid in guids)
			{
				var path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
				var unit = go.GetComponent<Unit>();
				if (unit != null && !unit.PlayerUnit)
				{
					result.Add(unit.UnitId, unit.UnitId);
				}
			}

			if (!result.Any())
			{
				result.Add("Empty", "empty");
			}

			return result;
#else
			return new DropdownList<string>();
#endif
		}

		protected DropdownList<string> GetUnitsSkins()
		{
#if UNITY_EDITOR_64
			var result = new DropdownList<string>();
			if (string.IsNullOrEmpty(_unitTypeId))
				return result;

			string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/_Content/Prefabs" });

			foreach (var guid in guids)
			{
				var path = AssetDatabase.GUIDToAssetPath(guid);
				GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
				var unit = go.GetComponent<Unit>();
				if (unit != null && unit.UnitId == _unitTypeId)
				{
					var skins = unit.GetComponent<UnitSkins>();
					if (skins != null)
					{
						var skinIds = skins.SkinIds;
						foreach (var skinId in skinIds)
						{
							result.Add(skinId, skinId);
						}
					}
				}
			}

			if (!result.Any())
			{
				result.Add("default", "default");
			}

			return result;
#else
			return new DropdownList<string>();
#endif
		}

		public float GetDamageMultiplier()
		{
			return 1f;
		}
	}
}