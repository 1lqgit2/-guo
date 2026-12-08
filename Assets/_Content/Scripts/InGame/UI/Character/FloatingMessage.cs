using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _Content.InGame.UI.Character
{
	public class FloatingMessage : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _mainCanvasGroup;
		[SerializeField] private TextMeshProUGUI _text;
		[SerializeField] private Image _icon;
		[SerializeField] private Vector3 _startLocalPosition = Vector3.zero;
		[SerializeField] private float _moveDuration = 0.4f;
		[SerializeField] private float _localMoveOffset = 2f;
		[SerializeField] private Vector2 _randomXPositionStartOffset;
		[SerializeField] private Vector2 _randomXPositionOffset;
		[SerializeField] private Vector2 _randomYPositionOffset;
		private int _channel;
		private FloatingMessagesUi _floatingMessagesUi;
		private bool _shown;
		private Tween _hideMessageTween;
		private AnimationCurve _fadeCurve;
		private AnimationCurve _moveCurve;
		private float _defaultFontSize;

		public int Channel => _channel;

		private void Awake()
		{
			_defaultFontSize = _text.fontSize;
		}

		public void ShowText(Vector3 startLocalPos, string text, float size, Sprite icon, Color color, float lifeTime,
			bool randomPos = false)
		{
			transform.rotation = Quaternion.identity;
			_text.text = text;
			_icon.sprite = icon;
			_text.color = color;
			transform.localScale = size > 0 ? Vector3.one * size : Vector3.one;
			//_text.fontSize = size > 0f ? size : _defaultFontSize;
			if (_shown)
			{
				if (_mainCanvasGroup.alpha < 0.8f)
				{
					_mainCanvasGroup.DOKill();
					_mainCanvasGroup.DOFade(1f, lifeTime)
						.SetEase(_fadeCurve);
				}

				_text.transform.DOLocalRotate(new Vector3(0f, 0f, 20f), 0.25f)
					.OnComplete(() => _text.transform.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.25f));
			}
			else
			{
				var randomStartX =
					randomPos ? Random.Range(_randomXPositionStartOffset.x, _randomXPositionStartOffset.y) : 0f;
				var randomX = randomPos ? Random.Range(_randomXPositionOffset.x, _randomXPositionOffset.y) : 0f;
				var randomY = randomPos ? Random.Range(_randomYPositionOffset.x, _randomYPositionOffset.y) : 0f;
				transform.localPosition = startLocalPos + _startLocalPosition + Vector3.right * randomStartX;
				transform.DOLocalMove(transform.localPosition + new Vector3(randomX, _localMoveOffset + randomY, 0f),
						_moveDuration)
					.SetEase(_moveCurve);
				_mainCanvasGroup.DOKill();
				_mainCanvasGroup.DOFade(1f, lifeTime)
					.SetEase(_fadeCurve);
			}

			if (_hideMessageTween != null && _hideMessageTween.IsActive())
				_hideMessageTween.Kill();

			_hideMessageTween = DOVirtual.DelayedCall(lifeTime, () => HideMessage());
			_shown = true;
		}

		private void HideMessage()
		{
			_floatingMessagesUi.ReturnMessageToPool(this);
			_shown = false;
		}

		public void SetChannel(int channel)
		{
			_channel = channel;
			if (!_shown)
				_mainCanvasGroup.alpha = 0f;
		}

		public void SetUi(FloatingMessagesUi floatingMessagesUi)
		{
			_floatingMessagesUi = floatingMessagesUi;
		}

		public void SetCuve(AnimationCurve fadeCurve, AnimationCurve moveCurve)
		{
			_fadeCurve = fadeCurve;
			_moveCurve = moveCurve;
		}
	}
}