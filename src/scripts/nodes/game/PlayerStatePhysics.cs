using Godot;
using Godot.Collections;
using System;

// State for main player physics code.
// It is assumed that the StateMachine set for this node and the player's node are the same.
public partial class PlayerStatePhysics : State
{

	[Export]
	private Player _player;
	
	#nullable enable
	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_player.SetCollisionMaskValue(2, false);
	}
	#nullable disable

	// Handles horizontal movement, jumping and gravity.
	public override  void StatePhysicsProcess(double delta)
	{	

		if (_player.Controller.IsActionJustPressed("debug"))
		{
			_player.StateMachine.ChangeState("Debug");
			return;
		}
		
		Vector2 velocity = _player.Velocity;

		float direction = _player.Controller.GetAxis("left", "right");
		
		if (!Mathf.IsZeroApprox(direction))
		{
			_player.LastDirection = Mathf.Sign(direction);
			_player.Sprite.FlipH = _player.LastDirection < 0;
		}

		float targetSpeed = direction * Player.RunSpeed;

		// Decelerate slower when moving faster than run speed in midair
		float acceleration = Player.Acceleration;
		if (Mathf.Abs(velocity.X) > Mathf.Abs(targetSpeed) && Mathf.Sign(direction) == Mathf.Sign(velocity.X) && !_player.IsOnFloor())
		{
			acceleration /= 3.0f;
		}

		velocity.X = Mathf.MoveToward(velocity.X, targetSpeed, acceleration * (float)delta);

		velocity = _player.ApplyGeneralVerticalPhysics(velocity, delta, _player.HasSkateboard);

		_player.Velocity = velocity;
		_player.MoveAndSlide();

		Animate();

	}

	private void Animate()
	{
		if (_player.IsWallSliding)
		{
			_player.PlayAnimation("wallslide");
			return;
		}

		if (_player.IsOnFloor())
		{
			if (Mathf.Abs(_player.Velocity.X) > 0.0f)
			{

				//float customSpeed = Mathf.Abs(_player.Velocity.X) / Player.RunSpeed;
				_player.PlayAnimation("run");
			}
			else
			{
				int verticalAxis = Mathf.Sign(_player.Controller.GetAxis("down", "up"));

				if (verticalAxis == 1)
				{
					_player.PlayAnimation("lookup");
				}
				else if (verticalAxis == -1)
				{
					_player.PlayAnimation("lookdown");
				}
				else
				{
					_player.PlayAnimation("idle");
				}
			}
		}
		else
		{
			if (_player.Velocity.Y > 0.0f)
			{
				if (!_player.IsPlayingAnimation("fall"))
				{
					_player.PlayAnimation("fall");
				}
			}
			else
			{
				_player.PlayAnimation("jump");
			}
		}
	}

	#nullable enable
	public override void OnStateExited(string nextState, Variant? flags = null)
	{
		//GD.Print("State exited!", flags);
	}
	#nullable disable
}
