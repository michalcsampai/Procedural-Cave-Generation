using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks.Dataflow;

public partial class bodyPart : RigidBody2D, IDamageable
{
	[Export]
	public int health = 50;

	[Export]
	public bool isCore;
	[Signal]
	public delegate void SetExternalAccEventHandler(float power, Vector2 position);
	public int currentHealth;
	private bool isAttached;

	private Sprite2D sprite;
	private PackedScene boneHit = GD.Load<PackedScene>("res://Scenes/Prefabs/bone_hit.tscn");
	public Vector2 lastDirectionHit;

	public override void _Ready()
	{

		lastDirectionHit = Vector2.Zero;
		sprite = (Sprite2D)FindChild("*Sprite");
		currentHealth = health;
		sprite.Frame = 0;
		Freeze = true;
		FreezeMode = FreezeModeEnum.Static;


		isAttached = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		ShowDamage();
	}

	public void ShowDamage()
	{
		if (currentHealth <= health / 3)
		{
			//sprite.Frame = 1;
		}
		if (currentHealth <= 0 && isAttached)
		{
			Destroy();

		}
	}

	public void GetHit(Vector2 _Position, float _Rotation, int _damage)
	{

		currentHealth -= _damage;
		lastDirectionHit = _Position.DirectionTo(GlobalPosition);

		var instace = boneHit.Instantiate();
		Node world = GetParent().GetTree().Root.GetChild(0);
		world.AddChild(instace);
		ParticleController ball = (ParticleController)instace;



		ball.Position = _Position;
		ball.Rotation = _Rotation;
		ball.EmitAndDestroy();


	}
	public void SetExternalAcceleration(float power, Vector2 direction)
	{
		EmitSignal(SignalName.SetExternalAcc, power, direction);
	}

	public void Destroy()
	{
		Node world = GetParent().GetTree().Root.GetChild(2);
		Reparent(world, true);
		Freeze = false;
		isAttached = false;
		ApplyImpulse(lastDirectionHit * 300);
	}
}
