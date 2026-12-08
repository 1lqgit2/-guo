using System.Collections;

namespace _Content.InGame.Core
{
	public interface IState
	{
		void Enter();
		
		IEnumerator Execute();
		
		void Exit();
		void AddLink(ILink link);
		void RemoveLink(ILink link);
		void RemoveAllLinks();

		/// <summary>
		/// The owner state-machine calls this method to examine all the links of the state and determines if it should
		/// transit to the next state.The state-machine will transit to the next state determined by the first open link
		/// of the current state. If all links of the state return false, the state-machine remains in the current state.
		/// </summary>
		/// <param name="nextState">The next state that the first open link points to</param>
		/// <returns>true: the state-machine should transit to the next step</returns>
		bool ValidateLinks(out IState nextState);
		void EnableLinks();
		void DisableLinks();
	}
}