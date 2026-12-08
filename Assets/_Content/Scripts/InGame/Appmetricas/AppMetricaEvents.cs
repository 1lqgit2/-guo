// AppMetrica（Yandex 统计 SDK）已从工程移除，只保留抖音 SDK。
// 本文件保留原有公共 API 作为空实现，避免修改 GameplayManager / TaskBase /
// TutorialManager / ServantsUpgradeUi 等调用点。
// 需要恢复统计时：把 Backup_RemovedSDK_* 里的 AppMetrica 目录拷回 Assets，
// 再用同目录下的 AppMetricaEvents.cs.bak 覆盖本文件即可。

namespace _Content.InGame.Appmetricas
{
	public static class AppMetricaEvents
	{
		public static void SendPurchaseEvent(string inappId, string currency, string price /*, InAppCategory category*/)
		{
		}

		public static void SendRateUs(int rateResult)
		{
		}

		public static void SendTutorialStage(int stage)
		{
		}

		public static void PlayerLevelUp(int playerLevel, int squadHealthLevel, int squadDamageLevel,
			int squadCrowdLevel, int squadArmorLevel)
		{
		}

		public static void ServantsLevelUp(int servantsLevel)
		{
		}

		public static void CompleteMission(string missionId, int missionsCompleted)
		{
		}
	}
}
