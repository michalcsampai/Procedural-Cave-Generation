using Godot;







public partial class StartPoint : Node2D, IInteractible
{

    public string GetInteractionName()
    {
        return "to Base?";
    }
    public string GetAction(){
        return "Return";
    }

    public bool IsActive()
    {
        return true;
    }

    public void Interact()
    {
        GD.Print("Interacted with the point");
    }


    public override void _Ready()
    {

    }
}
