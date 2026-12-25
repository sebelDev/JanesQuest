using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Player character. Mainly uses a StateMachine.
[GlobalClass]
public partial class Player : CharacterBody2D
{

	[Signal]
	public delegate void DiedEventHandler();

	[Signal]
	public delegate void LandedOnFloorEventHandler();

	// Speed when moving horizontally.
	public const float RunSpeed = 360.0f;

	// The rate at which the player's horizontal velocity moves to _runSpeed.
	// Multiplied by delta.
	public const float Acceleration = 4200.0f;

	// Gravity that is applied if the player's vertical velocity is upwards.
	public const float SlowGravity = 2000.0f;

	// Gravity applied (in general)
	public const float Gravity = 4750.0f;

	// Speed when falling
	public const float FallSpeed = 900.0f;

	// Maximum falling speed
	public const float FastFallSpeed = 1050.0f;

	public const float WallFallSpeed = 500.0f;

	// How fast to move upwards when jumping
	public const float JumpForce = -450.0f;

	public bool CanJump = false;

	public int LastDirection = 1;

	[Export]
	public Controller Controller;

	[Export]
	public bool HasSkateboard = true;

	public bool IsWallSliding = false;

	private bool _wasOnFloor = true;

	// Onready.
	public StateMachine StateMachine;

	// Onready.
	public CollisionShape2D CollisionShape;

	// Onready.
	public AnimatedSprite2D Sprite;

	// Onready. Used to detect walls on the left for wall jumps.
	public RayCast2D WallRayL;

	// Onready. Used to detect walls on the right for wall jumps.
	public RayCast2D WallRayR;

	private int _lastWallJumpDirection = 0;

	// Onready.
	private RayCast2D _groundRay;

	// Onready.
	private Timer _jumpTimer;

	// Onready.
	private Timer _jumpBuffer;

	// Onready.
	private Timer _coyoteTimer;

	// Onready.
	private Timer _wallJumpTimer;

	// Onready.
	private Area2D _strikableDetector;

	public override void _Ready()
	{
		StateMachine = GetNode<StateMachine>("StateMachine");
		WallRayL = GetNode<RayCast2D>("WallRayL");
		WallRayR = GetNode<RayCast2D>("WallRayR");
		CollisionShape = GetNode<CollisionShape2D>("CollisionShape");
		Sprite = GetNode<AnimatedSprite2D>("Sprite");

		_groundRay = GetNode<RayCast2D>("GroundRay");
		_strikableDetector = GetNode<Area2D>("StrikableDetector");

		_jumpBuffer = GetNode<Timer>("JumpBuffer");
		_jumpTimer = GetNode<Timer>("JumpTimer");
		_coyoteTimer = GetNode<Timer>("CoyoteTimer");
		_wallJumpTimer = GetNode<Timer>("WallJumpTimer");
	}

	public void PlaySound(string name)
	{
		AudioStreamPlayer2D sound = GetNodeOrNull<AudioStreamPlayer2D>("Sounds/" + name);
		sound?.Play();
	}

	// Plays an animation.
	// Does nothing if restartIfPlaying is false and the sprite is already playing the given animation.
	public void PlayAnimation(string name, bool restartIfPlaying = false)
	{

		bool sameAnimation = Sprite.IsPlaying() && Sprite.Animation == name;

		if (sameAnimation && (!restartIfPlaying))
		{
			return;
		}

		int frame = Sprite.Frame;
		float progress = Sprite.FrameProgress;

		Sprite.Play(name);

		if (!restartIfPlaying)
		{
			Sprite.SetFrameAndProgress(frame, progress);
		}

		// This function would use the spear variant automatically.
		// But this game doesn't have spears yet
	}

	public bool IsPlayingAnimation(string name)
	{
		return Sprite.Animation == name;
	}

	// Returns the direction of the slidable wall to the side of the player.
	// 0 if no wall.
	public int GetWallDirection()
	{
		if (WallRayL.IsColliding())
		{
			return -1;
		}

		if (WallRayR.IsColliding())
		{
			return 1;
		}

		return 0;
	}

	private Vector2 ApplyGeneralGravity(Vector2 velocity, double delta)
	{
		// Gravity
		float currentGravity = Gravity;

		if (velocity.Y <= 0.0f)
		{
			currentGravity = SlowGravity;
		}
		velocity.Y = Mathf.MoveToward(velocity.Y, FallSpeed, currentGravity * (float)delta);

		if (velocity.Y >= FallSpeed)
		{
			velocity.Y = FastFallSpeed;
		}

		return velocity;
	}

	// Gravity when sliding against a wall.
	private Vector2 ApplyWallGravity(Vector2 velocity, double delta)
	{
		// Gravity
		float currentGravity = SlowGravity;

		velocity.Y = Mathf.Min(velocity.Y, WallFallSpeed);
		velocity.Y = Mathf.MoveToward(velocity.Y, WallFallSpeed, currentGravity * (float)delta);

		return velocity;
	}

	// Moves player up if the jump button is held, accounting for jump buffer and coyote time.
	private Vector2 HandleGeneralJump(Vector2 velocity)
	{
		if (Controller.IsActionPressed("jump"))
		{
			
			if ((CanJump || _coyoteTimer.TimeLeft > 0.0f) && _jumpTimer.TimeLeft <= 0.0f)
			{
				PlaySound("PlayerJump");
				_jumpTimer.Start();
				_jumpBuffer.Stop();
				_coyoteTimer.Stop();
				CanJump = false;
			}

			if (_jumpTimer.TimeLeft > 0.0f)
			{	

				velocity.Y = JumpForce;

				// Bumped head on ceiling, interrupt jump
				if (IsOnCeiling())
				{
					velocity.Y = 0.0f;
					_jumpTimer.Stop();
				}
			}
		}
		else
		{
			_jumpTimer.Stop();
		}

		return velocity;
	}

