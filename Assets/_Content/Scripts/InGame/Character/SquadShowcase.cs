using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Content.Data;
using _Content.InGame.Character.Squads;
using _Content.InGame.Events;
using _Content.InGame.Formations;
using _Content.InGame.Managers;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;
using Random = UnityEngine.Random;

namespace _Content.InGame.Character
{
	[RequireComponent(typeof(SquadFormation))]
	public class SquadShowcase : MonoBehaviour
	{
		[SerializeField] private int _squadId;
		[SerializeField] private List<GameObject> _units;
		private SquadFormation _formation;

		public int SquadId => _squadId;

		private void Awake()
		{
			_formation = GetComponent<SquadFormation>();
			_units.ForEach(u =>
			{
				var animator = u.GetComponent<Animator>() ?? u.GetComponentInChildren<Animator>();
				animator.SetFloat("Random", Random.value);
			});
		}

		private void OnEnable()
		{
			EventHandler.RegisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitsUpgrade);
			EventHandler.RegisterEvent(InGameEvents.OnUnitSkinChange, OnSkinChange);
			StartCoroutine(UpdateUnitsAfterTime(3f));
		}

		private void OnSkinChange()
		{
			UpdateUnits();
		}

		private IEnumerator UpdateUnitsAfterTime(float time)
		{
			yield return new WaitForSeconds(time);
			UpdateUnits();
		}

		private void OnDisable()
		{
			EventHandler.UnregisterEvent(InGameEvents.PlayerUnitsUpgrade, OnUnitsUpgrade);
			EventHandler.UnregisterEvent(InGameEvents.OnUnitSkinChange, OnSkinChange);
		}

		private void OnUnitsUpgrade()
		{
			UpdateUnits();
		}

		private void UpdateUnits()
		{
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			var info =
				BalanceManager.Instance.WarriorCrowdUpgradeInfos.FirstOrDefault(i => i.Level == levels.CrowdLevel);
			var crowdCount = info?.CrowdCount ?? 9;
			var units = new List<Transform>();
			for (int i = 0; i < _units.Count; i++)
			{
				var unit = _units[i];
				unit.SetActive(i < crowdCount);
				if (i < crowdCount)
				{
					var skins = unit.GetComponent<UnitSkins>();
					if (skins != null)
					{
						var skinId = GetUnitSkinId();
						if (skins.CurrentSkin != skinId)
						{
							skins.SetSkin(skinId);
							var skinAnimatorId = skins.GetAnimatorSkinId(skinId);
							var a = unit.GetComponent<Animator>();
							if (a != null)
							{
								a.SetInteger("SkinId", skinAnimatorId);
								a.SetTrigger("Reset");
							}
						}
					}

					units.Add(unit.transform);
				}
			}

			var positions = _formation.GetPositions(units.Count, transform.position, 180f);
			for (int i = 0; i < units.Count; i++)
			{
				var unit = units[i];
				unit.position = positions[i];
			}
		}

		private string GetUnitSkinId()
		{
			var levels = PlayerData.Instance.GetSquadLevels(_squadId);
			var levelInfo = BalanceManager.Instance.WarriorArmorUpgradeInfos
				.FirstOrDefault(w => w.Level == levels.ArmorLevel);
			return levelInfo?.SkinId ?? "1";
		}
	}
}