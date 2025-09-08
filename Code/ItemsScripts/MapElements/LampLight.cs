using Godot;
using System;

public partial class LampLight : PointLight2D
{

    [Export]
    private float textureScaleMean = 0.8f;

    [Export]
    private float textureScaleAdd = 0.2f;

    private float timer;
    private float timerMax;
    private RandomNumberGenerator rng;

    public override void _Ready()
    {
        rng = new RandomNumberGenerator();
        timerMax = rng.RandfRange(0.05f, 0.12f);
    }


    public override void _Process(double delta)
    {
        if (timer >= timerMax)
        {

            TextureScale = rng.RandfRange(textureScaleMean-textureScaleAdd, textureScaleMean+textureScaleAdd);
            timerMax = rng.RandfRange(0.05f, 0.12f);
            timer = 0;
        }
        else
        {
            timer += (float)delta;
        }



    }


}
