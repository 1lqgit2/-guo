using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	[CreateAssetMenu(menuName = "Floating Messages Settings")]
	public class FloatingMessagesSettings: ScriptableObject
	{
		[SerializeField] private AnimationCurve _canvasGroupFadeCurve;
		[SerializeField] private AnimationCurve _messageMoveCurve;
		[SerializeField] private FloatingMessage _prefab;
		[Serializable]
		public class FMSettings
		{
			public int ChannelId;
			public Sprite Icon;
			public Color Color;
			public float LifeTime;
			public float Size;
		}
		
		[SerializeField] private List<FMSettings> _settings;

		public AnimationCurve CanvasGroupFadeCurve => _canvasGroupFadeCurve;
		public FloatingMessage Prefab => _prefab;
		public List<FMSettings> Settings => _settings;
		public AnimationCurve MessageMoveCurve => _messageMoveCurve;
	}
}