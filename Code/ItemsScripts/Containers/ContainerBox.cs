using Godot;
using System;



public partial class ContainerBox : Container, IUsable
{

    public bool isActive()
    {
        return !isOpen;
    }
    public void Open()
    {
        if (!isOpen)
        {
            isOpen = true;
            RandomNumberGenerator rng = new RandomNumberGenerator();

            for (int i = 0; i < contentValue; i++)
            {
                string itemName = "pistol_ammo";
                if (i == 0) itemName = containerContents[rng.RandiRange(0, containerContents.Length-1)];
                PackedScene packedScene = ItemManager.GetItemByName(itemName);
                var instance = packedScene.Instantiate();
                IItem item = (IItem)instance;
                AddChild(item as Node2D);

                (item as Node2D).Position = size;
                float energy = 200 + rng.RandiRange(-80, 80);

                Vector2 direction = new Vector2(rng.RandfRange(-0.85f, 0.85f), -1);

                item.GiveEnergy(energy, direction);
            }
        }
    }


}