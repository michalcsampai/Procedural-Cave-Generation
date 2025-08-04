using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using Godot;



public class InventorySlot
{
    Gun item;
    bool active;

    bool full;
    Node2D hand;
    public InventorySlot(Node2D _hand)
    {
        hand = _hand;
        active = false;
    }


    public bool SetActivity(bool a)
    {
        if (item == null)
        {
            active = false;
            return false;
        }
        item.Visible = a;
        active = a;
        return true;

    }
    public bool SetActivity()
    {
        if (item == null)
        {
            active = false;
            return false;
        }
        active = !active;
        item.Visible = active;
        return true;
    }

    public void SetSlot(Gun _newItem)
    {
        if (IsFull()) return;
        item = _newItem;
        item.RotationDegrees = 180;
        item.Scale = new Vector2(1, -1);
        SetActivity(true);
        item.GetParent().RemoveChild(item);
        hand.AddChild(item);
        item.Position = item.offset;
        item.Freeze = true;
        item.ZIndex = -1;
        item.active = true;
        full = true;

    }

    public void UnSetSlot()
    {

        SetActivity(false);
        item.GetParent().RemoveChild(item);
        item.ZIndex = 0;
        item.Visible = true;
        item.Freeze = false;
        item.active = false;
        full = false;
        item = null;

    }

    public void UseItem()
    {
        item.Shoot();
    }

    public Gun GetItemData()
    {
        return item;
    }
    public bool IsActive()
    {
        return active;
    }

    public bool IsFull()
    {
        return full;
    }


}




public class InventorySystem
{
    public bool busy;
    public InventorySlot rightInvSlot;
    public InventorySlot leftInvSlot;
    public InventorySlot doubleHandInvSlot;

    private Queue<Gun> gunsToReload;
    private PlayerControler player;

    public int pistolAmmo;
    public int rifleAmmo;
    public int shotgunAmmo;


    public List<Rope2D> ropeInventory; 
    public int maxRopes;


    public InventorySystem(Node2D hand1, Node2D hand2, PlayerControler _player)
    {
        rightInvSlot = new InventorySlot(hand1);
        leftInvSlot = new InventorySlot(hand2);
        doubleHandInvSlot = new InventorySlot(hand1);
        gunsToReload = new Queue<Gun>();


        ropeInventory = new List<Rope2D>();
        maxRopes = 5;
        player = _player;
        pistolAmmo = 18;
        shotgunAmmo = 6;
    }

    public Gun GetItemData(int index)
    {
        switch (index)
        {
            case 1:
                if (rightInvSlot.IsActive()) return rightInvSlot.GetItemData();
                break;
            case 2:
                if (leftInvSlot.IsActive()) return leftInvSlot.GetItemData();
                break;
            case 3:
                if (doubleHandInvSlot.IsActive()) return doubleHandInvSlot.GetItemData();
                break;
        }
        return null;
    }

    public int GetAmmoCount(int indexType)
    {
        if (indexType == 1) return pistolAmmo;
        if (indexType == 2) return rifleAmmo;
        if (indexType == 3) return shotgunAmmo;
        return 0;
    }

    public void SetAmmoCount(int index, int value)
    {

        if (index == 1) pistolAmmo = value;
        if (index == 2) rifleAmmo = value;
        if (index == 3) shotgunAmmo =value;
         busy = false;
    }
    public void AddAmmoCount(int index, int value)
    {
        if (index == 1) pistolAmmo += value;
        if (index == 2) rifleAmmo += value;
        if (index == 3) shotgunAmmo += value;
    }

    public void SetSlotActive(int input)
    {
        switch (input)
        {
            case 0:
                if (rightInvSlot.SetActivity())
                {
                    doubleHandInvSlot.SetActivity(false);
                }
                break;
            case 1:
                if(leftInvSlot.SetActivity())
                {
                    doubleHandInvSlot.SetActivity(false);
                }
                break;
            case 2:
                if (doubleHandInvSlot.SetActivity())
                {
                    rightInvSlot.SetActivity(false);
                    leftInvSlot.SetActivity(false);
                }
                break;
            default:
                break;
        }
    }

