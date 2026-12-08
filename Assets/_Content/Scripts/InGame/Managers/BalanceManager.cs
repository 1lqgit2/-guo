using System;
using System.Collections.Generic;
using System.Linq;
using Base;
using UnityEngine;

namespace _Content.InGame.Managers
{
	public partial class BalanceManager : Singleton<BalanceManager>
	{
		[SerializeField] private string _balanceFolderName;

		[SerializeField] private string _playerLevelInfoName;
		[SerializeField] private string _warriorInfoName;
		[SerializeField] private string _treasureUpgradesInfoName;
		[SerializeField] private string _castleLevelInfoName;


		private bool _initialized;
		private List<PlayerLevelInfo> _playerLevelInfos;
		private List<DamageInfo> _warriorDamageInfos;
		private List<MightInfo> _warriorMightInfos;
		private List<CrowdUpgradeInfo> _warriorCrowdUpgradeInfos;
		private List<ArmorUpgradeInfo> _warriorArmorUpgradeInfos;
		private List<TreasureCapacityInfo> _treasureCapacityInfos;
		private List<CastleLevelInfo> _castleLevelInfos;

		public List<ArmorUpgradeInfo> WarriorArmorUpgradeInfos => _warriorArmorUpgradeInfos;
		public List<DamageInfo> WarriorDamageInfos => _warriorDamageInfos;
		public List<MightInfo> WarriorMightInfos => _warriorMightInfos;

		public List<PlayerLevelInfo> PlayerLevelInfos => _playerLevelInfos;

		public List<CrowdUpgradeInfo> WarriorCrowdUpgradeInfos => _warriorCrowdUpgradeInfos;
		public List<TreasureCapacityInfo> TreasureCapacityInfos => _treasureCapacityInfos;
		public List<CastleLevelInfo> CastleLevelInfos => _castleLevelInfos;

		protected override void OnAwake()
		{
			base.OnAwake();
			Initialize();
		}

		private void Initialize()
		{
			if (_initialized)
				return;

			_playerLevelInfos = new List<PlayerLevelInfo>();
			_warriorDamageInfos = new List<DamageInfo>();
			_warriorMightInfos = new List<MightInfo>();
			_warriorCrowdUpgradeInfos = new List<CrowdUpgradeInfo>();
			_warriorArmorUpgradeInfos = new List<ArmorUpgradeInfo>();
			_treasureCapacityInfos = new List<TreasureCapacityInfo>();
			_castleLevelInfos = new List<CastleLevelInfo>();

			_playerLevelInfos.AddRange(PlayerLevelInfo.ProcessLines(GetLines(_playerLevelInfoName)));
			var warriorLines = GetLines(_warriorInfoName).ToList();
			_warriorDamageInfos.AddRange(DamageInfo.ProcessLines(warriorLines));
			_warriorMightInfos.AddRange(MightInfo.ProcessLines(warriorLines));
			_warriorCrowdUpgradeInfos.AddRange(CrowdUpgradeInfo.ProcessLines(warriorLines));
			_warriorArmorUpgradeInfos.AddRange(ArmorUpgradeInfo.ProcessLines(warriorLines));
			_treasureCapacityInfos.AddRange(TreasureCapacityInfo.ProcessLines(GetLines(_treasureUpgradesInfoName)));
			_castleLevelInfos.AddRange(CastleLevelInfo.ProcessLines(GetLines(_castleLevelInfoName)));

			_initialized = true;
		}

		private IEnumerable<List<string>> GetLines(string infoName)
		{
			var path = System.IO.Path.Combine(_balanceFolderName, infoName);
			var textAsset = Resources.Load<TextAsset>(path);
			var text = textAsset.text;
			var lines = text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

			for (var i = 1; i < lines.Length; i++)
			{
				var columns = lines[i]
					.Split(',')
					.Select(j => j.Trim())
					.Select(j => j.Replace("[comma]", ",")
						.Replace("[newline]", "\n")
						.Replace("[quotes]", "\""))
					.ToList();
				yield return columns;
			}
		}

		public PlayerLevelInfo GetPlayersLevelInfo(int level)
		{
			var balance = BalanceManager.Instance.PlayerLevelInfos.FirstOrDefault(pli =>
				pli.Level == level);
			if (balance == null)
				balance = BalanceManager.Instance.PlayerLevelInfos.Last();

			return balance;
		}
	}
}