	public void SetStrikableMonitoring(bool monitoring)
	{
		_strikableDetector.Monitoring = monitoring;
	}

	// Handles jump and gravity simultaneously. Also does wall jumps, and if allowed, diving.
	// The reason for most of this physics code being here instead of in PlayerStatePhysics is because both the physics state and skating state need to use this.
	public Vector2 ApplyGeneralVerticalPhysics(Vector2 velocity, double delta, bool allowDive)
	{
		int wallDirection = GetWallDirection();
		bool canWallJump = wallDirection != 0 && IsOnWall();

		// Reset vertical velocity on the groumd.
		if (IsOnFloor())
		{

			if (!_wasOnFloor)
			{
				EmitSignal(SignalName.LandedOnFloor);
			}

			IsWallSliding = false;
			velocity.Y = Mathf.Min(0.0f, velocity.Y);

			if ((!Controller.IsActionPressed("jump")) || _jumpBuffer.TimeLeft > 0.0f)
			{
				CanJump = true;
				_coyoteTimer.Stop();
			}
		}
		else
		{	
			
			// Wall sliding. Apply less gravity when the player is clinging to a wall.
			int direction = Mathf.Sign(Controller.GetAxis("left", "right"));
			if (canWallJump && wallDirection == direction && velocity.Y >= 0.0f)
			{
				if (!IsWallSliding)
				{
					PlaySound("PlayerGripWall");
				}
				IsWallSliding = true;
				velocity = ApplyWallGravity(velocity, delta);
			}
			else
			{			
				IsWallSliding = false;
				velocity = ApplyGeneralGravity(velocity, delta);
			}

			// Jump buffer. Allows regular jumps and wall jumps.
			if (Controller.IsActionJustPressed("jump"))
			{	
				
				GD.Print("Pressed jump in midair");

				if (allowDive && !((_groundRay.IsColliding() && velocity.Y > 0.0f) || canWallJump || _coyoteTimer.TimeLeft > 0.0f))
				{	
					
					GD.Print("Dive!");

					if (direction == 0)
					{
						direction = LastDirection;
					}

					Variant flags = Variant.CreateFrom(direction);
					StateMachine.ChangeState("Diving", flags);
					return velocity;
				}
				
				_jumpBuffer.Start();
				GD.Print("Buffer jump!");
			}

			// Wall jump.
			if (canWallJump && (Controller.IsActionJustPressed("jump") || (_jumpBuffer.TimeLeft > 0.0f && Controller.IsActionPressed("jump")) ))
			{

				if (StateMachine.CurrentStateName != "Physics")
				{
					StateMachine.ChangeState("Physics");
				}

				PlaySound("PlayerJump");
				_lastWallJumpDirection = wallDirection;

				CanJump = false;

				velocity.Y = JumpForce * 1.5f;
				velocity.X = -wallDirection * RunSpeed;
				PlaySound("PlayerGripWall");

				_jumpBuffer.Stop();
				_wallJumpTimer.Start();
			}

			// Coyote time
			if (CanJump)
			{	
				_coyoteTimer.Start();
				CanJump = false;
			}

		}

		if (_wallJumpTimer.TimeLeft > 0.0f)
		{
			velocity.X = -_lastWallJumpDirection * RunSpeed * 2.2f;
		}

		velocity = HandleGeneralJump(velocity);
		
		_wasOnFloor = IsOnFloor();
		return velocity;
	}

	public List<Strikable> GetStruckObjects()
	{
		List<Strikable> objects = [];

		foreach (Strikable obj in _strikableDetector.GetOverlappingAreas()) 
		{
			objects.Add(obj);
		}

		return objects;
	}

	public void OnStrikableDetectorEntered(Area2D area)
	{	
		Strikable strikable = (Strikable)area;

		if (!strikable.Enabled || !strikable.HitByDive)
		{
			return;
		}

		if (strikable.InterruptDive)
		{	
			StateMachine.ChangeState("Physics");
			Velocity = new Vector2(0.0f, -850.0f);
		}
		
		strikable.OnDive(this);

		// Diving will have moved forwards. Cancel it out by moving backwards by one frame's worth.
		MoveAndCollide(new Vector2(-Velocity.X, 0.0f) / 60.0f);

	}

	// Death.
	public void Die()
	{
		GD.Print("Player died!");
		StateMachine.ChangeState("Death");
		EmitSignal(SignalName.Died);
	}

	// Die when touching a killzone
	private void OnKillzoneDetectorEntered(Node2D body)
	{
		GD.Print(body);
		Die();
	}

	// Play the footstep sound during the run animation
	private void OnSpriteFrameChanged()
	{
		if (IsPlayingAnimation("run") && Sprite.IsPlaying())
		{
			if (Sprite.Frame == 1)
			{
				PlaySound("PlayerFootstep");
			}
		}
	}

	// Play a footstep sound whenever the player lands on the floor
	private void OnLanded()
	{
		if (StateMachine.CurrentStateName == "Physics")
		{
			PlaySound("PlayerFootstep");
		}
		else if (StateMachine.CurrentStateName == "Skating")
		{
			PlaySound("SkateLand");
		}
	}
}
