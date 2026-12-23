using Godot;
using System;

// State for diving. Diagonal downwards movement in a given horizontal direction until the ground or a wall is hit.
// It is assumed that the StateMachine set for this node and the player's node are the same.
public partial class PlayerStateDiving : State
{

	private const float _diveSpeed = 600.0f;

	[Export]
	private Player _player;

	private int _currentDirection = 0;

	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_currentDirection = (int)flags.Value;

		_player.LastDirection = _currentDirection;
		_player.Sprite.FlipH = _currentDirection < 0;
		_player.SetCollisionMaskValue(2, true);

		_player.SetStrikableMonitoring(true);

		_player.PlaySound("SkateDive");
	}

	public override void StatePhysicsProcess(double delta)
	{	

		if (_player.Controller.IsActionJustPressed("down"))
		{
			StateMachine.ChangeState("Physics");
			return;
		}

		Vector2 velocity = new Vector2(_currentDirection * _diveSpeed, _diveSpeed);

		_player.PlayAnimation("dive");
		_player.Velocity = velocity;
		_player.MoveAndSlide();

		if (_player.IsOnWall())
		{
			StateMachine.ChangeState("Physics");
			return;
		}

		if (_player.IsOnFloor())
		{
			Variant flags = Variant.CreateFrom(_currentDirection);
			StateMachine.ChangeState("Skating", flags);
			return;
		}
	}

    public override void OnStateExited(string nextState, Variant? flags = null)
    {
        _player.SetStrikableMonitoring(false);
    }
}
