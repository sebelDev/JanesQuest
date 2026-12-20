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
		
		Vector2 velocity = _player.Velocity;

		float direction = _player.Controller.GetAxis("left", "right");
		
		if (!Mathf.IsZeroApprox(direction))
		{
			_player.LastDirection = Mathf.Sign(direction);
			_player.Sprite.FlipH = _player.LastDirection < 0;
		}

		velocity.X = Mathf.MoveToward(velocity.X, direction * Player.RunSpeed, Player.Acceleration * (float)delta);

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
				if (!_player.IsPlayingAnimation("run"))
				{
					_player.PlayAnimation("run");
				}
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
