using UnityEngine;

namespace _Content.InGame.Formations
{
	public class PositionMarker
	{
		public Vector3 Position;
		public float Rotation;

		public PositionMarker(Vector3 position, float rotation)
		{
			Position = position;
			Rotation = rotation;
		}
	}
}