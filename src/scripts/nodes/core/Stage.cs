using Godot;
using System;

public partial class Stage : CanvasGroup
{
	private Level _currentLevelScene;

	private Timer _reloadTimer;

	private Timer _playerResetTimer;

	[Export]
	public LevelSequence LevelSequence;

	[Export]
	public int CurrentLevelIndex = 0;

	// Onready.
	public Player Player;

    public override void _Ready()
    {
        Player = GetNode<Player>("%Player");
		_reloadTimer = GetNode<Timer>("ReloadTimer");
		_playerResetTimer = GetNode<Timer>("PlayerResetTimer");

		LoadLevel(CurrentLevelIndex);
    }

	public void LoadLevel(int index)
	{
		Player.Velocity = Vector2.Zero;
		Player.StateMachine.ChangeState("");
		Player.PlayAnimation("idle");
		Player.SetCollisionLayerValue(3, false);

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

		Player.GlobalPosition = Vector2.Zero;

		Level scene = levelMeta.LevelScene.Instantiate<Level>();
		AddChild(scene);
		scene.LevelComplete += OnLevelComplete;

		Player.GlobalPosition = scene.SpawnPoint.GlobalPosition;

		_currentLevelScene = scene;
		_playerResetTimer.Start();
	}

	public void OnLevelComplete()
	{
		CurrentLevelIndex += 1;
		_reloadTimer.Start(_reloadTimer.WaitTime * 2.0f);
	}

	public void OnPlayerDied()
	{

		Player.CollisionShape.Disabled = true;

		if (_reloadTimer.TimeLeft > 0.0f)
		{
			return;
		}

		_reloadTimer.Start();
	}

	public void OnReloadTimeout()
	{
		LoadLevel(CurrentLevelIndex);
	}

	public void OnPlayerResetTimeout()
	{
		Player.StateMachine.ChangeState("Physics");
		Player.SetCollisionLayerValue(3, true);
	}
}
