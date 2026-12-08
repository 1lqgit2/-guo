namespace _Content.InGame.Core
{
	public class Link: ILink
	{
		readonly IState _nextState;
        
		public Link(IState nextState)
		{
			_nextState = nextState;
		}

		public bool Validate(out IState nextState)
		{
			nextState = _nextState;
			return true;
		}
	}
}