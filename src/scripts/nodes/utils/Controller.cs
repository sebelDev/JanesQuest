using Godot;
using System;

// Node that acts as a middleman between objects in the game that receive input and Godot's Input singleton.
// Can be enabled and disabled to easily block inputs.
[GlobalClass]
public partial class Controller : Node
{

	// If false, the node will act as if the controller/input device is completely untouched.
	[Export]
	public bool Enabled = true;

	public bool IsActionPressed(string action)
	{
		return Input.IsActionPressed(action) && Enabled;
	}

	public bool IsActionJustPressed(string action)
	{
		return Input.IsActionJustPressed(action) && Enabled;
	}

	public bool IsActionJustReleased(string action)
	{
		return Input.IsActionJustReleased(action) && Enabled;
	}

	public float GetActionStrength(string action)
	{

		if (!Enabled)
		{
			return 0.0f;
		}

		return Input.GetActionStrength(action);
	}

	public float GetAxis(string negativeAction, string positiveAction)
	{

		if (!Enabled)
		{
			return 0.0f;
		}

		return -Input.GetActionStrength(negativeAction) + Input.GetActionStrength(positiveAction);
	}
}
