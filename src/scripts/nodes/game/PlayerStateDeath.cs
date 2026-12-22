using Godot;
using System;

public partial class PlayerStateDeath : State
{

	[Export]
	private Player _player;

	private int _currentDirection = 1;

	private float _time = 0.0f;

	private Vector2 _velocity;


	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_time = 0.0f;
		_currentDirection = -_player.LastDirection;
		_velocity = new Vector2(200.0f * _currentDirection, -750.0f);

		_player.Velocity = Vector2.Zero;
	}

	public override void StatePhysicsProcess(double delta)
	{	

		_time += (float)delta;

		_player.PlayAnimation("death");

		if (_time <= 0.1f)
		{
			return;
		}

		_velocity.Y = Mathf.MoveToward(_velocity.Y, Player.FallSpeed, Player.Gravity * (float)delta);
		_player.Position += _velocity * (float)delta;
	}
}
