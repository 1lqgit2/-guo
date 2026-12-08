using Base;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public class TimeManager : Singleton<TimeManager>
	{
		public float DeltaTime => Time.deltaTime;
		public float FixedDeltaTime => Time.fixedDeltaTime;
	}
}