    public void SetWeapon(Gun newGun)
    {
        if (newGun.isDoubleHanded && !doubleHandInvSlot.IsFull())
        {
            doubleHandInvSlot.SetSlot(newGun);
            newGun.ModifyInv += SetAmmoCount;
            
            rightInvSlot.SetActivity(false);
            leftInvSlot.SetActivity(false);
            return;
        }


        if (!rightInvSlot.IsFull())
        {
            rightInvSlot.SetSlot(newGun);
            newGun.ModifyInv += SetAmmoCount;

            doubleHandInvSlot.SetActivity(false);
            return;
        }

        if (!leftInvSlot.IsFull())
        {
            leftInvSlot.SetSlot(newGun);
            newGun.ModifyInv += SetAmmoCount;

            doubleHandInvSlot.SetActivity(false);
            return;
        }

    }

    public Gun ThrowWeapon()
    {
        if (doubleHandInvSlot.IsActive())
        {
            Gun gunToRemove = doubleHandInvSlot.GetItemData();
            doubleHandInvSlot.UnSetSlot();
            gunToRemove.ModifyInv -= SetAmmoCount;
            return gunToRemove;
        }
        if (rightInvSlot.IsActive())
        {
            Gun gunToRemove = rightInvSlot.GetItemData();
            rightInvSlot.UnSetSlot();
            gunToRemove.ModifyInv -= SetAmmoCount;
            return gunToRemove;
        }

        if (leftInvSlot.IsActive())
        {
            Gun gunToRemove = leftInvSlot.GetItemData();
            leftInvSlot.UnSetSlot();
            gunToRemove.ModifyInv -= SetAmmoCount;
            return gunToRemove;
        }
        return null;
    }

    public void UseWeapon(int i)
    {
        if (i == 0)
        {
            if (doubleHandInvSlot.IsActive()) doubleHandInvSlot.UseItem();
            else
            {
                if (rightInvSlot.IsActive())
                {
                    rightInvSlot.UseItem();
                }
                else if (!rightInvSlot.IsActive() && leftInvSlot.IsActive())
                {
                    leftInvSlot.UseItem();
                }
            }
        }
        if (i == 1)
        {
            if (rightInvSlot.IsActive() && leftInvSlot.IsActive())
            {
                leftInvSlot.UseItem();
            }
        }
    }

    public void ReloadInQueue()
    {
        if (gunsToReload.Count != 0 && busy == false)
        {
            //GD.Print(gunsToReload.Count);
            Gun gunToR = gunsToReload.Dequeue();
            gunToR.StartReload(GetAmmoCount(gunToR.ammoType));
            busy = true;
        }
    }
    public void Reload()
    {
        GD.Print("reload");
        //first try doublehandinv slot
        if (doubleHandInvSlot.IsActive() && doubleHandInvSlot.GetItemData().IsEligibleToReload())
        {
            gunsToReload.Enqueue(doubleHandInvSlot.GetItemData());
            //you dont need to try others
            return;
        }


        //todo
        if (rightInvSlot.IsActive() && leftInvSlot.IsActive())
        {
            if (rightInvSlot.GetItemData().IsEligibleToReload()) gunsToReload.Enqueue(rightInvSlot.GetItemData());
            if (leftInvSlot.GetItemData().IsEligibleToReload()) gunsToReload.Enqueue(leftInvSlot.GetItemData());

            return;
        }
        else if (rightInvSlot.IsActive() && rightInvSlot.GetItemData().IsEligibleToReload())
        {
            gunsToReload.Enqueue(rightInvSlot.GetItemData());
            return;
        }
        else if (leftInvSlot.IsActive() && leftInvSlot.GetItemData().IsEligibleToReload())
        {
            gunsToReload.Enqueue(leftInvSlot.GetItemData());
            return;
        }

    }

    public void AddRope(Rope2D rope)
    {
        if(ropeInventory.Count != maxRopes)
        {
            rope.Reparent(player);
            rope.GlobalPosition = player.GlobalPosition+ new Vector2(0,-32);
            ropeInventory.Add(rope);
        }
    }

    public void UseRope()
    {
        if(ropeInventory.Count != 0)
        {
            Rope2D activeRope= ropeInventory.Last();
            ropeInventory.Remove(activeRope);

            activeRope.InstantiateNodes(player.mousePos, 11500);
			activeRope.Reparent(player._world);
        }
    }

}