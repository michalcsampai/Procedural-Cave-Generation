using Godot;
using System;



public partial class ContainerBox : Container, IInteractible
{

	public string GetInteractionName()
	{
		return containerName;
	}
	public string GetAction() {
		return containerAction;
	}

	public bool IsActive() {
		return !isOpen;
	}
	public void Interact() {
		if (!isOpen)
		{
			isOpen = true;
			GetItems();
		}
	}


}
