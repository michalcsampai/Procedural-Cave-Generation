using Godot;


public class InputSystem
{



    public InputSystem()
    {

    }


    public Vector2I InputDirectionMovement()
    {

        Vector2I inputDir = new Vector2I(0, 0);

        if (Input.IsActionPressed ("move_up") || Input.IsActionPressed("jump"))
        {
            inputDir.Y = -1;
        }
        if (Input.IsActionPressed("move_down"))
        {
            inputDir.Y = 1;
        }
        if (Input.IsActionPressed("move_left"))
        {
            inputDir.X = -1;
        }
        if (Input.IsActionPressed("move_right"))
        {
            inputDir.X = 1;
        }

        return inputDir;

    }


    public int MouseInput()
    {
        if (Input.IsActionJustPressed("mouse_fire"))
        {
            return 0;
        }
        if(Input.IsActionJustPressed("mouse_secondary"))
        {
            return 1;
        }


        return -1;
    }


    public int InventorySystem()
    {
        if (Input.IsActionJustPressed("select_weapon1"))
        {
            return 0;
        }
        if (Input.IsActionJustPressed("select_weapon2"))
        {
            return 1;
        }
        if (Input.IsActionJustPressed("select_weapon1"))
        {
            return 2;
        }


        return -1;
    }

    public bool Reload()
    {
        if(Input.IsActionJustPressed("reload")) return true;
        return false;
    }

    public bool ThrowRope()
    {
        if(Input.IsActionJustPressed("throw_rope")) return true;
        return false;
    }
    public bool ThrowWeapon()
    {
        if(Input.IsActionJustPressed("throw_weapon")) return true;
        return false;
    }
    public bool Use()
    {
        if (Input.IsActionJustPressed("use")) return true;
        return false;
    }

    public bool TakeWeapon()
    {
        return Input.IsActionJustPressed("take_weapon");
    }
    public bool Jump()
    {
        if (Input.IsActionPressed("jump")) return true;
        return false;
    }
}