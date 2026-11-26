using Godot;
using System;





public interface IInteractible
{
    public string GetInteractionName();
    public string GetAction();
    public abstract void Interact();

    public abstract bool IsActive();
}
