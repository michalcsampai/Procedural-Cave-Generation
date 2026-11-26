using Godot;
using System;


public partial class PlayerControler : CharacterBody2D, IDamageable
{
	[Export]
	public float Speed = 300.0f;
	[Export]
	public float JumpVelocity = 400.0f;
	[Export]
	public int MaxHealth;
	[Export]
	public float distanceToGrapple;
	[Export]
	public int revealDistance;
	public int currentHealth;
	private bool InSpecialMove;


	public bool active = false;
	public bool isAlive = true;
	private Node2D _leftHand;
	private Node2D _rightHand;


	public Vector2 mouseVector;
	public Vector2 animationDirection;
	public Vector2I inputDirection;

	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	public AnimationTree animCon;
	public AnimationNodeStateMachinePlayback animState;

	[Export]
	private GpuParticles2D walkPart;


	private StepUp _stepUp;
	private InputSystem _inputSystem;
	public InventorySystem _invSystem;
	public Node _world;

	private ItemArea itemArea;

	public int use;
	public Vector2 mousePos;
	private Vector2 externalVelocity;
	private Rope2D activeRope;
	private RandomNumberGenerator _rng;

	private Vector2 centerPos;


	public override void _Ready()
	{
		_stepUp = new StepUp(0.1f);
		InSpecialMove = false;
		_leftHand = (Node2D)FindChild("HandLeft");
		_rightHand = (Node2D)FindChild("HandRight");
		animCon = (AnimationTree)FindChild("AnimationTree");
		animState = (AnimationNodeStateMachinePlayback)animCon.Get("parameters/playback");
		animCon.Active = true;
		animState.Travel("Idle");
		currentHealth = MaxHealth;
		_inputSystem = new InputSystem();
		_invSystem = new InventorySystem(_rightHand, _leftHand, this);
		itemArea = FindChild("ItemArea") as ItemArea;
		_rng = new RandomNumberGenerator();

		itemArea.AddAmmo += _invSystem.AddAmmoCount;

		_world = GetParent().GetTree().Root.GetChild(2);
		centerPos = new Vector2(0, -38);
		//GD.Print("Player active: " + active);


	}
	public override void _PhysicsProcess(double delta)
	{
		if (!active || InSpecialMove) return;

		Vector2 velocity = Velocity;

		//Set Up external velocity
		externalVelocity = externalVelocity.Lerp(Vector2.Zero, 0.5f);
		// Is On Rope
		if (activeRope != null)
		{

			int closestIndex = activeRope.GetClosestNode(Position).index;
			if (velocity != Vector2.Zero)
			{
				activeRope.AddExternalForce(closestIndex, velocity.Normalized(), 2500);
				velocity = Vector2.Zero;
				Position = activeRope.GetRopeNode(closestIndex).Position;
			}
			else if (inputDirection.Y != 0 && activeRope.GetRopeNode(closestIndex + inputDirection.Y) != null)
			{
				//Position = Position.MoveToward(activeRope.GetRopeNode(closestIndex + inputDirection.Y).Position, 2);
				Vector2 newPos = new Vector2(activeRope.GetRopeNode(closestIndex).Position.X,
											Position.MoveToward(activeRope.GetRopeNode(closestIndex + inputDirection.Y).Position, 2).Y);
				Position = newPos;
				Vector2 randVec = new Vector2(_rng.RandiRange(-1, 1), 0);
				activeRope.AddExternalForce(closestIndex, randVec, 500);

			}
			else if (inputDirection.X != 0)
			{
				activeRope.AddExternalForce(closestIndex, inputDirection, 2500);
				Position = activeRope.GetRopeNode(closestIndex).Position;
			}
			else
			{
				Position = activeRope.GetRopeNode(closestIndex).Position;
			}

		}
		else    //is not on rope
		{
			// Add the gravity and // Handle Jump
			if (IsOnFloor())
			{
				velocity.Y = JumpVelocity * inputDirection.Y;
			}
			else
			{

				velocity.Y += gravity * (float)delta;
			}

			if (inputDirection != Vector2.Zero)
			{
				velocity.X = inputDirection.X * Speed;

			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, 25f);
			}
			_stepUp.trySpecialMove(GlobalPosition, (int)Math.Round(velocity.Normalized().X), GetWorld2D().DirectSpaceState,() =>{SetSpecialMove();}, 10);
			velocity += externalVelocity;
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Process(double delta)
	{
		if (isAlive && active)
		{
			if (currentHealth <= 0)
			{
				Death();
				return;
			}

			rotationByMouse();
			Animations();

			inputDirection = _inputSystem.InputDirectionMovement();
			_invSystem.SetSlotActive(_inputSystem.InventorySystem());
			_invSystem.UseWeapon(_inputSystem.MouseInput());
			_invSystem.ReloadInQueue();
			if (_inputSystem.Reload()) _invSystem.Reload();


			//Quick Fix
			if (_inputSystem.ThrowRope())
			{
				_invSystem.UseRope();

			}
			if (_inputSystem.ThrowWeapon())
			{
				Gun gun = _invSystem.ThrowWeapon();
				if (gun != null)
				{
					_world.AddChild(gun);
					gun.GlobalPosition = GlobalPosition + new Vector2(0, -32);

					gun.GiveEnergy(500, animationDirection);
					gun.ShootEvent -= SetExternalAcceleration;
				}
			}

			if (activeRope == null)
			{
				use = _inputSystem.Use(delta);
			}
			else
			{
				if (_inputSystem.Use(delta) == 2)
				{
					activeRope = null;
					use = 0;
					Reparent(_world);
				}
				if (_inputSystem.Jump())
				{
					Velocity = new Vector2(Speed * inputDirection.X, JumpVelocity * inputDirection.Y);
					activeRope = null;
					use = 0;
					//GD.Print("Jump");
					Reparent(_world);
				}
			}

			if (_inputSystem.TakeWeapon() && itemArea.closestUsable != null)
			{
				itemArea.closestUsable.Interact();
			}
			else if (_inputSystem.TakeWeapon() && itemArea.closestGun != null)
			{
				TakeWeapon(itemArea.closestGun);
			}


			//walk particles
			if(IsOnFloor() && inputDirection != Vector2.Zero) walkPart.Emitting = true;
			else walkPart.Emitting = false;
			
			//Special Moves like stepup
			Vector2 specialMovementVector;
			specialMovementVector = _stepUp.UpdatePosition((float)delta);
			if (specialMovementVector != new Vector2(-1, -1))
			{
				GlobalPosition = specialMovementVector;
			}
			else
			{
				InSpecialMove = false;
			}
		}
	}

	public void SetExternalAcceleration(float power, Vector2 position)
	{
		Vector2 exAtt = position.DirectionTo(ToGlobal(centerPos)) * power;
		externalVelocity = new Vector2(exAtt.X, exAtt.Y / 10);
	}


	public void GetHit(Vector2 _Position, float _Rotation, int _damage)
	{
		currentHealth -= _damage;
		GD.Print(currentHealth);
	}

	public void TakeWeapon(Gun gun)
	{
		_invSystem.SetWeapon(gun);
		gun.ShootEvent += SetExternalAcceleration;

	}

	public void TakeRope(Rope2D rope)
	{
		_invSystem.AddRope(rope);
	}

	public bool SetActiveRope(Rope2D newRope)
	{
		if (activeRope != null) return false;
		activeRope = newRope;
		Reparent(activeRope);
		use = 0;
		return true;
	}

	private void Death()
	{
		isAlive = false;
		Velocity = Vector2.Zero;
		inputDirection = Vector2I.Zero;
		SignalBus.Instance.EmitSignal(SignalBus.SignalName.PlayerDeath);
	}

	private void rotationByMouse()
	{
		//TODO Magic Number
		float radius = 50;
		mousePos = GetGlobalMousePosition();
		if (GlobalPosition.DistanceTo(mousePos) >= radius)
		{
			mouseVector = GlobalPosition + GlobalPosition.DirectionTo(mousePos).Normalized() * radius;
		}
		else
		{
			mouseVector = mousePos;
		}
		animationDirection = GlobalPosition.DirectionTo(mousePos);



		//hands rotation by active inventory slot
		float _rightRot;
		float _rotLeft;

		float _rightRotFinal = _rightHand.GlobalPosition.DirectionTo(mousePos).Angle();
		float _leftRotFinal = _leftHand.GlobalPosition.DirectionTo(mousePos).Angle();
		float rotationSpeed = 0.025f;

		if (_invSystem.rightInvSlot.IsActive())
		{
			_rightRot = Mathf.RotateToward(_rightHand.GlobalRotation, _rightRotFinal, rotationSpeed);
		}
		else _rightRot = Mathf.RotateToward(_rightHand.GlobalRotation, Mathf.DegToRad(90), rotationSpeed);
		if (_invSystem.leftInvSlot.IsActive())
		{
			_rotLeft = Mathf.RotateToward(_leftHand.GlobalRotation, _leftRotFinal, rotationSpeed);
		}
		else _rotLeft = Mathf.RotateToward(_leftHand.GlobalRotation, Mathf.DegToRad(90), rotationSpeed);
		if (_invSystem.doubleHandInvSlot.IsActive())
		{
			_rotLeft = Mathf.RotateToward(_leftHand.GlobalRotation, _leftRotFinal, rotationSpeed);
			_rightRot = Mathf.RotateToward(_rightHand.GlobalRotation, _rightRotFinal, rotationSpeed);

		}
		else if (!_invSystem.doubleHandInvSlot.IsActive() && !_invSystem.leftInvSlot.IsActive() && !_invSystem.rightInvSlot.IsActive())
		{
			_rightRot = Mathf.RotateToward(_rightHand.GlobalRotation, Mathf.DegToRad(90), rotationSpeed);
			_rotLeft = Mathf.RotateToward(_leftHand.GlobalRotation, Mathf.DegToRad(90), rotationSpeed);
		}

		_rightHand.GlobalRotation = _rightRot;
		_leftHand.GlobalRotation = _rotLeft;



	}
	private void Animations()
	{
		animCon.Set("parameters/Idle/blend_position", animationDirection.X);
		animCon.Set("parameters/Walk/blend_position", animationDirection.X);

		if (inputDirection != Vector2.Zero)
		{
			animState.Travel("Walk");

		}
		else
		{
			animState.Travel("Idle");

		}

	}

	private void SetSpecialMove()
	{
		InSpecialMove = true;
	}


}
