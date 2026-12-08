using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using _Content.Data;
using _Content.InGame.Managers;
using _Content.InGame.UI.Character;

namespace _Content.InGame.Ads
{
	/// <summary>
	/// 广告功能挂载点（独立脚本，不改动任何既有界面脚本）：
	/// 1. 战败面板点「复活」：播放插屏广告，随后复活玩家；
	/// 2. 点「设置」按钮：3 秒后播放插屏广告；
	/// 3. 点 jiliBtn 打开激励视频弹窗，看完广告发放 200 金币。
	///
	/// 目标按钮在运行时按对象名 / TMP 文案查找，避免去改 prefab 里既有的按钮事件，
	/// 因此可以直接把本组件挂在场景的 UI 画布上而不用动任何界面 prefab。
	/// </summary>
	public class AdFeatureHooks : MonoBehaviour
	{
		[Header("看广告领金币")]
		[SerializeField] private string _jiliButtonName = "jiliBtn";
		[SerializeField] private int _rewardCoins = 200;

		[Header("设置按钮插屏")]
		[SerializeField] private string _settingsButtonName = "UIButton - Settings";
		[SerializeField] private float _settingsAdDelay = 3f;

		[Header("复活插屏")]
		[SerializeField] private string _reviveButtonText = "复活";
		[SerializeField] private bool _reviveAfterAd = true;

		private readonly List<Button> _hooked = new List<Button>();
		private Coroutine _settingsRoutine;
		private bool _reviveBusy;

		private void Start()
		{
			var buttons = FindSceneComponents<Button>();
			HookJiliButton(buttons);
			HookSettingsButton(buttons);
			HookReviveButton();
		}

		private void OnDestroy()
		{
			for (int i = 0; i < _hooked.Count; i++)
			{
				var b = _hooked[i];
				if (b == null)
					continue;

				b.onClick.RemoveListener(OnJiliClicked);
				b.onClick.RemoveListener(OnSettingsClicked);
				b.onClick.RemoveListener(OnReviveClicked);
			}

			_hooked.Clear();
		}

		// ---------------- 挂载 ----------------

		private void HookJiliButton(List<Button> buttons)
		{
			foreach (var b in buttons)
			{
				if (b.gameObject.name != _jiliButtonName)
					continue;

				b.onClick.AddListener(OnJiliClicked);
				_hooked.Add(b);
				Debug.Log($"[广告] 已挂载「{_jiliButtonName}」激励视频，奖励 {_rewardCoins} 金币");
				return;
			}

			Debug.LogWarning($"[广告] 未找到 {_jiliButtonName}，看广告领金币功能未生效");
		}

		private void HookSettingsButton(List<Button> buttons)
		{
			foreach (var b in buttons)
			{
				if (b.gameObject.name != _settingsButtonName)
					continue;

				b.onClick.AddListener(OnSettingsClicked);
				_hooked.Add(b);
				Debug.Log($"[广告] 已挂载「{_settingsButtonName}」插屏，点击 {_settingsAdDelay} 秒后展示");
				return;
			}

			Debug.LogWarning($"[广告] 未找到 {_settingsButtonName}，设置按钮插屏未生效");
		}

		private void HookReviveButton()
		{
			foreach (var view in FindSceneComponents<BattleFailedUi>())
			{
				foreach (var b in view.GetComponentsInChildren<Button>(true))
				{
					var label = b.GetComponentInChildren<TMP_Text>(true);
					if (label == null || string.IsNullOrEmpty(label.text))
						continue;
					if (!label.text.Contains(_reviveButtonText))
						continue;

					b.onClick.AddListener(OnReviveClicked);
					_hooked.Add(b);
					Debug.Log("[广告] 已挂载战败面板「复活」按钮插屏");
					return;
				}
			}

			Debug.LogWarning("[广告] 未找到战败面板的复活按钮，复活插屏未生效");
		}

		// ---------------- 点击处理 ----------------

		private void OnJiliClicked()
		{
			Debug.Log("[广告] 点击看广告领奖励，弹出激励视频确认框");
			// AdConfirm 的「确认」按钮会播激励视频，播完回调到这里发金币；
			// 编辑器下走 UNITY_EDITOR 分支，直接回调，方便本地验证。
			AdConfirm.Show(GrantCoins);
		}

		private void GrantCoins()
		{
			var data = PlayerData.Instance;
			if (data == null)
			{
				Debug.LogError("[广告] PlayerData 未初始化，金币发放失败");
				return;
			}

			data.AddMoney(_rewardCoins);
			Debug.Log($"[广告] 激励视频观看完成，发放 {_rewardCoins} 金币，当前金币 {data.Money}");
		}

		private void OnSettingsClicked()
		{
			if (_settingsRoutine != null)
				StopCoroutine(_settingsRoutine);

			_settingsRoutine = StartCoroutine(ShowInterstitialAfterDelay(_settingsAdDelay));
		}

		private IEnumerator ShowInterstitialAfterDelay(float delay)
		{
			yield return new WaitForSecondsRealtime(delay);
			_settingsRoutine = null;
			ShowInterstitial("设置按钮");
		}

		private void OnReviveClicked()
		{
			if (_reviveBusy)
				return;

			_reviveBusy = true;
			ShowInterstitial("复活");
			StartCoroutine(ReviveNextFrame());
		}

		private IEnumerator ReviveNextFrame()
		{
			// 等一帧，让插屏先盖上来，再收起战败面板
			yield return null;

			if (_reviveAfterAd)
				Revive();

			_reviveBusy = false;
		}

		private void Revive()
		{
			if (GameplayManager.Instance == null)
			{
				Debug.LogError("[广告] GameplayManager 未初始化，复活失败");
				return;
			}

			Debug.Log("[广告] 复活玩家");
			GameplayManager.Instance.TeleportPlayerToCastleWithHeal();
		}

		// ---------------- 工具 ----------------

		private static void ShowInterstitial(string from)
		{
			var ad = AdManager.Instance;
			if (ad == null)
			{
				Debug.LogWarning($"[广告] 场景中没有 AdManager，跳过插屏（来源：{from}）");
				return;
			}

			Debug.Log($"[广告] 展示插屏广告（来源：{from}）");
			ad.ShowInterstitialAd();
		}

		/// <summary>
		/// 找出已加载场景里的组件（包含未激活对象），会过滤掉 prefab 资源里的同名组件。
		/// </summary>
		private static List<T> FindSceneComponents<T>() where T : Component
		{
			var result = new List<T>();
			var all = Resources.FindObjectsOfTypeAll<T>();
			for (int i = 0; i < all.Length; i++)
			{
				var c = all[i];
				if (c == null)
					continue;

				var go = c.gameObject;
				if (go == null || !go.scene.IsValid() || !go.scene.isLoaded)
					continue;

				result.Add(c);
			}

			return result;
		}
	}
}
