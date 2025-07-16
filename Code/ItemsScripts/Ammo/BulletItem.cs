using Godot;
using System;

public partial class BulletItem : RigidBody2D, IItem
{
    [Export]
    public int AmmoType;
    public bool autoPickable { get => true; }

    public override void _PhysicsProcess(double delta)
    {
    }

    public void GiveEnergy(float power, Vector2 direction)
    {
        ApplyImpulse(direction * power);
        ApplyTorqueImpulse(25);
    }

    public void GiveForce(float power, Vector2 direction)
    {
        ApplyCentralForce(direction * power);
    }
}