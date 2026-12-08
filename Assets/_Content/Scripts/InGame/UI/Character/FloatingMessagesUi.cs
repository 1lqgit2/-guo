using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace _Content.InGame.UI.Character
{
	public class FloatingMessagesUi : MonoBehaviour
	{
		[SerializeField] private Transform _parent;
		[SerializeField] [Expandable] private FloatingMessagesSettings _settings;
		private List<FloatingMessage> _messagesList = new List<FloatingMessage>();
		private List<FloatingMessage> _shownMessages = new List<FloatingMessage>();

		private void Awake()
		{
			InitializePool();
		}

		private void InitializePool()
		{
			for (int i = 0; i < 10; i++)
			{
				var message = Instantiate(_settings.Prefab, _parent ?? transform);
				message.gameObject.SetActive(false);
				message.SetUi(this);
				message.SetCuve(_settings.CanvasGroupFadeCurve, _settings.MessageMoveCurve);
				_messagesList.Add(message);
			}
		}

		public void ShowMessage(Transform parent, string text, int channel, bool stack = false, bool randomPos = false)
		{
			ShowMessage(parent, transform.position, text, channel, stack, randomPos);
		}

		public void ShowMessage(Transform parent, Vector3 position, string text, int channel, bool stack = false,
			bool randomPos = false)
		{
			FloatingMessage message;
			if (stack)
			{
				message = _shownMessages.FirstOrDefault(m => m.Channel == channel);
				if (message == null)
				{
					message = _messagesList[0];
					message.gameObject.SetActive(true);
					message.transform.SetParent(parent);
					_messagesList.RemoveAt(0);
					_shownMessages.Add(message);
				}
			}
			else
			{
				message = _messagesList[0];
				message.gameObject.SetActive(true);
				message.transform.SetParent(parent);
				_messagesList.RemoveAt(0);
				_shownMessages.Add(message);
			}

			message.SetChannel(channel);
			var data = _settings.Settings.FirstOrDefault(s => s.ChannelId == channel);
			if (data == null)
				data = _settings.Settings.FirstOrDefault();

			var localPosition = position;
			if (parent != null)
			{
				if (position == Vector3.zero)
				{
					localPosition = Vector3.zero;
				}
				else
				{
					localPosition = parent.InverseTransformPoint(position);
				}
			}
			else
			{
				localPosition = position;
			}

			message.SetCuve(_settings.CanvasGroupFadeCurve, _settings.MessageMoveCurve);
			message.ShowText(localPosition, text, data.Size, data.Icon, data.Color, data.LifeTime, randomPos);
		}

		public void ReturnMessageToPool(FloatingMessage floatingMessage)
		{
			floatingMessage.gameObject.SetActive(false);
			floatingMessage.transform.SetParent(_parent ?? transform);
			_shownMessages.Remove(floatingMessage);
			_messagesList.Add(floatingMessage);
		}
	}
}