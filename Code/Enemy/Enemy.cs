using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;



public interface IDamageable
{
    public abstract void GetHit(Vector2 _Position, float _Rotation, int _damage);
    public abstract void SetExternalAcceleration(float power, Vector2 direction);
}
public partial class Enemy : CharacterBody2D
{
    [Export]
    public int JumpVelocity;

    [Export]
    public float Speed = 300.0f;

    [Export]
    public float AttackDistance = 10;

    [Export]
    public int AttackDamage = 10;

    [Export]
    public int AttackPower = 150;

    public bool isAlive;
    public bool isActive;

    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    public Node2D target;
    public Vector2I inputDirection;
    public Vector2 directionToTarget;

    public Vector2 externalAcceleration;
    private StepUp _stepUp;
    private bool InSpecialMove;
    public RandomNumberGenerator rng;
    public Area2D enemyIn;
    public AnimationPlayer _animPlayer;
    public Vector2 centerPos;

    public override void _Ready()
    {
        rng = new RandomNumberGenerator();
        isActive = false;
        isAlive = true;
        _stepUp = new StepUp(0.1f);

        enemyIn = FindChild("CheckEnemyArea") as Area2D;
        _animPlayer = FindChild("AnimationPlayer") as AnimationPlayer;


    }

    public override void _PhysicsProcess(double delta)
    {
        if (InSpecialMove || !isActive || !isAlive) return;

        Vector2 velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y += gravity * (float)delta;
        }
        else
        {
            velocity.X = inputDirection.X * Speed;
            _stepUp.trySpecialMove(GlobalPosition, (int)Math.Round(velocity.Normalized().X), GetWorld2D().DirectSpaceState, ()=>{SetSpecialMove();}, 25);
        }

        externalAcceleration = externalAcceleration.Lerp(Vector2.Zero, 0.5f);
        velocity += externalAcceleration;
        Velocity = velocity;
        MoveAndSlide();
    }


    public override void _Process(double delta)
    {
        if (isAlive && isActive)
        {
            CheckEnemy();
            //StepUp
            Vector2 t = _stepUp.UpdatePosition((float)delta);
            if (t != new Vector2(-1, -1))
            {
                GlobalPosition = t;
            }
            else
            {
                InSpecialMove = false;
            }
        }

    }
    public virtual void Inicialization() { }
    public virtual void Animate(string _animation) { }
    public virtual void Death()
    {
        isAlive = false;
        Velocity = Vector2.Zero;
        Animate("STOP");

    }
    public void SetActive(bool active)
    {
        isActive = active;
        Visible = active;
    }

    public void Delete()
    {
        QueueFree();
    }

    public void CheckEnemy()
    {
        foreach (Node2D _n in enemyIn.GetOverlappingBodies())
        {
            if (_n is PlayerControler)
            {
                PlayerControler pl = (PlayerControler)_n;
                if (pl != null) target = _n;
            }
        }

    }
    
    private void SetSpecialMove()
	{
		InSpecialMove = true;
	}
}
