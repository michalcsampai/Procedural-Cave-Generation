using Godot;
using System;
using System.Collections.Generic;

public partial class SpriteRandomizer : Sprite2D
{
	[Export]
	public Texture2D[] texturePool;
	private RandomNumberGenerator rng;
	public override void _Ready()
	{
		rng = new RandomNumberGenerator();
		Texture = texturePool[rng.RandiRange(0,texturePool.Length-1)];
	}	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
