using Godot;
using System;

public partial class PlayerController : CharacterBody3D
{
    [Export] public float Speed = 5.0f;
    [Export] public float JumpVelocity = 4.5f;

    // We'll use a 2D-style movement for that SNES feel, 
    // but in a 3D space!
    private Vector3 _velocity = Vector3.Zero;
    private float _gravity = 9.8f;

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity3D = Velocity;

        // Get input direction (X = Left/Right, Z = Forward/Back)
        float xDir = Input.GetActionStrength("ui_right") - Input.GetActionStrength("ui_left");
        float zDir = Input.GetActionStrength("ui_down") - Input.GetActionStrength("ui_up");
        
        Vector3 direction = new Vector3(xDir, 0, zDir).Normalized();
        
        if (direction != Vector3.Zero)
        {
            velocity3D.X = xDir * Speed;
            velocity3D.Z = zDir * Speed;
        }
        else
        {
            velocity3D.X = 0;
            velocity3D.Z = 0;
        }

        // Add Gravity
        velocity3D.Y -= 9.8f * (float)delta;

        if (IsOnFloor() && Input.IsActionJustPressed("ui_accept"))
        {
            velocity3D.Y = JumpVelocity;
        }

        Velocity = velocity3D;
        MoveAndSlide();
    }
}
