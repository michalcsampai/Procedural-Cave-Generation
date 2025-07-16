using Godot;
using System;





public interface IItem
{
    bool autoPickable { get;}
    public abstract void GiveEnergy(float power, Vector2 direction);
}