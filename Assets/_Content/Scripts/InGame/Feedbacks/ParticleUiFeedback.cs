using _Content.InGame.Managers;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame.Feedbacks
{
	[FeedbackPath("UI/Particles Ui")]
	public class ParticleUiFeedback: MMF_Feedback
	{
		[MMFInspectorGroup("Floating Text", true, 64)]
		public static bool FeedbackTypeAuthorized = true;

		public string ParticleId;
		public Transform StartPosition;
		public Transform DestinationPosition;
		
		protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1.0f)
		{
			if (!Active || !FeedbackTypeAuthorized)
			{
				return;
			}

			ResourceParticleSystemUi.Instance.StartParticles(ParticleId, StartPosition.position, DestinationPosition.position);
		}
	}
}