using Godot;
using System;
using System.ComponentModel;

public partial class Signpost : Area2D
{

	[Export]
	public Level Level;

	[Export]
	private bool facingRight = true;

	public void OnBodyEntered(Node2D body)
	{	

		//Variant flags = Variant.CreateFrom(facingRight);

		Player player = (Player)body;
		player.StateMachine.ChangeState("WalkOffscreen", facingRight);
		player.SetCollisionLayerValue(3, false);

		Level.EmitSignal(Level.SignalName.LevelComplete);
	}
}
