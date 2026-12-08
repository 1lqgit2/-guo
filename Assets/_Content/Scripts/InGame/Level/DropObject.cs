using DG.Tweening;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class DropObject : MonoBehaviour
	{
		[SerializeField] [Header("Drop")] private AnimationCurve _xzCurve;
		[SerializeField] [Header("Drop")] private AnimationCurve _yCurve;
		[SerializeField] [Header("Drop")] private float _time;
		private bool _dropped;
		private IDroppable _droppable;

		public bool Dropped => _dropped;

		private void Awake()
		{
			_droppable = GetComponent<IDroppable>();
		}
		public void Drop(int count, Vector3 start, Vector3 destination)
		{
			_droppable.SetCount(count);
			transform.DOMoveX(destination.x, _time)
				.SetEase(_xzCurve);
			transform.DOMoveZ(destination.z, _time)
				.SetEase(_xzCurve);
			transform.DOMoveY(4f, _time)
				.SetEase(_yCurve)
				.OnComplete(() =>
				{
					_dropped = true;
				});
		}
	}
}