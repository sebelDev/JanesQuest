using Godot;
using System;

[GlobalClass]
public partial class LevelMetadata : Resource
{
    [Export]
    public PackedScene LevelScene;
}
