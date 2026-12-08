using System.Collections.Generic;
using System.Linq;
using _Content.InGame.Character.Squads;
using Kit;
using UnityEngine;

namespace _Content.InGame.Formations
{
	public class CharacterSquadsFormation: MonoBehaviour
	{
		[SerializeField] private float _firstSquadOffset = 0.8f;
		private List<PositionMarker> _markers;
		private Vector3 _lastPosition;
		private float _lastRotation;
		private float _spacingForMarkers;
		
		private void Awake()
		{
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
				lastPosition = lastPosition + Vector3.back * _spacingForMarkers;
			}

			_markers.Reverse();
		}

		public void Reset()
		{
			_lastPosition = transform.position;
			_lastRotation = 0f;
			CreateMarkers();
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

		public List<PositionMarker> GetSquadsPositions(List<SquadBase> squads)
		{
			if (_markers == null)
				CreateMarkers();

			var squadsCount = squads.Count;
			var results = new List<PositionMarker>();
			var markers = _markers.ToList();
			markers.Reverse();
			int markerIndex = 0;
			var lastRow = 0;

			var spacing = _firstSquadOffset;
			for (int i = 0; i < squadsCount; i++)
			{
				var dif = 0f;
				var j = 0;
				while (dif < spacing)
				{
					j++;
					var index = markerIndex + j;
					if (index >= markers.Count)
					{
						markerIndex = markers.Count - 1;
						break;
					}

					if (Vector3.Distance(markers[markerIndex].Position,markers[index].Position) >= spacing - 0.1f)
					{
						markerIndex = index;
						break;
					}
				}
			
				var marker = markers[markerIndex];
				results.Add(marker);
				spacing = squads[i].GetUnitsDepth() + _firstSquadOffset;
			}
			

			return results;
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