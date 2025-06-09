using Godot;
using System;

public partial class BulletItem : RigidBody2D, IItem
{
    public override void _PhysicsProcess(double delta)
    {

    }

    public void GiveEnergy(float power, Vector2 direction)
    {
        ApplyImpulse(direction * power);
        ApplyTorqueImpulse(25);
    }
}