using System;
using System.Collections;
using _Content.Data;
using _Content.InGame.Managers;
using _Content.InGame.UI.Misc;
using Doozy.Engine.Touchy;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Content.InGame.Core
{
	public class Bootstrapper: MonoBehaviour
	{
		private void Awake()
		{
			Application.targetFrameRate = 60;
			PlayerData.Instance.LastTimeBeforeStart = PlayerData.Instance.LastSavedTime;
			PlayerData.Instance.StartTime = DateTime.UtcNow;
		}
		
		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				//app resume
				TouchDetector.Instance.DetectTouch();
			}
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus)
				SetSettings();
		}

		private void OnEnable()
		{
			SetRenderScale();
			PrivacyAndTermsAccepted(false);
			//AppLovinManager.Instance.InitializeAds(ShowPrivacyAndTerms, ContinueWithoutGdpr);
			UIManager.Instance.ShowView<LoadingUi>(true);
		}
		
		private void SetRenderScale()
		{
			var pipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			if (pipelineAsset != null)
			{
				pipelineAsset.renderScale = 1f;
			}

			DynamicResolutionScaling.Instance.RecalcRenderScaleAfterTime(2f);
		}
		
		public void PrivacyAndTermsAccepted(bool buttonClicked)
		{
			if (buttonClicked && !PlayerData.Instance.PrivacyAndTermsAccepted)
			{
				PlayerData.Instance.PrivacyAndTermsAccepted = true;
				PlayerData.Instance.Save();
			}
			
			StartCoroutine(StartGame());
		}

		private IEnumerator StartGame()
		{
			yield return new WaitForSeconds(0.1f);
			SetSettings();
			yield return new WaitForSeconds(0.2f);
			GameManager.Instance.Initialize();
		}

		private void SetSettings()
		{
			SettingsUi.SetMusicToManagers(PlayerData.Instance.MusicOn);
			SettingsUi.SetSoundToManagers(PlayerData.Instance.SoundOn);
			SettingsUi.SetVibrationToManagers(PlayerData.Instance.VibrationOn, false);
		}

		public static void ShowPrivacy()
		{
			Application.OpenURL("https://devgame.me/policy");
		}
	}
}