using Godot;
using System;





public interface IItem
{

    public abstract void GiveEnergy(float power, Vector2 direction);
}