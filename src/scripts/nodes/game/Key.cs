using Godot;
using System;
using System.ComponentModel;

public partial class Key : Area2D
{

	[Export]
	public LockBlock Lock;

	public void OnBodyEntered(Node2D body)
	{
		Lock.Unlock();
		QueueFree();
	}
}
