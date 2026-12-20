using Godot;
using System;

public partial class Killzone : Area2D
{
	public void OnBodyEntered(Node2D body)
	{
		GD.Print("Entered");
		Player player = (Player)body;
		player.Die();
	}
}
