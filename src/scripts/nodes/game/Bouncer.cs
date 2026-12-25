using Godot;

[Tool]
public partial class Bouncer : Strikable
{
	// Onready.
	private CollisionShape2D _collisionShape;

	// Onready.
	private Sprite2D _sprite;

	// Onready.
	private AudioStreamPlayer2D _hitSound;

	// Onready.
	private AudioStreamPlayer2D _metalSound;

	private Tween _currentTween;

	[Export]
	public float Radius = 40.0f;

    public override void _Ready()
    {
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape");
		_sprite = GetNode<Sprite2D>("Sprite");
		_hitSound = GetNode<AudioStreamPlayer2D>("HitSound");
		_metalSound = GetNode<AudioStreamPlayer2D>("MetalSound");

		Update();
    }

	private void Update()
	{
		CircleShape2D shape = (CircleShape2D)_collisionShape.Shape;
		shape.Radius = Radius;

		float scale = Radius / 90.0f;
		_sprite.Scale = new Vector2(scale, scale);
	}

    public override void _Process(double delta)
    {
        Update();
    }

	// Bumps the sprite in a certain direction
	private void AnimateImpactFromPosition(Vector2 global)
	{
		Vector2 difference = ToLocal(global);
		Vector2 direction = difference.Normalized();

		_sprite.Position = direction * - 12.0f;

		if (_currentTween != null)
		{
			_currentTween.Stop();
		}

		_currentTween = GetTree().CreateTween();
		_currentTween.SetEase(Tween.EaseType.Out);
		_currentTween.SetTrans(Tween.TransitionType.Cubic);
		_currentTween.TweenProperty(_sprite, new NodePath(Node2D.PropertyName.Position), Vector2.Zero, 0.1f);
		_currentTween.Play();
	}

    public override void OnDive(Player player)
    {	

		AnimateImpactFromPosition(player.GlobalPosition);

		_hitSound.Play();
		_metalSound.Play();

        player.StateMachine.ChangeState("Physics");
		player.Velocity = new Vector2(0.0f, -1000.0f);

		// If the Y position of the centre of the player is lower than this object's centre's Y position, move them up
		float yDifference = GlobalPosition.Y - (player.GlobalPosition.Y - 35.0f);

		if (yDifference >= 0)
		{
			return;
		}

		Vector2 motion = new Vector2(0.0f, yDifference);
		player.MoveAndCollide(motion);
    }
}
