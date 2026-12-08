namespace _Content.InGame.Core
{
	public interface ILink
	{
		bool Validate(out IState nextState);
		void Enable(){}
		void Disable(){}
	}
}