using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Misc
{
	/// <summary>
	/// 主页 LOGO 覆盖层。
	/// 启动后在最上层显示游戏 LOGO，玩家第一次触屏 / 点击 / 按键时淡出并关闭。
	/// 自带独立 Canvas（sortingOrder 100），不挂 GraphicRaycaster，所以不会挡住任何点击。
	/// 同一局游戏内只会出现一次（切关卡重载场景不会重复弹）。
	/// </summary>
	public class HomeLogoOverlay : MonoBehaviour
	{
		[SerializeField] private Sprite logo;
		[SerializeField] private float logoWidth = 820f;
		[SerializeField] private float fadeInDuration = 0.35f;
		[SerializeField] private float fadeOutDuration = 0.3f;
		[SerializeField] private float inputLockTime = 0.5f;
		[SerializeField] private float verticalOffset = 60f;
		[SerializeField] private Color logoColor = new Color(1f, 0.96f, 0.88f, 1f);
		[SerializeField] private Color shadowColor = new Color(0f, 0f, 0f, 0.42f);

		private static bool _alreadyShown;

		private CanvasGroup _group;
		private RectTransform _root;
		private float _readyTime;
		private bool _hiding;

		private void Awake()
		{
			if (_alreadyShown || logo == null)
			{
				gameObject.SetActive(false);
				return;
			}

			_alreadyShown = true;
			Build();
			_readyTime = Time.unscaledTime + Mathf.Max(0f, inputLockTime);
			StartCoroutine(FadeIn());
		}

		private void Update()
		{
			if (_hiding || _group == null) return;
			if (Time.unscaledTime < _readyTime) return;
			if (!HasPlayerInput()) return;

			_hiding = true;
			StartCoroutine(FadeOutAndClose());
		}

		private static bool HasPlayerInput()
		{
			if (Input.touchCount > 0) return true;
			if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0)) return true;
			if (Input.anyKeyDown) return true;
			return false;
		}

		private void Build()
		{
			var canvas = gameObject.GetComponent<Canvas>();
			if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 100;

			var scaler = gameObject.GetComponent<CanvasScaler>();
			if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1080f, 2160f);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 1f;
			scaler.referencePixelsPerUnit = 100f;

			_group = gameObject.GetComponent<CanvasGroup>();
			if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
			_group.blocksRaycasts = false;
			_group.interactable = false;
			_group.alpha = 0f;

			_root = CreateContainer();
			CreateLayer("LogoShadowFar", shadowColor, new Vector2(10f, -12f));
			CreateLayer("LogoShadowNear", shadowColor, new Vector2(4f, -5f));
			CreateLayer("Logo", logoColor, Vector2.zero);
		}

		private RectTransform CreateContainer()
		{
			var go = new GameObject("LogoRoot", typeof(RectTransform));
			go.transform.SetParent(transform, false);

			var rect = (RectTransform)go.transform;
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.sizeDelta = new Vector2(logoWidth, logoWidth);
			rect.anchoredPosition = new Vector2(0f, verticalOffset);
			return rect;
		}

		private void CreateLayer(string name, Color color, Vector2 offset)
		{
			var go = new GameObject(name, typeof(RectTransform), typeof(Image));
			go.transform.SetParent(_root, false);

			var rect = (RectTransform)go.transform;
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.sizeDelta = new Vector2(logoWidth, logoWidth);
			rect.anchoredPosition = offset;

			var image = go.GetComponent<Image>();
			image.sprite = logo;
			image.color = color;
			image.raycastTarget = false;
			image.preserveAspect = true;
		}

		private IEnumerator FadeIn()
		{
			var t = 0f;
			while (t < fadeInDuration)
			{
				t += Time.unscaledDeltaTime;
				_group.alpha = Mathf.Clamp01(t / fadeInDuration);
				yield return null;
			}
			_group.alpha = 1f;
		}

		private IEnumerator FadeOutAndClose()
		{
			var t = 0f;
			var from = _group.alpha;
			while (t < fadeOutDuration)
			{
				t += Time.unscaledDeltaTime;
				var k = Mathf.Clamp01(t / fadeOutDuration);
				_group.alpha = Mathf.Lerp(from, 0f, k);
				if (_root != null) _root.localScale = Vector3.one * Mathf.Lerp(1f, 1.05f, k);
				yield return null;
			}
			gameObject.SetActive(false);
		}
	}
}
