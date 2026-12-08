using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class SnakeFormation : FormationBase
	{
		[SerializeField] private float _offset = 3f;
		[SerializeField] private Transform _firstPosition;
		[SerializeField] private int _width;
		private List<PositionMarker> _markers;
		private Vector3 _lastPosition;
		private float _lastFirstRotationAngle;
		private Vector3 _lastDirection;
		private Vector3 _rightVector;
		public event Action RightVectorChanged;

		private void Start()
		{
			Initialize();
		}

		public override IEnumerable<Vector3> EvaluatePoints()
		{
			foreach (var marker in _markers)
			{
				yield return marker.Position;
			}
		}

		public override IEnumerable<Vector3> EvaluatePoints(Vector3 center, int amount)
		{
			var currentLineAmount = 0;
			var markers = _markers.ToList();
			markers.Reverse();
			for (int i = 0; i < amount; i++)
			{
				var line = i / _width;
				var marker = markers[line * 3];
				var markerStart = marker.Position +
				                  Quaternion.Euler(0f, marker.Rotation, 0f) * Vector3.left * Spread * _width / 2f;
				yield return markerStart + Quaternion.Euler(0f, marker.Rotation, 0f) * Vector3.right * Spread * i;
			}
		}

		public override IEnumerable<PositionMarker> EvaluatePositionMarkers(int amount, bool rotate = true)
		{
			var markers = _markers.ToList();
			markers.Reverse();
			for (int i = 0; i < amount; i++)
			{
				var line = i / _width;
				var width = Mathf.Min(_width, amount - line * _width);
				var numberInLine = i - line * _width;
				var marker = markers[line * 6];
				var rotation = rotate ? Quaternion.Euler(0f, marker.Rotation, 0f) : Quaternion.identity;
				var markerStart = marker.Position +
				                  rotation * (-_rightVector) * Spread * (width / 2f - 0.5f);
				var pos = markerStart + rotation * _rightVector * Spread * numberInLine;
				yield return new PositionMarker(pos, marker.Rotation);
			}
		}

		private void Initialize()
		{
			_lastPosition = transform.position;
			_lastDirection = transform.forward;
			_lastFirstRotationAngle = 0f;
			_rightVector = Vector3.right;
			CreateMarkers();
		}

		private void CreateMarkers()
		{
			_markers = new List<PositionMarker>();
			var lastPosition = _firstPosition.position;
			for (int i = 0; i < 50; i++)
			{
				_markers.Add(new PositionMarker(lastPosition, _lastFirstRotationAngle));
				lastPosition = lastPosition + Vector3.back * 1f;
			}

			_markers.Reverse();
		}

		private void FixedUpdate()
		{
			var dif = transform.position - _lastPosition;
			dif.y = 0;
			var distance = dif.magnitude;
			if (Time.timeScale > 0.999f && distance > 1f)
			{
				var position = GetPosition();
				var rotation = GetRotation();

				_markers.Add(new PositionMarker(position, rotation));
				_markers.RemoveAt(0);
				/*if (Vector3.Angle(_lastDirection, dif.normalized) > 90f)
				{
					_rightVector = -_rightVector;
					RightVectorChanged?.Invoke();
				}*/
				_lastPosition = transform.position;
				_lastDirection = dif.normalized;
				_lastFirstRotationAngle = _firstPosition.eulerAngles.y;
			}
		}

		private Vector3 GetPosition()
		{
			/*if (_lastFirstRotationAngle > 315 || _lastFirstRotationAngle <= 45)
			{
				return transform.position + Vector3.back * _offset;
			}
			else if (_lastFirstRotationAngle > 45f && _lastFirstRotationAngle <= 135)
			{
				return transform.position + Vector3.left * _offset;
			}
			else if (_lastFirstRotationAngle > 135 && _lastFirstRotationAngle <= 225)
			{
				return transform.position + Vector3.forward * _offset;
			}
			else
			{
				return transform.position + Vector3.right * _offset;
			}*/
			return _firstPosition.position;
		}

		private float GetRotation()
		{
			return transform.eulerAngles.y;
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.yellow;
			if (_markers != null)
			{
				foreach (var marker in _markers)
				{
					Gizmos.DrawCube(marker.Position + new Vector3(0, 0.1f, 0), Vector3.one * 0.2f);
					GizmosExtend.DrawArrow(marker.Position, Quaternion.Euler(0f, marker.Rotation, 0f) * Vector3.forward,
						Color.red);
				}
			}
		}
	}
}