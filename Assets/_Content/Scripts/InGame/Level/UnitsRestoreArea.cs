using _Content.InGame.Character;
using _Content.InGame.Damagables;
using _Content.InGame.Managers;
using Common;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class UnitsRestoreArea : MonoBehaviour
	{
		[SerializeField] private Transform _restoreStartPoint;
		[SerializeField] private LayerMask _interactionMask;
		[SerializeField] private ChildTrigger _areaTrigger;
		[SerializeField] private MMF_Player _onRestoreFeedback;
		[SerializeField] private MMF_Player _onRestoreStartedFeedback;
		[SerializeField] private MMF_Player _onRestoreFinishedFeedback;
		private CharacterSquad _characterSquad;
		private Might _characterMight;
		private float _mightToRestore;
		private float _lastTimeRestore;
		private bool _mightRestoreStarted;

		private void Awake()
		{
			_onRestoreFeedback?.Initialization(gameObject);
			_onRestoreStartedFeedback?.Initialization(gameObject);
			_onRestoreFinishedFeedback?.Initialization(gameObject);
		}

		private void OnEnable()
		{
			_areaTrigger.TriggerEntered += TriggerEnter;
			_areaTrigger.TriggerExit += TriggerExit;
		}

		private void OnDisable()
		{
			_areaTrigger.TriggerEntered -= TriggerEnter;
			_areaTrigger.TriggerExit -= TriggerExit;
		}

		private void Update()
		{
			if (_characterSquad != null && _characterMight != null &&
			    _characterMight.CurrentMight < _characterMight.MaxMight)
			{
				if (!_mightRestoreStarted)
				{
					_mightRestoreStarted = true;
					_onRestoreStartedFeedback?.PlayFeedbacks();
				}

				_lastTimeRestore = Time.time;
				_mightToRestore += _characterMight.MaxMight / 4f * TimeManager.Instance.DeltaTime;
				if (_mightToRestore >= 1f)
				{
					var mightToRestore = Mathf.Min(Mathf.FloorToInt(_mightToRestore),
						_characterMight.MaxMight - _characterMight.CurrentMight);
					_characterMight.Damage(Vector3.zero, -mightToRestore);
					_mightToRestore -= mightToRestore;
					var unitsCount =
						Mathf.CeilToInt(
							_characterSquad.UnitRemoveCurve.Evaluate(
								Mathf.Clamp01(_characterMight.CurrentMight / (float)_characterMight.MaxMight)) *
							_characterSquad.MaxUnitsCount);
					var unitsToRestore = unitsCount - _characterSquad.GetCurrentUnitsCount();
					if (unitsToRestore > 0)
					{
						if (_characterSquad.TryRestoreUnits(_restoreStartPoint.position))
						{
							_onRestoreFeedback?.PlayFeedbacks();
						}
					}
				}
			}
			else
			{
				if (_mightRestoreStarted && Time.time > _lastTimeRestore + .5f)
				{
					_mightRestoreStarted = false;
					_onRestoreFinishedFeedback?.PlayFeedbacks();
				}

				_mightToRestore = 0f;
			}
		}

		private void TriggerExit(Collider other)
		{
			if (!_interactionMask.Contains(other.gameObject.layer))
				return;

			OnInteractionExit(other);
		}

		private void TriggerEnter(Collider other)
		{
			if (!_interactionMask.Contains(other.gameObject.layer))
				return;

			OnInteraction(other);
		}

		private void OnInteraction(Collider other)
		{
			_characterSquad = other.GetComponent<CharacterSquad>() ?? other.GetComponentInParent<CharacterSquad>();
			_characterMight = other.GetComponent<Might>() ?? other.GetComponentInParent<Might>();
		}

		private void OnInteractionExit(Collider other)
		{
			var characterSquad = other.GetComponent<CharacterSquad>() ?? other.GetComponentInParent<CharacterSquad>();

			if (characterSquad != null)
			{
				_characterSquad = null;
				_characterMight = null;
			}
		}
	}
}