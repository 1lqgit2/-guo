using System.Collections.Generic;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using _Content.InGame.UI.Level;
using Common;
using MoreMountains.Feedbacks;
using Opsive.Shared.Events;
using UnityEngine;

namespace _Content.InGame.Level
{
	public class BuildingBase : MonoBehaviour
	{
		[Header("Build settings")] [SerializeField]
		private string _buildingId;

		[SerializeField] private string _caption;

		[SerializeField] private List<GameObject> _generalObjects;
		[SerializeField] private List<GameObject> _beforeBuild;
		[SerializeField] private List<GameObject> _afterBuild;
		[SerializeField] private int _cost;
		[SerializeField] private bool _builtByDefault;
		[SerializeField] private MMF_Player _onBuildFeedback;
		[SerializeField] private ChildTrigger _buildTrigger;
		[SerializeField] private Transform _markerPoint;
		protected bool _built;
		protected bool _environmentBuildInThisFrame;
		protected float _buildTime;
		public int Cost => _cost;

		public Transform MarkerPoint => _markerPoint;

		public string BuildingId => _buildingId;

		protected virtual void Awake()
		{
			_onBuildFeedback?.Initialization(gameObject);
		}

		protected virtual void OnEnable()
		{
			_buildTrigger.TriggerEntered += BuildTriggerEntered;
			_buildTrigger.TriggerExit += BuildTriggerExit;
			EventHandler.RegisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
			CheckBuiltByDefault();
			UpdateObjects();
		}

		private void CheckBuiltByDefault()
		{
			var environmentData =
				PlayerData.Instance.GetEnvironmentData(GameplayManager.Instance.CountryId, _buildingId);
			if (_builtByDefault && !environmentData.Built)
			{
				environmentData.Built = true;
				PlayerData.Instance.Save();
			}
		}

		protected virtual void OnDisable()
		{
			_buildTrigger.TriggerEntered -= BuildTriggerEntered;
			_buildTrigger.TriggerExit -= BuildTriggerExit;
			EventHandler.UnregisterEvent<string>(InGameEvents.EnvironmentBuilt, OnEnvironmentBuilt);
		}

		private void BuildTriggerExit(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			CloseBuildUi();
		}

		private void BuildTriggerEntered(Collider other)
		{
			var mask = LayersManager.Instance.CharacterMask;
			if (!mask.Contains(other.gameObject.layer))
				return;

			OpenBuildUi();
		}

		private void OpenBuildUi()
		{
			var view = UIManager.Instance.GetView<BuildUi>();
			view.SetBuildingId(_buildingId, _caption, _cost);
			view.ShowView();
		}

		private void CloseBuildUi()
		{
			UIManager.Instance.HideView<BuildUi>();
		}

		private void UpdateObjects()
		{
			var canBuild = CanShowBuild();
			var environmentData =
				PlayerData.Instance.GetEnvironmentData(GameplayManager.Instance.CountryId, _buildingId);

			_built = environmentData.Built;
			
			_generalObjects.ForEach(o => o.SetActive(environmentData.Built || canBuild));
			_beforeBuild.ForEach(o => o.SetActive(!environmentData.Built && canBuild));
			_afterBuild.ForEach(o => o.SetActive(environmentData.Built));
		}

		protected virtual void OnEnvironmentBuilt(string buildingId)
		{
			_environmentBuildInThisFrame = true;
			_buildTime = Time.time;
			var environmentData =
				PlayerData.Instance.GetEnvironmentData(GameplayManager.Instance.CountryId, _buildingId);
			if (environmentData.Built && !_built)
				_onBuildFeedback?.PlayFeedbacks();
			UpdateObjects();
		}

		public virtual bool CanShowBuild()
		{
			return true;
		}
	}
}