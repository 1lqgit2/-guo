using _Content.InGame.Managers;
using Common.UI;

namespace _Content.InGame.UI.Character
{
	public class BattleFailedUi: UIViewWrapper
	{
		public void OnReturnToCastle()
		{
			GameplayManager.Instance.RecreateEnemiesSquadWithHalfMight();
			GameplayManager.Instance.TeleportPlayerToCastleWithHeal();
		}
	}
}