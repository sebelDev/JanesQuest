using Godot;
using System;

public partial class Strikable : Area2D
{

	[Export]
	public bool Enabled = true;

	[ExportGroup("Dive")]

	[Export]
	public bool HitByDive = true;

	[Export]
	public bool InterruptDive = true;

	// General method for striking called by diving, poking and dashing if no override function is provided
	public virtual void OnStruck()
	{
		GD.Print("Ouch!");
	}

	// Called when hit by a diving player. Defaults to OnStruck if not overridden.
	public virtual void OnDive(Player player)
	{
		OnStruck();
	}
}
