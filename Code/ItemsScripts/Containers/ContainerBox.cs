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
            GetItems();
        }
    }


}