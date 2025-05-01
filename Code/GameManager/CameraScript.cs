using Godot;
using System;





public partial class CameraScript : Node2D
{



    [Export]
    public Vector2 baseOffset;

    [Export]
    public float cameraSpeed;
    [Export]
    public float GameZoom;
    [Export]
    public float SpectatorZoom;

    [Export]
    public float spectatorMovementSpeed;

    [Export]
    public Node2D target;
    public GameStatus status;

    private Vector2 targetPosition;
    private Camera2D cameraNode;


    private Vector2 desiredPosition;



    public override void _Ready()
    {
        cameraNode = (Camera2D)this.GetChild(0);





    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        State(delta);
    }

    void State(double time)
    {
        switch (status)
        {
            case GameStatus.OnePlayer:
                targetPosition = ((PlayerControler)target).mouseVector;
                Follow(targetPosition, GameZoom, time);
                break;
            case GameStatus.Coop:
                //Follow(CalculatePosition(target.Position, secondaryTarget.position), 12);
                break;
            case GameStatus.Spectator:
                target = this;
                Follow(SpectatorMovement(), SpectatorZoom, time);
                break;
        }
    }

    void Follow(Vector2 position, float size, double time)
    {
        cameraNode.Zoom = new Vector2(size, size);
        desiredPosition = position + baseOffset;

        Vector2 sp = Position.Lerp(desiredPosition, cameraSpeed * (float)time);

        Position = sp;
    }


    Vector2 SpectatorMovement()
    {

        Vector2 inputDir = new Vector2(0, 0);

        if (Input.IsActionPressed("move_up"))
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

        return Position + inputDir * spectatorMovementSpeed;


    }

    public void TeleportCamera(Vector2 _position)
    {
        GlobalPosition = _position;
        cameraNode.GlobalPosition = _position;
    }
}



