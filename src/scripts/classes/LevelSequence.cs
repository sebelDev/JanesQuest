using Godot;
using System;

[GlobalClass]
public partial class LevelSequence : Resource
{
    [Export]
    public Godot.Collections.Array<LevelMetadata> Levels;
}
