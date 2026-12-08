using System.Collections.Generic;
using System.Linq;
using Base;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class UIManager : Singleton<UIManager>
	{
		[SerializeField] private string _needCastleUpgradeMessage;
		[SerializeField] private string _fullTreasuresMessage;
		[SerializeField] private string _zeroTreasuresMessage;
		[SerializeField] private string _needPlayersLevelMessage;
		[SerializeField] private string _canUseAbilityOnlyInBattle;
		[SerializeField] private Transform _canvasRoot;
		private List<UIViewWrapper> _views;

		public string ZeroTreasuresMessage => _zeroTreasuresMessage;
		public string CanUseAbilityOnlyInBattle => _canUseAbilityOnlyInBattle;
		public string NeedCastleUpgradeMessage => _needCastleUpgradeMessage;
		public string FullTreasuresMessage => _fullTreasuresMessage;
		public string NeedPlayersLevelMessage => _needPlayersLevelMessage;

		private void OnEnable()
		{
			_views = _canvasRoot.GetComponentsInChildren<UIViewWrapper>(true).ToList();
			Initialize();
		}

		private void Initialize()
		{
			foreach (var view in _views)
				view.HideView(true);
		}

		public void ShowViewIfHidden<T>(bool force = false) where T : UIViewWrapper
		{
			var view = GetView<T>();
			if (view != null)
			{
				if (!view.IsShown)
					view.ShowView(force);
			}
		}
		
		public void ShowView<T>(bool force = false) where T : UIViewWrapper
		{
			var view = GetView<T>();
			if (view != null)
				view.ShowView(force);
		}

		public void HideView<T>(bool force = false) where T : UIViewWrapper
		{
			var view = GetView<T>();
			if (view != null)
				view.HideView(force);
		}

		public T GetView<T>() where T : UIViewWrapper
		{
			foreach (var view in _views)
			{
				if (view is T tView)
				{
					return tView;
				}
			}

			return null;
		}
	}
}