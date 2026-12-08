using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using NaughtyAttributes;
using TRavljen.UnitFormation;
using TRavljen.UnitFormation.Formations;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class SquadFormation : MonoBehaviour
	{
		[Serializable]
		private class SnakeFormationSettings
		{
			public int UnitsCount = 1;
			public int SnakeUnitsInRow = 3;
			public float SpacingInRow = 1.4f;
			public float SpacingColumns = 1.5f;
		}
		private enum FormationType
		{
			Circular,
			Rectangle,
			Snake
		}
		[OnValueChanged("OnValueChangedCallback")]
		[SerializeField] private FormationType _formationType;
		[OnValueChanged("OnValueChangedCallback")]
		[SerializeField]
		private float _spacing = 1f;
		[OnValueChanged("OnValueChangedCallback")]
		[SerializeField] [ShowIf("_formationType", FormationType.Rectangle)] private int _widthMaxInRow;
		/*[OnValueChanged("OnValueChangedCallback")]
		[SerializeField] [ShowIf("_formationType", FormationType.Snake)] private int _snakeUnitsInRow = 3;
		[OnValueChanged("OnValueChangedCallback")]
		[SerializeField] [ShowIf("_formationType", FormationType.Snake)] private float _spacingColumns = 2f;*/

		[OnValueChanged("OnValueChangedCallback")] [SerializeField] [ShowIf("_formationType", FormationType.Snake)]
		private List<SnakeFormationSettings> _snakeFormationSettings;

		private IFormation _currentFormation;
		private List<PositionMarker> _markers;
		private Vector3 _lastPosition;
		private float _lastRotation;
		private float _spacingForMarkers;
		private SnakeFormationSettings _lastSnakeSettings;

		private void Awake()
		{
			_currentFormation = GetCurrentFormation();
			_lastPosition = transform.position;
			_lastRotation = 0f;
			_spacingForMarkers = 0.2f;
			CreateMarkers();
		}

		private void CreateMarkers()
		{
			_markers = new List<PositionMarker>();
			var lastPosition = transform.position;
			for (int i = 0; i < 300; i++)
			{
				_markers.Add(new PositionMarker(lastPosition, 0f));
				lastPosition = lastPosition - transform.forward * _spacingForMarkers;
			}

			_markers.Reverse();
		}

		private void FixedUpdate()
		{
			var dif = transform.position - _lastPosition;
			dif.y = 0;
			var distance = dif.magnitude;
			if (Time.timeScale > 0.999f && distance > _spacingForMarkers)
			{
				var position = transform.position;
				var rotation = transform.eulerAngles.y;

				_markers.Add(new PositionMarker(position, rotation));
				_markers.RemoveAt(0);
				_lastPosition = position;
				_lastRotation = rotation;
			}
		}

		public List<Vector3> GetPositions(int count, Vector3 centerOfFormation, float angle)
		{
			var formation = _currentFormation;
			List<Vector3> positions;
			if (_formationType == FormationType.Snake)
			{
				positions = GetSnakeAlignedPositions(count);
			}
			else
			{
				positions = FormationPositioner.GetAlignedPositions(count, formation, centerOfFormation, angle);
			}

			return positions;
		}

		public float GetDepth(int count)
		{
			var formation = _currentFormation;
			float depth = 1f;
			if (_formationType == FormationType.Snake)
			{
				depth = GetSnakeDepth(count);
			}
			
			return depth;
		}

		private float GetSnakeDepth(int count)
		{
			_lastSnakeSettings = _snakeFormationSettings.LastOrDefault(set => set.UnitsCount <= count);
			
			if (_lastSnakeSettings == null)
			{
				_lastSnakeSettings = _snakeFormationSettings.FirstOrDefault();
			}
			var rows = Mathf.CeilToInt(count / (float)_lastSnakeSettings.SnakeUnitsInRow);
			return _lastSnakeSettings.SpacingInRow * rows;
		}

		private List<Vector3> GetSnakeAlignedPositions(int count)
		{
			_lastSnakeSettings = _snakeFormationSettings.LastOrDefault(set => set.UnitsCount <= count);
			if (_lastSnakeSettings == null)
			{
				_lastSnakeSettings = _snakeFormationSettings.FirstOrDefault();
			}
			_currentFormation = GetCurrentFormation();
			var positions = _currentFormation.GetPositions(count);
			var resultPositions = new List<Vector3>();
			if (_markers == null)
				CreateMarkers();
			var markers = _markers.ToList();
			markers.Reverse();
			int markerIndex = 0;
			var lastRow = 0;
			for (int i = 0; i < positions.Count; i++)
			{
				var row = i / _lastSnakeSettings.SnakeUnitsInRow;
				if (lastRow != row)
				{
					var dif = 0f;
					var startIndex = markerIndex;
					var j = 0;
					while (dif < _lastSnakeSettings.SpacingInRow)
					{
						j++;
						var index = startIndex + j;
						if (index >= markers.Count)
						{
							markerIndex = markers.Count - 1;
							break;
						}

						if (Vector3.Distance(markers[startIndex].Position,markers[index].Position) >= _lastSnakeSettings.SpacingColumns - 0.1f)
						{
							markerIndex = index;
							break;
						}
					}

					lastRow = row;
				}
				var marker = markers[markerIndex];
				var position = positions[i];
				position.z = 0f;
				resultPositions.Add(marker.Position + Quaternion.Euler(0f, marker.Rotation, 0f) * position);
			}

			return resultPositions;
		}

		private void OnValueChangedCallback()
		{
			_currentFormation = GetCurrentFormation();
		}

		private IFormation GetCurrentFormation()
		{
			IFormation formation;
			switch (_formationType)
			{
				case FormationType.Circular:
					formation = CreateCircularFormation();
					break;
				case FormationType.Snake:
					formation = CreateSnakeFormation();
					break;
				
				case FormationType.Rectangle:
				default:
					formation = CreateRectangularFormation();
					break;
			}

			return formation;
		}

		private IFormation CreateSnakeFormation()
		{
			return new SnakeLinesFormation(_lastSnakeSettings?.SnakeUnitsInRow ?? 3, _lastSnakeSettings?.SpacingInRow ?? 1.4f);
		}

		private IFormation CreateCircularFormation()
		{
			return new CircleFormation(_spacing);
		}

		private IFormation CreateRectangularFormation()
		{
			return new RectangleFormation(_widthMaxInRow, _spacing, true);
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

			if (Application.isEditor && Application.isPlaying)
			{
				var positions = GetPositions(20, transform.position, transform.eulerAngles.y);
				foreach (var pos in positions)
				{
					Gizmos.DrawCube(pos + new Vector3(0, 0.5f, 0), Vector3.one);
				}
			}
		}

		public void Reset()
		{
			CreateMarkers();
		}
	}
}