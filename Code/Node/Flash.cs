using Godot;
using System;

public partial class Flash : Node2D
{
    [Export]
    private Timer timer;
    [Export]
    private PointLight2D light2D;


    public override void _Ready()
    {
        RandomNumberGenerator rng = new RandomNumberGenerator();
        light2D.TextureScale = rng.RandfRange(1.2f, 1.8f);
        timer.Timeout += Destroy;
        timer.Start();
    }


    private void Destroy()
    {
        this.QueueFree();
    }
}
