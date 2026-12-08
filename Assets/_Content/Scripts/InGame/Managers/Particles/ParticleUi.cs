using UnityEngine;

namespace _Content.InGame.Managers
{
	[RequireComponent(typeof(RectTransform))]
	public class ParticleUi : MonoBehaviour
	{
		private string _id;
		private RectTransform _rectTransform;
		public string ID => _id;

		public RectTransform RectTransform => _rectTransform;

		private void Awake()
		{
			_rectTransform = GetComponent<RectTransform>();
		}

		public void Initialize(string id)
		{
			_id = id;
		}
	}
}