using Godot;
using System;

public partial class PlayerStateDebug : State
{

	public const float Speed = 800.0f;

	[Export]
	private Player _player;

    public override void StatePhysicsProcess(double delta)
    {
        Vector2 velocity = new Vector2(
			_player.Controller.GetAxis("left", "right"),
			_player.Controller.GetAxis("up", "down")
		) * Speed;

		_player.Velocity = velocity;
		_player.Position += _player.Velocity * (float)delta;

		if (_player.Controller.IsActionJustPressed("debug"))
		{
			_player.StateMachine.ChangeState("Physics");
			return;
		}
    }
}
