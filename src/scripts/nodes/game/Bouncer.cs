using Godot;

[Tool]
public partial class Bouncer : Strikable
{
	// Onready.
	private CollisionShape2D _collisionShape;

	// Onready.
	private Sprite2D _sprite;

	[Export]
	public float Radius = 40.0f;

    public override void _Ready()
    {
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape");
		_sprite = GetNode<Sprite2D>("Sprite");

		Update();
    }

	private void Update()
	{
		CircleShape2D shape = (CircleShape2D)_collisionShape.Shape;
		shape.Radius = Radius;

		float scale = Radius / 40.0f;
		_sprite.Scale = new Vector2(scale, scale);
	}

    public override void _Process(double delta)
    {
        Update();
    }

    public override void OnDive(Player player)
    {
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
