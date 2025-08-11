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
    public float stressOut;
    [Export]
    public Node2D target;
    public GameStatus status;
    public bool active;
    private Vector2 targetPosition;
    private Camera2D cameraNode;


    private Vector2 desiredPosition;

    private RandomNumberGenerator rng;

    private float stress;



    public override void _Ready()
    {
        active = false;
        cameraNode = (Camera2D)this.GetChild(0);
        rng = new RandomNumberGenerator();

    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if(active) State(delta);
    }

    void State(double time)
    {
        
        stress = Mathf.Lerp(stress, 0, stressOut*(float)time);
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

        Vector2 sp = Position.Lerp(desiredPosition, cameraSpeed * (float)time)+Stress();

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
        //cameraNode.Position = Vector2.Zero;
    }


    public void InduceStress(float power)
    {
        stress = power;
    }

    private Vector2 Stress()
    {
        return new Vector2(rng.RandfRange(-stress, stress), rng.RandfRange(-stress, stress));
    }
}



