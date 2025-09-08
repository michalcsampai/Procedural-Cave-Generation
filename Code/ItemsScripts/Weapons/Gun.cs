using Godot;
using System;


public partial class Gun : RigidBody2D , IItem
{
	[Export]
	public string itemName;
	[Export]
	public int damage;
	[Export]
	public float FireRate;
	[Export]
	public float power;

	[Export]
	public float ReloadTime;
	[Export]
	public int ammo;
	[Export]
	public int ammoType; 	//1 pistol
							//2 rifle
							//3 shotgun
	[Export]
	public Vector2 offset;
	[Export]
	public bool isDoubleHanded;

	[Signal]
    public delegate void ModifyInvEventHandler(int type,int remaingAmmo);

	[Signal]
	public delegate void ShootEventEventHandler(float power, Vector2 dir); 


	public bool active;
	public int _currAmmo;

	public Node2D firePointPosition;


	public PackedScene bullet = GD.Load<PackedScene>("res://Scenes/Prefabs/bullet.tscn");
	public PackedScene gunParticles = GD.Load<PackedScene>("res://Scenes/Prefabs/gun_shot.tscn");
	public PackedScene flashParticles = GD.Load<PackedScene>("res://Scenes/Prefabs/flash.tscn");
	private AudioStreamPlayer2D audio;
	private AnimationPlayer  _animPlayer;
	public Node world;

	private float _reloadTimer;
	private float _fireTimer;
	private bool readyToFire;
	public bool _empty;
	private int _ammoCount;
	public bool isReloading;

    public bool autoPickable { get => false;}


	public override void _Ready()
	{
		_fireTimer = 0;
		readyToFire = true;
		Freeze = false;
		active = false;
		audio = FindChild("AudioStreamPlayer2D") as AudioStreamPlayer2D;
		firePointPosition = FindChild("firePoint") as Node2D;
		_animPlayer = FindChild("AnimationPlayer") as AnimationPlayer;
		world = GetParent().GetTree().Root.GetChild(0);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		UpdateReload((float)delta);
		UpdateRateOfFire((float)delta);

	}
	public override void _PhysicsProcess(double delta)
    {
		//GD.Print(Position);
    }
	
	public void StartReload(int ammoCount) 
	{
		if (ammoCount == 0) return;
		_animPlayer.Play("Reload");
		isReloading = true;
		_ammoCount = ammoCount;
		
	}
	private void UpdateReload(float delta)
	{
		if (isReloading && _reloadTimer < ReloadTime)
		{
			_reloadTimer += delta;
		}
		else if(isReloading && _reloadTimer >= ReloadTime)
		{
			StopReload();
		}
	}

	public void StopReload()
	{

		_reloadTimer = 0;
		isReloading = false;
		_empty = false;
		int ammoNeeded = ammo -_currAmmo;
		//if ammo low
		if(_ammoCount-ammoNeeded <= 0) 
		{
			_currAmmo = _ammoCount;
			_ammoCount = 0;
		}
		//if ammo enough
		else 
		{
			_currAmmo = _currAmmo+ammoNeeded;
			_ammoCount = _ammoCount - ammoNeeded;
		}
		
		EmitSignal(SignalName.ModifyInv,ammoType ,_ammoCount);

	}
	public bool IsEligibleToReload()
	{
		if (_currAmmo != ammo && !isReloading) return true;
		return false;
	}

	public virtual void Shoot()
	{
		//if not ready to fire return
		if (!readyToFire) return;
		if (isReloading) return;
		//if no bullets found
		if (_empty)
		{
			//play click sound
			return;

		}


		//audio.Play();
		_currAmmo--;
		var bulletIns = bullet.Instantiate();
		var gunShotIns = gunParticles.Instantiate();
		var flashIns = flashParticles.Instantiate();

		ParticleController gunShotParticlesNode = (ParticleController)gunShotIns;
		Bullet ballNode = (Bullet)bulletIns;
		Node2D flashNode = flashIns as Node2D;

		world.AddChild(bulletIns);
		world.AddChild(gunShotParticlesNode);
		world.AddChild(flashNode);
		ballNode.Position = firePointPosition.GlobalPosition;
		ballNode.Rotation = firePointPosition.GlobalRotation;

		gunShotParticlesNode.Position = firePointPosition.GlobalPosition;
		gunShotParticlesNode.Rotation = firePointPosition.GlobalRotation;
		flashNode.Position = firePointPosition.GlobalPosition;
		flashNode.Rotation = firePointPosition.GlobalRotation;

		readyToFire = false;
		ballNode.Inicialization(damage);
		gunShotParticlesNode.EmitAndDestroy();
		EmitSignal(SignalName.ShootEvent, power * 100, GlobalPosition);
		SignalBus.Instance.EmitSignal(SignalBus.SignalName.InduceStress, power);
	}


	public void GiveEnergy(float power, Vector2 direction)
	{
        ApplyImpulse(direction * power);
	}


	private void UpdateRateOfFire(float delta)
	{
		if (_currAmmo == 0) _empty = true;

		if (_fireTimer < FireRate)
		{
			_fireTimer += delta;
		}
		else
		{
			_fireTimer = 0;
			readyToFire = true;
		}

	}





}
