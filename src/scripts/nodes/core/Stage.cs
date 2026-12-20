using Godot;
using System;

public partial class Stage : CanvasGroup
{
	[Export]
	public LevelSequence LevelSequence;

	[Export]
	public int CurrentLevelIndex = 0;

	private Level _currentLevelScene;

	// Onready.
	public Player Player;

    public override void _Ready()
    {
        Player = GetNode<Player>("%Player");

		LoadLevel(CurrentLevelIndex);
    }

	public void LoadLevel(int index)
	{
		Player.Velocity = Vector2.Zero;
		Player.StateMachine.ChangeState("");

		if (_currentLevelScene != null)
		{
			_currentLevelScene.QueueFree();
			_currentLevelScene = null;
		}

		LevelMetadata levelMeta = LevelSequence.Levels[CurrentLevelIndex];

		if (levelMeta == null)
		{
			GD.Print("No level");
			return;
		}

		Level scene = levelMeta.LevelScene.Instantiate<Level>();
		AddChild(scene);

		Player.GlobalPosition = scene.SpawnPoint.GlobalPosition;
		Player.StateMachine.ChangeState("Physics");

		_currentLevelScene = scene;
	}

	public void OnPlayerDied()
	{
		GD.Print("Died received!");
		LoadLevel(CurrentLevelIndex);
	}
}
