using Godot;
using System;
using System.Collections.Generic;

public partial class State : Node
{
    public virtual void Enter() {}
    public virtual void Exit() {}
    public virtual void Update(double delta) {}
    public virtual void PhysicsUpdate(double delta) {}
}
