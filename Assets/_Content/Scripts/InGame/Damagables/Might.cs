using System;
using System.Collections.Generic;
using _Content.InGame.Feedbacks;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Damagables
{
	public class Might : Damagable
	{
		[SerializeField] private int _defaultMight = 100;
		[SerializeField] private bool _disableModelOnDeath;

		[SerializeField] [ShowIf("_disableModelOnDeath")]
		private GameObject _model;

		[SerializeField] [ShowIf("_disableModelOnDeath")]
		private List<GameObject> _disableObjects;

		[SerializeField] private MMF_Player _deathFeedback;
		[SerializeField] private bool _showDamageFloatingText;

		[SerializeField] [ShowIf("_showDamageFloatingText")]
		private Vector2 _timeBetweenDamage;

		[SerializeField] [ShowIf("_showDamageFloatingText")]
		private Transform _damageTextStartPoint;

		[SerializeField] [ShowIf("_showDamageFloatingText")]
		private MMF_Player _onDamageTextFeedback;

		private int _currentMight;
		private float _lastDamageTime;
		private bool _needToShowDamage;
		private int _lastMightValue;
		private int _lastMightChange;

		public int LastMightChange => _lastMightChange;
		public event Action MightChanged;
		public int CurrentMight => _currentMight;
		public int MaxMight => _defaultMight;

		private void Awake()
		{
			_currentMight = _defaultMight;
			_deathFeedback?.Initialization(gameObject);
			_onDamageTextFeedback?.Initialization(gameObject);
			MightChanged?.Invoke();
		}

		private void Update()
		{
			if (_showDamageFloatingText)
			{
				if (_needToShowDamage)
				{
					if (Time.time >= _lastDamageTime)
					{
						ShowDamageFeedback();
					}
				}
			}
		}

		private void ShowDamageFeedback()
		{
			var value = _currentMight - _lastMightValue;
			_needToShowDamage = false;
			if (_onDamageTextFeedback != null)
			{
				var floatingTextFeedback = _onDamageTextFeedback.GetFeedbackOfType<MMF_FloatingText>();
				if (floatingTextFeedback != null)
				{
					floatingTextFeedback.Value = value.ToString();
				}

				var floatingMessageFeedback = _onDamageTextFeedback.GetFeedbackOfType<FloatingMessagesFeedback>();
				if (floatingMessageFeedback != null)
				{
					var prefix = string.Empty;
					var channel = value > 0 ? 2 : 1;
					floatingMessageFeedback.ChannelId = channel;
					if (value > 0)
					{
						prefix = "+";
					}

					floatingMessageFeedback.Text = $"{prefix}{value}";
				}

				_onDamageTextFeedback.PlayFeedbacks(_damageTextStartPoint.position);
			}
		}

		public override void Damage(Vector3 damageDirection, int damage, bool withoutEvent = false)
		{
			if (_showDamageFloatingText)
			{
				if (!_needToShowDamage)
				{
					_lastDamageTime = Time.time + Random.Range(_timeBetweenDamage.x, _timeBetweenDamage.y);
					_lastMightValue = _currentMight;
					_needToShowDamage = true;
				}
			}

			_lastMightChange = -damage;
			_currentMight -= damage;
			if (_currentMight < 0)
				_currentMight = 0;
			if (_currentMight > MaxMight)
				_currentMight = MaxMight;
			if (_currentMight <= 0)
			{
				if (_disableModelOnDeath && _model != null)
				{
					_model.SetActive(false);
					_disableObjects.ForEach(o => o.SetActive(false));
				}

				if (_deathFeedback != null)
					_deathFeedback.PlayFeedbacks();
			}

			if (!withoutEvent)
				MightChanged?.Invoke();
		}

		public override void SetValue(int value, bool withoutEvent = false)
		{
			if (_showDamageFloatingText)
			{
				if (value != _currentMight && !_needToShowDamage)
				{
					_lastDamageTime = Time.time + Random.Range(_timeBetweenDamage.x, _timeBetweenDamage.y);
					_lastMightValue = _currentMight;
					_needToShowDamage = true;
				}
			}

			_lastMightChange = (value - _currentMight);
			_currentMight = value;
			if (_currentMight < 0)
				_currentMight = 0;
			if (_currentMight <= 0)
			{
				if (_disableModelOnDeath && _model != null)
				{
					_model.SetActive(false);
					_disableObjects.ForEach(o => o.SetActive(false));
				}

				if (_deathFeedback != null)
					_deathFeedback.PlayFeedbacks();
			}

			if (!withoutEvent)
				MightChanged?.Invoke();
		}

		public void RaiseChangeEvent()
		{
			MightChanged?.Invoke();
		}

		public void RestoreMight()
		{
			_currentMight = _defaultMight;
			if (_disableModelOnDeath && _model != null)
			{
				_model.SetActive(true);
				_disableObjects.ForEach(o => o.SetActive(true));
			}

			MightChanged?.Invoke();
		}

		public void SetMaxValue(int maxMight)
		{
			_defaultMight = maxMight;
		}
	}
}