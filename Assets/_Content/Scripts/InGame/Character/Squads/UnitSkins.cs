using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Content.InGame.Character.Squads
{
	public class UnitSkins : MonoBehaviour
	{
		[Serializable]
		private class UnitSkinInfo
		{
			public string SkinId;
			public int AnimatorSkinId;
			public List<GameObject> ActiveObjects;
		}

		[SerializeField] private Outline _outline;
		[SerializeField] private List<UnitSkinInfo> _skinInfos;
		private string _currentSkin;
		public string CurrentSkin => _currentSkin;
		public List<string> SkinIds => _skinInfos.Select(s => s.SkinId).ToList();

		public void SetSkin(string skinId)
		{
			var unitSkinInfo = _skinInfos.FirstOrDefault(s => s.SkinId.Equals(skinId));
			if (unitSkinInfo == null)
				return;

			_currentSkin = skinId;
			foreach (var skinInfo in _skinInfos)
			{
				skinInfo.ActiveObjects.ForEach(o => o.SetActive(false));
			}

			unitSkinInfo.ActiveObjects.ForEach(o => o.SetActive(true));
			if (_outline != null)
				_outline.UpdateRenderers();
		}

		public int GetAnimatorSkinId(string skinId)
		{
			var unitSkinInfo = _skinInfos.FirstOrDefault(s => s.SkinId.Equals(skinId));
			if (unitSkinInfo == null)
				return 1;

			return unitSkinInfo.AnimatorSkinId;
		}
	}
}