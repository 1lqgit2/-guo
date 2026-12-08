using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using Doozy.Engine.Utils.ColorModels;
using Extensions;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace _Content.Data
{
	public class PlayerData
	{
		public class SightInfo
		{
			public int CountryId;
			public string SightId;
			public bool Visited;
			public int OptionId;
		}

		public class TaskInfo
		{
			public int CountryId;
			public string TaskId;
			public int ProgressCount;
			public bool RewardGathered;
		}

		public class EnvironmentData
		{
			public int CountryId;
			public string BuildingId;
			public bool Built;
		}

		public class CastleLevel
		{
			public int CountryId;
			public int Level;
		}

		public class PlayerSquadLevel
		{
			public int SquadId;
			public int DamageLevel;
			public int HealthLevel;
			public int CrowdLevel;
			public int ArmorLevel;
		}

		private const string DefaultSkinName = "default";
		private static PlayerData _instance;

		public static PlayerData Instance
		{
			get
			{
				if (_instance == null)
				{
					Create();

					//if we create the PlayerData, mean it's the very first call, so we use that to init the database
					//this allow to always init the database at the earlier we can, i.e. the start screen if started normally on device
					//or the Loadout screen if testing in editor
				}

				return _instance;
			}
		}


		protected string SaveFile = "";
		static int _version = 1;
		public bool PrivacyAndTermsAccepted = false;
		public bool VibrationOn = true;
		public bool SoundOn = true;
		public bool MusicOn = true;
		public int LevelCount;
		public int LevelLoop;
		public int RateUsAttempts = 0;
		public DateTime RateUsLastTime = DateTime.UtcNow;
		public bool Rated = false;
		public int LevelNumber = 1;
		public int TutorialStage = 1;
		public DateTime LastSavedTime;
		public int InterstitialsShown = 0;
		public int TreasuresCount = 0;
		public int Money = 0;
		public List<PlayerSquadLevel> PlayerSquadLevels = new List<PlayerSquadLevel>();
		public int PlayersLevel = 1;
		public int PlayerExperience = 0;
		public int TreasureCapacityLevel = 1;
		public List<CastleLevel> CastleLevels = new List<CastleLevel>();
		public List<EnvironmentData> EnvironmentsData = new List<EnvironmentData>();
		public List<TaskInfo> TaskData = new List<TaskInfo>();
		public List<SightInfo> SightInfos = new List<SightInfo>();

		public DateTime StartTime;
		public DateTime LastTimeBeforeStart;
		public bool DisableAds = false;
		public float LastTimeBuiltTileForAd;
		public int LastGameSeconds;
		private float _lastSaveTime;
		private bool _savingInProgress;
		private float _timeToSave;

		public static void Create()
		{
			if (_instance == null)
			{
				_instance = new PlayerData();

				//if we create the PlayerData, mean it's the very first call, so we use that to init the database
				//this allow to always init the database at the earlier we can, i.e. the start screen if started normally on device
				//or the Loadout screen if testing in editor
			}

			_instance.SaveFile = Application.persistentDataPath + "/save.bin";
			if (File.Exists(_instance.SaveFile))
			{
				// If we have a save, we read it.

				_instance.Read();
			}
			else
			{
				// If not we create one with default data.
				NewSave();
			}
		}

		public long GetSaveFileLength()
		{
			if (File.Exists(SaveFile))
			{
				var fileInfo = new System.IO.FileInfo(SaveFile);
				return fileInfo.Length;
			}

			return 0;
		}

		public static void NewSave()
		{
			_instance.VibrationOn = true;
			_instance.SoundOn = true;
			_instance.MusicOn = true;
			_instance.PrivacyAndTermsAccepted = false;
			_instance.LevelCount = 0;
			_instance.LevelLoop = 0;
			_instance.Rated = false;
			_instance.RateUsAttempts = 0;
			_instance.RateUsLastTime = DateTime.UtcNow;
			_instance.LevelNumber = 1;
			_instance.TutorialStage = 1;
			_instance.LastSavedTime = DateTime.UtcNow;
			_instance.InterstitialsShown = 0;
			_instance.TreasuresCount = 0;
			_instance.Money = 0;
			_instance.PlayerSquadLevels = new List<PlayerSquadLevel>();
			_instance.PlayersLevel = 1;
			_instance.PlayerExperience = 0;
			_instance.TreasureCapacityLevel = 1;
			_instance.CastleLevels = new List<CastleLevel>();
			_instance.EnvironmentsData = new List<EnvironmentData>();
			_instance.TaskData = new List<TaskInfo>();
			_instance.SightInfos = new List<SightInfo>();

			_instance.Save(true);
		}

		public PlayerData GetNewSave()
		{
			var playerData = new PlayerData();
			playerData.VibrationOn = true;
			playerData.SoundOn = true;
			playerData.MusicOn = true;
			playerData.PrivacyAndTermsAccepted = false;
			playerData.LevelCount = 0;
			playerData.LevelLoop = 0;
			playerData.Rated = false;
			playerData.RateUsAttempts = 0;
			playerData.RateUsLastTime = DateTime.UtcNow;
			playerData.LevelNumber = 1;
			playerData.TutorialStage = 1;
			playerData.LastSavedTime = DateTime.UtcNow;
			playerData.InterstitialsShown = 0;
			playerData.TreasuresCount = 0;
			playerData.Money = 0;
			playerData.PlayerSquadLevels.Clear();
			playerData.PlayersLevel = 1;
			playerData.PlayerExperience = 0;
			playerData.TreasureCapacityLevel = 1;
			playerData.CastleLevels.Clear();
			playerData.EnvironmentsData.Clear();
			playerData.TaskData.Clear();
			playerData.SightInfos.Clear();

			return playerData;
		}

		public void Read()
		{
			BinaryReader r = null;
			try
			{
				r = new BinaryReader(new FileStream(SaveFile, FileMode.Open));
				var playerData = ProcessPlayerData(r.ReadAllBytes());
				r.Close();

				ApplyPlayerData(playerData);
			}
			catch (Exception e)
			{
				r.Close();
				NewSave();
			}
		}

		public void Save(bool force = false)
		{
			if (force)
			{
				SaveInternal();
				return;
			}

			_timeToSave = Time.time + 0.3f;
			if (!_savingInProgress)
			{
				CoroutineHandler.StartStaticCoroutine(SaveCoroutine(force));
			}
		}

		private void SaveInternal()
		{
			BinaryWriter w = null;
			try
			{
				LastSavedTime = DateTime.UtcNow;
				_lastSaveTime = Time.time;
				w = new BinaryWriter(new FileStream(SaveFile, FileMode.OpenOrCreate, FileAccess.ReadWrite,
					FileShare.Delete));
				w.Write(GetBinaryData());
				w.Close();
			}
			catch (IOException e)
			{
				if (w != null)
					w.Close();
				if (File.Exists(SaveFile))
					File.Delete(SaveFile);
				Save();
			}
		}

		private IEnumerator SaveCoroutine(bool force)
		{
			_savingInProgress = true;
			if (!force)
			{
				while (_timeToSave > Time.time && Time.time - _lastSaveTime < 2f)
					yield return null;
			}

			SaveInternal();
			_savingInProgress = false;
		}

		private void ApplyPlayerData(PlayerData playerData)
		{
			VibrationOn = playerData.VibrationOn;
			SoundOn = playerData.SoundOn;
			MusicOn = playerData.MusicOn;
			PrivacyAndTermsAccepted = playerData.PrivacyAndTermsAccepted;
			LevelCount = playerData.LevelCount;
			LevelLoop = playerData.LevelLoop;
			Rated = playerData.Rated;
			RateUsAttempts = playerData.RateUsAttempts;
			RateUsLastTime = playerData.RateUsLastTime;
			LevelNumber = playerData.LevelNumber;
			TutorialStage = playerData.TutorialStage;
			LastSavedTime = playerData.LastSavedTime;
			InterstitialsShown = playerData.InterstitialsShown;
			TreasuresCount = playerData.TreasuresCount;
			Money = playerData.Money;
			PlayerSquadLevels.Clear();
			PlayerSquadLevels.AddRange(playerData.PlayerSquadLevels);
			PlayersLevel = playerData.PlayersLevel;
			PlayerExperience = playerData.PlayerExperience;
			TreasureCapacityLevel = playerData.TreasureCapacityLevel;
			CastleLevels.Clear();
			CastleLevels.AddRange(playerData.CastleLevels);
			EnvironmentsData.Clear();
			EnvironmentsData.AddRange(playerData.EnvironmentsData);
			TaskData.Clear();
			TaskData.AddRange(playerData.TaskData);
			SightInfos.Clear();
			SightInfos.AddRange(playerData.SightInfos);
		}

		public PlayerData ProcessPlayerData(byte[] data)
		{
			using (var ms = new MemoryStream(data))
			using (var r = new BinaryReader(ms))
			{
				int ver = r.ReadInt32();
				if (ver > _version)
				{
					throw new Exception();
				}

				var pd = GetNewSave();
				pd.VibrationOn = r.ReadBoolean();
				pd.SoundOn = r.ReadBoolean();
				pd.MusicOn = r.ReadBoolean();
				pd.PrivacyAndTermsAccepted = r.ReadBoolean();
				pd.LevelCount = r.ReadInt32();
				pd.LevelLoop = r.ReadInt32();
				pd.Rated = r.ReadBoolean();
				pd.RateUsAttempts = r.ReadInt32();
				var longData = r.ReadInt64();
				var date = DateTime.FromBinary(longData);
				pd.RateUsLastTime = date;
				pd.LevelNumber = r.ReadInt32();
				pd.TutorialStage = r.ReadInt32();

				longData = r.ReadInt64();
				date = DateTime.FromBinary(longData);
				pd.LastSavedTime = date;
				pd.InterstitialsShown = r.ReadInt32();
				pd.TreasuresCount = r.ReadInt32();
				pd.Money = r.ReadInt32();

				var playerSquadsLevelCount = r.ReadInt32();
				for (int i = 0; i < playerSquadsLevelCount; i++)
				{
					var squadId = r.ReadInt32();
					var damageLevel = r.ReadInt32();
					var healthLevel = r.ReadInt32();
					var crowdLevel = r.ReadInt32();
					var armorLevel = r.ReadInt32();
					pd.PlayerSquadLevels.Add(new PlayerSquadLevel()
					{
						SquadId = squadId,
						DamageLevel = damageLevel,
						HealthLevel = healthLevel,
						CrowdLevel = crowdLevel,
						ArmorLevel = armorLevel
					});
				}

				pd.PlayersLevel = r.ReadInt32();
				pd.PlayerExperience = r.ReadInt32();
				pd.TreasureCapacityLevel = r.ReadInt32();

				var castleLevelsCount = r.ReadInt32();
				for (int i = 0; i < castleLevelsCount; i++)
				{
					var countryId = r.ReadInt32();
					var level = r.ReadInt32();
					pd.CastleLevels.Add(new CastleLevel()
					{
						CountryId = countryId,
						Level = level
					});
				}

				var environmentDataCount = r.ReadInt32();
				for (int i = 0; i < environmentDataCount; i++)
				{
					var countryId = r.ReadInt32();
					var buildingId = r.ReadString();
					var built = r.ReadBoolean();
					pd.EnvironmentsData.Add(new EnvironmentData()
					{
						CountryId = countryId,
						BuildingId = buildingId,
						Built = built
					});
				}

				var taskInfoCount = r.ReadInt32();
				for (int i = 0; i < taskInfoCount; i++)
				{
					var countryId = r.ReadInt32();
					var taskId = r.ReadString();
					var progress = r.ReadInt32();
					var rewardGathered = r.ReadBoolean();
					pd.TaskData.Add(new TaskInfo()
					{
						CountryId = countryId,
						TaskId = taskId,
						ProgressCount = progress,
						RewardGathered = rewardGathered
					});
				}

				var sightCount = r.ReadInt32();
				for (int i = 0; i < sightCount; i++)
				{
					var countryId = r.ReadInt32();
					var sightId = r.ReadString();
					var visited = r.ReadBoolean();
					var optionId = r.ReadInt32();
					pd.SightInfos.Add(new SightInfo()
					{
						CountryId = countryId,
						SightId = sightId,
						Visited = visited,
						OptionId = optionId
					});
				}

				return pd;
			}
		}

		public byte[] GetBinaryData()
		{
			using (var ms = new MemoryStream())
			using (var w = new BinaryWriter(ms))
			{
				w.Write(_version);

				w.Write(VibrationOn);
				w.Write(SoundOn);
				w.Write(MusicOn);
				w.Write(PrivacyAndTermsAccepted);
				w.Write(LevelCount);
				w.Write(LevelLoop);
				w.Write(Rated);
				w.Write(RateUsAttempts);
				w.Write(RateUsLastTime.ToBinary());
				w.Write(LevelNumber);
				w.Write(TutorialStage);

				w.Write(LastSavedTime.ToBinary());
				w.Write(InterstitialsShown);
				w.Write(TreasuresCount);
				w.Write(Money);

				w.Write(PlayerSquadLevels.Count);
				for (int i = 0; i < PlayerSquadLevels.Count; i++)
				{
					var lev = PlayerSquadLevels[i];
					w.Write(lev.SquadId);
					w.Write(lev.DamageLevel);
					w.Write(lev.HealthLevel);
					w.Write(lev.CrowdLevel);
					w.Write(lev.ArmorLevel);
				}

				w.Write(PlayersLevel);
				w.Write(PlayerExperience);
				w.Write(TreasureCapacityLevel);

				w.Write(CastleLevels.Count);
				for (int i = 0; i < CastleLevels.Count; i++)
				{
					var lev = CastleLevels[i];
					w.Write(lev.CountryId);
					w.Write(lev.Level);
				}

				w.Write(EnvironmentsData.Count);
				for (int i = 0; i < EnvironmentsData.Count; i++)
				{
					var envData = EnvironmentsData[i];
					w.Write(envData.CountryId);
					w.Write(envData.BuildingId);
					w.Write(envData.Built);
				}

				w.Write(TaskData.Count);
				for (int i = 0; i < TaskData.Count; i++)
				{
					var taskInfo = TaskData[i];
					w.Write(taskInfo.CountryId);
					w.Write(taskInfo.TaskId);
					w.Write(taskInfo.ProgressCount);
					w.Write(taskInfo.RewardGathered);
				}

				w.Write(SightInfos.Count);
				for (int i = 0; i < SightInfos.Count; i++)
				{
					var taskInfo = SightInfos[i];
					w.Write(taskInfo.CountryId);
					w.Write(taskInfo.SightId);
					w.Write(taskInfo.Visited);
					w.Write(taskInfo.OptionId);
				}

				return ms.ToArray();
			}
		}

		public PlayerSquadLevel GetSquadLevels(int squadId)
		{
			var levels = PlayerSquadLevels.FirstOrDefault(l => l.SquadId == squadId);
			if (levels == null)
			{
				levels = new PlayerSquadLevel()
				{
					SquadId = squadId,
					DamageLevel = 1,
					ArmorLevel = 1,
					CrowdLevel = 1,
					HealthLevel = 1
				};
				PlayerSquadLevels.Add(levels);
			}

			return levels;
		}

		public void AddChests(int count)
		{
			TreasuresCount += count;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.ChestsUpdated, count);
		}

		public void AddMoney(int money)
		{
			Money += money;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.MoneyUpdated, money);
		}

		public void AddPlayerLevel(int levelsToAdd = 1)
		{
			PlayersLevel += levelsToAdd;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerLevelChanged);
		}

		public void AddPlayerExp(int exp)
		{
			PlayerExperience += exp;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.PlayerExperienceChanged);
		}

		public int GetCastleLevel(int countryId)
		{
			var level = GetCastleLevelData(countryId);
			return level.Level;
		}

		private CastleLevel GetCastleLevelData(int countryId)
		{
			var level = CastleLevels.FirstOrDefault(cl => cl.CountryId == countryId);
			if (level == null)
			{
				level = new CastleLevel() { CountryId = countryId, Level = 1 };
				CastleLevels.Add(level);
			}

			return level;
		}

		public void UpgradeCastleLevel(int countryId)
		{
			var level = GetCastleLevelData(countryId);
			level.Level++;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.CastleUpgrade);
		}

		public EnvironmentData GetEnvironmentData(int countryId, string buildingId)
		{
			var envData = EnvironmentsData.FirstOrDefault(d => d.CountryId == countryId && d.BuildingId == buildingId);
			if (envData == null)
			{
				envData = new EnvironmentData()
				{
					CountryId = countryId,
					BuildingId = buildingId,
					Built = false
				};
				EnvironmentsData.Add(envData);
			}

			return envData;
		}

		public void BuildEnvironment(int countryId, string buildingId)
		{
			var data = GetEnvironmentData(countryId, buildingId);
			data.Built = true;
			Save();
			EventHandler.ExecuteEvent(InGameEvents.EnvironmentBuilt, buildingId);
		}

		public TaskInfo GetLevelTaskInfo(int countryId, string taskId)
		{
			var taskInfo = TaskData.FirstOrDefault(td => td.CountryId == countryId && td.TaskId == taskId);
			if (taskInfo == null)
			{
				taskInfo = new TaskInfo()
				{
					CountryId = countryId,
					TaskId = taskId,
					ProgressCount = 0,
					RewardGathered = false
				};
				TaskData.Add(taskInfo);
			}

			return taskInfo;
		}

		public void ClaimTaskReward(int countryId, string taskId)
		{
			var task = GetLevelTaskInfo(countryId, taskId);
			task.RewardGathered = true;
			EventHandler.ExecuteEvent(InGameEvents.TaskCompleted);
		}

		public SightInfo GetSightInfo(string sightId)
		{
			var sightInfo = SightInfos.FirstOrDefault(td => td.SightId == sightId);
			if (sightInfo == null)
			{
				sightInfo = new SightInfo()
				{
					CountryId = GameplayManager.Instance.CountryId,
					SightId = sightId,
					Visited = false,
					OptionId = -1
				};
				SightInfos.Add(sightInfo);
			}

			return sightInfo;
		}
		
		public SightInfo GetSightInfo(int countryId, string sightId)
		{
			var sightInfo = SightInfos.FirstOrDefault(td => td.CountryId == countryId && td.SightId == sightId);
			if (sightInfo == null)
			{
				sightInfo = new SightInfo()
				{
					CountryId = countryId,
					SightId = sightId,
					Visited = false,
					OptionId = -1
				};
				SightInfos.Add(sightInfo);
			}

			return sightInfo;
		}

		public void SightVisit(int countryId, string sightId, int optionId)
		{
			var sight = GetSightInfo(countryId, sightId);
			sight.Visited = true;
			sight.OptionId = optionId;
			EventHandler.ExecuteEvent(InGameEvents.LevelSightVisited, sightId, optionId);
		}
	}
}