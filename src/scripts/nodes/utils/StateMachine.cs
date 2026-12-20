using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

// A node that switches between multiple states. Used to separate complex logic and lots of it.
[GlobalClass]
public partial class StateMachine : Node
{	

	[Signal]
	public delegate void StateChangedEventHandler(string last, string next);

	// State configuration.
	[Export]
	public Godot.Collections.Dictionary<string, State>  States = [];

	[Export]
	private string _initialState = "";

	// The name of the state machine's current state. Setting this property manually may not work as expected. Use ChangeState.
	public string CurrentStateName = "";
	
	#nullable enable
	// Changes the state. The parameter nextState must match one of the keys provided in the dictionary States.
	public void ChangeState(string nextState, Variant? flags = null)
	{	

		State oldStateNode; 
		States.TryGetValue(CurrentStateName, out oldStateNode);
		oldStateNode?.OnStateExited(nextState, flags);

		State nextStateNode;
		States.TryGetValue(nextState, out nextStateNode);
		nextStateNode?.OnStateEntered(CurrentStateName, flags);

		EmitSignal(SignalName.StateChanged, CurrentStateName, nextState);
		CurrentStateName = nextState;

	}
	#nullable disable

	// Change to the initial state.
	public override void _Ready()
	{
		ChangeState(_initialState);
	}

	// If it exists, call the StateProcess method of the current state
	public override void _Process(double delta)
	{	
		State CurrentState;
		States.TryGetValue(CurrentStateName, out CurrentState);
		CurrentState?.StateProcess(delta);
	}

	// If it exists, call the StatePhysicsProcess method of the current state
	public override void _PhysicsProcess(double delta)
	{
		State CurrentState;
		States.TryGetValue(CurrentStateName, out CurrentState);
		CurrentState?.StatePhysicsProcess(delta);
	}
}
