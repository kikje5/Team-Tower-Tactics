using System;

namespace Blok3Game.Units;

public class SpecialAction
{
	public Action<SpecialActionInput> action;
	public Func<SpecialActionInput, bool> validTarget;

	public SpecialAction(Action<SpecialActionInput> action, Func<SpecialActionInput, bool> validTarget)
	{
		this.action = action;
		this.validTarget = validTarget;
	}
}