using _Content.InGame.UI.Character;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame.Feedbacks
{
	[FeedbackPath("UI/Floating Message")]
	public class FloatingMessagesFeedback: MMF_Feedback
	{
		[MMFInspectorGroup("Floating Text", true, 64)]
		public static bool FeedbackTypeAuthorized = true;
		public bool Stack;
		public bool RandomPosition;
		public int ChannelId;
		public string Text;
		public FloatingMessagesUi FloatingMessagesUi;
		public Transform _parent;
		public bool UseFeedbackPosition;

		protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1.0f)
		{
			if (!Active || !FeedbackTypeAuthorized)
			{
				return;
			}

			if (!UseFeedbackPosition)
			{
				FloatingMessagesUi.ShowMessage(_parent, _parent?.position ?? Vector3.zero, Text, ChannelId, Stack, RandomPosition);
			}
			else
			{
				FloatingMessagesUi.ShowMessage(_parent, position, Text, ChannelId, Stack, RandomPosition);
			}
		}
	}
}