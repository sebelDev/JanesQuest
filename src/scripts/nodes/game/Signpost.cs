using Godot;
using System;
using System.ComponentModel;

[Tool]
public partial class Signpost : Area2D
{

	// Must be of type Level.
	[Export]
	public Node2D LevelNode;

	[Export]
	private bool facingRight = true;

	[Export]
	private int height = 480;

	// Onready.
	private CollisionShape2D _collisionShape;

	// Onready.
	private Sprite2D _sprite;

	public void Update()
	{
		_collisionShape.Position = new Vector2(0.0f, height / -2.0f);
		RectangleShape2D shape = (RectangleShape2D)_collisionShape.Shape;
		shape.Size = new Vector2(80.0f, height);
		_sprite.FlipH = !facingRight;
	}

    public override void _Ready()
    {
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape");
		_sprite = GetNode<Sprite2D>("Sprite");
		Update();
    }

    public override void _Process(double delta)
    {
        Update();
    }

	public void OnBodyEntered(Node2D body)
	{	

		//Variant flags = Variant.CreateFrom(facingRight);

		Player player = (Player)body;
		player.StateMachine.ChangeState("WalkOffscreen", facingRight);
		player.SetCollisionLayerValue(3, false);

		Level level = (Level)LevelNode;
		level.EmitSignal(Level.SignalName.LevelComplete);
	}
}
