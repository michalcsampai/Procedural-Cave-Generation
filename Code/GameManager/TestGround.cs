using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;


public partial class TestGround : Node2D
{
	[Export]
	public float grappleLenght;
	private RopeManager ropeManager;
	private PlayerControler player;

	public PackedScene ropePrefab = GD.Load<PackedScene>("res://Scenes/Rope2D.tscn");

	public override void _Ready()
	{
		player = FindChild("Player") as PlayerControler;

		foreach(Enemy _en in FindChildren("Enemy*"))
		{
			//_en.SetActive(null);
		}


		Array<Node> rope = new Array<Node>();

		for (int i = 0; i < 4; i++)
		{
			Node demoRope = ropePrefab.Instantiate();
			this.AddChild(demoRope);
			rope.Add(demoRope);
			player.TakeRope(demoRope as Rope2D);
		}


		
		//GD.Print(rope.Count);
		ropeManager = new RopeManager(rope);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
			Rope2D closestRope;

			closestRope = ropeManager.CheckProximity(player.GlobalPosition, player.distanceToGrapple);
			if(closestRope != null)
			{
				//uiManager.showUseLabel = true;
				if(player.use == 1)
				{
					player.SetActiveRope(closestRope);
				}
				
			}
	}
}
