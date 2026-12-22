using Godot;
using System;

// State for player skating.
// It is assumed that the StateMachine set for this node and the player's node are the same.
public partial class PlayerStateSkating : State
{
	private const float _skateSpeed = 600.0f;

	[Export]
	private Player _player;

	private int _currentDirection = 0;

	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_currentDirection = (int)flags.Value;
	}

	public override void StatePhysicsProcess(double delta)
	{	

		if (_player.Controller.IsActionJustPressed("down"))
		{
			StateMachine.ChangeState("Physics");
			return;
		}

		Vector2 velocity = _player.Velocity;

		int direction = Mathf.Sign(_player.Controller.GetAxis("left", "right"));
		float targetSpeed = _currentDirection * _skateSpeed;
		if (direction != _currentDirection && direction != 0)
		{
			targetSpeed = 0.0f;
		}

		velocity.X = Mathf.MoveToward(velocity.X, targetSpeed, Player.Acceleration * (float)delta / 2.0f);
		velocity = _player.ApplyGeneralVerticalPhysics(velocity, delta, true);

		// Cancel if the player dived during the function called above. (However this can cause a single frame of movement to be cancelled)
		if (StateMachine.CurrentStateName != "Skating")
		{
			return;
		}

		_player.Velocity = velocity;
		_player.MoveAndSlide();

		if (_player.IsOnWall() || Mathf.IsZeroApprox(_player.Velocity.X))
		{
			StateMachine.ChangeState("Physics");
			return;
		}

		if (_player.IsOnFloor())
		{	
			if (targetSpeed == 0.0f)
			{
				_player.PlayAnimation("skate_fall");
			}
			else if (!Mathf.IsEqualApprox(_player.Velocity.X, targetSpeed))
			{
				_player.PlayAnimation("skate_lean");
			}
			else
			{
				if (_player.Controller.IsActionPressed("up"))
				{
					_player.PlayAnimation("skate_lookup");
				}
				else
				{
					_player.PlayAnimation("skate");
				}
			}
		}
		else
		{
			if (_player.Velocity.Y > 0.0f)
			{
				_player.PlayAnimation("skate_fall");
			}
			else
			{
				_player.PlayAnimation("skate_jump");
			}
		}
	}
}
