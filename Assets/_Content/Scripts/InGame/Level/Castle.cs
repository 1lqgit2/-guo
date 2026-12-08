using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.InGame.Level
{
	public class Castle : BuildingBase
	{
		[Serializable]
		private class CastleFog
		{
			public int CastleLevel;
			public float FogRadius;
			public float MovementRadius;
		}

		[Serializable]
		private class SpawnPointsPerLevel
		{
			public int CastleLevel;
			public List<EnemySpawnPoint> SpawnPoints;
		}

		[SerializeField] private float _cameraTransitionDelay = 1.5f;
		[SerializeField] private float _delayToIncreaseFogAfterBuildTime = 1f;
		[SerializeField] private ChildTrigger _areaTrigger;
		[SerializeField] private string _fogValuePropertyName;
		[SerializeField] private MeshRenderer _fogRenderer;
		[SerializeField] private List<CastleFog> _fogValues;
		[SerializeField] private List<SpawnPointsPerLevel> _spawnPoints;
		[SerializeField] private List<SpawnPointsPerLevel> _deactivateSpawnPoints;
		[Header("Editor")] [SerializeField] private float _editorFogValue = 30f;
		private float _circleRadius;
		private float _movementRadius;
		private bool _needExitForTriggerWork;

		[Button()]
		private void SetFogValue()
		{
			var circleValue = Mathf.Clamp01(_editorFogValue / (_fogRenderer.transform.localScale.x / 2f));
			_fogRenderer.sharedMaterial.SetFloat(_fogValuePropertyName, circleValue);
		}

		protected override void Awake()
		{
			base.Awake();
			_circleRadius = _fogRenderer.transform.localScale.x / 2f;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			_areaTrigger.TriggerEntered += TriggerEntered;
			_areaTrigger.TriggerExit += TriggerExit;
			EventHandler.RegisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
			EventHandler.RegisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
		}

		private void OnLevelInitialized()
		{
			ShowNewCastleLevel(true);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			_areaTrigger.TriggerEntered -= TriggerEntered;
			_areaTrigger.TriggerExit -= TriggerExit;
			EventHandler.UnregisterEvent(InGameEvents.CastleUpgrade, OnCastleUpgrade);
			EventHandler.UnregisterEvent(InGameEvents.LevelInitialized, OnLevelInitialized);
		}
		
		private void Update()
		{
			if (_environmentBuildInThisFrame && (Time.time - _buildTime) > 0.1f)
			{
				_environmentBuildInThisFrame = false;
			}
		}
		
		private void TriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseCastleUi();
			if (_needExitForTriggerWork)
				_needExitForTriggerWork = false;
		}

		private void TriggerEntered(Collider other)
		{
			if (_environmentBuildInThisFrame)
			{
				_environmentBuildInThisFrame = false;
				_needExitForTriggerWork = true;
			}
			
			if (_needExitForTriggerWork)
				return;
			
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			OpenCastleUi();
		}

		private void OpenCastleUi()
		{
			UIManager.Instance.ShowView<CastleUpgradeUi>();
			UIManager.Instance.HideView<TasksUi>();
		}

		private void CloseCastleUi()
		{
			UIManager.Instance.HideView<CastleUpgradeUi>();
			UIManager.Instance.ShowView<TasksUi>();
		}

		private void OnCastleUpgrade()
		{
			ShowNewCastleLevel(false);
		}

		public void ShowNewCastleLevel(bool force = false)
		{
			var level = 0;
			if (_built)
			{
				level = PlayerData.Instance.GetCastleLevel(GameplayManager.Instance.CountryId);
			}

			var values = _fogValues.FirstOrDefault(f => f.CastleLevel == level);
			if (values == null)
				values = _fogValues.Last();

			var radius = values.FogRadius;
			_movementRadius = values.MovementRadius;
			var circleValue = Mathf.Clamp01(radius / _circleRadius);

			if (force)
			{
				_fogRenderer.sharedMaterial.SetFloat(_fogValuePropertyName, circleValue);
			}
			else
			{
				var seq = DOTween.Sequence();
				EventHandler.ExecuteEvent(InGameEvents.CastleUpgradeStarted);
				CameraManager.Instance.SetCastleUpgradeCamera();
				GameplayManager.Instance.DisablePlayerInput();
				seq.AppendInterval(_cameraTransitionDelay);
				seq.Append(_fogRenderer.sharedMaterial.DOFloat(circleValue, _fogValuePropertyName, 1.5f));
				seq.AppendCallback(CameraManager.Instance.SetMovementCamera);
				seq.AppendCallback(GameplayManager.Instance.EnablePlayerInput);
				seq.AppendInterval(1f);
				seq.AppendCallback(() => EventHandler.ExecuteEvent(InGameEvents.CastleUpgradeEnded));
			}

			var spawnPoints = _spawnPoints
				.Where(sp => sp.CastleLevel <= level)
				.SelectMany(sp => sp.SpawnPoints)
				.ToList();

			foreach (var spawnPoint in spawnPoints)
			{
				spawnPoint.Activate();
			}

			var spawnPointsToDeactivate = _deactivateSpawnPoints
				.Where(sp => sp.CastleLevel <= level)
				.SelectMany(sp => sp.SpawnPoints)
				.ToList();

			foreach (var spawnPoint in spawnPointsToDeactivate)
			{
				spawnPoint.Deactivate();
			}
		}

		public Vector3 GetFogCenter()
		{
			var center = _fogRenderer.transform.position;
			center.y = 0f;
			return center;
		}

		public float GetCurrentMovementRadius()
		{
			var level = PlayerData.Instance.GetCastleLevel(GameplayManager.Instance.CountryId);
			var values = _fogValues.FirstOrDefault(f => f.CastleLevel == level);
			if (values == null)
				values = _fogValues.Last();

			return values.MovementRadius;
		}

		protected override void OnEnvironmentBuilt(string buildingId)
		{
			var needToShowCastleLevel = !_built;
			base.OnEnvironmentBuilt(buildingId);

			if (needToShowCastleLevel && _built)
			{
				StartCoroutine(ShowNewCastleLevelAfterTime());
			}
		}

		private IEnumerator ShowNewCastleLevelAfterTime()
		{
			yield return new WaitForSeconds(_delayToIncreaseFogAfterBuildTime);
			ShowNewCastleLevel();
		}
	}
}