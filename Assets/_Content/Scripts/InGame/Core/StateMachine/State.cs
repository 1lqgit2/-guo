using System;
using System.Collections;

namespace _Content.InGame.Core
{
	public class State : AbstractState
	{
		readonly Action _onExecute;
		private readonly Action _onExit;

		public State(Action onExecute, Action onExit)
		{
			_onExecute = onExecute;
			_onExit = onExit;
		}

		public override void Exit()
		{
			base.Exit();
			_onExit?.Invoke();
		}

		public override IEnumerator Execute()
		{
			yield return null;
			_onExecute?.Invoke();
		}
	}
}