using System.Collections;
using System.Collections.Generic;

namespace _Content.InGame.Core
{
	public abstract class AbstractState: IState
	{
		public virtual string Name { get; set; }

		readonly List<ILink> _links = new ();

		public virtual void Enter()
		{
		}

		public abstract IEnumerator Execute();

		public virtual void Exit()
		{
		}

		public virtual void AddLink(ILink link)
		{
			if (!_links.Contains(link))
			{
				_links.Add(link);
			}
		}

		public virtual void RemoveLink(ILink link)
		{
			if (_links.Contains(link))
			{
				_links.Remove(link);
			}
		}

		public virtual void RemoveAllLinks()
		{
			_links.Clear();
		}

		public virtual bool ValidateLinks(out IState nextState)
		{
			if (_links != null && _links.Count > 0)
			{
				foreach (var link in _links)
				{
					var result = link.Validate(out nextState);
					if (result)
					{
						return true;
					}
				}
			}

			//default
			nextState = null;
			return false;
		}

		public void EnableLinks()
		{
			foreach (var link in _links)
			{
				link.Enable();
			}
		}
        
		public void DisableLinks()
		{
			foreach (var link in _links)
			{
				link.Disable();
			}
		}
	}
}