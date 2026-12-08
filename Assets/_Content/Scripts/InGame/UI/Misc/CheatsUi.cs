using _Content.Data;
using _Content.InGame.Character;
using _Content.InGame.Managers;
using Common.UI;
using UnityEngine;

namespace _Content.InGame.UI.Misc
{
	public class CheatsUi: UIViewWrapper
	{
		[SerializeField] private int _moneyToAdd = 1000;
		[SerializeField] private CanvasGroup _mainCanvas;
		private int _counter;
		private bool _canShowView;

		protected override void OnAwake()
		{
			base.OnAwake();
			_canShowView = gameObject.activeSelf;
		}

		public override void ShowView(bool force = false)
		{
			if (_canShowView)
				base.ShowView(force);
		}

		public void OnTap()
		{
			_counter++;
			if (_counter >= 3)
			{
				_counter = 0;
				if (_mainCanvas.alpha > 0.99f)
					_mainCanvas.alpha = 0f;
				else
				{
					_mainCanvas.alpha = 1f;
				}
			}
		}

		public void OnAddMoney()
		{
			PlayerData.Instance.AddMoney(_moneyToAdd);
		}

		public void FillTreasures()
		{
			var characterInv = FindObjectOfType<CharacterInventory>();
			if (characterInv != null)
			{
				characterInv.AddChests(int.MaxValue);
			}
		}

		public void ClearData()
		{
			PlayerData.NewSave();
		}
	}
}