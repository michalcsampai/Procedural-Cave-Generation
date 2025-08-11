using Godot;
using System;

public partial class ItemArea : Area2D
{
    [Export]
    public float pickupDistance = 10;

    [Export]
    public float pickupSpeed = 30;

    public bool gunIsNear;

    private bool active = true;

    public Gun closestGun;
    public IUsable closestUsable;


    [Signal]
    public delegate void AddAmmoEventHandler(int indexType, int ammoAmount);

    public override void _Ready()
    {
        active = true;
    }

    public override void _Process(double delta)
    {
        if (active) FindItems();
    }


    // TODO
    //1.Signal buss for message
    //2.Send usable to player for interaction
    //3.create alghorithm for instancing loot
    //4. ...
    //5. profit


    public void FindItems()
    {
        closestGun = null;
        closestUsable = null;

        foreach (Node2D item in GetOverlappingBodies())
        {
            if (item is BulletItem bullet && bullet.autoPickable)   //If ammo
            {
                float distance = bullet.GlobalPosition.DistanceTo(GlobalPosition);
                if (distance > pickupDistance) 
                {
                    bullet.GiveForce(pickupSpeed * distance, bullet.GlobalPosition.DirectionTo(GlobalPosition));
                }
                else
                {
                    bullet.QueueFree();
                    EmitSignal(SignalName.AddAmmo, bullet.AmmoType, 1);
                }
            }
            else if (item is Gun gun)   //if gun
            {
                if ((closestGun == null || GlobalPosition.DistanceTo(gun.GlobalPosition) < GlobalPosition.DistanceTo(closestGun.GlobalPosition)) && !gun.active)
                {
                    closestGun = gun;
                }
            }
            else if (item is IUsable usable)    // If usable
            {
                if (closestUsable == null && usable.isActive())
                {
                    closestUsable = usable;
                }
            }
        }
        if (closestUsable != null)
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.GunIn, "Box", "open");
        else if (closestGun != null)
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.GunIn, closestGun.itemName, "Take");
        else
            SignalBus.Instance.EmitSignal(SignalBus.SignalName.GunOut);


    }
}