using Godot;
using System;

public partial class PlayerStateWalkOffscreen : State
{

	[Export]
	private Player _player;

	private bool _isSkating = false;

	private bool _facingRight = true;

	public override void OnStateEntered(string lastState, Variant? flags = null)
	{
		_facingRight = (bool)flags;
		_isSkating = lastState == "Skating";// || lastState == "Diving";
		//_player.Velocity = new Vector2(_player.Velocity.X, Mathf.Max(_));

		GD.Print(_isSkating, _facingRight);
	}

    public override void StatePhysicsProcess(double delta)
    {	

		Vector2 velocity = _player.Velocity;

        if (_isSkating)
		{
			velocity.X = 600.0f;
			if (!_player.IsOnFloor())
			{
				_player.PlayAnimation("skate_fall");
			}
			else
			{	
				_player.PlayAnimation("skate");
			}

		}
		else
		{
			velocity.X = 360.0f;
			if (!_player.IsOnFloor())
			{
				_player.PlayAnimation("fall");
			}
			else
			{	
				_player.PlayAnimation("run");
			}
		}

		if (!_facingRight)
		{
			velocity.X *= -1;
		}

		velocity.Y = Mathf.MoveToward(velocity.Y, 900.0f, 4750.0f * (float)delta);

		_player.Sprite.FlipH = !_facingRight;

		_player.Velocity = velocity;
		_player.MoveAndSlide();
    }
}
