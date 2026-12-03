using Godot;
using System;

public partial class StateMachine : Node
{
    private State _currentState;

    public void AddState(State state)
    {
        // Ensure child node is correctly named and assigned
        var stateNode = GetNode<State>(state.Name.ToString());
    }

    public void ChangeState(string stateName)
    {
        if (_currentState != null) _currentState.Exit();
        
        _currentState = GetNode<State>(stateName);
        _currentState.Enter();
        GD.Print($"Friday: Switched to {stateName} state.");
    }

    public override void _Process(double delta)
    {
        if (_currentState != null) _currentState.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_currentState != null) _currentState.PhysicsUpdate(delta);
    }
}
