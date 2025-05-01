using Godot;
using System;

public partial class Trail : Line2D
{
	 public enum Persistence
	{
		Off,         // Do not persist. Remove all points after the trailLength.
		Always,      // Always persist. Do not remove any points.
		Conditional, // Sometimes persist. Choose an algorithm for when to add and remove points.
	}

	public enum PersistWhen
	{
		OnMovement, // Add points during movement and remove points when not moving.
		Custom,     // Override ShouldGrow() and ShouldShrink() to define when to add/remove points.
	}

	// The target node to track
	private Node2D _target;

	// The NodePath to the target
	[Export] public NodePath targetPath = "..";
	// if not persisting, the number of points that should be allowed in the trail
	[Export] public int trailLength = 10;
	// To what degree the trail should remain in existence before automatically removing points.
	[Export] public Persistence persistence = Persistence.Off;
	// During conditional persistence, which persistence algorithm to use
	[Export] public PersistWhen persistWhen = PersistWhen.OnMovement;
	// During conditional persistence, how many points to remove per frame
	[Export] public int degenRate = 1; 
	// if true, automatically set ZIndex to be one less than the 'target'
	[Export] public bool autoZIndex = true;
	// if true, will automatically setup a gradient for a gradually transparent trail
	[Export] public bool autoAlphaGradient = true;

	public override void _EnterTree()
	{
		
		TopLevel = true;
		_target = GetNodeOrNull<Node2D>(targetPath);
		GlobalPosition = _target.GlobalPosition;
		GlobalRotation = _target.GlobalRotation;

		if (autoAlphaGradient && Gradient == null)
		{
			Gradient = new Godot.Gradient();
			Color first = DefaultColor;
			first.A = 0;
			Gradient.SetColor(0, first);
			Gradient.SetColor(1, DefaultColor);
		}
	}

	public override void _Notification(int p_what)
	{
		long p = (long)p_what;
		switch (p)
		{
			case Node.NotificationParented:
				if (autoZIndex)
				{
					ZIndex = _target != null ? _target.ZIndex - 1 : 0;
				}
				break;
			case Node.NotificationUnparented:
				targetPath = @"";
				trailLength = 0;
				break;
		}
	}

	public override void _Process(double delta)
	{
		if (_target == null)
		{
			_target = GetNodeOrNull<Node2D>(targetPath);
			return;
		}

		switch (persistence)
		{
			case Persistence.Off:
				AddPoint(_target.Position);
				while (GetPointCount() > trailLength)
				{
					RemovePoint(0);
				}
				break;
			case Persistence.Always:
				AddPoint(_target.Position);
				break;
			case Persistence.Conditional:
				switch (persistWhen)
				{
					case PersistWhen.OnMovement:
						bool moved = GetPointCount() > 0 ? GetPointPosition(GetPointCount() - 1) != _target.Position : false;
						if (GetPointCount() == 0 || moved)
						{
							AddPoint(_target.Position);
						}
						else
						{
							for (int i = 0; i < degenRate; i++)
							{
								RemovePoint(0);
							}
						}
						break;
					case PersistWhen.Custom:
						if (ShouldGrow())
						{
							AddPoint(_target.Position);
							if (ShouldShrink())
							{
								for (int i = 0; i < degenRate; i++)
								{
									RemovePoint(0);
								}
							}
							break;
						}
						break;
				}
				break;
		}
	}
	protected bool ShouldGrow() { return true; }
	protected bool ShouldShrink() { return true; }

	public void EraseTrail()
	{
		for (int i = 0; i < GetPointCount(); i++)
		{
			RemovePoint(0);
		}
	}

	public void SetTarget(Node2D value)
	{
		if (value != null)
		{
			if (GetPathTo(value) != targetPath)
			{
				targetPath = GetPathTo(value);
			}
		}
		else
		{
			targetPath = @"";
		}
	}

	public void SetTargetPath(NodePath value)
	{
		targetPath = value;
		_target = GetNode(value) as Node2D;
	}
}
