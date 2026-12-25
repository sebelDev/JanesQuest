using Godot;
using System;

[GlobalClass]
public partial class Level : Node2D
{

	[Signal]
	public delegate void LevelCompleteEventHandler();

	[Export]
	public Marker2D SpawnPoint;

	[Export]
	public TileMapLayer Terrain;
	
}
