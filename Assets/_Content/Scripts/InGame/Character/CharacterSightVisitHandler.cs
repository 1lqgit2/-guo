using _Content.Data;
using UnityEngine;

namespace _Content.InGame.Character
{
	public class CharacterSightVisitHandler: MonoBehaviour
	{
		[SerializeField] private string _excaliburId;
		[SerializeField] private string _recluseSightId;
		
		public float GetThunderTimeRatio()
		{
			var sightInfo = PlayerData.Instance.GetSightInfo(_excaliburId);
			if (sightInfo.Visited)
			{
				return 0.5f;
			}

			return 1f;
		}

		public float GetHealAbilityTimeRatio()
		{
			var sightInfo = PlayerData.Instance.GetSightInfo(_recluseSightId);
			if (sightInfo.Visited)
			{
				return 0.5f;
			}

			return 1f;
		}
	}
}