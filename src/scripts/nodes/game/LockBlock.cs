using Godot;
using System;

[GlobalClass] [Tool]
public partial class LockBlock : StaticBody2D
{	

	[Export]
	public Vector2I Size;

	// Onready.
	private NinePatchRect _blockSprite;

	// Onready.
	private Sprite2D _lockSprite;

	// Onready.
	private RigidBody2D _lockBody;

	// Onready.
	private CollisionShape2D _collisionShape;

	private Texture2D _unlockTexture;

	// Change size of sprites and collision
	public void Update()
	{	

		_unlockTexture = GD.Load<Texture2D>("uid://deux02hvhq5lb");

		_blockSprite.Size = Size;
		_blockSprite.Position = Size / -2;

		RectangleShape2D shape = (RectangleShape2D)_collisionShape.Shape;
		shape.Size = Size;
	}

	public void Unlock()
	{
		QueueFree();
		
		Node parent = GetParent();
		_lockBody.Reparent(parent);
		_lockBody.ProcessMode = ProcessModeEnum.Inherit;

		_lockBody.ApplyImpulse(new Vector2(70.0f, -300.0f), new Vector2(-3.0f, -1.0f));

		_lockSprite.Texture = _unlockTexture;
	}

	// Set onready variables and update.
	public override void _Ready()
	{
		_blockSprite = GetNode<NinePatchRect>("BlockSprite");
		_lockBody = GetNode<RigidBody2D>("LockBody");
		_lockSprite = GetNode<Sprite2D>("LockBody/Sprite");
		_collisionShape = GetNode<CollisionShape2D>("CollisionShape");

		Update();
	}

	// Update.
	public override void _Process(double delta)
	{
		Update();
	}
}
