using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;



public partial class Rope2D : Node2D
{
	[Export]
	public int lenght;
	[Export]
	public float segmentLenght;
	[Export]
	public float dampening;
	[Export]
	public Vector2 orientation;
	[Export]
	public bool showDebug;
	public float externalPower;
	public bool active;
	public bool isAnchored;

	private Vector2 target;
	[Export]
	private Area2D area;

	private bool create;

	private float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	private RopeNode[] nodes;

	private int activeNodes;



	public override void _Ready()
	{
		//Create Nodes in a rope
		nodes = new RopeNode[lenght];
		activeNodes = 0;
		create = false;
		active = false;
	}

	public override void _Draw()
	{
		if(active)DrawCircle(area.Position, 15, Colors.Aquamarine);
		for (int i = 0; i < activeNodes; i++)
		{
			//Draw Node
			DrawRect(new Rect2(nodes[i].Position, new Vector2(10, 10)), Colors.Blue, true);
			//Draw Line
			if (i != 0) DrawLine(nodes[i].Position, nodes[i - 1].Position, Colors.Red, 10.0f);
		}
		if (showDebug) DrawRect(new Rect2(Vector2.Zero, new Vector2(10, 10)), Colors.Green, true);
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.

	public override void _PhysicsProcess(double delta)
	{
		for (int i = 0; i < activeNodes; i++)
		{

			//Collision Handling
			Vector2 gravityVector = new Vector2(1, gravity);

			if (nodes[i].isAnchor)
			{
				area.Position = nodes[i].Position;
				if (area.GetOverlappingBodies().Count > 0 && active)
				{
					
					nodes[i].SetAnchor(false);
					isAnchored = false;
				}

				nodes[i].RopePhysics(gravityVector, dampening, (float)delta);
				isAnchored = nodes[i].IsAnchored();
			}
			else nodes[i].RopePhysics(gravityVector, dampening, (float)delta);

		}
	}


	public override void _Process(double delta)
	{

		CreateFromPoint();
		QueueRedraw();

	}

	public List<Vector2> GetRopeNodesPosition()
	{
		if (!active) return null;

		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < activeNodes; i++)
		{
			list.Add(ToGlobal(nodes[i].Position));
		}
		return list;
	}
	public RopeNode GetClosestNode(Vector2 pos)
	{
		float distance = Mathf.Inf;
		RopeNode nodeToReturn = null;
		for (int i = 0; i < activeNodes; i++)
		{
			float _distance = pos.DistanceTo(nodes[i].Position);
			if (_distance < distance)
			{
				distance = _distance;
				nodeToReturn = nodes[i];
			}
		}
		return nodeToReturn;
	}

	public RopeNode GetRopeNode(int index)
	{
		if (index >= 0 && index < activeNodes)
		{
			return nodes[index];
		}
		return null;
	}
	public void AddExternalForce(int index, Vector2 _target, float power)
	{
		if (index == 0) return;

		int nodeCount = 4;
		for (int i = -nodeCount; i < nodeCount + 1; i++)
		{
			GD.Print(index + i, " power ", MathF.Pow(MathF.E, -MathF.Abs(i)));
			if (index + i > 0 && index + i < lenght) nodes[index].SetExternalAcceleration(_target, power * MathF.Pow(MathF.E, MathF.Abs(i * 1 / 2)));
		}


	}

	public void InstantiateNodes(Vector2 _target, float power)
	{
		ClearNodes();
		create = true;
		activeNodes = 0;
		target = GlobalPosition.DirectionTo(_target);
		externalPower = power;
	}

	public void ClearNodes()
	{
		activeNodes = 0;
		active = false;
		create = false;
	}

	public void CreateAll()
	{
		active = true;

		nodes[0] = new RopeNode(Vector2.Zero, segmentLenght, this, 0);
		activeNodes++;


		// Create normal Nodes
		for (int i = 1; i < lenght; i++)
		{

			Vector2 x = orientation * segmentLenght * i;
			nodes[i] = new RopeNode(Vector2.Zero + x, nodes[i - 1], segmentLenght, this, 1);
			activeNodes++;
		}
	}

	private void CreateFromPoint()
	{
		if (!create) return;
		active = true;

		if (activeNodes == 0)
		{
			nodes[0] = new RopeNode(Vector2.Zero, segmentLenght, this, 0);
			nodes[0].SetExternalAcceleration(target, externalPower);
			activeNodes++;
		}
		else if (nodes[activeNodes - 1].Position.DistanceTo(Vector2.Zero) >= segmentLenght && activeNodes != lenght)
		{
			nodes[activeNodes] = new RopeNode(Vector2.Zero, nodes[activeNodes - 1], segmentLenght, this, activeNodes);
			nodes[activeNodes].SetExternalAcceleration(target, externalPower / activeNodes);
			activeNodes++;
		}


	}

}