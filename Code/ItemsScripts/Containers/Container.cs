using Godot;
using System;
//using System.Collections.Generic;
using Godot.Collections;
using System.Linq;




public abstract partial class Container : StaticBody2D
{
    [Export]
    public string containerName;
    [Export]
    public string containerAction;
    [Export]
    public Dictionary<string, int> containerContents;

    [Export]
    public int contentValue;
    [Export]
    public int numberOfValiableItems;
    [Export]
    public Vector2I size;
    public AnimationPlayer animationPlayer;

    public bool isOpen;


    public override void _Ready()
    {

        animationPlayer = (AnimationPlayer)FindChild("AnimationPlayer");
    }


    public virtual void GetItems()
    {
        RandomNumberGenerator rng = new RandomNumberGenerator();

            for (int i = 0; i < contentValue;)
            {

                int r = rng.RandiRange(0, containerContents.Keys.Count - 1);
                string nameItem = containerContents.Keys.First();
                int iterator = 0;
                foreach (var (key, value) in containerContents)
                {
                    if (iterator != r)
                    {
                        iterator++;
                        continue;
                    }
                    nameItem = key;
                    //if(value > )
                    i += value;
                    iterator++;
                }


                PackedScene packedScene = ItemManager.GetItemByName(nameItem);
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