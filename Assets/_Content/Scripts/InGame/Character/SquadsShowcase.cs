using System.Collections.Generic;
using System.Linq;
using Base;
using DG.Tweening;
using UnityEngine;

namespace _Content.InGame.Character
{
	public class SquadsShowcase : Singleton<SquadsShowcase>
	{
		[SerializeField] private Camera _camera;
		[SerializeField] private List<SquadShowcase> _squadShowcases;

		protected override void OnAwake()
		{
			base.OnAwake();
			_squadShowcases.AddRange(GetComponentsInChildren<SquadShowcase>());
			DisableCamera();
		}

		public void ShowSquad(int squadId)
		{
			var squadShowcase = _squadShowcases.FirstOrDefault(s => s.SquadId == squadId);
			if (squadShowcase == null)
				squadShowcase = _squadShowcases.FirstOrDefault();
			_camera.transform.DOMoveX(squadShowcase.transform.position.x, 0.25f);
		}

		public void EnableCamera()
		{
			_camera.gameObject.SetActive(true);
		}
		public void DisableCamera()
		{
			_camera.gameObject.SetActive(false);
		}
	}
}